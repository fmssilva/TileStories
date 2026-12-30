// On tap's host: a marker's tap opens its On tap.
// The flow (the Lab's on-tap.js; OT-11/14/15/17, plan U-OT5 4b): the place's row (OnTapRule.Buttons over the app's one action registry, Actions, set by the composition root at boot) in an OnTapView, opened on its place by one call (PlaceWorldGroup.Open(PanelAsk), U-CL-WALL-WORLD):
// the ask carries On tap's plan (line, entrance, lift and its layered parts, rest wave, marker); the container does the rest, ‹ included; its own button's run keeps it open for the place's next ask (D8 swap).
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
        public static float PartMaxPx => KitTheme.Number("--ts-cmp-ontap-part-max");

        public static Func<ActionRegistry> Actions { get; set; }

        private WallSession _session;
        private OnTapSettings _settings;
        private bool _subscribed;
        private string _pressing;

        public OnTapView View { get; private set; }
        public IWorldPanel Opened { get; private set; }
        public WallPanelView Panel => Opened?.Panel;
        public string OpenPoiId { get; private set; }
        public OnTapSettings Settings => _settings ?? new OnTapSettings();
        public OnTapRow Row { get; private set; }
        public MarkerView Marker => OpenPoiId != null && _session != null ? _session.SpawnedMarkers.FirstOrDefault(m => m != null && m.PoiId == OpenPoiId) : null;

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

        private static EffectForm FormAt(VisualElement view)
        {
            var motion = UiMotion.LevelAt(view);
            return motion.Reduce ? EffectForm.Reduced : motion.Calm ? EffectForm.Calm : EffectForm.Full;
        }

        private void OnSelected(string poiId) { if (_pressing != poiId) Close(); }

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
            var opened = WorldLayer.Of(_session).Place(poiId)?.Open(Ask(view, plan, words));
            if (opened == null) return false;
            view.Attach(opened.Panel);
            (View, Opened, OpenPoiId, Row) = (view, opened, poiId, row);
            view.Pressed += a => Press(place, a);
            opened.SmallTapped += () => { if (OpenPoiId == poiId) OpenCardFromEdge(place); };
            opened.Closed += () => { if (Opened == opened) (View, Opened, OpenPoiId, Row) = (null, null, null, null); };
            var save = registry.Find("save");
            if (save != null && view.Button("save") != null) view.SetSaved(ActionRegistry.LabelNow(save, place.Context()) != "");
            return true;
        }

        private PanelAsk Ask(OnTapView view, TapPlan plan, OnTapPlaceWords words)
        {
            var idle = OnTapIdleRule.Of(OnTapIdleRule.LookOf(plan[OnTapComposeRule.Idle]), FormAt(view.Root), view.Content.DesignSize.magnitude / 2);
            var k = OnTapDecl.LayerK;
            return new PanelAsk
            {
                Class = WorldClasses.Panel, Cell = () => Settings.world, Content = view.Content, State = PlaceState.OnTap,
                Line = plan[OnTapComposeRule.Line] is string line ? line : "", GuidePhoto = words.Picture, GuideName = words.Title,
                Enter = view.Balloon ? "bounce_anchor" : "rise", EnterAfterLine = OnTapComposeRule.EntranceAfterLine(plan[OnTapComposeRule.Entrance]),
                PartsEnter = view.Balloon ? "bounce_in" : "rise", EnterParts = view.Buttons.ToList<VisualElement>(),
                Lift = PanelLiftRule.Of(plan[OnTapComposeRule.Lift]), LiftCapCm = OnTapDecl.LiftMaxCm, LiftBase = k.Words, PartShares = new[] { k.Pic, k.Btns }, PartsShifted = d => view.Part(d[0], d[1]), PartMaxPx = PartMaxPx,
                Idle = new PanelIdle(idle.AmpPt, idle.TiltDeg, idle.PeriodS, OnTapDecl.IdleHoldS),
                ChoosesMarker = OnTapComposeRule.MarkerOf(plan, true, false, false) == "show",
            };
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

        private void Press(OnTapPlace place, string action)
        {
            var registry = Actions?.Invoke();
            var b = Row?.Buttons.FirstOrDefault(x => x.Action == action) ?? Row?.Buttons.SelectMany(x => x.Media ?? new List<TapButton>()).FirstOrDefault(x => x.Action == action);
            if (b != null && b.Slot && b.Media != null && b.Media.Count > 0 && action == OnTapRule.MediaSlotKey)
            {
                Ran?.Invoke(action, true);
                return;
            }
            _pressing = place.Id;
            bool ran;
            try { ran = registry != null && registry.Run(action, place.Context()); }
            finally { _pressing = null; }
            Ran?.Invoke(action, ran);
            var def = registry?.Find(action);
            if (action == "save" && def != null && View != null) View.SetSaved(ActionRegistry.LabelNow(def, place.Context()) != "");
            if (def != null && !def.Stays) Close();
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
            var opened = Opened;
            (View, Opened, OpenPoiId, Row) = (null, null, null, null);
            opened?.Close(seen);
        }
    }
}
