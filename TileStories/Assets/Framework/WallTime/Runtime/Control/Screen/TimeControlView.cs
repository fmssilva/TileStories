// The wall's time control: stop now, ruler, As painted, Done; all kit parts as they are (TsChip, TsPanel, TsText, the TsProgress
// time bar, TsButton pair in a TsButtonStack), the USS only places them.
// A "Through time" chip opens it; a drag on the ruler follows the finger (Gesture.Press), a tap sweeps there, As painted sweeps home;
// Done or 25 s untouched close it. Every sweep is the wall's one runner (WallTimeHost.Sweeper); it writes TimeState only.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.WallTime
{
    public class TimeControlView : MonoBehaviour
    {
        public const string RootName = "ts-time-root";

        [Tooltip("UIDocument the control mounts into on Start (the Shared PanelSettings).")]
        [SerializeField] private UIDocument document;
        [Tooltip("The wall whose clock the control moves.")]
        [SerializeField] private WallSession wallSession;
        [Tooltip("The control's layout (where its kit parts sit); the look is the kit's.")]
        [SerializeField] private StyleSheet styleSheet;

        private TimeState _state;
        private TimeSweepRunner _sweeper;
        private IReadOnlyList<int> _ticks = new List<int>();
        private string _language = "en";
        private VisualElement _root;
        private TsPanel _panel;
        private TsProgress _ruler;
        private TsText _value;
        private TsChip _entry;
        private TsButton _home, _done;
        private readonly List<string> _tickWords = new List<string>();
        private float _lastTouch;
        private IVisualElementScheduledItem _idle;
        private bool _dragging;

        public bool IsOpen => _panel != null && _panel.style.display == DisplayStyle.Flex;
        public VisualElement Root => _root;
        public VisualElement Ruler => _ruler;
        public TsChip EntryButton => _entry;
        public TsButton HomeButton => _home;
        public TsButton DoneButton => _done;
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

        public void Mount(TimeState state)
        {
            var axis = state?.Rule.YearsAxis;
            if (axis == null || _root != null) return;
            _state = state;
            _sweeper = wallSession != null ? WallTimeHost.Of(wallSession).Sweeper : null;
            _language = AppProfile.Service?.Language.Lang;
            if (string.IsNullOrEmpty(_language))
                _language = WallLanguageRule.Fallback(wallSession != null && wallSession.Config != null ? wallSession.Config.langs : null);
            _ticks = TimeControlRule.TickIndices(axis, TimeRule.Visible(axis, "", "").Select(s => s.id).ToList());

            _root = new VisualElement { name = RootName, pickingMode = PickingMode.Ignore };
            _root.AddToClassList("ts-time-root");
            if (styleSheet != null) _root.styleSheets.Add(styleSheet);

            _entry = new TsChip(Word(CardStrings.Keys.TimeOpen), clicked: Open) { name = "ts-time-entry" };
            _entry.AddToClassList("ts-time-entry");
            _root.Add(_entry);

            _panel = new TsPanel { name = "ts-time" };
            _panel.AddToClassList("ts-time");
            _panel.style.display = DisplayStyle.None;
            _value = new TsText("", "lede") { name = "ts-time-value" };
            _panel.Add(_value);
            _panel.Add(BuildRuler(axis));
            var acts = new TsButtonStack { name = "ts-time-acts" };
            acts.AddToClassList("ts-time__acts");
            _home = new TsButton(Word(CardStrings.Keys.TimeHome), clicked: GoHome) { Act = TsButton.SecondaryAct, name = "ts-time-home" };
            _done = new TsButton(Word(CardStrings.Keys.TimeDone), clicked: Close) { name = "ts-time-done" };
            acts.Add(_home);
            acts.Add(_done);
            _panel.Add(acts);
            _root.Add(_panel);

            document.rootVisualElement.Add(_root);
            ThemeController.Apply(document.rootVisualElement);
            _state.Changed += OnTimeChanged;
            _root.schedule.Execute(HideWhenCovered).Every(100);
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

        public void Close()
        {
            if (_panel == null) return;
            _idle?.Pause();
            Glide(TimeRule.Home(_state.Rule.YearsAxis), TimeMover.Home);
            _panel.style.display = DisplayStyle.None;
            _entry.style.display = DisplayStyle.Flex;
            if (wallSession != null) WallTimeHost.Of(wallSession).ControlOpen = false;
        }

        public void GoHome()
        {
            Touch();
            Glide(TimeRule.Home(_state.Rule.YearsAxis), TimeMover.Home);
        }

        public void SetShare(float share)
        {
            Touch();
            StopGlide();
            _state.SetTime(_state.Rule.YearsId, System.Math.Round(TimeControlRule.ValueOf(_ticks, share), 2), TimeMover.Visitor);
        }

        public void SweepTo(float share)
        {
            Touch();
            Glide(System.Math.Round(TimeControlRule.ValueOf(_ticks, share), 2), TimeMover.Visitor);
        }

        // The ruler is the kit's time bar: one span round each stop, its words under it, the knob at the clock. The bar's own seek
        // is off (its band picks nothing): a drag follows the finger, a tap sweeps (the press below).
        private VisualElement BuildRuler(TimeAxisDefinition axis)
        {
            _ruler = new TsProgress("time", 0f) { name = "ts-time-ruler" };
            _ruler.AddToClassList("ts-time__ruler");
            _ruler.Band.pickingMode = PickingMode.Ignore;
            foreach (int t in _ticks) _tickWords.Add(TimeControlRule.TickWord(_state.Rule, axis.stops[t], _language, AppWords.Audience));
            _ruler.Resized += _ => Draw();

            var press = Gesture.Press(_ruler, leftOnly: false);
            press.Swallows = false;
            press.Started += _ => _dragging = false;
            press.Moved += (from, at) =>
            {
                if (!_dragging && Mathf.Abs(at.x - from.x) < GestureRule.RulerSlop) return;
                _dragging = true;
                SetShare(ShareAt(_ruler.WorldToLocal(at).x));
            };
            press.Ended += at =>
            {
                if (!_dragging) SweepTo(ShareAt(_ruler.WorldToLocal(at).x));
                _dragging = false;
            };
            press.Cancelled += () => _dragging = false;
            return _ruler;
        }

        private float ShareAt(float x)
        {
            float width = _ruler.contentRect.width;
            return width > 0f ? Mathf.Clamp01((x - _ruler.resolvedStyle.paddingLeft) / width) : 0f;
        }

        private void OnTimeChanged(TimeMoved moved)
        {
            if (moved.Axis == _state.Rule.YearsId) Draw();
        }

        private void Draw()
        {
            if (_state == null || _value == null) return;
            var axis = _state.Rule.YearsAxis;
            double v = _state.ValueOf(_state.Rule.YearsId);
            var stop = axis.stops[TimeRule.StopAt(axis, v)];
            _value.text = TimeControlRule.ValueWord(_state.Rule, stop, _language, AppWords.Audience);
            float share = (float)TimeControlRule.ShareOf(_ticks, v);
            float width = _ruler.Width;
            if (width > 0f)
            {
                var spans = new List<TsProgress.Span>(_ticks.Count);
                float gap = width / Mathf.Max(1, _ticks.Count - 1), at = share * width;
                for (int j = 0; j < _ticks.Count; j++)
                {
                    float x = Mathf.Max(0f, (j - 0.5f) * gap), w = Mathf.Min(width, (j + 0.5f) * gap) - x;
                    spans.Add(new TsProgress.Span(x, w, System.Math.Abs(_ticks[j] - v) < 0.001, w > 0f ? (at - x) / w : 0f, _tickWords[j]));
                }
                _ruler.Show(spans, true);
                _ruler.ShowKnob(at);
            }
            bool atHome = System.Math.Abs(v - TimeRule.Home(axis)) < 0.001;
            _home.EnableInClassList("ts-time__chip--quiet", atHome);
            _home.SetEnabled(!atHome);
        }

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
    }
}
