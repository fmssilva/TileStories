using System.Collections;
using System.Globalization;
using UnityEngine;
using UnityEngine.SceneManagement;
using TileStories.Card;
using TileStories.Data;
using TileStories.Guide;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.AppShell
{
    // The app's launch: Start, its button or its hold, then the wall.
    // The app's launch: after the first wall scene loads, AppFlowRule.Launch decides Start, its button or its hold, then the wall.
    // One launch per run of the app (AppBoot arms it). The host covers the wall at once, reads the wall's app/screens.json, builds the
    // rule's config and state (the visitor's memory from the guidance slice: the visits, the first pages) and applies the rule's
    // changes to the router. A first run shows Start with its button (StartGo); a later launch is the loading screen: it hands over
    // when its hold has passed and the wall's data is read (Hold). This block: the first pages and the consent are off, the camera
    // counts as allowed (the phone's own request still comes at launch). Under the Wall preset nothing shows and nothing is written.
    public static class AppLaunchHost
    {
        private static AppFlowState _state;
        private static AppFlowConfig _config;
        private static AppScreensHost _host;
        private static bool _launched;
        private static AppScreensSettings _settings;
        private static WallSession _wall;
        // The hold now waited for (a replay ends the one before it)
        private static int _hold;

        // The framework's stock tile picture (Start's picture when the wall names none)
        public const string StockPicture = "TileStories/CardMedia/pictures/azulejo_blue";

        // The wall's screens settings as read at launch (the defaults before)
        public static AppScreensSettings Settings => _settings ?? (_settings = new AppScreensSettings());

        // Start shows its button (a first run)
        public static bool StartFirst => _state != null && _state.StartFirst;

        // Arm the launch for this run of the app and hook the scene's load (AppBoot, before the first scene)
        public static void Boot()
        {
            _state = null;
            _config = null;
            _host = null;
            _launched = false;
            _settings = null;
            _wall = null;
            _hold = 0;
            AppScreens.Views[RouterRule.Start] = MakeStart;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        // Back to a fresh domain (StaticState.ResetAll)
        public static void ResetStaticState()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            _state = null;
            _config = null;
            _host = null;
            _launched = false;
            _settings = null;
            _wall = null;
            _hold = 0;
        }

        // Start as it shows now: the wall's settings and picture, its button on a first run
        public static UnityEngine.UIElements.VisualElement MakeStart() => new StartView(Settings.start, StartFirst, Picture(), StartGo);

        // Start's picture: the wall's own (a path under its media folder), else the framework's stock tile picture
        public static Texture2D Picture()
        {
            string path = Settings.start.picture ?? "";
            string root = _wall != null && _wall.Config != null && _wall.Config.card_settings != null ? _wall.Config.card_settings.media_resources_path : "";
            var picture = path != "" && !string.IsNullOrEmpty(root) ? new ResourcesMediaSource(root).Load<Texture2D>(path) : null;
            return picture != null ? picture : Resources.Load<Texture2D>(StockPicture);
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            var session = Object.FindFirstObjectByType<WallSession>();
            if (session == null) return;
            if (_host == null) _host = AppScreensHost.Make();
            if (_host == null) return;
            _wall = session;
            _host.UseWall(session);
            var router = AppScreens.Router;
            if (_launched || AppLaunch.Preset == LaunchPreset.Wall)
            {
                if (router.View == "") router.Go(RouterRule.Main, RouterRule.Closed, true);
                return;
            }
            _launched = true;
            _host.Cover();
            session.StartCoroutine(Launch(session));
        }

        // Read the wall's screens settings, then launch
        private static IEnumerator Launch(WallSession session)
        {
            AppScreensSettings record = null;
            var read = session.Documents.Read(AppShellRegistrations.Screens, r => record = r);
            while (read.MoveNext()) yield return read.Current;
            _settings = record ?? new AppScreensSettings();
            var store = DeviceStateStore.Current;
            Begin(store, _settings);
            if (_state.StartTimer) session.StartCoroutine(HoldThenHandOver(session, _settings.start.hold, ++_hold));
        }

        // The launch itself over a store (the tests' entry): the memory read, the rule asked, its changes applied, the visits saved
        public static void Begin(ICardStateStore store, AppScreensSettings settings)
        {
            _settings = settings ?? new AppScreensSettings();
            var set = AppScreens.Current;
            _config = new AppFlowConfig
            {
                Start = _settings.start, Onboarding = _settings.onboarding, PagesOn = false, MetricsOn = false,
                Screens = set.Screens, Overlays = set.Overlays, Sections = set.Sections,
            };
            _state = new AppFlowState { Router = AppScreens.Router.State, Visitor = ReadMemory(store) };
            bool later = _state.Visitor.Visits > 0;
            AppFlowRule.Launch(_state, _config, later, CameraPermission.Allowed);
            WriteMemory(store, _state.Visitor);
            Flush();
        }

        // Start's button
        public static void StartGo()
        {
            // - Start still fades away after its tap: a second tap is no second hand-over
            if (_state == null || AppScreens.Router.View != RouterRule.Start) return;
            AppFlowRule.StartGo(_state, _config);
            WriteMemory(DeviceStateStore.Current, _state.Visitor);
            Flush();
        }

        // A later launch's hold has passed and the wall's data is read
        public static void Hold()
        {
            if (_state == null) return;
            AppFlowRule.Hold(_state, _config);
            WriteMemory(DeviceStateStore.Current, _state.Visitor);
            Flush();
        }

        // Start again as it would show now (the POI Editor's row demo; first: with its button)
        public static void ShowStartAgain(bool first)
        {
            if (_state == null || _host == null) return;
            _state.StartFirst = first;
            _state.StartTimer = false;
            AppScreens.Router.Go(RouterRule.Start, RouterRule.Closed, true);
            _host.Redraw(RouterRule.Start);
        }

        // The wall's screens settings changed under the running app (the POI Editor's live push): the launch plays again as the next
        // one would. Show Start Off: the wall at once. Else Start, redrawn from the new settings: with its button for a visitor who
        // never passed the first pages, else the loading screen, which holds and hands over
        public static void UseSettings(AppScreensSettings settings)
        {
            if (_state == null || _config == null || _host == null) return;
            _settings = settings ?? new AppScreensSettings();
            _config.Start = _settings.start;
            _config.Onboarding = _settings.onboarding;
            int run = ++_hold;
            if (!_settings.start.on)
            {
                _state.StartTimer = false;
                AppScreens.Router.Go(RouterRule.Main, RouterRule.Closed, true);
                return;
            }
            bool first = _state.Visitor.Pages == null;
            ShowStartAgain(first);
            if (first || _wall == null) return;
            _state.StartTimer = true;
            _wall.StartCoroutine(HoldThenHandOver(_wall, _settings.start.hold, run));
        }

        private static IEnumerator HoldThenHandOver(WallSession session, float hold, int run)
        {
            float until = Time.realtimeSinceStartup + Mathf.Max(0f, hold);
            while (Time.realtimeSinceStartup < until || session.Config == null) yield return null;
            if (run == _hold) Hold();
        }

        // Hand the rule's changes to the router's listeners
        private static void Flush()
        {
            var changes = _state.Changes.ToArray();
            _state.Changes.Clear();
            _state.Events.Clear();
            AppScreens.Router.Raise(changes);
        }

        private static VisitorMemory ReadMemory(ICardStateStore store)
        {
            var m = new VisitorMemory { Visits = Int(store, GuideRegistrations.Visits) };
            if (store.TryGet(GuideRegistrations.PagesVisit, out _))
                m.Pages = new PagesMemory
                {
                    Visit = Int(store, GuideRegistrations.PagesVisit),
                    How = Int(store, GuideRegistrations.PagesHow) == 1,
                    Skipped = Int(store, GuideRegistrations.PagesSkipped) == 1,
                };
            return m;
        }

        private static void WriteMemory(ICardStateStore store, VisitorMemory m)
        {
            store.Set(GuideRegistrations.Visits, m.Visits.ToString(CultureInfo.InvariantCulture));
            if (m.Pages == null) return;
            store.Set(GuideRegistrations.PagesVisit, m.Pages.Visit.ToString(CultureInfo.InvariantCulture));
            store.Set(GuideRegistrations.PagesHow, m.Pages.How ? "1" : "0");
            store.Set(GuideRegistrations.PagesSkipped, m.Pages.Skipped ? "1" : "0");
        }

        private static int Int(ICardStateStore store, string key) =>
            store.TryGet(key, out string v) && int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out int n) ? n : 0;
    }
}
