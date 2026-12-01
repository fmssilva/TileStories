using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;

namespace TileStories.WallTime
{
    // A highlight's span on its axis: its first and last positions (Lab hlSpanV's return {v0, v1})
    public readonly struct HighlightSpan
    {
        public readonly double V0;
        public readonly double V1;

        public HighlightSpan(double v0, double v1)
        {
            V0 = v0;
            V1 = v1;
        }
    }

    // A zoom position as two of its stops and a blend (Lab zoomAt's return {a, b, k, i, n})
    public readonly struct ZoomBlend
    {
        public readonly string A;
        public readonly string B;
        public readonly double K;
        public readonly int I;
        public readonly int N;

        public ZoomBlend(string a, string b, double k, int i, int n)
        {
            A = a;
            B = b;
            K = k;
            I = i;
            N = n;
        }
    }

    // A clock's hands, degrees clockwise from 12 (Lab clockHands's return {h, m})
    public readonly struct ClockHands
    {
        public readonly double HourDegrees;
        public readonly double MinuteDegrees;

        public ClockHands(double hourDegrees, double minuteDegrees)
        {
            HourDegrees = hourDegrees;
            MinuteDegrees = minuteDegrees;
        }
    }

    // The highlights (call 184 c): an axis's events, their place on it, and their zoom rulers; the zoom's hours (Unity PROPOSED
    // TimeRule.ZoomHour). Lab origin: src/world/time-plan.js axisHighlights, hlOf, hlSpanV, zoomAt, zoomStop, zoomHour, clockHands.
    public sealed partial class TimeRule
    {
        private static readonly IReadOnlyList<TimeHighlight> NoHighlights = new List<TimeHighlight>();

        // An axis's highlights (Lab axisHighlights)
        public static IReadOnlyList<TimeHighlight> Highlights(TimeAxisDefinition axis) =>
            axis?.highlights == null ? NoHighlights : (IReadOnlyList<TimeHighlight>)axis.highlights;

        // A highlight by its id on any axis; the last one wins when two share an id, as the Lab's loop does (Lab hlOf)
        public TimeHighlight Highlight(string id)
        {
            TimeHighlight found = null;
            foreach (var axis in Axes)
                foreach (var h in Highlights(axis))
                    if (h.id == id) found = h;
            return found;
        }

        // A highlight's span: its first date and its last ("to", else "from") (time.schema.json span [from, to])
        public static string SpanFrom(TimeHighlight h) => h?.span != null && h.span.Count > 0 ? h.span[0] ?? "" : "";
        public static string SpanTo(TimeHighlight h)
        {
            string to = h?.span != null && h.span.Count > 1 ? h.span[1] : "";
            return string.IsNullOrEmpty(to) ? SpanFrom(h) : to;
        }

        // A highlight's span on its axis: {v0, v1}; a single year gives one position (Lab hlSpanV)
        public HighlightSpan HighlightSpanOn(TimeAxisDefinition axis, TimeHighlight h)
        {
            var f = Date(SpanFrom(h));
            var t = Date(SpanTo(h));
            return new HighlightSpan(f != null ? VOf(axis, f.Value.Lo) : 0, t != null ? VOf(axis, t.Value.Hi) : 0);
        }

        // The zoom's position as two of its stops and a blend (Lab zoomAt). An empty zoom throws, as the Lab's does
        public static ZoomBlend ZoomAt(TimeHighlight h, double v)
        {
            var stops = h.zoom.stops;
            int n = stops.Count - 1;
            double x = TimeMath.Clamp(TimeMath.OrZero(v), 0, n);
            int i = Math.Min(Math.Max(0, n - 1), (int)Math.Floor(x));
            if (n < 1) return new ZoomBlend(stops[0].id, stops[0].id, 0, 0, 0);
            return new ZoomBlend(stops[i].id, stops[i + 1].id, TimeMath.Round3(x - i), (int)TimeMath.RoundHalfUp(x), n);
        }

        // A zoom stop by its id, null when none (Lab zoomStop)
        public static TimeZoomStop ZoomStop(TimeHighlight h, string id) => h.zoom.stops.FirstOrDefault(s => s.id == id);

        // The zoom's hour at v, between two of its stops' hours by the blend (the clock face's hour); null when the stop at or
        // before v has no hour (Lab zoomHour)
        public static double? ZoomHour(TimeHighlight h, double v)
        {
            var za = ZoomAt(h, v);
            var a = ZoomStop(h, za.A);
            var b = ZoomStop(h, za.B);
            if (a == null || !a.has_h) return null;
            return b != null && b.has_h ? TimeMath.Round3(a.h + (b.h - a.h) * za.K) : a.h;
        }

        // A clock's hands at an hour (Lab clockHands)
        public static ClockHands HandsAt(double hour)
        {
            double x = ((hour % 24) + 24) % 24;
            return new ClockHands(TimeMath.RoundHalfUp((x % 12) / 12 * 3600) / 10, TimeMath.RoundHalfUp((x % 1) * 3600) / 10);
        }
    }
}
