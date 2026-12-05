using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Feedback
{
    // The surveys of a visit: a moment's runs in turn, resumed after a relaunch.
    //   - Start(moment): the moment's runs (SurveyPlanRule); the first not finished becomes Current (`survey start`, or `survey
    //     resume` when the file shows it started). A moment whose every run is finished is never asked again (null).
    //   - Next(): the current run finishes (its scores) and the next one opens; null once the moment is done.
    //   - Resume(): at a relaunch, a moment the file shows started and not finished goes on at its next question (the visit's end
    //     first: a visit whose surveys after it started never goes back to the ones before it).
    //   - The session's file is the one record (SurveyResumeRule): nothing else remembers where a survey stood.
    // Plain C#: the questionnaires, the plan, study mode, the file's text and the writer are handed in. The app's one is
    // AppFeedback.Surveys (composed by AppShell's AppStudy).
    public sealed class SurveyFlow
    {
        private readonly Func<IReadOnlyList<Questionnaire>> _questionnaires;
        private readonly Func<SurveyPlan> _plan;
        private readonly Func<bool> _studyOn;
        private readonly Func<string> _fileText;
        private readonly SurveyWrite _write;
        private List<(string Run, Questionnaire Questionnaire)> _runs = new List<(string, Questionnaire)>();
        private Dictionary<string, SurveyResumeRule.RunState> _states = new Dictionary<string, SurveyResumeRule.RunState>();

        // The run being answered (null: none)
        public QuestionnaireRun Current { get; private set; }

        // The moment being answered (SurveyPlanRule.Before | After; "" when none)
        public string Moment { get; private set; } = "";

        // Raised when a run opens and when a moment ends (Current null): the questionnaire's view follows it
        public event Action<QuestionnaireRun> Changed;

        public SurveyFlow(Func<IReadOnlyList<Questionnaire>> questionnaires, Func<SurveyPlan> plan, Func<bool> studyOn, Func<string> fileText, SurveyWrite write)
        {
            _questionnaires = questionnaires ?? (() => new List<Questionnaire>());
            _plan = plan ?? (() => new SurveyPlan());
            _studyOn = studyOn ?? (() => false);
            _fileText = fileText ?? (() => "");
            _write = write;
        }

        // The moment's runs, in order
        public IReadOnlyList<string> Runs => _runs.Select(r => r.Run).ToList();

        // Start a moment (or go on with it); null when it has no run left
        public QuestionnaireRun Start(string moment)
        {
            if (Current != null && Moment == moment) return Current;
            Read(moment);
            Moment = moment ?? "";
            return Open(SurveyResumeRule.NextRun(Runs, _states));
        }

        // At a relaunch: go on with a moment the file shows started and not finished; null when none
        public QuestionnaireRun Resume()
        {
            // - the visit's end first: once the surveys after it started, the ones before it are never asked again
            foreach (string moment in new[] { SurveyPlanRule.After, SurveyPlanRule.Before })
            {
                Read(moment);
                if (!SurveyResumeRule.InProgress(Runs, _states)) continue;
                Moment = moment;
                return Open(SurveyResumeRule.NextRun(Runs, _states));
            }
            _runs.Clear();
            return null;
        }

        // Finish the current run and open the next; the current one when a question still has no answer; null once the moment is done
        public QuestionnaireRun Next()
        {
            if (Current == null) return null;
            if (!Current.Completed && !Current.Complete()) return Current;
            if (!_states.TryGetValue(Current.Run, out var s)) _states[Current.Run] = s = new SurveyResumeRule.RunState();
            s.Started = s.Completed = true;
            return Open(SurveyResumeRule.NextRun(Runs, _states));
        }

        // The moment's runs and what the file says of them
        private void Read(string moment)
        {
            _runs = SurveyPlanRule.Runs(_plan(), moment, _studyOn(), _questionnaires());
            _states = SurveyResumeRule.Read(SessionLineRule.Events(_fileText(), out _));
        }

        private QuestionnaireRun Open(int index)
        {
            if (index < 0 || index >= _runs.Count)
            {
                Current = null;
                Moment = "";
                Changed?.Invoke(null);
                return null;
            }
            var (run, q) = _runs[index];
            _states.TryGetValue(run, out var state);
            _write?.Invoke(SurveyResumeRule.Feature, state != null && state.Started ? SurveyResumeRule.EvResume : SurveyResumeRule.EvStart, run, null);
            Current = new QuestionnaireRun(run, Moment, q, state?.Answers, _write);
            Changed?.Invoke(Current);
            return Current;
        }
    }
}
