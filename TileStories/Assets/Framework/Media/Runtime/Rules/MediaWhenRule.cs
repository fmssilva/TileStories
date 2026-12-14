using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.Services;
using TileStories.WallTime;

namespace TileStories.Media
{
    // A record's date, read from the Time domain (MD-348, 333; the head's date part, MD-272, 281), pure. The record has one date field,
    // `when` (a List<TimeTag>); its first tag gives the Depicts text:
    //   - a stop {axis, stops}: that stop's date (axis "" = the wall's Years axis, TimeTagRule.AxisOf);
    //   - a year or span {axis, from, to}: "from" when from = to, else "from-to" (ParseDate reads both);
    //   - a moment {zoom, stops}: its highlight's span, read the same way;
    //   - an era {era}: its span; an open end is this year when it is the end (the era runs on), else the other end alone;
    //   - none (or a tag Time cannot resolve): "", so DepictsRule proposes from the caption, the name, then the credit.
    // Source builds WallTime's DepictsSource (its first runtime caller); HeadDate is the head's «1662», «today · 0:55», «c. 1750 · today».
    public static class MediaWhenRule
    {
        public const string Today = "today";

        // The date text the record's `when` states ("" = none)
        public static string Depicts(MediaRecord r, TimeRule time)
        {
            var tag = r?.when?.FirstOrDefault(t => t != null);
            if (tag == null) return "";
            if (!string.IsNullOrEmpty(tag.zoom))
            {
                var h = time?.Highlight(tag.zoom);
                return h == null ? "" : Span(TimeRule.SpanFrom(h), TimeRule.SpanTo(h));
            }
            if (!string.IsNullOrEmpty(tag.era))
            {
                var era = EraRule.Find(time?.Eras, tag.era);
                return era == null ? "" : Span(era.from, string.IsNullOrEmpty(era.to) ? time.NowYear.ToString(System.Globalization.CultureInfo.InvariantCulture) : era.to);
            }
            if (tag.stops != null && tag.stops.Count > 0) return TimeRule.Stop(time?.Axis(TimeTagRule.AxisOf(time, tag)), tag.stops[0])?.date ?? "";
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
