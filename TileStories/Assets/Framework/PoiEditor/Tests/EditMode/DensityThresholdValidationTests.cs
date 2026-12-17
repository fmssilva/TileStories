using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using TileStories.Data;

namespace TileStories.Tests
{
    // Tests the shrink/cluster threshold ordering rule of ValidateDensityThresholds.
    // Pure data validation through LODController.IsDensityConfigValid; no scene.
    [Category("PoiEditor")]
    public class DensityThresholdValidationTests
    {
        private static TileStories.Editor.POIEditorToolWindow _window;

        [TearDown]
        public void DestroyWindow()
        {
            if (_window != null) UnityEngine.Object.DestroyImmediate(_window);
            _window = null;
        }

        private static TileStories.Editor.POIEditorToolWindow CreateWindowWithConfig(TileStories.Data.WallConfigData config)
        {
            var window = _window = UnityEngine.ScriptableObject.CreateInstance<TileStories.Editor.POIEditorToolWindow>();
            var field = typeof(TileStories.Editor.POIEditorToolWindow).GetField("_config",
                BindingFlags.NonPublic | BindingFlags.Instance);
            field?.SetValue(window, config);
            return window;
        }

        private static System.Collections.Generic.List<TileStories.Editor.EditorAlertItem> InvokeValidator(
            TileStories.Editor.POIEditorToolWindow window)
        {
            var method = typeof(TileStories.Editor.POIEditorToolWindow).GetMethod("ValidateDensityThresholds",
                BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(method, "ValidateDensityThresholds not found on POIEditorToolWindow");
            return (System.Collections.Generic.List<TileStories.Editor.EditorAlertItem>)method.Invoke(window, null);
        }

        private static TileStories.Data.WallConfigData ConfigWithLod(int shrinkStart, int clusterMin)
        {
            var config = new TileStories.Data.WallConfigData();
            config.lod_settings = new TileStories.Data.LodSettings
            {
                shrink_start_neighbor_count = shrinkStart,
                cluster_min_count = clusterMin
            };
            return config;
        }

        [Test]
        public void ShrinkBelowCluster_ProducesNoIssues()
        {
            var issues = InvokeValidator(CreateWindowWithConfig(ConfigWithLod(3, 5)));
            Assert.AreEqual(0, issues.Count);
        }

        [Test]
        public void ShrinkEqualToCluster_ProducesOneIssue()
        {
            var issues = InvokeValidator(CreateWindowWithConfig(ConfigWithLod(5, 5)));
            Assert.AreEqual(1, issues.Count);
            StringAssert.Contains("strictly less than", issues[0].problem);
        }

        [Test]
        public void ShrinkAboveCluster_ProducesOneIssue()
        {
            var issues = InvokeValidator(CreateWindowWithConfig(ConfigWithLod(6, 5)));
            Assert.AreEqual(1, issues.Count);
            StringAssert.Contains("Suggest Values", issues[0].fixHint);
        }

        [Test]
        public void NullLodSettings_ProducesNoIssues()
        {
            var config = new TileStories.Data.WallConfigData();
            config.lod_settings = null;
            var issues = InvokeValidator(CreateWindowWithConfig(config));
            Assert.AreEqual(0, issues.Count);
        }
    }
}
