// The screens host: the router's views; Back asks inner steps first.
// IScreenLeave: a screen whose words leave before the view itself; the card gallery on the wall is a Back step of its own (U-MD11).
// HideUnderPages keeps the world's aids document (an item page on the wall uses its bar; a screen page's ground covers it).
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
    public interface IScreenLeave
    {
        void Leave(System.Action then);
    }

    public sealed class AppScreensHost : MonoBehaviour
    {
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
        public VisualElement PagesLayer { get; private set; }
        public VisualElement OverlaysLayer { get; private set; }
        public VisualElement NoticesLayer { get; private set; }
        public VisualElement EntryLayer { get; private set; }
        public VisualElement View => _view;
        public bool Covering => _ground != null && _ground.ClassListContains(GroundOnClass);

        public static AppScreensHost Make()
        {
            var any = FindAnyObjectByType<UIDocument>();
            if (any == null || any.panelSettings == null || AppScreens.Router == null) return null;
            foreach (var old in FindObjectsByType<AppScreensHost>(FindObjectsSortMode.None)) Destroy(old.gameObject);
            var go = new GameObject("AppScreensDocument");
            go.SetActive(false);
            DontDestroyOnLoad(go);
            var host = go.AddComponent<AppScreensHost>();
            host._document = go.AddComponent<UIDocument>();
            host._document.panelSettings = any.panelSettings;
            ScreenStack.Seat(host._document, ScreenStackId.Pages);
            go.SetActive(true);
            host.Build();
            return host;
        }

        private void Build()
        {
            var root = _document.rootVisualElement;
            root.pickingMode = PickingMode.Ignore;
            root.AddToClassList(RootClass);
            root.StretchToParentSize();
            ThemeController.Apply(root);
            AppGlassHost.Attach(root, LayerClass);
            // the ground: the kit's page frame as it is (TsScreen, its ground), shown while a screen covers the wall
            _ground = Ground(false);
            _ground.pickingMode = PickingMode.Position;
            _document.rootVisualElement.Add(_ground);
            _screens = Layer(LayerClass);
            PagesLayer = Layer(LayerClass);
            OverlaysLayer = Layer(LayerClass);
            NoticesLayer = Layer(LayerClass);
            EntryLayer = Layer(LayerClass);
            AppScreens.Router.Changed += OnChanged;
            AppScreens.Router.InnerBack = () => Helpers.Back() || QuestionBack() || PathPage.BackInsideHere() || WorldStage.Current?.ReturnLaid() == true || GalleryOffTheWall() || LastSteps();
            AppFormatHost.Apply();
        }

        private VisualElement Layer(string cls)
        {
            var layer = new VisualElement { pickingMode = PickingMode.Ignore };
            layer.AddToClassList(cls);
            layer.StretchToParentSize();
            _document.rootVisualElement.Add(layer);
            return layer;
        }

        // The ground: the kit's page frame filling the screen, shown or not
        private static VisualElement Ground(bool shown)
        {
            var ground = new TsScreen { pickingMode = PickingMode.Ignore };
            ground.AddToClassList(GroundClass);
            ground.StretchToParentSize();
            ShowGround(ground, shown);
            return ground;
        }

        private static void ShowGround(VisualElement ground, bool shown)
        {
            ground.EnableInClassList(GroundOnClass, shown);
            ground.style.display = shown ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private void OnDestroy()
        {
            if (AppScreens.Router != null)
            {
                AppScreens.Router.Changed -= OnChanged;
                AppScreens.Router.InnerBack = null;
            }
            if (_sheet != null) _sheet.StopChanged -= OnCardStop;
            _media?.Dispose();
        }

        public void UseWall(WallSession session)
        {
            _wall = session;
            _card = FindFirstObjectByType<PoiCardHost>();
            HookCard();
            _media?.Dispose();
            _media = AppMediaHost.LinkPath(session, AppScreens.Router, PagesLayer, _card, HideUnderPages);
        }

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
            foreach (var c in FindObjectsByType<Canvas>(FindObjectsSortMode.None))
                if (c.enabled && c.isRootCanvas && c.renderMode == RenderMode.WorldSpace) { c.enabled = false; _canvases.Add(c); }
            var root = _document.rootVisualElement;
            foreach (var e in root.Children().ToList())
                if (e != PagesLayer && e != OverlaysLayer && e != NoticesLayer && e != EntryLayer && !(e is PathListView)) Hide(e);
            foreach (var doc in FindObjectsByType<UIDocument>(FindObjectsSortMode.None))
                if (doc != _document && doc.rootVisualElement != null && doc.name != WorldLayer.WorldDocumentName && Under(doc)) Hide(doc.rootVisualElement);
        }

        private bool Under(UIDocument doc)
        {
            var own = _document.panelSettings;
            var its = doc.panelSettings;
            if (its == null || its.renderMode == PanelRenderMode.WorldSpace || its.targetTexture != null) return false;
            return its == own ? doc.sortingOrder < _document.sortingOrder : its.sortingOrder < own.sortingOrder;
        }

        private readonly List<(VisualElement Element, StyleEnum<Visibility> Was, StyleFloat WasOpacity)> _hidden = new();
        private readonly List<Canvas> _canvases = new();

        private void Hide(VisualElement e)
        {
            _hidden.Add((e, e.style.visibility, e.style.opacity));
            e.style.visibility = Visibility.Hidden;
            e.style.opacity = 0f;
        }

        public void Cover() => ShowGround(_ground, true);

        public void Redraw(string key)
        {
            if (AppScreens.Router.View != key) return;
            _viewKey = "";
            Show(key, false);
        }

        private void Update()
        {
            if (_sheet == null && _wall != null && Time.frameCount % FindEvery == 0)
            {
                if (_card == null) _card = FindFirstObjectByType<PoiCardHost>();
                HookCard();
            }
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) PressBack();
        }

        public void PressBack()
        {
            var shows = _wall != null ? GuideTourHost.Of(_wall)?.Shows : null;
            if (shows != null && shows.Playing) shows.Stop();
            if (AppScreens.Router.Back() == null) ToBackground();
        }

        private static bool LastSteps()
        {
            var path = AppScreens.Router.State.History;
            if (path.Count < 2) return PathPage.BackLastShown();
            return path[path.Count - 1].Screen == AppScreens.Router.View && PathPage.BackLastHere();
        }

        private static bool QuestionBack()
        {
            var main = MainScreenHost.Current;
            return main != null && main.ArPop.CloseQuestion();
        }

        private static bool GalleryOffTheWall() => MediaPageMount.Current?.View.IsOpen != true && MediaGalleryMount.Current?.ToScreen() == true;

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

        private void OnCardStop(SheetStopRule.Stop stop)
        {
            var router = AppScreens.Router;
            router.SheetTo(StopName(stop));
            var path = router.State.History;
            if (stop == SheetStopRule.Stop.Dismissed && path.Count >= 2 && path[1].Kind == CardPath.Kind) router.ClosePath();
        }

        public static string StopName(SheetStopRule.Stop stop) =>
            stop == SheetStopRule.Stop.Peek ? RouterRule.Peek : stop == SheetStopRule.Stop.Half ? RouterRule.Half
            : stop == SheetStopRule.Stop.Full ? RouterRule.Full : RouterRule.Closed;

        private void OnChanged(RouterChange change)
        {
            if (change.Kind == "screen") Show(change.To, true);
        }

        private void Show(string key, bool moving)
        {
            if (key == _viewKey) return;
            _viewKey = key;
            var old = _view;
            _view = null;
            bool wall = key == RouterRule.Main;
            bool covered = Covering;
            ShowGround(_ground, !wall);
            if (old != null)
            {
                old.pickingMode = PickingMode.Ignore;
                if (moving) Leave(old, wall && covered);
                else old.RemoveFromHierarchy();
            }
            if (wall) return;
            _view = AppScreens.Views.TryGetValue(key, out var make) && make != null ? make() : new VisualElement();
            _view.AddToClassList(ViewClass);
            _view.StretchToParentSize();
            _screens.Add(_view);
            if (moving && old != null) UiMotion.Enter(_view, EnterPreset);
        }

        private void Leave(VisualElement old, bool clearing)
        {
            VisualElement ground = null;
            if (clearing)
            {
                ground = Ground(true);
                ground.AddToClassList(GroundLeavingClass);
                Root.Insert(Root.IndexOf(_ground) + 1, ground);
            }
            System.Action clear = () =>
            {
                UiMotion.Exit(old, ExitPreset);
                if (ground != null) UiMotion.Exit(ground, ExitPreset);
            };
            if (UiMotion.Plays(old, MotionRule.Transition) && old is IScreenLeave staged) staged.Leave(clear);
            else clear();
        }

        public EntryPageView EntryPage { get; private set; }

        public void ShowEntry(EntryPageView page, bool entering = true)
        {
            var old = EntryPage;
            EntryPage = page;
            EntryLayer.Insert(old != null && old.parent == EntryLayer ? EntryLayer.IndexOf(old) : 0, page);
            if (old != null) LeaveEntry(old);
            if (entering) page.PlayEntrance();
        }

        public void ClearEntry()
        {
            var old = EntryPage;
            EntryPage = null;
            if (old != null) LeaveEntry(old);
        }

        public static void LeaveEntry(VisualElement old)
        {
            old.Query<VisualElement>().ForEach(e => e.pickingMode = PickingMode.Ignore);
            UiMotion.Exit(old, ExitPreset);
        }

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
