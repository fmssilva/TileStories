using System.Collections.Generic;
using System.Linq;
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

        // U-TI-ERA: an era tag fits while the Years axis's year lies in the era (from inclusive, to exclusive); y1500 is c. 1500, y1580
        // is the 1580s, quake is 1755
        [TestCase("er_medieval", "y1147", true)]
        [TestCase("er_medieval", "y1500", false)]
        [TestCase("er_manueline", "y1500", true)]
        [TestCase("er_philippine", "y1580", true)]
        [TestCase("er_baroque", "c1700", true)]
        [TestCase("er_baroque", "quake", false)]
        [TestCase("er_pombaline", "quake", true)]
        [TestCase("er_pombaline", "today", true)]
        public void AnEraTag_FitsWhileTheYearsAxisIsInsideTheEra(string era, string stop, bool fits)
        {
            Assert.AreEqual(fits, TimeTagRule.Fits(_time, new TimeTag { axis = "years", era = era }, LabWallTimeFixture.At(Years(stop))));
            Assert.AreEqual(fits, TimeTagRule.Fits(_time, new TimeTag { era = era }, LabWallTimeFixture.At(Years(stop))), "axis \"\" reads as the Years axis");
        }

        [Test]
        public void AnEraTagOfAnEraTheWallLacks_AlwaysFits_LikeAnAxisItLacks()
        {
            Assert.IsTrue(TimeTagRule.Fits(_time, new TimeTag { era = "er_gone" }, LabWallTimeFixture.At(0)));
            var noEras = new TimeRule(LabWallTimeFixture.Definition(), LabWallTimeFixture.NowYear);
            Assert.IsTrue(TimeTagRule.Fits(noEras, new TimeTag { era = "er_baroque" }, LabWallTimeFixture.At(Years("quake"))));
        }

        // TI-06: the empty axis is read as the Years axis in the one place, Fits; an empty tag still always fits
        [Test]
        public void AnEmptyAxis_OnStopsOrDates_IsTheYearsAxis_AndAnEmptyTagAlwaysFits()
        {
            var stop = new TimeTag { stops = new List<string> { "quake" } };
            Assert.IsTrue(TimeTagRule.Fits(_time, stop, LabWallTimeFixture.At(Years("quake"))));
            Assert.IsFalse(TimeTagRule.Fits(_time, stop, LabWallTimeFixture.At(Years("c1700"))), "no longer always fitting");
            var until = new TimeTag { to = "1755" };
            Assert.IsTrue(TimeTagRule.Fits(_time, until, LabWallTimeFixture.At(Years("c1700"))));
            Assert.IsFalse(TimeTagRule.Fits(_time, until, LabWallTimeFixture.At(Years("today"))));
            Assert.IsTrue(TimeTagRule.Fits(_time, new TimeTag(), LabWallTimeFixture.At(Years("today"))), "an empty tag fits");
            Assert.AreEqual("years", TimeTagRule.AxisOf(_time, stop));
            Assert.AreEqual("", TimeTagRule.AxisOf(_time, new TimeTag()));
            Assert.AreEqual("day", TimeTagRule.AxisOf(_time, new TimeTag { axis = "day" }));
        }

        [Test]
        public void AnEraTag_ReadsAsTheErasName_InTheLanguage()
        {
            Assert.AreEqual("Baroque", TimeTagRule.Words(_time, new TimeTag { era = "er_baroque" }, "en"));
            Assert.AreEqual("Barroco", TimeTagRule.Words(_time, new TimeTag { era = "er_baroque" }, "pt"));
            Assert.AreEqual("er_gone", TimeTagRule.Words(_time, new TimeTag { era = "er_gone" }, "en"), "an era the wall lacks shows its key");
            Assert.AreEqual("1700 to 1800", TimeTagRule.Words(_time, new TimeTag { from = "1700", to = "1800" }, "en"), "a Years span with no axis reads");
        }

        // Wall Life's uses (the Lab's On the wall and the palace's): every When has its axis, so TI-06 changes none of them. Each one fits
        // exactly where its tag's years say, at every Years stop, and the same tags with the axis cleared fit the same
        [Test]
        public void TheLabsWallLifeUses_FitAsBefore_AndTheSameTagsWithNoAxisFitTheSame()
        {
            var uses = LabWallFixture.WallUses().Concat(LabWallFixture.PalaceUses()).Where(u => u.when.Any(t => t.axis == "years")).ToList();
            Assert.GreaterOrEqual(uses.Count, 3, "precondition: the carriage, the lanterns and the palace in depth");
            foreach (var use in uses)
                foreach (var tag in use.when.Where(t => t.axis == "years"))
                {
                    var cleared = new TimeTag { stops = tag.stops, from = tag.from, to = tag.to };
                    foreach (var stop in _time.Axis("years").stops)
                    {
                        var at = LabWallTimeFixture.At(Years(stop.id));
                        double year = _time.Year(_time.Axis("years"), Years(stop.id)).Value;
                        Assert.AreEqual(year <= 1755, TimeTagRule.Fits(_time, tag, at), use.id + " at " + stop.id);
                        Assert.AreEqual(TimeTagRule.Fits(_time, tag, at), TimeTagRule.Fits(_time, cleared, at), use.id + " axis cleared at " + stop.id);
                    }
                }
            Assert.IsTrue(uses.All(u => u.when.All(t => t.axis != "")), "none of them relied on the empty axis");
        }
    }
}
