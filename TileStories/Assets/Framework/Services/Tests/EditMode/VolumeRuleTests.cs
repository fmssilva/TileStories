// VolumeRule: the Premium shadow lists read into layers.
// And the bands each layer paints on a face (V7l).
using System.Linq;
using NUnit.Framework;
using TileStories.Services;
using UnityEngine;

namespace TileStories.Editor.Tests
{
    [Category("Services")]
    public class VolumeRuleTests
    {
        private const string DarkSolid = "inset 0 1px 0 rgba(255,255,255,.5), inset 0 0 0 1px rgba(255,255,255,.13), inset 0 18px 20px -14px rgba(255,255,255,.08)";
        private const string LightDrop = "0 0 0 1px rgba(20,17,13,.26), 0 3px 6px rgba(20,17,13,.18), 0 22px 40px -12px rgba(20,17,13,.40)";
        private static readonly RRect Face = new(0, 0, 200, 100, 16, 16, 16, 16);

        [Test]
        public void Parse_ReadsEveryLayerOfTheLabsList_InsetOffsetBlurSpreadAndColour()
        {
            var l = VolumeRule.Parse(DarkSolid);
            Assert.AreEqual(3, l.Count);
            Assert.IsTrue(l.All(x => x.Inset));
            Assert.AreEqual(1f, l[0].Y);
            Assert.AreEqual(0.5f, l[0].Colour.a, 0.001f);
            Assert.AreEqual(-14f, l[2].Spread);
            Assert.AreEqual(20f, l[2].Blur);
            var d = VolumeRule.Parse(LightDrop);
            Assert.AreEqual(3, d.Count);
            Assert.IsFalse(d[0].Inset);
            Assert.AreEqual(22f, d[2].Y);
            Assert.AreEqual(0, VolumeRule.Parse("0 0 0 0 transparent").Count, "a clear layer paints nothing");
            Assert.AreEqual(0, VolumeRule.Parse("").Count);
        }

        [Test]
        public void ACurvedEdge_RunsStraightFromRowToRow_NoSteps()
        {
            var disc = new RRect(0, 0, 40, 40, 20, 20, 20, 20);
            var ring = VolumeRule.Bands(VolumeRule.Parse("0 0 0 1.5px #000000")[0], disc).Where(q => q.X0 < 20f).OrderBy(q => q.Y0).ToList();
            Assert.Greater(ring.Count(q => Mathf.Abs(q.X0 - q.X0b) > 0.2f), 4, "the rows slant along the curve");
            for (int i = 1; i < ring.Count; i++)
                if (Mathf.Abs(ring[i].Y0 - ring[i - 1].Y1) < 0.01f) Assert.AreEqual(ring[i - 1].X0b, ring[i].X0, 0.01f, "row " + i + " starts where the last one ends");
        }

        [Test]
        public void TheTopLine_FillsOnlyTheFirstRows_AndTheRim_TheEdgeAllRound()
        {
            var line = VolumeRule.Bands(VolumeRule.Parse("inset 0 2px 0 #FFFFFF")[0], Face);
            Assert.AreEqual(0f, line.Min(q => q.Y0), 0.01f);
            Assert.LessOrEqual(line.Where(q => q.X1 - q.X0 > 100f).Max(q => q.Y1), 2.01f, "the wide part of the line is two px deep");
            var rim = VolumeRule.Bands(VolumeRule.Parse("inset 0 0 0 1.5px #FFFFFF")[0], Face);
            Assert.AreEqual(0f, rim.Min(q => q.Y0), 0.01f);
            Assert.AreEqual(100f, rim.Max(q => q.Y1), 0.6f);
            Assert.Less(rim.Where(q => q.Y0 > 40f && q.Y1 < 60f).Max(q => q.X1 - q.X0), 2f, "down the sides the rim is a thin band");
        }

        [Test]
        public void TheFootGloss_FadesFromItsColourAtTheEdge_ToNothing()
        {
            var foot = VolumeRule.Bands(VolumeRule.Parse("inset 0 -24px 26px -14px rgba(20,17,13,.30)")[0], Face);
            var last = foot.OrderBy(q => q.Y1).Last();
            Assert.AreEqual(100f, last.Y1, 0.6f);
            Assert.Greater(last.Bottom.a, 0.25f, "full colour at the foot");
            Assert.Less(foot.OrderBy(q => q.Y0).First().Top.a, 0.02f, "none where the ramp ends");
        }

        [Test]
        public void TheDrop_StaysOutsideTheFace_AndGrowsDownByItsOffset()
        {
            var drop = VolumeRule.Parse(LightDrop);
            var bands = VolumeRule.Bands(drop[2], Face);
            Assert.Greater(bands.Max(q => q.Y1), 100f + 10f, "the drop reaches below the foot");
            foreach (var q in bands.Where(b => b.Y0 > 20f && b.Y1 < 80f))
                Assert.IsTrue(q.X1 <= 0.01f || q.X0 >= 199.99f, "no band lies on the face's flank interior");
        }

        [Test]
        public void OverGround_UnitysLinearBlend_GivesTheLabsPixel_TheDarkShineLowerTheLightFootDeeper()
        {
            float Pixel(float c, float a, float g) => Mathf.LinearToGammaSpace(a * Mathf.GammaToLinearSpace(c) + (1 - a) * Mathf.GammaToLinearSpace(g)) * 255f;
            var shine = VolumeRule.OverGround(VolumeRule.Parse("inset 0 18px 20px -14px rgba(255,255,255,.08)")[0], new Color(28 / 255f, 28 / 255f, 28 / 255f));
            Assert.AreEqual(0.08f * 255 + 0.92f * 28, Pixel(1f, shine.Colour.a, 28 / 255f), 1f, "U-AT5 study: the dark panel's shine is the Lab's pixel");
            Assert.Less(shine.Colour.a, 0.03f, "a white shine on a dark face drops its alpha");
            var foot = VolumeRule.OverGround(VolumeRule.Parse("inset 0 -26px 28px -16px rgba(20,20,20,.14)")[0], new Color(248 / 255f, 248 / 255f, 248 / 255f));
            Assert.AreEqual(0.14f * 20 + 0.86f * 248, Pixel(20 / 255f, foot.Colour.a, 248 / 255f), 1f, "U-AT5 study: the light panel's foot is the Lab's pixel");
            Assert.Greater(foot.Colour.a, 0.14f, "a dark foot on a light face raises its alpha");
            Assert.AreEqual(0.5f, VolumeRule.OverGround(VolumeRule.Parse("inset 0 1px 0 rgba(28,28,28,.5)")[0], new Color(28 / 255f, 28 / 255f, 28 / 255f)).Colour.a, 1e-6f, "its own colour as ground: unchanged");
        }

        [Test]
        public void AGlassFaceWithNoWallCopy_IsSeenAtItsToken_ThroughSeen_DarkGlassOnALightWallRises()
        {
            float Lum(Color c) => 0.2126f * c.linear.r + 0.7152f * c.linear.g + 0.0722f * c.linear.b;
            var wall = new Color(200 / 255f, 190 / 255f, 180 / 255f);
            var glass = new Color(26 / 255f, 27 / 255f, 30 / 255f, 0.88f);
            var seen = VolumeRule.Seen(glass, wall);
            var gammaPixel = Color.Lerp(wall, glass, glass.a);
            var linearPixel = (Color.Lerp(wall.linear, glass.linear, seen.a)).gamma;
            Assert.AreEqual(Lum(gammaPixel), Lum(linearPixel), 1e-3f, "Unity's linear blend at the seen alpha lands on the browser's pixel");
            Assert.Greater(seen.a, glass.a, "dark glass on a light wall: its alpha rises (the 29 Dec fault read it at ~0.62)");
            var light = new Color(244 / 255f, 240 / 255f, 232 / 255f, 0.6f);
            Assert.Less(VolumeRule.Seen(light, new Color(60 / 255f, 70 / 255f, 110 / 255f)).a, light.a, "light glass on a dark wall: its alpha drops");
        }

        [Test]
        public void AGradedContour_RunsFromItsTopColourDownToItsBottomColour_InsideAndOut()
        {
            var rim = VolumeRule.Parse("inset 0 0 0 1.5px linear-gradient(#FFFFFF, rgba(255,255,255,.30))");
            Assert.AreEqual(1, rim.Count, "a graded colour is one drawn layer");
            Assert.IsTrue(rim[0].Graded);
            Assert.AreEqual(1f, rim[0].Colour.a, 1e-4f);
            Assert.AreEqual(0.3f, rim[0].Bottom.a, 1e-4f);
            var bands = VolumeRule.Bands(rim[0], Face);
            Assert.AreEqual(1f, bands.OrderBy(q => q.Y0).First().Top.a, 0.02f, "lit at the top");
            Assert.AreEqual(0.3f, bands.OrderBy(q => q.Y1).Last().Bottom.a, 0.02f, "its bottom colour at the foot");
            var mid = bands.Where(q => q.Y0 >= 49f && q.Y1 <= 51f).ToList();
            Assert.Greater(mid.Count, 0, "precondition: rows at mid-height");
            Assert.AreEqual(0.65f, mid[0].Top.a, 0.02f, "half way down, half way between");
            var thread = VolumeRule.Bands(VolumeRule.Parse("0 0 0 1.5px linear-gradient(rgba(20,17,13,.16), rgba(20,17,13,.52))")[0], Face);
            Assert.Less(thread.Where(q => q.Y1 <= 1f).Max(q => q.Top.a), 0.18f, "the thread light over the top");
            Assert.Greater(thread.Where(q => q.Y0 >= 99f).Max(q => q.Bottom.a), 0.5f, "and dark under the foot");
            Assert.AreEqual(0, VolumeRule.Parse("inset 0 0 0 1px linear-gradient(transparent, rgba(0,0,0,0))").Count, "a graded layer clear at both ends paints nothing");
            var seen = VolumeRule.OverGround(rim[0], new Color(28 / 255f, 28 / 255f, 28 / 255f));
            Assert.AreNotEqual(rim[0].Bottom.a, seen.Bottom.a, "both ends are set for Unity's linear blend");
        }

        [Test]
        public void AGradedContourWithAMidStop_PassesThroughItsMidColourAtItsShare()
        {
            var rim = VolumeRule.Parse("inset 0 0 0 2.5px linear-gradient(rgba(255,255,255,1), rgba(255,255,255,.72) 38%, rgba(20,17,13,.40))");
            Assert.AreEqual(1, rim.Count, "a three-stop colour is one drawn layer");
            Assert.AreEqual(0.38f, rim[0].MidAt, 1e-4f);
            Assert.AreEqual(0.72f, VolumeRule.At(rim[0], Face, 38f).a, 0.01f, "the mid colour at 38 % of the height");
            Assert.AreEqual(1f, VolumeRule.At(rim[0], Face, 38f).r, 0.01f, "still white there");
            var foot = VolumeRule.At(rim[0], Face, 100f);
            Assert.AreEqual(20f / 255f, foot.r, 0.01f, "the dark thread colour at the foot");
            Assert.AreEqual(0.40f, foot.a, 0.01f);
            Assert.AreEqual(0.86f, VolumeRule.At(rim[0], Face, 19f).a, 0.01f, "half way to the mid stop, half way between");
            Assert.IsFalse(VolumeRule.TryGradient("linear-gradient(#FFF, #FFF 120%, #000)", out _, out _, out _, out _), "a mid share outside the face is not a gradient");
        }

        [Test]
        public void ARoundedFace_NarrowsAtItsCorners()
        {
            Assert.IsTrue(Face.Span(0.5f, out float a0, out float a1));
            Assert.Greater(a0, 5f);
            Assert.Less(a1, 195f);
            Assert.IsTrue(Face.Span(50f, out a0, out a1));
            Assert.AreEqual(0f, a0, 0.01f);
            Assert.AreEqual(200f, a1, 0.01f);
            Assert.IsFalse(Face.Span(-1f, out _, out _));
        }
    }
}
