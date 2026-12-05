using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.DevTools;
using TileStories.Feedback;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.Tests
{
    // The surveys on the real LivingRoomScene: killed, resumed at load, and their triggers.
    // Composed as the app does (AppStudy: the study's session and AppFeedback.Surveys over the framework's questionnaires and the wall's
    // feedback records, AppFeedbackHost): study mode from the app's record, a Yes, the surveys after the visit answered, the app "killed"
    // (the session and the surveys composed again over the same store and folder, as a relaunch does), each time going on at the next
    // question; the researcher's panel pressed for real (the Yes, End the visit); a real tour's end asking the opinion outside study mode.
    // Each test has its own visitor store and folder (IsolatedVisitorState).
    [Category("Feedback")]
    public class SurveySceneTests : SearchSceneFixture
    {
        private FrameTimeReadout _readout;
        private GuideTourHost _tours;

        [UnitySetUp]
        public IEnumerator ComposeTheStudy()
        {
            // - the wall's own records, read as its load reads them, then study mode switched on in a copy of the app's record
            yield return AppFeedbackHost.Read(Session);
            StudyMode(true);
            AppStudy.Compose();
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator StudyModeOff()
        {
            _tours?.Runner?.Stop();
            if (_readout != null) UnityEngine.Object.Destroy(_readout.gameObject);
            _readout = null;
            StudyMode(false);
            yield return null;
        }

        // The app's feedback record with study mode on or off, taken as a live push takes it (no resume)
        private static void StudyMode(bool on)
        {
            var app = JsonUtility.FromJson<AppFeedbackSettings>(JsonUtility.ToJson(AppFeedbackHost.App));
            app.study = on;
            AppFeedbackHost.Use(app, AppFeedbackHost.Wall, resume: false);
        }

        private static void AnswerAll(QuestionnaireRun run, params string[] values)
        {
            foreach (string v in values) Assert.IsTrue(run.Answer(v), run.Run + " takes '" + v + "'");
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

        private static List<Dictionary<string, string>> Lines(string session)
        {
            var lines = SessionLineRule.Events(File.ReadAllText(AppMetrics.Session.Sink.PathOf(session)), out int broken)
                .Select(l => l.ToDictionary(p => p.Key, p => Convert.ToString(p.Value))).ToList();
            Assert.AreEqual(0, broken);
            return lines;
        }

        [UnityTest]
        public IEnumerator TheSurveysAfterTheVisit_KilledTwiceMidSurvey_GoOnAtTheNextQuestion_EveryAnswerInTheFile()
        {
            AppMetrics.Session.Answer(true);
            string session = AppMetrics.Session.SessionId;
            Assert.IsNotEmpty(session, "a Yes opened the session");
            var run = AppFeedbackHost.EndTheVisit();
            Assert.AreEqual(new[] { "opinion", "sus", "ueqs", "exit" }, AppFeedback.Surveys.Runs, "the plan's order; the wall's empty knowledge check skipped");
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
            run = AppFeedback.Surveys.Next();
            Assert.AreEqual("exit", run.Run, "the app's exit survey, from its record");
            AnswerAll(run, "4", "the tiles", "", "yes");
            Assert.IsNull(AppFeedback.Surveys.Next(), "the moment is done");

            var lines = Lines(session);
            var answers = lines.Where(l => l["feature"] == "survey" && l["ev"] == "answer").Select(l => l["what"]).ToList();
            var expected = new[] { "opinion.stars=4", "opinion.comment=text" }
                .Concat(Enumerable.Range(1, 10).Select(i => "sus." + i + "=" + (i % 2 == 1 ? "5" : "1")))
                .Concat(Enumerable.Range(1, 8).Select(i => "ueqs." + i + "=" + (i <= 4 ? "7" : "1")))
                .Concat(new[] { "exit.relevant=4", "exit.fav=text" }).ToList();
            CollectionAssert.AreEqual(expected, answers.Take(expected.Count).ToList(), "every answer once, in the order given");
            Assert.AreEqual("exit.recommend=yes", answers.Last());
            Assert.AreEqual("a calm, lovely visit", lines.Single(l => l["what"] == "opinion.comment=text")["text"]);
            string Score(string f) => lines.Single(l => l["feature"] == f)["what"];
            Assert.AreEqual(("4", "100", "3", "-3"), (Score("stars"), Score("sus"), Score("ueq_p"), Score("ueq_h")), "scores as events");
            Assert.AreEqual(2, lines.Count(l => l["feature"] == "survey" && l["ev"] == "resume"), "one resume line per relaunch");
            Assert.IsTrue(lines.All(l => l.TryGetValue("study", out string s) && s == "True"), "study mode on every line");
        }

        [UnityTest]
        public IEnumerator TheWallsLoad_ResumesASurveyCutShort_ByItself_RightAfterStudyModeIsSet()
        {
            AppMetrics.Session.Answer(true);
            string session = AppMetrics.Session.SessionId;
            AnswerAll(AppFeedbackHost.EndTheVisit(), "3");
            yield return null;

            // - killed: composed again at the boot, nothing open until the wall's records are read
            AppMetrics.Session = null;
            AppFeedback.Surveys = null;
            yield return null;
            AppStudy.Compose();
            Assert.IsNull(AppFeedback.Surveys.Current, "the boot composes the surveys; it opens nothing by itself");
            yield return AppFeedbackHost.Read(Session);
            var run = AppFeedback.Surveys.Current;
            Assert.IsNotNull(run, "the wall's load resumed the survey without anyone asking");
            Assert.AreEqual(("opinion", 1, "3"), (run.Run, run.Index, run.Answers["stars"]), "at its next question, its answer kept");
            Assert.AreEqual(1, Lines(session).Count(l => l["feature"] == "survey" && l["ev"] == "resume"), "one resume line");
        }

        [UnityTest]
        public IEnumerator TheResearchersPanel_AStudyYes_ThenEndTheVisit_MakeTheirSurveysPending_PressedForReal()
        {
            _readout = new GameObject("DevDeviceTools").AddComponent<FrameTimeReadout>();
            _readout.Secrets = new MemorySecretStore();
            _readout.Mount(UnityEngine.Object.FindAnyObjectByType<UIDocument>().panelSettings);
            _readout.ToggleSettings();
            yield return null;
            yield return null;
            var panel = _readout.Settings;
            var surveys = panel.Surveys;
            surveys.Refresh();
            Assert.AreEqual("Surveys: none pending", surveys.Status.text);

            yield return Tap(panel.ConsentYesButton);
            var run = AppFeedback.Surveys.Current;
            Assert.AreEqual(("context", SurveyPlanRule.Before), (run.Run, run.Moment), "a study Yes: the surveys before the visit");
            surveys.Refresh();
            Assert.AreEqual("Surveys: context (before the visit) - question 1 of 5", surveys.Status.text);
            yield return Capture("feedback_panel_before");

            AnswerAll(run, "tourist", "25_39", "yes", "family", "no");
            Assert.IsNull(AppFeedback.Surveys.Next(), "the empty knowledge check is skipped: the moment is done");
            surveys.Refresh();
            Assert.AreEqual("Surveys before the visit: done", surveys.Status.text);

            yield return Tap(surveys.EndVisitButton);
            run = AppFeedback.Surveys.Current;
            Assert.AreEqual(("opinion", SurveyPlanRule.After), (run.Run, run.Moment), "End the visit: the surveys after it");
            Assert.AreEqual("Surveys: opinion (after the visit) - question 1 of 2", surveys.Status.text);
            yield return Capture("feedback_panel_after");
            using (new CardTestInput.FixedGameViewSize(1280, 800))
            {
                yield return null;
                yield return null;
                yield return Capture("feedback_panel_tablet_landscape");
            }
        }

        private static IEnumerator Tap(Button button)
        {
            Assert.AreEqual(DisplayStyle.Flex, button.resolvedStyle.display, button.name + " is shown");
            Assert.GreaterOrEqual(button.worldBound.height, 44f - 0.5f, button.name + ": a 44 pt target");
            // - scrolled into the panel's view first, as a researcher scrolls to it
            var scroll = button.GetFirstAncestorOfType<ScrollView>();
            if (scroll != null)
            {
                scroll.ScrollTo(button);
                yield return null;
                yield return null;
            }
            yield return CardTestInput.Tap(button.panel, button.worldBound.center);
            yield return null;
        }

        [UnityTest]
        public IEnumerator ATourIsRealEnd_AsksTheOpinion_OnlyOutsideStudyMode()
        {
            _tours = GuideTourHost.Of(Session);
            _tours.UseOutput(new ManualAudioOutput());
            _tours.Voice.Secrets = () => new MemorySecretStore();
            AppMetrics.Session.Answer(true);
            var painting = TourPlanRule.FirstToured(Session.Config.pois);
            var oneStep = new POIData
            {
                id = painting.id, card = painting.card,
                tour = new GuideScript { source = painting.tour.source, steps = { new GuideStep { id = "g9", act = "end",
                    text = new List<ScopeCell> { new ScopeCell("en|expert", "That was the palace.") } } } },
            };
            string before = AppFeedback.Surveys.Current?.Run;

            // - study mode: a tour's end never ends the visit
            _tours.StartTour(oneStep);
            for (float end = Time.realtimeSinceStartup + 8f; _tours.Runner.Phase != TourPhase.Ended && Time.realtimeSinceStartup < end;) yield return null;
            Assert.AreEqual(TourPhase.Ended, _tours.Runner.Phase, "precondition: the tour reached its real end");
            Assert.AreEqual(before, AppFeedback.Surveys.Current?.Run, "study mode: no opinion at a tour's end");

            // - outside study mode: the opinion is due
            StudyMode(false);
            _tours.StartTour(oneStep);
            for (float end = Time.realtimeSinceStartup + 8f; _tours.Runner.Phase != TourPhase.Ended && Time.realtimeSinceStartup < end;) yield return null;
            Assert.AreEqual(TourPhase.Ended, _tours.Runner.Phase);
            var run = AppFeedback.Surveys.Current;
            Assert.AreEqual(("opinion", SurveyPlanRule.After), (run?.Run, run?.Moment), "the opinion after a tour's real end");
            CollectionAssert.AreEqual(new[] { "opinion" }, AppFeedback.Surveys.Runs, "outside study mode the opinion alone");
        }
    }
}
