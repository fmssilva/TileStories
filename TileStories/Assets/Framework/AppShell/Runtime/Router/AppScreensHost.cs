using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Guide;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.AppShell
{
    // A screen's view whose words leave before the view itself does (Start: the words leave, the picture clears, the wall is there)
    public interface IScreenLeave
    {
        // Play the words' exit, then call `then`
        void Leave(System.Action then);
    }

    // The app's screens on one boot-made UIDocument over the wall's.
    // The app's screens on one boot-made UIDocument over the wall's: three layers, each view made lazily by key.
    // Made at the first wall scene's load on the scene's own PanelSettings (no scene edit), sort order 10 over the wall's documents
    // (0-2), kept across scenes. Its root is a marked app root (theme, look, format). Layers: screens, pages (Media's item page over the
    // wall, MD-583), overlays, notices, entry. While the
    // router's screen is not the wall's, an opaque ground covers the wall and takes every tap (the wall's documents and its markers
    // get none); on the wall's screen nothing here picks. A view enters and leaves through UiMotion: a leaving view's words go first
    // (IScreenLeave), then the view fades, and on the way to the wall the ground clears with it; under Calm and Reduce Motion it all
    // goes at once. The card's sheet tells the router its stop; Android's back (the escape key) asks the router, and with nothing to go back to the app goes to the background.
    public sealed class AppScreensHost : MonoBehaviour
    {
        public const int SortingOrder = 10;
        public const string RootClass = "app-screens", GroundClass = "app-screens__ground", GroundOnClass = "app-screens__ground--shown";
        public const string LayerClass = "app-screens__layer", ViewClass = "app-screens__view";
        public const string GroundLeavingClass = "app-screens__ground--leaving";
        public const string EnterPreset = "fade", ExitPreset = "exit_fade";

        private UIDocument _document;
        private VisualElement _ground, _screens;
        private VisualElement _view;
        private string _viewKey = "";
        private const int FindEvery = 30;
        private WallSession _wall;
        private PoiCardHost _card;
        private PoiCardSheetView _sheet;
        private System.IDisposable _media;

        public VisualElement Root => _document != null ? _document.rootVisualElement : null;
        public VisualElement ScreensLayer => _screens;
        // The domains' pages over the wall (Media's item page): over the screens, under the overlays; only its pages pick
        public VisualElement PagesLayer { get; private set; }
        public VisualElement OverlaysLayer { get; private set; }
        // The system notices' layer (AppNoticesHost's dock): over the overlays, under the first pages; only its notices pick
        public VisualElement NoticesLayer { get; private set; }
        public VisualElement EntryLayer { get; private set; }
        // The view showing now (null on the wall's screen) and whether the wall is covered
        public VisualElement View => _view;
        public bool Covering => _ground != null && _ground.ClassListContains(GroundOnClass);

        // Make the host on the PanelSettings of any document the scene has; null when the scene has none
        public static AppScreensHost Make()
        {
            var any = FindAnyObjectByType<UIDocument>();
            if (any == null || any.panelSettings == null || AppScreens.Router == null) return null;
            // - one host: one an earlier boot made (it outlives scenes) goes, with whatever its layers still showed
            foreach (var old in FindObjectsByType<AppScreensHost>(FindObjectsSortMode.None)) Destroy(old.gameObject);
            var go = new GameObject("AppScreensDocument");
            go.SetActive(false);
            DontDestroyOnLoad(go);
            var host = go.AddComponent<AppScreensHost>();
            host._document = go.AddComponent<UIDocument>();
            host._document.panelSettings = any.panelSettings;
            host._document.sortingOrder = SortingOrder;
            go.SetActive(true);
            host.Build();
            return host;
        }

        private void Build()
        {
            var root = _document.rootVisualElement;
            root.pickingMode = PickingMode.Ignore;
            root.AddToClassList(RootClass);
            ThemeController.Apply(root);
            _ground = Layer(GroundClass);
            _ground.pickingMode = PickingMode.Position;
            _screens = Layer(LayerClass);
            PagesLayer = Layer(LayerClass);
            OverlaysLayer = Layer(LayerClass);
            NoticesLayer = Layer(LayerClass);
            EntryLayer = Layer(LayerClass);
            AppScreens.Router.Changed += OnChanged;
            // - the one reader of the Back key (Q2): the card's host reads it only where no owner does
            AppScreens.Router.OwnsBackKey = true;
            AppScreens.Router.InnerBack = CardInnerBack;
            AppFormatHost.Apply();
        }

        private VisualElement Layer(string cls)
        {
            var layer = new VisualElement { pickingMode = PickingMode.Ignore };
            layer.AddToClassList(cls);
            _document.rootVisualElement.Add(layer);
            return layer;
        }

        private void OnDestroy()
        {
            if (AppScreens.Router != null)
            {
                AppScreens.Router.Changed -= OnChanged;
                AppScreens.Router.OwnsBackKey = false;
                AppScreens.Router.InnerBack = null;
            }
            if (_sheet != null) _sheet.StopChanged -= OnCardStop;
            _media?.Dispose();
        }

        // The wall scene in use: its card tells the router its stop
        public void UseWall(WallSession session)
        {
            _wall = session;
            _card = FindFirstObjectByType<PoiCardHost>();
            HookCard();
            // - Media's pages on the app's path (MD-546): one link per wall session
            _media?.Dispose();
            _media = AppMediaHost.LinkPath(session, AppScreens.Router, PagesLayer, _card, HideUnderPages);
        }

        // A page on the pages layer covers the app (MD-583, U-MD6b-3): every part of this document but the pages and the layers over them
        // (the ground, the main chrome, the screens, and what the mascot hangs on the root: Azu on the card, the AR pop, Azu in the world,
        // the mascot's jump), every screen-space document drawn under this one (the card, the time control, search, the tour step) and the
        // wall's markers step out of sight; only the wall and the camera stay behind the page's glass. The path list a page's head opens stays (it lives on the
        // root, over the page). Off = each comes back as it was.
        public void HideUnderPages(bool on)
        {
            foreach (var (e, was, wasOpacity) in _hidden)
            {
                e.style.visibility = was;
                e.style.opacity = wasOpacity;
            }
            _hidden.Clear();
            foreach (var c in _canvases) if (c != null) c.enabled = true;
            _canvases.Clear();
            if (!on) return;
            // - the wall's markers (their world-space canvases: the symbol, its rings, the place's name) leave the camera's picture too
            foreach (var c in FindObjectsByType<Canvas>(FindObjectsSortMode.None))
                if (c.enabled && c.isRootCanvas && c.renderMode == RenderMode.WorldSpace) { c.enabled = false; _canvases.Add(c); }
            var root = _document.rootVisualElement;
            foreach (var e in root.Children().ToList())
                if (e != PagesLayer && e != OverlaysLayer && e != NoticesLayer && e != EntryLayer && !(e is PathListView)) Hide(e);
            foreach (var doc in FindObjectsByType<UIDocument>(FindObjectsSortMode.None))
                if (doc != _document && doc.rootVisualElement != null && Under(doc)) Hide(doc.rootVisualElement);
        }

        // A screen-space document drawn under this one: on the same panel, a lower sorting order; on another panel, a lower panel
        private bool Under(UIDocument doc)
        {
            var own = _document.panelSettings;
            var its = doc.panelSettings;
            if (its == null || its.renderMode == PanelRenderMode.WorldSpace || its.targetTexture != null) return false;
            return its == own ? doc.sortingOrder < _document.sortingOrder : its.sortingOrder < own.sortingOrder;
        }

        private readonly List<(VisualElement Element, StyleEnum<Visibility> Was, StyleFloat WasOpacity)> _hidden = new();
        private readonly List<Canvas> _canvases = new();

        // - out of sight and out of reach: hidden (no taps), and clear (a child that sets its own visibility still draws nothing)
        private void Hide(VisualElement e)
        {
            _hidden.Add((e, e.style.visibility, e.style.opacity));
            e.style.visibility = Visibility.Hidden;
            e.style.opacity = 0f;
        }

        // Cover the wall with the page's ground before the first view shows (the launch reads its data under it)
        public void Cover() => _ground.EnableInClassList(GroundOnClass, true);

        // Draw the screen `key` again from its factory (a setting changed under it)
        public void Redraw(string key)
        {
            if (AppScreens.Router.View != key) return;
            _viewKey = "";
            Show(key, false);
        }

        private void Update()
        {
            // - the card's host and its sheet come up after the scene's load: looked for now and then until hooked
            if (_sheet == null && _wall != null && Time.frameCount % FindEvery == 0)
            {
                if (_card == null) _card = FindFirstObjectByType<PoiCardHost>();
                HookCard();
            }
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) PressBack();
        }

        // The system Back (Android's key arrives as Escape): the visitor's Back ends a show the guide plays first (DC-199), then the router
        // walks back (MD-548); with nothing to go back to the app goes to the background
        public void PressBack()
        {
            var shows = _wall != null ? GuideTourHost.Of(_wall)?.Shows : null;
            if (shows != null && shows.Playing) shows.Stop();
            if (KeyKeptByCard()) return;
            if (AppScreens.Router.Back() == null) ToBackground();
        }

        // The wall's Back Button = None: the system key leaves the open card and its pages as they are (its ‹ still goes back)
        private bool KeyKeptByCard()
        {
            if (_sheet == null || !_sheet.IsOpen || _card == null || _sheet.BackStepsDown || AppScreens.Router.State.Overlays.Count > 0) return false;
            string card = CardPath.AddressOf(_card.ShownPoiId), here = AppScreens.Router.Here;
            return here == "" || here == card || here.StartsWith(card + "/");
        }

        // The shown card's own steps (Q1): only when the path's page on screen is this card -- its menu, an open row, Full → Half → Peek,
        // then the root card closes as its X does (with its question while the guide talks); a card further up the path goes back a line
        private bool CardInnerBack()
        {
            if (_sheet == null || !_sheet.IsOpen || _card == null) return false;
            var path = AppScreens.Router.State.History;
            if (path.Count < 2) return _sheet.Back();
            var shown = path[path.Count - 1];
            if (AppScreens.Router.View != shown.Screen || shown.Address != CardPath.AddressOf(_card.ShownPoiId)) return false;
            return _sheet.InnerBack(path.Count == 2);
        }

        // The app has the focus again (back from the phone's Settings): the launch reads the camera's permission again
        private void OnApplicationFocus(bool focused)
        {
            if (focused) AppLaunchHost.BackFromSettings();
        }

        private void HookCard()
        {
            if (_card == null || _card.Sheet == null || _card.Sheet == _sheet) return;
            if (_sheet != null) _sheet.StopChanged -= OnCardStop;
            _sheet = _card.Sheet;
            _sheet.StopChanged += OnCardStop;
        }

        // The card's stop to the router; the card closed (its X, Back at Peek, a tap outside: whatever closed it) ends a path it started (Q5)
        private void OnCardStop(SheetStopRule.Stop stop)
        {
            var router = AppScreens.Router;
            router.SheetTo(StopName(stop));
            var path = router.State.History;
            if (stop == SheetStopRule.Stop.Dismissed && path.Count >= 2 && path[1].Kind == CardPath.Kind) router.ClosePath();
        }

        // The card sheet's stop as the router names it
        public static string StopName(SheetStopRule.Stop stop) =>
            stop == SheetStopRule.Stop.Peek ? RouterRule.Peek : stop == SheetStopRule.Stop.Half ? RouterRule.Half
            : stop == SheetStopRule.Stop.Full ? RouterRule.Full : RouterRule.Closed;

        private void OnChanged(RouterChange change)
        {
            if (change.Kind == "screen") Show(change.To, true);
        }

        // Show the screen `key`: the wall's own (nothing here), or its view over the ground
        private void Show(string key, bool moving)
        {
            if (key == _viewKey) return;
            _viewKey = key;
            var old = _view;
            _view = null;
            bool wall = key == RouterRule.Main;
            bool covered = Covering;
            _ground.EnableInClassList(GroundOnClass, !wall);
            if (old != null)
            {
                old.pickingMode = PickingMode.Ignore;
                if (moving) Leave(old, wall && covered);
                else old.RemoveFromHierarchy();
            }
            if (wall) return;
            _view = AppScreens.Views.TryGetValue(key, out var make) && make != null ? make() : new VisualElement();
            _view.AddToClassList(ViewClass);
            _screens.Add(_view);
            if (moving && old != null) UiMotion.Enter(_view, EnterPreset);
        }

        // The view `old` leaves: its words first (IScreenLeave), then the view fades; `clearing`: a stand-in for the ground fades
        // with it (the wall shows through). At once under Calm and Reduce Motion (the still floor)
        private void Leave(VisualElement old, bool clearing)
        {
            EffectForm? floor = ThemeController.Motion == MotionLevel.Follow ? (EffectForm?)null : EffectForm.Still;
            VisualElement ground = null;
            if (clearing)
            {
                ground = new VisualElement { pickingMode = PickingMode.Ignore };
                ground.AddToClassList(GroundClass);
                ground.AddToClassList(GroundOnClass);
                ground.AddToClassList(GroundLeavingClass);
                Root.Insert(Root.IndexOf(_ground) + 1, ground);
            }
            System.Action clear = () =>
            {
                UiMotion.Exit(old, ExitPreset, floor: floor);
                if (ground != null) UiMotion.Exit(ground, ExitPreset, floor: floor);
            };
            if (floor == null && old is IScreenLeave staged) staged.Leave(clear);
            else clear();
        }

        // The entry page showing now on the entry layer (the consent, the privacy sheet, a first page), null when none
        public EntryPageView EntryPage { get; private set; }

        // Show `page` on the entry layer, over the screens: its ground at once, its parts entering. The page it replaces fades out
        // over it (Yes → Hello); entering: false shows it still (a redraw, Calm and Reduce Motion play no entrance anyway)
        public void ShowEntry(EntryPageView page, bool entering = true)
        {
            var old = EntryPage;
            EntryPage = page;
            // - under the page it replaces (which fades over it), under a sheet open over the pages (the privacy sheet)
            EntryLayer.Insert(old != null && old.parent == EntryLayer ? EntryLayer.IndexOf(old) : 0, page);
            if (old != null) LeaveEntry(old);
            if (entering) page.PlayEntrance();
        }

        // The entry layer empties: the last page fades away and the screen under it shows (the wall)
        public void ClearEntry()
        {
            var old = EntryPage;
            EntryPage = null;
            if (old != null) LeaveEntry(old);
        }

        // A page of the entry layer leaves: it takes no more taps and fades away over what is under it (at once under Calm and Reduce)
        public static void LeaveEntry(VisualElement old)
        {
            // - a leaving page takes no more taps (its buttons over the next page while it fades)
            old.Query<VisualElement>().ForEach(e => e.pickingMode = PickingMode.Ignore);
            EffectForm? floor = ThemeController.Motion == MotionLevel.Follow ? (EffectForm?)null : EffectForm.Still;
            UiMotion.Exit(old, ExitPreset, floor: floor);
        }

        // Nothing to go back to: Android sends the app to the background (the Editor and other platforms do nothing)
        private static void ToBackground()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
                activity.Call<bool>("moveTaskToBack", true);
#endif
        }
    }
}
