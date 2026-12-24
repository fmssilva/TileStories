// «Use icon colour» (1.2.4 Icons) on the real POI Editor window.
// One choice per Style, bound by `field` to app/icons.json color: a click writes only the Style in the scope bar, one Undo step,
// the record saves and reads back, empty = the defaults; the live applier carries it to a running app.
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
