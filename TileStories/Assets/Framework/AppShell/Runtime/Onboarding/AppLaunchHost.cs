using System.Collections;
using System.Collections.Generic;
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
    // The app's launch: Start, its button or its hold, the consent, the first pages, then the wall.
    // The app's launch: after the first wall scene loads, AppFlowRule.Launch decides Start, its button or its hold, then the wall.
    // One launch per run of the app (AppBoot arms it). The host covers the wall at once, reads the wall's app/screens.json, builds the
    // rule's config and state (the visitor's memory from the guidance slice: the visits, the first pages; the consent's answer from
    // the study's session) and applies the rule's changes to the router. A first run shows Start with its button (StartGo); a later
    // launch is the loading screen: it hands over when its hold has passed and the wall's data is read (Hold). Start handing over
    // goes home (the wall), and the entry layer covers it with the consent's page when it is due (the metrics on, never answered),
    // then the first pages the run names (Hello; Choose is off and the camera counts as allowed until M2b3); the pages' end writes the
    // memory and the entry layer clears onto the wall. Under the Wall preset nothing shows and nothing is written.
    public static class AppLaunchHost
    {
        public const string HelloPage = "hello";

        private static AppFlowState _state;
        private static AppFlowConfig _config;
        private static AppScreensHost _host;
        private static bool _launched;
        private static AppScreensSettings _settings;
        private static WallSession _wall;
        // The hold now waited for (a replay ends the one before it)
        private static int _hold;
        // The last yes was a child's (the guardian's consent and the child's assent): the study forgets who said yes at a No, the
        // privacy sheet's On after it runs the child's steps again (finding F5)
        private static bool _wasChild;
        // The privacy sheet open over the entry pages (null when closed)
        private static PrivacyView _privacy;

        // The launch's state (the tests read the run and the consent)
        public static AppFlowState State => _state;
        public static AppScreensHost Host => _host;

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
            _wasChild = false;
            _privacy = null;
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
            _wasChild = false;
            _privacy = null;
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
                // - a scene loaded on the wall never keeps an entry page a launch before it left (the host outlives scenes)
                ClearPages();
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
            // - nothing of the screen resumes: a new launch starts with no entry page
            ClearPages();
            var set = AppScreens.Current;
            _config = new AppFlowConfig
            {
                Start = _settings.start, Onboarding = _settings.onboarding, PagesOn = true, MetricsOn = AppConsent.MetricsOn,
                Screens = set.Screens, Overlays = set.Overlays, Sections = set.Sections,
            };
            // - Choose is M2b3's: its entry Off (the camera's page is skipped by the phone's Allowed below)
            int choose = _config.Pages.FindIndex(p => p.Page == "choose");
            if (choose >= 0) _config.Pages[choose] = new FirstPage(_config.Pages[choose].Id, _config.Pages[choose].Page, false);
            _state = new AppFlowState { Router = AppScreens.Router.State, Visitor = ReadMemory(store), Consent = ConsentWord() };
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
            Apply();
        }

        // A later launch's hold has passed and the wall's data is read
        public static void Hold()
        {
            if (_state == null) return;
            AppFlowRule.Hold(_state, _config);
            Apply();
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

        // The entry layer emptied at once (no page, no privacy sheet)
        private static void ClearPages()
        {
            ClosePrivacy();
            if (_host != null) _host.ClearEntry();
        }

        // The consent's answer as the flow keeps it ("" never answered, "yes", "no": the study's session)
        private static string ConsentWord()
        {
            var answer = AppMetrics.Session != null ? AppMetrics.Session.Consent : ConsentAnswer.Unasked;
            return answer == ConsentAnswer.Yes ? "yes" : answer == ConsentAnswer.No ? "no" : "";
        }

        // The rule moved: the memory saved, the router told, the entry layer drawn as the state says
        private static void Apply()
        {
            WriteMemory(DeviceStateStore.Current, _state.Visitor);
            Flush();
            ShowEntry();
        }

        // The entry layer as the state says: the consent's page while it shows, else the first page the run names, else nothing (the
        // wall). A page kind this block does not build yet is passed (none is in the run: Choose is off, the camera allowed)
        private static void ShowEntry()
        {
            if (_host == null || _state == null) return;
            if (_state.ConsentShowing)
            {
                if (!(_host.EntryPage is ConsentView)) _host.ShowEntry(MakeConsent(ConsentFlowRule.First));
                return;
            }
            bool moved = false;
            while (_state.Pages != null && AppFlowRule.PageNow(_state, _config).Page != HelloPage)
            {
                AppFlowRule.Next(_state, _config);
                moved = true;
            }
            if (moved)
            {
                WriteMemory(DeviceStateStore.Current, _state.Visitor);
                Flush();
            }
            if (_state.Pages != null)
            {
                if (!(_host.EntryPage is HelloView)) _host.ShowEntry(MakeHello());
                return;
            }
            _host.ClearEntry();
        }

        // The consent's page at `step`: its answer goes to Answer, More opens the privacy sheet
        public static ConsentView MakeConsent(ConsentStep step)
        {
            var view = new ConsentView(Picture(), AppConsent.AloneAge, AppConsent.StudyOn,
                r => Answer(r.Answer == ConsentAnswer.Yes, r.Who), OpenPrivacy);
            view.ShowStep(step);
            return view;
        }

        // Hello as the run shows it now: the pages' dots, the wall's languages
        public static HelloView MakeHello()
        {
            var view = new HelloView(Picture(), () => PagesNext(false), () => PagesNext(true), PagesSkip);
            var r = _state != null ? _state.Pages : null;
            if (r != null) view.SetProgress(r.I, r.Run.Count);
            var codes = new List<string>();
            foreach (var l in AppProfileHost.Languages().Languages) codes.Add(l.Code);
            view.SetLanguages(codes, AppWords.Language, PickLanguage);
            return view;
        }

        // The consent answered (its page, or the privacy sheet's switch): the study's answer first (a Yes writes `app consent`, then
        // `session start`; a No writes nothing), then the flow; the unprompted manager is told when its host exists (M2a6)
        public static void Answer(bool yes, ConsentWho who)
        {
            if (yes) _wasChild = who == ConsentWho.GuardianAssent;
            AppMetrics.Session?.Answer(yes, who);
            if (_state == null) return;
            if (_state.ConsentShowing || _state.Consent == "") AppFlowRule.ConsentAnswered(_state, yes ? "yes" : "no");
            else _state.Consent = yes ? "yes" : "no";
            ShowEntry();
        }

        // The consent's More: the privacy sheet over the page (Close comes back to the same step)
        public static void OpenPrivacy()
        {
            if (_host == null || _privacy != null) return;
            _privacy = new PrivacyView(Picture(), AppConsent.MetricsOn, AppConsent.StudyOn,
                () => AppMetrics.Session != null && AppMetrics.Session.Consent == ConsentAnswer.Yes, PrivacySwitched, ClosePrivacy);
            _host.EntryLayer.Add(_privacy);
            _privacy.PlayEntrance();
        }

        public static void ClosePrivacy()
        {
            if (_privacy == null) return;
            AppScreensHost.LeaveEntry(_privacy);
            _privacy = null;
        }

        // The privacy sheet's switch. Off: a No (nothing more is written). On: after a child's yes, or with the consent on a child's
        // step, the child's steps again (the guardian, then the child: never an adult's yes); else an adult's yes
        private static void PrivacySwitched(bool on)
        {
            if (!on)
            {
                Answer(false, ConsentWho.None);
                return;
            }
            var consent = _host != null ? _host.EntryPage as ConsentView : null;
            bool child = _wasChild || (consent != null && (consent.Step == ConsentStep.Guardian || consent.Step == ConsentStep.Assent));
            if (!child)
            {
                Answer(true, ConsentWho.Adult);
                return;
            }
            ClosePrivacy();
            if (consent != null) consent.ShowStep(ConsentStep.Guardian);
            else if (_host != null) _host.ShowEntry(MakeConsent(ConsentStep.Guardian));
        }

        // Hello's Let's go (how: Show me how it works, remembered; the walk is Guide's, M5b)
        public static void PagesNext(bool how)
        {
            if (_state == null || _state.Pages == null) return;
            AppFlowRule.Next(_state, _config, how);
            Apply();
        }

        public static void PagesSkip()
        {
            if (_state == null || _state.Pages == null) return;
            AppFlowRule.Skip(_state, _config);
            Apply();
        }

        // The language chip on a page: the visitor's language, every word on the page redrawn at once
        private static void PickLanguage(string code) => AppProfileHost.Service?.Set(ProfileService.Lang, code, ProfileService.SettingsSource);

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
