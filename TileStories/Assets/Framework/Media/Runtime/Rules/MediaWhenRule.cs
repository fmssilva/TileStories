using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.Services;
using TileStories.WallTime;

namespace TileStories.Media
{
    // A record's date, read from the Time domain (MD-348, 333; the head's date part, MD-272, 281), pure. The record has one date field,
    // `when` (a List<TimeTag>); its first tag gives the Depicts text:
    //   - a stop {axis, stops}: that stop's date (axis "" = the wall's Years axis, read by Tags);
    //   - a year or span {axis, from, to}: "from" when from = to, else "from-to" (ParseDate reads both);
    //   - a moment {zoom, stops}: its highlight's span, read the same way;
    //   - none (or a tag Time cannot resolve): "", so DepictsRule proposes from the caption, the name, then the credit.
    // Source builds WallTime's DepictsSource (its first runtime caller); HeadDate is the head's «1662», «today · 0:55», «c. 1750 · today».
    public static class MediaWhenRule
    {
        public const string Today = "today";

        // The record's `when` as WallTime reads it: copies of its tags with a stop or range tag's axis "" read as the Years axis (the one
        // place of that reading; TimeTagRule.Fits treats axis "" as always fitting, so a Media `when` goes through here first). A zoom tag
        // keeps its shape; the record is never written
        public static List<TimeTag> Tags(MediaRecord r, TimeRule time)
        {
            var tags = new List<TimeTag>();
            foreach (var t in r?.when ?? new List<TimeTag>())
            {
                if (t == null) continue;
                bool years = string.IsNullOrEmpty(t.axis) && string.IsNullOrEmpty(t.zoom);
                tags.Add(new TimeTag
                {
                    axis = years ? time?.YearsId ?? "" : t.axis ?? "",
                    stops = new List<string>(t.stops ?? new List<string>()),
                    from = t.from ?? "",
                    to = t.to ?? "",
                    zoom = t.zoom ?? "",
                });
            }
            return tags;
        }

        // The date text the record's `when` states ("" = none)
        public static string Depicts(MediaRecord r, TimeRule time)
        {
            var tag = Tags(r, time).FirstOrDefault();
            if (tag == null) return "";
            if (!string.IsNullOrEmpty(tag.zoom))
            {
                var h = time?.Highlight(tag.zoom);
                return h == null ? "" : Span(TimeRule.SpanFrom(h), TimeRule.SpanTo(h));
            }
            if (tag.stops.Count > 0) return TimeRule.Stop(time?.Axis(tag.axis), tag.stops[0])?.date ?? "";
            return Span(tag.from, tag.to);
        }

        // One date, or a span "from-to"; an empty end reads as the other
        public static string Span(string from, string to)
        {
            from = (from ?? "").Trim();
            to = (to ?? "").Trim();
            if (from == "") return to;
            if (to == "" || to == from) return from;
            return from + "-" + to;
        }

        // What WallTime's Depicts rule reads of the record (caption and credit: the author's first words)
        public static DepictsSource Source(MediaRecord r, TimeRule time) =>
            r == null ? null : new DepictsSource(r.id ?? "", r.kind ?? "", r.name ?? "", WordAt.Author.Of(r.caption), WordAt.Author.Of(r.credit),
                Depicts(r, time));

        // The record's date, its own or proposed ("" = none)
        public static string Date(MediaRecord r, TimeRule time)
        {
            var d = DepictsRule.Of(Source(r, time), time?.NowYear ?? 0);
            return d?.Date ?? "";
        }

        // The head's date part (MD-281): date · then & now's «now» date · length; the kind word comes from the caller (U-MD3 skins).
        // `records`: the set's records, for a then & now's «now» picture ("wall" = today)
        public static string HeadDate(MediaRecord r, TimeRule time, IReadOnlyList<MediaRecord> records = null)
        {
            if (r == null) return "";
            var parts = new List<string>();
            string date = Date(r, time);
            if (date != "") parts.Add(date);
            string now = r.then_now?.now ?? "";
            if (now == "wall") parts.Add(Today);
            else if (now != "")
            {
                var other = records?.FirstOrDefault(x => x != null && x.id == now);
                string nowDate = other == null ? "" : Date(other, time);
                if (nowDate != "") parts.Add(nowDate);
            }
            if (r.length > 0) parts.Add(AudioTimeRule.Format(r.length));
            return string.Join(" · ", parts);
        }
    }
}
