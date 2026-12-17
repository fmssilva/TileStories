// The open hand line (AT-214, HandPenRule.Line): one open stroke across its box, thin into both ends, inside the bounds it reports,
// the same for one seed and the client's ink as given.
using System.Linq;
using NUnit.Framework;
using TileStories.Services;
using UnityEngine;

namespace TileStories.Editor.Tests
{
    [Category("Services")]
    public class HandLineTests
    {
        private static HandSpec Spec(int seed = 7, double amp = 1.3) =>
            new() { Shape = HandShapeKind.Line, W = 300, H = 6, Seed = seed, Lw = 2, Amp = amp, Ink = new Color(1f, 0.97f, 0.93f, 0.8f), Pen = new HandPen() };

        private static float[] Thickness(HandPoly poly)
        {
            int n = poly.Points.Length / 2;
            return Enumerable.Range(0, n).Select(i => Vector2.Distance(poly.Points[i], poly.Points[poly.Points.Length - 1 - i])).ToArray();
        }

        [Test]
        public void TheLine_IsOneOpenStroke_AcrossItsBox()
        {
            var geo = HandShapeRule.Build(Spec());
            Assert.AreEqual(1, geo.Polys.Count, "one stroke, no closed ring, no face");
            var xs = geo.Polys[0].Points.Select(p => p.x).ToArray();
            Assert.AreEqual(0f, xs.Min(), 1.5f, "it starts at the box's left");
            Assert.AreEqual(300f, xs.Max(), 1.5f, "it ends at the box's right");
        }

        [Test]
        public void TheLine_IsThinIntoBothEnds()
        {
            var w = Thickness(HandShapeRule.Build(Spec()).Polys[0]);
            float middle = w.Skip(w.Length / 3).Take(w.Length / 3).Min();
            Assert.Less(w.First(), middle * 0.6f, "thin into the start (the pen's pressure)");
            Assert.Less(w.Last(), middle * 0.6f, "thin into the end");
        }

        [Test]
        public void TheLine_StaysInsideTheBoundsItReports_AndKeepsTheInkItIsGiven()
        {
            var s = Spec();
            var geo = HandShapeRule.Build(s);
            foreach (var p in geo.Polys[0].Points)
            {
                Assert.LessOrEqual(p.y, (float)s.H / 2 + geo.Bottom, "inside the reported foot");
                Assert.GreaterOrEqual(p.y, (float)s.H / 2 - geo.Top, "inside the reported top");
            }
            Assert.AreEqual(s.Ink, geo.Polys[0].Fill, "the client's ink, no swap");
        }

        [Test]
        public void TheLine_IsTheSameForOneSeed_AndWobblesOnlyWithAnAmplitude()
        {
            var a = HandShapeRule.Build(Spec(3)).Polys[0].Points;
            CollectionAssert.AreEqual(a, HandShapeRule.Build(Spec(3)).Polys[0].Points, "one seed, one line");
            CollectionAssert.AreNotEqual(a, HandShapeRule.Build(Spec(4)).Polys[0].Points, "another seed, another hand");
            int n = a.Length / 2;
            var flat = HandShapeRule.Build(Spec(3, 0)).Polys[0].Points;
            float centre = (flat[n / 2].y + flat[flat.Length - 1 - n / 2].y) / 2;
            Assert.AreEqual(3f, centre, 1e-3f, "no amplitude: a straight centre line at mid-height");
        }
    }
}
