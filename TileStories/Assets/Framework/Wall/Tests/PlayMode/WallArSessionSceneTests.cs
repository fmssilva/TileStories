// The AR session on the real wall: lose, find, hint, flat wall
// The real LivingRoomScene's mock tracker: lost, the markers stay 1 s then fade; the device back, Relocalising; the lock, the same markers.
// The hint comes out of the AR button after 1 s lost (not with its row off) and leaves on the find; no AR: the flat wall.
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.AppShell;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Wall")]
    public class WallArSessionSceneTests : SearchSceneFixture
    {
        private WallArSessionHost Ar => WallArSessionHost.Of(Session);
        private MockLocalizationProvider Mock => Session.GetComponent<MockLocalizationProvider>();

        [UnityTearDown]
        public IEnumerator BackToTracking()
        {
            var ar = Ar;
            if (ar.FlatView != null) ar.FlatView.ZoomTo(1f);
            ar.DeviceStandIn = null;
            ar.NoArStandIn = false;
            Mock.Device = DeviceTracking.Tracking;
            Mock.LockEveryS = 0.5f;
            Mock.Lock();
            var main = AppLaunchHost.Settings.main;
            main.noAR = "flat";
            main.hints.tracking = true;
            if (AppNetwork.Service != null) AppNetwork.Service.StandIn = null;
            if (AppScreens.Router != null && AppScreens.Router.View != RouterRule.Main) AppScreens.Router.Go(RouterRule.Main, RouterRule.Closed, true);
            yield return Until(() => ar.State == ArSessionState.Tracking && Session.SpawnedMarkers.All(m => m == null || m.ContentShown));
            WorldLayer.Of(Session)?.OffWall.Forget();
            MainScreenHost.Current?.ArPop?.Reset();
            yield return Wait(MaxReveal() + 0.2f);
        }

        private static IEnumerator Until(System.Func<bool> done, float seconds = 4f)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (!done() && Time.realtimeSinceStartup < end) yield return null;
        }

        private float MaxReveal() => Session.SpawnedMarkers.Where(m => m != null).Select(m => m.RevealDurationSeconds).DefaultIfEmpty(0f).Max();

        private static float AlphaOf(MarkerView m) => m.GetComponent<CanvasGroup>().alpha;

        [Category("Core")]
        [UnityTest]
        public IEnumerator LoseTheWall_TheMarkersStay1s_ThenFade_FindIt_RelocalisingThenTracking_TheSameMarkersBack()
        {
            var ar = Ar;
            var before = Session.SpawnedMarkers.Where(m => m != null).ToList();
            Assert.Greater(before.Count, 10, "precondition: the wall's markers");
            Assert.AreEqual(ArSessionState.Tracking, ar.State, "precondition: the mock's lock");
            var surface = new WallArSurface(Session);
            int changes = 0;
            surface.LocalisationChanged += () => changes++;
            Assert.IsTrue(surface.IsLocalised, "precondition: the wall steady");
            var shown = before.Where(m => AlphaOf(m) > 0.5f).ToList();
            Assert.Greater(shown.Count, 0, "precondition: markers drawn");

            Mock.LockEveryS = 0f;
            float lostAt = Time.realtimeSinceStartup;
            Mock.LoseTracking();
            yield return Until(() => ar.State == ArSessionState.Lost);
            Assert.AreEqual(ArSessionState.Lost, ar.State, "the device lost tracking: Lost");
            Assert.IsFalse(surface.IsLocalised, "lost: not steady (the card's place in AR waits)");
            Assert.AreEqual(1, changes, "one change for the card");
            yield return Wait(Mathf.Max(0f, (float)WallViewRule.FadeAfterS - 0.4f - (Time.realtimeSinceStartup - lostAt)));
            Assert.IsTrue(ar.ContentShown && before.All(m => m.ContentShown), "lost under 1 s: nothing fades (§20)");
            yield return Wait(1f + MaxReveal());
            Assert.IsTrue(!ar.ContentShown && before.All(m => !m.ContentShown), "a real loss past 1 s: the wall's content fades (U-WC2-8d)");

            Mock.Device = DeviceTracking.Tracking;
            yield return Until(() => ar.State == ArSessionState.Relocalising);
            Assert.AreEqual(ArSessionState.Relocalising, ar.State, "the device back without a lock: Relocalising");
            Assert.IsFalse(ar.ContentShown, "relocalising: still faded until the lock");
            Assert.IsFalse(surface.IsLocalised, "relocalising: not steady");
            yield return Wait(0.5f);
            Assert.AreEqual(ArSessionState.Relocalising, ar.State, "waits for the lock");

            Mock.Lock();
            yield return Until(() => ar.State == ArSessionState.Tracking);
            Assert.AreEqual(ArSessionState.Tracking, ar.State, "the lock: Tracking");
            Assert.IsTrue(surface.IsLocalised, "steady again");
            Assert.AreEqual(2, changes, "lost, found: two changes");
            var after = Session.SpawnedMarkers.Where(m => m != null).ToList();
            Assert.AreEqual(before.Count, after.Count, "no respawn: the same count");
            Assert.IsTrue(before.Zip(after, (a, b) => ReferenceEquals(a, b)).All(x => x), "no respawn: the same instances");
            yield return Wait(MaxReveal() + 0.2f);
            Assert.IsTrue(shown.All(m => AlphaOf(m) > 0.5f), "the drawn markers are back");
            surface.Dispose();
        }

        [UnityTest]
        public IEnumerator TheHint_ComesOutOfTheArButtonAfterOneSecond_NotWithTheRowOff_AndLeavesOnTheFind()
        {
            var pop = MainScreenHost.Current?.ArPop;
            Assert.IsNotNull(pop, "precondition: the main screen's AR pop");
            yield return Until(() => pop.Button != null && pop.Button.worldBound.height > 0f);
            Assert.IsNull(pop.View.Notice, "precondition: tracking, no hint");
            Assert.AreEqual("ok", pop.Button.Status, "tracking: the green dot");
            Mock.LockEveryS = 0f;
            Ar.DeviceStandIn = DeviceTracking.None;
            yield return Wait(0.5f);
            Assert.IsNull(pop.View.Notice, "under 1 s: no hint yet");
            Assert.AreEqual("gone", pop.Button.Status, "lost: the dot says it at once");
            yield return Until(() => pop.View.Notice != null && pop.Open && pop.View.Root.worldBound.width > 0f);
            yield return Wait(1f);
            var hint = pop.View.Notice;
            Assert.IsNotNull(hint, "lost: the hint comes out of the AR button");
            Assert.AreEqual(AppWords.Get("main_hint"), hint.Words);
            Assert.AreEqual(AppWords.Get("main_hint_line"), hint.Sub);
            Assert.IsTrue(pop.Button.Strong, "the AR button shows open while its notice is out");
            Assert.LessOrEqual(Mathf.Abs(pop.View.Root.worldBound.xMax - pop.Button.worldBound.xMax), 1f, "it hangs from the AR button's trailing edge");
            Assert.GreaterOrEqual(pop.View.Root.worldBound.yMin, pop.Button.worldBound.yMax, "under the button");
            Assert.Contains(ArPopHost.Id, AppUnprompted.Host.State.Notices, "told to the slot as a system notice");

            AppLaunchHost.Settings.main.hints.tracking = false;
            yield return Until(() => !pop.Open);
            Assert.IsFalse(pop.Open, "the row off: no hint");
            AppLaunchHost.Settings.main.hints.tracking = true;
            yield return Until(() => pop.View.Notice != null && pop.Open);
            Assert.IsTrue(pop.Open, "the row on again: the hint");

            Ar.DeviceStandIn = null;
            Mock.Lock();
            yield return Until(() => pop.View.Notice == null || pop.View.Notice.Words != AppWords.Get("main_hint"));
            Assert.IsTrue(pop.View.Notice == null || pop.View.Notice.Words != AppWords.Get("main_hint"), "found: the hint goes back into the button");
            Assert.IsTrue(!pop.Open || pop.StateId == ArStatusRule.Found, "only Wall found may follow a loss past 1 s (U-WC2-8d)");
            Assert.AreEqual("ok", pop.Button.Status);
        }

        [UnityTest]
        public IEnumerator APhoneWithoutAr_TheFlatWall_ShowsTheMarkers_ATapSelectsAPlace_ExploreOpensExplore()
        {
            var cam = Camera.main;
            Vector3 camAt = cam.transform.position;
            Ar.NoArStandIn = true;
            yield return Until(() => Ar.FlatView != null);
            var flat = Ar.FlatView;
            Assert.IsNotNull(flat, "a phone without AR: the flat wall (the row's default)");
            Assert.IsTrue(cam.orthographic, "an orthographic view");
            Assert.IsNotNull(flat.Photo, "the wall's photo behind the markers");
            Assert.IsTrue(Ar.ContentShown, "the markers shown");
            Assert.IsFalse(Ar.WallSteady, "never steady: nothing stands in the room");
            yield return Wait(0.5f);

            var onScreen = Session.SpawnedMarkers.Where(m => m != null && AlphaOf(m) > 0.5f && ScreenPointOf(m) != null).ToList();
            Assert.Greater(onScreen.Count, 0, "markers on the flat wall's screen");
            var target = onScreen.FirstOrDefault(m => HasCard(m) && Vector3.Dot(m.transform.forward, cam.transform.forward) > 0.9f);
            Assert.IsNotNull(target, "a place with a card facing the flat view");
            SelectionEventBus.Clear();
            var hit = TapScreen(ScreenPointOf(target).Value);
            Assert.IsNotNull(hit, "the tap lands on a marker");
            yield return null;
            Assert.AreEqual(target.PoiId, OnTap.OpenPoiId, "a tap on the flat wall opens the place's On tap (OT-21)");

            float fit = flat.Size;
            float fovBefore = cam.fieldOfView;
            flat.ZoomTo(2f);
            yield return null;
            yield return null;
            Assert.AreEqual(2f, flat.Zoom, 1e-4, "precondition: the flat wall's own zoom at 2x");
            Assert.AreEqual(fit / 2f, flat.Size, 1e-4, "zoom 2x: twice as near");
            Assert.AreEqual(fovBefore / 2f, cam.fieldOfView, 1e-3, "the flat wall's lens follows its zoom: markers keep their screen size");
            var lod = Session.GetComponent<LODController>();
            Assert.IsNotNull(lod, "precondition: the wall's LOD");
            var near = lod.ComputeEffectiveDistances(new System.Collections.Generic.List<MarkerView> { target })[target.PoiId];
            Assert.AreEqual(Vector3.Distance(cam.transform.position, target.UndisplacedWorldPosition) / 2f, near, 1e-3f, "LOD reads the flat wall's distance over its zoom");
            flat.ZoomTo(99f);
            Assert.AreEqual(FlatWallRule.MaxZoom, flat.Zoom, 1e-4, "never past its most");
            flat.ZoomTo(2f);
            flat.Pan(new Vector2(-100000f, 0f));
            Assert.LessOrEqual(flat.Centre.x + flat.Size * cam.aspect, flat.Extent.xMax + 1e-4f, "the view stays on the wall");

            flat.ZoomTo(1f);
            Ar.NoArStandIn = false;
            yield return Until(() => Ar.FlatView == null);
            Assert.IsFalse(cam.orthographic, "AR again: the camera as it was");
            Assert.AreEqual(fovBefore, cam.fieldOfView, 1e-3, "...its lens too");
            Assert.AreEqual(camAt, cam.transform.position, "...at its place");
            SelectionEventBus.Clear();

            AppLaunchHost.Settings.main.noAR = "explore";
            Ar.NoArStandIn = true;
            yield return null;
            Assert.AreEqual(RouterRule.Explore, AppScreens.Router.View, "A phone without AR = Explore: Explore opens");
            Assert.IsNull(Ar.FlatView, "no flat wall");
        }
    }
}
