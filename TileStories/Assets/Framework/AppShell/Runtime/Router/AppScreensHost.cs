using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using TileStories.Card;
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
    // (0-2), kept across scenes. Its root is a marked app root (theme, look, format). Layers: screens, overlays, notices, entry. While the
    // router's screen is not the wall's, an opaque ground covers the wall and takes every tap (the wall's documents and its markers
    // get none); on the wall's screen nothing here picks. A view enters and leaves through UiMotion: a leaving view's words go first
    // (IScreenLeave), then the view fades, and on the way to the wall the ground clears with it; under Calm and Reduce Motion it all
    // goes at once. The card's sheet tells the router its stop; Android's back (the escape key) asks the router, and with nothing to go back to the app goes to the background.
    public sealed class AppScreensHost : MonoBehaviour
    {
        public const int SortingOrder = 10;
        public const string RootClass = "app-screens", GroundClass = "app-screens__ground", GroundOnClass = "app-screens__ground--on";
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

        public VisualElement Root => _document != null ? _document.rootVisualElement : null;
        public VisualElement ScreensLayer => _screens;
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
            OverlaysLayer = Layer(LayerClass);
            NoticesLayer = Layer(LayerClass);
            EntryLayer = Layer(LayerClass);
            AppScreens.Router.Changed += OnChanged;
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
            if (AppScreens.Router != null) AppScreens.Router.Changed -= OnChanged;
            if (_sheet != null) _sheet.StopChanged -= OnCardStop;
        }

        // The wall scene in use: its card tells the router its stop
        public void UseWall(WallSession session)
        {
            _wall = session;
            _card = FindFirstObjectByType<PoiCardHost>();
            HookCard();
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
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame && AppScreens.Router.Back() == null) ToBackground();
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

        private void OnCardStop(SheetStopRule.Stop stop) => AppScreens.Router.SheetTo(StopName(stop));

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
