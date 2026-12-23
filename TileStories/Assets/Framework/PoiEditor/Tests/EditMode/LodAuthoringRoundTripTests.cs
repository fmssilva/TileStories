// The LOD settings survive a JSON round trip; its foldouts exist
// Mirrors the Editor's SaveConfig and the runtime WallConfigLoader via JsonUtility.
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using TileStories.Data;

namespace TileStories.Editor.Tests
{

    [Category("PoiEditor")]
    public class LodEditorRoundTripTests
    {
        [Test]
        public void RoundTrip_LodSettings_ThroughJsonUtility()
        {
            var config = new WallConfigData { wall_id = "test_wall" };
            config.lod_settings = LodAutoSuggest.Suggest(18);
            config.lod_settings.density_response_mode = "cluster";
            config.lod_settings.density_safety_escalation_multiplier = 3f;

            config.lod_settings.bands[2].details = "far sentinel";
            config.lod_settings.cluster_band_source = "nearest_member";
            config.lod_settings.cluster_band_hysteresis_enabled = false;
            config.lod_settings.cluster_dissolve_grace_cycles = 7;

            string json = JsonUtility.ToJson(config, true);
            var loaded = JsonUtility.FromJson<WallConfigData>(json);

            Assert.IsNotNull(loaded.lod_settings, "lod_settings survives round-trip");
            Assert.AreEqual(config.lod_settings.bands.Count, loaded.lod_settings.bands.Count);
            Assert.AreEqual(7f, loaded.lod_settings.bands[1].max_distance_m);
            Assert.AreEqual(15, loaded.lod_settings.bands[1].max_visible_count);
            Assert.AreEqual("cluster", loaded.lod_settings.density_response_mode);
            Assert.AreEqual(3f, loaded.lod_settings.density_safety_escalation_multiplier);
            Assert.AreEqual("far sentinel", loaded.lod_settings.bands[2].details, "additive band details survives");

            Assert.AreEqual("nearest_member", loaded.lod_settings.cluster_band_source, "cluster band source survives round-trip");
            Assert.AreEqual(false, loaded.lod_settings.cluster_band_hysteresis_enabled, "cluster hysteresis toggle survives round-trip");
            Assert.AreEqual(7, loaded.lod_settings.cluster_dissolve_grace_cycles, "cluster dissolve grace cycles survives round-trip");

            Assert.AreEqual(config.lod_settings.cluster_min_count, loaded.lod_settings.cluster_min_count);
            Assert.AreEqual(config.lod_settings.shrink_start_neighbor_count, loaded.lod_settings.shrink_start_neighbor_count);
        }

        [Test]
        public void FoldoutSectionMethods_AndState_Exist()
        {
            var t = typeof(POIEditorToolWindow);
            Assert.IsNotNull(
                t.GetMethod("DrawGlobalLodSection", BindingFlags.NonPublic | BindingFlags.Instance),
                "DrawGlobalLodSection must be wired on the editor window");
            Assert.IsNotNull(
                t.GetField("_showGlobalLod", BindingFlags.NonPublic | BindingFlags.Instance),
                "_showGlobalLod state field must exist");
            Assert.IsNull(t.GetMethod("DrawGlobalZoomSection", BindingFlags.NonPublic | BindingFlags.Instance), "the camera zoom section is gone");

            Assert.IsNotNull(typeof(LodSettings).GetField("cluster_band_source"), "LodSettings.cluster_band_source must exist for the Band Source foldout field");
            Assert.IsNotNull(typeof(LodSettings).GetField("cluster_band_hysteresis_enabled"), "LodSettings.cluster_band_hysteresis_enabled must exist for the Band Hysteresis toggle");
            Assert.IsNotNull(typeof(LodSettings).GetField("cluster_dissolve_grace_cycles"), "LodSettings.cluster_dissolve_grace_cycles must exist for the Dissolve Grace field");
        }
    }
}
