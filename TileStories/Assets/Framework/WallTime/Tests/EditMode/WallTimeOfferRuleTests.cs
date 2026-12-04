using System.Linq;
using NUnit.Framework;
using TileStories.WallTime;
using TileStories.Data;

namespace TileStories.Editor.Tests
{
    // The time's offers (TimeOfferRule). Ports tests/test14n.js [offers]; Due is the Lab's tdOfferDue at a site (Lisbon).
    [Category("WallTime")]
    public class WallTimeOfferRuleTests
    {
        // Lab test14n [offers] the real hour offers dusk and night (never day or dawn, never the stop the wall is at, once)
        [Test]
        public void RealHour_OffersDuskOrNight_OnceAndNeverTheStopTheWallIsAt()
        {
            var time = LabWallTimeFixture.Rule();
            int morning = time.StopIndex(LabWallTimeFixture.DayId, "morning"), dusk = time.StopIndex(LabWallTimeFixture.DayId, "dusk");
            Assert.AreEqual("dusk", TimeOfferRule.RealHourOffer(time, SunPhaseKind.Dusk, morning, false));
            Assert.AreEqual("night", TimeOfferRule.RealHourOffer(time, SunPhaseKind.Night, morning, false));
            Assert.IsNull(TimeOfferRule.RealHourOffer(time, SunPhaseKind.Day, morning, false));
            Assert.IsNull(TimeOfferRule.RealHourOffer(time, SunPhaseKind.Dawn, morning, false));
            Assert.IsNull(TimeOfferRule.RealHourOffer(time, SunPhaseKind.Dusk, dusk, false));
            Assert.IsNull(TimeOfferRule.RealHourOffer(time, SunPhaseKind.Dusk, morning, true));
        }

        // The real hour offers the stop whose phase is dusk, whatever its id; a day with no dusk stop offers nothing at dusk
        [Test]
        public void RealHour_OffersTheStopOfThePhase_ByData()
        {
            var definition = LabWallTimeFixture.Definition();
            var day = definition.axes.Single(a => a.kind == TimeAxisKinds.Day);
            day.stops.Single(s => s.id == "dusk").id = "evening";
            var time = new TimeRule(definition, LabWallTimeFixture.NowYear);
            Assert.AreEqual("evening", TimeOfferRule.RealHourOffer(time, SunPhaseKind.Dusk, 1, false));
            day.stops.Single(s => s.id == "evening").sun = "";
            Assert.IsNull(TimeOfferRule.RealHourOffer(new TimeRule(definition, LabWallTimeFixture.NowYear), SunPhaseKind.Dusk, 0, false),
                "no stop is dusk: nothing to offer (never the home in its place)");
        }

        // Lab test14n [offers] 1 November offers the quake to Expert, never to Fun, only that day
        [Test]
        public void TheMarkedDate_OffersItsStopToItsAudience_OnlyThatDay()
        {
            var offers = LabWallTimeFixture.Definition().date_offers;
            Assert.AreEqual("quake", TimeOfferRule.DateOfferOf(offers, "11-01", TimeFixedRules.AudienceExpert)?.stop);
            Assert.IsNull(TimeOfferRule.DateOfferOf(offers, "11-01", TimeFixedRules.AudienceFun));
            Assert.IsNull(TimeOfferRule.DateOfferOf(offers, "11-02", TimeFixedRules.AudienceExpert));
        }

        private static readonly SolarSite Lisbon = new SolarSite(38.7249, -9.1505, 0);

        // The first minute of a phase on a day at Lisbon, from an hour (the Lab clock's pick, tdNow)
        private static System.DateTime FirstOf(SunPhaseKind phase, int year, int month, int day, int fromHour)
        {
            var t = new System.DateTime(year, month, day, fromHour, 0, 0, System.DateTimeKind.Utc);
            for (int m = 0; m < 20 * 60; m += 5, t = t.AddMinutes(5))
                if (SolarRule.SunPhase(t, Lisbon.Latitude, Lisbon.Longitude).Phase == phase) return t.AddMinutes(10);
            Assert.Fail("precondition: Lisbon has a " + phase + " after " + fromHour + ":00");
            return t;
        }

        // Lab tdOfferDue: the wall's marked date first (to its audience, even at noon), then the real hour; each once a visit
        [Test]
        public void Due_TheMarkedDateFirst_ThenTheRealHourAtTheSite_EachOnce()
        {
            var time = LabWallTimeFixture.Rule();
            var morning = LabWallTimeFixture.At(3, time.StopIndex(LabWallTimeFixture.DayId, "morning"));
            var none = new string[0];
            var noon = new System.DateTime(2026, 11, 1, 12, 0, 0, System.DateTimeKind.Utc);
            var date = TimeOfferRule.Due(time, morning, noon, Lisbon, TimeFixedRules.AudienceExpert, none);
            Assert.IsNotNull(date, "1 November: an offer");
            Assert.AreEqual((TimeOfferKind.Date, "quake", "tm_offer_1nov"), (date.Value.Kind, date.Value.Stop, date.Value.Line), "1 November: Expert is offered the quake");
            Assert.IsNull(TimeOfferRule.Due(time, morning, noon, Lisbon, TimeFixedRules.AudienceExpert, new[] { nameof(TimeOfferKind.Date) }),
                "offered already: at noon the real hour offers nothing (day)");
            Assert.IsNull(TimeOfferRule.Due(time, morning, noon, Lisbon, TimeFixedRules.AudienceFun, none), "never to Fun");

            var dusk = FirstOf(SunPhaseKind.Dusk, 2026, 11, 2, 15);
            var hour = TimeOfferRule.Due(time, morning, dusk, Lisbon, TimeFixedRules.AudienceFun, none);
            Assert.IsNotNull(hour, "dusk outside: an offer");
            Assert.AreEqual((TimeOfferKind.Hour, "dusk", TimeOfferRule.LineDusk), (hour.Value.Kind, hour.Value.Stop, hour.Value.Line), "dusk outside: the Dusk stop");
            var night = TimeOfferRule.Due(time, morning, FirstOf(SunPhaseKind.Night, 2026, 11, 2, 15), Lisbon, TimeFixedRules.AudienceFun, none);
            Assert.AreEqual(("night", TimeOfferRule.LineNight), (night?.Stop, night?.Line), "night outside: the Night stop, its own line");
            Assert.IsNull(TimeOfferRule.Due(time, morning, dusk, Lisbon, TimeFixedRules.AudienceFun, new[] { nameof(TimeOfferKind.Hour) }), "once a visit");
            Assert.IsNull(TimeOfferRule.Due(time, LabWallTimeFixture.At(3, time.StopIndex(LabWallTimeFixture.DayId, "dusk")), dusk, Lisbon,
                TimeFixedRules.AudienceFun, none), "the wall at dusk already");
            Assert.IsNull(TimeOfferRule.Due(time, morning, dusk, null, TimeFixedRules.AudienceFun, none), "no site: no sun, no hour offer");
        }

        // The date is the site's own day; a Day axis whose real hour is Off offers no hour (the date still comes)
        [Test]
        public void Due_ReadsTheSitesOwnDay_AndARealHourOffOffersNoHour()
        {
            var time = LabWallTimeFixture.Rule();
            var morning = LabWallTimeFixture.At(3, time.StopIndex(LabWallTimeFixture.DayId, "morning"));
            var lateOct31 = new System.DateTime(2026, 10, 31, 23, 30, 0, System.DateTimeKind.Utc);
            Assert.AreNotEqual("quake", TimeOfferRule.Due(time, morning, lateOct31, Lisbon, TimeFixedRules.AudienceExpert, new string[0])?.Stop,
                "Lisbon (UTC+0 in winter): still 31 October");
            var anHourEast = new SolarSite(Lisbon.Latitude, Lisbon.Longitude, 1);
            Assert.AreEqual("quake", TimeOfferRule.Due(time, morning, lateOct31, anHourEast, TimeFixedRules.AudienceExpert, new string[0])?.Stop,
                "a site an hour ahead: already 1 November there");

            var definition = LabWallTimeFixture.Definition();
            definition.axes.Single(a => a.kind == TimeAxisKinds.Day).real_hour = TimeAxisKinds.RealHourOff;
            var off = new TimeRule(definition, LabWallTimeFixture.NowYear);
            Assert.IsNull(TimeOfferRule.Due(off, morning, FirstOf(SunPhaseKind.Dusk, 2026, 11, 2, 15), Lisbon, TimeFixedRules.AudienceFun, new string[0]),
                "Offer it at the real hour: Off");
            Assert.AreEqual(TimeOfferKind.Date, TimeOfferRule.Due(off, morning, new System.DateTime(2026, 11, 1, 12, 0, 0, System.DateTimeKind.Utc), Lisbon,
                TimeFixedRules.AudienceExpert, new string[0])?.Kind, "the marked date still comes");
        }
    }
}
