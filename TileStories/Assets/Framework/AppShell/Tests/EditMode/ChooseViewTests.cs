using System.Linq;
using NUnit.Framework;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // Choose and the camera's page as the launch builds them, over a memory store and the stand-in camera.
    // Choose (M2b3): the look's page asks only the look; a pick writes the profile at once (a look restyles); Let's go on a page that
    // asked Who's exploring keeps the default and marks it asked; Who's exploring alone is its own page and a pick goes on; one
    // question a page; the quick icons (the language only with two or more languages; each one tap). The camera's page: its two
    // states, its words, its demo's beats; the flow's camera paths with the stand-in (the request is the host's, PlayMode proves it).
    [Category("AppShell")]
    public class ChooseViewTests
    {
        private MemoryCardStateStore _store;
        private ICardStateStore _before;
        private ICameraPermission _camBefore;
        private StandInCameraPermission _cam;
        private IDeviceAppearance _device;
        private string _style, _mode, _text;

        [SetUp]
        public void AFreshStoreProfileAndRouter()
        {
            _before = DeviceStateStore.Current;
            _store = new MemoryCardStateStore();
            DeviceStateStore.Current = _store;
            _camBefore = CameraAccess.Port;
            CameraAccess.Port = _cam = new StandInCameraPermission();
            (_style, _mode, _text) = (ThemeController.Theme, ThemeController.Mode, ThemeController.Text);
            _device = AppProfile.Device;
            AppProfile.Device = new StandInDeviceAppearance();
            AppProfileHost.Compose();
            AppScreens.Boot();
            AppActions.Boot();
        }

        [TearDown]
        public void GiveEverythingBack()
        {
            DeviceStateStore.Current = _before;
            CameraAccess.Port = _camBefore;
            AppProfile.Device = _device;
            AppProfileHost.ResetStaticState();
            AppLaunchHost.ResetStaticState();
            AppScreens.ResetStaticState();
            ScreenRouter.ResetStaticState();
            AppActions.ResetStaticState();
            ThemeController.SetTheme(_style);
            ThemeController.SetMode(_mode);
            ThemeController.SetText(_text);
        }

        private static WallLanguages OneLanguage() =>
            new WallLanguages { list = new System.Collections.Generic.List<WallLanguage> { new WallLanguage { code = "en", name = "English" } } };

        // Start (hold and ready), a No to the consent: on the first page of the run (the look's Choose page)
        private static void ToChoose(AppScreensSettings settings)
        {
            AppLaunchHost.Begin(DeviceStateStore.Current, settings);
            AppLaunchHost.Hold();
            AppLaunchHost.Ready();
            AppLaunchHost.Answer(false, ConsentWho.None);
        }

        // The Choose pages' Let's go, up to Azu's welcome (the run's first page that is not a Choose page)
        private static void ToWelcome()
        {
            while (AppLaunchHost.State.Pages != null && AppFlowRule.PageNow(AppLaunchHost.State, new AppFlowConfig()).Page == AppLaunchHost.ChoosePage) AppLaunchHost.PagesNext(false);
        }

        private static void Fill(EntryPageView view) =>
            typeof(HelloView).GetMethod("Fill", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(view, null);

        [Test, Category("Core")]
        public void TheDefaults_TheLookPageAsksTheLookLightOrDarkAndTheTextSize_WithThePreview_NoQuickIcons()
        {
            AppProfileHost.UseLanguages(OneLanguage());
            ToChoose(new AppScreensSettings());
            var now = AppFlowRule.PageNow(AppLaunchHost.State, new AppFlowConfig());
            Assert.AreEqual((AppLaunchHost.ChoosePage, "@look"), (now.Page, now.Question), "the run starts on the look's page");
            var v = AppLaunchHost.MakeChoose(now.Question);
            CollectionAssert.AreEqual(new[] { OnboardingQuestions.Style, OnboardingQuestions.Mode, OnboardingQuestions.Text }, v.Questions,
                "round L3g: the look's page asks the look, light or dark and the text size");
            Assert.AreEqual("look", v.Page);
            Assert.IsFalse(v.Alone);
            Assert.AreEqual(2, v.Choice(OnboardingQuestions.Style).Query<Button>(className: "ts-choice__opt").ToList().Count, "Premium - Playful");
            Assert.AreEqual(2, v.Segmented(OnboardingQuestions.Mode).Items.Count, "Light - Dark");
            Assert.AreEqual(ChooseView.Texts.Count, v.Segmented(OnboardingQuestions.Text).Items.Count, "S - M - L - XL");
            Assert.IsNotNull(v.Preview, "the live preview");
            Assert.AreEqual(0, v.QuickRow.childCount, "no quick icons on a page: its questions are there");
            Assert.IsNotNull(v.GoButton);
            Assert.IsNotNull(v.SkipButton);
            var visit = AppLaunchHost.MakeChoose("@visit");
            CollectionAssert.AreEqual(new[] { OnboardingQuestions.Audience }, visit.Questions, "the visit's page: Who's exploring (one language: no language)");
            Assert.IsNull(visit.Preview, "the preview is the look page's");
        }

        [Test]
        public void APickOfTheLook_WritesTheProfile_AndTheChoiceFollows()
        {
            ToChoose(new AppScreensSettings());
            var v = AppLaunchHost.MakeChoose("@look");
            var look = v.Choice(OnboardingQuestions.Style);
            int resolves = AppProfile.Service.Resolves;
            look.Select(1, true);
            Assert.AreEqual("playful", AppProfile.Service.Profile.theme, "the pick is the visitor's look");
            Assert.AreEqual(resolves + 1, AppProfile.Service.Resolves, "one change, resolved once");
            Assert.AreEqual("playful", ThemeController.Theme, "the theme restyles at once");
            look.Select(0, true);
            Assert.AreEqual("premium", AppProfile.Service.Profile.theme);
        }

        [Test]
        public void LetsGo_OnAPageThatAskedWho_WithNoPick_KeepsTheDefault_AndMarksItAsked()
        {
            var s = new AppScreensSettings();
            s.onboarding.askAudience = OnboardingQuestions.AtStart;
            s.onboarding.layout = "one";
            ToChoose(s);
            CollectionAssert.AreEqual(new[] { "pg_choose", "pg_hello" }, AppLaunchHost.State.Pages.Run, "one page asks all");
            var v = AppLaunchHost.MakeChoose("");
            CollectionAssert.AreEqual(ChooseRule.Questions(s.onboarding, AppScreens.Current.Sections), v.Questions, "the author's order");
            CollectionAssert.IsSubsetOf(new[] { OnboardingQuestions.Style, OnboardingQuestions.Audience, OnboardingQuestions.Mode, OnboardingQuestions.Text }, v.Questions,
                "the look, who's exploring, light or dark and the text size on the one page");
            Assert.IsFalse(AppProfile.Service.Stored().asked, "precondition: not answered");
            AppLaunchHost.PagesNext(false);
            Assert.IsTrue(AppProfile.Service.Stored().asked, "Let's go answers it");
            Assert.AreEqual("expert", AppProfile.Service.Profile.audience, "the default stands");
        }

        [Test]
        public void WhoAlone_IsItsOwnPage_AndAPickAnswersItAndGoesOn()
        {
            var s = new AppScreensSettings();
            s.onboarding.askStyle = false;
            s.onboarding.askMode = false;
            s.onboarding.askText = false;
            s.onboarding.askLang = false;
            s.onboarding.askAudience = OnboardingQuestions.AtStart;
            ToChoose(s);
            CollectionAssert.AreEqual(new[] { "pg_choose", "pg_hello" }, AppLaunchHost.State.Pages.Run, "no look question: one page, Who's exploring alone");
            var v = AppLaunchHost.MakeChoose("");
            Assert.IsTrue(v.Alone, "Who's exploring alone: its own page");
            Assert.IsTrue(v.ClassListContains(ChooseView.AloneClass));
            v.Choice(OnboardingQuestions.Audience).Select(1, true);
            Assert.AreEqual("fun", AppProfile.Service.Profile.audience);
            Assert.IsTrue(AppProfile.Service.Stored().asked);
            Assert.AreEqual(AppLaunchHost.HelloPage, AppFlowRule.PageNow(AppLaunchHost.State, new AppFlowConfig()).Page, "the pick goes on: Azu's welcome");
        }

        [Test]
        public void LayoutEach_GivesOnePagePerAskedQuestion()
        {
            var s = new AppScreensSettings();
            s.onboarding.layout = "each";
            s.onboarding.askMode = false;
            s.onboarding.askText = false;
            s.onboarding.askLang = false;
            s.onboarding.askAudience = OnboardingQuestions.AtStart;
            s.onboarding.askLength = OnboardingQuestions.AtStart;
            ToChoose(s);
            CollectionAssert.AreEqual(new[] { "pg_choose:style", "pg_choose:aud", "pg_choose:length", "pg_hello" }, AppLaunchHost.State.Pages.Run);
            var n = AppFlowRule.PageNow(AppLaunchHost.State, new AppFlowConfig());
            var v = AppLaunchHost.MakeChoose(n.Question);
            CollectionAssert.AreEqual(new[] { OnboardingQuestions.Style }, v.Questions, "one question on its page");
            Assert.IsNotNull(v.QuickChip(AppShellActions.Mode), "the look's page keeps the quick icons");
            AppLaunchHost.PagesNext(false);
            var length = AppLaunchHost.MakeChoose("length");
            Assert.AreEqual(3, length.Choice(OnboardingQuestions.Length).Query<Button>(className: "ts-choice__opt").ToList().Count, "quick, normal, deep");
            Assert.IsNull(length.QuickChip(AppShellActions.Mode), "a later question's page: no quick icons");
        }

        [Test]
        public void EachQuickIcon_IsOneTap_AndItsWordsAreTheStateNow()
        {
            AppProfileHost.UseLanguages(OneLanguage());
            AppActions.Current.Run(AppShellActions.Mode, new ActionContext());
            Assert.AreEqual("dark", AppProfile.Service.Resolved.Options.Mode);
            Assert.AreEqual(AppWords.Get("mode_dark"), ActionRegistry.LabelNow(AppActions.Current.Find(AppShellActions.Mode), new ActionContext()));
            AppActions.Current.Run(AppShellActions.Mode, new ActionContext());
            Assert.AreEqual("light", AppProfile.Service.Resolved.Options.Mode);
            Assert.AreEqual("phone", AppProfile.Service.Profile.text, "precondition: the phone's size");
            AppActions.Current.Run(AppShellActions.TextSize, new ActionContext());
            Assert.AreEqual("s", AppProfile.Service.Profile.text, "one tap: the next size");
            Assert.IsFalse(AppActions.Current.Offered(AppShellActions.Language, new ActionContext()), "one language: not offered");
            AppProfileHost.UseLanguages(new WallLanguages());
            Assert.IsTrue(AppActions.Current.Offered(AppShellActions.Language, new ActionContext()), "two: offered");
            string before = AppWords.Language;
            AppActions.Current.Run(AppShellActions.Language, new ActionContext());
            Assert.AreNotEqual(before, AppWords.Language, "one tap: the next language");
        }

        [Test]
        public void TheCameraPage_AsksThenRefused_ItsWordsButtonsAndDemo()
        {
            var v = new CameraPageView(null, "The Domed church", null, null, null, null);
            Assert.IsFalse(v.Off);
            Assert.AreEqual(AppWords.Get("gd_pg_cam_t"), v.Title.Words);
            Assert.AreEqual(AppWords.Get("gd_pg_cam_allow"), v.AllowButton.Words);
            Assert.AreEqual(AppWords.Get("gd_pg_cam_later"), v.LaterButton.Words, "Continue without camera");
            Assert.IsFalse(v.AllowButton.ClassListContains("entry-page__off") || v.LaterButton.ClassListContains("entry-page__off"), "asking: Turn on and Continue without camera");
            Assert.IsTrue(v.SettingsButton.ClassListContains("entry-page__off") && v.OffGoButton.ClassListContains("entry-page__off"), "asking: no Settings, no Continue with the photo");
            v.SetBeat(2);
            Assert.AreEqual((2, false), (v.MarksShown, v.TagShown), "the markers appear one after another");
            v.SetBeat(4);
            Assert.AreEqual((3, true), (v.MarksShown, v.TagShown), "then the top one opens its name");
            v.Show(true, false);
            Assert.AreEqual(AppWords.Get("gd_pg_off_t"), v.Title.Words);
            Assert.IsTrue(v.AllowButton.ClassListContains("entry-page__off") && v.LaterButton.ClassListContains("entry-page__off"), "refused: no Allow, no Continue without camera");
            foreach (var b in new[] { v.OffGoButton, v.SettingsButton }) Assert.IsFalse(b.ClassListContains("entry-page__off"), b.Words);
            Assert.AreEqual(new[] { "gd_pg_off_go", "gd_pg_settings" }.Select(AppWords.Get).ToArray(),
                new[] { v.OffGoButton, v.SettingsButton }.Select(b => b.Words).ToArray(), "Continue with the photo, Open Settings");
            Assert.IsTrue(v.Viewfinder.ClassListContains("entry-page__off") && !v.OffMark.ClassListContains("entry-page__off"), "the camera-off mark");
        }

        [Test]
        public void TheWelcome_HasTwoWaysAndNoSkip_EachCallsItsOwnAction()
        {
            string said = "";
            var hello = new HelloView(null, () => said += "g", () => said += "o");
            Fill(hello);
            Assert.AreEqual(2, hello.Ways.Query<Button>(className: "ts-choice__opt").ToList().Count, "Guide me and On my own");
            Assert.IsNotNull(hello.GuidedButton);
            Assert.IsNotNull(hello.OwnButton);
            Assert.AreEqual(0, hello.Query<TsButton>().ToList().Count, "no Skip, no Show me how");
            hello.Ways.Select(0, true);
            hello.Ways.Select(1, true);
            Assert.AreEqual("go", said, "Guide me, then On my own");
        }

        [Test]
        public void TheWelcome_GuideMeShowsTheTourMinutes_WhenKnown_AndNoLineWhenNot()
        {
            var timed = new HelloView(null, null, null, 6);
            Fill(timed);
            StringAssert.Contains("6", timed.GuidedButton.Q<Label>(className: "ts-choice__sub").text, "Guide me's line: the minutes");
            var untimed = new HelloView(null, null, null);
            Fill(untimed);
            Assert.AreEqual("", untimed.GuidedButton.Q<Label>(className: "ts-choice__sub")?.text ?? "", "no tour, no line");
        }

        [Test]
        public void TheChooseSegments_TakeTheLooksOwnPick_AndTheLanguageChipIsOnTheirPage()
        {
            ToChoose(new AppScreensSettings());
            var v = AppLaunchHost.MakeChoose("@look");
            Assert.AreEqual("auto", v.Segmented(OnboardingQuestions.Mode).Selected, "a thumb under Premium, the accent fill under Playful");
            Assert.IsNotNull(v.Lang, "the language chip on the look page, as on every page");
        }

        [Test, Category("Core")]
        public void TheCameraPaths_AllowedRefusedSettingsOffGo_SkipLandsOnAzusWelcome_AndAnAllowedCameraHasNoPage()
        {
            // - the camera already allowed: no camera page
            ToChoose(new AppScreensSettings());
            CollectionAssert.DoesNotContain(AppLaunchHost.State.Pages.Run, "pg_camera");
            // - a new phone (not asked): the camera's page after Azu's welcome; Allow puts the phone's request out
            _store = new MemoryCardStateStore();
            DeviceStateStore.Current = _store;
            _cam.State = CameraPermission.Ask;
            ToChoose(new AppScreensSettings());
            CollectionAssert.AreEqual(new[] { "pg_choose:@look", "pg_choose:@visit", "pg_hello", "pg_camera" }, AppLaunchHost.State.Pages.Run);
            ToWelcome();
            Assert.AreEqual(2, AppLaunchHost.State.Pages.I, "on Azu's welcome");
            AppLaunchHost.PagesEntry(AppLaunchHost.EntryOwn);
            Assert.AreEqual(AppLaunchHost.CameraPage, AppFlowRule.PageNow(AppLaunchHost.State, new AppFlowConfig()).Page);
            Assert.AreEqual("", AppLaunchHost.State.Pages.Cam, "the page before the phone's request");
            AppLaunchHost.CamAllow();
            Assert.AreEqual("prompt", AppLaunchHost.State.Pages.Cam, "Allow: the phone's request");
            AppFlowRule.CamAnswer(AppLaunchHost.State, new AppFlowConfig { Onboarding = AppLaunchHost.Settings.onboarding, Sections = AppScreens.Current.Sections }, false);
            Assert.AreEqual("refused", AppLaunchHost.State.Pages.Cam, "refused: the off page");
            AppLaunchHost.CamSettings();
            Assert.AreEqual(("settings", 1), (AppLaunchHost.State.Pages.Cam, _cam.SettingsOpened), "Open Settings: the phone's Settings");
            _cam.State = CameraPermission.Denied;
            AppLaunchHost.BackFromSettings();
            Assert.AreEqual("refused", AppLaunchHost.State.Pages.Cam, "back from Settings still off: the refusal again");
            AppLaunchHost.CamOffGo();
            Assert.IsNull(AppLaunchHost.State.Pages, "Continue with the photo ends the pages");
            Assert.AreEqual(RouterRule.Main, AppScreens.Router.View, "the wall's photo is home");
            // - Skip on a Choose page: Azu's welcome comes (the camera's page still after it)
            _store = new MemoryCardStateStore();
            DeviceStateStore.Current = _store;
            _cam.State = CameraPermission.Ask;
            AppLaunchHost.Begin(_store, new AppScreensSettings());
            AppLaunchHost.Hold();
            AppLaunchHost.Ready();
            AppLaunchHost.Answer(false, ConsentWho.None);
            AppLaunchHost.PagesSkip();
            Assert.AreEqual(2, AppLaunchHost.State.Pages.I, "Skip lands on Azu's welcome, never past it");
            Assert.AreEqual(AppLaunchHost.HelloPage, AppFlowRule.PageNow(AppLaunchHost.State, new AppFlowConfig()).Page);
            Assert.AreEqual(4, AppLaunchHost.State.Pages.Run.Count, "the camera's page still follows");
        }

        [Test]
        public void GuideMe_IsWrittenToTheStore_AndGoesToTheCamera_OnMyOwnIsRemembered_TheAllowedCameraEnds()
        {
            _cam.State = CameraPermission.Ask;
            ToChoose(new AppScreensSettings());
            ToWelcome();
            AppLaunchHost.PagesEntry(AppLaunchHost.EntryGuided);
            Assert.AreEqual(AppLaunchHost.CameraPage, AppFlowRule.PageNow(AppLaunchHost.State, new AppFlowConfig()).Page, "Guide me goes on to the camera's page");
            Assert.AreEqual(AppLaunchHost.EntryGuided, AppLaunchHost.State.Pages.Entry, "the answer kept in the run");
            AppLaunchHost.CamLater();
            Assert.IsTrue(_store.TryGet(GuideRegistrations.PagesEntry, out string entry) && entry == "guided", "the pages' end writes Guide me to the store");
            Assert.AreEqual("guided", AppLaunchHost.State.Visitor.Pages.Entry);
            // - a phone that allows the camera: On my own ends the pages
            _store = new MemoryCardStateStore();
            DeviceStateStore.Current = _store;
            _cam.State = CameraPermission.Allowed;
            ToChoose(new AppScreensSettings());
            ToWelcome();
            AppLaunchHost.PagesEntry(AppLaunchHost.EntryOwn);
            Assert.IsNull(AppLaunchHost.State.Pages, "the camera allowed: the answer ends the pages");
            Assert.IsTrue(_store.TryGet(GuideRegistrations.PagesEntry, out string own) && own == "own", "On my own is remembered");
        }

        [Test]
        public void ContinueWithoutCamera_EndsOnTheWall_AndALaterLaunchKeepsIt()
        {
            _cam.State = CameraPermission.Ask;
            ToChoose(new AppScreensSettings());
            ToWelcome();
            AppLaunchHost.PagesEntry(AppLaunchHost.EntryOwn);
            Assert.IsFalse(AppLaunchHost.State.CamLater, "precondition: not chosen yet");
            AppLaunchHost.CamLater();
            Assert.IsNull(AppLaunchHost.State.Pages, "the pages end");
            Assert.AreEqual(RouterRule.Main, AppScreens.Router.View, "on the wall's photo");
            Assert.IsTrue(AppLaunchHost.State.CamLater);
            Assert.IsTrue(_store.TryGet(GuideRegistrations.PagesCamLater, out string later) && later == "1", "remembered");
            AppLaunchHost.Begin(_store, new AppScreensSettings());
            Assert.IsFalse(AppLaunchHost.StartFirst, "a later launch");
            Assert.IsTrue(AppLaunchHost.State.CamLater, "the later launch keeps Continue without camera");
            AppLaunchHost.Hold();
            AppLaunchHost.Ready();
            Assert.AreEqual(RouterRule.Main, AppScreens.Router.View, "the wall's photo again");
            Assert.IsNull(AppLaunchHost.State.Pages, "no pages");
            Assert.IsTrue(_store.TryGet(GuideRegistrations.PagesCamLater, out string kept) && kept == "1", "still remembered");
        }

        [Test]
        public void ContinueWithoutCamera_WithoutTheCameraExplore_EndsOnExplore()
        {
            _cam.State = CameraPermission.Ask;
            var s = new AppScreensSettings();
            s.main.noCam = "explore";
            ToChoose(s);
            ToWelcome();
            AppLaunchHost.PagesEntry(AppLaunchHost.EntryOwn);
            AppLaunchHost.CamLater();
            Assert.IsNull(AppLaunchHost.State.Pages, "the pages end");
            Assert.AreEqual(RouterRule.Explore, AppScreens.Router.View, "Explore is home");
            Assert.AreEqual(RouterRule.Explore, RouterRule.Home(AppFlowRule.CameraOn(AppLaunchHost.State, new AppFlowConfig { Main = s.main })));
        }

        [Test]
        public void AChildsYes_PresetsPlayfulAndFun()
        {
            var session = AppMetrics.Session;
            AppMetrics.Session = null;
            try
            {
                AppLaunchHost.Begin(_store, new AppScreensSettings());
                AppLaunchHost.Hold();
                AppLaunchHost.Ready();
                Assert.AreEqual("expert", AppProfile.Service.Profile.audience, "precondition: the default audience");
                Assert.AreNotEqual("playful", AppProfile.Service.Profile.theme, "precondition: not Playful yet");
                AppLaunchHost.Answer(true, ConsentWho.GuardianAssent);
                Assert.AreEqual(("playful", "fun"), (AppProfile.Service.Profile.theme, AppProfile.Service.Profile.audience), "a child's yes: Playful and Fun");
                Assert.AreEqual("playful", ThemeController.Theme, "the theme restyles at once");
            }
            finally
            {
                AppMetrics.Session = session;
            }
        }

        [Test]
        public void AfterTheRun_ARelaunchIsALaterLaunch_AndAgainRunsThePagesWithoutAskingAnAllowedCamera()
        {
            ToChoose(new AppScreensSettings());
            ToWelcome();
            AppLaunchHost.PagesEntry(AppLaunchHost.EntryOwn);
            Assert.IsNull(AppLaunchHost.State.Pages, "the run ended");
            AppLaunchHost.Begin(_store, new AppScreensSettings());
            Assert.IsFalse(AppLaunchHost.StartFirst, "a later launch: the loading screen");
            AppLaunchHost.Hold();
            AppLaunchHost.Ready();
            Assert.IsNull(AppLaunchHost.State.Pages, "no pages");
            AppLaunchHost.Again();
            Assert.IsNotNull(AppLaunchHost.State.Pages, "See the welcome again: the pages");
            CollectionAssert.AreEqual(new[] { "pg_choose:@look", "pg_choose:@visit", "pg_hello" }, AppLaunchHost.State.Pages.Run, "the allowed camera is not asked again");
        }
    }
}
