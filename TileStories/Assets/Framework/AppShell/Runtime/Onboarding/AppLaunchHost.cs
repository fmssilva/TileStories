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
    // The app's launch: Start and its hold, the consent, the first pages, then the wall.
    // The app's launch (round L3g, the entry rethought): after the first wall scene loads, AppFlowRule.Launch decides Start, then the
    // wall. One launch per run of the app (AppBoot arms it). The host covers the wall at once, reads the wall's app/screens.json, builds
    // the rule's config and state (the visitor's memory from the guidance slice: the visits, the first pages; the consent's answer from
    // the study's session) and applies the rule's changes to the router. Start has no button: it hands over by itself once its hold
    // has passed (Hold) and the wall's data is read (Ready). Start handing over goes home (the wall), and the entry layer covers it with
    // the consent's page when it is due (the metrics on, never answered), then the first pages the run names: Choose's look and visit
    // pages, Azu's welcome (Guide me / On my own: AppFlowRule.Entry), the camera's panel while the phone has not allowed it (Turn on
    // the camera -> the phone's request; Continue without camera -> the wall's photo; refused: Continue with the photo, Open Settings).
    // The pages' end writes the memory and the entry layer clears onto the wall. The wall scene's AR session (saved disabled:
    // ARFoundation asks for the camera when its session starts) is enabled at the rule's "ar.start" (the Allow, or Allowed in the phone's
    // Settings) or once the camera is allowed. Under the Wall preset nothing shows, nothing is written, the AR session runs.
    public static class AppLaunchHost
    {
        public const string HelloPage = "hello", ChoosePage = "choose", CameraPage = "camera";
        // Choose's quick icons as an item list (onboarding.quickIcons)
        public static readonly ItemListSpec QuickIconsSpec = new ItemListSpec("Quick icons", ActionScope.App, 3, "icon");
        // The phone's request is out (its answer not back yet)
        private static bool _asking;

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
        // The wall scene's session (null before a wall scene loads)
        public static WallSession Wall => _wall;

        // The framework's stock tile picture (Start's picture when the wall names none)
        public const string StockPicture = "TileStories/CardMedia/pictures/azulejo_blue";

        // The camera's panel shows over the wall now (M2b4's chrome hides the wall's pointers and the guide button under it: the Lab's
        // .gd-panel-up; neither is drawn in Unity yet)
        public static bool CameraPanelUp => _host != null && _host.EntryPage is CameraPageView;

        // The wall's quiet mark is due now (AppFlowRule.NoCamMark; AppNoticesHost docks it); never under the Wall preset
        public static bool NoCamMarkDue => _state != null && _config != null && AppLaunch.Preset != LaunchPreset.Wall && AppFlowRule.NoCamMark(_state, _config);

        // Finding the wall after the Allow (null when none shows)
        public static ScanFrameView Finding { get; private set; }

        // The wall's screens settings as read at launch (the defaults before)
        public static AppScreensSettings Settings => _settings ?? (_settings = new AppScreensSettings());

        // A first run (the pages follow Start)
        public static bool StartFirst => _state != null && _state.StartFirst;

        public static bool WallHome => _state == null || _config == null || AppFlowRule.CameraOn(_state, _config);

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
            OwnPhoto = false;
            _privacy = null;
            _asking = false;
            _shown = "";
            Finding = null;
            AppScreens.Views[RouterRule.Start] = MakeStart;
            AppScreens.Views[RouterRule.Explore] = MakeExplore;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        public static bool OwnPhoto { get; private set; }

        public static void UseWallPhoto(bool on)
        {
            OwnPhoto = on;
            OnNoArChanged();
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
            _asking = false;
            _shown = "";
            Finding = null;
        }

        // Choose's facts at each ask: the wall's onboarding settings, Who's exploring answered, the wall's interests (none yet: the
        // wall's topics are not in Unity's data, so Interests is never offered)
        public static OnboardingFacts Facts() => new OnboardingFacts
        {
            Settings = Settings.onboarding ?? new OnboardingSettings(),
            Asked = _state != null ? _state.Asked : AppProfile.Service != null && AppProfile.Service.Stored().asked,
            WallHasInterests = false,
            Languages = AppProfileHost.Languages().Languages.Count,
        };

        // Explore as it shows now: the row "Turn on the camera" while the camera is not on
        public static UnityEngine.UIElements.VisualElement MakeExplore() =>
            new ExploreView(CameraAccess.Port.State != CameraPermission.Allowed, TurnOnCamera);

        // Start as it shows now: the wall's settings and picture (no button: it hands over by itself)
        public static UnityEngine.UIElements.VisualElement MakeStart() => new StartView(Settings.start, Picture());

        // Start's picture: the wall's own (a path under its media folder), else the framework's stock tile picture
        public static Texture2D Picture() => Picture(_wall, Settings);

        // The picture a wall's screens settings name (the flat wall's photo too), else the stock one
        public static Texture2D Picture(WallSession wall, AppScreensSettings settings)
        {
            string path = settings?.start?.picture ?? "";
            string root = wall != null && wall.Config != null && wall.Config.card_settings != null ? wall.Config.card_settings.media_resources_path : "";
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
            FollowNoAr(session);
            var router = AppScreens.Router;
            StartAr(AppLaunch.Preset == LaunchPreset.Wall || CameraAccess.Port.State == CameraPermission.Allowed);
            if (_launched || AppLaunch.Preset == LaunchPreset.Wall)
            {
                // - a scene loaded on the wall never keeps an entry page a launch before it left (the host outlives scenes)
                ClearPages();
                if (router.View == "") router.Go(RouterRule.Main, RouterRule.Closed, true);
                if (router.View == RouterRule.Main) AppVisitHost.WallShows();
                // - the wall's feedback records again (the launch read them before its consent page)
                session.StartCoroutine(AppFeedbackHost.Read(session));
                return;
            }
            _launched = true;
            _host.Cover();
            session.StartCoroutine(Launch(session));
        }

        // Read the wall's feedback records (the consent's settings, a survey to resume) and its screens settings, then launch
        private static IEnumerator Launch(WallSession session)
        {
            var feedback = AppFeedbackHost.Read(session);
            while (feedback.MoveNext()) yield return feedback.Current;
            AppScreensSettings record = null;
            var read = session.Documents.Read(AppShellRegistrations.Screens, r => record = r);
            while (read.MoveNext()) yield return read.Current;
            _settings = record ?? new AppScreensSettings();
            var store = DeviceStateStore.Current;
            Begin(store, _settings);
            if (_state.StartTimer) session.StartCoroutine(HoldThenHandOver(session, _settings.start.hold, ++_hold));
            // - the wall's records are read: the launch is ready (Start hands over once its hold has passed too)
            Ready();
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
                Start = _settings.start, Onboarding = _settings.onboarding, Main = _settings.main, PagesOn = true, MetricsOn = AppConsent.MetricsOn,
                Screens = set.Screens, Overlays = set.Overlays, Sections = set.Sections,
            };
            _asking = false;
            _state = new AppFlowState { Router = AppScreens.Router.State, Visitor = ReadMemory(store), Consent = ConsentWord() };
            bool later = _state.Visitor.Visits > 0;
            // - the phone's own state of the camera (Allowed: no camera page, the AR session at once)
            AppFlowRule.Launch(_state, _config, later, CameraAccess.Port.State);
            WriteMemory(store, _state.Visitor);
            Flush();
            StartArWhenAllowed();
            // - the wall's settings are read: a phone without AR takes its home by them
            OnNoArChanged();
        }

        // The wall's AR session starts only once the camera is allowed (ARFoundation asks the phone when its session starts; the scene
        // saves it disabled). At the scene's load: under the Wall preset, or for a returning visitor with the camera allowed
        public static void StartArWhenAllowed() => StartAr(CameraAccess.Port.State == CameraPermission.Allowed);

        private static void StartAr(bool now)
        {
            if (!now) return;
            var session = Object.FindFirstObjectByType<UnityEngine.XR.ARFoundation.ARSession>(FindObjectsInactive.Include);
            if (session == null || session.enabled) return;
            session.enabled = true;
            // - the wall's AR session host times the first lock from here
            if (_wall != null) WallArSessionHost.Of(_wall).SessionStarted();
        }

        // A phone without AR (the wall's AR session host says so: its tracker, or the dev stand-in): App > 1.3.4 > A phone without AR
        // decides; The flat wall (the wall's photo, its markers, pan and zoom) or Explore (the list is home, as with no camera)
        private static void FollowNoAr(WallSession session)
        {
            var ar = WallArSessionHost.Of(session);
            ar.NoArChanged -= OnNoArChanged;
            ar.NoArChanged += OnNoArChanged;
            OnNoArChanged();
        }

        private static void OnNoArChanged()
        {
            var ar = _wall != null ? WallArSessionHost.Of(_wall) : null;
            if (ar == null) return;
            if (_config != null) _config.NoAr = ar.NoAr;
            var main = Settings.main ?? new MainScreenSettings();
            bool flat = OwnPhoto || AppFlowRule.FlatWall(new AppFlowConfig { NoAr = ar.NoAr, Main = main });
            ar.ShowFlat(flat, flat ? Picture() : null);
            var router = AppScreens.Router;
            if (router == null) return;
            if (ar.NoAr && !flat && router.View == RouterRule.Main) router.Go(RouterRule.Explore, RouterRule.Closed, true);
            else if (!ar.NoAr && router.View == RouterRule.Explore && _state != null && _config != null && _state.Pages == null
                && AppFlowRule.CameraOn(_state, _config) && main.noAR == "explore") router.Go(RouterRule.Main, RouterRule.Closed, true);
        }

        // The wall scene's AR session (null when the scene has none) and whether it runs now (a test's proof that it waited for the Allow)
        public static Behaviour ArSession => Object.FindFirstObjectByType<UnityEngine.XR.ARFoundation.ARSession>(FindObjectsInactive.Include);
        public static bool ArRunning => ArSession != null && ArSession.enabled;

        // Start's hold has passed (it hands over once the launch is ready too)
        public static void Hold()
        {
            if (_state == null) return;
            AppFlowRule.Hold(_state, _config);
            Apply();
        }

        // The launch is ready: the wall's records read (it hands over once Start's hold has passed too)
        public static void Ready()
        {
            if (_state == null) return;
            AppFlowRule.Ready(_state, _config);
            Apply();
        }

        // Start again as it would show now (the POI Editor's row demo; first: a first run, the pages after it)
        public static void ShowStartAgain(bool first)
        {
            if (_state == null || _host == null) return;
            _state.StartFirst = first;
            _state.StartTimer = false;
            _state.StartHeld = false;
            AppScreens.Router.Go(RouterRule.Start, RouterRule.Closed, true);
            _host.Redraw(RouterRule.Start);
        }

        // The wall's screens settings changed under the running app (the POI Editor's live push): the launch plays again as the next
        // one would. Show Start Off: the wall at once. Else Start, redrawn from the new settings, which holds and hands over
        public static void UseSettings(AppScreensSettings settings)
        {
            if (_state == null || _config == null || _host == null) return;
            bool onboarding = JsonUtility.ToJson(Settings.onboarding) != JsonUtility.ToJson((settings ?? new AppScreensSettings()).onboarding);
            _settings = settings ?? new AppScreensSettings();
            _config.Start = _settings.start;
            _config.Onboarding = _settings.onboarding;
            // - App > 1.3.4 Without the camera reaches the run too (the flow reads it at Continue without camera)
            _config.Main = _settings.main;
            // - an Onboarding row changed: Choose shows again with its effect (a preview run: nothing remembered)
            if (onboarding && StartFirstPagesAt(ChooseRule.Page)) return;
            int run = ++_hold;
            if (!_settings.start.on)
            {
                _state.StartTimer = false;
                AppScreens.Router.Go(RouterRule.Main, RouterRule.Closed, true);
                AppVisitHost.WallShows();
                return;
            }
            bool first = _state.Visitor.Pages == null;
            ShowStartAgain(first);
            if (_wall == null) return;
            _state.StartTimer = true;
            _wall.StartCoroutine(HoldThenHandOver(_wall, _settings.start.hold, run));
        }

        // The first pages again as a preview from the run's first entry starting `entry` (the POI Editor's ▶ and live push: a row's
        // effect seen at once, nothing remembered); false when the run has no such entry (that page is not asked now)
        public static bool StartFirstPagesAt(string entry)
        {
            if (_state == null || _config == null) return false;
            var r = AppFlowRule.PagesRun(_state, _config);
            int i = r.FindIndex(id => id.StartsWith(entry, System.StringComparison.Ordinal));
            if (i < 0) return false;
            if (AppScreens.Router.View != RouterRule.Main) AppScreens.Router.Go(RouterRule.Main, RouterRule.Closed, true);
            AppFlowRule.PagesStart(_state, _config, r, i, "", true);
            _shown = "";
            Apply();
            return true;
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
            // - Who's exploring answered by the run (Let's go on its page, Skip): the profile hears it once
            var service = AppProfile.Service;
            if (_state.Asked && service != null && !service.Stored().asked) service.SetAsked(true);
            WriteMemory(DeviceStateStore.Current, _state.Visitor);
            Flush();
            ShowEntry();
            // - the launch handed over (no page, no consent, the wall's screen): the wall's first showing starts the visit's clock
            if (_state.Pages == null && !_state.ConsentShowing && AppScreens.Router != null && AppScreens.Router.View == RouterRule.Main)
                AppVisitHost.WallShows();
        }

        // The entry page showing is the run's entry `Shown` (its id and index): a step of the same page redraws it in place
        private static string _shown = "";

        // The entry layer as the state says: the consent's page while it shows, else the first page the run names (Hello, Choose,
        // the camera's), else nothing (the wall). The camera page's request goes out once its step is "prompt"
        private static void ShowEntry()
        {
            if (_host == null || _state == null) return;
            if (_state.ConsentShowing)
            {
                if (!(_host.EntryPage is ConsentView))
                {
                    _host.ShowEntry(MakeConsent(ConsentFlowRule.First));
                    // - the consent is an ask of the one slot: it holds it while its page is drawn
                    AppUnprompted.Host?.Show("consent");
                }
                return;
            }
            // - a page kind no view draws (none today) is passed
            bool moved = false;
            while (_state.Pages != null && !Drawn(AppFlowRule.PageNow(_state, _config).Page))
            {
                AppFlowRule.Next(_state, _config);
                moved = true;
            }
            if (moved)
            {
                WriteMemory(DeviceStateStore.Current, _state.Visitor);
                Flush();
            }
            if (_state.Pages == null)
            {
                _shown = "";
                _host.ClearEntry();
                StartArWhenAllowed();
                return;
            }
            var n = AppFlowRule.PageNow(_state, _config);
            string shown = _state.Pages.I + "|" + n.Id;
            bool same = shown == _shown && _host.EntryPage != null;
            _shown = shown;
            if (n.Page == HelloPage) { if (!same || !(_host.EntryPage is HelloView)) _host.ShowEntry(MakeHello()); }
            // - each Choose page is its own view (the look, the visit: "@look", "@visit")
            else if (n.Page == ChoosePage) { if (!same || !(_host.EntryPage is ChooseView)) _host.ShowEntry(MakeChoose(n.Question)); }
            else if (n.Page == CameraPage)
            {
                string cam = _state.Pages.Cam ?? "";
                bool off = cam == "refused" || cam == "settings";
                if (same && _host.EntryPage is CameraPageView page) page.Show(off, n.Direct);
                else _host.ShowEntry(MakeCamera(off, n.Direct));
                // - the phone's own request, once, last (a stand-in answers at once and moves the run on)
                if (cam == "prompt" && !_asking) Ask();
            }
        }

        private static bool Drawn(string page) => page == HelloPage || page == ChoosePage || page == CameraPage;

        // Choose as the run shows it now: a page's questions ("@look", "@visit"), one question (one a page) or the run's questions; the
        // quick icons (one page, one question); the profile's options, the wall's languages and its first named place (the preview)
        public static ChooseView MakeChoose(string question)
        {
            // no run yet (the App tab's demo page): the questions the settings show, as a run would take them (demo = app, U-KIT-LAYERS W4c)
            var all = new List<string>(_state != null && _state.Pages != null ? _state.Pages.Questions : ChooseRule.Questions(Settings.onboarding, AppScreens.Current.Sections));
            bool onPage = question != "" && question[0] == '@';
            var qs = question == "" ? all : onPage ? ChooseRule.OnPage(all, AppScreens.Current.Sections, question.Substring(1)) : new List<string> { question };
            var ctx = AppProfileHost.Context();
            var codes = new List<string>();
            var names = new List<string>();
            foreach (var l in AppProfileHost.Languages().Languages)
            {
                codes.Add(l.Code);
                names.Add(AppProfileHost.LanguageName(l.Code));
            }
            var options = new ChooseOptions
            {
                Styles = ctx.Themes, Audiences = ctx.Audiences, Lengths = ctx.Lengths, Languages = codes, LanguageNames = names, Place = PlaceName(),
            };
            bool quick = qs.Count > 1 || Settings.onboarding.layout != "each" || (qs.Count > 0 && qs[0] == OnboardingQuestions.Style);
            var view = new ChooseView(Picture(), qs, options, quick ? (System.Func<IReadOnlyList<QuickIcon>>)QuickIcons : null, Quick, Pick,
                () => PagesNext(false), qs.Count == 1 && qs[0] == OnboardingQuestions.Audience && !onPage ? (System.Action)SkipWho : PagesSkip,
                onPage ? question.Substring(1) : "");
            var r = _state != null ? _state.Pages : null;
            if (r != null) view.SetProgress(r.I, r.Run.Count);
            SetLanguages(view);
            return view;
        }

        // The quick icons now: the wall's item list over the app's actions (each offered one; its words the state now)
        public static IReadOnlyList<QuickIcon> QuickIcons()
        {
            var ctx = new ActionContext { Host = "onboarding" };
            var result = ItemListRule.Resolve(Settings.onboarding.quickIcons, AppActions.Current, QuickIconsSpec, ctx);
            var list = new List<QuickIcon>();
            foreach (var it in result.Shown)
            {
                var def = AppActions.Current.Find(it.Action);
                list.Add(new QuickIcon(it.Action, it.Icon, def != null ? ActionRegistry.LabelNow(def, ctx) : "", AppWords.Get(it.Word)));
            }
            return list;
        }

        // A quick icon tapped: its action runs (one tap: the effect at once)
        public static void Quick(string action) => AppActions.Current.Run(action, new ActionContext { Host = "onboarding" });

        // A pick on Choose: the rule's state and the visitor's profile, in one place (a look, light or dark, the text size, the language,
        // who's exploring, how long)
        public static void Pick(string question, string value)
        {
            var service = AppProfileHost.Service;
            if (question == OnboardingQuestions.Style) service?.Set(ProfileService.Theme, value, ProfileService.SettingsSource);
            else if (question == OnboardingQuestions.Mode) service?.Set(ProfileService.Mode, value, ProfileService.SettingsSource);
            else if (question == OnboardingQuestions.Text) service?.Set(ProfileService.Text, value, ProfileService.SettingsSource);
            else if (question == OnboardingQuestions.Lang) service?.Set(ProfileService.Lang, value, ProfileService.SettingsSource);
            else if (question == OnboardingQuestions.Audience)
            {
                if (_state != null) AppFlowRule.Pick(_state, "audience", value);
                service?.Set(ProfileService.Audience, value, ProfileService.SettingsSource);
                service?.SetAsked(true);
            }
            else if (question == OnboardingQuestions.Length)
            {
                if (_state != null) AppFlowRule.Pick(_state, "length", value);
                service?.Set(ProfileService.Length, value, ProfileService.SettingsSource);
            }
        }

        // Who's exploring alone, its Skip: the default stands, answered, and on
        private static void SkipWho()
        {
            AppProfileHost.Service?.SetAsked(true);
            PagesNext(false);
        }

        // The camera's panel now: the demo's place (the wall's first named point), its buttons wired to the flow
        public static CameraPageView MakeCamera(bool off, bool direct)
        {
            var view = new CameraPageView(Picture(), PlaceName(), CamAllow, CamLater, CamSettings, CamOffGo);
            view.Show(off, direct);
            var r = _state != null ? _state.Pages : null;
            if (r != null) view.SetProgress(r.I, r.Run.Count);
            return view;
        }

        private static string PlaceName()
        {
            var pois = _wall != null && _wall.Config != null ? _wall.Config.pois : null;
            if (pois == null) return "";
            foreach (var p in pois) if (p != null && PlaceText.Name(p).Length > 0) return PlaceText.Name(p);
            return "";
        }

        // Turn on the camera: the phone's own request
        public static void CamAllow()
        {
            if (_state == null || _state.Pages == null) return;
            AppFlowRule.CamAsk(_state);
            Apply();
        }

        // The phone's request out; its answer moves the run (allowed: on, the AR session starts; refused: the off page)
        private static void Ask()
        {
            _asking = true;
            CameraAccess.Port.Ask(allowed =>
            {
                _asking = false;
                if (_state == null || _state.Pages == null) return;
                AppFlowRule.CamAnswer(_state, _config, allowed);
                Apply();
            });
        }

        // Refused: Open Settings (the phone's, on this app's page); back from it arrives as the app's focus (BackFromSettings)
        public static void CamSettings()
        {
            if (_state == null || _state.Pages == null) return;
            AppFlowRule.CamSettings(_state);
            Apply();
            CameraAccess.Port.OpenSettings();
        }

        // Continue without camera: the wall's photo, the camera asked later (the wall's mark, Explore's row); Explore by noCam
        public static void CamLater()
        {
            if (_state == null || _state.Pages == null) return;
            AppFlowRule.CamLater(_state, _config);
            Apply();
        }

        // Refused: Continue with the photo (the pages end on the wall's photo, or Explore by App > 1.3.4 > Without the camera)
        public static void CamOffGo()
        {
            if (_state == null || _state.Pages == null) return;
            AppFlowRule.CamOffGo(_state, _config);
            Apply();
        }

        // The app has the focus again (back from the phone's Settings): the permission read again; on the camera page's Settings
        // step the run goes on (allowed) or shows the refusal again; on Explore an allowed camera goes home to the wall
        public static void BackFromSettings()
        {
            if (_state == null) return;
            var now = CameraAccess.Port.State;
            if (_state.Pages != null && _state.Pages.Cam == "settings")
            {
                _state.Camera = now == CameraPermission.Allowed ? CameraPermission.Allowed : CameraPermission.Denied;
                AppFlowRule.CamBack(_state, _config);
                Apply();
                return;
            }
            if (_state.Pages == null && now == CameraPermission.Allowed && AppScreens.Router.View == RouterRule.Explore) CameraOnFromExplore();
        }

        // Explore's row and the wall's mark "Turn on the camera": the camera's panel again over the wall (AppFlowRule.CamAgain)
        public static void TurnOnCamera()
        {
            if (_state == null || _config == null) return;
            _state.Camera = CameraAccess.Port.State;
            AppFlowRule.CamAgain(_state, _config);
            _shown = "";
            Apply();
        }

        private static void CameraOnFromExplore()
        {
            if (_state != null) _state.Camera = CameraPermission.Allowed;
            StartArWhenAllowed();
            AppScreens.Router.Go(RouterRule.Main, RouterRule.Closed, true);
        }

        // Settings › Help and about › See the welcome again (M2b5): the first pages again, an allowed camera not asked again
        public static void Again()
        {
            if (_state == null || _config == null) return;
            _state.Camera = CameraAccess.Port.State;
            AppFlowRule.Again(_state, _config);
            _shown = "";
            Apply();
        }

        // The consent's page at `step`: its answer goes to Answer, More opens the privacy sheet
        public static ConsentView MakeConsent(ConsentStep step)
        {
            var view = new ConsentView(Picture(), AppConsent.AloneAge, AppConsent.StudyOn,
                r => Answer(r.Answer == ConsentAnswer.Yes, r.Who), OpenPrivacy);
            view.ShowStep(step);
            SetLanguages(view);
            return view;
        }

        // Azu's welcome as the run shows it now: the pages' dots, the wall's languages, the two ways in (Guide me's line the minutes of
        // the wall's first tour, left out when none), his voice (the wall's guide voice set)
        public static HelloView MakeHello()
        {
            var view = new HelloView(Picture(), () => PagesEntry(EntryGuided), () => PagesEntry(EntryOwn), _wall != null ? GuideTourHost.Of(_wall).TourMinutes() : 0);
            var r = _state != null ? _state.Pages : null;
            if (r != null) view.SetProgress(r.I, r.Run.Count);
            SetLanguages(view);
            if (_host != null) view.UseVoice(new HelloVoice(_host, new UnityAudioOutput(VoiceSource()), _wall != null ? _wall.Config?.guide?.voice : null), () => _wall != null ? _wall.Config?.guide?.speech : null);
            return view;
        }

        // The guide's one 2D source on the screens' object (the cues have their own)
        private static AudioSource VoiceSource()
        {
            var source = _host.GetComponent<AudioSource>();
            return source != null ? source : _host.gameObject.AddComponent<AudioSource>();
        }

        // The language chip at the top of a page (the wall's languages; shown with two or more)
        private static void SetLanguages(EntryPageView view)
        {
            var codes = new List<string>();
            foreach (var l in AppProfileHost.Languages().Languages) codes.Add(l.Code);
            view.SetLanguages(codes, AppWords.Language, PickLanguage);
        }

        // The consent answered (its page, or the privacy sheet's switch): the study's answer first (a Yes writes `app consent`, then
        // `session start`; a No writes nothing), then the slot (AppUnprompted.Host), then the flow
        public static void Answer(bool yes, ConsentWho who)
        {
            if (yes) _wasChild = who == ConsentWho.GuardianAssent;
            AppMetrics.Session?.Answer(yes, who);
            // - a child's yes (the guardian's, then the child's own): the next pages start on Playful and Fun (Lab L3h); an adult keeps
            //   the defaults
            if (yes && who == ConsentWho.GuardianAssent) ChildPresets();
            // - answered on its page (not the privacy sheet's switch later): the slot hears Yes as taken, No as not now
            if (_host != null && _host.EntryPage is ConsentView)
                AppUnprompted.Host?.Answer("consent", yes ? UnpromptedOutcome.Taken : UnpromptedOutcome.NotNow);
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

        // The child path's looks: Playful and Fun, as the visitor's own picks (Settings and the pages still change them)
        private static void ChildPresets()
        {
            var service = AppProfileHost.Service;
            if (service == null) return;
            service.Set(ProfileService.Theme, ChildPathPresets.Style, ProfileService.SettingsSource);
            service.Set(ProfileService.Audience, ChildPathPresets.Audience, ProfileService.SettingsSource);
            if (_state != null) _state.Audience = ChildPathPresets.Audience;
        }

        public const string EntryGuided = "guided", EntryOwn = "own";

        // Azu's welcome answered: Guide me or On my own (the wall's welcome takes it once: AppFlowRule.TakeEntry)
        public static void PagesEntry(string way)
        {
            if (_state == null || _state.Pages == null) return;
            AppFlowRule.Entry(_state, _config, way);
            Apply();
        }

        // Let's go on a Choose page (how: an authored "Next, and How to use the card" button, remembered; the walk is Guide's, M5b)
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

        // Hand the rule's changes to the router's listeners; the rule's "ar.start" starts the wall's AR session
        private static void Flush()
        {
            if (_state.Events.Contains("ar.start"))
            {
                StartAr(true);
                // - the session starts: Finding the wall, then Wall found (the device's stand-in until M3c's session host)
                if (_host != null) Finding = ScanFrameView.Play(_host.ScreensLayer);
            }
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
                    Entry = store.TryGet(GuideRegistrations.PagesEntry, out string entry) ? entry : "",
                    EntryUsed = Int(store, GuideRegistrations.PagesEntryUsed) == 1,
                    CamLater = Int(store, GuideRegistrations.PagesCamLater) == 1,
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
            store.Set(GuideRegistrations.PagesEntry, m.Pages.Entry ?? "");
            store.Set(GuideRegistrations.PagesEntryUsed, m.Pages.EntryUsed ? "1" : "0");
            store.Set(GuideRegistrations.PagesCamLater, m.Pages.CamLater ? "1" : "0");
        }

        private static int Int(ICardStateStore store, string key) =>
            store.TryGet(key, out string v) && int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out int n) ? n : 0;
    }
}
