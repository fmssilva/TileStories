using System.Collections.Generic;
using TileStories.Data;

namespace TileStories.Feedback
{
    // One questionnaire being answered, each answer written to the file as given.
    // Writes one survey line to the session's file (StudySession.Log): false when nothing was written (no Yes, no session)
    public delegate bool SurveyWrite(string feature, string ev, string what, string text);

    // One questionnaire being answered: its current question, the answers so far, each written as it is given.
    //   - Answer(value): a value the question takes (SurveyAnswerRule) is kept and written at once (`survey answer`; a typed answer's
    //     words in the line's text), then the run moves to the first question with no answer.
    //   - Back(): the question before (its answer may be given again; the last one wins).
    //   - Complete(): every question answered -> the scores (QuestionnaireScoreRule), each an event, then `survey complete`.
    // Plain C#: the writer is handed in (the app's study session; a test's list). SurveyFlow makes the runs.
    public sealed class QuestionnaireRun
    {
        private readonly Dictionary<string, string> _answers;
        private readonly SurveyWrite _write;

        public string Run { get; }
        public string Moment { get; }
        public Questionnaire Questionnaire { get; }
        public int Index { get; private set; }
        public bool Completed { get; private set; }

        public QuestionnaireRun(string run, string moment, Questionnaire questionnaire, IReadOnlyDictionary<string, string> answers, SurveyWrite write)
        {
            Run = run ?? "";
            Moment = moment ?? "";
            Questionnaire = questionnaire ?? new Questionnaire();
            _answers = answers != null ? new Dictionary<string, string>(answers.Count) : new Dictionary<string, string>();
            if (answers != null) foreach (var a in answers) _answers[a.Key] = a.Value;
            _write = write;
            Index = SurveyResumeRule.NextItem(Questionnaire, _answers);
        }

        public IReadOnlyDictionary<string, string> Answers => _answers;

        // The question to answer now (null once every question has its answer)
        public QuestionnaireItem Current => Index < Questionnaire.items.Count ? Questionnaire.items[Index] : null;

        public bool AllAnswered => SurveyResumeRule.NextItem(Questionnaire, _answers) >= Questionnaire.items.Count;

        // Answer the current question; false when the question does not take the value (nothing kept, nothing written)
        public bool Answer(string value)
        {
            var item = Current;
            if (Completed || item == null || !SurveyAnswerRule.Valid(item, value)) return false;
            _answers[item.id] = value;
            bool typed = SurveyAnswerRule.IsText(item) && value != "";
            _write?.Invoke(SurveyResumeRule.Feature, SurveyResumeRule.EvAnswer, SurveyAnswerRule.What(Run, item, value), typed ? value : null);
            Index = SurveyResumeRule.NextItem(Questionnaire, _answers);
            return true;
        }

        // Go to the question before; false at the first
        public bool Back()
        {
            if (Completed || Index <= 0) return false;
            Index--;
            return true;
        }

        // Finish: the scores, then `survey complete`; false while a question has no answer (or when finished already)
        public bool Complete()
        {
            if (Completed || !AllAnswered) return false;
            foreach (var (feature, what) in QuestionnaireScoreRule.Scores(Questionnaire, _answers, Moment == SurveyPlanRule.After))
                _write?.Invoke(feature, SurveyResumeRule.EvAnswer, what, null);
            _write?.Invoke(SurveyResumeRule.Feature, SurveyResumeRule.EvComplete, Run, null);
            Completed = true;
            return true;
        }
    }
}
