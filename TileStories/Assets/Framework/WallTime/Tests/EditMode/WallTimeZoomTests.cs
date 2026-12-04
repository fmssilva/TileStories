using System;
using System.Linq;
using NUnit.Framework;
using TileStories.WallTime;
using TileStories.Data;

namespace TileStories.Editor.Tests
{
    // The highlights and their zoom rulers (TimeRule's zoom part, TimeState.SetZoom, TimeValidator's zoom lines). Ports
    // tests/test14h.js [zoom] (its Fun-ticks clause repeats test14f [visible]: owned there) and tests/test14n.js [zoom] (the hours
    // and the clock's hands).
    [Category("WallTime")]
    public class WallTimeZoomTests
    {
        private TimeRule _time;
        private TimeAxisDefinition _years;
        private TimeHighlight _quake;

        [SetUp]
        public void Build()
        {
            _time = LabWallTimeFixture.Rule();
            _years = _time.Axis(LabWallTimeFixture.YearsId);
            _quake = TimeRule.Highlights(_years).FirstOrDefault();
            Assert.IsNotNull(_quake, "the fixture's Years axis has its highlight");
        }

        // Lab test14h [zoom] the quake's highlight sits on the quake's stop; its zoom's five stops each a still
        [Test]
        public void QuakeHighlight_SitsOnTheQuakeStop_EachZoomStopAStill()
        {
            Assert.AreEqual("hl_quake", _quake.id);
            var span = _time.HighlightSpanOn(_years, _quake);
            int quake = TimeRule.StopIndex(_years, "quake");
            Assert.AreEqual((double)quake, span.V0);
            Assert.AreEqual((double)quake, span.V1);
            CollectionAssert.AreEqual(new[] { "before", "cracks", "river", "ash", "ash" }, _quake.zoom.stops.Select(z => z.still));
        }

        // Lab test14h [zoom] setZoom refuses no by; at 1.5 the zoom blends the shock into the wave
        [Test]
        public void SetZoom_RefusesNoMover_AndBlendsBetweenTwoStops()
        {
            var state = new TimeState(_time, LabWallTimeFixture.Clock);
            Assert.Throws<ArgumentException>(() => state.SetZoom(_quake.id, 1, default));
            Assert.IsTrue(state.SetZoom(_quake.id, 1.5, TimeMover.Visitor));
            var za = TimeRule.ZoomAt(_quake, state.Zoom.Value.V);
            Assert.AreEqual(("z_shock", "z_wave"), (za.A, za.B));
        }

        // Lab test14h [zoom] a zoom of one stop is a problem; the real wall's zoom is clean
        [Test]
        public void ZoomOfOneStop_IsAProblem()
        {
            Assert.IsFalse(TimeValidator.Problems(_time, LabWallTimeFixture.Languages).Any(p => p.Contains("zoom")));
            _quake.zoom.stops.RemoveRange(1, _quake.zoom.stops.Count - 1);
            Assert.AreEqual(1, TimeValidator.Problems(_time, LabWallTimeFixture.Languages).Count(p => p.Contains("zoom")));
        }

        // Lab test14n [zoom] the zoom's hours: 09:30, 09:40, 10:20, noon and 09:00 the next day; half way from 09:30 to 09:40 is
        // 09:35; the clock's hands at 09:40: the hour hand at 290 degrees, the minute hand at 240
        [Test]
        public void ZoomHours_BlendBetweenStops_AndTheClocksHands()
        {
            CollectionAssert.AreEqual(new[] { 9.5, 9.667, 10.333, 12, 33 }, _quake.zoom.stops.Select(z => z.h));
            // the Lab's own tolerance: the stops' hours are written to three decimals (9.667 for 09:40)
            Assert.AreEqual(9.583, TimeRule.ZoomHour(_quake, 0.5).Value, 0.002);
            Assert.AreEqual(9.667, TimeRule.ZoomHour(_quake, 1));
            var hands = TimeRule.HandsAt(9 + 40.0 / 60);
            Assert.AreEqual(290, hands.HourDegrees);
            // the Lab's 0.2 degrees: the hands are rounded to tenths of a degree
            Assert.AreEqual(240, hands.MinuteDegrees, 0.2);
        }
    }
}
