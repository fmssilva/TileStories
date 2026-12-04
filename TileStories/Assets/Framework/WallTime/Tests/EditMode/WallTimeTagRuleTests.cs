using System.Collections.Generic;
using NUnit.Framework;
using TileStories.WallTime;
using TileStories.Data;

namespace TileStories.Editor.Tests
{
    // When: tags on content read against the wall's time (TimeTagRule). Ports tests/test14f.js [when], tests/test14n.js [zoom] (the
    // zoom tag) and [when] (its pure clauses; the wall budget's clauses are Wall Life's), and the pure kernel of the browser check
    // tests/test15a.js [zoom] (a use tagged to a zoom hour beside its years).
    [Category("WallTime")]
    public class WallTimeTagRuleTests
    {
        private TimeRule _time;

        [SetUp]
        public void Build() => _time = LabWallTimeFixture.Rule();

        private int Years(string id) => _time.StopIndex(LabWallTimeFixture.YearsId, id);
        private int Day(string id) => _time.StopIndex(LabWallTimeFixture.DayId, id);

        // Lab test14f [when] the palace in depth (until 1755): fits at c. 1700 and at 1755, not at 1758 or today
        [Test]
        public void UntilATag_FitsUpToItsYear()
        {
            var when = LabWallTimeFixture.PalaceInDepthWhen();
            Assert.IsTrue(TimeTagRule.Fits(_time, when, LabWallTimeFixture.At(Years("c1700"))));
            Assert.IsTrue(TimeTagRule.Fits(_time, when, LabWallTimeFixture.At(Years("quake"))));
            Assert.IsFalse(TimeTagRule.Fits(_time, when, LabWallTimeFixture.At(Years("rebuild"))));
            Assert.IsFalse(TimeTagRule.Fits(_time, when, LabWallTimeFixture.At(Years("today"))));
        }

        // Lab test14f [when] a stops tag fits only at its stops (the quake), and no tag always fits
        [Test]
        public void StopsTag_FitsOnlyAtItsStops_NoTagAlwaysFits()
        {
            var quake = new TimeTag { axis = "years", stops = new List<string> { "quake" } };
            Assert.IsTrue(TimeTagRule.Fits(_time, quake, LabWallTimeFixture.At(Years("quake"))));
            Assert.IsFalse(TimeTagRule.Fits(_time, quake, LabWallTimeFixture.At(Years("c1700"))));
            Assert.IsTrue(TimeTagRule.Fits(_time, (TimeTag)null, LabWallTimeFixture.At(0)));
            Assert.IsTrue(TimeTagRule.Fits(_time, new List<TimeTag>(), LabWallTimeFixture.At(0)));
        }

        // Lab test14n [zoom] a zoom tag fits only while its zoom is open at one of its stops (closed no, 09:30 yes, 09:40 no)
        [Test]
        public void ZoomTag_FitsOnlyWhileItsZoomIsOpenAtItsStop()
        {
            var morning = new TimeTag { zoom = "hl_quake", stops = new List<string> { "z_morning" } };
            Assert.IsFalse(TimeTagRule.Fits(_time, morning, LabWallTimeFixture.At(Years("quake"))));
            Assert.IsTrue(TimeTagRule.Fits(_time, morning, LabWallTimeFixture.At(Years("quake"), 1, new ZoomPosition("hl_quake", 0))));
            Assert.IsFalse(TimeTagRule.Fits(_time, morning, LabWallTimeFixture.At(Years("quake"), 1, new ZoomPosition("hl_quake", 1))));
        }

        // Lab test14n [when] the lanterns (until 1755, at dusk or night): wait at home, play at 1700's night, wait at today's night;
        // the carriage until 1755 (the clauses on the wall's budget, effectAlone, are Wall Life's)
        [Test]
        public void ListOfTags_FitsWhenEveryOneFits()
        {
            var lanterns = LabWallTimeFixture.LanternsWhen();
            int home = TimeRule.Home(_time.Axis(LabWallTimeFixture.YearsId));
            Assert.IsFalse(TimeTagRule.Fits(_time, lanterns, LabWallTimeFixture.At(home, Day("morning"))));
            Assert.IsTrue(TimeTagRule.Fits(_time, lanterns, LabWallTimeFixture.At(home, Day("night"))));
            Assert.IsFalse(TimeTagRule.Fits(_time, lanterns, LabWallTimeFixture.At(Years("today"), Day("night"))));
            Assert.IsFalse(TimeTagRule.FitsHome(_time, lanterns));
            var carriage = LabWallTimeFixture.CarriageWhen();
            Assert.IsTrue(TimeTagRule.Fits(_time, carriage, LabWallTimeFixture.At(home, Day("morning"))));
            Assert.IsFalse(TimeTagRule.Fits(_time, carriage, LabWallTimeFixture.At(Years("today"), Day("morning"))));
        }

        // Lab test15a [zoom] (its pure kernel): a use tagged to Noon of the quake's zoom (its years kept beside it) fits only while
        // the zoom shows Noon
        [Test]
        public void ZoomHourTag_BesideItsYears_FitsOnlyAtThatHour()
        {
            var when = new List<TimeTag>
            {
                new TimeTag { axis = "years", to = "1755" },
                new TimeTag { zoom = "hl_quake", stops = new List<string> { "z_fire" } }
            };
            var state = new TimeState(_time, LabWallTimeFixture.Clock);
            Assert.IsFalse(TimeTagRule.Fits(_time, when, state));
            int noon = _time.Highlight("hl_quake").zoom.stops.FindIndex(z => z.id == "z_fire");
            Assert.GreaterOrEqual(noon, 0, "precondition: the zoom has its Noon");
            state.SetZoom("hl_quake", noon, TimeMover.Visitor);
            Assert.IsTrue(TimeTagRule.Fits(_time, when, state));
        }
    }
}
