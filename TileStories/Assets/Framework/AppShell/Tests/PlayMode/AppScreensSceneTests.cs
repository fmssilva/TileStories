using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Tests
{
    // The app's screens, Start and the loaders on the real LivingRoomScene.
    // The app's screens on the REAL LivingRoomScene: the run opens on the wall, the format on every root, a covering screen, Start.
    [Category("AppShell")]
    public class AppScreensSceneTests : SearchSceneFixture
    {
        private static AppScreensHost Host => Object.FindFirstObjectByType<AppScreensHost>();

        [UnityTearDown]
        public IEnumerator BackOnTheWall()
        {
            if (AppScreens.Router != null && AppScreens.Router.View != RouterRule.Main) AppScreens.Router.Go(RouterRule.Main, RouterRule.Closed, true);
            yield return null;
        }

        [UnityTest, Category("Core")]
        public IEnumerator TheRunOpensOnTheWall_ThePanelIsInDp_AndTheRootCarriesThePhonesFormat()
        {
            yield return null;
            Assert.AreEqual(LaunchPreset.Wall, AppLaunch.Preset, "precondition: the run's preset");
            var host = Host;
            Assert.IsNotNull(host, "the boot-made screens document");
            Assert.AreEqual(RouterRule.Main, AppScreens.Router.View);
            Assert.IsFalse(host.Covering, "nothing covers the wall");
            Assert.IsNull(host.View);
            var root = host.Root;
            CollectionAssert.IsSubsetOf(new[] { "ts-app", "ts-fmt-phone-p" }, root.GetClasses().ToList());
            Assert.IsFalse(root.ClassListContains("ts-fmt-land") || root.ClassListContains("ts-fmt-wide"));
            Assert.AreEqual(Screen.width, root.resolvedStyle.width, 0.5f, "one panel unit is one pixel (dp at scale 1)");
            var panel = Object.FindObjectsByType<UIDocument>(FindObjectsSortMode.None).First(d => d.gameObject != host.gameObject).panelSettings;
            Assert.AreEqual(PanelScaleMode.ConstantPixelSize, panel.scaleMode);
            Assert.AreEqual(1f, panel.scale, "the Editor never writes the asset's scale");
            foreach (var d in Object.FindObjectsByType<UIDocument>(FindObjectsSortMode.None).Where(d => d.rootVisualElement != null && d.rootVisualElement.ClassListContains("ts-app")))
                Assert.IsTrue(d.rootVisualElement.ClassListContains("ts-fmt-phone-p"), d.name + ": every marked root carries the format");
        }

        [UnityTest]
        public IEnumerator EachOfTheFourFrames_GivesTheLabsClasses()
        {
            var want = new (int w, int h, string[] classes)[]
            {
                (844, 390, new[] { "ts-fmt-phone-l", "ts-fmt-land" }),
                (820, 1180, new[] { "ts-fmt-tablet-p", "ts-fmt-wide" }),
                (1180, 820, new[] { "ts-fmt-tablet-l", "ts-fmt-land", "ts-fmt-wide" }),
            };
            foreach (var f in want)
            {
                using (new CardTestInput.FixedGameViewSize(f.w, f.h))
                {
                    for (int i = 0; i < 4; i++) yield return null;
                    Assert.AreEqual(f.w, Screen.width, "precondition: the frame " + f.w + "x" + f.h);
                    var fmt = Host.Root.GetClasses().Where(c => c.StartsWith("ts-fmt-")).ToList();
                    CollectionAssert.AreEqual(f.classes, fmt, f.w + "x" + f.h);
                    Assert.AreEqual(f.w, Host.Root.resolvedStyle.width, 0.5f, "a panel unit is one pixel at " + f.w + "x" + f.h);
                }
            }
            for (int i = 0; i < 4; i++) yield return null;
            CollectionAssert.AreEqual(new[] { "ts-fmt-phone-p" }, Host.Root.GetClasses().Where(c => c.StartsWith("ts-fmt-")).ToList(), "back on the run's frame");
        }

        [UnityTest]
        public IEnumerator GoExplore_CoversTheWall_ATapReachesNoMarker_AndBackReturns()
        {
            yield return null;
            AppScreens.Router.Go(RouterRule.Explore);
            yield return null;
            yield return null;
            var host = Host;
            Assert.IsTrue(host.Covering, "an opaque ground covers the wall");
            Assert.IsNotNull(host.View);
            var centre = new Vector2(Screen.width / 2f, Screen.height / 2f);
            Assert.IsTrue(ScreenUIHit.IsOverScreenUI(centre), "the app's root picks first: the wall gets no tap");
            Assert.AreEqual(RouterRule.Explore, AppScreens.Router.Back());
            yield return null;
            Assert.AreEqual(RouterRule.Main, AppScreens.Router.View);
            Assert.IsFalse(host.Covering);
        }

        [UnityTest, Category("Core")]
        public IEnumerator TheRealLaunch_ShowsStartWithNoButton_ItHandsOverAfterHoldAndReady_ThenTheNewOrderByRealTaps()
        {
            yield return null;
            AppLaunchHost.Begin(DeviceStateStore.Current, new AppScreensSettings());
            for (int i = 0; i < 3; i++) yield return null;
            var host = Host;
            var start = host.View as StartView;
            Assert.IsNotNull(start, "Start shows");
            Assert.IsTrue(host.Covering);
            Assert.AreEqual(AppWords.Get("start_title"), start.Title.Words);
            Assert.IsFalse(string.IsNullOrEmpty(start.Title.Words), "precondition: the word table holds Start's title");
            Assert.AreEqual(0, start.Query<Button>().ToList().Count, "round L3g: Start has no button");

            AppLaunchHost.Hold();
            for (int i = 0; i < 3; i++) yield return null;
            Assert.AreEqual(RouterRule.Start, AppScreens.Router.View, "the hold alone: Start stays until the launch is ready");
            AppLaunchHost.Ready();
            for (int i = 0; i < 3; i++) yield return null;
            Assert.AreEqual(RouterRule.Main, AppScreens.Router.View, "hold and ready: Start hands over to the wall by itself");
            Assert.IsFalse(host.Covering);
            // - the consent's page covers the wall in the same frame (the metrics on, never answered); a No, then the look, the visit
            var consent = host.EntryPage as ConsentView;
            Assert.IsNotNull(consent, "the consent's page over the wall");
            Assert.IsNotNull(consent.Lists.Q(className: ConsentView.YesListClass), "its two lists");
            yield return CardTestInput.Tap(consent.panel, consent.NoButton.worldBound.center);
            for (int i = 0; i < 3; i++) yield return null;
            Assert.AreEqual(ConsentAnswer.No, AppMetrics.Session.Consent);
            foreach (string page in new[] { "@look", "@visit" })
            {
                var choose = host.EntryPage as ChooseView;
                Assert.IsNotNull(choose, "a real tap: Choose's " + page + " page next");
                Assert.AreEqual(page, AppFlowRule.PageNow(AppLaunchHost.State, new AppFlowConfig()).Question);
                yield return CardTestInput.Tap(choose.panel, choose.GoButton.worldBound.center);
                for (int i = 0; i < 3; i++) yield return null;
            }
            var hello = host.EntryPage as HelloView;
            Assert.IsNotNull(hello, "then Azu's welcome");
            Assert.AreEqual(2, hello.Ways.childCount, "its two ways in");
            yield return CardTestInput.Tap(hello.panel, hello.OwnButton.worldBound.center);
            for (int i = 0; i < 3; i++) yield return null;
            Assert.IsNull(host.EntryPage, "On my own: the pages end on the wall (the Editor's camera is allowed)");
            Assert.AreEqual("own", AppLaunchHost.State.Visitor.Pages.Entry);

            AppLaunchHost.Begin(DeviceStateStore.Current, new AppScreensSettings());
            for (int i = 0; i < 3; i++) yield return null;
            start = host.View as StartView;
            Assert.IsNotNull(start);
            Assert.IsNotNull(start.LoadingLine, "Loading lines On: its line");
            AppLaunchHost.Hold();
            AppLaunchHost.Ready();
            yield return null;
            Assert.AreEqual(RouterRule.Main, AppScreens.Router.View);
        }

        // Frames of real time a wait may take before it fails (a transition of well under a second)
        private const float WaitSeconds = 4f;

        [UnityTest]
        public IEnumerator StartLeaves_ItsWordsFirst_ThenThePictureAndTheGroundClear_AndAtOnceUnderCalmAndReduceMotion()
        {
            yield return null;
            Assert.AreEqual(MotionLevel.Follow, ThemeController.Motion, "precondition: the run follows the look's motion");
            AppLaunchHost.Begin(DeviceStateStore.Current, new AppScreensSettings());
            for (int i = 0; i < 3; i++) yield return null;
            var host = Host;
            var start = host.View as StartView;
            Assert.IsNotNull(start, "precondition: Start shows");

            AppLaunchHost.Hold();
            AppLaunchHost.Ready();
            Assert.AreEqual(RouterRule.Main, AppScreens.Router.View);
            Assert.IsNull(host.View);
            Assert.IsFalse(host.Covering, "the ground itself is off: the wall takes taps again");
            Assert.IsNotNull(start.panel, "Start is still drawn: it fades away");
            Assert.IsNotNull(host.Root.Q(className: AppScreensHost.GroundLeavingClass), "a ground stands in under it while it leaves");
            AppLaunchHost.Hold();
            AppLaunchHost.Ready();
            Assert.AreEqual(RouterRule.Main, AppScreens.Router.View, "a second hand-over while it leaves changes nothing");

            bool wordsFirst = false;
            float until = Time.realtimeSinceStartup + WaitSeconds;
            while (start.panel != null && Time.realtimeSinceStartup < until)
            {
                if (start.Band.resolvedStyle.opacity < 0.5f && start.resolvedStyle.opacity > 0.99f) wordsFirst = true;
                yield return null;
            }
            Assert.IsNull(start.panel, "then Start is gone");
            Assert.IsTrue(wordsFirst, "the words had left while the picture still stood");
            yield return null;
            Assert.IsNull(host.Root.Q(className: AppScreensHost.GroundLeavingClass), "and the stand-in ground went with it");
            // - the first pages end (a No, Skip to Azu's welcome, On my own; the Editor's camera is allowed): the next launches are later ones
            AppLaunchHost.Answer(false, ConsentWho.None);
            AppLaunchHost.PagesSkip();
            AppLaunchHost.PagesEntry(AppLaunchHost.EntryOwn);

            var (level, cut) = (ThemeController.Motion, ThemeController.ReduceCut);
            try
            {
                foreach (var still in new[] { MotionLevel.Reduced, MotionLevel.Calm })
                {
                    ThemeController.SetMotion(still, false);
                    AppLaunchHost.Begin(DeviceStateStore.Current, new AppScreensSettings());
                    for (int i = 0; i < 3; i++) yield return null;
                    start = host.View as StartView;
                    Assert.IsNotNull(start, "precondition: Start shows (" + still + ")");
                    AppLaunchHost.Hold();
                    AppLaunchHost.Ready();
                    Assert.AreEqual(RouterRule.Main, AppScreens.Router.View);
                    Assert.IsNull(start.panel, still + ": Start goes at once");
                    Assert.IsNull(host.Root.Q(className: AppScreensHost.GroundLeavingClass), still + ": no ground lingers");
                }
            }
            finally { ThemeController.SetMotion(level, cut); }
        }

        [UnityTest]
        public IEnumerator ALivePushOfTheScreensSettings_PlaysTheLaunchAgain_FromTheNewSettings()
        {
            yield return null;
            AppLaunchHost.Begin(DeviceStateStore.Current, new AppScreensSettings());
            for (int i = 0; i < 3; i++) yield return null;
            var host = Host;
            Assert.IsNotNull((host.View as StartView)?.LoadingLine, "precondition: Start with its loading line");
            Assert.AreEqual("azulejo_blue", Picture(host).name, "precondition: no picture named: the framework's tile picture");

            // - a visitor who never passed the first pages: Start again, drawn from the new settings
            AppLaunchHost.UseSettings(new AppScreensSettings { start = new StartScreenSettings { lines = false, picture = "images/lisbon_1755" } });
            yield return null;
            var start = host.View as StartView;
            Assert.IsNotNull(start, "Start shows again");
            Assert.IsNull(start.LoadingLine, "Loading lines Off: no line");
            Assert.AreEqual("lisbon_1755", Picture(host).name, "the wall's own picture");
            AppLaunchHost.Hold();
            AppLaunchHost.Ready();
            yield return null;
            Assert.AreEqual(RouterRule.Main, AppScreens.Router.View);
            AppLaunchHost.Answer(false, ConsentWho.None);
            AppLaunchHost.PagesSkip();
            AppLaunchHost.PagesEntry(AppLaunchHost.EntryOwn);

            // - once passed: the loading screen, which holds, then hands over by itself
            float began = Time.realtimeSinceStartup;
            AppLaunchHost.UseSettings(new AppScreensSettings { start = new StartScreenSettings { hold = 1 } });
            yield return null;
            start = host.View as StartView;
            Assert.IsNotNull(start, "Start shows again from the wall");
            Assert.IsNotNull(start.LoadingLine);
            while (AppScreens.Router.View != RouterRule.Main && Time.realtimeSinceStartup < began + WaitSeconds) yield return null;
            Assert.AreEqual(RouterRule.Main, AppScreens.Router.View, "the hold handed over by itself");
            Assert.GreaterOrEqual(Time.realtimeSinceStartup - began, 0.95f, "after its second");

            // - Show Start Off while Start holds: the wall at once, and the old hold hands nothing over later
            AppLaunchHost.UseSettings(new AppScreensSettings { start = new StartScreenSettings { hold = 1 } });
            yield return null;
            Assert.AreEqual(RouterRule.Start, AppScreens.Router.View, "precondition: Start holds");
            AppLaunchHost.UseSettings(new AppScreensSettings { start = new StartScreenSettings { on = false, hold = 1 } });
            Assert.AreEqual(RouterRule.Main, AppScreens.Router.View, "Show Start Off: the wall");
            AppScreens.Router.Go(RouterRule.Explore);
            began = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup < began + 1.3f) yield return null;
            Assert.AreEqual(RouterRule.Explore, AppScreens.Router.View, "the ended hold moved nothing");
        }

        [UnityTest]
        public IEnumerator AtTextXL_TheAppsNameStaysOnOneLine_AndIsItsOwnSizeAgainAtTheNormalStep()
        {
            yield return null;
            AppLaunchHost.Begin(DeviceStateStore.Current, new AppScreensSettings());
            for (int i = 0; i < 6; i++) yield return null;
            var start = Host.View as StartView;
            Assert.IsNotNull(start, "precondition: Start shows");
            float normal = start.Title.resolvedStyle.fontSize;
            float oneLine = start.Title.worldBound.height;
            Assert.Greater(normal, 0f);
            Assert.AreEqual(-1, start.Title.Words.IndexOf(' '), "precondition: the name is one word");
            var service = AppProfileHost.Service;
            try
            {
                service.Set(ProfileService.Text, "xl", ProfileService.StudySource);
                for (int i = 0; i < 8; i++) yield return null;
                Assert.IsTrue(Host.Root.ClassListContains("ts-text-xl"), "precondition: the root carries the XL step");
                float room = start.Title.parent.contentRect.width;
                float word = start.Title.MeasureTextSize(start.Title.Words, 0f, VisualElement.MeasureMode.Undefined, 0f, VisualElement.MeasureMode.Undefined).x;
                Assert.LessOrEqual(word, room + 0.5f, "the name fits its column: it never breaks inside the word");
                Assert.Less(start.Title.worldBound.height, oneLine * 1.6f, "one line (its XL size, never two lines' height)");
                Assert.Greater(start.Title.resolvedStyle.fontSize, normal - 0.5f, "XL never makes the name smaller than the normal step");
                Assert.IsTrue(start.worldBound.Contains(start.Title.worldBound.center), "Start's name is still on the screen");
            }
            finally { service.Set(ProfileService.Text, "", ProfileService.StudySource); }
            for (int i = 0; i < 8; i++) yield return null;
            Assert.AreEqual(normal, start.Title.resolvedStyle.fontSize, 0.5f, "back at the normal step: its own size again");
        }

        [UnityTest]
        public IEnumerator StartsPicture_DriftsSlowly_AndStandsStillUnderReduceMotion()
        {
            yield return null;
            Assert.AreEqual(MotionLevel.Follow, ThemeController.Motion, "precondition: the run follows the look's motion");
            AppLaunchHost.Begin(DeviceStateStore.Current, new AppScreensSettings());
            yield return null;
            var start = Host.View as StartView;
            Assert.IsNotNull(start, "precondition: Start shows");
            float until = Time.realtimeSinceStartup + WaitSeconds;
            while (!start.Backdrop.Drifting && Time.realtimeSinceStartup < until) yield return null;
            Assert.IsTrue(start.Backdrop.Drifting, "the picture drifts");
            float began = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup < began + 1.5f) yield return null;
            float scale = start.Backdrop.Picture.resolvedStyle.scale.value.x;
            Assert.Greater(scale, 1f, "after a second and a half it has begun to grow");
            Assert.Less(scale, 1.04f, "slowly: far from its far scale (a jump there would be no drift)");

            var (level, cut) = (ThemeController.Motion, ThemeController.ReduceCut);
            try
            {
                ThemeController.SetMotion(MotionLevel.Reduced, false);
                AppLaunchHost.Hold();
                AppLaunchHost.Ready();
                AppLaunchHost.Begin(DeviceStateStore.Current, new AppScreensSettings());
                began = Time.realtimeSinceStartup;
                while (Time.realtimeSinceStartup < began + 0.6f) yield return null;
                start = Host.View as StartView;
                Assert.IsNotNull(start, "precondition: Start shows again");
                Assert.IsFalse(start.Backdrop.Drifting, "Reduce Motion: no drift");
                Assert.AreEqual(1f, start.Backdrop.Picture.resolvedStyle.scale.value.x, 0.0005f, "the picture at rest");
            }
            finally { ThemeController.SetMotion(level, cut); }
        }

        private static Texture Picture(AppScreensHost host) =>
            ((StartView)host.View).Backdrop.Picture.resolvedStyle.backgroundImage.texture;

        [UnityTest]
        public IEnumerator TheLoaders_MoveUnderTheLooksMotion_AndStandStillUnderCalmAndReduceMotion()
        {
            yield return null;
            Assert.AreEqual(MotionLevel.Follow, ThemeController.Motion, "precondition: the run follows the look's motion");
            var tiles = new TsTiles();
            var spinner = new TsSpinner();
            var skeleton = new TsSkeleton();
            var layer = Host.EntryLayer;
            layer.Add(tiles);
            layer.Add(spinner);
            layer.Add(skeleton);
            var (level, cut) = (ThemeController.Motion, ThemeController.ReduceCut);
            try
            {
                var each = tiles.Query(className: TsTiles.TileClass).ToList();
                Assert.AreEqual(TsTiles.Count, each.Count, "five tiles");
                var low = new bool[TsTiles.Count];
                var full = new bool[TsTiles.Count];
                bool turned = false, breathed = false;
                float until = Time.realtimeSinceStartup + WaitSeconds;
                while (Time.realtimeSinceStartup < until && !(low.All(x => x) && full.All(x => x) && turned && breathed))
                {
                    for (int i = 0; i < each.Count; i++)
                    {
                        if (each[i].ClassListContains(TsTiles.LowClass)) low[i] = true;
                        else full[i] = true;
                    }
                    turned |= spinner.ClassListContains(TsSpinner.TurnClass);
                    breathed |= skeleton.ClassListContains(TsSkeleton.LowClass);
                    yield return null;
                }
                Assert.IsTrue(tiles.Moving && spinner.Turning && skeleton.Breathing, "the three loaders move");
                Assert.IsTrue(low.All(x => x) && full.All(x => x), "every tile was low and full in turn");
                Assert.IsTrue(turned, "the spinner turns");
                Assert.IsTrue(breathed, "the skeleton breathes");
                Assert.Greater(each[0].worldBound.width, 0f, "precondition: the tiles are laid out");

                foreach (var still in new[] { MotionLevel.Reduced, MotionLevel.Calm })
                {
                    ThemeController.SetMotion(still, false);
                    for (int i = 0; i < 4; i++) yield return null;
                    Assert.IsFalse(tiles.Moving || spinner.Turning || skeleton.Breathing, still + ": the loaders stand still");
                    Assert.IsFalse(each.Any(t => t.ClassListContains(TsTiles.LowClass)), still + ": every tile full");
                    Assert.IsFalse(spinner.ClassListContains(TsSpinner.TurnClass) || skeleton.ClassListContains(TsSkeleton.LowClass), still + ": no loader mid-move");
                    ThemeController.SetMotion(MotionLevel.Follow, false);
                    for (int i = 0; i < 4; i++) yield return null;
                    Assert.IsTrue(tiles.Moving && spinner.Turning && skeleton.Breathing, "back under the look's motion they move again");
                }
            }
            finally
            {
                ThemeController.SetMotion(level, cut);
                tiles.RemoveFromHierarchy();
                spinner.RemoveFromHierarchy();
                skeleton.RemoveFromHierarchy();
            }
        }
    }
}
