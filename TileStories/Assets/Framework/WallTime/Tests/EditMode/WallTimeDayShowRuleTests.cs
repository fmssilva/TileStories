using System.Linq;
using NUnit.Framework;
using TileStories.WallTime;
using TileStories.Data;

namespace TileStories.Editor.Tests
{
    // A day in 1700: the Day axis along a show's clock (DayShowRule). Ports tests/test14t.js [day] (its stills clause reads the
    // show moment's data: Stories') and the pure kernel of the browser check tests/test15b.js [day] (the show's own day as data).
    [Category("WallTime")]
    public class WallTimeDayShowRuleTests
    {
        // Lab test14t [day] A day in 1700: dawn at its start, the morning by noon (42 %), dusk (74 %), night at its end; between, a
        // glide; Quick ends at dusk; Calm holds a stop
        [Test]
        public void TheRulesDay_DawnMorningDuskNight_QuickEndsAtDusk_CalmHolds()
        {
            Assert.AreEqual(0, DayShowRule.PositionAt(90, 0));
            Assert.AreEqual(1, DayShowRule.PositionAt(90, 37.8));
            Assert.AreEqual(2, DayShowRule.PositionAt(90, 66.6));
            Assert.AreEqual(3, DayShowRule.PositionAt(90, 90));
            double glide = DayShowRule.PositionAt(90, 20);
            Assert.That(glide, Is.GreaterThan(0).And.LessThan(1));
            Assert.AreEqual(2, DayShowRule.PositionAt(45, 45, length: TimeFixedRules.LengthQuick));
            Assert.AreEqual(1, DayShowRule.PositionAt(90, 50, still: true));
        }

        // Lab test15b [day] (its pure kernel): A day in 1700's day is data: its shares (dawn 0, morning 42, dusk 74, night 92 %;
        // Quick 0, 50, 96, no night) give the rule's day, the same numbers
        [Test]
        public void TheShowsOwnDay_GivesTheRulesDay()
        {
            var dayAxis = LabWallTimeFixture.Rule().Axis(LabWallTimeFixture.DayId);
            var knots = DayShowRule.Knots(LabWallTimeFixture.DayIn1700(), dayAxis, "classic");
            var quick = DayShowRule.Knots(LabWallTimeFixture.DayIn1700(), dayAxis, TimeFixedRules.LengthQuick);
            CollectionAssert.AreEqual(DayShowRule.DefaultKnots.Select(k => (k.Share, k.V)), knots.Select(k => (k.Share, k.V)));
            CollectionAssert.AreEqual(DayShowRule.QuickKnots.Select(k => (k.Share, k.V)), quick.Select(k => (k.Share, k.V)));
            var shares = new[] { 0, 30, 42, 60, 74, 92, 100 };
            CollectionAssert.AreEqual(shares.Select(t => DayShowRule.PositionAt(100, t)), shares.Select(t => DayShowRule.PositionAt(100, t, knots)));
        }
    }
}
