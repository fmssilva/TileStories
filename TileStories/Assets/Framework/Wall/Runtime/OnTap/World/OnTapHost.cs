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
    // On tap's host on a wall session: a tap on a place's marker opens its On tap (OT-21) instead of selecting it; About opens the card.
    // The flow (the Lab's on-tap.js; OT-11/14/15/17/39, plan U-OT5 4b):
    //   - open: the place's row (OnTapRule.Buttons over the app's one action registry: Actions, set by the composition root at boot; the
    //     app's On tap lists, app/on-tap.json) in OnTapView, held by the wall panel beside the marker (WallPanelView: spot, size, line, the
    //     edge guide off the screen); it enters by its look's entrance (OT-39: Premium Rise, Playful Bounce from its anchor, the buttons
    //     one after another; the style's motion form: Reduce = a fade, still = at once, UiEffects);
    //   - a press runs its action through the registry with the place's context; an action that does not stay (About, a medium) closes
    //     On tap; Media opens its kinds in place (the view), Save toggles Saved (its words from the action's label);
    //   - close: the same marker tapped again, another place tapped (it takes the panel, D8), the card opened (the selection), Close().
    // No composition (Actions null: the POI Editor rig, the galleries, EditMode) = a marker tap selects as before.
    public sealed class OnTapHost : MonoBehaviour
    {
        public const string HostName = "on tap";
        // The leave's length before the panel goes (s; the exit plays inside it)
        public const float LeaveS = 0.3f;
        // Its document's place among the wall's world-space drawings (the markers' canvases: 0): above them all (OT-67)
        public const int SortingOrder = 50;

        // The app's one action registry (the composition root sets it at boot); null = On tap is off and a marker tap selects
        public static Func<ActionRegistry> Actions { get; set; }

        private WallSession _session;
        private OnTapSettings _settings;
        private bool _subscribed;

        public OnTapView View { get; private set; }
        public WallPanelView Panel { get; private set; }
        // The place whose On tap is open (null when closed)
        public string OpenPoiId { get; private set; }
        public OnTapSettings Settings => _settings ?? new OnTapSettings();
        public OnTapRow Row { get; private set; }

        // An action a press ran (its key, whether it ran): the tests' and the study's view of the flow
        public event Action<string, bool> Ran;

        // The session's host, attached on first use
        public static OnTapHost Of(WallSession session)
        {
            if (session == null) return null;
            var host = session.GetComponent<OnTapHost>();
            if (host == null) host = session.gameObject.AddComponent<OnTapHost>();
            host.Bind(session);
            return host;
        }

        // The open On tap of the scene's wall (the media slot's action reaches it), else null
        public static OnTapHost Current
        {
            get
            {
                var host = FindFirstObjectByType<OnTapHost>();
                return host != null && host.View != null ? host : null;
            }
        }

        // A tap on the place `poiId`'s marker: true when On tap took it (opened, or closed on a second tap); false = the caller selects
        public static bool Tap(WallSession session, string poiId)
        {
            if (Actions == null || session == null || string.IsNullOrEmpty(poiId)) return false;
            return Of(session).TapPlace(poiId);
        }

        // The media slot (OnTapRule.MediaSlot): On tap registers it in the app's registry; it opens or closes the open On tap's kinds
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

        // - over everything on the wall (OT-67): the other places' markers (world canvases, order 0) never draw over it; its document's
        //   renderer comes a frame after the panel, so it is kept here
        private void LateUpdate()
        {
            if (Panel == null) return;
            foreach (var r in Panel.GetComponentsInChildren<Renderer>())
                if (r.sortingOrder != SortingOrder) r.sortingOrder = SortingOrder;
        }

        // - the card opened (About, a medium, a result row): On tap gives way to it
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

        // Open On tap on `poiId`: false when the place offers no button (no card: the caller selects it, its card's own state)
        public bool Open(string poiId)
        {
            var registry = Actions?.Invoke();
            var poi = _session != null ? _session.Config?.pois?.FirstOrDefault(p => p != null && p.id == poiId) : null;
            if (registry == null || poi == null) return false;
            var place = new OnTapPlace { Id = poiId, Card = poi.card?.blocks != null && poi.card.blocks.Count > 0 };
            var row = OnTapRule.Buttons(place, Settings, registry);
            if (row.Buttons.Count == 0) return false;
            var kinds = row.Buttons.FirstOrDefault(b => b.Slot && b.Media != null)?.Media ?? new List<TapButton>();
            // - the card closes first (a place tapped while its card is open): one look open at a time
            if (SelectionEventBus.CurrentPoiId != null) SelectionEventBus.Clear();
            Close(false);
            var plan = Plan();
            var view = new OnTapView(OnTapPlaceWords.Of(_session, poiId, AppWords.Language), row.Buttons, kinds, plan[OnTapComposeRule.Body] == "balloon");
            var panel = WallPanelView.Make(_session, poiId, WorldClasses.Panel, () => Settings.world, view.Content);
            if (panel == null) return false;
            // - its line's shape from the plan (the recipe's Line: a soft S "string" by default), the same as the card on the wall (WP-106)
            panel.LineKind = plan[OnTapComposeRule.Line] is string line && line != "" ? line : panel.LineKind;
            view.Attach(panel);
            (View, Panel, OpenPoiId, Row) = (view, panel, poiId, row);
            view.Pressed += a => Press(place, a);
            var save = registry.Find("save");
            if (save != null && view.Button("save") != null) view.SetSaved(ActionRegistry.LabelNow(save, place.Context()) != "");
            // - OT-39: the line draws from the marker (--ts-duration-draw; Reduce: at once, the panel fades in); the float enters once the
            //   line has reached it (the Lab's entrance after the draw), hidden until then so it never shows a frame before its entrance
            float draw = 0f;
            if (panel.Line != null)
            {
                draw = ThemeController.Motion != MotionLevel.Reduced && ThemeController.TryResolverFor(view, out var theme)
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

        // The plan on this phone now (the app's Recipe and Compose cells on the style and mode it wears): its body picks the view
        // (Balloon: the bunch; any other: the panel); the parts the view does not draw yet are carried by the plan alone
        public TapPlan Plan() =>
            OnTapComposeRule.PlanFor(Settings, StyleRecipe, ThemeController.Theme, ThemeController.CurrentMode, "", new TapEnv(Screen.width > 0 ? Screen.width : 390, true));

        // - read at each open (the theme's tables are cached by ThemeController): no static state of its own
        private static IReadOnlyDictionary<string, string> StyleRecipe =>
            OnTapComposeRule.StyleRecipeOf(ThemeController.TableOf(ThemeController.Load(ThemeController.DefaultThemeKey)));

        // The settings changed (the Editor's live push): the open On tap opens again on the same place with them, the next frame (its
        // panel is destroyed at the end of this one)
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

        // OT-39: the float arrives by its look's entrance from its anchor (the panel's foot, where its line comes in), its buttons pop in one
        // after another; the style's motion form decides (UiEffects: Reduce = a fade, still = at once)
        private static void Enter(OnTapView view)
        {
            string pick = view.Balloon ? "bounce_anchor" : "rise";
            UiEffects.Enter(view, EffectRoles.EnterPanel, pick, pivot: new Vector2(0.5f, 1f));
            for (int i = 0; i < view.Buttons.Count; i++) UiEffects.Enter(view.Buttons[i], EffectRoles.EnterList, view.Balloon ? "bounce_in" : "rise", i + 1);
        }

        private void Press(OnTapPlace place, string action)
        {
            var registry = Actions?.Invoke();
            var b = Row?.Buttons.FirstOrDefault(x => x.Action == action) ?? Row?.Buttons.SelectMany(x => x.Media ?? new List<TapButton>()).FirstOrDefault(x => x.Action == action);
            // - the media slot's chooser opens in place (the view did it): nothing to run
            if (b != null && b.Slot && b.Media != null && b.Media.Count > 0 && action == OnTapRule.MediaSlotKey)
            {
                Ran?.Invoke(action, true);
                return;
            }
            bool ran = registry != null && registry.Run(action, place.Context());
            Ran?.Invoke(action, ran);
            var def = registry?.Find(action);
            if (action == "save" && def != null && View != null) View.SetSaved(ActionRegistry.LabelNow(def, place.Context()) != "");
            if (def != null && !def.Stays) Close();
        }

        // Close On tap: its exit back toward the marker, then the panel goes (seen = false: at once)
        public void Close(bool seen = true)
        {
            var view = View;
            var panel = Panel;
            (View, Panel, OpenPoiId, Row) = (null, null, null, null);
            if (panel == null) return;
            if (!seen || view == null || !isActiveAndEnabled)
            {
                Destroy(panel.gameObject);
                return;
            }
            view.pickingMode = PickingMode.Ignore;
            view.SetEnabled(false);
            UiEffects.Leave(view, EffectRoles.EnterPanel, view.Balloon ? "bounce_anchor" : "rise", new Vector2(0.5f, 1f));
            StartCoroutine(Gone(panel, view.Content));
        }

        // - one panel per place (D8): a client that took the panel during the leave (the card on the wall, On tap > Guide) keeps it
        private static IEnumerator Gone(WallPanelView panel, IWallPanelContent content)
        {
            yield return new WaitForSecondsRealtime(LeaveS);
            if (panel != null && panel.Content == content) Destroy(panel.gameObject);
        }
    }
}
