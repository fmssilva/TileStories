using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;

namespace TileStories.WallTime
{
    // What an offer of the time offers: the wall's marked date or the real hour (Lab tdOfferDue's kind)
    public enum TimeOfferKind
    {
        Date,
        Hour
    }

    // The offer due now (Lab tdOfferDue's return {kind, stop, line}): its kind, the stop it offers (a Years stop for a date, a Day stop
    // for the hour) and the guide's line key
    public readonly struct TimeOffer
    {
        public readonly TimeOfferKind Kind;
        public readonly string Stop;
        public readonly string Line;

        public TimeOffer(TimeOfferKind kind, string stop, string line)
        {
            Kind = kind;
            Stop = stop;
            Line = line;
        }
    }

    // The time's offers: the real hour, the marked date and the offer due now.
    // A4, A5 (Unity PROPOSED TimeOfferRule): never automatic, once a visit, at the one pace (the pacing is the caller's, Services' offer
    // pace). Lab origin: src/world/time-plan.js TIME_OFFERS, realHourOffer, dateOfferOf; src/world/time-day.js
    // tdOfferDue.
    public static class TimeOfferRule
    {
        // The sun's phases the visitor's real hour may offer (dusk or night outside) (Lab TIME_OFFERS.real, by phase: a Day stop
        // carries its phase as data, TimeStop.sun)
        public static readonly IReadOnlyList<SunPhaseKind> RealHourPhases = new[] { SunPhaseKind.Dusk, SunPhaseKind.Night };

        // The guide's lines of the real hour's offer (the word table)
        public const string LineDusk = "tm_offer_dusk", LineNight = "tm_offer_night";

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

        // The offer due now, null when none (Lab tdOfferDue): the wall's marked date first (its day at the site, the audience's), then
        // the visitor's real hour (the sun at the site; not on a Day axis whose real hour is off, nor without a site). said: the kinds
        // already offered this visit (TimeOfferKind's names)
        public static TimeOffer? Due(TimeRule time, ITimeReading at, DateTime utc, SolarSite? site, string audience, IReadOnlyCollection<string> said)
        {
            said ??= Array.Empty<string>();
            var local = site == null ? utc : utc.AddHours(site.Value.LocalOffsetAt(utc));
            string md = local.ToString("MM-dd", System.Globalization.CultureInfo.InvariantCulture);
            var date = DateOfferOf(time.Definition.date_offers, md, audience);
            if (date != null && !said.Contains(nameof(TimeOfferKind.Date))) return new TimeOffer(TimeOfferKind.Date, date.stop, date.line);

            var day = time.DayAxis;
            if (day == null || day.real_hour == TimeAxisKinds.RealHourOff || site == null) return null;
            var phase = SolarRule.SunPhase(utc, site.Value.Latitude, site.Value.Longitude).Phase;
            string stop = RealHourOffer(time, phase, at?.ValueOf(day.id) ?? 0, said.Contains(nameof(TimeOfferKind.Hour)));
            if (stop == null) return null;
            return new TimeOffer(TimeOfferKind.Hour, stop, TimeRule.Stop(day, stop)?.sun == TimeSunPhases.Night ? LineNight : LineDusk);
        }
    }
}
