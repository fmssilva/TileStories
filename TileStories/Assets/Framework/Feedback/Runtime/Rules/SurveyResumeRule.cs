using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;

namespace TileStories.Feedback
{
    // Where the surveys stand, read back from the session's file (resume after a kill).
    // Each answer is a line written as it is given, so an app kill or a crash loses nothing and the survey goes on at the next
    // question (_6.0 section 4, M13).
    //   - A run is started by its `survey start` / `resume` line or its first answer, finished by its `survey complete` line.
    //   - The last answer to a question wins (the visitor went back and changed it); a typed answer's words come from the line's text.
    //   - The next question: the first one of the run with no answer (an optional one left is an answer, "").
    //   - A moment goes on where it stopped: the first of its runs not finished; none when every run is finished.
    // Pure: the file's lines (SessionLineRule.Events) and the moment's runs are arguments.
    public static class SurveyResumeRule
    {
        public const string Feature = "survey";
        public const string EvStart = "start", EvAnswer = "answer", EvResume = "resume", EvComplete = "complete";

        // One run as the file tells it
        public sealed class RunState
        {
            public bool Started, Completed;
            // item id -> value (a typed answer's words)
            public readonly Dictionary<string, string> Answers = new Dictionary<string, string>();
        }

        // Every run the file names, by run id
        public static Dictionary<string, RunState> Read(IEnumerable<IReadOnlyList<KeyValuePair<string, object>>> lines)
        {
            var runs = new Dictionary<string, RunState>();
            RunState Of(string run) => runs.TryGetValue(run, out var s) ? s : runs[run] = new RunState();
            foreach (var line in lines ?? Enumerable.Empty<IReadOnlyList<KeyValuePair<string, object>>>())
            {
                if (Field(line, "feature") != Feature) continue;
                string ev = Field(line, "ev"), what = Field(line, "what");
                if (ev == EvAnswer)
                {
                    if (!SurveyAnswerRule.TryParse(what, out string run, out string item, out string value)) continue;
                    var s = Of(run);
                    s.Started = true;
                    s.Answers[item] = value == SurveyAnswerRule.TextMark ? Field(line, "text") : value;
                }
                else if (what != "" && (ev == EvStart || ev == EvResume)) Of(what).Started = true;
                else if (what != "" && ev == EvComplete) { var s = Of(what); s.Started = s.Completed = true; }
            }
            return runs;
        }

        // The index of the run's next question (items.Count when every question has its answer)
        public static int NextItem(Questionnaire q, IReadOnlyDictionary<string, string> answers)
        {
            var items = q?.items ?? new List<QuestionnaireItem>();
            for (int i = 0; i < items.Count; i++)
                if (answers == null || !answers.ContainsKey(items[i].id)) return i;
            return items.Count;
        }

        // The moment's next run (its index in runs), or -1 when every run is finished
        public static int NextRun(IReadOnlyList<string> runs, IReadOnlyDictionary<string, RunState> states)
        {
            for (int i = 0; i < (runs?.Count ?? 0); i++)
                if (states == null || !states.TryGetValue(runs[i], out var s) || !s.Completed) return i;
            return -1;
        }

        // A moment that started and is not finished: one of its runs started, one not finished (an app killed mid-moment)
        public static bool InProgress(IReadOnlyList<string> runs, IReadOnlyDictionary<string, RunState> states) =>
            runs != null && states != null && runs.Any(r => states.TryGetValue(r, out var s) && s.Started) && NextRun(runs, states) >= 0;

        // A moment whose every run is finished (never asked again this session)
        public static bool Done(IReadOnlyList<string> runs, IReadOnlyDictionary<string, RunState> states) =>
            runs != null && runs.Count > 0 && NextRun(runs, states) < 0;

        private static string Field(IReadOnlyList<KeyValuePair<string, object>> line, string key)
        {
            foreach (var p in line)
                if (p.Key == key) return Convert.ToString(p.Value, System.Globalization.CultureInfo.InvariantCulture) ?? "";
            return "";
        }
    }
}
