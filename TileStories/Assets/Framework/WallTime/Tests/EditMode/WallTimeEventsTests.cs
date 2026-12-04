using System.Collections.Generic;
using NUnit.Framework;
using TileStories.WallTime;

namespace TileStories.Editor.Tests
{
    // The study's `time` lines (TimeEvents): change once the clock rests 0.8 s (never the Editor's moves), travel as a zoom opens and
    // travel_end with its time as it closes.
    [Category("WallTime")]
    public class WallTimeEventsTests
    {
        private double _now;
        private readonly List<string> _lines = new List<string>();

        private (TimeState State, TimeEvents Events) Make()
        {
            _now = 0;
            _lines.Clear();
            var state = new TimeState(LabWallTimeFixture.Rule(), LabWallTimeFixture.Clock);
            var events = new TimeEvents(state, () => _now, (f, e, w, ms) => _lines.Add(f + " " + e + " " + w + (ms.HasValue ? " " + ms.Value : "")));
            return (state, events);
        }

        [Test]
        public void Change_WrittenOnceTheClockRests_TheLastPosition_ByWhom_NeverTheEditors()
        {
            var (state, events) = Make();
            var years = state.Rule.YearsAxis;
            state.SetTime(years.id, TimeRule.StopIndex(years, "rebuild"), TimeMover.Visitor);
            _now = 0.5;
            events.Tick();
            CollectionAssert.IsEmpty(_lines, "still moving: nothing yet");
            state.SetTime(years.id, TimeRule.StopIndex(years, "quake"), TimeMover.Visitor);
            _now = 1.2;
            events.Tick();
            CollectionAssert.IsEmpty(_lines, "the last move 0.7 s ago");
            _now = 1.31;
            events.Tick();
            events.Tick();
            CollectionAssert.AreEqual(new[] { "time change years=1755 (visitor)" }, _lines, "one line, the resting position");
            state.SetTime(state.Rule.DayId, 2, TimeMover.Offer);
            _now = 3;
            events.Tick();
            Assert.AreEqual("time change day=dusk (offer)", _lines[1], "another axis: its stop");
            state.SetTime(years.id, 0, TimeMover.Editor);
            _now = 9;
            events.Tick();
            Assert.AreEqual(2, _lines.Count, "the Editor's move is the author's, never the study's");
        }

        [Test]
        public void Travel_AsTheZoomOpens_TravelEndWithItsTime_AsItCloses()
        {
            var (state, events) = Make();
            _now = 10;
            state.SetZoom("hl_quake", 0, TimeMover.Visitor);
            state.SetZoom("hl_quake", 2, TimeMover.Visitor);
            _now = 12.5;
            state.SetZoom(null, 0, TimeMover.Visitor);
            CollectionAssert.AreEqual(new[] { "time travel hl_quake", "time travel_end hl_quake 2500" }, _lines, "a move inside the zoom is not a new travel");
            state.SetZoom("hl_quake", 0, TimeMover.Editor);
            state.SetZoom(null, 0, TimeMover.Editor);
            Assert.AreEqual(2, _lines.Count, "the Editor's play button is not a visitor's travel");
        }
    }
}
