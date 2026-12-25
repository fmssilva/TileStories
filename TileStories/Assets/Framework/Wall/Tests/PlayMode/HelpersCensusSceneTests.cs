// The container's helpers on LivingRoom, 2D and 3D, in the census.
// Helpers.Live lists a laid piece's aids (its visitor figure in the world), the move arrows, the panel's guide and the chosen place's frame and chevron,
// each under its client; every renderer in the 3D helpers' and the controls' rows is a helper's; a planted one is named; reset, they are gone. Prints (Explicit): Toward over the dock × 4 looks.
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Wall")]
    public class HelpersCensusSceneTests : SearchSceneFixture
    {
        private const string Place = "painting";

        [UnityTearDown]
        public IEnumerator Leave()
        {
            WorldLayer.Of(Session)?.Chosen.Clear();
            WorldStatesDemo.TurnAway(Session, false);
            WorldStatesDemo.Reset(Session);
            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
            yield return null;
        }

        private static string Evidence
        {
            get
            {
                string to = System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-KIT-HELPERS-2"));
                System.IO.Directory.CreateDirectory(to);
                return to;
            }
        }

        private static HelperKind[] KindsOf<T>() => Helpers.Live.Where(h => h.Owner is T).Select(h => h.Kind).OrderBy(k => k).ToArray();

        public static List<string> Unowned()
        {
            var o = new List<string>();
            foreach (var t in Object.FindObjectsByType<WorldLayerTag>(FindObjectsSortMode.None))
                if ((t.Layer == WorldLayerId.Helpers3D || t.Layer == WorldLayerId.PieceControls) && t.TryGetComponent(out Renderer r) && r.enabled && Helpers.Owning(r) == null)
                    o.Add(t.name + ": seated in " + t.Layer + ", no helper of Helpers");
            return o;
        }

        private static IEnumerator Until(System.Func<bool> done, float seconds = 4f)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (!done() && Time.realtimeSinceStartup < end) yield return null;
        }

        [UnityTest]
        public IEnumerator EveryContainerClient_AsksHelpers_TheCensusListsIt()
        {
            var piece = WorldStatesDemo.Placing(Session, Place);
            Assert.IsNotNull(piece, "precondition: a piece laid for " + Place);
            yield return Until(() => KindsOf<PlacingAidsView>().Length >= 5);
            CollectionAssert.AreEqual(new[] { HelperKind.Turn, HelperKind.Walk, HelperKind.Target, HelperKind.CarryArrow, HelperKind.Trail }.OrderBy(k => k),
                KindsOf<PlacingAidsView>(), "the laid piece's aids: phone, visitor figure, target, carry arrow, trail");
            Assert.IsTrue(Helpers.Live.Single(h => h.Owner is PlacingAidsView && h.Kind == HelperKind.Walk).InWorld, "the visitor figure: a 3D helper");

            var held = WorldStatesDemo.Handling(Session, arrows: true);
            yield return Until(() => KindsOf<PieceGizmoView>().Length > 0);
            Assert.IsNotNull(held, "precondition: a piece in hand");
            CollectionAssert.AreEqual(new[] { HelperKind.Move }, KindsOf<PieceGizmoView>(), "the held piece's move arrows");
            Assert.IsTrue(Helpers.Live.Single(h => h.Owner is PieceGizmoView).InWorld, "the move arrows: a 3D helper");
            var unowned = Unowned();
            Assert.IsEmpty(unowned, string.Join("\n", unowned));
            var stray = GameObject.CreatePrimitive(PrimitiveType.Quad);
            stray.name = "planted arrow";
            try
            {
                stray.transform.SetParent(Session.MarkerSpawnRoot, false);
                WorldLayers.Seat(stray.GetComponent<Renderer>(), WorldLayerId.Helpers3D);
                Assert.IsTrue(Unowned().Any(x => x.StartsWith("planted arrow")), "a 3D helper drawn by hand: named");
            }
            finally { Object.Destroy(stray); }
            WorldStatesDemo.Reset(Session);
            piece = WorldStatesDemo.Placing(Session, Place);
            yield return Until(() => KindsOf<PlacingAidsView>().Length >= 5);

            var group = WorldStatesDemo.Show(Session, PlaceState.Inside, Place);
            yield return Until(() => group.Panel != null && KindsOf<WallPanelView>().Length > 0);
            Assert.IsNotNull(group.Panel, "precondition: the card on the wall");
            CollectionAssert.AreEqual(new[] { HelperKind.Toward }, KindsOf<WallPanelView>(), "the panel's guide toward its place");

            WorldStatesDemo.Reset(Session);
            var chosen = WorldLayer.Of(Session).Chosen;
            var marker = Marker(Place);
            chosen.Show(Place, () => ChosenPlaceGuide.MarkerBox(marker));
            yield return Until(() => KindsOf<ChosenPlaceGuide>().Length >= 2);
            CollectionAssert.AreEqual(new[] { HelperKind.Toward, HelperKind.Highlight }.OrderBy(k => k), KindsOf<ChosenPlaceGuide>(),
                "the chosen place: its Show frame and its chevron");
            Assert.AreEqual(0, KindsOf<WallPanelView>().Length, "reset: the panel's guide gone with it");
            Assert.AreEqual(0, KindsOf<PlacingAidsView>().Length, "and the piece's aids");
            Assert.AreEqual(0, KindsOf<PieceGizmoView>().Length, "and the move arrows");
            Assert.IsTrue(Helpers.Live.All(h => !h.Disposed && (h.InWorld ? h.Body.Body != null : h.View.panel != null)), "the census holds only live helpers, on a panel or in the world");
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_Toward_TheEdgeLightOverTheDock_FourLooks()
        {
            var chosen = WorldLayer.Of(Session).Chosen;
            Assert.IsTrue(WorldStatesDemo.TurnAway(Session, true), "the phone turned off the place");
            yield return new WaitForSecondsRealtime(0.5f);
            var cam = Camera.main;
            var marker = Session.SpawnedMarkers.Where(m => m != null && m.gameObject.activeInHierarchy)
                .OrderByDescending(m => { var v = cam.WorldToViewportPoint(m.transform.position); return v.z < 0f ? 9f : Mathf.Abs(v.x - 0.5f); }).First();
            var far = cam.WorldToViewportPoint(marker.transform.position);
            Assert.IsTrue(far.z < 0f || far.x < -0.1f || far.x > 1.1f, "precondition: a place wholly off screen, its medallion not over the edge light (" + marker.PoiId + " " + far + ")");
            int shots = 0;
            foreach (var (theme, mode) in new[] { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") })
            {
                ThemeController.SetTheme(theme);
                ThemeController.SetMode(mode);
                chosen.Show(marker.PoiId, () => ChosenPlaceGuide.MarkerBox(marker));
                var toward = (EdgeIndicatorView)null;
                yield return Until(() => (toward = Helpers.Live.Where(h => h.Owner is ChosenPlaceGuide && h.Kind == HelperKind.Toward).Select(h => h.Part<EdgeIndicatorView>()).FirstOrDefault()) != null
                    && toward.Side != EdgeSide.None);
                Assert.AreNotEqual(EdgeSide.None, toward.Side, theme + " " + mode + ": Toward shown, the place off screen");
                Assert.IsTrue(toward.Area.HasValue && toward.Area.Value.Contains(toward.ChevronAt), theme + " " + mode + ": the chevron inside the free area, above the dock");
                yield return new WaitForSecondsRealtime(1f);
                Debug.Log("[toward] " + theme + " " + mode + " side " + toward.Side + " at " + toward.ChevronAt + " chevron " + toward.ChevronAlpha + " glow " + toward.GlowAlpha + " area " + toward.Area
                    + " bound " + toward.worldBound + " panel " + (toward.panel != null) + " shown " + toward.resolvedStyle.display + " opacity " + toward.resolvedStyle.opacity);
                Assert.Greater(toward.ChevronAlpha, 0.5f, theme + " " + mode + ": the chevron lit");
                yield return new WaitForEndOfFrame();
                var tex = ScreenCapture.CaptureScreenshotAsTexture();
                try { System.IO.File.WriteAllBytes(System.IO.Path.Combine(Evidence, "toward_" + theme + "_" + mode + ".png"), tex.EncodeToPNG()); }
                finally { Object.Destroy(tex); }
                shots++;
                chosen.Clear();
                yield return null;
            }
            Assert.AreEqual(4, shots, "a Toward print per look");
        }
    }
}
