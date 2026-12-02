using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.WallTime;

namespace TileStories.Editor.Tests
{
    // The time control's arithmetic on the Lab wall's Years axis (LabWallTimeFixture): equal steps between the ticks, the axis moving
    // evenly between two, and the words of a tick and of the value line (world/time-control.js tcVOf, tcFracOf, tcStopWord)
    [Category("WallTime")]
    public class TimeControlRuleTests
    {
        private static TimeRule Rule() => new TimeRule(LabWallTimeFixture.Definition(), LabWallTimeFixture.NowYear);

        [Test]
        public void Ticks_AreTheVisibleStops_InEqualSteps_TheAxisMovingEvenlyBetweenTwo()
        {
            var axis = Rule().Axis(TimeRule.YearsAxisId);
            var ticks = TimeControlRule.TickIndices(axis, new[] { "y1147", "c1700", "quake", "today" });
            CollectionAssert.AreEqual(new[] { 0, 3, 4, 6 }, ticks);
            Assert.AreEqual(0, TimeControlRule.ValueOf(ticks, 0), 1e-9);
            Assert.AreEqual(3, TimeControlRule.ValueOf(ticks, 1.0 / 3), 1e-9, "the second tick a third of the way");
            Assert.AreEqual(1.5, TimeControlRule.ValueOf(ticks, 1.0 / 6), 1e-9, "halfway between two ticks is halfway on the axis");
            Assert.AreEqual(6, TimeControlRule.ValueOf(ticks, 1.4), 1e-9, "past the end clamps");
            Assert.AreEqual(0.5, TimeControlRule.ShareOf(ticks, 3.5), 1e-9);
            foreach (double share in new[] { 0.0, 0.1, 0.5, 0.77, 1.0 })
                Assert.AreEqual(share, TimeControlRule.ShareOf(ticks, TimeControlRule.ValueOf(ticks, share)), 1e-9, "share and value invert");
            Assert.AreEqual(0, TimeControlRule.ShareOf(new[] { 2 }, 2), "one tick: nothing to slide");
        }

        [Test]
        public void Words_TheDateUnderATick_TheDateAndNameOnTheValueLine_TodayByItsName()
        {
            var rule = Rule();
            var axis = rule.Axis(TimeRule.YearsAxisId);
            var quake = TimeRule.Stop(axis, "quake");
            var today = TimeRule.Stop(axis, "today");
            Assert.AreEqual("1755", TimeControlRule.TickWord(rule, quake, "en"));
            Assert.AreEqual("1755 · The earthquake", TimeControlRule.ValueWord(rule, quake, "en"));
            Assert.AreEqual("1755 · O terramoto", TimeControlRule.ValueWord(rule, quake, "pt"));
            Assert.AreEqual("Today", TimeControlRule.TickWord(rule, today, "en"));
            Assert.AreEqual("Hoje", TimeControlRule.ValueWord(rule, today, "pt"));
            Assert.AreEqual("The earthquake", TimeControlRule.Cell(quake.name, "fr"), "a missing language falls to the first written");
            Assert.AreEqual("", TimeControlRule.TickWord(rule, null, "en"));
        }

        [Test]
        public void VisibleStops_ForEveryone_AreEveryStopOfTheAxis()
        {
            var axis = Rule().Axis(TimeRule.YearsAxisId);
            Assert.AreEqual(axis.stops.Count, TimeRule.Visible(axis, "", "").Count, "the control shows every stop until M2's audiences");
            Assert.AreEqual(new[] { "y1147", "c1700", "quake", "today" }, TimeRule.Visible(axis, "fun", "").Select(s => s.id).ToArray());
        }
    }
}
