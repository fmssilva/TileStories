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
        public IEnumerator TheRealLaunch_ShowsStart_ItsButtonTappedGoesToTheWall_AndALaterLaunchHasNoButton()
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
            Assert.IsNotNull(start.GoButton, "a first run: the Start button");
            Assert.GreaterOrEqual(start.GoButton.worldBound.height, CardTestInput.TokenPx("--ts-touch-target") - 0.5f, "a target of at least the touch target");
            Assert.IsTrue(start.worldBound.Contains(start.GoButton.worldBound.center), "the button is on the screen");
            Assert.Less(start.Title.worldBound.yMax, start.GoButton.worldBound.yMin + 0.5f, "the name above the button");

            yield return CardTestInput.Tap(start.panel, start.GoButton.worldBound.center);
            for (int i = 0; i < 3; i++) yield return null;
            Assert.AreEqual(RouterRule.Main, AppScreens.Router.View, "Start's tap hands over to the wall");
            Assert.IsFalse(host.Covering);

            AppLaunchHost.Begin(DeviceStateStore.Current, new AppScreensSettings());
            for (int i = 0; i < 3; i++) yield return null;
            start = host.View as StartView;
            Assert.IsNotNull(start);
            Assert.IsNull(start.GoButton, "a later launch: the loading screen has no button");
            Assert.IsNotNull(start.LoadingLine, "Loading lines On: its line");
            AppLaunchHost.Hold();
            yield return null;
            Assert.AreEqual(RouterRule.Main, AppScreens.Router.View);
        }
    }
}
