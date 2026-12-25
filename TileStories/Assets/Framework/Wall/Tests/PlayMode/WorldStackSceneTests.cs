// The real Panorama wall: draw order follows distance from the wall.
// On the printed dev wall (mock AR), WorldStatesDemo.Layers lays the place's own piece snapped and 2 floats, the newest pushed back to 3 cm: from the front and at 45°, every marker (5 cm) and cluster is under every float in front of it and under the skin, over the pushed-back one (U-WC2-DEPTH). The wall panel stands its own number off the wall (10 cm), whatever the marker's cell (U-WORLD-LAYERS-1).
// Prints (Explicit): head-on and 45° × 4 looks + the flat wall, with the move arrows open and the reserved rows' placeholders over what they read against, + the Opaque 3D placeholder half over an open panel → TestEvidence/Wall/depth_*.png, sheet TestEvidence/rounds/U-WORLD-LAYERS-1/layers.jpg; the walk ends with no piece, no tab, no flat camera, the look and the camera as found; the scene unloads after. The flat wall has no depth handle: nothing pushed back there.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using TileStories.Services;
using TileStories.Wall;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace TileStories.Tests
{
    [Category("Wall")]
    public class WorldStackSceneTests : PanoramaWorldFixture
    {
        private IEnumerable<(string what, int order, float cm)> Marks()
        {
            var root = _session.MarkerSpawnRoot;
            foreach (var m in _session.SpawnedMarkers)
                if (m != null && m.isActiveAndEnabled && m.TryGetComponent(out Canvas c))
                    yield return ("marker " + m.PoiId, c.sortingOrder, WorldDepth.Cm(m.UndisplacedWorldPosition, root.position, root.forward));
            foreach (var v in Object.FindObjectsByType<MarkerClusterView>(FindObjectsSortMode.None))
                if (v != null && v.isActiveAndEnabled && v.TryGetComponent(out Canvas c))
                    yield return ("cluster " + v.name, c.sortingOrder, WorldDepth.Cm(v.transform.position, root.position, root.forward));
        }

        [UnityTest]
        public IEnumerator DrawOrderFollowsDepth([Values(DemoView.Front, DemoView.Left45)] DemoView view)
        {
            yield return Layers(view);
            var cam = Camera.main;
            var root = _session.MarkerSpawnRoot;
            float angle = Vector3.Angle(cam.transform.forward, root.forward);
            if (view == DemoView.Front) Assert.Less(angle, 15f, "precondition: seen head-on");
            else Assert.That(angle, Is.InRange(30f, 60f), "precondition: seen at about 45°");

            var marks = Marks().ToList();
            Assert.Greater(marks.Count, 3, "precondition: the wall's markers");
            foreach (var (what, order, cm) in marks.Where(x => x.what.StartsWith("marker")))
            {
                Assert.AreEqual(WorldDepth.MarkerCm, cm, 0.05f, what + ": a wall-plane place stands MarkerCm in front of the wall");
                Assert.AreEqual(WorldStackRule.Order(WorldLayerId.Markers, cm, WorldStackRule.MarkRank), order, what + ": its canvas at its depth, one over its leader line");
            }
            var pieces = WorldStatesDemo.AtOncePieces;
            var skin = pieces.Single(p => p.IsSnapped);
            var back = WorldStatesDemo.PushedBack;
            Assert.IsTrue(skin.OnTheWall, "precondition: the place's own piece snapped");
            Assert.AreEqual(WorldDepth.LiftCm, skin.WallCm, 0.05f, "the snapped piece stays 1 cm off the wall: it matches its place from any angle");
            Assert.AreEqual(WorldStackRule.Body(true, 0), skin.Body.Renderer.sortingOrder, "it sorts as the wall's skin");
            Assert.AreEqual(WorldStatesDemo.PushedCm, back.WallCm, 0.3f, "the pushed-back float at 3 cm");
            foreach (var p in pieces)
            {
                int body = p.Body.Renderer.sortingOrder;
                foreach (var (what, order, cm) in marks)
                {
                    if (p == skin || p.WallCm > cm)
                        Assert.Greater(body - 1, order, "piece at " + p.WallCm.ToString("0.0") + " cm (its shadow too) over " + what + " at " + cm.ToString("0.0") + " cm, " + view);
                    else
                        Assert.Less(body, order, "piece at " + p.WallCm.ToString("0.0") + " cm under " + what + " at " + cm.ToString("0.0") + " cm, " + view);
                }
            }
            var floats = pieces.Where(p => p != skin && p != back).ToList();
            Assert.AreEqual(1, floats.Count);
            foreach (var f in floats)
            {
                Assert.GreaterOrEqual(f.WallCm, WorldDepth.FrontCm - 0.1f, "a float starts at FrontCm");
                Assert.Greater(f.Body.Renderer.sortingOrder, skin.Body.Renderer.sortingOrder, "every float over the skin");
            }
            Assert.Less(back.Body.Renderer.sortingOrder, skin.Body.Renderer.sortingOrder, "the pushed-back float under the skin too (3 cm < 5.5)");
        }

        [UnityTest]
        public IEnumerator Panel_StandsItsOwnNumberOffTheWall_TheMarkersCellDoesNotMoveIt()
        {
            string place = Place;
            Layer.Place(place).Open(WorldClasses.Panel, null, WallPanelDemo.Card(_session, place));
            WallPanelView panel = null;
            yield return Until(() => (panel = OpenPanel) != null);
            yield return Wait(0.5f);
            Assert.IsNotNull(panel, "precondition: the panel open");
            var marker = _session.SpawnedMarkers.First(m => m != null && m.PoiId == place);
            Assert.AreEqual(WorldDepth.MarkerCm, CmOf(marker.UndisplacedWorldPosition), 0.05f, "precondition: a wall-plane place, its marker 5 cm off");
            Assert.AreEqual(WorldDepth.PanelCm, CmOf(panel.transform.position), 0.3f, "10 means 10 cm from the wall, not from the marker");
            Assert.AreEqual(WorldStackRule.Order(WorldLayerId.WallPanel), panel.GetComponentInChildren<Renderer>().sortingOrder, "in the Wall panel row");
            float was = _session.MarkerCm;
            try
            {
                _session.UseMarkerCm(12f);
                yield return Wait(0.5f);
                marker = _session.SpawnedMarkers.First(m => m != null && m.PoiId == place);
                Assert.AreEqual(12f, CmOf(marker.UndisplacedWorldPosition), 0.05f, "precondition: the marker's cell moved the marker");
                Assert.AreEqual(WorldDepth.PanelCm, CmOf(panel.transform.position), 0.3f, "the marker's cell does not move the panel");
            }
            finally
            {
                _session.UseMarkerCm(was);
            }
        }

        [UnityTest, Explicit("print walk")]
        public IEnumerator Prints_Layers_HeadOnAnd45_FourLooks_AndTheFlatWall()
        {
            var placesBefore = Layer.Places.Count(g => g.Pieces.Any(p => p != null));
            foreach (var (theme, mode) in Looks)
            {
                ThemeController.SetTheme(theme);
                ThemeController.SetMode(mode);
                foreach (var view in WorldStatesDemo.LayerViews)
                {
                    yield return Layers(view, arrows: true);
                    yield return Shot("depth_" + (view == DemoView.Front ? "front" : "45") + "_" + theme + "_" + mode);
                    yield return Reset();
                }
            }
            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
            yield return WorldSceneStage.Flat(_session, Place, new Vector2(0.5f, 0.45f), _hidden);
            Assert.IsTrue(Camera.main.orthographic, "precondition: the flat wall");
            string place = Place;
            var flat = Object.FindFirstObjectByType<FlatWallView>();
            flat.ZoomTo(FlatWallRule.MaxZoom);
            yield return null;
            var marker = _session.SpawnedMarkers.First(m => m != null && m.PoiId == place);
            flat.Pan(new Vector2(Screen.width * 0.5f, Screen.height * 0.55f) - (Vector2)Camera.main.WorldToScreenPoint(marker.transform.position));
            for (int i = 0; i < 3; i++) yield return null;
            yield return Layers(DemoView.Front, arrows: true);
            yield return Shot("depth_flat_premium_light");
            yield return Reset();
            yield return OpaqueOverThePanel();
            yield return Shot("depth_opaque_panel_premium_light");
            yield return Reset();
            foreach (var g in _hidden) if (g != null) g.SetActive(true);
            _hidden.Clear();
            for (int i = 0; i < 3; i++) yield return null;
            Assert.AreEqual(0, placesBefore, "precondition: the walk started with no piece");
            Assert.IsFalse(Camera.main.orthographic, "the walk leaves no flat camera");
            Assert.IsFalse(Layer.Places.Any(g => g.Pieces.Any(p => p != null)), "the walk leaves no piece");
            Assert.AreEqual(0, Layer.Tucked.Count, "the walk leaves no tab");
            Assert.IsFalse(Layer.Inert, "the walk leaves the wall live");
            Assert.IsNull(WorldStatesDemo.PushedBack, "the walk leaves no demo state");
            Assert.AreEqual(0, WorldStatesDemo.AtOncePieces.Count, "nor its pieces");
            Assert.Less(Vector3.Distance(Camera.main.transform.position, _camera.position), 1e-3f, "the camera back where it stood");
            Assert.AreEqual("premium", ThemeController.Theme, "the look as found");
        }
    }
}
