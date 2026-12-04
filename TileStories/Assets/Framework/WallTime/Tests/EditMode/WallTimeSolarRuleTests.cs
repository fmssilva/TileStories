using System;
using System.Linq;
using NUnit.Framework;
using TileStories.WallTime;
using TileStories.Data;

namespace TileStories.Editor.Tests
{
    // The sun at the wall's site (SolarRule). Ports tests/test14n.js [sun] and the pure kernel of the browser check
    // tests/test15a.js [lit] (today's sunset and the museum's hours).
    [Category("WallTime")]
    public class WallTimeSolarRuleTests
    {
        private const double Lat = LabWallTimeFixture.SiteLatitude;
        private const double Lon = LabWallTimeFixture.SiteLongitude;

        private static SunPhaseKind PhaseAt(int year, int month, int day, int hour, int minute) =>
            SolarRule.SunPhase(new DateTime(year, month, day, hour, minute, 0, DateTimeKind.Utc), Lat, Lon).Phase;

        // Lab test14n [sun] Lisbon's sun: 28 November 07:20 UTC dawn, noon day, 17:10 dusk, 22:00 night; 21 June 20:50 night, noon
        // day; each phase its Day stop
        [Test]
        public void SunPhase_AtLisbon_DawnDayDuskNight_AndEachPhaseItsDayStop()
        {
            var phases = new[]
            {
                PhaseAt(2026, 11, 28, 7, 20), PhaseAt(2026, 11, 28, 12, 0), PhaseAt(2026, 11, 28, 17, 10), PhaseAt(2026, 11, 28, 22, 0),
                PhaseAt(2026, 6, 21, 20, 50), PhaseAt(2026, 6, 21, 12, 0)
            };
            CollectionAssert.AreEqual(new[] { SunPhaseKind.Dawn, SunPhaseKind.Day, SunPhaseKind.Dusk, SunPhaseKind.Night, SunPhaseKind.Night, SunPhaseKind.Day }, phases);
            var time = LabWallTimeFixture.Rule();
            Assert.AreEqual("morning", time.DayStopOfSun(SunPhaseKind.Day));
            Assert.AreEqual("night", time.DayStopOfSun(SunPhaseKind.Night));
        }

        // The sun finds its Day stop by the stop's phase (time.json's TimeStop.sun), never by the stop's id: renamed stops still answer,
        // a phase no stop holds reads as the Day axis's home, a wall without a Day axis has none
        [Test]
        public void TheSunsDayStop_IsTheStopOfItsPhase_ByData_NotByItsId()
        {
            var definition = LabWallTimeFixture.Definition();
            var day = definition.axes.Single(a => a.kind == TimeAxisKinds.Day);
            day.id = "hours";
            foreach (var s in day.stops) s.id = "h_" + s.id;
            day.home = "h_morning";
            day.stops.Single(s => s.sun == TimeSunPhases.Dawn).sun = "";
            var time = new TimeRule(definition, LabWallTimeFixture.NowYear);
            Assert.AreEqual("h_dusk", time.DayStopOfSun(SunPhaseKind.Dusk));
            Assert.AreEqual("h_night", time.DayStopOfSun(SunPhaseKind.Night));
            Assert.AreEqual("h_morning", time.DayStopOfSun(SunPhaseKind.Dawn), "no stop holds dawn: the home");
            Assert.AreEqual("hours", time.DayId, "the Day axis found by its kind");
            definition.axes.Remove(day);
            Assert.AreEqual("", new TimeRule(definition, LabWallTimeFixture.NowYear).DayStopOfSun(SunPhaseKind.Dusk));
        }

        // Lab test15a [lit] (its pure kernel): Lisbon's sunset on 30 November (the almanac 17:17) and on 21 June (21:05, summer
        // time) within 4 minutes; the museum open from 10:00 until 18:00
        [Test]
        public void Sunset_WithinFourMinutesOfTheAlmanac_AndTheVenuesHours()
        {
            var november = new DateTime(2026, 11, 30, 12, 0, 0, DateTimeKind.Utc);
            var june = new DateTime(2026, 6, 21, 12, 0, 0, DateTimeKind.Utc);
            Assert.AreEqual(0, SolarRule.SummerTimeHours(november));
            Assert.AreEqual(1, SolarRule.SummerTimeHours(june));
            int nov = SolarRule.SunsetMinute(november, Lat, Lon, SolarRule.SummerTimeHours(november)).Value;
            int jun = SolarRule.SunsetMinute(june, Lat, Lon, SolarRule.SummerTimeHours(june)).Value;
            // the Lab's 4 minutes: a NOAA-style formula against the almanac's table
            Assert.AreEqual(17 * 60 + 17, nov, 4, SolarRule.Hhmm(nov));
            Assert.AreEqual(21 * 60 + 5, jun, 4, SolarRule.Hhmm(jun));
            var hours = new VenueHours { open = "10:00", close = "18:00" };
            CollectionAssert.AreEqual(new[] { false, true, true, false }, new[] { 599, 600, 1079, 1080 }.Select(m => SolarRule.VenueOpen(m, hours)));
        }
    }
}
