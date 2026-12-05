using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using TileStories.Data;

namespace TileStories.Feedback
{
    // The study sheet: one row per participant's session file, and its CSV.
    //   - The Lab's columns: id, session, first, last, minutes, opened, completed, errors, variant, stars, sus, ueq_p, ueq_h; then
    //     adapt, cond, know_pre, know_post; then every questionnaire's raw answers, one column per question ("<run>.<item>": sus.1,
    //     know.post.3, exit.fav), a typed answer's words in its column.
    //   - opened / completed / errors count the events whose ev is open / complete / error (a survey's own complete is not counted);
    //     a score column holds the last `answer` of its feature; first / last / minutes from the events' times.
    //   - CSV: a value with a comma, a quote or a line break is quoted, its quotes doubled.
    // Pure: the session's lines (SessionLineRule.Events) and the questionnaires are arguments. The Editor's tool (M13b) writes the file.
    public static class StudySheetRule
    {
        public static readonly string[] LabColumns = { "id", "session", "first", "last", "minutes", "opened", "completed", "errors", "variant", "stars", "sus", "ueq_p", "ueq_h" };
        public static readonly string[] StudyColumns = { "adapt", "cond", "know_pre", "know_post" };

        // Every column: the Lab's, the study's, then each run's questions (both moments' runs, in the plan's order)
        public static List<string> Columns(SurveyPlan plan, IReadOnlyList<Questionnaire> questionnaires)
        {
            var cols = LabColumns.Concat(StudyColumns).ToList();
            foreach (string moment in new[] { SurveyPlanRule.Before, SurveyPlanRule.After })
                foreach (var (run, q) in SurveyPlanRule.Runs(plan, moment, true, questionnaires))
                    foreach (var item in q.items)
                    {
                        string col = run + "." + item.id;
                        if (!cols.Contains(col)) cols.Add(col);
                    }
            return cols;
        }

        // One participant's row (column -> value); null for a session with no event
        public static Dictionary<string, string> Row(IReadOnlyList<IReadOnlyList<KeyValuePair<string, object>>> lines)
        {
            var events = (lines ?? new List<IReadOnlyList<KeyValuePair<string, object>>>()).Where(l => l != null && l.Count > 0).ToList();
            if (events.Count == 0) return null;
            string F(IReadOnlyList<KeyValuePair<string, object>> l, string k) => Field(l, k);
            var times = events.Select(l => DateTime.TryParse(F(l, "t"), CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var d) ? d : (DateTime?)null)
                .Where(d => d.HasValue).Select(d => d.Value).ToList();
            int Count(string ev) => events.Count(l => F(l, "ev") == ev && F(l, "feature") != SurveyResumeRule.Feature);
            string Last(string feature) => events.LastOrDefault(l => F(l, "ev") == "answer" && F(l, "feature") == feature) is { } hit ? F(hit, "what") : "";
            var variant = events.LastOrDefault(l => l.Any(p => p.Key == "variant"))?.First(p => p.Key == "variant").Value as IDictionary<string, string>;
            var row = new Dictionary<string, string>
            {
                ["id"] = F(events[0], "id"),
                ["session"] = F(events[0], "session"),
                ["first"] = times.Count > 0 ? Iso(times.Min()) : "",
                ["last"] = times.Count > 0 ? Iso(times.Max()) : "",
                ["minutes"] = times.Count > 0 ? Math.Floor((times.Max() - times.Min()).TotalMilliseconds / 60000 + 0.5).ToString(CultureInfo.InvariantCulture) : "0",
                ["opened"] = Count("open").ToString(CultureInfo.InvariantCulture),
                ["completed"] = Count("complete").ToString(CultureInfo.InvariantCulture),
                ["errors"] = Count("error").ToString(CultureInfo.InvariantCulture),
                ["variant"] = variant == null ? "" : string.Join(";", variant.OrderBy(p => p.Key, StringComparer.Ordinal).Select(p => p.Key + "=" + p.Value)),
                ["adapt"] = events.Select(l => F(l, "adapt")).LastOrDefault(v => v != "") ?? "",
                ["cond"] = events.Select(l => F(l, "cond")).LastOrDefault(v => v != "") ?? "",
            };
            foreach (string f in new[] { QuestionnaireScoreRule.Stars, QuestionnaireScoreRule.Sus, QuestionnaireScoreRule.UeqPragmatic, QuestionnaireScoreRule.UeqHedonic,
                         QuestionnaireScoreRule.KnowBefore, QuestionnaireScoreRule.KnowAfter })
                row[f] = Last(f);
            foreach (var run in SurveyResumeRule.Read(events))
                foreach (var a in run.Value.Answers)
                    row[run.Key + "." + a.Key] = a.Value;
            return row;
        }

        // The sheet as CSV: the header, then one line per row
        public static string Csv(IReadOnlyList<string> columns, IEnumerable<IReadOnlyDictionary<string, string>> rows)
        {
            var s = new StringBuilder(string.Join(",", columns));
            foreach (var r in rows ?? Enumerable.Empty<IReadOnlyDictionary<string, string>>())
            {
                if (r == null) continue;
                s.Append('\n').Append(string.Join(",", columns.Select(c => Quote(r.TryGetValue(c, out string v) ? v : ""))));
            }
            return s.ToString();
        }

        // fbCsv's quoting
        public static string Quote(string v)
        {
            v = v ?? "";
            return v.IndexOfAny(new[] { ',', '"', '\n' }) >= 0 ? "\"" + v.Replace("\"", "\"\"") + "\"" : v;
        }

        private static string Iso(DateTime d) => d.ToString("yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture);

        private static string Field(IReadOnlyList<KeyValuePair<string, object>> line, string key)
        {
            foreach (var p in line)
                if (p.Key == key) return Convert.ToString(p.Value, CultureInfo.InvariantCulture) ?? "";
            return "";
        }
    }
}
