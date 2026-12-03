using System.Linq;
using NUnit.Framework;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // Choose and the camera's page as the launch builds them, over a memory store and the stand-in camera.
    // Choose (M2b3): the defaults ask only the look; a pick writes the profile at once (a look restyles); Let's go on a page that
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
            (_style, _mode, _text) = (ThemeController.Style, ThemeController.Mode, ThemeController.Text);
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
            ThemeController.SetStyle(_style);
            ThemeController.SetMode(_mode);
            ThemeController.SetText(_text);
        }

        private static WallLanguages OneLanguage() =>
            new WallLanguages { list = new System.Collections.Generic.List<WallLanguage> { new WallLanguage { code = "en", name = "English" } } };

        // Start, a No to the consent, Hello's Let's go: on the page after Hello
        private static void ToChoose(AppScreensSettings settings)
        {
            AppLaunchHost.Begin(DeviceStateStore.Current, settings);
            AppLaunchHost.StartGo();
            AppLaunchHost.Answer(false, ConsentWho.None);
            AppLaunchHost.PagesNext(false);
        }

        [Test, Category("Core")]
        public void TheDefaults_AskOnlyTheLook_WithTheQuickIcons_TheNoteAndTheFoot()
        {
            AppProfileHost.UseLanguages(OneLanguage());
            ToChoose(new AppScreensSettings());
            Assert.AreEqual(AppLaunchHost.ChoosePage, AppFlowRule.PageNow(AppLaunchHost.State, new AppFlowConfig()).Page);
            var v = AppLaunchHost.MakeChoose("");
            CollectionAssert.AreEqual(new[] { OnboardingQuestions.Style }, v.Questions, "LivingRoom's defaults: only the look");
            Assert.IsFalse(v.Alone);
            Assert.AreEqual(2, v.Choice(OnboardingQuestions.Style).Query<Button>(className: "ts-choice__opt").ToList().Count, "Premium · Playful");
            Assert.IsNotNull(v.QuickChip(AppShellActions.Mode), "Light or dark");
            Assert.IsNotNull(v.QuickChip(AppShellActions.TextSize), "the text size");
            Assert.IsNull(v.QuickChip(AppShellActions.Language), "a one-language wall: no language chip");
            Assert.IsNotNull(v.GoButton);
            Assert.IsNotNull(v.SkipButton);
        }

        [Test]
        public void APickOfTheLook_WritesTheProfile_AndTheChoiceFollows()
        {
            ToChoose(new AppScreensSettings());
            var v = AppLaunchHost.MakeChoose("");
            var look = v.Choice(OnboardingQuestions.Style);
            int resolves = AppProfile.Service.Resolves;
            look.Select(1, true);
            Assert.AreEqual("playful", AppProfile.Service.Profile.style, "the pick is the visitor's look");
            Assert.AreEqual(resolves + 1, AppProfile.Service.Resolves, "one change, resolved once");
            Assert.AreEqual("playful", ThemeController.Style, "the theme restyles at once");
            look.Select(0, true);
            Assert.AreEqual("premium", AppProfile.Service.Profile.style);
        }

        [Test]
        public void LetsGo_OnAPageThatAskedWho_WithNoPick_KeepsTheDefault_AndMarksItAsked()
        {
            var s = new AppScreensSettings();
            s.onboarding.askAudience = OnboardingQuestions.AtStart;
            ToChoose(s);
            var v = AppLaunchHost.MakeChoose("");
            CollectionAssert.AreEqual(new[] { OnboardingQuestions.Style, OnboardingQuestions.Audience }, v.Questions, "the author's order");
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
            s.onboarding.askAudience = OnboardingQuestions.AtStart;
            ToChoose(s);
            var v = AppLaunchHost.MakeChoose("");
            Assert.IsTrue(v.Alone, "Who's exploring alone: its own page");
            Assert.IsTrue(v.ClassListContains(ChooseView.AloneClass));
            v.Choice(OnboardingQuestions.Audience).Select(1, true);
            Assert.AreEqual("fun", AppProfile.Service.Profile.audience);
            Assert.IsTrue(AppProfile.Service.Stored().asked);
            Assert.IsNull(AppLaunchHost.State.Pages, "the pick goes on: the pages end (the camera allowed)");
        }

        [Test]
        public void LayoutEach_GivesOnePagePerAskedQuestion()
        {
            var s = new AppScreensSettings();
            s.onboarding.layout = "each";
            s.onboarding.askAudience = OnboardingQuestions.AtStart;
            s.onboarding.askLength = OnboardingQuestions.AtStart;
            ToChoose(s);
            CollectionAssert.AreEqual(new[] { "pg_hello", "pg_choose:style", "pg_choose:aud", "pg_choose:length" }, AppLaunchHost.State.Pages.Run);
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
            var v = new CameraPageView(null, "The Domed church", null, null, null, null, null);
            Assert.IsFalse(v.Off);
            Assert.AreEqual(AppWords.Get("gd_pg_cam_t"), v.Title.Words);
            Assert.AreEqual(AppWords.Get("gd_pg_cam_allow"), v.AllowButton.Words);
            Assert.IsFalse(v.AllowButton.ClassListContains("entry-page__off"));
            Assert.IsTrue(v.SettingsButton.ClassListContains("entry-page__off"), "asking: no Settings");
            v.SetBeat(2);
            Assert.AreEqual((2, false), (v.MarksShown, v.TagShown), "the markers appear one after another");
            v.SetBeat(4);
            Assert.AreEqual((3, true), (v.MarksShown, v.TagShown), "then the top one opens its name");
            v.Show(true, false);
            Assert.AreEqual(AppWords.Get("gd_pg_off_t"), v.Title.Words);
            Assert.IsTrue(v.AllowButton.ClassListContains("entry-page__off") && v.SkipButton.ClassListContains("entry-page__off"), "refused: no Allow, no Skip");
            foreach (var b in new[] { v.SettingsButton, v.RetryButton, v.ExploreButton }) Assert.IsFalse(b.ClassListContains("entry-page__off"), b.Words);
            Assert.AreEqual(new[] { "gd_pg_settings", "gd_pg_retry", "gd_pg_explore" }.Select(AppWords.Get).ToArray(),
                new[] { v.SettingsButton, v.RetryButton, v.ExploreButton }.Select(b => b.Words).ToArray(), "Open Settings, Try again, Explore without the camera");
            Assert.IsTrue(v.Viewfinder.ClassListContains("entry-page__off") && !v.OffMark.ClassListContains("entry-page__off"), "the camera-off mark");
        }

        [Test, Category("Core")]
        public void TheCameraPaths_AllowedRefusedRetryExploreSkip_AndAnAllowedCameraHasNoPage()
        {
            // - the camera already allowed: no camera page
            ToChoose(new AppScreensSettings());
            CollectionAssert.DoesNotContain(AppLaunchHost.State.Pages.Run, "pg_camera");
            // - a new phone (not asked): the camera's page after Choose; Allow puts the phone's request out
            _store = new MemoryCardStateStore();
            DeviceStateStore.Current = _store;
            _cam.State = CameraPermission.Ask;
            ToChoose(new AppScreensSettings());
            CollectionAssert.AreEqual(new[] { "pg_hello", "pg_choose", "pg_camera" }, AppLaunchHost.State.Pages.Run);
            AppLaunchHost.PagesNext(false);
            Assert.AreEqual(AppLaunchHost.CameraPage, AppFlowRule.PageNow(AppLaunchHost.State, new AppFlowConfig()).Page);
            Assert.AreEqual("", AppLaunchHost.State.Pages.Cam, "the page before the phone's request");
            AppLaunchHost.CamAllow();
            Assert.AreEqual("prompt", AppLaunchHost.State.Pages.Cam, "Allow: the phone's request");
            AppFlowRule.CamAnswer(AppLaunchHost.State, new AppFlowConfig { Onboarding = AppLaunchHost.Settings.onboarding, Sections = AppScreens.Current.Sections }, false);
            Assert.AreEqual("refused", AppLaunchHost.State.Pages.Cam, "refused: the off page");
            AppLaunchHost.CamRetry();
            Assert.AreEqual("prompt", AppLaunchHost.State.Pages.Cam, "Try again: the request once more");
            _cam.StopsAsking = true;
            AppLaunchHost.State.Pages.Cam = "refused";
            AppLaunchHost.CamRetry();
            Assert.AreEqual(("settings", 1), (AppLaunchHost.State.Pages.Cam, _cam.SettingsOpened), "a phone that stopped asking: Try again opens Settings");
            _cam.State = CameraPermission.Denied;
            AppLaunchHost.BackFromSettings();
            Assert.AreEqual("refused", AppLaunchHost.State.Pages.Cam, "back from Settings still off: the refusal again");
            AppLaunchHost.CamExplore();
            Assert.IsNull(AppLaunchHost.State.Pages, "Explore without the camera ends the pages");
            Assert.AreEqual(RouterRule.Explore, AppScreens.Router.View, "Explore is home");
            Assert.AreEqual(RouterRule.Explore, RouterRule.Home(AppFlowRule.CameraOn(AppLaunchHost.State, new AppFlowConfig())));
            // - Skip on Hello: the camera's page still comes (the request alone)
            _store = new MemoryCardStateStore();
            DeviceStateStore.Current = _store;
            _cam.State = CameraPermission.Ask;
            AppLaunchHost.Begin(_store, new AppScreensSettings());
            AppLaunchHost.StartGo();
            AppLaunchHost.Answer(false, ConsentWho.None);
            AppLaunchHost.PagesSkip();
            Assert.IsNotNull(AppLaunchHost.State.Pages, "Skip still asks the camera");
            Assert.AreEqual(("camera", "prompt"), (AppFlowRule.PageNow(AppLaunchHost.State, new AppFlowConfig()).Page, AppLaunchHost.State.Pages.Cam));
        }

        [Test]
        public void AfterTheRun_ARelaunchIsALaterLaunch_AndAgainRunsThePagesWithoutAskingAnAllowedCamera()
        {
            ToChoose(new AppScreensSettings());
            AppLaunchHost.PagesNext(false);
            Assert.IsNull(AppLaunchHost.State.Pages, "the run ended");
            AppLaunchHost.Begin(_store, new AppScreensSettings());
            Assert.IsFalse(AppLaunchHost.StartFirst, "a later launch: the loading screen");
            AppLaunchHost.Hold();
            Assert.IsNull(AppLaunchHost.State.Pages, "no pages");
            AppLaunchHost.Again();
            Assert.IsNotNull(AppLaunchHost.State.Pages, "See the welcome again: the pages");
            CollectionAssert.AreEqual(new[] { "pg_hello", "pg_choose" }, AppLaunchHost.State.Pages.Run, "the allowed camera is not asked again");
        }
    }
}
