using System.Collections.Generic;
using System.Linq;
using TileStories.Data;

namespace TileStories.WallTime
{
    // The time's offers (A4, A5; Unity PROPOSED TimeOfferRule): never automatic, once a visit, at the one pace (the pacing is the
    // caller's, Services' offer pace). Lab origin: src/world/time-plan.js TIME_OFFERS, realHourOffer, dateOfferOf.
    public static class TimeOfferRule
    {
        // The Day stops the visitor's real hour may offer (dusk or night outside) (Lab TIME_OFFERS.real)
        public static readonly IReadOnlyList<string> RealHourStops = new[] { "dusk", "night" };

        // The visitor's real hour: the Day stop to offer (dusk or night outside, the wall not there already, not offered yet), else
        // null (Lab realHourOffer)
        public static string RealHourOffer(TimeRule time, SunPhaseKind phase, double dayV, bool alreadyOffered)
        {
            string stop = SolarRule.DayStopOfPhase(phase);
            if (alreadyOffered || !RealHourStops.Contains(stop)) return null;
            return TimeRule.StopAt(time.Axis(TimeRule.DayAxisId), dayV) == time.StopIndex(TimeRule.DayAxisId, stop) ? null : stop;
        }

        // The date's offer (md "MM-DD", the audience): the day the wall marks, else null (Fun never the anniversary: its offer
        // lists only Expert) (Lab dateOfferOf; the offers are WallTimeDefinition.date_offers)
        public static TimeDateOffer DateOfferOf(IReadOnlyList<TimeDateOffer> offers, string md, string audience) =>
            (offers ?? new List<TimeDateOffer>()).FirstOrDefault(x => x.md == md && x.aud != null && x.aud.Contains(audience));
    }
}
