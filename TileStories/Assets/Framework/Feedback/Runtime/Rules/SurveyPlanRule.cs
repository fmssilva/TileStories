using System.Collections.Generic;
using System.Linq;
using TileStories.Data;

namespace TileStories.Feedback
{
    // Which questionnaires run before and after the visit, in order.
    //   - before the visit (after the study's Yes): the plan's `before` (the context questions, the knowledge check);
    //   - after the visit (the researcher's End the visit, later the visitor's Finish): the plan's `after` (the knowledge check, the
    //     opinion, SUS, UEQ-S, the exit survey). A tour's end never ends a study visit.
    //   - Outside study mode only a questionnaire asked outside it runs (the opinion, after the visit); nothing before.
    //   - A questionnaire the plan names but nobody holds, with no items, or Off, is skipped.
    //   - A run is named after its questionnaire; the knowledge check runs twice, "know.pre" and "know.post".
    // Pure: the plan, study mode and the questionnaires are arguments.
    public static class SurveyPlanRule
    {
        public const string Before = "before", After = "after";
        public const string PreSuffix = ".pre", PostSuffix = ".post";

        // The runs of a moment: (run id, questionnaire), in the plan's order
        public static List<(string Run, Questionnaire Questionnaire)> Runs(SurveyPlan plan, string moment, bool studyOn, IReadOnlyList<Questionnaire> questionnaires)
        {
            var r = new List<(string, Questionnaire)>();
            if (plan == null || questionnaires == null) return r;
            var ids = moment == Before ? plan.before : moment == After ? plan.after : null;
            foreach (string id in ids ?? new List<string>())
            {
                var q = questionnaires.FirstOrDefault(x => x != null && x.id == id);
                if (q == null || !q.on || q.items == null || q.items.Count == 0) continue;
                if (!studyOn && (q.study_only || moment == Before)) continue;
                string run = RunId(q, moment);
                if (r.Any(x => x.Item1 == run)) continue;
                r.Add((run, q));
            }
            return r;
        }

        // A run's id: the questionnaire's id; the knowledge check's with its moment
        public static string RunId(Questionnaire q, string moment) =>
            q.scoring == QuestionnaireScoring.Knowledge ? q.id + (moment == Before ? PreSuffix : PostSuffix) : q.id;
    }
}
