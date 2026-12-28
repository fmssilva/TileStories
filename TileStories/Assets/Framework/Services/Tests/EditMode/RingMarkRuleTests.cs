// The ring mark's arcs: five ring lines, from the top, clockwise.
using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("Services")]
    public class RingMarkRuleTests
    {
        [TestCase("solid", 1)]
        [TestCase("dash_long", 10)]
        [TestCase("dash_medium", 15)]
        [TestCase("dash_short", 22)]
        [TestCase("dotted", 37)]
        public void EachLine_DrawsTheMarkersMarksPerTurn_FromTheTop(string line, int marks)
        {
            var arcs = RingMarkRule.Arcs(line).ToList();
            Assert.AreEqual(marks, arcs.Count);
            Assert.AreEqual(-90f, arcs[0].from, 1e-4f);
            Assert.IsTrue(arcs.All(a => a.to >= a.from && a.to - a.from <= 360f / marks + 1e-3f), line + ": every mark inside its own step");
        }

        [Test]
        public void TheSolidLine_IsOneWholeTurn_TheDotsHaveNoLength()
        {
            var solid = RingMarkRule.Arcs(RingMarkRule.Solid).Single();
            Assert.AreEqual(360f, solid.to - solid.from, 1e-4f);
            Assert.IsTrue(RingMarkRule.Arcs(RingMarkRule.Dotted).All(a => a.to == a.from));
            Assert.IsTrue(RingMarkRule.Dots(RingMarkRule.Dotted));
            Assert.IsFalse(RingMarkRule.Dots(RingMarkRule.DashShort));
        }

        [Test]
        public void AnUnknownLine_IsSolid()
        {
            Assert.AreEqual(RingMarkRule.Solid, RingMarkRule.Known("wavy"));
            Assert.AreEqual(RingMarkRule.Solid, RingMarkRule.Known(null));
        }

        [Test]
        public void TheRadius_KeepsTheWholeStrokeInsideTheReach()
        {
            Assert.AreEqual(56f * 0.9f / 2f - 1.5f, RingMarkRule.Radius(56f, 3f, 0.9f), 1e-4f);
            Assert.AreEqual(0f, RingMarkRule.Radius(2f, 10f, 0.9f));
        }
    }
}
