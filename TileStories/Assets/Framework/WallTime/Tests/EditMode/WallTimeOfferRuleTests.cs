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
            int morning = time.StopIndex(TimeRule.DayAxisId, "morning"), dusk = time.StopIndex(TimeRule.DayAxisId, "dusk");
            Assert.AreEqual("dusk", TimeOfferRule.RealHourOffer(time, SunPhaseKind.Dusk, morning, false));
            Assert.AreEqual("night", TimeOfferRule.RealHourOffer(time, SunPhaseKind.Night, morning, false));
            Assert.IsNull(TimeOfferRule.RealHourOffer(time, SunPhaseKind.Day, morning, false));
            Assert.IsNull(TimeOfferRule.RealHourOffer(time, SunPhaseKind.Dawn, morning, false));
            Assert.IsNull(TimeOfferRule.RealHourOffer(time, SunPhaseKind.Dusk, dusk, false));
            Assert.IsNull(TimeOfferRule.RealHourOffer(time, SunPhaseKind.Dusk, morning, true));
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
