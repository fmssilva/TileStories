using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using NUnit.Framework;
using TileStories;
using TileStories.Services;

namespace TileStories.Tests
{
    // The shared UI Toolkit PanelSettings: one for every screen-space panel, in dp (Constant Pixel Size; the format host writes
    // scale = dpi / 160 on a device, the Editor's Game view pixels are dp at scale 1), so a tablet is a tablet, never a stretched phone.
    [Category("Services")]
    public class PanelSettingsTests
    {
        private const string AssetPath = FrameworkPaths.PanelSettings;

        [Test]
        public void Shared_PanelSettings_is_constant_pixel_size_at_scale_one()
        {
            var ps = AssetDatabase.LoadAssetAtPath<PanelSettings>(AssetPath);
            Assert.IsNotNull(ps, "Shared PanelSettings.asset missing at Runtime/UI/Shared/PanelSettings.asset");
            Assert.AreEqual("ConstantPixelSize", ps.scaleMode.ToString());
            Assert.AreEqual(1f, ps.scale, "the asset holds scale 1: only a device's format host writes another, at run time");
        }
    }
}
