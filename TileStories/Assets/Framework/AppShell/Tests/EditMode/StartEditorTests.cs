using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Services;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // App > 1.3.2 Start on the real POI Editor window, drawn from the index's rows.
    //   - Four rows bound by `field` to app/screens.json: Show Start, Holds at least, Loading lines, Picture. Each row's name
    //     and (i) are the index's; each edit is one Undo step, marks the wall unsaved, and the record saves and reads back.
    //   - The node's other parts (Choose, Who's exploring, First pages) wait for their blocks: no live row.
    //   - Picture's list is the wall's own pictures after the framework's tile picture.
    //   - The record reaches a running app through its live applier, which leaves an app that already holds it alone.
    [Category("AppShell")]
    public class StartEditorTests
    {
        private const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;
        private const string Part = "ap:start";
        private const string ShowStart = "app.screens.start.show-start", Hold = "app.screens.start.a-later-launch-holds",
            Lines = "app.screens.start.loading-lines", Picture = "app.screens.start.picture";
        private static readonly string[] Rows = { ShowStart, Hold, Lines, Picture };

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
        }

        [TearDown]
        public void TearDown()
        {
            EditorRowDrawers.DrawnProbe = null;
            EditorRowDrawers.PickForTest = null;
            EditorPartContext.SetOpen(Part, null, false);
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
        public IEnumerator Start_DrawsItsFourRows_NamedAndHelpedByTheIndex_AndTheOtherPartsWait()
        {
            yield return OpenApp();
            Assert.IsFalse(_window.Unsaved, "drawing writes nothing");
            CollectionAssert.AreEqual(Rows, _rows.Where(r => Rows.Contains(r.Id)).Select(r => r.Id).ToList(), "the four rows, once each, in the index's order");
            foreach (string id in Rows)
            {
                var drawn = _rows.Single(r => r.Id == id);
                Assert.AreEqual((Row(id).Name, Row(id).Help), (drawn.Label, drawn.Help), id + ": the index's name and (i)");
                StringAssert.DoesNotContain("Lab", drawn.Help, id + ": its help reads true in Unity");
            }
            CollectionAssert.AreEqual(new[] { "Show Start", "Holds at least", "Loading lines", "Picture" }, Rows.Select(id => Row(id).Name).ToList());
            Assert.AreEqual(("switch", "number", "switch", "choice"),
                (_rows.Single(r => r.Id == ShowStart).Family, _rows.Single(r => r.Id == Hold).Family, _rows.Single(r => r.Id == Lines).Family,
                    _rows.Single(r => r.Id == Picture).Family), "each row's control");
            var record = Record;
            Assert.AreEqual((record.start.on ? "true" : "false", EditorRowBinding.Text(record.start.hold), record.start.lines ? "true" : "false", record.start.picture),
                (_rows.Single(r => r.Id == ShowStart).Value, _rows.Single(r => r.Id == Hold).Value, _rows.Single(r => r.Id == Lines).Value,
                    _rows.Single(r => r.Id == Picture).Value), "each shows the record's value");
            // - the hold: 0.6 to 3 seconds, by 0.2 (tolerance: the index's decimals read as floats)
            const double Exact = 1e-4;
            Assert.AreEqual(0.6, Row(Hold).Range.Min, Exact, "the hold's least");
            Assert.AreEqual(3.0, Row(Hold).Range.Max, Exact, "the hold's most");
            Assert.AreEqual(0.2, Row(Hold).Range.Step, Exact, "the hold's step");

            // - the first pages' items wait for their block (Choose and Who's exploring are M2b3's: OnboardingEditorTests)
            CollectionAssert.Contains(EditorIndex.Shared.BuiltBlocks, Node.BlockOf(Node.Parts.Single(p => p.Id == Part)));
            foreach (var part in Node.Parts.Where(p => p.Id != Part && p.Id != "ap:onb" && p.Id != "s8onb"))
            {
                Assert.IsFalse(EditorRowDispatch.HasLiveRow(EditorIndex.Shared, Node, part.Id), part.Name + ": no live row yet");
                CollectionAssert.DoesNotContain(EditorIndex.Shared.BuiltBlocks, Node.BlockOf(part), part.Name + ": its block is not built");
            }
        }

        [UnityTest]
        public IEnumerator EachRowsEdit_WritesItsField_OneUndoEach_AndTheRecordSavesAndReadsBack()
        {
            yield return OpenApp();
            string other = Record.start.picture == "" ? "images/castle_hero" : "";
            var edits = new (string Row, string Pick, Func<AppScreensSettings, string> Read)[]
            {
                (ShowStart, Record.start.on ? "false" : "true", r => r.start.on ? "true" : "false"),
                (Hold, Record.start.hold == 2f ? "1" : "2", r => EditorRowBinding.Text(r.start.hold)),
                (Lines, Record.start.lines ? "false" : "true", r => r.start.lines ? "true" : "false"),
                (Picture, other, r => r.start.picture),
            };
            string fresh = JsonUtility.ToJson(Record);
            foreach (var edit in edits)
            {
                yield return Repaint();
                Assert.IsTrue(_rows.Any(r => r.Id == edit.Row), "precondition: " + edit.Row + " is drawn");
                string before = JsonUtility.ToJson(Record);
                Assert.AreNotEqual(edit.Pick, edit.Read(Record), "precondition: the pick differs from the stored value");
                int undo = _window.UndoStepsLeft;
                Pick(edit.Row, edit.Pick);
                Assert.AreEqual(edit.Pick, edit.Read(Record), edit.Row + " writes its field");
                Assert.AreEqual(undo + 1, _window.UndoStepsLeft, edit.Row + ": one Undo step");
                Assert.IsTrue(_window.Unsaved);
                yield return _window.PressUndo();
                Assert.AreEqual(before, JsonUtility.ToJson(Record), edit.Row + ": Undo restores the record");
                yield return _window.PressRedo();
                Assert.AreEqual(edit.Pick, edit.Read(Record), edit.Row + ": Redo puts the edit back");
            }
            Assert.AreNotEqual(fresh, JsonUtility.ToJson(Record));

            // - saved and read back, as the wall's Save writes it
            string folder = Path.Combine(Path.GetFullPath("Temp"), "__StartEditorTests");
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
            try
            {
                var documents = new WallDocumentSet { Config = TestWall.LoadWithoutSwitches() };
                documents.Records[AppShellRegistrations.Screens.Id] = Record;
                var result = WallDataStore.Save(folder, documents, new SortedDictionary<string, string>(), out _);
                CollectionAssert.Contains(result.Written, AppShellRegistrations.Screens.Path, "the edited record is written");
                var again = WallDataStore.LoadRecords(folder, AppDocumentFamilies.Build()).Record(AppShellRegistrations.Screens);
                Assert.AreEqual(JsonUtility.ToJson(Record), JsonUtility.ToJson(again), "and read back the same");
            }
            finally { if (Directory.Exists(folder)) Directory.Delete(folder, true); }
        }

        [Test]
        public void ThePicturesList_IsTheFrameworksTilePicture_ThenTheWallsOwnImages()
        {
            var options = StartRows.PicturesOf("LivingRoom/CardMedia", "Assets/Apps/LivingRoom");
            Assert.AreEqual(("", StartRows.StockName), (options[0].Key, options[0].Name), "first: the framework's tile picture (the empty value)");
            CollectionAssert.Contains(options.Select(o => o.Key).ToList(), "images/lisbon_1755", "the wall's own pictures, by their path under its media folder");
            Assert.AreEqual("lisbon_1755", options.Single(o => o.Key == "images/lisbon_1755").Name, "named by its file");
            Assert.IsTrue(options.Skip(1).All(o => o.Key.StartsWith("images/", StringComparison.Ordinal)), "only the images folder");
            CollectionAssert.AreEqual(options.Skip(1).Select(o => o.Key).OrderBy(k => k, StringComparer.Ordinal).ToList(), options.Skip(1).Select(o => o.Key).ToList(), "in order");
            Assert.AreEqual(1, StartRows.PicturesOf("", "Assets/Apps/LivingRoom").Count, "a wall with no media folder: the stock picture alone");
            Assert.AreEqual(1, StartRows.PicturesOf("LivingRoom/CardMedia", "Assets/Apps/NoSuchApp").Count);
        }

        [Test]
        public void TheScreensRecord_HasItsLiveApplier_WhichLeavesAnAppThatHoldsTheRecordAlone()
        {
            var screens = new LivePlayModeScreensApplier();
            CollectionAssert.AreEqual(new[] { AppShellRegistrations.Screens.Id }, screens.Families.ToList(), "it reads the screens family");
            var documents = new WallDocumentSet { Config = new WallConfigData() };
            var record = documents.Record(AppShellRegistrations.Screens);
            var kept = LivePlayModeConfigPush.Records;
            try
            {
                LivePlayModeConfigPush.Records = documents;
                string before = screens.Fingerprint(documents.Config);
                Assert.IsFalse(LivePlayModeScreensApplier.Differs(record, new AppScreensSettings()), "a fresh record is what a fresh app holds: the first push of a run brings no Start back");
                record.start.hold = 3;
                Assert.AreNotEqual(before, screens.Fingerprint(documents.Config), "an edit of the record moves the fingerprint");
                Assert.IsTrue(LivePlayModeScreensApplier.Differs(record, new AppScreensSettings()), "and the app is told");
                foreach (var edit in new Action<AppScreensSettings>[] { r => r.start.on = false, r => r.start.lines = false, r => r.start.picture = "images/x" })
                {
                    var edited = new AppScreensSettings();
                    edit(edited);
                    Assert.IsTrue(LivePlayModeScreensApplier.Differs(edited, new AppScreensSettings()), "each of Start's rows moves it");
                }
                // - no app runs (Edit Mode): the push is a no-op, never an error
                Assert.DoesNotThrow(() => screens.Apply(null, documents.Config));
            }
            finally { LivePlayModeConfigPush.Records = kept; }
        }
    }
}
