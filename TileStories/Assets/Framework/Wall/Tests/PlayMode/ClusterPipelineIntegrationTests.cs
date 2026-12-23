// SECTION 14 / 16 L763-2: end-to-end integration of the cluster LOD pipeline
// using the REAL LivingRoom config.json (not fabricated units).
// Drives the genuine Evaluate() stage order end-to-end:
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using TileStories;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace TileStories.Tests
{
    [Category("Wall")]
    [Category("Integration/ClusterPipeline/Real")]
    public class ClusterPipelineIntegrationTests
    {
        private const string MarkerPrefab  = FrameworkPaths.MarkerPrefab;
        private const string ClusterPrefab = FrameworkPaths.ClusterPrefab;

        private static readonly (string id, string category)[] LampFamily =
        {
            ("lamp",                 "royal_government"),
            ("lamp_religious",       "religious"),
            ("lamp_military",        "military"),
            ("lamp_residential",     "residential"),
            ("lamp_economic",        "economic"),
            ("lamp_infrastructure",  "infrastructure"),
        };

        private static readonly Vector3 LampCentroid = new Vector3(-0.95f, -0.87f, -4.18f);

        private WallConfigData _config;
        private LODController _controller;
        private Camera _camera;
        private List<MarkerView> _allMarkers = new();
        private readonly List<GameObject> _tracked = new();

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            WallConfigData config = null;
            yield return TestWall.LoadAsync(
                c => config = c);
            Assert.IsNotNull(config, "The LivingRoom (TestWall.Load) must load for this integration test.");
            _config = config;

            var look = MarkerVisualSettings.Default();
            look.Style = WallMarkerStyle.From(_config);

            var camGO = new GameObject("TestCam", typeof(Camera));
            _camera = camGO.GetComponent<Camera>();
            _camera.transform.position = LampCentroid + new Vector3(0f, 0f, 20f);
            _camera.transform.LookAt(LampCentroid);
            _camera.fieldOfView = 60f;
            _tracked.Add(camGO);

            _controller = MakeController(TestSettings());
            SetPrivate(_controller, "_camera", _camera);

            var prefab = LoadMarkerPrefab();
            foreach (var (id, category) in LampFamily)
            {
                var poi = _config.pois.FirstOrDefault(p => p.id == id);
                Assert.IsNotNull(poi, $"Lamp family POI '{id}' must exist in the LivingRoom's data.");

                Assert.IsTrue(
                    POIPositionResolver.TryResolvePosition(poi, out var worldPos),
                    $"real position resolution must succeed for {id}.");
                Assert.IsTrue(float.IsFinite(worldPos.x) && float.IsFinite(worldPos.y) && float.IsFinite(worldPos.z),
                    $"real resolved position must be finite for {id}.");

                var root = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                Assert.IsNotNull(root, "POI_Marker.prefab must instantiate.");
                root.transform.position = worldPos;
                _tracked.Add(root);

                var anchor = root.GetComponent<POIAnchor>();
                if (anchor == null) anchor = root.AddComponent<POIAnchor>();
                anchor.Initialise(poi);

                var marker = root.GetComponent<MarkerView>();
                Assert.IsNotNull(marker, "POI_Marker.prefab root must carry a MarkerView.");
                marker.Initialise(anchor, look, MarkerEffectFlags.None);
                _allMarkers.Add(marker);
            }

            Assert.AreEqual(6, _allMarkers.Count, "must spawn the 6 real lamp_* markers.");

            yield return null;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            foreach (var go in _tracked)
                if (go) UnityEngine.Object.DestroyImmediate(go);
            _tracked.Clear();
            _allMarkers.Clear();
            yield return null;
        }

        private LodSettings TestSettings()
        {
            var s = Settings("cluster");
            s.density_radius_px = 80f;
            s.cluster_min_count = 2;
            s.density_safety_escalation_enabled = false;
            s.cluster_icon_mode = "pie_and_count";
            return s;
        }

        private List<VisualUnit> RunPipelineOnce()
        {
            var visible = _controller.FrustumCull(_allMarkers);
            var distances = _controller.ComputeEffectiveDistances(visible);
            var bands = _controller.AssignBands(distances);
            var neighbors = _controller.EvaluateDensity(visible);

            var units = _controller.ApplyDensityResponse(visible, _allMarkers, bands, distances, neighbors);
            _controller.ReconcileClusters(ref units);
            _controller.ApplyCountCap(units, bands);
            _controller.ApplyVisibility(units);
            return units;
        }

        [UnityTest]
        public IEnumerator RealConfig_LampFamily_AggregatesIntoOneRealCluster()
        {
            RunPipelineOnce();
            var units = RunPipelineOnce();

            var views = GetPrivate<List<MarkerClusterView>>(_controller, "_activeClusterViews");
            Assert.AreEqual(1, views.Count, "exactly one real aggregate must form for the lamp family.");

            var cv = views[0];

            var memberIds = new HashSet<string>(cv.MemberPoiIds);
            CollectionAssert.AreEquivalent(LampFamily.Select(p => p.id).ToArray(),
                memberIds.ToArray(),
                "aggregate must contain exactly the 6 real lamp_* ids.");

            var counts = cv.CategoryCounts;
            Assert.AreEqual(6, counts.Count, "pie must resolve exactly 6 real categories.");
            foreach (var (id, category) in LampFamily)
            {
                Assert.IsTrue(counts.ContainsKey(category),
                    $"category '{category}' (from {id}) must be present in the real palette.");
                Assert.AreEqual(1, counts[category],
                    $"category '{category}' must appear exactly once in the real aggregate.");
            }

            var slices = GetPrivate<List<GameObject>>(cv, "_slices");
            Assert.AreEqual(6, slices.Count, "pie_and_count must render 6 real slices for 6 categories.");

            var countLabelText = GetPrivateText(cv, "countLabel");
            Assert.IsNotNull(countLabelText, "MarkerClusterView must wire a countLabel TMP.");
            Assert.AreEqual("+6", countLabelText, "count label must read '+6' for 6 real members.");

            var lampIds = new HashSet<string>(LampFamily.Select(p => p.id));
            Assert.IsFalse(units.Any(u => u != null && u.marker != null && lampIds.Contains(u.marker.PoiId)),
                "absorbed lamp members must not survive as standalone units.");
            Assert.IsTrue(units.Any(u => u != null && u.clusterView != null),
                "the aggregate unit (clusterView set) must be the surviving unit.");

            yield return null;
        }

        [UnityTest]
        public IEnumerator RealConfig_LampFamily_DeterministicAcrossReRuns()
        {
            RunPipelineOnce();
            RunPipelineOnce();
            var snap1 = Snapshot();

            RunPipelineOnce();
            RunPipelineOnce();
            var snap2 = Snapshot();

            Assert.AreEqual(1, snap1.aggregateCount, "first run must yield exactly one aggregate.");
            Assert.AreEqual(1, snap2.aggregateCount, "re-run must not duplicate the aggregate.");
            CollectionAssert.AreEqual(snap1.memberIds.OrderBy(x => x).ToArray(),
                snap2.memberIds.OrderBy(x => x).ToArray(),
                "deterministic: identical member set across re-runs.");
            CollectionAssert.AreEqual(snap1.categories.OrderBy(x => x).ToArray(),
                snap2.categories.OrderBy(x => x).ToArray(),
                "deterministic: identical category palette across re-runs.");

            yield return null;
        }

        private (int aggregateCount, List<string> memberIds, List<string> categories) Snapshot()
        {
            var views = GetPrivate<List<MarkerClusterView>>(_controller, "_activeClusterViews");
            var members = new List<string>();
            var cats = new List<string>();
            foreach (var v in views)
            {
                members.AddRange(v.MemberPoiIds);
                foreach (var kvp in v.CategoryCounts) cats.Add(kvp.Key);
            }
            return (views.Count, members, cats);
        }

        private static LodSettings Settings(string mode) => new()
        {
            enabled = true,
            density_response_mode = mode,
            density_radius_px = 40f,
            shrink_start_neighbor_count = 2,
            cluster_min_count = 5,
            density_safety_escalation_enabled = true,
            density_safety_escalation_multiplier = 2f,
            cluster_icon_mode = "count_only",
            cluster_band_source = "centroid",
            cluster_band_hysteresis_enabled = true,
            cluster_dissolve_grace_cycles = 3,
            hysteresis_margin_m = 0.5f,
            transition_fade_duration_s = 0.3f,
        };

        private LODController MakeController(LodSettings settings)
        {
            var rig = new GameObject("LODControllerRig");
            _tracked.Add(rig);
            var controller = rig.AddComponent<LODController>();
            SetPrivate(controller, "_settings", settings);

#if UNITY_EDITOR
            var prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(ClusterPrefab);
            Assert.IsNotNull(prefab, "POI_Cluster.prefab missing at " + ClusterPrefab);
            SetPrivate(controller, "_clusterPrefab", prefab);
#else
            Assert.Fail("ClusterPipelineIntegrationTests requires the Unity Editor (AssetDatabase).");
#endif
            return controller;
        }

        private static GameObject LoadMarkerPrefab()
        {
            var prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(MarkerPrefab);
            Assert.IsNotNull(prefab, "POI_Marker.prefab missing at " + MarkerPrefab);
            return prefab;
        }

        private static void SetPrivate(object target, string name, object value)
        {
            var f = target.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
            Assert.IsNotNull(f, "field '" + name + "' not found on " + target.GetType().Name);
            f.SetValue(target, value);
        }

        private static T GetPrivate<T>(object target, string name)
        {
            var f = target.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(f, "field '" + name + "' not found on " + target.GetType().Name);
            return (T)f.GetValue(target);
        }

        private static string GetPrivateText(object target, string name)
        {
            var f = target.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(f, "field '" + name + "' not found on " + target.GetType().Name);
            var val = f.GetValue(target);
            Assert.IsNotNull(val, "field '" + name + "' is null on " + target.GetType().Name);
            var textProp = val.GetType().GetProperty("text");
            Assert.IsNotNull(textProp, "field '" + name + "' has no 'text' property.");
            return textProp.GetValue(val)?.ToString();
        }
    }
}
