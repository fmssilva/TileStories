using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using TileStories.Services;
using TileStories.Data;

namespace TileStories.WallTime
{
    // A Before and After block whose After carries a label (the card's data; the Card domain fills these for the check)
    public readonly struct BeforeAfterLabel
    {
        // Where the block is, in the Editor's words ("the card of the Ribeira Palace")
        public readonly string Where;
        public readonly string BlockId;

        // Its After picture ("media:<id>")
        public readonly string AfterRef;

        // The After's label in every language
        public readonly List<ScopeCell> Label;

        public BeforeAfterLabel(string where, string blockId, string afterRef, List<ScopeCell> label)
        {
            Where = where;
            BlockId = blockId;
            AfterRef = afterRef ?? "";
            Label = label;
        }
    }

    // The build's check of the wall's time (Unity PROPOSED TimeValidator): every axis has two stops or more, its home among them,
    // each stop a unique id, an importance 1-3, a name in every language and (a Years axis) a date that reads, in time order; one Day
    // axis a wall; each highlight a span on its axis with a year, a name, and a zoom of two stops or more, each with its time, day,
    // name and still; each quick act a Years stop, once; a picture labelled Today never depicts a year before TimeFixedRules.TodayFrom.
    // One line per problem.
    // Lab origin: src/world/time-plan.js timeProblems (without the scene's acts: they are Stories' checks, PORT_MAP.md) and
    // timeLabelProblems. Lines are ASCII (Editor text): the Lab's " > " separator was a single angle quote.
    public static class TimeValidator
    {
        private const string Root = "The wall's time";
        private static readonly Regex TodayEn = new Regex("^(today|now)$", RegexOptions.IgnoreCase | RegexOptions.ECMAScript);
        private static readonly Regex TodayPt = new Regex("^(hoje|agora)$", RegexOptions.IgnoreCase | RegexOptions.ECMAScript);

        // The problems of the wall's time and of the Today labels. languages: the wall's languages (the first names things)
        public static List<string> Problems(TimeRule time, IReadOnlyList<string> languages, IReadOnlyList<BeforeAfterLabel> labels = null,
            IReadOnlyList<DepictsSource> media = null)
        {
            var output = new List<string>();
            var axes = time.Axes;
            var axisIds = new HashSet<string>();
            foreach (var axis in axes)
            {
                string n = Root + " > " + AxisName(axis, languages);
                if (!axisIds.Add(axis.id)) output.Add(n + ": two axes named " + axis.id);
                var stops = TimeRule.StopsOf(axis);
                if (stops.Count < 2)
                {
                    output.Add(n + ": fewer than two stops");
                    continue;
                }
                if (TimeRule.StopIndex(axis, axis.home) < 0) output.Add(n + ": its home (" + axis.home + ") is not one of its stops");
                double last = -1e9;
                var stopIds = new HashSet<string>();
                foreach (var s in stops)
                {
                    string m = n + " > " + s.id;
                    if (!stopIds.Add(s.id)) output.Add(m + ": two stops with this id");
                    if (!(s.imp >= 1 && s.imp <= 3)) output.Add(m + ": its importance is not 1-3");
                    if (!TimeWords.HasEvery(s.name, languages)) output.Add(m + ": no name in every language");
                    if (axis.kind != TimeAxisKinds.Years) continue;
                    var d = time.Date(s.date);
                    if (d == null)
                    {
                        output.Add(m + ": its date (\"" + s.date + "\") has no year");
                        continue;
                    }
                    if (d.Value.Y < last) output.Add(m + ": out of time order (" + s.date + ")");
                    last = d.Value.Y;
                }
            }

            // one dial per wall: the day is one axis of kind day (a second would ask for a second dial and a second clock of the light)
            if (axes.Count(a => a.kind == TimeAxisKinds.Day) > 1) output.Add(Root + ": more than one Day axis (a wall has one day, one dial)");

            QuickActProblems(time, output);

            foreach (var axis in axes)
                foreach (var h in TimeRule.Highlights(axis))
                    HighlightProblems(time, axis, h, languages, output);

            output.AddRange(EraRule.Problems(time.Eras, languages, time.NowYear));
            output.AddRange(LabelProblems(time, labels, media));
            return output;
        }

        // The quick acts: each a stop of the Years axis, listed once (an empty list: every act)
        private static void QuickActProblems(TimeRule time, List<string> output)
        {
            var seen = new HashSet<string>();
            foreach (string id in time.Definition.quick_acts ?? new List<string>())
            {
                string n = Root + " > Quick acts > " + id;
                if (!seen.Add(id)) output.Add(n + ": listed twice");
                else if (time.YearsAxis == null || TimeRule.StopIndex(time.YearsAxis, id) < 0) output.Add(n + ": no stop of the Years axis");
            }
        }

        // One highlight's problems: its span, its name, its zoom and the zoom's stops
        private static void HighlightProblems(TimeRule time, TimeAxisDefinition axis, TimeHighlight h, IReadOnlyList<string> languages, List<string> output)
        {
            string n = Root + " > " + AxisName(axis, languages) + " > the highlight " + h.id;
            var f = time.Date(TimeRule.SpanFrom(h));
            var t = time.Date(TimeRule.SpanTo(h));
            if (f == null || t == null)
            {
                output.Add(n + ": its span has no year");
                return;
            }
            var years = TimeRule.StopsOf(axis).Select(time.StopYear).Where(y => y != null).Select(y => y.Value).ToList();
            if (years.Count > 0 && (f.Value.Lo < years.Min() || t.Value.Hi > years.Max())) output.Add(n + ": its span is off the axis");
            if (!TimeWords.HasEvery(h.name, languages)) output.Add(n + ": no name in every language");
            var zoom = h.zoom;
            if (zoom == null || zoom.stops == null || zoom.stops.Count == 0) return;
            if (zoom.stops.Count < 2) output.Add(n + ": its zoom has fewer than two stops");
            foreach (var z in zoom.stops)
            {
                if (!TimeWords.HasAny(z.at) || !TimeWords.HasAny(z.day) || !TimeWords.HasEvery(z.name, languages))
                    output.Add(n + " > " + z.id + ": no time, day or name in every language");
                if (string.IsNullOrEmpty(z.still)) output.Add(n + " > " + z.id + ": no still");
            }
        }

        // The Depicts label check: a Before and After whose After is labelled Today (or Now) shows a record that depicts the present,
        // never a year before TimeFixedRules.TodayFrom (the palace's Today was a 1757 engraving of the ruins) (Lab timeLabelProblems)
        public static List<string> LabelProblems(TimeRule time, IReadOnlyList<BeforeAfterLabel> labels, IReadOnlyList<DepictsSource> media)
        {
            var output = new List<string>();
            foreach (var block in labels ?? new List<BeforeAfterLabel>())
            {
                bool today = TodayEn.IsMatch(TimeWords.InLanguage(block.Label, "en").Trim()) || TodayPt.IsMatch(TimeWords.InLanguage(block.Label, "pt").Trim());
                if (!today) continue;
                string id = block.AfterRef.StartsWith("media:", System.StringComparison.Ordinal) ? block.AfterRef.Substring(6) : block.AfterRef;
                var record = (media ?? new List<DepictsSource>()).FirstOrDefault(r => r.Id == id);
                string at = block.Where + " > " + block.BlockId;
                if (record == null)
                {
                    output.Add(at + ": its After (Today) names no record (" + block.AfterRef + ")");
                    continue;
                }
                var d = DepictsRule.Of(record, time.NowYear);
                if (d == null || d.Value.Span == null)
                    output.Add(at + ": its After is labelled Today, and \"" + record.Name + "\" says no year it depicts (5.1 > Depicts)");
                else if (!d.Value.Span.Value.Now && d.Value.Span.Value.Hi < TimeFixedRules.TodayFrom)
                    output.Add(at + ": its After is labelled Today, and \"" + record.Name + "\" depicts " + d.Value.Date + " (before " + TimeFixedRules.TodayFrom + ")");
            }
            return output;
        }

        // An axis's name in the wall's first language, else its id (Lab A.name && A.name.en || A.id)
        private static string AxisName(TimeAxisDefinition axis, IReadOnlyList<string> languages)
        {
            string name = languages != null && languages.Count > 0 ? TimeWords.Ui(axis.name, languages[0]) : "";
            return string.IsNullOrEmpty(name) ? axis.id : name;
        }
    }
}
