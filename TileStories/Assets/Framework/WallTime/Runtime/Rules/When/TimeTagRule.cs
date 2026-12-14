using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;

namespace TileStories.WallTime
{
    // An open zoom: the highlight's id and the position over its stops (Lab G.time.zoom {id, v})
    public readonly struct ZoomPosition : IEquatable<ZoomPosition>
    {
        public readonly string HighlightId;
        public readonly double V;

        public ZoomPosition(string highlightId, double v)
        {
            HighlightId = highlightId;
            V = v;
        }

        public bool Equals(ZoomPosition other) => HighlightId == other.HighlightId && V.Equals(other.V);
        public override bool Equals(object obj) => obj is ZoomPosition other && Equals(other);
        public override int GetHashCode() => (HighlightId ?? "").GetHashCode() ^ V.GetHashCode();
    }

    // A reading of the wall's time: each axis's position and the open zoom (TimeState, or a fixed point such as the wall at home)
    public interface ITimeReading
    {
        // The axis's position; 0 for an axis the reading does not hold (the Lab's undefined read as +v || 0)
        double ValueOf(string axisId);

        // The open zoom, null when none
        ZoomPosition? Zoom { get; }
    }

    // A fixed reading: given positions and a zoom (the wall at home; a test's {years: 3})
    public sealed class TimePoint : ITimeReading
    {
        private readonly Dictionary<string, double> _values;

        public ZoomPosition? Zoom { get; }

        public TimePoint(IDictionary<string, double> values, ZoomPosition? zoom = null)
        {
            _values = values == null ? new Dictionary<string, double>() : new Dictionary<string, double>(values);
            Zoom = zoom;
        }

        public double ValueOf(string axisId) => axisId != null && _values.TryGetValue(axisId, out double v) ? v : 0;
    }

    // When: a list of TimeTags on content, read against the wall's time (Unity PROPOSED TimeTag (Fits)). Lab origin:
    // src/world/time-plan.js whenFits, whenFitsHome, whenWords.
    public static class TimeTagRule
    {
        // A list of tags fits when every one fits; no tags always fit (the lanterns on the 1700 ships: {years until 1755} and
        // {day: dusk, night}) (Lab whenFits on an array)
        public static bool Fits(TimeRule time, IReadOnlyList<TimeTag> tags, ITimeReading reading) =>
            tags == null || tags.All(tag => Fits(time, tag, reading));

        // One tag against the reading: a zoom tag fits only while that zoom is open at one of its stops; a stops tag at one of its
        // stops; a dates tag while the axis's year lies in the dates' span; a tag with no axis (or an axis the wall lacks) always
        // (Lab whenFits)
        public static bool Fits(TimeRule time, TimeTag tag, ITimeReading reading)
        {
            if (tag != null && !string.IsNullOrEmpty(tag.zoom))
            {
                var zoom = reading.Zoom;
                var h = zoom != null && zoom.Value.HighlightId == tag.zoom ? time.Highlight(zoom.Value.HighlightId) : null;
                return h != null && (tag.stops ?? new List<string>()).Contains(h.zoom.stops[TimeRule.ZoomAt(h, zoom.Value.V).I].id);
            }
            string axisId = AxisOf(time, tag);
            var axis = time.Axis(axisId);
            if (axis == null) return true;
            double v = reading.ValueOf(axisId);
            if (tag.stops != null && tag.stops.Count > 0) return tag.stops.Contains(axis.stops[TimeRule.StopAt(axis, v)].id);
            double? year = time.Year(axis, v);
            if (year == null) return true;
            if (!string.IsNullOrEmpty(tag.era))
            {
                var era = EraRule.Find(time.Eras, tag.era);
                if (era != null && !EraRule.SpanOf(era, time.NowYear).Holds(year.Value)) return false;
            }
            var f = time.Date(tag.from);
            var t = time.Date(tag.to);
            return (f == null || year.Value >= f.Value.Lo) && (t == null || year.Value <= t.Value.Hi);
        }

        // The axis a tag reads: its own, or the wall's Years axis when it says none but holds stops, dates or an era (TI-06: the one
        // place of that reading); "" for an empty tag, which always fits
        public static string AxisOf(TimeRule time, TimeTag tag)
        {
            if (tag == null) return "";
            if (!string.IsNullOrEmpty(tag.axis)) return tag.axis;
            bool says = (tag.stops != null && tag.stops.Count > 0) || !string.IsNullOrEmpty(tag.from) || !string.IsNullOrEmpty(tag.to) || !string.IsNullOrEmpty(tag.era);
            return says ? time?.YearsId ?? "" : "";
        }

        // The wall at home: every axis at its home, no zoom (Lab whenFitsHome's reading)
        public static TimePoint Home(TimeRule time) =>
            new TimePoint(time.Axes.Where(a => a != null).GroupBy(a => a.id).ToDictionary(g => g.Key, g => (double)TimeRule.Home(g.Last())));

        // Does the content play at rest (Lab whenFitsHome)
        public static bool FitsHome(TimeRule time, IReadOnlyList<TimeTag> tags) => Fits(time, tags, Home(time));

        // A When in words, for the Editor: "1500 to 1755", "until 1755", "c. 1700 - Today"; language picks the cells' words
        // (Lab whenWords; its middle dot is " - " here: Editor text is ASCII); audience picks a dateless stop's name ("": Expert's)
        public static string Words(TimeRule time, IReadOnlyList<TimeTag> tags, string language, string audience = "")
        {
            if (tags == null) return "";
            return string.Join(" and ", tags.Select(t => Words(time, t, language, audience)).Where(w => !string.IsNullOrEmpty(w)));
        }

        public static string Words(TimeRule time, TimeTag tag, string language, string audience = "")
        {
            if (tag != null && !string.IsNullOrEmpty(tag.zoom))
            {
                var h = time.Highlight(tag.zoom);
                return string.Join(" - ", (tag.stops ?? new List<string>()).Select(id =>
                {
                    var z = h == null ? null : TimeRule.ZoomStop(h, id);
                    return z != null ? TimeWords.Ui(z.at, language) : id;
                }));
            }
            if (tag != null && !string.IsNullOrEmpty(tag.era)) return EraRule.Find(time.Eras, tag.era) is { } era ? EraRule.Name(era, language) : tag.era;
            string axisId = AxisOf(time, tag);
            if (axisId == "") return "";
            var axis = time.Axis(axisId);
            if (tag.stops != null && tag.stops.Count > 0)
                return string.Join(" - ", tag.stops.Select(id =>
                {
                    var s = TimeRule.Stop(axis, id);
                    return s != null ? (!string.IsNullOrEmpty(s.date) ? s.date : TimeWords.Name(s.name, language, audience)) : id;
                }));
            bool hasFrom = !string.IsNullOrEmpty(tag.from), hasTo = !string.IsNullOrEmpty(tag.to);
            return hasFrom && hasTo ? tag.from + " to " + tag.to : hasTo ? "until " + tag.to : hasFrom ? "from " + tag.from : "";
        }
    }
}
