// The Panorama dev wall staged for the world's draw-order tests and prints.
// Loads the printed dev wall (mock AR) once, stands the camera at its face, resets the demo, the flat wall, the camera and the look after each test; Layers lays WorldStatesDemo.Layers and waits for the pieces to settle with the newest pushed back to 3 cm; Layers then stands the reserved rows' placeholders over what they read against (arrows: the move arrows open first); OpaqueOverThePanel steps the camera back to PanelRoomFrame (the snapped piece on its place's real box, U-WC2-6, leaves no room beside it at the Layers frame; the move arrows opened again, their hide clock restarted), opens the place's panel and stands them over it (Opaque 3D half over it, clearly in front; a real pointer arrow (HelpersWorldDemo) at its edge; Surface under its line); Shot prints the Game view to TestEvidence/Wall.
// WorldStackSceneTests and WorldLayerCensusTests derive from it (U-WORLD-LAYERS-1); the scene unloads after each fixture.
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
    public abstract class PanoramaWorldFixture
    {
        protected const string ScenePath = FrameworkPaths.Apps + "/Panorama/Dev/PanoramaDevScene.unity";
        protected const string Face = "print_v2_a";
        protected static readonly (string theme, string mode)[] Looks = { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") };
        protected WallSession _session;
        protected WallPrintsBackdrop _backdrop;
        protected WorldLayer Layer => WorldLayer.Of(_session);
        protected readonly List<GameObject> _hidden = new();
        protected Pose _camera;
        protected float _fov;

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
            SceneManager.SetActiveScene(SceneManager.CreateScene("After" + GetType().Name));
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

        protected IEnumerator Reset()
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

        protected static IEnumerator Until(System.Func<bool> done, float s = 6f)
        {
            float t = Time.realtimeSinceStartup;
            while (!done() && Time.realtimeSinceStartup - t < s) yield return null;
        }

        protected static IEnumerator Wait(float s)
        {
            float t = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup - t < s) yield return null;
        }

        protected string Place => WorldStatesDemo.PlaceOf(_session);

        protected IEnumerator Layers(DemoView view, bool arrows = false)
        {
            string place = Place;
            Assert.IsNotNull(place, "precondition: a place in view");
            WorldStatesDemo.Layers(_session, view, place);
            yield return Until(() => WorldStatesDemo.AtOncePieces.Count == 3 && WorldStatesDemo.AtOncePieces.All(p => p != null && !p.Flying && !p.Settling)
                && WorldStatesDemo.AtOncePieces.Where(p => !p.IsSnapped).All(p => p.Slot.HasValue));
            yield return Wait(0.6f);
            Assert.AreEqual(3, WorldStatesDemo.AtOncePieces.Count, "precondition: the snapped piece and 2 floats laid (a phone holds 3 at the 3 cm floor, U-WC2-8f2)");
            var back = WorldStatesDemo.PushedBack;
            Assert.IsNotNull(back, "precondition: the newest float to push back");
            for (int i = 0; i < 3 && !Camera.main.orthographic && Mathf.Abs(back.WallCm - WorldStatesDemo.PushedCm) > 0.25f; i++)
            {
                Assert.IsTrue(WorldStatesDemo.PushBack(back), "a float may be pushed back (Handling › Depth)");
                yield return Wait(0.4f);
            }
            if (arrows) WorldStatesDemo.AtOncePieces.First(p => p.IsSnapped).OpenGizmo();
            for (int i = 0; i < 4; i++) yield return null;
            WorldStatesDemo.Reserve(_session, place);
            for (int i = 0; i < 3; i++) yield return null;
            Assert.AreEqual(WorldStatesDemo.Reserved.Length, WorldStatesDemo.Placeholders.Count, "precondition: the reserved rows' placeholders");
        }

        protected WallPanelView OpenPanel => Object.FindObjectsByType<WallPanelView>(FindObjectsSortMode.None).FirstOrDefault(v => v != null && v.Placed && !v.Hidden);

        protected float CmOf(Vector3 world) => WorldDepth.Cm(world, _session.MarkerSpawnRoot.position, _session.MarkerSpawnRoot.forward);

        protected static IEnumerator Shot(string name)
        {
            yield return Wait(0.8f);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(TestEvidence.PathFor("Wall", name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }

        protected const float PanelRoomFrame = 2.4f;

        protected IEnumerator OpaqueOverThePanel()
        {
            string place = Place;
            var group = Layer.Place(place);
            var snapped = WorldStatesDemo.AtOncePieces.FirstOrDefault(p => p != null && p.IsSnapped);
            bool arrows = snapped != null && snapped.GizmoOpen;
            WorldStatesDemo.Look(_session, group, place, DemoView.Front, 1f, 0f, PanelRoomFrame * (float)WorldItem.DefaultWidthM);
            yield return Wait(0.4f);
            group.Open(WorldClasses.Panel, null, WallPanelDemo.Card(_session, place));
            WallPanelView panel = null;
            yield return Until(() => (panel = OpenPanel) != null);
            yield return Wait(0.8f);
            Assert.IsNotNull(panel, "precondition: the panel open");
            var wall = _session.MarkerSpawnRoot;
            var b = panel.GetComponentsInChildren<Renderer>().Select(x => x.bounds).Aggregate((a, c) => { a.Encapsulate(c); return a; });
            var line = Object.FindObjectsByType<WorldLayerTag>(FindObjectsSortMode.None).Where(t => t.Layer == WorldLayerId.Lines && t.TryGetComponent(out LineRenderer lr) && lr.enabled)
                .Select(t => t.GetComponent<LineRenderer>()).FirstOrDefault();
            var at = new Dictionary<WorldLayerId, Vector3> { [WorldLayerId.Opaque3D] = b.center - wall.right * b.extents.x * 0.5f };
            if (line != null) at[WorldLayerId.Surface] = line.bounds.center;
            WorldStatesDemo.Reserve(_session, place, at);
            HelpersWorldDemo.Pointer(_session, b.center + wall.right * b.extents.x, wall.right, "pointer over the panel");
            if (arrows) snapped.OpenGizmo();
            for (int i = 0; i < 3; i++) yield return null;
            var opaque = WorldStatesDemo.Placeholders.Single(r => r.GetComponent<WorldLayerTag>().Layer == WorldLayerId.Opaque3D);
            Assert.AreEqual(Layer.PanelCm, CmOf(panel.transform.position), 0.3f, "precondition: the panel at its own number off the wall");
            Assert.Greater(CmOf(opaque.transform.position), CmOf(panel.transform.position) + 5f, "precondition: the opaque quad clearly in front of the panel");
        }
    }
}
