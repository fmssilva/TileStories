// The dev panel's surveys: End the visit and the surveys' status line
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Feedback;
using static TileStories.DevTools.DevPanelParts;

namespace TileStories.DevTools
{
    // The dev panel's surveys, inside its Study section (developer English; development builds only, as the whole panel):
    //   - End the visit: the researcher ends a study visit; the surveys after it are pending (AppFeedbackHost.EndTheVisit: the knowledge
    //     check, the opinion, SUS, UEQ-S, the exit survey, as the plan orders them);
    //   - the status line, every 250 ms: the pending run and its question ("sus (after the visit) - question 3 of 10"), "done" once a
    //     moment's runs are all answered, or none pending.
    // The questionnaire's own view is skin, built later; answering it here is not the panel's job.
    public sealed class StudySurveySection : VisualElement
    {
        public Button EndVisitButton { get; }
        public Label Status { get; }

        private string _done = "", _seen = "";

        public StudySurveySection()
        {
            name = "study-surveys";
            EndVisitButton = Action("End the visit", "study-end-visit", EndTheVisit);
            Add(Buttons(12, 140, EndVisitButton));
            Add(Text("The surveys after the visit become pending. Study mode: knowledge, opinion, SUS, UEQ-S, exit.", 12, Dim));
            Status = Text("", 13, Color.white, "study-surveys-status");
            Status.style.marginTop = 6;
            Add(Status);
            schedule.Execute(Refresh).Every(250);
            Refresh();
        }

        // The researcher's End the visit
        public void EndTheVisit()
        {
            string moment = SurveyPlanRule.After;
            var run = AppFeedbackHost.EndTheVisit();
            _done = run == null && AppFeedback.Surveys != null ? moment : "";
            Refresh();
        }

        // The surveys as they stand now
        public void Refresh()
        {
            var flow = AppFeedback.Surveys;
            // - a moment seen pending and now without a run: its runs were all answered
            string now = flow?.Current != null ? flow.Current.Moment : "";
            if (now != "") _done = "";
            else if (_seen != "") _done = _seen;
            _seen = now;
            Status.text = Line(flow, _done);
        }

        // "Surveys: sus (after the visit) - question 3 of 10"; "Surveys after the visit: done"; "Surveys: none pending"
        public static string Line(SurveyFlow flow, string doneMoment)
        {
            if (flow == null) return "Surveys: not composed";
            var run = flow.Current;
            if (run == null)
                return doneMoment != "" ? "Surveys " + MomentWords(doneMoment) + ": done" : "Surveys: none pending";
            int count = run.Questionnaire.items.Count;
            return "Surveys: " + run.Run + " (" + MomentWords(run.Moment) + ") - question " + System.Math.Min(run.Index + 1, count) + " of " + count;
        }

        private static string MomentWords(string moment) => moment == SurveyPlanRule.Before ? "before the visit" : "after the visit";
    }
}
