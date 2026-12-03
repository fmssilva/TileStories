// Tests for OnTapScrimRule: tone, alpha and stops
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The bleed's ramp baked at import (on-tap-compose.js tcpRampTone, tcpScrimFit, rounds L3b-L3c): three planted pictures (dark, light,
    // a checker) under the two Modes' inks and Fan-out on a landscape band, run through the Lab's own tcpScrimFit; the samples it took, the
    // tone, the least alpha, the worst ground and the ramp's stops matched (LabComposeExpected.Scrims)
    [Category("Wall")]
    public class WallOnTapScrimRuleTests
    {
        private static List<int[]> Samples(LabComposeExpected.ScrimScene s) =>
            Enumerable.Range(0, s.Samples.Length / 3).Select(i => new[] { s.Samples[3 * i], s.Samples[3 * i + 1], s.Samples[3 * i + 2] }).ToList();

        [Test]
        public void TheTone_TheAlphaAndTheWorstGround_AsTheLab_ThreePicturesTwoModes()
        {
            var scenes = LabComposeExpected.Scrims();
            Assert.AreEqual(7, scenes.Count);
            foreach (var s in scenes)
            {
                var smp = Samples(s);
                Assert.AreEqual(200, smp.Count, s.Name + ": the Lab's 20 x 10 samples");
                Assert.AreEqual(s.Kind, OnTapScrimRule.KindOf(s.Mode), s.Name + ": light paper, dark deep");
                var tint = OnTapScrimRule.Tone(smp, s.Kind);
                CollectionAssert.AreEqual(s.Tint, tint, s.Name + ": the tone");
                var a = OnTapScrimRule.Alpha(smp, tint, s.Inks);
                Assert.IsTrue(a.Met, s.Name + ": the target met within Max");
                Assert.AreEqual(s.Alpha, a.Alpha, 1e-6, s.Name + ": the least alpha");
                CollectionAssert.AreEqual(s.Ground, a.Ground, s.Name + ": the worst ground");
                foreach (var q in smp)
                foreach (var ink in s.Inks)
                    Assert.GreaterOrEqual(OnTapScrimRule.Contrast(ink, Over(tint, a.Alpha, q)), 4.8 - 1e-9, s.Name + ": every ink at 4.8:1 on every sample");
            }
        }

        [Test]
        public void TheRampsStops_AsTheLab_EasedFromTheClearPictureToTheWords_TheFootAbove()
        {
            foreach (var s in LabComposeExpected.Scrims())
            {
                var st = OnTapScrimRule.Stops(s.Y0, s.Extent, s.Alpha);
                Assert.AreEqual(s.Stops.Length, st.Count, s.Name);
                for (int i = 0; i < st.Count; i++)
                {
                    double at = s.Stops[i][0] < 0 ? s.Extent : s.Stops[i][0];
                    Assert.AreEqual(at, st[i].At, 0.5, s.Name + ": stop " + i + " (the Lab writes whole px)");
                    Assert.AreEqual(s.Stops[i][1], st[i].Alpha * 100, 0.051, s.Name + ": stop " + i + " alpha (the Lab writes 0.1 %)");
                }
                var tex = OnTapScrimRule.Texture(st, s.Extent);
                Assert.AreEqual(64, tex.Length);
                Assert.AreEqual(0, tex[0], s.Name + ": clear at the top");
                for (int i = 1; i < 64; i++) Assert.GreaterOrEqual(tex[i], tex[i - 1] - 1e-12, s.Name + ": the ramp only rises");
                Assert.AreEqual(System.Math.Min(0.97, s.Alpha + 0.12), st[st.Count - 1].Alpha, 1e-12, s.Name + ": the foot");
            }
        }

        [Test]
        public void NoAlphaReachesTheTarget_MaxIsTaken_AndNamedNotMet()
        {
            var white = Enumerable.Repeat(new[] { 255, 255, 255 }, 10).ToList();
            var a = OnTapScrimRule.Alpha(white, new[] { 250, 250, 250 }, new[] { new double[] { 255, 255, 255, 1 } });
            Assert.AreEqual((0.9, false), (a.Alpha, a.Met), "white words over a white scrim: Max, not met");
            var dark = OnTapScrimRule.Alpha(Enumerable.Repeat(new[] { 10, 10, 10 }, 10).ToList(), new[] { 0, 0, 0 }, new[] { new double[] { 255, 255, 255, 1 } });
            Assert.AreEqual((0.2, true), (dark.Alpha, dark.Met), "a dark picture under white words: the least alpha");
            Assert.AreEqual(new[] { 255, 255, 255 }, OnTapScrimRule.Tone(white, "paper"), "a light enough tone is kept");
        }

        // tint at alpha over an opaque sample, in linear light (as the rule's own blend; for the check above)
        private static int[] Over(int[] t, double a, int[] q)
        {
            double Lin(double c) { c /= 255; return c <= 0.04045 ? c / 12.92 : System.Math.Pow((c + 0.055) / 1.055, 2.4); }
            int G(double l) { double c = l <= 0.0031308 ? l * 12.92 : 1.055 * System.Math.Pow(l, 1 / 2.4) - 0.055; return (int)System.Math.Floor(System.Math.Max(0, System.Math.Min(1, c)) * 255 + 0.5); }
            return Enumerable.Range(0, 3).Select(i => G(Lin(q[i]) * (1 - a) + Lin(t[i]) * a)).ToArray();
        }
    }
}
