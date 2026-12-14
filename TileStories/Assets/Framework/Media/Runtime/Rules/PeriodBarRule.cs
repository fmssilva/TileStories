using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.WallTime;

namespace TileStories.Media
{
    // The gallery's period bar as rules (MD-75, 103, 147, 155, 327, 348, 448), pure. A period is the Time domain's own: a stop of the
    // Years axis or a moment (a highlight's zoom stop), written as a TimeTag; never a Media date type. An era (a span of years, the wall's
    // terms) is a period too (MD-349).
    //   - Points: the Years axis's visible stops (by rank: audience, length) that at least one record of the set fits.
    //   - Eras: the wall's eras (EraRule.Eras, in the wall's order) that at least one record of the set fits (GalleryFilterRule.Fits).
    //   - HasInner / MomentOf: the stop lies inside a highlight that has zoom stops (a moment with a second line): that highlight.
    //   - Reading: the period as a reading of the wall's time for TimeTagRule.Fits:
    //       stop {axis, stops:[id]}   = a TimePoint with that axis at the stop's index;
    //       moment {zoom, stops:[id]} = a TimePoint with the zoom open at that zoom stop, and the Years axis at the highlight's start, so a
    //                                   record of that year (a stop or a span) fits its moment too; a zoom-tagged record fits only its own;
    //       any other shape (or one Time cannot find) = null.
    //   - State: the point's four states (MD-155): the wall's period is gold, the chosen one the accent.
    //   - Tap: the filter after a tap; the same period again = all time.
    public enum PeriodState { Normal, Selected, Wall, WallSelected }

    public static class PeriodBarRule
    {
        public static List<TimeStop> Points(MediaSet set, TimeRule time, string audience, string length)
        {
            var axis = time?.YearsAxis;
            if (axis == null) return new List<TimeStop>();
            return TimeRule.Visible(axis, audience, length).Where(s => (set?.Items ?? new List<MediaRecord>()).Any(r =>
                r != null && GalleryFilterRule.Fits(r, Stop(axis.id, s.id), time))).ToList();
        }

        public static List<TermEntry> Eras(MediaSet set, TimeRule time)
        {
            if (time == null) return new List<TermEntry>();
            var items = set?.Items ?? new List<MediaRecord>();
            return EraRule.Eras(time.Eras).Where(e => e != null && items.Any(r => r != null && GalleryFilterRule.Fits(r, Era(e.key), time))).ToList();
        }

        // The period tag of a Years stop
        public static TimeTag Stop(string axisId, string stopId) => new TimeTag { axis = axisId, stops = new List<string> { stopId } };

        // The period tag of an era (its key)
        public static TimeTag Era(string eraKey) => new TimeTag { era = eraKey ?? "" };

        // The period tag of a moment: a highlight and one of its zoom stops
        public static TimeTag Moment(string highlightId, string zoomStopId) => new TimeTag { zoom = highlightId, stops = new List<string> { zoomStopId } };

        public static bool HasInner(TimeStop stop, TimeRule time) => MomentOf(stop, time) != null;

        // The moment a point opens (the first highlight with zoom stops whose span holds it; null = none): its second line
        public static TimeHighlight MomentOf(TimeStop stop, TimeRule time)
        {
            var axis = time?.YearsAxis;
            int i = axis == null || stop == null ? -1 : TimeRule.StopIndex(axis, stop.id);
            if (i < 0) return null;
            return TimeRule.Highlights(axis).FirstOrDefault(h => (h.zoom?.stops?.Count ?? 0) > 0 && Within(time.HighlightSpanOn(axis, h), i));
        }

        private static bool Within(HighlightSpan s, double v) => v >= System.Math.Min(s.V0, s.V1) - 1e-6 && v <= System.Math.Max(s.V0, s.V1) + 1e-6;

        public static ITimeReading Reading(TimeTag period, TimeRule time)
        {
            if (period == null || time == null || (period.stops?.Count ?? 0) == 0) return null;
            if (!string.IsNullOrEmpty(period.zoom))
            {
                var h = time.Highlight(period.zoom);
                int z = h?.zoom?.stops == null ? -1 : h.zoom.stops.FindIndex(s => s.id == period.stops[0]);
                var owner = h == null ? null : time.Axes.FirstOrDefault(a => a != null && TimeRule.Highlights(a).Contains(h));
                if (z < 0 || owner == null) return null;
                return new TimePoint(new Dictionary<string, double> { [owner.id] = time.HighlightSpanOn(owner, h).V0 }, new ZoomPosition(period.zoom, z));
            }
            string axisId = string.IsNullOrEmpty(period.axis) ? time.YearsId : period.axis;
            int at = TimeRule.StopIndex(time.Axis(axisId), period.stops[0]);
            return at < 0 ? null : new TimePoint(new Dictionary<string, double> { [axisId] = at });
        }

        public static PeriodState State(string stopId, string wallStopId, string chosenStopId)
        {
            bool wall = !string.IsNullOrEmpty(stopId) && stopId == wallStopId;
            bool chosen = !string.IsNullOrEmpty(stopId) && stopId == chosenStopId;
            return wall ? (chosen ? PeriodState.WallSelected : PeriodState.Wall) : chosen ? PeriodState.Selected : PeriodState.Normal;
        }

        // The filter after a tap on `period`: the same kind and order; the period tapped again = all time
        public static GalleryFilter Tap(GalleryFilter filter, TimeTag period)
        {
            filter ??= new GalleryFilter();
            return new GalleryFilter { Kind = filter.Kind, Order = filter.Order, Period = Same(filter.Period, period) ? null : period };
        }

        private static bool Same(TimeTag a, TimeTag b) =>
            a != null && b != null && a.axis == b.axis && a.zoom == b.zoom && a.era == b.era && (a.stops?.FirstOrDefault() ?? "") == (b.stops?.FirstOrDefault() ?? "");
    }
}
