using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.WallTime;
using TileStories.Data;

namespace TileStories.Editor.Tests
{
    // The clock crossed a stop (StopCrossRule; TimeEvents.StopCrossed): which stops a move reaches, in the order the clock meets them,
    // and the "first time this visit" a listener keeps for its once.
    [Category("WallTime")]
    public class WallTimeStopCrossTests
    {
        private static TimeRule Rule() => LabWallTimeFixture.Rule();

        private static string[] Crossed(TimeAxisDefinition axis, double was, double now) =>
            StopCrossRule.Crossed(axis, was, now).Select(c => axis.stops[c.Index].id + (c.Direction > 0 ? "+" : "-")).ToArray();

        // On the years: forward crosses each stop it reaches, back crosses them in the order it meets them; a move that starts on a stop
        // never crosses it again; a move inside one gap crosses nothing
        [Test]
        public void Years_ForwardAndBack_EachStopReachedOnce_InTheOrderMet()
        {
            var years = Rule().YearsAxis;   // y1147 y1500 y1580 c1700 quake rebuild today
            CollectionAssert.AreEqual(new[] { "quake+", "rebuild+" }, Crossed(years, 3, 5));
            CollectionAssert.AreEqual(new[] { "quake+" }, Crossed(years, 3.2, 4.7));
            CollectionAssert.AreEqual(new[] { "quake-", "c1700-" }, Crossed(years, 4.6, 3));
            CollectionAssert.AreEqual(new[] { "c1700-" }, Crossed(years, 4, 3), "back from a stop: it is not crossed again");
            CollectionAssert.IsEmpty(Crossed(years, 3.1, 3.9), "inside one gap");
            CollectionAssert.IsEmpty(Crossed(years, 4, 4));
            CollectionAssert.AreEqual(new[] { "y1500+", "y1580+", "c1700+", "quake+", "rebuild+", "today+" }, Crossed(years, 0, 6), "a sweep end to end");
        }

        // On the day (cyclic, four stops): the clock takes the shorter way round, through night into dawn forward and back
        [Test]
        public void TheDay_TakesTheShorterWayRound_ThroughNightIntoDawn()
        {
            var day = Rule().DayAxis;   // dawn morning dusk night
            CollectionAssert.AreEqual(new[] { "dusk+", "night+" }, Crossed(day, 1, 3));
            CollectionAssert.AreEqual(new[] { "dawn+" }, Crossed(day, 3, 0), "night on to dawn: forward round the clock");
            CollectionAssert.AreEqual(new[] { "dawn-", "night-" }, Crossed(day, 0.5, 3), "back from early dawn to night");
            CollectionAssert.AreEqual(new[] { "dawn+", "morning+" }, Crossed(day, 3.5, 1));
        }

        // The events: a move by the visitor across 1755 tells quake once, the first time true; again later: told, First false;
        // a move with no position before (the clock's first) tells nothing
        [Test]
        public void TheEvent_EachCrossing_FirstOnlyTheFirstTime()
        {
            var state = new TimeState(Rule(), LabWallTimeFixture.Clock);
            var events = new TimeEvents(state, () => 0, null);
            var told = new List<StopCrossing>();
            events.StopCrossed += told.Add;
            var years = state.Rule.YearsAxis;
            int quake = TimeRule.StopIndex(years, "quake"), c1700 = TimeRule.StopIndex(years, "c1700");
            state.SetTime(years.id, quake, TimeMover.Visitor);
            state.SetTime(years.id, c1700, TimeMover.Home);
            state.SetTime(years.id, quake, TimeMover.Visitor);
            CollectionAssert.AreEqual(new[] { "quake+ visitor first", "c1700- home first", "quake+ visitor" },
                told.Select(c => c.Stop + (c.Direction > 0 ? "+" : "-") + " " + c.By.ToString().ToLowerInvariant() + (c.First ? " first" : "")).ToArray());
            Assert.IsTrue(told.All(c => c.Axis == years.id));
            events.Detach();
            state.SetTime(years.id, c1700, TimeMover.Home);
            Assert.AreEqual(3, told.Count, "detached: nothing more");
        }
    }
}
