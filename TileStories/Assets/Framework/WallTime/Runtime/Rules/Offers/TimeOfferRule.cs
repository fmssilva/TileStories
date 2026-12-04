using System.Collections.Generic;
using System.Linq;
using TileStories.Data;

namespace TileStories.WallTime
{
    // The time's offers (A4, A5; Unity PROPOSED TimeOfferRule): never automatic, once a visit, at the one pace (the pacing is the
    // caller's, Services' offer pace). Lab origin: src/world/time-plan.js TIME_OFFERS, realHourOffer, dateOfferOf.
    public static class TimeOfferRule
    {
        // The sun's phases the visitor's real hour may offer (dusk or night outside) (Lab TIME_OFFERS.real, by phase: a Day stop
        // carries its phase as data, TimeStop.sun)
        public static readonly IReadOnlyList<SunPhaseKind> RealHourPhases = new[] { SunPhaseKind.Dusk, SunPhaseKind.Night };

        // The visitor's real hour: the Day stop to offer (dusk or night outside, the wall not there already, not offered yet), else
        // null (Lab realHourOffer)
        public static string RealHourOffer(TimeRule time, SunPhaseKind phase, double dayV, bool alreadyOffered)
        {
            var day = time.DayAxis;
            if (alreadyOffered || day == null || !RealHourPhases.Contains(phase)) return null;
            string name = SolarRule.PhaseName(phase);
            var stop = TimeRule.StopsOf(day).FirstOrDefault(s => s.sun == name);
            if (stop == null) return null;
            return TimeRule.StopAt(day, dayV) == TimeRule.StopIndex(day, stop.id) ? null : stop.id;
        }

        // The date's offer (md "MM-DD", the audience): the day the wall marks, else null (Fun never the anniversary: its offer
        // lists only Expert) (Lab dateOfferOf; the offers are WallTimeDefinition.date_offers)
        public static TimeDateOffer DateOfferOf(IReadOnlyList<TimeDateOffer> offers, string md, string audience) =>
            (offers ?? new List<TimeDateOffer>()).FirstOrDefault(x => x.md == md && x.aud != null && x.aud.Contains(audience));
    }
}
