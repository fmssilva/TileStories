using System.Linq;
using NUnit.Framework;
using TileStories.Services;
using UnityEngine;

namespace TileStories.Editor.Tests
{
    // VolumeRule: the Lab's Premium shadow lists read into layers, and the bands each layer paints on a face (V7l).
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
