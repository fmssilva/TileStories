using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    // The camera's paths on the real LivingRoomScene with the stand-in permission, through real taps.
    // Round L3g's order: Start (hands over by itself) -> the consent (No) -> the look -> the visit -> Azu's welcome -> the camera's
    // panel; Turn on the camera -> the phone's request (the stand-in) -> the wall, the AR session enabled only then; refused -> the off
    // panel -> Continue with the photo -> the wall's photo; Without the camera = Explore: refused -> Explore (its row: the panel again ->
    // the wall); Skip on the look -> Azu's welcome -> On my own -> Continue without camera -> the wall's photo, no AR, the quiet mark
    // (its Turn on the camera: the panel again -> Allow -> the wall). Azu says his line and question from the wall's pack, each word lit
    // (a silent ManualAudioOutput whose clip time the test sets). The child path: A child, with a grown-up -> the guardian's yes -> the
    // child's yes -> the look page in Playful and Fun.
    [Category("AppShell")]
    public class CameraFlowSceneTests : SearchSceneFixture
    {
        private ICameraPermission _before;
        private StandInCameraPermission _cam;

        private static AppScreensHost Host => Object.FindFirstObjectByType<AppScreensHost>();

        [UnitySetUp]
        public IEnumerator ANewPhone()
        {
            _before = CameraAccess.Port;
            CameraAccess.Port = _cam = new StandInCameraPermission { State = CameraPermission.Ask };
            var session = AppLaunchHost.ArSession;
            Assert.IsNotNull(session, "precondition: the wall scene's AR session");
            session.enabled = false;
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator BackOnTheWall()
        {
            CameraAccess.Port = _before;
            AppLaunch.Preset = LaunchPreset.Wall;
            var host = Host;
            if (host != null) host.ClearEntry();
            if (AppScreens.Router != null && AppScreens.Router.View != RouterRule.Main) AppScreens.Router.Go(RouterRule.Main, RouterRule.Closed, true);
            AppLaunchHost.StartArWhenAllowed();
            yield return null;
        }

        private static IEnumerator Frames(int n = 3)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        // Frames until `done` holds, at most `seconds` of real time
        private static IEnumerator Until(System.Func<bool> done, float seconds = 4f)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (!done() && Time.realtimeSinceStartup < end) yield return null;
        }

        private static IEnumerator Tap(VisualElement e)
        {
            Assert.IsNotNull(e);
            Assert.Greater(e.worldBound.height, 0f, "precondition: on the screen");
            yield return CardTestInput.Tap(e.panel, e.worldBound.center);
            yield return Frames();
        }

        // Start handed over (its hold and the launch's readiness), the consent's No: the look page
        private IEnumerator ToTheLook(AppScreensSettings settings = null)
        {
            AppLaunchHost.Begin(DeviceStateStore.Current, settings ?? new AppScreensSettings());
            yield return Frames();
            Assert.IsInstanceOf<StartView>(Host.View, "precondition: Start");
            AppLaunchHost.Hold();
            AppLaunchHost.Ready();
            yield return Frames();
            yield return Tap(((ConsentView)Host.EntryPage).NoButton);
            Assert.AreEqual("@look", AppFlowRule.PageNow(AppLaunchHost.State, new AppFlowConfig()).Question, "the look page first");
        }

        // ... the look's and the visit's Let's go, Azu's welcome's Guide me: the camera's panel
        private IEnumerator ToTheCameraPage(AppScreensSettings settings = null)
        {
            yield return ToTheLook(settings);
            yield return Tap(((ChooseView)Host.EntryPage).GoButton);
            Assert.AreEqual("@visit", AppFlowRule.PageNow(AppLaunchHost.State, new AppFlowConfig()).Question, "then the visit page");
            yield return Tap(((ChooseView)Host.EntryPage).GoButton);
            var hello = Host.EntryPage as HelloView;
            Assert.IsNotNull(hello, "then Azu's welcome");
            yield return Tap(hello.GuidedButton);
        }

        [UnityTest, Category("Core")]
        public IEnumerator Allow_AsksThePhone_ThenTheWall_AndTheARSessionWaitsForTheAllow()
        {
            yield return ToTheCameraPage();
            var page = Host.EntryPage as CameraPageView;
            Assert.IsNotNull(page, "after Azu's welcome: the camera's panel");
            Assert.AreEqual("guided", AppLaunchHost.State.Pages.Entry, "Guide me answered the welcome");
            Assert.IsFalse(page.Off);
            Assert.AreEqual(0, _cam.Asked, "the phone's request never comes before its page");
            Assert.IsFalse(AppLaunchHost.ArRunning, "the AR session waits for the Allow");
            yield return Tap(page.AllowButton);
            Assert.AreEqual(1, _cam.Asked, "Allow: the phone's request");
            Assert.IsNull(Host.EntryPage, "allowed: the pages end on the wall");
            Assert.AreEqual(RouterRule.Main, AppScreens.Router.View);
            Assert.IsTrue(AppLaunchHost.ArRunning, "the AR session starts once allowed");
        }

        [UnityTest]
        public IEnumerator Refused_ShowsTheOffPanel_AndContinueWithThePhoto_EndsOnTheWallsPhoto()
        {
            _cam.Answer = false;
            yield return ToTheCameraPage();
            yield return Tap(((CameraPageView)Host.EntryPage).AllowButton);
            var page = Host.EntryPage as CameraPageView;
            Assert.IsNotNull(page);
            Assert.IsTrue(page.Off, "refused: the camera is off");
            Assert.IsFalse(AppLaunchHost.ArRunning);
            Assert.AreEqual(page.OffGoButton.worldBound.width, page.SettingsButton.worldBound.width, 0.5f, "Continue with the photo and Open Settings, equal in width");
            Assert.Less(page.OffGoButton.worldBound.yMin, page.SettingsButton.worldBound.yMin, "in their order");
            Assert.AreEqual(0f, page.AllowButton.worldBound.height, "Turn on the camera is gone while refused");
            yield return Tap(page.OffGoButton);
            Assert.IsNull(Host.EntryPage, "the pages end");
            Assert.AreEqual(RouterRule.Main, AppScreens.Router.View, "the wall's photo");
            Assert.IsFalse(AppLaunchHost.ArRunning, "no AR without the camera");
        }

        [UnityTest]
        public IEnumerator WithoutTheCameraExplore_RefusedIsExplore_AndItsRowOpensThePanelAgain()
        {
            _cam.Answer = false;
            var settings = new AppScreensSettings();
            settings.main.noCam = "explore";
            yield return ToTheCameraPage(settings);
            yield return Tap(((CameraPageView)Host.EntryPage).AllowButton);
            yield return Tap(((CameraPageView)Host.EntryPage).OffGoButton);
            Assert.IsNull(Host.EntryPage, "the pages end");
            Assert.AreEqual(RouterRule.Explore, AppScreens.Router.View, "Without the camera = Explore: Explore is home");
            var explore = Host.View as ExploreView;
            Assert.IsNotNull(explore, "Explore's view");
            Assert.IsTrue(explore.CameraRowShown, "the row Turn on the camera");
            Assert.AreEqual(AppWords.Get("explore_title"), explore.Title.Words);
            Assert.IsFalse(AppLaunchHost.ArRunning);
            _cam.Answer = true;
            yield return Tap(explore.CameraRow);
            var panel = Host.EntryPage as CameraPageView;
            Assert.IsNotNull(panel, "its row: the camera's panel again, over the wall");
            Assert.AreEqual(RouterRule.Main, AppScreens.Router.View);
            yield return Tap(panel.AllowButton);
            Assert.IsNull(Host.EntryPage, "allowed: the wall");
            Assert.IsTrue(AppLaunchHost.ArRunning);
        }

        // App > 1.3.4 Without the camera pushed live from the POI Editor while the panel is up reaches the run
        [UnityTest]
        public IEnumerator ALivePushOfWithoutTheCameraExplore_ReachesTheRun_ContinueWithoutCameraEndsOnExplore()
        {
            yield return ToTheCameraPage();
            var settings = new AppScreensSettings();
            settings.main.noCam = "explore";
            settings.start.on = false;
            AppLaunchHost.UseSettings(settings);
            yield return Frames();
            var panel = Host.EntryPage as CameraPageView;
            Assert.IsNotNull(panel, "precondition: the camera's panel still up");
            yield return Tap(panel.LaterButton);
            Assert.IsNull(Host.EntryPage, "the pages end");
            Assert.AreEqual(RouterRule.Explore, AppScreens.Router.View, "the pushed Without the camera = Explore: Explore is home");
        }

        [UnityTest]
        public IEnumerator OnChoose_EachQuickIcon_IsOneRealTap_ItsEffectAtOnce_AndALookPickRestylesThePage()
        {
            // - round L3g: the quick icons belong to Layout One page (the two pages ask light or dark and the text size themselves)
            _cam.State = CameraPermission.Allowed;
            var settings = new AppScreensSettings();
            settings.onboarding.layout = "one";
            AppLaunchHost.Begin(DeviceStateStore.Current, settings);
            yield return Frames();
            AppLaunchHost.Hold();
            AppLaunchHost.Ready();
            yield return Frames();
            yield return Tap(((ConsentView)Host.EntryPage).NoButton);
            var choose = Host.EntryPage as ChooseView;
            Assert.IsNotNull(choose, "the one page");
            Assert.IsNotNull(choose.QuickChip(AppShellActions.Mode), "its quick icons");
            var service = AppProfileHost.Service;
            string mode = service.Resolved.Options.Mode;
            yield return Tap(choose.QuickChip(AppShellActions.Mode));
            Assert.AreNotEqual(mode, service.Resolved.Options.Mode, "Light or dark: one tap, the other mode");
            Assert.AreEqual(AppWords.Get(service.Resolved.Options.Mode == "dark" ? "mode_dark" : "mode_light"), choose.QuickChip(AppShellActions.Mode).Words, "its words: the state now");
            yield return Tap(choose.QuickChip(AppShellActions.TextSize));
            Assert.AreEqual("s", service.Profile.text, "the text size: one tap, the next");
            // - round L3g: the language left the quick icons (the visit page asks it, the top chip changes it)
            Assert.IsNull(choose.QuickChip(AppShellActions.Language), "no language among the quick icons");
            yield return Tap(choose.Choice(OnboardingQuestions.Style).Query<Button>(className: "ts-choice__opt").ToList()[1]);
            Assert.AreEqual("playful", service.Profile.theme);
            Assert.IsTrue(Host.Root.ClassListContains("ts-style-balloons"), "the page restyles in the same frame");
            service.Set(ProfileService.Text, "", ProfileService.SettingsSource);
            service.Set(ProfileService.Theme, "", ProfileService.SettingsSource);
            service.Set(ProfileService.Mode, "", ProfileService.SettingsSource);
            service.Set(ProfileService.Lang, "", ProfileService.SettingsSource);
        }

        [UnityTest]
        public IEnumerator SkipOnTheLook_LandsOnAzusWelcome_OnMyOwn_ThenContinueWithoutCamera_IsTheWallsPhoto()
        {
            yield return ToTheLook();
            yield return Tap(((ChooseView)Host.EntryPage).SkipButton);
            var hello = Host.EntryPage as HelloView;
            Assert.IsNotNull(hello, "Skip: Azu's welcome, never past it");
            yield return Tap(hello.OwnButton);
            var panel = Host.EntryPage as CameraPageView;
            Assert.IsNotNull(panel, "then the camera's panel");
            Assert.AreEqual(0, _cam.Asked);
            yield return Tap(panel.LaterButton);
            Assert.AreEqual(0, _cam.Asked, "Continue without camera: no request");
            Assert.IsNull(Host.EntryPage, "the pages end");
            Assert.AreEqual(RouterRule.Main, AppScreens.Router.View, "the wall's photo");
            Assert.IsTrue(AppLaunchHost.State.CamLater, "the camera asked later (the wall's mark)");
            Assert.AreEqual("own", AppLaunchHost.State.Visitor.Pages.Entry, "On my own remembered");
            Assert.IsFalse(AppLaunchHost.ArRunning);
        }

        [UnityTest]
        public IEnumerator ContinueWithoutCamera_LeavesTheQuietMark_ItsTurnOnOpensThePanelAgain_AndAllowWakesTheWall()
        {
            // - the mark belongs to the real launch (a run that starts on the wall never shows it)
            AppLaunch.Preset = LaunchPreset.Real;
            yield return ToTheLook();
            yield return Tap(((ChooseView)Host.EntryPage).SkipButton);
            yield return Tap(((HelloView)Host.EntryPage).OwnButton);
            yield return Tap(((CameraPageView)Host.EntryPage).LaterButton);
            Assert.IsNull(Host.EntryPage, "precondition: the wall's photo");
            var pop = MainScreenHost.Current?.ArPop;
            Assert.IsNotNull(pop, "precondition: the main screen's AR pop");
            yield return Until(() => pop.View.Notice != null && pop.Open);
            var mark = pop.View.Notice;
            Assert.IsNotNull(mark, "Continue without camera: the quiet mark out of the AR button");
            Assert.IsTrue(mark.Compact, "a mark: one line");
            Assert.AreEqual(AppWords.Get("ar_nocam"), mark.Words, "its words");
            Assert.AreEqual("off", pop.Button.Status, "the AR button's dot: off");
            var turnOn = mark.Q<VisualElement>(ArStatusPanelView.ActName(ArStatusRule.ActCamera));
            Assert.IsNotNull(turnOn, "its Turn on the camera");
            yield return Tap(turnOn);
            var panel = Host.EntryPage as CameraPageView;
            Assert.IsNotNull(panel, "Turn on the camera: the camera's panel again, over the wall");
            Assert.AreEqual(RouterRule.Main, AppScreens.Router.View);
            yield return Until(() => !pop.Open);
            Assert.IsFalse(pop.Open, "the mark leaves while the panel is up");
            yield return Tap(panel.AllowButton);
            Assert.AreEqual(1, _cam.Asked, "Allow: the phone's request");
            Assert.IsNull(Host.EntryPage, "allowed: the wall");
            Assert.IsTrue(AppLaunchHost.ArRunning, "the AR session starts");
            yield return Until(() => pop.View.Notice == null || pop.View.Notice.Words != AppWords.Get("ar_nocam"));
            Assert.IsTrue(pop.View.Notice == null || pop.View.Notice.Words != AppWords.Get("ar_nocam"), "the camera on: no mark");
        }

        [UnityTest]
        public IEnumerator AzusWelcome_SaysHisLineThenHisQuestion_FromTheWallsPack_EachWordLitAsSaid()
        {
            yield return ToTheLook();
            yield return Tap(((ChooseView)Host.EntryPage).SkipButton);
            var hello = Host.EntryPage as HelloView;
            Assert.IsNotNull(hello, "precondition: Azu's welcome");
            Assert.IsNotNull(hello.Voice, "the launch gives Azu his voice");
            string line = hello.Line.Words, ask = hello.Ask.Words;
            Assert.AreEqual("en", AppWords.Language, "precondition: the run's visitor reads English");
            Assert.AreEqual("I know every story in Lisbon's tiles, from before the earthquake.", line, "the wall's own line over the framework's");
            var output = new TileStories.DevTools.ManualAudioOutput();
            var voice = new HelloVoice(Host, output, Session.Config.guide.voice);
            hello.UseVoice(voice);
            yield return Until(() => output.PlayCount == 1);
            Assert.AreEqual(1, output.PlayCount, "his line plays once he has formed");
            Assert.AreEqual((0, true, ""), (voice.LineAt, voice.Recorded[0], voice.Failure), "the line, from its recording");
            Assert.AreEqual(line, voice.Voice.Recording.text, "the recording says the page's words");
            Assert.AreEqual((-1, -1), hello.Lit, "nothing lit before the clip moves");
            var t = voice.Voice.Recording.words;
            output.Time = (t[4] + t[5]) / 2f;
            yield return Frames(2);
            Assert.AreEqual((0, 2), hello.Lit, "the third word lit as it is said");
            Assert.AreEqual(2, TsReadAlong.Of(hello.Line)?.Word, "the read-along on the line, its head on the third word");
            StringAssert.DoesNotContain("<mark", hello.Line.text, "no rich-text mark: the words stay as written");
            Assert.AreEqual(line, hello.Line.Words, "the words themselves unchanged");
            output.Advance(output.Length + 1f);
            yield return Until(() => output.PlayCount == 2);
            Assert.AreEqual((1, true), (voice.LineAt, voice.Recorded[1]), "then his question, from its recording");
            Assert.AreEqual(ask, voice.Voice.Recording.text);
            Assert.AreEqual(hello.Line.Words, hello.Line.text, "the line unlit once said");
            t = voice.Voice.Recording.words;
            output.Time = (t[0] + t[1]) / 2f;
            yield return Frames(2);
            Assert.AreEqual((1, 0), hello.Lit, "the question's first word lit");
            output.Advance(output.Length + 1f);
            yield return Until(() => !voice.Speaking);
            Assert.AreEqual((2, -1, -1), (voice.LineAt, hello.Lit.Line, hello.Lit.Word), "both said: nothing lit");
            Assert.AreEqual(hello.Ask.Words, hello.Ask.text);
        }

        [UnityTest]
        public IEnumerator AChildWithAGrownUp_TheGuardiansYesThenTheChilds_ByRealTaps_TheLookPageOpensInPlayfulAndFun()
        {
            var session = AppMetrics.Session;
            AppMetrics.Session = null;
            try
            {
                AppLaunchHost.Begin(DeviceStateStore.Current, new AppScreensSettings());
                yield return Frames();
                AppLaunchHost.Hold();
                AppLaunchHost.Ready();
                yield return Frames();
                var service = AppProfileHost.Service;
                Assert.AreEqual(("expert", false), (service.Profile.audience, Host.Root.ClassListContains("ts-style-balloons")), "precondition: an adult's defaults");
                var consent = Host.EntryPage as ConsentView;
                Assert.IsNotNull(consent, "precondition: the consent's page");
                yield return Tap(consent.ChildButton);
                Assert.AreEqual(ConsentStep.Guardian, consent.Step, "A child, with a grown-up: the guardian's page");
                yield return Tap(consent.YesButton);
                Assert.AreEqual(ConsentStep.Assent, consent.Step, "the guardian's yes: the child's own page");
                yield return Tap(consent.YesButton);
                var choose = Host.EntryPage as ChooseView;
                Assert.IsNotNull(choose, "the child's yes: the pages");
                Assert.AreEqual("@look", AppFlowRule.PageNow(AppLaunchHost.State, new AppFlowConfig()).Question, "the look page first");
                Assert.AreEqual(("playful", "fun"), (service.Profile.theme, service.Profile.audience), "Playful and Fun, as the child's own picks");
                Assert.IsTrue(Host.Root.ClassListContains("ts-style-balloons"), "the look page shows in Playful");
            }
            finally
            {
                AppMetrics.Session = session;
                var service = AppProfileHost.Service;
                service.Set(ProfileService.Theme, "", ProfileService.SettingsSource);
                service.Set(ProfileService.Audience, "", ProfileService.SettingsSource);
            }
        }
    }
}
