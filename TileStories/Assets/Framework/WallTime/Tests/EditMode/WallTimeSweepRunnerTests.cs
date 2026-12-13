using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.WallTime;

namespace TileStories.Editor.Tests
{
    // The wall's one sweep (TimeSweepRunner): ticks, beats, arrival, Calm, Reduce Motion, Stop.
    // On the Lab wall's clock, with a clock of the test's own: each tick moves the clock along
    // TimeRule.Sweep's knots, each beat tells its places once and in order, the sweep arrives exactly and says so once; Calm paces the eras
    // slower, Reduce Motion holds each beat (a cut); Stop and a new Run end it where it is.
    [Category("WallTime")]
    public class WallTimeSweepRunnerTests
    {
        private TimeState _state;
        private TimeSweepRunner _runner;
        private double _now;
        private (bool Calm, bool Reduce) _motion;
        private readonly List<SweepEvent> _beats = new List<SweepEvent>();
        private int _home, _y1147;

        [SetUp]
        public void Build()
        {
            _state = new TimeState(LabWallTimeFixture.Rule(), LabWallTimeFixture.Clock);
            _now = 100;
            _motion = (false, false);
            _beats.Clear();
            _runner = new TimeSweepRunner(_state, () => _now, LabWallTimeFixture.PlaceFacts, () => _motion);
            _runner.Beat += _beats.Add;
            _home = TimeRule.Home(_state.Rule.YearsAxis);
            _y1147 = TimeRule.StopIndex(_state.Rule.YearsAxis, "y1147");
        }

        private double Years => _state.ValueOf(LabWallTimeFixture.YearsId);

        // Tick every 20 ms until the sweep ends (at most `seconds`)
        private int TickThrough(double seconds)
        {
            int ticks = 0;
            for (double t = 0; t <= seconds && _runner.Running; t += 0.02, ticks++)
            {
                _now += 0.02;
                _runner.Tick();
            }
            return ticks;
        }

        [Test]
        public void ARun_MovesTheClockAlongTheKnots_TellsEachBeatOnceInOrder_AndArrivesExactly()
        {
            int done = 0;
            _runner.Run(LabWallTimeFixture.YearsId, _y1147, TimeMover.Visitor, () => done++);
            var sweep = _runner.Sweep;
            Assert.AreEqual(new[] { 1700.0, 1590, 1520, 1500, 1300 }, sweep.Events.Select(e => e.Year).ToArray(), "precondition: the Lab wall's five beats");
            Assert.AreEqual(_home, Years, 1e-9, "a run starts where the wall is: nothing moves before the first tick");

            _now += 1.0;
            _runner.Tick();
            Assert.AreEqual(TimeMath3(TimeRule.SweepAt(sweep, 1.0)), Years, 1e-9, "a tick puts the clock on the sweep at its second");
            Assert.AreEqual(TimeMover.Visitor, _state.By, "the run's mover moves it");
            CollectionAssert.AreEqual(sweep.Events.Where(e => e.T <= 1.0).Select(e => e.Year), _beats.Select(b => b.Year), "each beat reached so far, once");

            // - one late frame past the end (a slow phone): the clock lands exactly on the target, never on the last knot it passed
            _now += sweep.DurationSeconds;
            _runner.Tick();
            Assert.IsFalse(_runner.Running);
            Assert.AreEqual(_y1147, Years, 1e-9, "it arrives exactly on the target");
            CollectionAssert.AreEqual(sweep.Events.Select(e => e.Year), _beats.Select(b => b.Year), "every beat told once, in the sweep's order");
            CollectionAssert.AreEqual(sweep.Events.Select(e => e.PlaceIds), _beats.Select(b => b.PlaceIds), "with its places");
            Assert.AreEqual(1, done, "and says so once");
        }

        [Test]
        public void Calm_PacesTheErasSlower_ReduceMotion_HoldsEachBeat()
        {
            _runner.Run(LabWallTimeFixture.YearsId, _y1147, TimeMover.Visitor);
            double plain = _runner.Sweep.DurationSeconds;
            _motion = (true, false);
            _runner.Run(LabWallTimeFixture.YearsId, _y1147, TimeMover.Visitor);
            Assert.IsTrue(_runner.Sweep.Events.All(e => e.Era), "Calm: an era a beat");
            Assert.AreEqual(_state.Rule.Sweep(_state.Rule.YearsAxis, _home, _y1147, LabWallTimeFixture.PlaceFacts(), calm: true).DurationSeconds,
                _runner.Sweep.DurationSeconds, 1e-9, "the profile's Calm reaches the rule");
            Assert.Greater(_runner.Sweep.DurationSeconds, plain * 0.99, "never quicker than the plain sweep");

            _motion = (false, true);
            _runner.Run(LabWallTimeFixture.YearsId, _y1147, TimeMover.Visitor);
            var steps = _runner.Sweep;
            Assert.IsTrue(steps.Steps, "Reduce Motion: steps");
            var knots = steps.Knots.Select(k => k.V).ToList();
            for (int i = 0; i < 40 && _runner.Running; i++)
            {
                _now += 0.05;
                _runner.Tick();
                Assert.IsTrue(knots.Any(v => System.Math.Abs(v - Years) < 1e-9), "a held beat: the clock is always on a knot (" + Years + ")");
            }
        }

        [Test]
        public void StopAndANewRun_EndTheSweepWhereItIs_ItsDoneNeverCalled()
        {
            int done = 0;
            _runner.Run(LabWallTimeFixture.YearsId, _y1147, TimeMover.Visitor, () => done++);
            _now += 0.5;
            _runner.Tick();
            double at = Years;
            _runner.Stop();
            TickThrough(5);
            Assert.AreEqual(at, Years, 1e-9, "stopped: the clock stays where the sweep left it (a drag takes over)");
            Assert.AreEqual(0, done);

            _runner.Run(LabWallTimeFixture.YearsId, _y1147, TimeMover.Visitor, () => done++);
            _runner.Run(LabWallTimeFixture.YearsId, _home, TimeMover.Home, () => done += 10);
            TickThrough(10);
            Assert.AreEqual(_home, Years, 1e-9, "the last run wins");
            Assert.AreEqual(10, done, "only its done is called");

            _runner.Run(LabWallTimeFixture.YearsId, _home, TimeMover.Home, () => done += 100);
            Assert.IsFalse(_runner.Running, "no distance: there at once");
            Assert.AreEqual(110, done);
        }

        // The Lab's three-decimal rounding of a sweep's position
        private static double TimeMath3(double v) => System.Math.Round(v * 1000, System.MidpointRounding.AwayFromZero) / 1000;

        // A beat with no one listening (the wall's runner has none): the sweep passes it and arrives. As painted from the quake home
        // over a place lost in 1755 (the LivingRoom painting) once froze the Editor: the beat index moved inside `Beat?.Invoke(...)`
        [Test]
        public void ABeatWithNoListener_IsPassed_TheSweepArrives()
        {
            var quiet = new TimeSweepRunner(_state, () => _now, () => new[] { new PlaceTimeFacts("painting", new[] { 1500 }, 1755, "gone", -1, 0) }, () => _motion);
            int quake = TimeRule.StopIndex(_state.Rule.YearsAxis, "quake");
            _state.SetTime(LabWallTimeFixture.YearsId, quake, TimeMover.Visitor);
            int done = 0;
            quiet.Run(LabWallTimeFixture.YearsId, _home, TimeMover.Home, () => done++);
            Assert.AreEqual(new[] { 1755.0 }, quiet.Sweep.Events.Select(e => e.Year).ToArray(), "precondition: one beat, its Lost year");
            for (int i = 0; i < 500 && quiet.Running; i++)
            {
                _now += 0.02;
                quiet.Tick();
            }
            Assert.IsFalse(quiet.Running, "it arrives");
            Assert.AreEqual(_home, Years, 1e-9);
            Assert.AreEqual(1, done);
        }
    }
}
