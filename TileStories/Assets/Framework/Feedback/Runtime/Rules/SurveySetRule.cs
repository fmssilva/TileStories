using System.Collections.Generic;
using System.Linq;
using TileStories.Data;

namespace TileStories.Feedback
{
    // The visit's questionnaires: the framework's, the app's and the wall's knowledge check.
    //   - SUS and UEQ-S are On or Off by the app's record (their words are the standard's, never data); the others carry their own On.
    //   - The authored ones keep their record's id when it has one, else the fixed id (exit, context, know); the knowledge check
    //     always scores as one.
    // Pure: the framework's built questionnaires and the two records are arguments (AppShell's AppStudy composes them).
    public static class SurveySetRule
    {
        public static List<Questionnaire> Of(IReadOnlyList<Questionnaire> standard, AppFeedbackSettings app, WallFeedbackSettings wall)
        {
            app = app ?? new AppFeedbackSettings();
            wall = wall ?? new WallFeedbackSettings();
            var set = new List<Questionnaire>();
            foreach (var q in standard ?? new List<Questionnaire>())
            {
                if (q == null) continue;
                bool on = q.id == StandardInstruments.SusId ? app.sus : q.id == StandardInstruments.UeqsId ? app.ueqs : q.on;
                set.Add(on == q.on ? q : Switched(q, on));
            }
            set.Add(Named(app.exit, FeedbackQuestionnaires.Exit));
            set.Add(Named(app.context, FeedbackQuestionnaires.Context));
            set.Add(Named(wall.know, FeedbackQuestionnaires.Know, QuestionnaireScoring.Knowledge));
            return set.Where(q => set.First(x => x.id == q.id) == q).ToList();
        }

        // A copy with its own On (the records handed in are never changed)
        private static Questionnaire Switched(Questionnaire q, bool on) => Copy(q, q.id, q.scoring, on);

        // The record as asked: its id (else the fixed one) and, for the knowledge check, its scoring; a copy when either differs
        private static Questionnaire Named(Questionnaire q, string id, string scoring = null)
        {
            q = q ?? new Questionnaire();
            string named = string.IsNullOrEmpty(q.id) ? id : q.id;
            string scored = scoring ?? q.scoring;
            return named == q.id && scored == q.scoring ? q : Copy(q, named, scored, q.on);
        }

        private static Questionnaire Copy(Questionnaire q, string id, string scoring, bool on) => new Questionnaire
        {
            id = id, scoring = scoring, standard = q.standard, study_only = q.study_only, source = q.source,
            draft_languages = q.draft_languages, items = q.items, on = on,
        };
    }
}
