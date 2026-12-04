using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.WallTime;
using TileStories.Data;

namespace TileStories.Editor.Tests
{
    // The axes' rules (TimeRule): positions, blends, years, the stops a visit sees, the cyclic day, a date's stop, a step's time.
    // Ports tests/test14f.js [at] [visible], tests/test14p.js [day], tests/test14n.js [card] (the event's stop) and [step].
    [Category("WallTime")]
    public class WallTimeRuleTests
    {
        private TimeRule _time;
        private TimeAxisDefinition _years;
        private TimeAxisDefinition _day;

        [SetUp]
        public void Build()
        {
            _time = LabWallTimeFixture.Rule();
            _years = _time.Axis(LabWallTimeFixture.YearsId);
            _day = _time.Axis(LabWallTimeFixture.DayId);
            Assert.IsNotNull(_years, "the fixture has a Years axis");
            Assert.IsNotNull(_day, "the fixture has a Day axis");
        }

        private int Index(string id) => TimeRule.StopIndex(_years, id);

        // Lab test14f [at] the Years axis: 1147, c. 1500, 1580s, c. 1700 (home), 1755, 1758, today, in time order
        [Test]
        public void YearsAxis_StopsInTimeOrder_HomeIsAsPainted()
        {
            CollectionAssert.AreEqual(new[] { "y1147", "y1500", "y1580", "c1700", "quake", "rebuild", "today" }, _years.stops.Select(s => s.id));
            var stopYears = _years.stops.Select(s => _time.StopYear(s).Value).ToList();
            CollectionAssert.IsOrdered(stopYears);
            Assert.AreEqual("c1700", _years.home);
            Assert.AreEqual(Index("c1700"), TimeRule.Home(_years));
        }

        // Lab test14f [at] timeAt: c. 1700 alone at its stop; half way to 1755 a blend of 0.5; clamped at today
        [Test]
        public void At_StopAlone_HalfWayBlend_ClampedAtTheLastStop()
        {
            int home = Index("c1700");
            var alone = TimeRule.At(_years, home);
            Assert.AreEqual(("c1700", 0.0), (alone.A, alone.K));
            var half = TimeRule.At(_years, home + 0.5);
            Assert.AreEqual(("c1700", "quake", 0.5), (half.A, half.B, half.K));
            var past = TimeRule.At(_years, 99);
            Assert.AreEqual(("today", 1.0), (past.B, past.K));
        }

        // Lab test14f [at] timeYear: 1147 at the first stop, 1727.5 half way from c. 1700 to 1755, 1758 at the rebuilding; timeStop
        // the nearest
        [Test]
        public void Year_BetweenTwoStopsYears_AndStopAtIsTheNearest()
        {
            Assert.AreEqual(1147, _time.Year(_years, 0));
            Assert.AreEqual(1727.5, _time.Year(_years, Index("c1700") + 0.5));
            Assert.AreEqual(1758, _time.Year(_years, Index("rebuild")));
            Assert.AreEqual(Index("rebuild"), TimeRule.StopAt(_years, Index("quake") + 0.6));
        }

        // Lab test14f [visible] Fun sees the four stops of importance 1: 1147, c. 1700, the quake, today
        [Test]
        public void Visible_Fun_SeesOnlyImportanceOne()
        {
            var fun = TimeRule.Visible(_years, TimeFixedRules.AudienceFun, "classic").Select(s => s.id);
            CollectionAssert.AreEqual(new[] { "y1147", "c1700", "quake", "today" }, fun);
        }

        // Lab test14f [visible] Expert sees every stop; at a Quick visit importance 1-2 (every stop of this wall: none is 3)
        [Test]
        public void Visible_Expert_SeesEveryStop_QuickUpToImportanceTwo()
        {
            var all = _years.stops.Select(s => s.id).ToList();
            CollectionAssert.AreEqual(all, TimeRule.Visible(_years, TimeFixedRules.AudienceExpert, "classic").Select(s => s.id));
            Assert.IsTrue(_years.stops.All(s => s.imp <= TimeFixedRules.ImportanceQuick), "precondition: no stop of importance 3 on this wall");
            CollectionAssert.AreEqual(all, TimeRule.Visible(_years, TimeFixedRules.AudienceExpert, TimeFixedRules.LengthQuick).Select(s => s.id));
        }

        // Lab test14p [day] the Day axis is cyclic: at 3.5 night blends half into dawn; a tap from night to dawn goes forward (4, not
        // back), from dusk to morning round the clock (5); positions wrap (-0.5 -> 3.5, 4 -> 0); 3.8 is dawn; the years are held
        [Test]
        public void CyclicDay_BlendsNightIntoDawn_TapsGoForward_PositionsWrap()
        {
            Assert.IsTrue(_day.cyclic);
            var a = TimeRule.At(_day, 3.5);
            Assert.AreEqual(("night", "dawn", 0.5), (a.A, a.B, a.K));
            Assert.AreEqual(4, _time.DayForward(3, 0, _day));
            Assert.AreEqual(5, _time.DayForward(2, 1, _day));
            Assert.AreEqual(1, _time.DayForward(1, 1, _day));
            CollectionAssert.AreEqual(new[] { 3.5, 0, 0.25 }, new[] { TimeRule.Wrap(_day, -0.5), TimeRule.Wrap(_day, 4), TimeRule.Wrap(_day, 4.25) });
            Assert.AreEqual(0, TimeRule.StopAt(_day, 3.8));
            Assert.AreEqual(_years.stops.Count - 1, TimeRule.Wrap(_years, 99));
        }

        // Lab test14n [card] an event's stop: c. 1500, the 1580s, 1755, 1758, today; 1875 none (the markers only)
        [Test]
        public void StopOfDate_MatchesTheStopsSpanOrNearest_ElseNone()
        {
            var stops = new[] { "c. 1500", "1580s", "1755", "1758", "1875", "today" }.Select(_time.StopOfDate);
            CollectionAssert.AreEqual(new[] { "y1500", "y1580", "quake", "rebuild", "", "today" }, stops);
        }

        // Lab test14n [step] a step's Go to a time is a stop of the Years axis (stop:y1580 or y1580, or its tour's by its ref: r2
        // c. 1500); an unknown stop or none, nothing
        [Test]
        public void StepTimeOf_ItsOwnStop_ElseItsBlocks_ElseNothing()
        {
            var times = new Dictionary<string, string> { ["r:r2"] = "y1500" };
            Assert.AreEqual("y1580", _time.StepTimeOf("stop:y1580", null, null));
            Assert.AreEqual("y1580", _time.StepTimeOf("y1580", null, null));
            Assert.AreEqual("", _time.StepTimeOf("y9999", null, null));
            Assert.AreEqual("", _time.StepTimeOf(null, null, null));
            Assert.AreEqual("y1500", _time.StepTimeOf(null, "r:r2", times));
            Assert.AreEqual("", _time.StepTimeOf(null, "r:r9", times));
        }
    }
}
