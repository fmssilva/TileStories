using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine.TestTools;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Feedback;
using TileStories.Services;

namespace TileStories.Tests
{
    // The surveys on the real LivingRoomScene, the app killed twice mid-survey.
    // Composed as the app does (AppStudy: the study's session and AppFeedback.Surveys over the framework's questionnaires): study mode,
    // a Yes, the surveys after the visit answered, the app "killed" twice mid-survey
    // (the session and the surveys composed again over the same store and folder, as a relaunch does), each time going on at the
    // next question; every answer in the session's file once. Each test has its own visitor store and folder (IsolatedVisitorState).
    [Category("Feedback")]
    public class SurveySceneTests : SearchSceneFixture
    {
        [UnitySetUp]
        public IEnumerator ComposeTheStudy()
        {
            AppConsent.StudyOn = true;
            AppStudy.Compose();
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator StudyModeOff()
        {
            AppConsent.StudyOn = false;
            yield return null;
        }

        private static void AnswerAll(QuestionnaireRun run, params string[] values)
        {
            foreach (string v in values) Assert.IsTrue(run.Answer(v), run.Run + " takes " + v);
        }

        // The app killed and launched again: a new session and new surveys over the device's same store and folder
        private static IEnumerator Relaunch()
        {
            AppMetrics.Session = null;
            AppFeedback.Surveys = null;
            yield return null;
            AppStudy.Compose();
            yield return null;
        }

        [UnityTest]
        public IEnumerator TheSurveysAfterTheVisit_KilledTwiceMidSurvey_GoOnAtTheNextQuestion_EveryAnswerInTheFile()
        {
            AppMetrics.Session.Answer(true);
            string session = AppMetrics.Session.SessionId;
            Assert.IsNotEmpty(session, "a Yes opened the session");
            var run = AppFeedback.Surveys.Start(SurveyPlanRule.After);
            Assert.AreEqual(new[] { "opinion", "sus", "ueqs" }, AppFeedback.Surveys.Runs, "the framework's questionnaires in the plan's order");
            AnswerAll(run, "4");
            yield return null;

            yield return Relaunch();
            Assert.AreEqual(session, AppMetrics.Session.SessionId, "the relaunch goes on in the same session");
            run = AppFeedback.Surveys.Resume();
            Assert.AreEqual(("opinion", 1), (run.Run, run.Index), "the opinion, at the comment");
            AnswerAll(run, "a calm, lovely visit");
            run = AppFeedback.Surveys.Next();
            AnswerAll(run, "5", "1", "5", "1", "5", "1", "5", "1", "5", "1");
            run = AppFeedback.Surveys.Next();
            Assert.AreEqual("ueqs", run.Run);
            AnswerAll(run, "7", "7");
            yield return null;

            yield return Relaunch();
            run = AppFeedback.Surveys.Resume();
            Assert.AreEqual(("ueqs", 2), (run.Run, run.Index), "UEQ-S, at its third pair");
            AnswerAll(run, "7", "7", "1", "1", "1", "1");
            Assert.IsNull(AppFeedback.Surveys.Next(), "the moment is done");

            var lines = SessionLineRule.Events(File.ReadAllText(AppMetrics.Session.Sink.PathOf(session)), out int broken)
                .Select(l => l.ToDictionary(p => p.Key, p => Convert.ToString(p.Value))).ToList();
            Assert.AreEqual(0, broken);
            var answers = lines.Where(l => l["feature"] == "survey" && l["ev"] == "answer").Select(l => l["what"]).ToList();
            var expected = new[] { "opinion.stars=4", "opinion.comment=text" }
                .Concat(Enumerable.Range(1, 10).Select(i => "sus." + i + "=" + (i % 2 == 1 ? "5" : "1")))
                .Concat(Enumerable.Range(1, 8).Select(i => "ueqs." + i + "=" + (i <= 4 ? "7" : "1")));
            CollectionAssert.AreEqual(expected, answers, "every answer once, in the order given");
            Assert.AreEqual("a calm, lovely visit", lines.Single(l => l["what"] == "opinion.comment=text")["text"]);
            string Score(string f) => lines.Single(l => l["feature"] == f)["what"];
            Assert.AreEqual(("4", "100", "3", "-3"), (Score("stars"), Score("sus"), Score("ueq_p"), Score("ueq_h")), "scores as events");
            Assert.AreEqual(2, lines.Count(l => l["feature"] == "survey" && l["ev"] == "resume"), "one resume line per relaunch");
            Assert.IsTrue(lines.All(l => l.TryGetValue("study", out string s) && s == "True"), "study mode on every line");
        }
    }
}
