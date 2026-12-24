// On tap's host: a marker's tap opens its On tap.
// The flow (the Lab's on-tap.js; OT-11/14/15/17/39, plan U-OT5 4b): open the place's row (OnTapRule.Buttons over the app's one action registry, Actions, set by the composition root at boot) on a wall panel of its place's group.
// Its lift starts from the panel's own (Classes › Wall panel › In front of the wall) through OnTapDepthRule; SortingOrder is the Wall panel band the card on the wall still reads (U-CL-CARD-WORLD).
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    public sealed class OnTapHost : MonoBehaviour
    {
        public const string HostName = "on tap";
        public const float PartMaxPx = 12f;
        public const int SortingOrder = WorldStackRule.Panel;

        public static Func<ActionRegistry> Actions { get; set; }

        private WallSession _session;
        private OnTapSettings _settings;
        private bool _subscribed;

        public OnTapView View { get; private set; }
        public WallPanelView Panel { get; private set; }
        public string OpenPoiId { get; private set; }
        public OnTapSettings Settings => _settings ?? new OnTapSettings();
        public OnTapRow Row { get; private set; }
        public MarkerView Marker { get; private set; }
        public TapIdle Idle { get; private set; }
        public TapDepth Depth { get; private set; }
        private double _idleT, _upAt = -1e9;
        private bool _down;

        public event Action<string, bool> Ran;

        public static OnTapHost Of(WallSession session)
        {
            if (session == null) return null;
            var host = session.GetComponent<OnTapHost>();
            if (host == null) host = session.gameObject.AddComponent<OnTapHost>();
            host.Bind(session);
            return host;
        }

        public static OnTapHost Current
        {
            get
            {
                var host = FindFirstObjectByType<OnTapHost>();
                return host != null && host.View != null ? host : null;
            }
        }

        public static bool Tap(WallSession session, string poiId)
        {
            if (Actions == null || session == null || string.IsNullOrEmpty(poiId)) return false;
            return Of(session).TapPlace(poiId);
        }

        public static void Register(ActionRegistry registry) =>
            registry.Register(OnTapRule.MediaSlot(() => FindFirstObjectByType<OnTapHost>()?.Settings ?? new OnTapSettings(), registry, _ =>
            {
                var open = Current;
                if (open == null) return false;
                open.View.OpenMedia(!open.View.MediaOpen);
                return true;
            }));

        private void Bind(WallSession session)
        {
            if (_session == session) return;
            _session = session;
            if (isActiveAndEnabled) StartCoroutine(Read());
            Subscribe();
        }

        private IEnumerator Read()
        {
            OnTapSettings read = null;
            var it = _session.Documents.Read(WallRegistrations.OnTap, r => read = r);
            while (it.MoveNext()) yield return it.Current;
            if (read != null) _settings = read;
        }

        private void Subscribe()
        {
            if (_subscribed) return;
            _subscribed = true;
            SelectionEventBus.OnMarkerSelected += OnSelected;
        }

        private void OnDestroy()
        {
            if (_subscribed) SelectionEventBus.OnMarkerSelected -= OnSelected;
            _subscribed = false;
            Close(false);
        }

        private void LateUpdate()
        {
            if (Panel == null) return;
            Animate();
        }

        private void Animate()
        {
            if (View == null) return;
            var idle = Idle;
            if (idle.Loops && !OnTapIdleRule.Held(_down, Time.unscaledTimeAsDouble - _upAt)) _idleT += Time.unscaledDeltaTime;
            double wave = idle.Loops ? Math.Sin(2 * Math.PI * _idleT / idle.PeriodS) : 0;
            Panel.IdlePt = new Vector2(0f, (float)(idle.AmpPt * wave));
            Panel.IdleDeg = (float)(idle.TiltDeg * wave);
            if (!Depth.Layered) return;
            double k = Panel.DesignPxPerCm * Math.Tan(Panel.Seen * Math.PI / 180);
            float Dx(double z) => Mathf.Clamp((float)(-(z - Depth.WordsZ) * k), -PartMaxPx, PartMaxPx);
            View.Part(Dx(Depth.PicZ), Dx(Depth.BtnsZ));
        }

        private static EffectForm FormAt(VisualElement view)
        {
            var motion = UiMotion.LevelAt(view);
            return motion.Reduce ? EffectForm.Reduced : motion.Calm ? EffectForm.Calm : EffectForm.Full;
        }

        private void TakeLoop(bool on)
        {
            var director = _session != null ? _session.GetComponent<EffectDirector>() : null;
            if (director != null) director.LoopsTaken = on ? 1 : 0;
        }

        private void OnSelected(string poiId) => Close();

        public bool TapPlace(string poiId)
        {
            if (OpenPoiId == poiId)
            {
                Close();
                return true;
            }
            return Open(poiId);
        }

        public bool Open(string poiId)
        {
            var registry = Actions?.Invoke();
            var poi = _session != null ? _session.Config?.pois?.FirstOrDefault(p => p != null && p.id == poiId) : null;
            if (registry == null || poi == null) return false;
            var place = new OnTapPlace { Id = poiId, Card = poi.card?.blocks != null && poi.card.blocks.Count > 0 };
            var row = OnTapRule.Buttons(place, Settings, registry);
            if (row.Buttons.Count == 0) return false;
            var kinds = row.Buttons.FirstOrDefault(b => b.Slot && b.Media != null)?.Media ?? new List<TapButton>();
            if (SelectionEventBus.CurrentPoiId != null) SelectionEventBus.Clear();
            Close(false);
            var plan = Plan();
            var words = OnTapPlaceWords.Of(_session, poiId, AppWords.Language);
            var view = new OnTapView(words, row.Buttons, kinds, plan[OnTapComposeRule.Body] == "balloon");
            var panel = WallPanelView.Make(_session, poiId, WorldClasses.Panel, () => Settings.world, view.Content);
            if (panel == null) return false;
            panel.HoldGuide(words.Picture, words.Title);
            panel.LineKind = plan[OnTapComposeRule.Line] is string line && line != "" ? line : panel.LineKind;
            view.Attach(panel);
            (View, Panel, OpenPoiId, Row) = (view, panel, poiId, row);
            Marker = _session.SpawnedMarkers.FirstOrDefault(m => m != null && m.PoiId == poiId);
            if (Marker != null && OnTapComposeRule.MarkerOf(plan, true, false, false) == "show") Marker.SetSelected(true);
            Depth = OnTapDepthRule.Of(plan[OnTapComposeRule.Lift], new TapFacing(0, false, 0, 0), 0, 0, 0, 1, null, null, panel.Lift);
            panel.Lift = (float)(Depth.Layered ? Depth.WordsZ : Depth.Z);
            var size = view.Content.DesignSize;
            Idle = OnTapIdleRule.Of(OnTapIdleRule.LookOf(plan[OnTapComposeRule.Idle]), FormAt(view), size.magnitude / 2);
            (_idleT, _upAt, _down) = (0, -1e9, false);
            view.RegisterCallback<PointerDownEvent>(_ => _down = true, TrickleDown.TrickleDown);
            view.RegisterCallback<PointerUpEvent>(_ => { _down = false; _upAt = Time.unscaledTimeAsDouble; }, TrickleDown.TrickleDown);
            TakeLoop(Idle.Loops);
            view.Pressed += a => Press(place, a);
            panel.SmallTapped += () => { if (OpenPoiId == poiId) OpenCardFromEdge(place); };
            var save = registry.Find("save");
            if (save != null && view.Button("save") != null) view.SetSaved(ActionRegistry.LabelNow(save, place.Context()) != "");
            float draw = 0f;
            if (panel.Line != null)
            {
                draw = UiMotion.Plays(view, MotionRule.Entrance) && ThemeController.TryResolverFor(view, out var theme)
                    && theme.TryNumber("--ts-duration-draw", out float d) ? d : 0f;
                panel.Line.DrawIn(draw);
            }
            if (draw > 0f && OnTapComposeRule.EntranceAfterLine(plan[OnTapComposeRule.Entrance]) && isActiveAndEnabled)
            {
                view.style.opacity = 0f;
                StartCoroutine(EnterAfter(view, draw));
            }
            else Enter(view);
            return true;
        }

        public TapPlan Plan() =>
            OnTapComposeRule.PlanFor(Settings, StyleRecipe, ThemeController.Theme, ThemeController.CurrentMode, "", new TapEnv(Screen.width > 0 ? Screen.width : 390, true));

        private static IReadOnlyDictionary<string, string> StyleRecipe =>
            OnTapComposeRule.StyleRecipeOf(ThemeController.TableOf(ThemeController.Load(ThemeController.DefaultThemeKey)));

        public void Use(OnTapSettings settings)
        {
            _settings = settings ?? new OnTapSettings();
            string open = OpenPoiId;
            if (open == null) return;
            Close(false);
            if (isActiveAndEnabled) StartCoroutine(Reopen(open));
        }

        private IEnumerator Reopen(string poiId)
        {
            yield return null;
            if (OpenPoiId == null) Open(poiId);
        }

        private IEnumerator EnterAfter(OnTapView view, float wait)
        {
            yield return new WaitForSecondsRealtime(wait);
            if (view == null || View != view) yield break;
            view.style.opacity = StyleKeyword.Null;
            Enter(view);
        }

        private static void Enter(OnTapView view)
        {
            UiEffects.Enter(view, EffectRoles.EnterPanel, EnterPick(view), pivot: new Vector2(0.5f, 1f));
            for (int i = 0; i < view.Buttons.Count; i++) UiEffects.Enter(view.Buttons[i], EffectRoles.EnterList, view.Balloon ? "bounce_in" : "rise", i + 1);
        }

        private static string EnterPick(OnTapView view) => view.Balloon ? "bounce_anchor" : "rise";

        private void Press(OnTapPlace place, string action)
        {
            var registry = Actions?.Invoke();
            var b = Row?.Buttons.FirstOrDefault(x => x.Action == action) ?? Row?.Buttons.SelectMany(x => x.Media ?? new List<TapButton>()).FirstOrDefault(x => x.Action == action);
            if (b != null && b.Slot && b.Media != null && b.Media.Count > 0 && action == OnTapRule.MediaSlotKey)
            {
                Ran?.Invoke(action, true);
                return;
            }
            bool ran = registry != null && registry.Run(action, place.Context());
            Ran?.Invoke(action, ran);
            var def = registry?.Find(action);
            if (action == "save" && def != null && View != null) View.SetSaved(ActionRegistry.LabelNow(def, place.Context()) != "");
            if (def != null && !def.Stays) Close(false);
        }

        private void OpenCardFromEdge(OnTapPlace place)
        {
            string action = OnTapRule.TagAction(place);
            bool ran = action != "" && Actions?.Invoke() is { } registry && registry.Run(action, place.Context());
            Ran?.Invoke(action, ran);
            Close(false);
        }

        public void Close(bool seen = true)
        {
            var view = View;
            var panel = Panel;
            (View, Panel, OpenPoiId, Row) = (null, null, null, null);
            (Idle, Depth) = (default, default);
            if (Marker != null) Marker.SetSelected(false);
            Marker = null;
            TakeLoop(false);
            if (panel == null) return;
            if (OnTapExitRule.AtOnce(!seen, !UiMotion.Plays(view, MotionRule.Transition), view != null) || !isActiveAndEnabled)
            {
                if (view == null || panel.Content == view.Content) Destroy(panel.gameObject);
                return;
            }
            view.pickingMode = PickingMode.Ignore;
            view.SetEnabled(false);
            panel.IdlePt = Vector2.zero;
            panel.IdleDeg = 0f;
            var content = view.Content;
            UiEffects.Leave(view, EffectRoles.EnterPanel, EnterPick(view), new Vector2(0.5f, 1f), () => { if (panel != null && panel.Content == content) Destroy(panel.gameObject); });
        }
    }
}
