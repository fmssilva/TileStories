// The 1.2.4 Icons rows on the real POI Editor window.
// Colour: one choice per Style, a click writes only the scoped Style; labels: a box and a Label per function; each click one Undo step,
// app/icons.json saves and reads back, no file = the defaults; the live applier carries it to a running app.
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
    [Category("Services")]
    public class IconColourEditorTests
    {
        private const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;
        private const string Part = "ap:icons", RowId = "app.design-system.elements.icon-colour";

        private PoiEditorWindowHost _window;
        private readonly List<(string Id, string Family, string Label, string Help, string Value)> _rows = new List<(string, string, string, string, string)>();

        private static EditorIndex.Row Row => EditorIndex.Shared.AllNodes().SelectMany(n => EditorIndex.AllRows(n.Rows)).Single(r => r.Id == RowId);
        private IEditorPartHost PartHost => (IEditorPartHost)typeof(POIEditorToolWindow).GetProperty("HostOfParts", Instance).GetValue(_window.Editor);
        private AppIconsSettings Record => PartHost.Record(AppShellRegistrations.Icons);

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

        private IEnumerator Open(string theme)
        {
            _window = new PoiEditorWindowHost(TestWall.Load(), "_showGlobalMarker");
            _window.SetWindowField("_selectedTab", "app");
            _window.SetWindowField("_scope", new ScopeOptions(theme: theme, mode: "light"));
            yield return Repaint();
        }

        private IEnumerator Repaint()
        {
            yield return _window.WaitForRepaint();
            _rows.Clear();
            _window.PaintNow();
        }

        private void Pick(string value)
        {
            EditorRowDrawers.PickForTest = (row, shown) => row.Id == RowId ? value : null;
            _window.Send(new Event { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPick" });
            EditorRowDrawers.PickForTest = null;
        }

        [UnityTest]
        public IEnumerator TheRow_IsDrawnPerStyle_WithTheIndexsNameAndHelp_AndShowsTheStylesDefault()
        {
            foreach (var (theme, shown) in new[] { (AppIconsSettings.Premium, AppIconsSettings.Line), (AppIconsSettings.Playful, AppIconsSettings.Colour) })
            {
                yield return Open(theme);
                Assert.IsFalse(_window.Unsaved, "drawing writes nothing");
                var drawn = _rows.SingleOrDefault(r => r.Id == RowId);
                Assert.IsNotNull(drawn.Id, theme + ": the row is drawn in 1.2.4 > Icons");
                Assert.AreEqual(("Use icon colour", Row.Help, "choice"), (drawn.Label, drawn.Help, drawn.Family), "the index's name, (i) and control");
                Assert.AreEqual(shown, drawn.Value, theme + ": its default");
                _window.Close();
                _window = null;
            }
        }

        [UnityTest]
        public IEnumerator AClick_WritesOnlyTheScopedStyle_OneUndo_AndTheFileRoundTrips()
        {
            yield return Open(AppIconsSettings.Premium);
            Assert.AreEqual((false, true), (Record.ColourOn(AppIconsSettings.Premium), Record.ColourOn(AppIconsSettings.Playful)), "precondition: the defaults");
            string before = JsonUtility.ToJson(Record);
            int undo = _window.UndoStepsLeft;
            Pick(AppIconsSettings.Colour);
            Assert.AreEqual((true, true), (Record.ColourOn(AppIconsSettings.Premium), Record.ColourOn(AppIconsSettings.Playful)), "Premium turns colour on, Playful keeps its own");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");
            Assert.IsTrue(_window.Unsaved);
            yield return _window.PressUndo();
            Assert.AreEqual(before, JsonUtility.ToJson(Record), "Undo restores the record");
            yield return _window.PressRedo();
            Assert.IsTrue(Record.ColourOn(AppIconsSettings.Premium), "Redo puts it back");

            _window.SetWindowField("_scope", new ScopeOptions(theme: AppIconsSettings.Playful, mode: "light"));
            yield return Repaint();
            Pick(AppIconsSettings.Line);
            Assert.AreEqual((true, false), (Record.ColourOn(AppIconsSettings.Premium), Record.ColourOn(AppIconsSettings.Playful)), "Playful turns it off, Premium keeps its pick");

            string folder = Path.Combine(Path.GetFullPath("Temp"), "__IconColourEditorTests");
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
            try
            {
                var documents = new WallDocumentSet { Config = TestWall.LoadWithoutSwitches() };
                documents.Records[AppShellRegistrations.Icons.Id] = Record;
                var result = WallDataStore.Save(folder, documents, new SortedDictionary<string, string>(), out _);
                CollectionAssert.Contains(result.Written, AppShellRegistrations.Icons.Path, "app/icons.json is written");
                var again = WallDataStore.LoadRecords(folder, AppDocumentFamilies.Build()).Record(AppShellRegistrations.Icons);
                Assert.AreEqual(JsonUtility.ToJson(Record), JsonUtility.ToJson(again), "and read back the same");
                var none = WallDataStore.LoadRecords(Path.Combine(folder, "nothing"), AppDocumentFamilies.Build()).Record(AppShellRegistrations.Icons);
                Assert.AreEqual((false, true), (none.ColourOn(AppIconsSettings.Premium), none.ColourOn(AppIconsSettings.Playful)), "no file: the defaults");
            }
            finally { if (Directory.Exists(folder)) Directory.Delete(folder, true); }
        }

        [UnityTest]
        public IEnumerator ShowIconLabels_AndALabel_AClickEach_OneUndo_AndTheFileRoundTrips()
        {
            const string Show = "app.design-system.elements.show-icon-labels", Labels = "app.design-system.elements.icon-labels";
            yield return Open(AppIconsSettings.Premium);
            var box = _rows.SingleOrDefault(r => r.Id == Show);
            Assert.AreEqual(("Show icon labels", "switch", "false"), (box.Label, box.Family, box.Value), "the box, off by default");
            Assert.IsTrue(_rows.Any(r => r.Id == Labels), "the Labels table is drawn");
            int undo = _window.UndoStepsLeft;
            EditorRowDrawers.PickForTest = (row, shown) => row.Id == Show ? "true" : null;
            _window.Send(new Event { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPick" });
            EditorRowDrawers.PickForTest = null;
            Assert.AreEqual((true, undo + 1), (Record.show_labels, _window.UndoStepsLeft), "a click turns it on, one Undo step");

            EditorPartContext.SetOpen(Part, Labels, true);
            yield return Repaint();
            string mapRow = Labels + "." + TsIcons.Map;
            var line = _rows.SingleOrDefault(r => r.Id == mapRow);
            Assert.AreEqual((TsIcons.Of(TsIcons.Map).Meaning, "text", ""), (line.Label, line.Family, line.Value), "a line per function, named by its meaning, empty");
            Assert.AreEqual(TsIcons.All.Count, _rows.Count(r => r.Id.StartsWith(Labels + ".")), "every function has its Label");
            undo = _window.UndoStepsLeft;
            EditorRowDrawers.PickForTest = (row, shown) => row.Id == mapRow ? "Planta" : null;
            _window.Send(new Event { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPick" });
            EditorRowDrawers.PickForTest = null;
            Assert.AreEqual(("Planta", undo + 1), (Record.LabelOf(TsIcons.Map), _window.UndoStepsLeft), "the word is the map's, one Undo step");
            yield return _window.PressUndo();
            Assert.AreEqual("", Record.LabelOf(TsIcons.Map), "Undo takes it off");
            yield return _window.PressRedo();
            Assert.AreEqual("Planta", Record.LabelOf(TsIcons.Map), "Redo puts it back");

            string folder = Path.Combine(Path.GetFullPath("Temp"), "__IconLabelsEditorTests");
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
            try
            {
                var documents = new WallDocumentSet { Config = TestWall.LoadWithoutSwitches() };
                documents.Records[AppShellRegistrations.Icons.Id] = Record;
                WallDataStore.Save(folder, documents, new SortedDictionary<string, string>(), out _);
                var again = WallDataStore.LoadRecords(folder, AppDocumentFamilies.Build()).Record(AppShellRegistrations.Icons);
                Assert.AreEqual((true, "Planta"), (again.show_labels, again.LabelOf(TsIcons.Map)), "app/icons.json keeps both");
                AppDesignHost.ApplyIcons(again);
                Assert.AreEqual("Planta", ThemeController.IconLabel(TsIcons.Map), "the app shows the author's word");
            }
            finally
            {
                ThemeController.SetIconLabels(false, null);
                EditorPartContext.SetOpen(Part, Labels, false);
                if (Directory.Exists(folder)) Directory.Delete(folder, true);
            }
        }

        [Test]
        public void TheLiveApplier_CarriesTheIconsRecord_AndAppliesItAsTheKitsSwitch()
        {
            var applier = new LivePlayModeDesignApplier();
            CollectionAssert.Contains(applier.Families.ToList(), AppShellRegistrations.Icons.Id, "it reads the icons family");
            var documents = new WallDocumentSet { Config = new WallConfigData() };
            var record = documents.Record(AppShellRegistrations.Icons);
            var kept = LivePlayModeConfigPush.Records;
            try
            {
                LivePlayModeConfigPush.Records = documents;
                string before = applier.Fingerprint(documents.Config);
                record.color = new List<ScopeCell> { new ScopeCell("theme:premium", AppIconsSettings.Colour) };
                Assert.AreNotEqual(before, applier.Fingerprint(documents.Config), "an edit moves the fingerprint");
                AppDesignHost.ApplyIcons(record);
                Assert.AreEqual((true, true), (ThemeController.IconColourOn("glass"), ThemeController.IconColourOn("balloons")), "the kit's switch by style key");
            }
            finally
            {
                LivePlayModeConfigPush.Records = kept;
                ThemeController.SetIconColours(null);
            }
        }
    }
}
