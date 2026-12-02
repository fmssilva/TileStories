using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // BrightLightRule: Auto sets the sun state at the threshold, Off never; the estimate's brightness, else its lumens, else none
    [Category("Services")]
    public class BrightLightRuleTests
    {
        [Test]
        public void Auto_AtOrAboveTheThreshold_IsBright_OffNever_NoEstimateNever()
        {
            float t = BrightLightRule.DefaultThreshold;
            Assert.IsTrue(BrightLightRule.IsBright(BrightLightRule.Auto, t, 0.8f), "at the threshold");
            Assert.IsTrue(BrightLightRule.IsBright(BrightLightRule.Auto, t, 0.95f), "above it");
            Assert.IsFalse(BrightLightRule.IsBright(BrightLightRule.Auto, t, 0.79f), "under it");
            Assert.IsFalse(BrightLightRule.IsBright(BrightLightRule.Off, t, 1f), "Off: never, however bright");
            Assert.IsFalse(BrightLightRule.IsBright(BrightLightRule.Auto, t, null), "no estimate: normal");
        }

        [Test]
        public void Brightness_TheProvidersBrightness_ElseItsLumens_ElseNone()
        {
            Assert.AreEqual(0.6f, BrightLightRule.Brightness(0.6f, 2000f).Value, 1e-6f, "ARCore's brightness wins");
            Assert.AreEqual(0.5f, BrightLightRule.Brightness(null, 500f).Value, 1e-6f, "ARKit's lumens over the nominal");
            Assert.AreEqual(1f, BrightLightRule.Brightness(null, 5000f).Value, 1e-6f, "clamped to 1");
            Assert.IsNull(BrightLightRule.Brightness(null, null), "neither: none");
        }
    }
}
