using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;

namespace TileStories.WallTime
{
    // One Day stop's moment in a show along the day: its share of the show's length (%), and a Quick visit's own (null: not
    // reached, a Quick show ends at dusk) (Lab a show moment's day [{stop, at, quick}]). The show is a Stories moment; it passes
    // its day here as these
    public readonly struct DayShowShare
    {
        public readonly string Stop;
        public readonly double? AtPercent;
        public readonly double? QuickPercent;

        public DayShowShare(string stop, double? atPercent, double? quickPercent)
        {
            Stop = stop;
            AtPercent = atPercent;
            QuickPercent = quickPercent;
        }
    }

    // A knot of the show's day: at this share of the show (0-1) the Day axis is at this stop's index (Lab [share, index])
    public readonly struct DayShowKnot
    {
        public readonly double Share;
        public readonly double V;

        public DayShowKnot(double share, double v)
        {
            Share = share;
            V = v;
        }
    }

    // A day in 1700 (J2; Unity PROPOSED DayShowRule): the Day axis along a show's clock: dawn at its start, the morning by noon, dusk,
    // night at its end (a Quick show ends at dusk); the axis glides between them. Lab origin: src/world/time-play-plan.js
    // DAY_SHOW_RULES, dayKnots, dayShowV.
    public static class DayShowRule
    {
        // The rule's day when a show declares none (Lab DAY_SHOW_RULES.knots and .quick)
        public static readonly IReadOnlyList<DayShowKnot> DefaultKnots = new[] { new DayShowKnot(0, 0), new DayShowKnot(0.42, 1), new DayShowKnot(0.74, 2), new DayShowKnot(0.92, 3) };
        public static readonly IReadOnlyList<DayShowKnot> QuickKnots = new[] { new DayShowKnot(0, 0), new DayShowKnot(0.5, 1), new DayShowKnot(0.96, 2) };

        // A show's own day as knots in time order; null when it declares none (the rule's day then) (Lab dayKnots)
        public static List<DayShowKnot> Knots(IReadOnlyList<DayShowShare> day, TimeAxisDefinition dayAxis, string length)
        {
            bool quick = length == TimeFixedRules.LengthQuick;
            var output = new List<DayShowKnot>();
            foreach (var d in day ?? new List<DayShowShare>())
            {
                double? at = quick ? d.QuickPercent : d.AtPercent;
                int i = TimeRule.StopIndex(dayAxis, d.Stop);
                if (at == null || double.IsNaN(at.Value) || double.IsInfinity(at.Value) || i < 0) continue;
                output.Add(new DayShowKnot(TimeMath.RoundHalfUp(TimeMath.Clamp(at.Value, 0, 100)) / 100, i));
            }
            output = output.OrderBy(k => k.Share).ToList();
            return output.Count > 0 ? output : null;
        }

        // The Day axis's position at t seconds of a show of lengthSeconds: linear between the knots (the show's own, else the
        // rule's for the visit length); still (Calm and Reduce Motion): holds each stop (Lab dayShowV)
        public static double PositionAt(double lengthSeconds, double t, IReadOnlyList<DayShowKnot> knots = null, string length = null, bool still = false)
        {
            var k = knots ?? (length == TimeFixedRules.LengthQuick ? QuickKnots : DefaultKnots);
            double x = TimeMath.Clamp(t / Math.Max(0.001, lengthSeconds), 0, 1);
            int i = 0;
            for (int j = 0; j < k.Count; j++)
                if (x >= k[j].Share) i = j;
            if (still || i == k.Count - 1) return k[i].V;
            var a = k[i];
            var b = k[i + 1];
            return TimeMath.Round3(a.V + (b.V - a.V) * (x - a.Share) / (b.Share - a.Share));
        }
    }
}
