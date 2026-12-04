using System.Linq;
using NUnit.Framework;
using TileStories.WallTime;
using TileStories.Data;

namespace TileStories.Editor.Tests
{
    // The time's offers (TimeOfferRule). Ports tests/test14n.js [offers].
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
    }
}
