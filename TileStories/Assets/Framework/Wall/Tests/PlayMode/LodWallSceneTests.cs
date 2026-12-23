// The LOD domain and its demo field in the real wall scene
// LivingRoomScene with its scanned room mesh and mock camera; the readout and the demo field's markers
// as the POI Editor's live push sets them.
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using TileStories.Data;
using TileStories.Wall;
using TileStories.Services;

#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace TileStories.Tests
{
    [Category("Wall")]
    [Category("Core")]
    public class LodWallSceneTests
    {
        private const string ScenePath = TestPaths.WallScene;

        private WallSession _session;
        private LODController _lod;
        private Camera _camera;
        private readonly List<Object> _tracked = new();

        private readonly List<string> _unexpectedErrors = new();
        private readonly LayoutStruggleGuard _layoutGuard = new();

        private void CollectUnexpectedErrors(string message, string stack, LogType type)
        {
            if ((type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
                && !message.StartsWith("[ARFoundationSupport]") && !message.Contains("Could not find ARCameraManager"))
                _unexpectedErrors.Add(type + ": " + message);
        }

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            LogAssert.ignoreFailingMessages = true;
            _unexpectedErrors.Clear();
            Application.logMessageReceived += CollectUnexpectedErrors;
            _layoutGuard.Begin(ScenePath);
#if UNITY_EDITOR
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
#else
            Assert.Ignore("Needs the Editor to load the wall scene by path.");
#endif
            var editorRig = GameObject.Find("POIEditorRig");
            if (editorRig != null) Object.Destroy(editorRig);
            foreach (var mb in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
                if (mb != null && mb.GetType().FullName == "Immersal.XR.ImmersalSession") mb.enabled = false;
            for (int frame = 0; frame < 300; frame++)
            {
                _session = Object.FindFirstObjectByType<WallSession>();
                if (_session != null && _session.SpawnedMarkers.Count > 0) break;
                yield return null;
            }
            Assert.IsNotNull(_session, "the wall scene has a WallSession");
            Assert.Greater(_session.SpawnedMarkers.Count, 0, "precondition: the wall's POIs spawned");
            Assert.IsNull(WallDemoHost.Of(_session).DemoFieldRoot, "precondition: the shipped config has the demo field off");
            _lod = Object.FindFirstObjectByType<LODController>();
            _camera = Camera.main;
            Assert.IsNotNull(_lod, "the wall scene runs a LODController");
            Assert.IsNotNull(_camera, "the wall scene has a main camera");
            _layoutGuard.Phase("the test");
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            LogAssert.ignoreFailingMessages = true;
            Application.logMessageReceived -= CollectUnexpectedErrors;
            _layoutGuard.Phase("TearDown, while the scene unloads");
            foreach (var o in _tracked) if (o != null) Object.Destroy(o);
            _tracked.Clear();

            var wallScene = SceneManager.GetSceneByPath(ScenePath);
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterLodWallSceneTest"));
            if (wallScene.IsValid() && wallScene.isLoaded)
                yield return SceneManager.UnloadSceneAsync(wallScene);
            yield return null;
            _layoutGuard.End();
            CollectionAssert.IsEmpty(_unexpectedErrors, "the wall scene logged errors while the demo field ran");
        }

        private DemoFieldSettings Field(int perLevel, int clump) => new()
        {
            enabled = true, seed = 5, distance_m = 1.5f, width_m = 5f, height_m = 2f, depth_m = 6f,
            dense_clump_count = clump, dense_clump_radius_m = 0.08f,
            level_counts = CurrentLevels().Select(l => new DemoFieldLevelCount { level_key = l.key, count = perLevel }).ToList(),
        };

        private List<HierarchyLevelEntry> CurrentLevels()
        {
            var config = (WallConfigData)typeof(WallSession)
                .GetField("_config", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .GetValue(_session);
            return config.hierarchy_levels;
        }

        private List<MarkerView> DemoMarkers() => _session.SpawnedMarkers.Where(m => m != null && m.PoiId.StartsWith("demo_")).ToList();

        private static IEnumerator Wait(float seconds)
        {
            float end = Time.time + seconds;
            while (Time.time < end) yield return null;
        }

        [UnityTest]
        public IEnumerator DemoField_InTheRealWallScene_IsOnAnEmptyStage_SeenAndFacingTheCamera_ThenGivesTheWallBack()
        {
            using var desktopFrame = new CardTestInput.FixedGameViewSize(1280, 720);
            yield return null;
            LogAssert.ignoreFailingMessages = true;
            var wallCameraPose = new Pose(_camera.transform.position, _camera.transform.rotation);
            var wallMarkers = _session.SpawnedMarkers.ToList();
            var noLod = new LodSettings { enabled = false };
            _session.ApplyLodSettings(noLod);

            WallDemoHost.Of(_session).ApplyDemoField(Field(perLevel: 3, clump: 0));
            yield return Wait(2f);

            var root = WallDemoHost.Of(_session).DemoFieldRoot;
            Assert.IsNotNull(root, "the field spawned");
            Assert.AreEqual(DemoFieldStage.EditorStagePosition, root.transform.position);
            Assert.AreEqual(DemoFieldStage.EditorStagePosition, _camera.transform.position, "the camera moved to the stage");
            var demo = DemoMarkers();
            Assert.AreEqual(CurrentLevels().Count * 3, demo.Count, "LOD, displacement and selection run the demo markers alone");
            Assert.AreEqual(demo.Count, _session.SpawnedMarkers.Count);
            Assert.IsTrue(wallMarkers.All(m => !m.gameObject.activeInHierarchy), "the wall's own POIs are paused");

            var sceneRenderers = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None)
                .Where(r => r.enabled && r.gameObject.activeInHierarchy && !r.transform.IsChildOf(root.transform)).ToList();
            foreach (var m in demo)
            {
                Vector3 toMarker = m.transform.position - _camera.transform.position;
                var ray = new Ray(_camera.transform.position, toMarker.normalized);
                foreach (var r in sceneRenderers)
                    Assert.IsFalse(r.bounds.IntersectRay(ray, out float hit) && hit < toMarker.magnitude,
                        m.PoiId + " is hidden behind the scene object '" + r.name + "'");
                Assert.Greater(_camera.WorldToViewportPoint(m.transform.position).z, 0f, m.PoiId + " is in front of the camera");
            }
            int onScreen = demo.Count(m =>
            {
                Vector3 vp = _camera.WorldToViewportPoint(m.transform.position);
                return vp.x >= 0f && vp.x <= 1f && vp.y >= 0f && vp.y <= 1f;
            });
            Assert.GreaterOrEqual(onScreen, demo.Count * 3 / 4, "most of the field is on screen from the stage start");

            bool viewPlane = _session.OrientationSettings?.facing_basis == "view_plane";
            foreach (var m in demo)
            {
                var billboard = m.GetComponentInParent<MarkerBillboard>();
                Vector3 forward = Vector3.ProjectOnPlane(billboard.transform.forward, Vector3.up).normalized;
                Vector3 away = Vector3.ProjectOnPlane(viewPlane
                    ? _camera.transform.forward
                    : billboard.transform.position - _camera.transform.position, Vector3.up).normalized;
                Assert.Greater(Vector3.Dot(forward, away), 0.985f, m.PoiId + " must face the camera (within 10 degrees)");
            }

            var with = Render("LodDemoFieldScene_stage.png");
            root.SetActive(false);
            var without = Render(null);
            root.SetActive(true);
            int checkedMarkers = 0;
            foreach (var m in demo)
            {
                if (ProjectedDiameterPx(m) < 8f) continue;
                Vector3 vp = _camera.WorldToViewportPoint(m.transform.position);
                if (vp.x < 0.02f || vp.x > 0.98f || vp.y < 0.02f || vp.y > 0.98f) continue;
                Vector3 sp = _camera.WorldToScreenPoint(m.transform.position);
                int reach = Mathf.Max(1, Mathf.RoundToInt(ProjectedDiameterPx(m) * 0.3f));
                float strongest = 0f;
                for (int dx = -reach; dx <= reach; dx++)
                for (int dy = -reach; dy <= reach; dy++)
                {
                    if (dx * dx + dy * dy > reach * reach) continue;
                    Color a = with.GetPixel((int)sp.x + dx, (int)sp.y + dy), b = without.GetPixel((int)sp.x + dx, (int)sp.y + dy);
                    strongest = Mathf.Max(strongest, Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b));
                }
                Assert.Greater(strongest, 0.3f, m.PoiId + " is not drawn at its own screen position");
                checkedMarkers++;
            }
            Assert.GreaterOrEqual(checkedMarkers, demo.Count / 3, "enough demo markers are on screen and big enough to check by pixel");

            var off = Field(3, 0);
            off.enabled = false;
            WallDemoHost.Of(_session).ApplyDemoField(off);
            yield return null;
            Assert.IsNull(WallDemoHost.Of(_session).DemoFieldRoot);
            Assert.AreEqual(wallCameraPose.position, _camera.transform.position, "the camera is back where it was");
            Assert.Less(Quaternion.Angle(wallCameraPose.rotation, _camera.transform.rotation), 0.01f);
            CollectionAssert.AreEquivalent(wallMarkers, _session.SpawnedMarkers, "LOD runs the wall's own POIs again");
            Assert.IsTrue(wallMarkers.All(m => m.gameObject.activeInHierarchy), "the wall's POIs are active again");
        }

        [UnityTest]
        public IEnumerator DemoField_EachControl_ChangesTheRealField_AndTheLiveReadoutFollowsLod()
        {
            LogAssert.ignoreFailingMessages = true;
            var lod = new LodSettings
            {
                density_response_mode = "hybrid", density_radius_px = 60f, transition_fade_duration_s = 0f,
                evaluation_interval_s = 0.05f,
            };
            _session.ApplyLodSettings(lod);
            var levels = CurrentLevels();
            var field = Field(perLevel: 2, clump: 0);
            WallDemoHost.Of(_session).ApplyDemoField(field);
            yield return Wait(0.5f);
            Assert.AreEqual(levels.Count * 2, DemoMarkers().Count, "precondition");

            string first = levels[0].key;
            field.level_counts.First(r => r.level_key == first).count = 6;
            WallDemoHost.Of(_session).ApplyDemoField(field);
            Assert.AreEqual(6, DemoMarkers().Count(m => m.HierarchyLevelKey == first), "the first level now has 6 markers");
            Assert.AreEqual((levels.Count - 1) * 2, DemoMarkers().Count(m => m.HierarchyLevelKey != first), "the others keep 2");

            field.dense_clump_count = 9;
            WallDemoHost.Of(_session).ApplyDemoField(field);
            var clump = DemoMarkers().Where(m => m.PoiId.StartsWith("demo_clump_")).ToList();
            Assert.AreEqual(9, clump.Count);
            float spread = clump.Max(a => clump.Max(b => (a.transform.position - b.transform.position).magnitude));
            Assert.LessOrEqual(spread, 2f * field.dense_clump_radius_m + 1e-3f, "packed within Clump Radius");

            field.show_labels = false;
            WallDemoHost.Of(_session).ApplyDemoField(field);
            Assert.IsTrue(DemoMarkers().All(m => !m.transform.Find("Label").gameObject.activeSelf), "no demo marker shows a label");
            field.show_labels = true;

            var before = DemoMarkers().ToDictionary(m => m.PoiId, m => m.transform.position);
            field.seed++;
            WallDemoHost.Of(_session).ApplyDemoField(field);
            Assert.AreEqual(DemoFieldStage.EditorStagePosition, WallDemoHost.Of(_session).DemoFieldRoot.transform.position, "the field did not move");
            CollectionAssert.AreEquivalent(before.Keys, DemoMarkers().Select(m => m.PoiId), "the same markers");
            Assert.IsTrue(DemoMarkers().Any(m => (m.transform.position - before[m.PoiId]).sqrMagnitude > 1e-4f), "in new places");

            yield return Wait(1.5f);
            var stats = _lod.LastStats;
            Assert.IsNotNull(stats, "LOD evaluated and published its readout");
            Assert.AreEqual(DemoMarkers().Count, stats.Markers, "the readout counts every running marker");
            Assert.AreEqual(stats.Markers, stats.Shown + stats.InClusters + stats.HiddenByCrowding + stats.HiddenByMaxMarkers + stats.OutOfView,
                "every marker is in exactly one outcome");
            Assert.GreaterOrEqual(stats.Clusters, 1, "the clump is a cluster in Hybrid");
            Render("LodDemoFieldScene_hybrid.png");

            var capped = new LodSettings
            {
                density_response_mode = "none", transition_fade_duration_s = 0f, evaluation_interval_s = 0.05f,
                bands = new List<LodBandEntry> { new() { max_distance_m = 9999f, max_visible_count = 1 } },
            };
            _session.ApplyLodSettings(capped);
            yield return Wait(0.6f);
            stats = _lod.LastStats;
            Assert.AreEqual(1, stats.Shown, "Max markers 1: one marker shows");
            Assert.AreEqual(stats.Markers - 1 - stats.OutOfView, stats.HiddenByMaxMarkers, "every other one is cut by Max markers");
            Assert.AreEqual(1, DemoMarkers().Count(m => m.GetComponent<CanvasGroup>().alpha > 0.01f), "and only one is really drawn");
            Assert.AreEqual((1, stats.Markers - stats.OutOfView), (stats.Bands[0].Shown, stats.Bands[0].InBand));
            Render("LodDemoFieldScene_max_markers_1.png");
        }

        private float ProjectedDiameterPx(MarkerView m)
        {
            float dist = Vector3.Distance(_camera.transform.position, m.transform.position);
            float pxPerMetre = _camera.pixelHeight / (2f * dist * Mathf.Tan(_camera.fieldOfView * 0.5f * Mathf.Deg2Rad));
            return m.SymbolDiameterMetres * pxPerMetre;
        }

        private Texture2D Render(string fileName)
        {
            int w = _camera.pixelWidth, h = _camera.pixelHeight;
            var rt = new RenderTexture(w, h, 24);
            var previousTarget = _camera.targetTexture;
            _camera.targetTexture = rt;
            _camera.Render();
            _camera.targetTexture = previousTarget;
            var previousActive = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();
            RenderTexture.active = previousActive;
            rt.Release();
            Object.Destroy(rt);
            _tracked.Add(tex);
            if (fileName != null) System.IO.File.WriteAllBytes(TestEvidence.PathFor("Lod", fileName), tex.EncodeToPNG());
            return tex;
        }
    }
}
