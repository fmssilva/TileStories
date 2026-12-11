using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.WallTime
{
    // The time control (the Lab's world/time-control.js and time-control.css, round B1): one control on the app's glass, the wall's one
    // clock under the visitor's finger. A "Through time" chip opens it; three rows: the stop now (its date and name), the track over the
    // stops the visitor sees (equal steps, each stop's words under its tick) and the actions (As painted -- the wall's home -- and Done).
    // A drag follows the finger, a tap on the track sweeps there, As painted sweeps home; Done or 25 s untouched close it and the wall
    // goes home. Every sweep is the wall's one runner (WallTimeHost.Sweeper); a drag stops it. It mounts into the scene's UIDocument (the
    // Shared PanelSettings) and writes TimeState only (TimeMover.Visitor / Home).
    public class TimeControlView : MonoBehaviour
    {
        public const string RootName = "ts-time-root";

        [Tooltip("UIDocument the control mounts into on Start (the Shared PanelSettings).")]
        [SerializeField] private UIDocument document;
        [Tooltip("The wall whose clock the control moves.")]
        [SerializeField] private WallSession wallSession;
        [Tooltip("The control's look, written with the theme's --ts-* tokens.")]
        [SerializeField] private StyleSheet styleSheet;

        private TimeState _state;
        private TimeSweepRunner _sweeper;
        private IReadOnlyList<int> _ticks = new List<int>();
        private string _language = "en";
        private VisualElement _root, _panel, _ruler, _thumb, _fill;
        private Label _value;
        private Button _entry, _home, _done;
        private readonly List<VisualElement> _tickMarks = new List<VisualElement>();
        private float _lastTouch;
        private IVisualElementScheduledItem _idle;
        private Vector2 _pressAt;
        private bool _dragging;

        public bool IsOpen => _panel != null && _panel.style.display == DisplayStyle.Flex;
        public VisualElement Root => _root;
        public VisualElement Ruler => _ruler;
        public Button EntryButton => _entry;
        public Button HomeButton => _home;
        public Button DoneButton => _done;
        public Label ValueLabel => _value;
        public IReadOnlyList<int> Ticks => _ticks;

        private void Start()
        {
            var host = WallTimeHost.Of(wallSession);
            if (host == null || document == null) return;
            if (host.IsReady) Mount(host.State);
            else host.Ready += () => Mount(host.State);
        }

        private void OnDestroy()
        {
            if (_state != null) _state.Changed -= OnTimeChanged;
            _unrows?.Invoke();
            _root?.RemoveFromHierarchy();
        }

        // Build the control on the document for this clock (no Years axis: nothing to show)
        public void Mount(TimeState state)
        {
            var axis = state?.Rule.YearsAxis;
            if (axis == null || _root != null) return;
            _state = state;
            _sweeper = wallSession != null ? WallTimeHost.Of(wallSession).Sweeper : null;
            // - the visitor's language (no profile service: the wall's fallback)
            _language = AppProfile.Service?.Language.Lang;
            if (string.IsNullOrEmpty(_language))
                _language = WallLanguageRule.Fallback(wallSession != null && wallSession.Config != null ? wallSession.Config.langs : null);
            _ticks = TimeControlRule.TickIndices(axis, TimeRule.Visible(axis, "", "").Select(s => s.id).ToList());

            _root = new VisualElement { name = RootName, pickingMode = PickingMode.Ignore };
            _root.AddToClassList("ts-time-root");
            if (styleSheet != null) _root.styleSheets.Add(styleSheet);

            _entry = new Button(Open) { name = "ts-time-entry", text = Word(CardStrings.Keys.TimeOpen) };
            _entry.AddToClassList("ts-time-entry");
            _root.Add(_entry);

            _panel = new VisualElement { name = "ts-time" };
            _panel.AddToClassList("ts-time");
            _panel.style.display = DisplayStyle.None;
            _value = new Label { name = "ts-time-value" };
            _value.AddToClassList("ts-time__value");
            _value.AddToClassList("ts-el--display");   // the theme's display face (its type roles decide every face)
            _panel.Add(_value);
            _panel.Add(BuildRuler(axis));
            var acts = new VisualElement();
            acts.AddToClassList("ts-time__acts");
            _home = Chip("ts-time-home", Word(CardStrings.Keys.TimeHome), GoHome);
            _done = Chip("ts-time-done", Word(CardStrings.Keys.TimeDone), Close);
            acts.Add(_home);
            acts.Add(_done);
            _panel.Add(acts);
            _root.Add(_panel);

            document.rootVisualElement.Add(_root);
            ThemeController.Apply(document.rootVisualElement);
            _state.Changed += OnTimeChanged;
            // - the chip hides under a screen control (the guide's panel, a sheet) or a shown wall panel (a pinched tablet's buttons): never a
            //   ghost pill through it
            _root.schedule.Execute(HideWhenCovered).Every(100);
            // - the chip and the open control stand at the side of the wall's world: the wall's pieces keep clear of them (WorldLayer,
            //   WP-64: Azu's home, the wall panels); hidden (display none) they have no rectangle
            if (wallSession != null)
            {
                var layer = WorldLayer.Of(wallSession);
                VisualElement entry = _entry, panel = _panel;
                var unEntry = layer.Add(WorldRow.Side, () => ScreenFrame.RectOf(entry));
                var unPanel = layer.Add(WorldRow.Side, () => ScreenFrame.RectOf(panel));
                _unrows = () => { unEntry(); unPanel(); };
            }
            Draw();
        }

        private System.Action _unrows;

        private void HideWhenCovered()
        {
            if (wallSession == null || _entry == null) return;
            var b = _entry.worldBound;
            bool covered = !float.IsNaN(b.width) && b.width >= 1f
                && TimeControlRule.Covered(new ScreenRect(b.x, b.y, b.width, b.height), WorldLayer.Of(wallSession).Covers());
            _root.style.visibility = covered ? Visibility.Hidden : Visibility.Visible;
        }

        // Open the control from its chip
        public void Open()
        {
            if (_panel == null) return;
            _panel.style.display = DisplayStyle.Flex;
            _entry.style.display = DisplayStyle.None;
            if (wallSession != null) WallTimeHost.Of(wallSession).ControlOpen = true;
            Touch();
            _idle?.Pause();
            _idle = _panel.schedule.Execute(CloseWhenIdle).Every(500);
            Draw();
        }

        // Done: close, and the wall glides home
        public void Close()
        {
            if (_panel == null) return;
            _idle?.Pause();
            Glide(TimeRule.Home(_state.Rule.YearsAxis), TimeMover.Home);
            _panel.style.display = DisplayStyle.None;
            _entry.style.display = DisplayStyle.Flex;
            if (wallSession != null) WallTimeHost.Of(wallSession).ControlOpen = false;
        }

        // As painted: the wall's home, gliding
        public void GoHome()
        {
            Touch();
            Glide(TimeRule.Home(_state.Rule.YearsAxis), TimeMover.Home);
        }

        // Move to a share of the track now (a drag)
        public void SetShare(float share)
        {
            Touch();
            StopGlide();
            _state.SetTime(_state.Rule.YearsId, System.Math.Round(TimeControlRule.ValueOf(_ticks, share), 2), TimeMover.Visitor);
        }

        // Sweep to a share of the track (a tap)
        public void SweepTo(float share)
        {
            Touch();
            Glide(System.Math.Round(TimeControlRule.ValueOf(_ticks, share), 2), TimeMover.Visitor);
        }

        private VisualElement BuildRuler(TimeAxisDefinition axis)
        {
            _ruler = new VisualElement { name = "ts-time-ruler" };
            _ruler.AddToClassList("ts-time__ruler");
            var track = new VisualElement();
            track.AddToClassList("ts-time__track");
            _fill = new VisualElement();
            _fill.AddToClassList("ts-time__fill");
            track.Add(_fill);
            _ruler.Add(track);
            int n = Mathf.Max(1, _ticks.Count - 1);
            for (int j = 0; j < _ticks.Count; j++)
            {
                var stop = axis.stops[_ticks[j]];
                var tick = new VisualElement { name = "ts-time-tick-" + stop.id };
                tick.AddToClassList("ts-time__tick");
                if (j == 0) tick.AddToClassList("ts-time__tick--start");
                if (j == _ticks.Count - 1) tick.AddToClassList("ts-time__tick--end");
                tick.style.left = Length.Percent(100f * j / n);
                var word = new Label(TimeControlRule.TickWord(_state.Rule, stop, _language, AppWords.Audience));
                word.AddToClassList("ts-time__tick-word");
                tick.Add(word);
                _ruler.Add(tick);
                _tickMarks.Add(tick);
            }
            _thumb = new VisualElement { name = "ts-time-thumb", pickingMode = PickingMode.Ignore };
            _thumb.AddToClassList("ts-time__thumb");
            _ruler.Add(_thumb);

            _ruler.RegisterCallback<PointerDownEvent>(e =>
            {
                _pressAt = e.localPosition;
                _dragging = false;
                _ruler.CapturePointer(e.pointerId);
            });
            _ruler.RegisterCallback<PointerMoveEvent>(e =>
            {
                if (!_ruler.HasPointerCapture(e.pointerId)) return;
                if (!_dragging && Mathf.Abs(e.localPosition.x - _pressAt.x) < 6f) return;
                _dragging = true;
                SetShare(ShareAt(e.localPosition.x));
            });
            _ruler.RegisterCallback<PointerUpEvent>(e =>
            {
                if (!_ruler.HasPointerCapture(e.pointerId)) return;
                _ruler.ReleasePointer(e.pointerId);
                if (!_dragging) SweepTo(ShareAt(e.localPosition.x));
                _dragging = false;
            });
            return _ruler;
        }

        // The share of the track under a point of the ruler (the track spans the ruler's content box)
        private float ShareAt(float x)
        {
            float width = _ruler.contentRect.width;
            return width > 0f ? Mathf.Clamp01((x - _ruler.resolvedStyle.paddingLeft) / width) : 0f;
        }

        private void OnTimeChanged(TimeMoved moved)
        {
            if (moved.Axis == _state.Rule.YearsId) Draw();
        }

        // The value line, the thumb, the fill, the current tick and As painted's quiet state follow the clock
        private void Draw()
        {
            if (_state == null || _value == null) return;
            var axis = _state.Rule.YearsAxis;
            double v = _state.ValueOf(_state.Rule.YearsId);
            var stop = axis.stops[TimeRule.StopAt(axis, v)];
            _value.text = TimeControlRule.ValueWord(_state.Rule, stop, _language, AppWords.Audience);
            float share = (float)TimeControlRule.ShareOf(_ticks, v);
            _thumb.style.left = Length.Percent(share * 100f);
            _fill.style.width = Length.Percent(share * 100f);
            for (int j = 0; j < _tickMarks.Count; j++)
                _tickMarks[j].EnableInClassList("ts-time__tick--now", System.Math.Abs(_ticks[j] - v) < 0.001);
            bool atHome = System.Math.Abs(v - TimeRule.Home(axis)) < 0.001;
            _home.EnableInClassList("ts-time__chip--quiet", atHome);
        }

        // Sweep from where the wall is to v (the wall's one runner: its places' beats, Calm, Reduce Motion); no runner: there at once
        private void Glide(double target, TimeMover by)
        {
            if (_sweeper != null) _sweeper.Run(_state.Rule.YearsId, target, by);
            else _state.SetTime(_state.Rule.YearsId, target, by);
        }

        private void StopGlide() => _sweeper?.Stop();

        private void CloseWhenIdle()
        {
            if (IsOpen && Time.realtimeSinceStartup - _lastTouch > TimeControlRule.IdleSeconds) Close();
        }

        private void Touch() => _lastTouch = Time.realtimeSinceStartup;

        private string Word(string key) => AppWords.Table.Get(key, _language, AppWords.Audience);

        private static Button Chip(string name, string text, System.Action onClick)
        {
            var chip = new Button(onClick) { name = name, text = text };
            chip.AddToClassList("ts-time__chip");
            return chip;
        }
    }
}
