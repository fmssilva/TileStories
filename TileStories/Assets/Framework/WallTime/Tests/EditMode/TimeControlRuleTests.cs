using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Services;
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
            var axis = Rule().Axis(LabWallTimeFixture.YearsId);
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
        public void Words_TheDateUnderATick_TheDateAndNameOnTheValueLine_TodayByItsName_ByLanguageAndAudience()
        {
            var rule = Rule();
            var axis = rule.YearsAxis;
            var quake = TimeRule.Stop(axis, "quake");
            var today = TimeRule.Stop(axis, "today");
            Assert.AreEqual("1755", TimeControlRule.TickWord(rule, quake, "en", "expert"));
            Assert.AreEqual("1755 · The earthquake", TimeControlRule.ValueWord(rule, quake, "en", "expert"));
            Assert.AreEqual("1755 · O terramoto", TimeControlRule.ValueWord(rule, quake, "pt", "expert"));
            Assert.AreEqual("1755 · The big shake", TimeControlRule.ValueWord(rule, quake, "en", "fun"), "Fun's own words, its cell of the one name");
            Assert.AreEqual("1755 · The earthquake", TimeControlRule.ValueWord(rule, quake, "en", ""), "no profile yet: Expert's");
            Assert.AreEqual("Today", TimeControlRule.TickWord(rule, today, "en", "expert"));
            Assert.AreEqual("Hoje", TimeControlRule.ValueWord(rule, today, "pt", "fun"), "Fun with no words of its own: the name in its cell");
            Assert.AreEqual("1755 · ", TimeControlRule.ValueWord(rule, quake, "fr", "expert"), "a language the wall lacks shows nothing: no fallback across languages");
            Assert.AreEqual("", TimeControlRule.TickWord(rule, null, "en", "expert"));
        }

        [Test]
        public void TheChip_HidesOnlyUnderAControlThatOverlapsIt()
        {
            var chip = new ScreenRect(12, 680, 130, 36);
            Assert.IsTrue(TimeControlRule.Covered(chip, new[] { new ScreenRect(12, 340, 366, 380) }), "the guide's panel over it");
            Assert.IsFalse(TimeControlRule.Covered(chip, new[] { new ScreenRect(0, 770, 390, 74) }), "the Mini under it: shown");
            Assert.IsFalse(TimeControlRule.Covered(chip, new[] { new ScreenRect(150, 600, 200, 200) }), "a control beside it: shown");
            Assert.IsFalse(TimeControlRule.Covered(chip, new ScreenRect[0]), "no control: shown");
            Assert.IsFalse(TimeControlRule.Covered(chip, null));
        }

        [Test]
        public void VisibleStops_ForEveryone_AreEveryStopOfTheAxis()
        {
            var axis = Rule().Axis(LabWallTimeFixture.YearsId);
            Assert.AreEqual(axis.stops.Count, TimeRule.Visible(axis, "", "").Count, "the control shows every stop until M2's audiences");
            Assert.AreEqual(new[] { "y1147", "c1700", "quake", "today" }, TimeRule.Visible(axis, "fun", "").Select(s => s.id).ToArray());
        }
    }
}
