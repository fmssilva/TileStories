using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Feedback;
using TileStories.Services;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // Feedback's records and their readers, the warnings and the study sheet tool.
    // The two families saved and read back, LivingRoom's files, AppConsent fed from the record,
    // the opinion's moment, the visit's questionnaire set, the warnings, the study sheet tool over real session files.
    [Category("Feedback")]
    public class FeedbackSettingsTests
    {
        private static readonly string LivingRoomData = "Assets/Apps/LivingRoom/Data";
        private string _root;

        [SetUp]
        public void SetUp() => _root = Path.Combine(Path.GetTempPath(), "ts_feedback_" + Guid.NewGuid().ToString("N"));

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_root)) Directory.Delete(_root, true);
            AppFeedbackHost.ResetStaticState();
            AppConsent.ResetStaticState();
        }

        private static WallDocumentSet LivingRoom() => WallDataStore.LoadRecords(LivingRoomData, AppDocumentFamilies.Build());

        [Test]
        public void TheTwoFamilies_AreComposed_SaveAndReadBack_AndLivingRoomShipsItsFiles()
        {
            var families = AppDocumentFamilies.Build();
            Assert.AreEqual(("app/feedback.json", WallDocumentScope.App), (families.All.Single(f => f.Id == "app.feedback").Path, FeedbackRegistrations.App.Scope));
            Assert.AreEqual(("feedback.json", WallDocumentScope.Wall), (families.All.Single(f => f.Id == "feedback").Path, FeedbackRegistrations.Wall.Scope));

            var shipped = LivingRoom();
            var app = shipped.Record(FeedbackRegistrations.App);
            var wall = shipped.Record(FeedbackRegistrations.Wall);
            CollectionAssert.AreEqual(new[] { "relevant", "fav", "confusing", "recommend" }, app.exit.items.Select(i => i.id), "exit item 1 (satisfaction) dropped");
            CollectionAssert.AreEqual(new[] { "visitor", "age", "first", "group", "interest" }, app.context.items.Select(i => i.id));
            Assert.AreEqual("Are you a tourist or a local resident?", WordCellRule.Cell(app.context.items[0].text, "en", ""));
            Assert.AreEqual("", WordCellRule.Cell(app.context.items[0].text, "pt", ""), "PT left empty (a draft), never invented");
            Assert.AreEqual((false, true, FeedbackAsk.Any, AdaptationAssign.Researcher), (app.study, app.metrics, app.ask, app.assign), "the framework's defaults stand");
            Assert.AreEqual((0, QuestionnaireScoring.Knowledge), (wall.know.items.Count, wall.know.scoring), "LivingRoom ships its knowledge set empty");

            // - edited, saved through the store and read back the same
            app.study = true;
            app.ages.study = 16;
            app.plan.after.Remove("exit");
            wall.know.items.Add(new QuestionnaireItem { id = "year", type = QuestionnaireItemType.TrueFalse, correct = "true", not_sure = true });
            var documents = new WallDocumentSet { Config = TestWall.LoadWithoutSwitches() };
            documents.Records[FeedbackRegistrations.App.Id] = app;
            documents.Records[FeedbackRegistrations.Wall.Id] = wall;
            var result = WallDataStore.Save(_root, documents, new SortedDictionary<string, string>(), out _);
            CollectionAssert.IsSubsetOf(new[] { FeedbackRegistrations.App.Path, FeedbackRegistrations.Wall.Path }, result.Written);
            var again = WallDataStore.LoadRecords(_root, families);
            Assert.AreEqual(JsonUtility.ToJson(app), JsonUtility.ToJson(again.Record(FeedbackRegistrations.App)));
            Assert.AreEqual(JsonUtility.ToJson(wall), JsonUtility.ToJson(again.Record(FeedbackRegistrations.Wall)));
        }

        [Test]
        public void AppConsent_IsFedFromTheRecord_AndTheHostFeedsItAtAWallsLoad()
        {
            var record = new AppFeedbackSettings { metrics = false, study = true, ages = new FeedbackAges { study = 16, metrics = 14 }, assign = AdaptationAssign.Auto };
            AppConsent.Use(record);
            Assert.AreEqual((false, true, 16, 14, true), (AppConsent.MetricsOn, AppConsent.StudyOn, AppConsent.StudyAge, AppConsent.MetricsAge, AppConsent.AdaptationAuto));
            Assert.AreEqual(16, AppConsent.AloneAge, "study mode: the study's age");
            AppConsent.Use(null);
            Assert.AreEqual((true, false, 18, 13, false), (AppConsent.MetricsOn, AppConsent.StudyOn, AppConsent.StudyAge, AppConsent.MetricsAge, AppConsent.AdaptationAuto),
                "no record: the record's own defaults");

            AppFeedbackHost.Use(record, null, resume: false);
            Assert.AreEqual((true, 16), (AppConsent.StudyOn, AppConsent.StudyAge), "the host's records feed the port");
            Assert.AreSame(record, AppFeedbackHost.App);
            Assert.AreEqual(QuestionnaireScoring.Knowledge, AppFeedbackHost.Wall.know.scoring, "no wall record: the defaults");
        }

        [Test]
        public void OpinionAskRule_TheAuthorsMoment_ARealEnd_OnceAVisit_NeverInStudyMode()
        {
            Assert.IsTrue(OpinionAskRule.Due(FeedbackAsk.Any, false, false, tourEnd: true, routeEnd: false), "a tour's end");
            Assert.IsTrue(OpinionAskRule.Due(FeedbackAsk.Any, false, false, false, true), "a route's end");
            Assert.IsFalse(OpinionAskRule.Due(FeedbackAsk.Any, false, false, false, false), "no end");
            Assert.IsFalse(OpinionAskRule.Due(FeedbackAsk.Route, false, false, true, false), "route only: a tour's end is not one");
            Assert.IsTrue(OpinionAskRule.Due(FeedbackAsk.Route, false, false, false, true));
            Assert.IsFalse(OpinionAskRule.Due(FeedbackAsk.Never, false, false, true, true), "never");
            Assert.IsFalse(OpinionAskRule.Due(FeedbackAsk.Any, false, true, true, false), "once a visit");
            Assert.IsFalse(OpinionAskRule.Due(FeedbackAsk.Any, true, false, true, true), "study mode: only the researcher ends the visit");
        }

        [Test]
        public void TheVisitsSet_SusAndUeqsByTheAppsSwitches_TheAuthoredOnesByTheirOwn_ThePlanSkipsOffAndEmpty_TheRecordsUnchanged()
        {
            var standard = StandardInstruments.Build(WordFileSet.Load().Read());
            var shipped = LivingRoom();
            var app = shipped.Record(FeedbackRegistrations.App);
            var wall = shipped.Record(FeedbackRegistrations.Wall);
            var set = SurveySetRule.Of(standard, app, wall);
            CollectionAssert.AreEqual(new[] { "opinion", "sus", "ueqs", "exit", "context", "know" }, set.Select(q => q.id));
            CollectionAssert.AreEqual(new[] { "opinion", "sus", "ueqs", "exit" }, SurveyPlanRule.Runs(app.plan, SurveyPlanRule.After, true, set).Select(r => r.Run),
                "after the visit: the empty knowledge check is skipped");
            CollectionAssert.AreEqual(new[] { "context" }, SurveyPlanRule.Runs(app.plan, SurveyPlanRule.Before, true, set).Select(r => r.Run));

            app.ueqs = false;
            app.exit.on = false;
            set = SurveySetRule.Of(standard, app, wall);
            CollectionAssert.AreEqual(new[] { "opinion", "sus" }, SurveyPlanRule.Runs(app.plan, SurveyPlanRule.After, true, set).Select(r => r.Run), "Off: never asked");
            Assert.IsTrue(standard.Single(q => q.id == "ueqs").on, "the framework's built UEQ-S is never switched in place");
            CollectionAssert.AreEqual(new[] { "opinion" }, SurveyPlanRule.Runs(app.plan, SurveyPlanRule.After, false, set).Select(r => r.Run), "outside study mode: the opinion alone");
            app.sus = false;
            CollectionAssert.AreEqual(new[] { "opinion" }, SurveyPlanRule.Runs(app.plan, SurveyPlanRule.After, true, SurveySetRule.Of(standard, app, wall)).Select(r => r.Run),
                "SUS Off by the app's switch");

            var unnamed = new WallFeedbackSettings { know = new Questionnaire { items = { new QuestionnaireItem { id = "a", type = QuestionnaireItemType.TrueFalse } } } };
            var know = SurveySetRule.Of(standard, app, unnamed).Single(q => q.id == "know");
            Assert.AreEqual(QuestionnaireScoring.Knowledge, know.scoring, "the knowledge check always scores as one");
            Assert.AreEqual(("", QuestionnaireScoring.None), (unnamed.know.id, unnamed.know.scoring), "the wall's record is not changed");
        }

        [Test]
        public void TheWarnings_NoKnowledgeItems_AndEachLanguageADraftIsIn()
        {
            var documents = LivingRoom();
            var findings = new List<WallDataFinding>();
            new WallFeedbackDocumentRules().Validate(documents, ValidationMoment.Load, findings);
            new AppFeedbackDocumentRules().Validate(documents, ValidationMoment.Build, findings);
            var lines = findings.Select(f => f.File + ": " + f.Message).ToList();
            Assert.IsTrue(findings.All(f => !f.IsError), "warnings only, never a block (even at build)");
            CollectionAssert.Contains(lines, "feedback.json: " + FeedbackDocumentLines.NoKnowledgeItems);
            CollectionAssert.Contains(lines, "app/feedback.json: Exit survey: EN is a draft (1 of 4 questions without their words: 1)");
            CollectionAssert.Contains(lines, "app/feedback.json: Context questions: PT is a draft (5 of 5 questions without their words: 1, 2, 3, 4, 5)");
            Assert.AreEqual(4, findings.Count, lines.Count + ": " + string.Join(" | ", lines));

            // - a choice whose option has no words is a draft too; a full item is not
            var q = new Questionnaire { id = "exit", items = { new QuestionnaireItem { id = "c", type = QuestionnaireItemType.Choice,
                text = { new ScopeCell("en", "Q") }, options = { new ChoiceOption { id = "o1", text = { new ScopeCell("en", "A") } }, new ChoiceOption { id = "o2" } } } } };
            CollectionAssert.AreEqual(new[] { "c" }, SurveyWordsRule.Missing(q, "en"));
            q.items[0].options[1].text.Add(new ScopeCell("en", "B"));
            CollectionAssert.IsEmpty(SurveyWordsRule.Missing(q, "en"));
        }

        [Test]
        public void TheStudySheetTool_OneRowPerSessionFile_InTheFolder_BrokenLinesSkipped()
        {
            var store = new MemoryCardStateStore();
            int r = 0;
            var session = new StudySession(() => store, () => _root, AppMetricEvents.Build(), "1.0.0", 7, null, () => (r++ * 7 % 31) / 31.0) { StudyMode = () => true };
            var standard = StandardInstruments.Build(WordFileSet.Load().Read());
            var app = new AppFeedbackSettings();
            var set = SurveySetRule.Of(standard, app, null);
            // - two visitors: a Yes, the opinion's stars, then New visitor's end of the session
            for (int v = 0; v < 2; v++)
            {
                session.Answer(true);
                var flow = new SurveyFlow(() => set, () => app.plan, () => true, session.SessionFileText, (f, e, w, t) => session.Log(f, e, w, text: t));
                var run = flow.Start(SurveyPlanRule.After);
                Assert.AreEqual("opinion", run.Run);
                Assert.IsTrue(run.Answer((4 + v).ToString()));
                session.End("new visitor");
                store = new MemoryCardStateStore();
            }
            string folder = session.Sink.Folder;
            var files = Directory.GetFiles(folder, "tilestories-session-*.jsonl");
            Assert.AreEqual(2, files.Length, "precondition: two session files");
            File.AppendAllText(files[0], "{broken\n");

            var result = StudySheetTool.Write(folder, app.plan, set);
            Assert.AreEqual((Path.Combine(folder, StudySheetTool.FileName), 2, 2, 1), (result.Path, result.Rows, result.Files, result.Broken));
            StringAssert.StartsWith("2 rows from 2 session files (1 broken lines skipped) -> ", result.Line);
            var csv = File.ReadAllText(result.Path).Split('\n');
            Assert.AreEqual(3, csv.Length, "the header and one row per file");
            var header = csv[0].Split(',').ToList();
            Assert.AreEqual(StudySheetRule.Columns(app.plan, set), header);
            CollectionAssert.AreEquivalent(new[] { "4", "5" }, csv.Skip(1).Select(l => l.Split(',')[header.IndexOf("opinion.stars")]), "each visitor's own answer");
            Assert.AreEqual(0xEF == File.ReadAllBytes(result.Path)[0], false, "UTF-8 without a byte-order mark");

            var empty = StudySheetTool.Write(Path.Combine(_root, "none"), app.plan, set);
            Assert.AreEqual(0, empty.Files);
            StringAssert.StartsWith("No session file in ", empty.Line);
            Assert.IsFalse(File.Exists(empty.Path), "no file: nothing written");
        }
    }
}
