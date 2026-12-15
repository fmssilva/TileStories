using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Services;
using TileStories.Tests;

namespace TileStories.Editor.Tests
{
    // App > 1.3.2 › Onboarding on the real POI Editor window, drawn from the index's rows (M2b3).
    //   - Five rows bound by `field` to app/screens.json: Layout, Ask the style, How long · Where to ask, Interests · Where to ask,
    //     Who's exploring · Where to ask. Each row's name and (i) are the index's; each edit is one Undo step and writes its field.
    //   - The two item lists (the questions, the quick icons) are dimmed: planned, M2b4.
    [Category("AppShell")]
    public class OnboardingEditorTests
    {
        private const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;
        private const string Part = "ap:onb", WhoPart = "s8onb";
        private const string Layout = "app.screens.onboarding.quick-icons-layout", Style = "app.screens.onboarding.ask-the-style",
            Length = "app.screens.onboarding.how-long-where-to-ask", Interests = "app.screens.onboarding.interests-where-to-ask",
            Who = "app.screens.onboarding.who-s-exploring-where-to-ask";
        private const string Questions = "app.screens.onboarding.questions", Quick = "app.screens.onboarding.quick-icons";
        private static readonly string[] Rows = { Layout, Style, Length, Interests, Who };

        private PoiEditorWindowHost _window;
        private readonly List<(string Id, string Family, string Label, string Help, string Value)> _rows = new List<(string, string, string, string, string)>();

        private static EditorIndex.Node Node => EditorIndex.Shared.AllNodes().Single(n => n.Id == "app.screens.start-and-first-run");
        private static EditorIndex.Row Row(string id) => EditorIndex.AllRows(Node.Rows).Single(r => r.Id == id);
        private IEditorPartHost PartHost => (IEditorPartHost)typeof(POIEditorToolWindow).GetProperty("HostOfParts", Instance).GetValue(_window.Editor);
        private AppScreensSettings Record => PartHost.Record(AppShellRegistrations.Screens);

        [SetUp]
        public void SetUp()
        {
            EditorRowDrawers.DrawnProbe = (id, family, label, help, value) => _rows.Add((id, family, label, help, value));
            EditorPartContext.SetOpen(Part, null, true);
            EditorPartContext.SetOpen(WhoPart, null, true);
            EditorPartContext.SetOpen(Part, "app.screens.onboarding", true);
            EditorPartContext.SetOpen(WhoPart, "app.screens.onboarding", true);
        }

        [TearDown]
        public void TearDown()
        {
            EditorRowDrawers.DrawnProbe = null;
            EditorRowDrawers.PickForTest = null;
            EditorPartContext.SetOpen(Part, null, false);
            EditorPartContext.SetOpen(WhoPart, null, false);
            EditorPartContext.SetOpen(Part, "app.screens.onboarding", false);
            EditorPartContext.SetOpen(WhoPart, "app.screens.onboarding", false);
            _window?.Close();
            _window = null;
        }

        private IEnumerator OpenApp()
        {
            _window = new PoiEditorWindowHost(TestWall.Load(), "_showGlobalMarker");
            _window.SetWindowField("_selectedTab", "app");
            yield return Repaint();
        }

        private IEnumerator Repaint()
        {
            yield return _window.WaitForRepaint();
            _rows.Clear();
            _window.PaintNow();
        }

        private void Pick(string rowId, string value)
        {
            EditorRowDrawers.PickForTest = (row, shown) => row.Id == rowId ? value : null;
            _window.Send(new Event { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPick" });
            EditorRowDrawers.PickForTest = null;
        }

        [UnityTest]
        public IEnumerator Onboarding_DrawsItsFiveRows_NamedAndHelpedByTheIndex_AndTheTwoListsArePlannedForM2b4()
        {
            yield return OpenApp();
            Assert.IsFalse(_window.Unsaved, "drawing writes nothing");
            CollectionAssert.AreEqual(Rows, _rows.Where(r => Rows.Contains(r.Id)).Select(r => r.Id).Distinct().ToList(), "the five rows, in the index's order");
            foreach (string id in Rows)
            {
                var drawn = _rows.First(r => r.Id == id);
                Assert.AreEqual((Row(id).Name, Row(id).Help), (drawn.Label, drawn.Help), id + ": the index's name and (i)");
                StringAssert.DoesNotContain("Lab", drawn.Help, id + ": its help reads true in Unity");
            }
            Assert.AreEqual("switch", _rows.First(r => r.Id == Style).Family, "Ask the style: a switch");
            foreach (string id in new[] { Layout, Length, Interests, Who }) Assert.AreEqual("choice", _rows.First(r => r.Id == id).Family, id);
            foreach (string id in new[] { Questions, Quick })
            {
                var line = _rows.FirstOrDefault(r => r.Id == id);
                Assert.AreEqual("planned", line.Family, id + ": dimmed");
                StringAssert.Contains("M2b4", line.Label, id + ": planned, M2b4");
            }
        }

        [UnityTest]
        public IEnumerator EachRowsEdit_WritesItsField_OneUndoEach()
        {
            yield return OpenApp();
            var edits = new (string Row, string Pick, System.Func<AppScreensSettings, string> Read)[]
            {
                (Layout, "each", r => r.onboarding.layout),
                (Style, "false", r => r.onboarding.askStyle ? "true" : "false"),
                (Length, "start", r => r.onboarding.askLength),
                (Interests, "never", r => r.onboarding.askInterests),
                (Who, "card", r => r.onboarding.askAudience),
            };
            foreach (var edit in edits)
            {
                yield return Repaint();
                Assert.IsTrue(_rows.Any(r => r.Id == edit.Row), "precondition: " + edit.Row + " is drawn");
                Assert.AreNotEqual(edit.Pick, edit.Read(Record), "precondition: the pick differs from the stored value");
                string before = JsonUtility.ToJson(Record);
                int undo = _window.UndoStepsLeft;
                Pick(edit.Row, edit.Pick);
                Assert.AreEqual(edit.Pick, edit.Read(Record), edit.Row + " writes its field");
                Assert.AreEqual(undo + 1, _window.UndoStepsLeft, edit.Row + ": one Undo step");
                yield return _window.PressUndo();
                Assert.AreEqual(before, JsonUtility.ToJson(Record), edit.Row + ": Undo restores the record");
            }
        }
    }
}
