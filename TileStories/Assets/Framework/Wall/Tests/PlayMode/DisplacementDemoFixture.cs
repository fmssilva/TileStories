// Shared set-up of the Displacement PlayMode suites (_2.5)
// The shipped LivingRoom config spawned by a real WallSession with the real POI_Marker prefab, a real LODController
// running step 8 and a real MainCamera rendering into a fixed 1280 x 720 target.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace TileStories.Tests
{
    public abstract class DisplacementDemoFixture
    {
        private const string MarkerPrefabPath = FrameworkPaths.MarkerPrefab;
        private const string ClusterPrefabPath = FrameworkPaths.ClusterPrefab;
        protected const int Width = 1280;
        protected const int Height = 720;

        private readonly List<Object> _tracked = new();
        protected WallConfigData Config;
        protected WallSession Session;
        protected LODController Lod;
        protected Camera Cam;
        protected GameObject[] WallPois;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            WallConfigData config = null;
            yield return TestWall.LoadAsync( c => config = c);
            Assert.IsNotNull(config, "The LivingRoom (TestWall.Load) must load for this test.");
            Config = config;
            Config.effect_defaults.preview = new EffectDefaults.EffectPreviewSettings();
            Config.outline_preview = new OutlinePreviewSettings();
            Config.demo_field = new DemoFieldSettings();
            Config.displacement_demo = new DisplacementDemoSettings();

            var camGO = new GameObject("DisplacementTestCamera", typeof(Camera)) { tag = "MainCamera" };
            Cam = camGO.GetComponent<Camera>();
            Cam.fieldOfView = 60f;
            Cam.clearFlags = CameraClearFlags.SolidColor;
            Cam.backgroundColor = Color.black;
            var target = new RenderTexture(Width, Height, 24);
            Cam.targetTexture = target;
            _tracked.Add(camGO);
            _tracked.Add(target);

            var anchorGO = new GameObject("PlacementCorrectionAnchor");
            var wsGO = new GameObject("WallSessionHolder");
            wsGO.SetActive(false);
            Session = wsGO.AddComponent<WallSession>();
            _tracked.Add(anchorGO);
            _tracked.Add(wsGO);
#if UNITY_EDITOR
            SetField(Session, "_config", Config);
            SetField(Session, "poiAnchorPrefab", AssetDatabase.LoadAssetAtPath<GameObject>(MarkerPrefabPath));
            SetField(Session, "correctionAnchor", anchorGO.transform);
            Session.GetType().GetMethod("SpawnPOIs", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(Session, null);

            var lodGO = new GameObject("LODController", typeof(LODController));
            _tracked.Add(lodGO);
            Lod = lodGO.GetComponent<LODController>();
            SetField(Lod, "_wallSession", Session);
            SetField(Lod, "_camera", Cam);
            SetField(Lod, "_clusterPrefab", AssetDatabase.LoadAssetAtPath<GameObject>(ClusterPrefabPath));
#else
            Assert.Fail("Needs the Editor (AssetDatabase).");
#endif
            WallPois = Session.SpawnedMarkers.Select(m => m.gameObject).ToArray();
            Assert.AreEqual(Config.pois.Count, WallPois.Length, "precondition: every wall POI spawned");
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            foreach (var o in _tracked)
                if (o != null) Object.DestroyImmediate(o);
            _tracked.Clear();
            yield return null;
        }

        protected IEnumerator Demo(DisplacementDemoSettings demo)
        {
            demo.enabled = true;
            WallDemoHost.Of(Session).ApplyDisplacementDemo(demo);
            SkipReveals();
            yield return Settle();
        }

        protected IEnumerator Displacement(DisplacementSettings settings)
        {
            Session.ApplyDisplacementSettings(settings);
            yield return Settle();
        }

        protected IEnumerator Settle()
        {
            yield return null;
            for (int i = 0; i < 3; i++)
            {
                Lod.Evaluate();
                yield return null;
            }
        }

        protected static DisplacementSettings D(System.Action<DisplacementSettings> edit = null)
        {
            var s = new DisplacementSettings();
            edit?.Invoke(s);
            return s;
        }

        private void SkipReveals()
        {
            if (WallDemoHost.Of(Session).DisplacementDemoRoot == null) return;
            foreach (var reveal in WallDemoHost.Of(Session).DisplacementDemoRoot.GetComponentsInChildren<MarkerRevealEffect>())
                reveal.SkipToEnd();
        }

        protected DisplacementStats Stats => Lod.LastDisplacementStats;

        protected List<MarkerView> LiveMarkers => Session.SpawnedMarkers.ToList();

        protected List<MarkerView> ReferenceMarkers => WallDemoHost.Of(Session).DisplacementDemoRoot == null
            ? new List<MarkerView>()
            : WallDemoHost.Of(Session).DisplacementDemoRoot.GetComponentsInChildren<MarkerView>(true).Where(m => m.PoiId.EndsWith("_ref")).ToList();

        protected MarkerView Live(string id)
        {
            var m = Session.SpawnedMarkers.FirstOrDefault(v => v.PoiId == id);
            Assert.IsNotNull(m, "live demo marker " + id);
            return m;
        }

        protected MarkerView Reference(string id)
        {
            var m = ReferenceMarkers.FirstOrDefault(v => v.PoiId == id + "_ref");
            Assert.IsNotNull(m, "reference copy of " + id);
            return m;
        }

        protected MarkerView[] Group(string shortName) =>
            LiveMarkers.Where(m => m.PoiId.StartsWith("ddemo_" + shortName + "_")).ToArray();

        protected Vector2 ScreenOf(Vector3 world)
        {
            Vector3 s = Cam.WorldToScreenPoint(world);
            return new Vector2(s.x, s.y);
        }

        protected Vector2 LabelScreen(MarkerView m) => ScreenOf(m.LabelRect.position);

        protected static MarkerLeaderLine Line(MarkerView m) => m.GetComponent<MarkerLeaderLine>();

        protected static LineRenderer Renderer(MarkerView m) => m.GetComponent<LineRenderer>();

        protected int ShownLines => LiveMarkers.Count(m => Line(m).IsShown);

        protected Texture2D Render()
        {
            Cam.Render();
            var previous = RenderTexture.active;
            RenderTexture.active = Cam.targetTexture;
            var tex = new Texture2D(Width, Height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
            tex.Apply();
            RenderTexture.active = previous;
            _tracked.Add(tex);
            return tex;
        }

        protected static void SavePng(Texture2D tex, string name) =>
            File.WriteAllBytes(TestEvidence.PathFor("Displacement", name + ".png"), tex.EncodeToPNG());

        protected static void SetField(object target, string name, object value)
        {
            var f = target.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(f, target.GetType().Name + "." + name + " must exist");
            f.SetValue(target, value);
        }
    }
}
