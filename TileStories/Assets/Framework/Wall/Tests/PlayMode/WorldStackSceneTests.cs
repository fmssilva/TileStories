// The real Panorama wall: draw order follows distance from the wall.
// On the printed dev wall (mock AR), WorldStatesDemo.Layers lays the place's own piece snapped and 3 floats, the newest pushed back to 3 cm: from the front and at 45°, every marker (5 cm) and cluster is under every float in front of it and under the skin, over the pushed-back one (U-WC2-DEPTH).
// Prints (Explicit): head-on and 45° × 4 looks + the flat wall → TestEvidence/Wall/depth_*.png, sheet TestEvidence/rounds/U-WC2-DEPTH/depth.jpg; the walk ends with no piece, no tab, no flat camera, the look and the camera as found; the scene unloads after. The flat wall has no depth handle: nothing pushed back there.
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
    public class WorldStackSceneTests
    {
        private const string ScenePath = FrameworkPaths.Apps + "/Panorama/Dev/PanoramaDevScene.unity";
        private const string Face = "print_v2_a";
        private static readonly (string theme, string mode)[] Looks = { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") };
        private WallSession _session;
        private WallPrintsBackdrop _backdrop;
        private WorldLayer Layer => WorldLayer.Of(_session);
        private readonly List<GameObject> _hidden = new();
        private Pose _camera;
        private float _fov;

        [UnityOneTimeSetUp]
        public IEnumerator LoadTheScene()
        {
#if UNITY_EDITOR
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
#endif
            for (int i = 0; i < 600 && (_session == null || _session.Config == null || _session.SpawnedMarkers.Count == 0); i++)
            {
                if (_session == null) _session = Object.FindFirstObjectByType<WallSession>();
                yield return null;
            }
            Assert.IsNotNull(_session?.Config, "the Panorama wall loaded");
            _backdrop = Object.FindFirstObjectByType<WallPrintsBackdrop>();
            for (int i = 0; i < 120 && (_backdrop == null || _backdrop.Root == null); i++) yield return null;
            Assert.IsNotNull(_backdrop?.Root, "the backdrop built");
            Assert.IsNotNull(Layer, "the world layer");
            for (int i = 0; i < 30; i++) yield return null;
        }

        [UnityOneTimeTearDown]
        public IEnumerator UnloadTheScene()
        {
            SelectionEventBus.ResetState();
            var scene = SceneManager.GetSceneByPath(ScenePath);
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterWorldStackSceneTests"));
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
            yield return null;
        }

        [UnitySetUp]
        public IEnumerator Stand()
        {
            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
            Assert.IsTrue(_backdrop.Stand(Face), "the camera stands at " + Face);
            yield return null;
            _camera = new Pose(Camera.main.transform.position, Camera.main.transform.rotation);
            _fov = Camera.main.fieldOfView;
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            yield return Reset();
            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
            foreach (var g in _hidden) if (g != null) g.SetActive(true);
            _hidden.Clear();
            yield return null;
        }

        private IEnumerator Reset()
        {
            WorldStatesDemo.Reset(_session);
            WallArSessionHost.Of(_session).ShowFlat(false);
            for (int i = 0; i < 3; i++) yield return null;
            if (Camera.main != null)
            {
                Camera.main.transform.SetPositionAndRotation(_camera.position, _camera.rotation);
                Camera.main.fieldOfView = _fov;
            }
            for (int i = 0; i < 2; i++) yield return null;
        }

        private static IEnumerator Until(System.Func<bool> done, float s = 6f)
        {
            float t = Time.realtimeSinceStartup;
            while (!done() && Time.realtimeSinceStartup - t < s) yield return null;
        }

        private static IEnumerator Wait(float s)
        {
            float t = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup - t < s) yield return null;
        }

        private string Place => WorldStatesDemo.PlaceOf(_session);

        private IEnumerator Layers(DemoView view)
        {
            string place = Place;
            Assert.IsNotNull(place, "precondition: a place in view");
            WorldStatesDemo.Layers(_session, view, place);
            yield return Until(() => WorldStatesDemo.AtOncePieces.Count == 4 && WorldStatesDemo.AtOncePieces.All(p => p != null && !p.Flying && !p.Settling)
                && WorldStatesDemo.AtOncePieces.Where(p => !p.IsSnapped).All(p => p.Slot.HasValue));
            yield return Wait(0.6f);
            Assert.AreEqual(4, WorldStatesDemo.AtOncePieces.Count, "precondition: the snapped piece and 3 floats laid");
            var back = WorldStatesDemo.PushedBack;
            Assert.IsNotNull(back, "precondition: the newest float to push back");
            for (int i = 0; i < 3 && !Camera.main.orthographic && Mathf.Abs(back.WallCm - WorldStatesDemo.PushedCm) > 0.25f; i++)
            {
                Assert.IsTrue(WorldStatesDemo.PushBack(back), "a float may be pushed back (Handling › Depth)");
                yield return Wait(0.4f);
            }
            for (int i = 0; i < 4; i++) yield return null;
        }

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
                Assert.AreEqual(WorldStackRule.Mark(cm), order, what + ": its canvas at its depth");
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
            Assert.AreEqual(2, floats.Count);
            foreach (var f in floats)
            {
                Assert.GreaterOrEqual(f.WallCm, WorldDepth.FrontCm - 0.1f, "a float starts at FrontCm");
                Assert.Greater(f.Body.Renderer.sortingOrder, skin.Body.Renderer.sortingOrder, "every float over the skin");
            }
            Assert.Less(back.Body.Renderer.sortingOrder, skin.Body.Renderer.sortingOrder, "the pushed-back float under the skin too (3 cm < 5.5)");
        }

        private static IEnumerator Shot(string name)
        {
            yield return Wait(0.8f);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(TestEvidence.PathFor("Wall", name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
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
                    yield return Layers(view);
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
            yield return Layers(DemoView.Front);
            yield return Shot("depth_flat_premium_light");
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
