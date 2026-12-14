using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Media;
using TileStories.WallTime;

namespace TileStories.Editor.Tests
{
    // PeriodBarRule (MD-75, 103, 147, 155, 327, 448): the points are the Years stops a record of the set fits, by rank; a moment has a
    // second line; the period read as a reading of the wall's time per tag shape; the four states; a tap on the same period = all time.
    [Category("Media")]
    public class PeriodBarRuleTests
    {
        [Test]
        public void Points_AreTheYearsStopsARecordFits_InAxisOrder_ByRank()
        {
            var time = GalleryFixtures.Time();
            CollectionAssert.AreEqual(new[] { "s1700", "s1755" },
                PeriodBarRule.Points(GalleryFixtures.Set(), time, TimeFixedRules.AudienceExpert, "").Select(s => s.id).ToArray(),
                "1900 and today fit no record");
            CollectionAssert.AreEqual(new[] { "s1755" },
                PeriodBarRule.Points(GalleryFixtures.Set(), time, TimeFixedRules.AudienceFun, "").Select(s => s.id).ToArray(),
                "Fun sees only the stops of importance 1: the 1700 stop (imp 3) is out");
            Assert.IsEmpty(PeriodBarRule.Points(null, time, "", ""));
            Assert.IsEmpty(PeriodBarRule.Points(GalleryFixtures.Set(), null, "", ""));
        }

        [Test]
        public void HasInner_IsAStopInsideAHighlightWithZoomStops()
        {
            var time = GalleryFixtures.Time();
            var stops = time.YearsAxis.stops;
            Assert.IsTrue(PeriodBarRule.HasInner(stops[1], time), "1755: the quake has a zoom ruler");
            Assert.IsFalse(PeriodBarRule.HasInner(stops[0], time), "1700: a one-level point");
            Assert.IsFalse(PeriodBarRule.HasInner(null, time));
            time.YearsAxis.highlights[0].zoom.stops.Clear();
            Assert.IsFalse(PeriodBarRule.HasInner(stops[1], time), "a highlight with no zoom stops opens no second line");
        }

        [Test]
        public void Reading_PerTagShape()
        {
            var time = GalleryFixtures.Time();
            var stop = PeriodBarRule.Reading(GalleryFixtures.Stop("s1900"), time);
            Assert.AreEqual((2d, true), (stop.ValueOf("years"), stop.Zoom == null), "a stop = the axis at its index");
            var noAxis = PeriodBarRule.Reading(new TimeTag { stops = { "s1900" } }, time);
            Assert.AreEqual(2d, noAxis.ValueOf("years"), "axis \"\" = the Years axis");
            var moment = PeriodBarRule.Reading(GalleryFixtures.Moment(GalleryFixtures.Z1000), time);
            Assert.AreEqual((GalleryFixtures.Quake, 1d), (moment.Zoom.Value.HighlightId, moment.Zoom.Value.V), "a moment = the zoom open at its stop");
            Assert.AreEqual(1d, moment.ValueOf("years"), "and the Years axis at the highlight's start");
            Assert.IsNull(PeriodBarRule.Reading(null, time));
            Assert.IsNull(PeriodBarRule.Reading(GalleryFixtures.Stop("s_gone"), time), "an unknown stop");
            Assert.IsNull(PeriodBarRule.Reading(GalleryFixtures.Moment("z_gone"), time), "an unknown zoom stop");
            Assert.IsNull(PeriodBarRule.Reading(PeriodBarRule.Moment("h_gone", "z"), time), "an unknown moment");
            Assert.IsNull(PeriodBarRule.Reading(new TimeTag { axis = "years", from = "1700", to = "1760" }, time), "a span (an era) waits for the port");
        }

        [Test]
        public void State_TheWallsPeriodIsGold_TheChosenTheAccent_BothIsBoth()
        {
            Assert.AreEqual(PeriodState.Normal, PeriodBarRule.State("a", "b", "c"));
            Assert.AreEqual(PeriodState.Selected, PeriodBarRule.State("c", "b", "c"));
            Assert.AreEqual(PeriodState.Wall, PeriodBarRule.State("b", "b", "c"));
            Assert.AreEqual(PeriodState.WallSelected, PeriodBarRule.State("b", "b", "b"));
            Assert.AreEqual(PeriodState.Normal, PeriodBarRule.State("", "", ""), "nothing chosen and no wall period: no state");
        }

        [Test]
        public void Tap_ChoosesAPeriod_TheSamePeriodAgainIsAllTime_TheKindAndOrderStay()
        {
            var f = new GalleryFilter { Kind = "video", Order = GalleryFilterRule.Newest };
            var chosen = PeriodBarRule.Tap(f, GalleryFixtures.Stop("s1755"));
            Assert.AreEqual(("video", GalleryFilterRule.Newest, "s1755"), (chosen.Kind, chosen.Order, chosen.Period.stops[0]));
            Assert.IsNull(PeriodBarRule.Tap(chosen, GalleryFixtures.Stop("s1755")).Period, "again = all time");
            Assert.AreEqual("s1900", PeriodBarRule.Tap(chosen, GalleryFixtures.Stop("s1900")).Period.stops[0], "another one replaces it");
            Assert.AreEqual(GalleryFixtures.Quake, PeriodBarRule.Tap(chosen, GalleryFixtures.Moment("z0940")).Period.zoom, "a moment is another period");
            Assert.AreEqual("", PeriodBarRule.Tap(null, GalleryFixtures.Stop("s1755")).Kind, "no filter yet: a fresh one");
        }

        // U-MD4b: the When block's era keys = the wall's eras a record of the set fits, in the wall's order (never the set's)
        [Test]
        public void Eras_AreTheWallsErasARecordFits_InTheWallsOrder()
        {
            var time = GalleryFixtures.Time();
            var set = new MediaSet("poi:p", new List<MediaRecord>
            {
                new MediaRecord { id = "a", when = { new TimeTag { stops = { "s1755" } } } },
                new MediaRecord { id = "b", when = { new TimeTag { stops = { "s1700" } } } },
            });
            CollectionAssert.AreEqual(new[] { GalleryFixtures.Before, GalleryFixtures.After }, PeriodBarRule.Eras(set, time).Select(e => e.key).ToArray(),
                "1700 is before the quake, 1755 from it: the wall's order");
            CollectionAssert.AreEqual(new[] { GalleryFixtures.After },
                PeriodBarRule.Eras(new MediaSet("poi:p", new List<MediaRecord> { set.Items[0] }), time).Select(e => e.key).ToArray(), "only an era a record fits");
            Assert.IsEmpty(PeriodBarRule.Eras(new MediaSet("poi:p", new List<MediaRecord> { new MediaRecord { id = "c" } }), time), "an undated record fits no era");
            Assert.IsEmpty(PeriodBarRule.Eras(set, null));
        }
    }
}
