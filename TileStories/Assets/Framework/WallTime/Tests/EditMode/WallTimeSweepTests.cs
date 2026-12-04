using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.WallTime;
using TileStories.Data;

namespace TileStories.Editor.Tests
{
    // The sweep between two stops (TimeRule.Sweep, TimeRule.SweepAt). Ports tests/test14h.js [sweep], one Lab check split by its
    // clauses.
    [Category("WallTime")]
    public class WallTimeSweepTests
    {
        private TimeRule _time;
        private TimeAxisDefinition _years;
        private List<PlaceTimeFacts> _places;
        private int _home;

        [SetUp]
        public void Build()
        {
            _time = LabWallTimeFixture.Rule();
            _years = _time.Axis(LabWallTimeFixture.YearsId);
            _places = LabWallTimeFixture.PlaceFacts();
            _home = TimeRule.StopIndex(_years, "c1700");
        }

        // Lab test14h [sweep] c. 1700 back to 1147: each Built year on its own beat, newest first (1700, 1590, 1520, 1500, 1300),
        // times rising, the axis never turning back, ending at the target; forward the reverse
        [Test]
        public void Back_EachBuiltYearOnItsOwnBeat_NewestFirst_NeverTurningBack()
        {
            var back = _time.Sweep(_years, _home, 0, _places);
            CollectionAssert.AreEqual(new[] { 1700.0, 1590, 1520, 1500, 1300 }, back.Events.Select(e => e.Year));
            CollectionAssert.IsOrdered(back.Events.Select(e => e.T));
            double last = _home;
            // a 0.02 s step, the Lab's sampling of the same curve
            for (double t = 0; t <= back.DurationSeconds; t += 0.02)
            {
                double v = TimeRule.SweepAt(back, t);
                Assert.LessOrEqual(v, last + 1e-9, "the axis turned back at " + t + " s");
                last = v;
            }
            Assert.AreEqual(0, TimeRule.SweepAt(back, back.DurationSeconds + 1));

            var forward = _time.Sweep(_years, 0, _home, _places);
            CollectionAssert.AreEqual(new[] { 1300.0, 1500, 1520, 1590, 1700 }, forward.Events.Select(e => e.Year));
        }

        // Lab test14h [sweep] Calm slower, an era at a time (1300+1500, 1520, 1590+1700)
        [Test]
        public void Calm_IsSlower_AndArrivesAnEraAtATime()
        {
            var forward = _time.Sweep(_years, 0, _home, _places);
            var calm = _time.Sweep(_years, 0, _home, _places, calm: true);
            Assert.Greater(calm.DurationSeconds, forward.DurationSeconds * 1.4);
            CollectionAssert.AreEqual(new[] { "1300+1500", "1520", "1590+1700" }, calm.Events.Select(e => string.Join("+", e.EraYears)));
            Assert.IsTrue(calm.Events.All(e => e.Era));
        }

        // Lab test14h [sweep] Reduce Motion steps: the first knot held until the first beat, then the axis past it
        [Test]
        public void ReduceMotion_Steps()
        {
            var steps = _time.Sweep(_years, _home, 0, _places, reduce: true);
            Assert.IsTrue(steps.Steps);
            Assert.AreEqual(_home, TimeRule.SweepAt(steps, 0.25));
            Assert.Less(TimeRule.SweepAt(steps, 0.36), _home);
        }

        // Lab test14h [sweep] none between (1755 to 1758): one glide of 0.6 s or more; Reduce Motion: a cut
        [Test]
        public void NoYearBetween_OneGlide_ReduceMotionACut()
        {
            int quake = TimeRule.StopIndex(_years, "quake"), rebuild = TimeRule.StopIndex(_years, "rebuild");
            var glide = _time.Sweep(_years, quake, rebuild, _places);
            Assert.AreEqual(0, glide.Events.Count);
            Assert.AreEqual(2, glide.Knots.Count);
            Assert.GreaterOrEqual(glide.DurationSeconds, TimeFixedRules.GlideMinSeconds);
            Assert.AreEqual(0, _time.Sweep(_years, quake, rebuild, _places, reduce: true).DurationSeconds);
        }
    }
}
