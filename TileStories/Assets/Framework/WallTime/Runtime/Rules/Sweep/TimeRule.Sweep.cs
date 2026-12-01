using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;

namespace TileStories.WallTime
{
    // One knot of a sweep: at T seconds the axis is at V (Lab knots [[t, v]])
    public readonly struct SweepKnot
    {
        public readonly double T;
        public readonly double V;

        public SweepKnot(double t, double v)
        {
            T = t;
            V = v;
        }
    }

    // One beat of a sweep: the year (Calm: the era's last year), the places that arrive on it and its second (Lab events
    // [{y, ids, t}], Calm [{y, ids, ys, era, t}])
    public sealed class SweepEvent
    {
        public double Year { get; internal set; }
        public List<string> PlaceIds { get; internal set; }

        // Calm: the years of the era's places, in the sweep's direction; null on a sweep that is not Calm
        public List<double> EraYears { get; internal set; }
        public bool Era { get; internal set; }
        public double T { get; internal set; }
    }

    // A sweep: the runner moves the axis along the knots, linearly between two (Steps: holds each knot, a cut a beat)
    // (Lab timeSweep's return {knots, dur_s, events, steps})
    public sealed class TimeSweep
    {
        public IReadOnlyList<SweepKnot> Knots { get; }
        public double DurationSeconds { get; }
        public IReadOnlyList<SweepEvent> Events { get; }
        public bool Steps { get; }

        public TimeSweep(IReadOnlyList<SweepKnot> knots, double durationSeconds, IReadOnlyList<SweepEvent> events, bool steps)
        {
            Knots = knots;
            DurationSeconds = durationSeconds;
            Events = events;
            Steps = steps;
        }
    }

    // The sweep (call 184 a; Unity PROPOSED TimeRule.Sweep): from one position of an axis to another, the years between them paced
    // so every place's Built year (and Lost year) arrives on its own beat, in time order. Lab origin: src/world/time-plan.js
    // timeSweep, sweepAt.
    public sealed partial class TimeRule
    {
        // The sweep from one position to another. places: the wall's places; calm: an era at a time, slower; reduce (Reduce
        // Motion): steps, each beat a cut. No event between: one glide, 0.6-2 s by the distance (Reduce Motion: a cut)
        public TimeSweep Sweep(TimeAxisDefinition axis, double from, double to, IReadOnlyList<PlaceTimeFacts> places, bool calm = false, bool reduce = false)
        {
            double d = Math.Abs(to - from);
            if (axis == null || d < 0.001) return new TimeSweep(new[] { new SweepKnot(0, to) }, 0, new List<SweepEvent>(), reduce);

            // a dateless axis has null years: JavaScript reads them as 0, so no year falls between and the sweep is one glide
            double ya = TimeMath.NullAsZero(Year(axis, from)), yb = TimeMath.NullAsZero(Year(axis, to));
            double lo = Math.Min(ya, yb), hi = Math.Max(ya, yb);
            bool forward = yb >= ya;

            var byYear = new Dictionary<double, List<string>>();
            foreach (var place in places ?? new List<PlaceTimeFacts>())
            {
                var ys = new List<double>();
                double? built = PlaceTimeRule.FirstBuilt(place);
                if (built != null) ys.Add(built.Value);
                var lost = PlaceTimeRule.Lost(this, place);
                if (lost != null) ys.Add(lost.Value.Year);
                foreach (double y in ys)
                {
                    if (!(y > lo && y <= hi)) continue;
                    if (!byYear.TryGetValue(y, out var ids)) byYear[y] = ids = new List<string>();
                    ids.Add(place.Id);
                }
            }
            var years = forward ? byYear.Keys.OrderBy(y => y) : byYear.Keys.OrderByDescending(y => y);
            var events = years.Select(y => new SweepEvent { Year = y, PlaceIds = byYear[y] }).ToList();
            double pace = calm ? TimeFixedRules.SweepCalmPace : 1;

            // Calm: an era at a time: the places whose years fall between the same two stops arrive together, on one beat (the last
            // year of the era in the sweep's direction)
            if (calm && events.Count > 1)
            {
                int Segment(double y)
                {
                    double v = VOf(axis, y);
                    double f = Math.Floor(v);
                    return (int)(v == f && f > 0 && forward ? f - 1 : f);
                }
                var eras = new List<SweepEvent>();
                int lastSegment = int.MinValue;
                foreach (var e in events)
                {
                    int k = Segment(e.Year);
                    var last = eras.Count > 0 ? eras[eras.Count - 1] : null;
                    if (last != null && lastSegment == k)
                    {
                        last.PlaceIds = last.PlaceIds.Concat(e.PlaceIds).ToList();
                        last.EraYears.Add(e.Year);
                        last.Year = e.Year;
                    }
                    else
                    {
                        eras.Add(new SweepEvent { Year = e.Year, PlaceIds = e.PlaceIds.ToList(), EraYears = new List<double> { e.Year }, Era = true });
                        lastSegment = k;
                    }
                }
                events = eras;
            }

            if (events.Count == 0)
            {
                if (reduce) return new TimeSweep(new[] { new SweepKnot(0, to) }, 0, events, true);
                double glide = TimeMath.Clamp(d * TimeFixedRules.GlideSecondsPerStop, TimeFixedRules.GlideMinSeconds, TimeFixedRules.GlideMaxSeconds) * pace;
                return new TimeSweep(new[] { new SweepKnot(0, from), new SweepKnot(glide, to) }, glide, events, reduce);
            }

            // each event a beat (shorter when many share the longest sweep), the axis just past the event's year at the beat's middle
            double beat = Math.Min((calm ? TimeFixedRules.SweepEraSeconds : TimeFixedRules.SweepBeatSeconds) * pace,
                (TimeFixedRules.SweepMaxSeconds * pace - TimeFixedRules.SweepLeadSeconds - TimeFixedRules.SweepOutSeconds) / events.Count);
            double t = TimeFixedRules.SweepLeadSeconds;
            double eps = 0.02 * (forward ? 1 : -1);
            int n = StopsOf(axis).Count - 1;
            var knots = new List<SweepKnot> { new SweepKnot(0, from) };
            for (int i = 0; i < events.Count; i++)
            {
                double v = TimeMath.Clamp(VOf(axis, events[i].Year) + eps, 0, n);
                events[i].T = TimeMath.Round3(t + beat * (i + 0.5));
                knots.Add(new SweepKnot(events[i].T, TimeMath.Round3(v)));
            }
            double duration = TimeMath.Round3(t + beat * events.Count + TimeFixedRules.SweepOutSeconds);
            knots.Add(new SweepKnot(duration, to));
            return new TimeSweep(knots, duration, events, reduce);
        }

        // The sweep's position at t seconds: linear between two knots; Steps (Reduce Motion): the last knot reached (Lab sweepAt)
        public static double SweepAt(TimeSweep sweep, double t)
        {
            var k = sweep.Knots;
            if (t >= sweep.DurationSeconds) return k[k.Count - 1].V;
            for (int i = k.Count - 1; i >= 0; i--)
            {
                if (t < k[i].T) continue;
                if (sweep.Steps || i == k.Count - 1) return k[i].V;
                var a = k[i];
                var b = k[i + 1];
                return a.V + (b.V - a.V) * (t - a.T) / Math.Max(0.001, b.T - a.T);
            }
            return k[0].V;
        }
    }
}
