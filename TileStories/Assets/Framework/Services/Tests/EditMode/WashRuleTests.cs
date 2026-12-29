// WashRule, tier 0: the kit's tint drawn through the panel's linear blend lands on v6's sRGB mix, over a dark and a light paper.
// A dark tint over the light paper keeps its hue; the drawn alpha is never fainter than the amount.
using NUnit.Framework;
using UnityEngine;
using TileStories.LookKit;

namespace TileStories.Editor.Tests
{
    [Category("Services")]
    public class WashRuleTests
    {
        [Test]
        public void TheTint_PaintedThroughTheLinearBlend_LandsOnV6sSrgbMix()
        {
            var sheet = new Color(15 / 255f, 16 / 255f, 18 / 255f);
            var tint = new Color(232 / 255f, 168 / 255f, 90 / 255f);
            foreach (float a in new[] { 0.04f, 0.12f, 0.2f })
            {
                var drawn = WashRule.Tint(sheet, tint, a);
                var seen = WashRule.BlendLinear(sheet, drawn);
                var want = Color.Lerp(sheet, tint, a);
                Assert.AreEqual(a, drawn.a, 1e-6f, "drawn at the amount");
                Assert.AreEqual(want.r, seen.r, 0.004f, a + ": red as v6's mix");
                Assert.AreEqual(want.g, seen.g, 0.004f, a + ": green");
                Assert.AreEqual(want.b, seen.b, 0.004f, a + ": blue");
            }
            var raw = WashRule.BlendLinear(sheet, new Color(tint.r, tint.g, tint.b, 0.12f));
            Assert.Greater(raw.r, Color.Lerp(sheet, tint, 0.12f).r + 0.1f, "precondition of the rule: a raw alpha reads far brighter");
        }

        [Test]
        public void ADarkTint_OverTheLightSheet_LandsOnV6sMix_AndKeepsItsHue()
        {
            var sheet = new Color(248 / 255f, 246 / 255f, 242 / 255f);
            var navy = new Color(31 / 255f, 58 / 255f, 138 / 255f);
            var plum = new Color(120 / 255f, 40 / 255f, 90 / 255f);
            foreach (float a in new[] { 0.04f, 0.12f, 0.2f })
                foreach (var tint in new[] { navy, plum })
                {
                    var drawn = WashRule.Tint(sheet, tint, a);
                    var seen = WashRule.BlendLinear(sheet, drawn);
                    var want = Color.Lerp(sheet, tint, a);
                    Assert.GreaterOrEqual(drawn.a, a, "never fainter than the amount");
                    Assert.AreEqual(want.r, seen.r, 0.004f, a + " " + (Color32)tint + ": red as v6's mix");
                    Assert.AreEqual(want.g, seen.g, 0.004f, a + " " + (Color32)tint + ": green");
                    Assert.AreEqual(want.b, seen.b, 0.004f, a + " " + (Color32)tint + ": blue");
                }
            var navySeen = WashRule.BlendLinear(sheet, WashRule.Tint(sheet, navy, 0.2f));
            var plumSeen = WashRule.BlendLinear(sheet, WashRule.Tint(sheet, plum, 0.2f));
            Assert.Greater(((Vector4)navySeen - (Vector4)plumSeen).magnitude, 0.05f, "two hues stay two hues");
            Assert.Greater(navySeen.b, navySeen.r + 0.03f, "...the navy one reads blue");
        }
    }
}
