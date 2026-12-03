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
    // M2b3: Start → the consent (No) → Hello → Choose → the camera's page; Allow → the phone's request (the stand-in) → the wall, the
    // AR session enabled only then; refused → the off page → Try again → the wall; refused → Explore without the camera → Explore
    // (its row asks again → the wall); Skip on Hello → the request alone still comes.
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

        // Start, No, Hello's Let's go, Choose's Let's go: the camera's page
        private IEnumerator ToTheCameraPage()
        {
            AppLaunchHost.Begin(DeviceStateStore.Current, new AppScreensSettings());
            yield return Frames();
            yield return Tap(((StartView)Host.View).GoButton);
            yield return Tap(((ConsentView)Host.EntryPage).NoButton);
            yield return Tap(((HelloView)Host.EntryPage).GoButton);
            yield return Tap(((ChooseView)Host.EntryPage).GoButton);
        }

        [UnityTest, Category("Core")]
        public IEnumerator Allow_AsksThePhone_ThenTheWall_AndTheARSessionWaitsForTheAllow()
        {
            yield return ToTheCameraPage();
            var page = Host.EntryPage as CameraPageView;
            Assert.IsNotNull(page, "after Choose: the camera's page");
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
        public IEnumerator Refused_ShowsTheOffPage_AndTryAgainAllowed_GoesToTheWall()
        {
            _cam.Answer = false;
            yield return ToTheCameraPage();
            yield return Tap(((CameraPageView)Host.EntryPage).AllowButton);
            var page = Host.EntryPage as CameraPageView;
            Assert.IsNotNull(page);
            Assert.IsTrue(page.Off, "refused: the camera is off");
            Assert.IsFalse(AppLaunchHost.ArRunning);
            Assert.AreEqual(page.SettingsButton.worldBound.width, page.RetryButton.worldBound.width, 0.5f, "Open Settings and Try again, equal in width");
            Assert.Less(page.SettingsButton.worldBound.yMin, page.RetryButton.worldBound.yMin, "in their order");
            Assert.Less(page.RetryButton.worldBound.yMin, page.ExploreButton.worldBound.yMin);
            _cam.Answer = true;
            yield return Tap(page.RetryButton);
            Assert.AreEqual(2, _cam.Asked);
            Assert.IsNull(Host.EntryPage, "Try again allowed: the wall");
            Assert.IsTrue(AppLaunchHost.ArRunning);
        }

        [UnityTest]
        public IEnumerator ExploreWithoutTheCamera_IsHome_AndItsRowAsksAgain()
        {
            _cam.Answer = false;
            yield return ToTheCameraPage();
            yield return Tap(((CameraPageView)Host.EntryPage).AllowButton);
            yield return Tap(((CameraPageView)Host.EntryPage).ExploreButton);
            Assert.IsNull(Host.EntryPage, "the pages end");
            Assert.AreEqual(RouterRule.Explore, AppScreens.Router.View, "Explore is home");
            var explore = Host.View as ExploreView;
            Assert.IsNotNull(explore, "Explore's view");
            Assert.IsTrue(explore.CameraRowShown, "the row Turn on the camera");
            Assert.AreEqual(AppWords.Get("explore_title"), explore.Title.Words);
            Assert.IsFalse(AppLaunchHost.ArRunning);
            _cam.Answer = true;
            yield return Tap(explore.CameraRow);
            Assert.AreEqual(RouterRule.Main, AppScreens.Router.View, "allowed from Explore: the wall");
            Assert.IsTrue(AppLaunchHost.ArRunning);
        }

        [UnityTest]
        public IEnumerator OnChoose_EachQuickIcon_IsOneRealTap_ItsEffectAtOnce_AndALookPickRestylesThePage()
        {
            _cam.State = CameraPermission.Allowed;
            AppLaunchHost.Begin(DeviceStateStore.Current, new AppScreensSettings());
            yield return Frames();
            yield return Tap(((StartView)Host.View).GoButton);
            yield return Tap(((ConsentView)Host.EntryPage).NoButton);
            yield return Tap(((HelloView)Host.EntryPage).GoButton);
            var choose = Host.EntryPage as ChooseView;
            Assert.IsNotNull(choose, "Choose");
            var service = AppProfileHost.Service;
            string mode = service.Resolved.Options.Mode;
            yield return Tap(choose.QuickChip(AppShellActions.Mode));
            Assert.AreNotEqual(mode, service.Resolved.Options.Mode, "Light or dark: one tap, the other mode");
            Assert.AreEqual(AppWords.Get(service.Resolved.Options.Mode == "dark" ? "mode_dark" : "mode_light"), choose.QuickChip(AppShellActions.Mode).Words, "its words: the state now");
            yield return Tap(choose.QuickChip(AppShellActions.TextSize));
            Assert.AreEqual("s", service.Profile.text, "the text size: one tap, the next");
            var lang = choose.QuickChip(AppShellActions.Language);
            if (AppProfileHost.Languages().Languages.Count > 1)
            {
                string before = AppWords.Language;
                yield return Tap(lang);
                Assert.AreNotEqual(before, AppWords.Language, "the language: one tap, the next");
            }
            else Assert.IsNull(lang, "a one-language wall: no language chip");
            yield return Tap(choose.Choice(OnboardingQuestions.Style).Query<Button>(className: "ts-choice__opt").ToList()[1]);
            Assert.AreEqual("playful", service.Profile.style);
            Assert.IsTrue(Host.Root.ClassListContains("ts-style-playful"), "the page restyles in the same frame");
            service.Set(ProfileService.Text, "", ProfileService.SettingsSource);
            service.Set(ProfileService.Style, "", ProfileService.SettingsSource);
            service.Set(ProfileService.Mode, "", ProfileService.SettingsSource);
            service.Set(ProfileService.Lang, "", ProfileService.SettingsSource);
        }

        [UnityTest]
        public IEnumerator SkipOnHello_TheCamerasRequestStillComes()
        {
            AppLaunchHost.Begin(DeviceStateStore.Current, new AppScreensSettings());
            yield return Frames();
            yield return Tap(((StartView)Host.View).GoButton);
            yield return Tap(((ConsentView)Host.EntryPage).NoButton);
            yield return Tap(((HelloView)Host.EntryPage).SkipButton);
            Assert.AreEqual(1, _cam.Asked, "Skip: the phone's request still comes");
            Assert.IsNull(Host.EntryPage, "allowed: the wall");
            Assert.IsTrue(AppLaunchHost.ArRunning);
        }
    }
}
