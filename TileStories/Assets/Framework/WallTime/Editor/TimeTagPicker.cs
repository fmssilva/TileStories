using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.WallTime;

namespace TileStories.Editor
{
    // The one «When» picker (MD-348, 349): a stop of the wall's Years axis (by its date and name), a year or a span (from-to), an era
    // (the wall's terms, by name) or a moment (a highlight, by its name). It edits the first tag of a List<TimeTag> and keeps the others; names, never ids. A media
    // record's Depicts uses it today (MediaWhenRow); a Wall Life use's When (EffectUse.when) can reuse it.
    public static class TimeTagPicker
    {
        public const string NotSaid = "", Stop = "stop", Years = "years", Era = "era", Moment = "moment";
        public static readonly string[] Modes = { NotSaid, Stop, Years, Era, Moment };
        public static readonly string[] ModeWords = { "Not said", "A stop", "A year or span", "An era", "A moment" };

        // The kind of a tag: a moment (zoom), an era, a stop, a year or span (from / to), or not said
        public static string ModeOf(TimeTag tag) =>
            tag == null ? NotSaid
            : !string.IsNullOrEmpty(tag.zoom) ? Moment
            : !string.IsNullOrEmpty(tag.era) ? Era
            : tag.stops != null && tag.stops.Count > 0 ? Stop
            : !string.IsNullOrEmpty(tag.from) || !string.IsNullOrEmpty(tag.to) ? Years
            : NotSaid;

        public static TimeTag ForStop(TimeRule time, string stopId) => new TimeTag { axis = time?.YearsId ?? "", stops = new List<string> { stopId ?? "" } };

        public static TimeTag ForYears(TimeRule time, string from, string to) =>
            new TimeTag { axis = time?.YearsId ?? "", from = (from ?? "").Trim(), to = (to ?? "").Trim() };

        public static TimeTag ForEra(TimeRule time, string eraKey) => new TimeTag { axis = time?.YearsId ?? "", era = eraKey ?? "" };

        public static TimeTag ForMoment(TimeHighlight h) => new TimeTag { zoom = h?.id ?? "" };

        // The Years axis's stops: ids and their labels ("1755 · The earthquake")
        public static (List<string> Keys, List<string> Names) Stops(TimeRule time, string lang, string audience)
        {
            var axis = time?.YearsAxis;
            var stops = axis == null ? new List<TimeStop>() : (axis.stops ?? new List<TimeStop>()).Where(s => s != null).ToList();
            return (stops.Select(s => s.id).ToList(), stops.Select(s => WallTimeEditorPart.StopLabel(axis, s.id, lang, audience)).ToList());
        }

        // The wall's eras: keys and their names ("Manueline")
        public static (List<string> Keys, List<string> Names) Eras(TimeRule time, string lang)
        {
            var eras = time?.Eras ?? new List<TermEntry>();
            return (eras.Select(e => e.key).ToList(), eras.Select(e => EraRule.Name(e, lang) is { Length: > 0 } n ? n : "An era").ToList());
        }

        // The Years axis's highlights: ids and their names
        public static (List<string> Keys, List<string> Names) Moments(TimeRule time, string lang, string audience)
        {
            var axis = time?.YearsAxis;
            var hs = axis == null ? new List<TimeHighlight>() : TimeRule.Highlights(axis).Where(h => h != null).ToList();
            return (hs.Select(h => h.id).ToList(), hs.Select(h => MomentName(h, lang, audience)).ToList());
        }

        private static string MomentName(TimeHighlight h, string lang, string audience)
        {
            string name = TimeWords.Name(h.name, lang, audience);
            return string.IsNullOrEmpty(name) ? "A moment" : name;
        }

        // The tags in words, for the Editor: a moment by its name and span ("The earthquake (1755)"), the rest as TimeTagRule.Words
        public static string Words(TimeRule time, IReadOnlyList<TimeTag> tags, string lang, string audience)
        {
            if (tags == null || time == null) return "";
            return string.Join(" and ", tags.Where(t => t != null).Select(t =>
            {
                // - one year reads as itself ("1755", never "1755 to 1755")
                if (string.IsNullOrEmpty(t.zoom) && (t.stops == null || t.stops.Count == 0) && t.from != "" && t.from == t.to) return t.from;
                if (string.IsNullOrEmpty(t.zoom)) return TimeTagRule.Words(time, t, lang, audience);
                var h = time.Highlight(t.zoom);
                if (h == null) return "a moment that is gone";
                string from = TimeRule.SpanFrom(h), to = TimeRule.SpanTo(h);
                string span = from == "" ? to : to == "" || to == from ? from : from + "-" + to;
                return MomentName(h, lang, audience) + (span == "" ? "" : " (" + span + ")");
            }).Where(w => !string.IsNullOrEmpty(w)));
        }

        // The picker's rows: its mode, then the stop, the years, the era or the moment. Returns the list to store: the same list when nothing
        // changed, else a new one (an empty list when Not said)
        public static List<TimeTag> Draw(TimeRule time, string lang, string audience, string label, List<TimeTag> when, string help)
        {
            when ??= new List<TimeTag>();
            var first = when.FirstOrDefault();
            string mode = ModeOf(first);
            string picked = POIEditorToolWindow.DrawPopupField(label, mode, Modes, ModeWords, help);
            if (picked != mode) return Switch(time, when, picked);
            switch (mode)
            {
                case Stop:
                {
                    var (keys, names) = Stops(time, lang, audience);
                    string at = first.stops[0];
                    string now = POIEditorToolWindow.DrawReferencePopupField("Stop", at, keys, names, false, "A stop of the wall's Years axis.");
                    return now == at ? when : Replace(when, ForStop(time, now));
                }
                case Years:
                {
                    string from = POIEditorToolWindow.DrawTextField("From", first.from, "A year (1755), about a year (c. 1500) or a decade (1580s).");
                    string to = POIEditorToolWindow.DrawTextField("To", first.to, "Empty: the one year above.");
                    return from == first.from && to == first.to ? when : Replace(when, ForYears(time, from, to));
                }
                case Era:
                {
                    var (keys, names) = Eras(time, lang);
                    string now = POIEditorToolWindow.DrawReferencePopupField("Era", first.era, keys, names, false, "An era of the wall's Terms (8.2 > Eras).");
                    return now == first.era ? when : Replace(when, ForEra(time, now));
                }
                case Moment:
                {
                    var (keys, names) = Moments(time, lang, audience);
                    string now = POIEditorToolWindow.DrawReferencePopupField("Moment", first.zoom, keys, names, false, "A highlight of the wall's Years axis.");
                    if (now == first.zoom) return when;
                    var h = time?.Highlight(now);
                    return Replace(when, h != null ? ForMoment(h) : new TimeTag { zoom = now });
                }
            }
            return when;
        }

        // A new mode: its first choice (the first stop, an empty year, the first era, the first moment); Not said empties the list
        private static List<TimeTag> Switch(TimeRule time, List<TimeTag> when, string mode)
        {
            switch (mode)
            {
                case Stop:
                {
                    var stops = Stops(time, "", "").Keys;
                    return stops.Count == 0 ? when : Replace(when, ForStop(time, stops[0]));
                }
                case Years: return Replace(when, ForYears(time, StartYear(time), ""));
                case Era:
                {
                    var eras = Eras(time, "").Keys;
                    return eras.Count == 0 ? when : Replace(when, ForEra(time, eras[0]));
                }
                case Moment:
                {
                    var axis = time?.YearsAxis;
                    var h = axis == null ? null : TimeRule.Highlights(axis).FirstOrDefault(x => x != null);
                    return h == null ? when : Replace(when, ForMoment(h));
                }
                default: return new List<TimeTag>();
            }
        }

        // A new year's first value: the Years axis's home stop's date, else its first stop's, else this year
        public static string StartYear(TimeRule time)
        {
            var axis = time?.YearsAxis;
            var stops = axis == null ? new List<TimeStop>() : (axis.stops ?? new List<TimeStop>()).Where(s => s != null).ToList();
            string date = (TimeRule.Stop(axis, axis?.home)?.date ?? "").Trim();
            if (date == "") date = (stops.FirstOrDefault(s => !string.IsNullOrEmpty(s.date))?.date ?? "").Trim();
            return date != "" ? date : (time?.NowYear ?? 0).ToString(System.Globalization.CultureInfo.InvariantCulture);
        }

        private static List<TimeTag> Replace(List<TimeTag> when, TimeTag first)
        {
            var list = new List<TimeTag> { first };
            list.AddRange(when.Skip(1));
            return list;
        }
    }
}
