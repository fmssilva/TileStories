using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Data;
using TileStories.Feedback;
using TileStories.Services;
using TileStories.Tests;

namespace TileStories.Editor.Tests
{
    // Feedback's Editor rows in the REAL POI Editor window, one real click per control.
    // The bound rows picked (one Undo each), and
    // one real click per control family of the hand rows (a moment, an order, a switch, a new question, its type, its words, an option
    // added and removed, a question removed, the right answer, the study sheet's button over a temp folder), each one Undo step.
    [Category("Feedback")]
    public class FeedbackEditorTests
    {
        private const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;
        private const string Part = "ap:feedback", Surveys = FeedbackRows.SurveysRow, KnowPart = "wall:knowledge";

        private PoiEditorWindowHost _window;
        private readonly List<string> _opened = new List<string>();
        private readonly HashSet<string> _drawn = new HashSet<string>();
        private string _temp;

        private IEditorPartHost PartHost => (IEditorPartHost)typeof(POIEditorToolWindow).GetProperty("HostOfParts", Instance).GetValue(_window.Editor);
        private AppFeedbackSettings App => PartHost.Record(FeedbackRegistrations.App);
        private WallFeedbackSettings Wall => PartHost.Record(FeedbackRegistrations.Wall);
        private static string Key(string list, string id, string control) => "list:" + list + "|" + id + "|" + control + "#0";

        [SetUp]
        public void SetUp()
        {
            EditorRowDrawers.DrawnProbe = (id, family, label, help, value) => _drawn.Add(id + "|" + family);
            Open(Part, null);
            Open(KnowPart, null);
            Open(Part, "app.feedback.ages");
        }

        [TearDown]
        public void TearDown()
        {
            EditorRowDrawers.DrawnProbe = null;
            EditorRowDrawers.PickForTest = null;
            FeedbackRows.PickFolder = EditorFilePicker.PickFolder;
            foreach (string k in _opened) EditorPartContext.SetOpen(k.Split('\n')[0], k.Split('\n')[1] == "" ? null : k.Split('\n')[1], false);
            _opened.Clear();
            _window?.Close();
            _window = null;
            if (_temp != null && Directory.Exists(_temp)) Directory.Delete(_temp, true);
        }

        private void Open(string part, string key)
        {
            EditorPartContext.SetOpen(part, key, true);
            _opened.Add(part + "\n" + (key ?? ""));
        }

        private IEnumerator OpenTab(string tab)
        {
            _window = new PoiEditorWindowHost(TestWall.Load(), "_showGlobalMarker");
            _window.SetWindowField("_selectedTab", tab);
            yield return Repaint();
        }

        private IEnumerator Repaint()
        {
            yield return _window.WaitForRepaint();
            _drawn.Clear();
            _window.PaintNow();
        }

        private IEnumerator Click(string probeKey)
        {
            yield return _window.ScrollTo(probeKey);
            _window.Click(probeKey);
            yield return Repaint();
        }

        // One edit: the act, then its effect, exactly one Undo step, and Undo puts the record back
        private IEnumerator OneStep(string what, Func<IEnumerator> act, Func<bool> done, Func<string> record)
        {
            string before = record();
            int undo = _window.UndoStepsLeft;
            yield return act();
            Assert.IsTrue(done(), what + ": its effect");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, what + ": one Undo step");
            yield return _window.PressUndo();
            Assert.AreEqual(before, record(), what + ": Undo puts the record back");
            yield return _window.PressRedo();
            Assert.IsTrue(done(), what + ": Redo puts it back");
            yield return Repaint();
        }

        private void Pick(string rowId, string value)
        {
            EditorRowDrawers.PickForTest = (row, shown) => row.Id == rowId ? value : null;
            _window.Send(new Event { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPick" });
            EditorRowDrawers.PickForTest = null;
        }

        [UnityTest]
        public IEnumerator TheBoundRows_EachPickWritesItsField_OneUndoEach()
        {
            yield return OpenTab("app");
            string Json() => JsonUtility.ToJson(App);
            var picks = new (string Row, string Value, Func<bool> Done)[]
            {
                ("app.feedback.ask-for-an-opinion", "never", () => App.ask == FeedbackAsk.Never),
                ("app.feedback.study-mode", "true", () => App.study),
                ("app.feedback.automatic-metrics", "false", () => !App.metrics),
                ("app.feedback.adaptation", "auto", () => App.assign == AdaptationAssign.Auto),
                ("app.feedback.ages.study", "16", () => App.ages.study == 16),
                ("app.feedback.ages.metrics", "15", () => App.ages.metrics == 15),
            };
            foreach (var p in picks)
            {
                Assert.IsTrue(_drawn.Any(d => d.StartsWith(p.Row + "|") && !d.EndsWith("|planned")), "precondition: " + p.Row + " is drawn live");
                yield return OneStep(p.Row, () => { Pick(p.Row, p.Value); return Repaint(); }, p.Done, Json);
            }
            Assert.IsTrue(_drawn.Contains("app.feedback.where-messages-go|planned"), "a row of a later block stays one dimmed line");
        }

        [UnityTest]
        public IEnumerator TheSurveys_AQuestionsControls_ThenItsMomentOrderAndOn_ThroughRealClicks_OneUndoEach()
        {
            Open(Part, "surveys/exit");
            Open(Part, "surveys/sus");
            Open(Part, Surveys + ":exit/q1");
            yield return OpenTab("app");
            string Json() => JsonUtility.ToJson(App);
            Assert.AreEqual("know,opinion,sus,ueqs,exit", string.Join(",", App.plan.after), "precondition: the framework's plan");

            // - a question added, then its controls
            string list = Surveys + ":exit";
            int count = App.exit.items.Count, undo = _window.UndoStepsLeft;
            yield return _window.ReplaceText(Key(list, "", "new-id"), "q1");
            yield return Click(Key(list, "", "add"));
            Assert.AreEqual((count + 1, "q1", QuestionnaireItemType.Choice), (App.exit.items.Count, App.exit.items.Last().id, App.exit.items.Last().type), "Add: a new choice, last");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "Add: one Undo step");
            QuestionnaireItem Q1() => App.exit.items.Single(i => i.id == "q1");
            yield return OneStep("type: a scale", () => Click(Key(list, "q1", "type:scale")), () => Q1().type == QuestionnaireItemType.Scale && Q1().points == 5, Json);
            yield return OneStep("points: 7", () => Click(Key(list, "q1", "points:7")), () => Q1().points == 7, Json);
            yield return OneStep("its words", () => _window.ReplaceText(Key(list, "q1", "text"), "How relevant was it?"),
                () => WordCellRule.Cell(Q1().text, "en", "") == "How relevant was it?", Json);
            yield return OneStep("type: a choice", () => Click(Key(list, "q1", "type:choice")), () => Q1().type == QuestionnaireItemType.Choice, Json);
            yield return OneStep("an option", () => Click(Key(list, "q1", "add-option")), () => Q1().options.Single().id == "o1", Json);
            yield return OneStep("the option removed", () => Click(Key(list, "q1/o1", "remove")), () => Q1().options.Count == 0, Json);
            yield return OneStep("needs an answer: off", () => Click(Key(list, "q1", "required")), () => !Q1().required, Json);
            yield return OneStep("the question removed", () => Click(Key(list, "q1", "remove")), () => App.exit.items.Count == count, Json);

            // - its moment, its order, a standard one switched off
            yield return OneStep("moment: not asked", () => Click(Key(Surveys, "exit", "moment:")), () => !App.plan.after.Contains("exit") && !App.plan.before.Contains("exit"), Json);
            yield return OneStep("moment: before", () => Click(Key(Surveys, "exit", "moment:before")), () => App.plan.before.Last() == "exit", Json);
            yield return OneStep("move earlier", () => Click(Key(Surveys, "exit", "earlier")), () => string.Join(",", App.plan.before) == "context,exit,know", Json);
            yield return OneStep("SUS Off", () => Click(Key(Surveys, "sus", "on")), () => !App.sus, Json);

        }

        [UnityTest]
        public IEnumerator TheKnowledgeCheck_OnTheWallsQuestions_AQuestionItsTypeAndItsRightAnswer_OneUndoEach()
        {
            Open(KnowPart, FeedbackRows.KnowledgeRow + "/year");
            yield return OpenTab("places");
            string Json() => JsonUtility.ToJson(Wall);
            string list = FeedbackRows.KnowledgeRow;
            Assert.IsTrue(_window.ScreenRects.ContainsKey(Key(list, "", "new-id")), "precondition: 3.1.6's Knowledge check is drawn on the Places tab");
            yield return _window.ReplaceText(Key(list, "", "new-id"), "year");
            yield return Click(Key(list, "", "add"));
            Assert.AreEqual(("year", true), (Wall.know.items.Single().id, Wall.know.items.Single().not_sure), "a knowledge item offers Not sure");
            yield return OneStep("type: true or false", () => Click(Key(list, "year", "type:truefalse")), () => Wall.know.items[0].type == QuestionnaireItemType.TrueFalse, Json);
            yield return OneStep("the right one: true", () => Click(Key(list, "year", "correct:true")), () => Wall.know.items[0].correct == "true", Json);
            yield return OneStep("its words after the visit", () => _window.ReplaceText(Key(list, "year", "text-after"), "Was it built before 1755?"),
                () => WordCellRule.Cell(Wall.know.items[0].text_after, "en", "") == "Was it built before 1755?", Json);
            yield return OneStep("not sure: off", () => Click(Key(list, "year", "not-sure")), () => !Wall.know.items[0].not_sure, Json);
        }

        [UnityTest]
        public IEnumerator TheStudySheetsButton_WritesTheSheetInThePickedFolder_AndSaysSo()
        {
            _temp = Path.Combine(Path.GetTempPath(), "ts_sheet_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_temp);
            File.WriteAllText(Path.Combine(_temp, SessionLineRule.FileName("abc-123")),
                "{\"v\":1,\"id\":\"v-aaaa\",\"session\":\"abc-123\",\"t\":\"2026-12-05T10:00:00.000Z\",\"ev\":\"answer\",\"feature\":\"sus\",\"what\":\"80\"}\n");
            FeedbackRows.PickFolder = (title, start) => _temp;
            yield return OpenTab("app");
            int undo = _window.UndoStepsLeft;
            yield return _window.ScrollTo("The study sheet");
            _window.Click("The study sheet");
            yield return Repaint();
            string sheet = Path.Combine(_temp, StudySheetTool.FileName);
            FileAssert.Exists(sheet);
            var lines = File.ReadAllText(sheet).Split('\n');
            Assert.AreEqual(2, lines.Length, "the header and the one session's row");
            Assert.AreEqual("80", lines[1].Split(',')[lines[0].Split(',').ToList().IndexOf("sus")]);
            Assert.AreEqual(undo, _window.UndoStepsLeft, "making the sheet changes no wall data");
        }
    }
}
