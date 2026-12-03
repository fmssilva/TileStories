using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Tests
{
    // The camera's paths on the real LivingRoomScene with the stand-in permission, through real taps.
    // Round L3g's order: Start (hands over by itself) -> the consent (No) -> the look -> the visit -> Azu's welcome -> the camera's
    // panel; Turn on the camera -> the phone's request (the stand-in) -> the wall, the AR session enabled only then; refused -> the off
    // panel -> Continue with the photo -> the wall's photo; Without the camera = Explore: refused -> Explore (its row: the panel again ->
    // the wall); Skip on the look -> Azu's welcome -> On my own -> Continue without camera -> the wall's photo, no AR.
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

        [UnityTest]
        public IEnumerator OnChoose_EachQuickIcon_IsOneRealTap_ItsEffectAtOnce_AndALookPickRestylesThePage()
        {
            _cam.State = CameraPermission.Allowed;
            yield return ToTheLook();
            var choose = Host.EntryPage as ChooseView;
            Assert.IsNotNull(choose, "the look page");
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
            Assert.AreEqual("playful", service.Profile.style);
            Assert.IsTrue(Host.Root.ClassListContains("ts-style-playful"), "the page restyles in the same frame");
            service.Set(ProfileService.Text, "", ProfileService.SettingsSource);
            service.Set(ProfileService.Style, "", ProfileService.SettingsSource);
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
    }
}
