// The wall plan on LivingRoom: shown pointing away, hidden when back.
// WorldStatesDemo.Away (1.2.8's ▶ Away) lays a piece and turns the Mock till the whole wall leaves the free area; a real loss, a lowered phone, wall.minimap and off_wall.plan_after_s;
// the plan clears the system notices' dock; Find's minimap untouched. Prints (Explicit): Away in the 4 looks, with a notice in the dock → TestEvidence/rounds/U-WC2-8e (U-WC2-8e, §19 R8).
using System.Collections;
using System.IO;
using System.Linq;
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
    [Category("Wall")]
    public class WallPlanSceneTests : SearchSceneFixture
    {
        private static string Folder => Directory.CreateDirectory(Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-WC2-8e"))).FullName;
        private static readonly (string theme, string mode)[] Looks = { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") };
        private const string NoticeId = "test-plan-notice";

        private WorldLayer Layer => WorldLayer.Of(Session);
        private WallPlanFlow Plan => Layer.WallPlan;
        private WallArSessionHost Ar => WallArSessionHost.Of(Session);
        private MockLocalizationProvider Mock => Session.GetComponent<MockLocalizationProvider>();
        private string _minimapWas;

        [UnitySetUp]
        public IEnumerator Keep()
        {
            _minimapWas = AppSettings.Service.Choice(WallRegistrations.Minimap);
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            AppSettings.Service.Set(WallRegistrations.Minimap, _minimapWas);
            Layer.App.off_wall.plan_after_s = WorldCell.Empty;
            AppNoticesHost.Current?.Dock?.Put(NoticeId, null);
            Ar.DeviceStandIn = null;
            Mock.Device = DeviceTracking.Tracking;
            Mock.LockEveryS = 0.5f;
            Mock.Lock();
            yield return Until(() => Ar.State == ArSessionState.Tracking);
            WorldStatesDemo.Reset(Session);
            Layer.OffWall.Forget();
            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
            yield return Wait(0.3f);
        }

        private static IEnumerator Until(System.Func<bool> done, float seconds = 5f)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (!done() && Time.realtimeSinceStartup < end) yield return null;
        }

        private bool Drawn => Plan.Shown && Plan.View != null && Plan.View.panel != null && Plan.View.resolvedStyle.display == DisplayStyle.Flex && Plan.View.worldBound.width > 0f;

        private IEnumerator Away()
        {
            Assert.IsTrue(WorldStatesDemo.Away(Session, true), "the demo turns away (a piece laid, the Mock turned)");
            yield return null;
            yield return null;
            Assert.IsFalse(Plan.WallSeen, "precondition: the whole wall is out of the free area");
        }

        [UnityTest]
        public IEnumerator Away_ShowsAfterOneSecond_TopRight_HidesAsSoonAsTheWallIsBack()
        {
            Assert.AreEqual(WallPlanMode.Auto, WallPlanFlow.Mode, "precondition: wall.minimap auto");
            Assert.AreEqual(1.0, Plan.PlanAfterS, 1e-9, "off_wall.plan_after_s: the framework's 1 s");
            yield return Wait(0.5f);
            Assert.IsTrue(Plan.WallSeen, "on the wall: the wall is seen");
            Assert.IsFalse(Plan.Shown, "on the wall: no plan");
            yield return Away();
            yield return Wait(0.7f);
            Assert.IsFalse(Plan.Shown, "0.7 s away: not yet");
            yield return Wait(0.6f);
            Assert.IsTrue(Drawn, "after 1 s away: the plan on the screen");
            var frame = ScreenFrame.Of(Camera.main);
            var area = Layer.FreeArea(frame);
            var box = Plan.Box.Value;
            Assert.AreEqual(area.Right, box.xMax, 1f, "at the free area's right edge");
            Assert.LessOrEqual(box.yMin - area.T, (float)WorldLayer.Gap + box.height, "top right, under the head");
            Assert.GreaterOrEqual(box.yMin, area.T - 0.5f, "never over the top bars");
            Assert.AreEqual(TsMiniPlan.WallSize, Plan.View.worldBound.width, 1f, "the kit's wall plan size");
            Assert.AreEqual(0, Plan.Plan.Segments.Count, "the test room has no plane: no wall invented, its places only (the faces: WallPlanPanoramaTests)");
            Assert.Greater(Plan.Plan.Places.Count, 1, "its places");
            Assert.GreaterOrEqual(Plan.Plan.Lit, 0, "the open place lit");
            Assert.IsNotNull(Plan.View.BeaconView?.Centre, "the beacon on the lit place");
            Assert.AreEqual(AppWords.Get(WallPlanFlow.MetreWord), Plan.Plan.Metre, "the 1 m words");
            Assert.AreEqual("1 m", AppWords.Get(WallPlanFlow.MetreWord));
            Assert.IsTrue(WorldStatesDemo.Away(Session, false), "turn back");
            yield return null;
            yield return null;
            yield return null;
            Assert.IsTrue(Plan.WallSeen, "the wall back in view");
            Assert.IsFalse(Plan.Shown, "gone at once");
            Assert.AreEqual(DisplayStyle.None, Plan.View.resolvedStyle.display, "hidden on the screen too");
        }

        [UnityTest]
        public IEnumerator TheConeTurns_TheWallStays()
        {
            yield return Away();
            yield return Wait(1.3f);
            Assert.IsTrue(Plan.Shown);
            float bearing = Plan.Plan.Bearing;
            var wall = Plan.Plan.Segments.ToList();
            var cam = Camera.main.transform;
            Mock.Place(new Pose(cam.position, Quaternion.AngleAxis(20f, Vector3.up) * cam.rotation));
            yield return Wait(0.3f);
            Assert.IsTrue(Plan.Shown, "still away");
            Assert.AreEqual(20f, Mathf.Abs(Mathf.DeltaAngle(bearing, Plan.Plan.Bearing)), 1f, "the cone turns with the camera");
            CollectionAssert.AreEqual(wall, Plan.Plan.Segments, "the wall stays fixed on top");
        }

        [UnityTest]
        public IEnumerator ARealLoss_NeverShowsThePlan_OnlyTheQuestion()
        {
            yield return Away();
            yield return Wait(1.3f);
            Assert.IsTrue(Plan.Shown, "precondition: shown away");
            Mock.LockEveryS = 0f;
            Ar.DeviceStandIn = DeviceTracking.None;
            yield return Until(() => Ar.State == ArSessionState.Lost);
            Assert.AreEqual(ArSessionState.Lost, Ar.State);
            yield return null;
            Assert.IsFalse(Plan.Shown, "lost: the plan goes at once");
            yield return Wait(2.5f);
            Assert.IsFalse(Plan.Shown, "never while lost");
        }

        [UnityTest]
        public IEnumerator ALoweredPhone_NeverShowsThePlan()
        {
            yield return Away();
            var cam = Camera.main.transform;
            Mock.Place(new Pose(cam.position, Quaternion.AngleAxis(70f, cam.right) * cam.rotation));
            yield return Wait(2.2f);
            Assert.IsTrue(Layer.Lowered, "precondition: lowered (1.5 s past the tilt)");
            Assert.IsFalse(Plan.Shown, "lowered: no plan");
        }

        [UnityTest]
        public IEnumerator Settings_OffNever_AlwaysOnTheWallToo_TheDataIsRead()
        {
            AppSettings.Service.Set(WallRegistrations.Minimap, "always");
            yield return Wait(0.3f);
            Assert.IsTrue(Plan.WallSeen && Drawn, "always: on the wall too");
            AppSettings.Service.Set(WallRegistrations.Minimap, "off");
            yield return Away();
            yield return Wait(2f);
            Assert.IsFalse(Plan.Shown, "off: never");
            AppSettings.Service.Set(WallRegistrations.Minimap, "auto");
            Layer.App.off_wall.plan_after_s = 2f;
            Assert.AreEqual(2.0, Plan.PlanAfterS, 1e-6, "app/world.json › off_wall.plan_after_s");
            WorldStatesDemo.Away(Session, false);
            yield return Wait(0.2f);
            yield return Away();
            yield return Wait(1.5f);
            Assert.IsFalse(Plan.Shown, "plan_after_s 2: not at 1.5 s");
            yield return Wait(0.8f);
            Assert.IsTrue(Plan.Shown, "plan_after_s 2: at 2 s");
        }

        [UnityTest]
        public IEnumerator ThePlan_ClearsTheSystemNotices_AndTheChevron()
        {
            var dock = AppNoticesHost.Current.Dock;
            dock.Put(NoticeId, new TsNotice("Offline", "system", "info") { Compact = true });
            yield return Away();
            yield return Wait(1.3f);
            Assert.IsTrue(Drawn, "precondition: the plan shown");
            var notice = dock.worldBound;
            Assert.Greater(notice.height, 0f, "precondition: the notice in the dock");
            Assert.IsFalse(Plan.Box.Value.Overlaps(notice), "the plan slides under the system notices' dock");
            Assert.Contains(Plan.Box.Value, Layer.ScreenObstacles(), "the plan is an obstacle the chevron and the pills keep clear of");
        }

        [UnityTest]
        public IEnumerator FindsMinimap_IsUntouched()
        {
            yield return Away();
            yield return Wait(1.3f);
            Assert.IsTrue(Plan.Shown);
            foreach (var doc in Object.FindObjectsByType<UIDocument>(FindObjectsSortMode.None))
                if (doc.rootVisualElement != Layer.WorldRoot())
                    Assert.IsNull(doc.rootVisualElement?.Q<TsMiniPlan>(WallPlanFlow.ViewName), doc.name + ": the wall plan lives only on the world's screen layer, never in Find's minimap or the search");
        }

        [Explicit("prints: TestEvidence/rounds/U-WC2-8e/away_<look>.png, back, lost")]
        [UnityTest]
        public IEnumerator Print_Away_Back_Lost_4Looks()
        {
            foreach (var (theme, mode) in Looks)
            {
                ThemeController.SetTheme(theme);
                ThemeController.SetMode(mode);
                yield return Wait(0.5f);
                yield return Away();
                yield return Wait(1.6f);
                yield return Shot("away", theme, mode);
                AppNoticesHost.Current.Dock.Put(NoticeId, new TsNotice("Offline", "system", "info") { Compact = true });
                yield return Wait(0.6f);
                yield return Shot("away_notice", theme, mode);
                AppNoticesHost.Current.Dock.Put(NoticeId, null);
                WorldStatesDemo.Away(Session, false);
                yield return Wait(0.6f);
                yield return Shot("back", theme, mode);
                yield return Away();
                yield return Wait(1.4f);
                Mock.LockEveryS = 0f;
                Ar.DeviceStandIn = DeviceTracking.None;
                yield return Wait(2.8f);
                yield return Shot("lost", theme, mode);
                Ar.DeviceStandIn = null;
                Mock.LockEveryS = 0.5f;
                Mock.Lock();
                yield return Until(() => Ar.State == ArSessionState.Tracking);
                WorldStatesDemo.Reset(Session);
                Layer.OffWall.Forget();
                MainScreenHost.Current?.ArPop?.Reset();
                yield return Wait(0.6f);
            }
        }

        private static IEnumerator Shot(string stage, string theme, string mode)
        {
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(Path.Combine(Folder, stage + "_" + theme + "_" + mode + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }
    }
}
