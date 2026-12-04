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

namespace TileStories.Editor.Tests
{
    // App > 1.1 Profiles on the real POI Editor window, drawn from the index's rows.
    //   - Three parts under the intro: The visitor's defaults, Audience (the list is its accordion), Depth. Each row's name and (i)
    //     are the index's; a per-item row (`*`) is drawn once per item, against that item.
    //   - Each edit is one Undo step, marks the wall unsaved, and the record saves and reads back.
    //   - The audiences: Add (a typed id), Move earlier / later and Remove through real clicks, one Undo each; the visitor's default
    //     and the last audience cannot be removed. A new audience is a scope bar option at once.
    //   - The words rows are dimmed with their block; the Style reference prints the start style.
    //   - The record reaches a running app through its live applier.
    [Category("PoiEditor")]
    public class ProfilesEditorTests
    {
        private const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;
        private static readonly string[] Parts = { "ap:defaults", "s8look", "ap:time" };
        private const string DepthGroup = "app.profiles.depth", Prepared = "app.profiles.depth.prepared-beyond";

        private PoiEditorWindowHost _window;
        private readonly List<(string Id, string Family, string Label, string Help, string Value)> _rows = new List<(string, string, string, string, string)>();
        private readonly List<(string List, string Id, string Header)> _items = new List<(string, string, string)>();
        private readonly Dictionary<string, (string Name, bool On)> _bar = new Dictionary<string, (string, bool)>();
        private readonly List<string> _opened = new List<string>();

        private static EditorIndex.Node Node => EditorIndex.Shared.AllNodes().Single(n => n.Number == "1.1");
        private static EditorIndex.Row Row(string id) => EditorIndex.AllRows(Node.Rows).Single(r => r.Id == id);
        private IEditorPartHost PartHost => (IEditorPartHost)typeof(POIEditorToolWindow).GetProperty("HostOfParts", Instance).GetValue(_window.Editor);
        private ProfilesDefinition Record => PartHost.Record(AppShellRegistrations.Profiles);
        private static string ListKey(string list, string id, string control) => "list:" + list + "|" + id + "|" + control + "#0";

        [SetUp]
        public void SetUp()
        {
            EditorRowDrawers.DrawnProbe = (id, family, label, help, value) => _rows.Add((id, family, label, help, value));
            EditorRowDrawers.ListItemProbe = (list, id, header) => _items.Add((list, id, header));
            ScopeBar.DrawnProbe = (key, name, on, isDefault, tip) => _bar[key] = (name, on);
            foreach (string part in Parts) EditorPartContext.SetOpen(part, null, true);
            Open("ap:time", DepthGroup);
            Open("ap:time", Prepared);
        }

        [TearDown]
        public void TearDown()
        {
            EditorRowDrawers.DrawnProbe = null;
            EditorRowDrawers.ListItemProbe = null;
            EditorRowDrawers.PickForTest = null;
            ScopeBar.DrawnProbe = null;
            foreach (string part in Parts) EditorPartContext.SetOpen(part, null, false);
            foreach (string key in _opened) EditorPartContext.SetOpen(key.Split('\n')[0], key.Split('\n')[1], false);
            _opened.Clear();
            _window?.Close();
            _window = null;
        }

        // Open a foldout inside a part (a group, an item), closed again after the test
        private void Open(string part, string key)
        {
            EditorPartContext.SetOpen(part, key, true);
            _opened.Add(part + "\n" + key);
        }

        private void Close(string part, string key) => EditorPartContext.SetOpen(part, key, false);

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
            _items.Clear();
            _bar.Clear();
            _window.PaintNow();
        }

        private void Pick(string rowId, string value)
        {
            EditorRowDrawers.PickForTest = (row, shown) => row.Id == rowId ? value : null;
            _window.Send(new Event { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPick" });
            EditorRowDrawers.PickForTest = null;
        }

        // A real click, the control scrolled into view afresh first: a scroll kept from an earlier click (set while the list stood
        // otherwise) lays the press's own pass out apart from the painted rects when the OS clamps the host's height (Unity
        // behind another application), and the press lands on another control
        private IEnumerator Click(string probeKey)
        {
            yield return _window.ScrollTo(probeKey);
            _window.Click(probeKey);
            yield return Repaint();
        }

        [UnityTest]
        public IEnumerator Profiles_DrawsItsThreeParts_EachRowNamedAndHelpedByTheIndex_ItemRowsOncePerItem_TheWordsRowsDimmed()
        {
            foreach (string id in new[] { "expert", "fun" }) Open("s8look", ProfileRows.Audiences + "/" + id);
            foreach (string id in new[] { "quick", "normal", "deep" }) Open("ap:time", ProfileRows.Depths + "/" + id);
            yield return OpenApp();
            Assert.IsFalse(_window.Unsaved, "drawing writes nothing");

            CollectionAssert.AreEqual(new[] { "Expert · 12+ · the default", "Fun · 7-11" },
                _items.Where(i => i.List == ProfileRows.Audiences).Select(i => i.Header), "the audiences' collapsed lines");
            CollectionAssert.AreEqual(new[] { "Quick · importance 1-3", "Normal · importance 1-6 · the default", "Deep · importance 1-10" },
                _items.Where(i => i.List == ProfileRows.Depths).Select(i => i.Header), "the depths' collapsed lines");

            var perAudience = new[] { "playFirst", "plainTime", "distance", "rewards" }.Select(k => "app.profiles.the-audiences.audience-traits." + k).ToList();
            var perDepth = new[] { "app.profiles.depth.places.rank", "app.profiles.depth.traits.asides", "app.profiles.depth.traits.scenes" };
            var once = new[] { "app.profiles.the-visitor-s-defaults.audience", "app.profiles.the-visitor-s-defaults.depth",
                "app.profiles.depth.prepared-beyond.levels", "app.profiles.depth.prepared-beyond.importance" };
            foreach (string id in perAudience) Assert.AreEqual(2, _rows.Count(r => r.Id == id), id + ": once per audience");
            foreach (string id in perDepth) Assert.AreEqual(3, _rows.Count(r => r.Id == id), id + ": once per depth");
            foreach (string id in once) Assert.AreEqual(1, _rows.Count(r => r.Id == id), id + ": once");
            foreach (string id in perAudience.Concat(perDepth).Concat(once))
                foreach (var drawn in _rows.Where(r => r.Id == id))
                    Assert.AreEqual((Row(id).Name, Row(id).Help), (drawn.Label, drawn.Help), id + ": the index's name and (i)");

            // - each item's rows show that item's own values
            CollectionAssert.AreEqual(new[] { "false", "true" }, _rows.Where(r => r.Id == perAudience[0]).Select(r => r.Value), "Play first: Expert no, Fun yes");
            CollectionAssert.AreEqual(new[] { "metres", "steps" }, _rows.Where(r => r.Id == perAudience[2]).Select(r => r.Value));
            CollectionAssert.AreEqual(new[] { "2", "0", "0" }, _rows.Where(r => r.Id == perDepth[0]).Select(r => r.Value), "Places: Quick 2");
            CollectionAssert.AreEqual(new[] { "region", "wall", "wall" }, _rows.Where(r => r.Id == perDepth[2]).Select(r => r.Value));
            Assert.AreEqual(("expert", "normal"), (_rows.Single(r => r.Id == once[0]).Value, _rows.Single(r => r.Id == once[1]).Value), "the defaults");
            Assert.AreEqual(("1", "2"), (_rows.Single(r => r.Id == once[2]).Value, _rows.Single(r => r.Id == once[3]).Value), "prepared beyond");

            // - the words rows wait for their block; Tells and the two references are live
            var shownAs = _rows.Single(r => r.Id == "app.profiles.depth.shown-as");
            Assert.AreEqual(("planned", "Shown as  --  planned, M2a3"), (shownAs.Family, shownAs.Label), "the words rows are dimmed with their block");
            Assert.AreEqual(ProfileRows.TellsLine(), _rows.Single(r => r.Id == "app.profiles.depth.tells").Value);
            // - the theme and the mode a visitor starts on are the two rows themselves (V7a), no reference
            foreach (string start in new[] { "app.design-system.the-style-and-the-mode-a-new-visitor-starts-on", "app.design-system.looks.mode-a-visitor-starts-on" })
                Assert.AreEqual("choice", _rows.Single(r => r.Id == start).Family, start + ": its own row in 1.1");
            Assert.AreEqual("ref", _rows.Single(r => r.Id == "app.profiles.the-visitor-s-defaults.language").Family);
        }

        [UnityTest]
        public IEnumerator EachRowsEdit_WritesItsField_OneUndoEach_AndTheRecordSavesAndReadsBack()
        {
            Open("s8look", ProfileRows.Audiences + "/expert");
            Open("ap:time", ProfileRows.Depths + "/deep");
            yield return OpenApp();
            var edits = new (string Row, string Pick, Func<ProfilesDefinition, string> Read, string Expected)[]
            {
                ("app.profiles.the-visitor-s-defaults.audience", "fun", r => r.default_audience, "fun"),
                ("app.profiles.the-visitor-s-defaults.depth", "deep", r => r.default_length, "deep"),
                ("app.profiles.the-audiences.audience-traits.playFirst", "true", r => r.audiences[0].traits.play_first ? "true" : "false", "true"),
                ("app.profiles.the-audiences.audience-traits.plainTime", "true", r => r.audiences[0].traits.plain_time ? "true" : "false", "true"),
                ("app.profiles.the-audiences.audience-traits.distance", "steps", r => r.audiences[0].traits.distance, "steps"),
                ("app.profiles.the-audiences.audience-traits.rewards", "stamps", r => r.audiences[0].traits.rewards, "stamps"),
                ("app.profiles.depth.places.rank", "4", r => r.depths[2].places.ToString(), "4"),
                ("app.profiles.depth.traits.asides", "false", r => r.depths[2].traits.asides ? "true" : "false", "false"),
                ("app.profiles.depth.traits.scenes", "region", r => r.depths[2].traits.scenes, "region"),
                ("app.profiles.depth.prepared-beyond.levels", "3", r => r.depth.extra_levels.ToString(), "3"),
                ("app.profiles.depth.prepared-beyond.importance", "0", r => r.depth.extra_imp.ToString(), "0"),
            };
            string fresh = JsonUtility.ToJson(Record);
            string fun = JsonUtility.ToJson(Record.audiences[1]);
            foreach (var edit in edits)
            {
                yield return Repaint();
                Assert.IsTrue(_rows.Any(r => r.Id == edit.Row), "precondition: " + edit.Row + " is drawn");
                string before = JsonUtility.ToJson(Record);
                int undo = _window.UndoStepsLeft;
                Pick(edit.Row, edit.Pick);
                Assert.AreEqual(edit.Expected, edit.Read(Record), edit.Row + " writes its field");
                Assert.AreEqual(undo + 1, _window.UndoStepsLeft, edit.Row + ": one Undo step");
                Assert.IsTrue(_window.Unsaved);
                yield return _window.PressUndo();
                Assert.AreEqual(before, JsonUtility.ToJson(Record), edit.Row + ": Undo restores the record");
                yield return _window.PressRedo();
                Assert.AreEqual(edit.Expected, edit.Read(Record), edit.Row + ": Redo puts the edit back");
            }
            Assert.AreEqual(fun, JsonUtility.ToJson(Record.audiences[1]), "an item's row edits its own item: Fun is untouched");
            Assert.AreNotEqual(fresh, JsonUtility.ToJson(Record));

            // - saved and read back, as the wall's Save writes it
            string folder = Path.Combine(Path.GetFullPath("Temp"), "__ProfilesEditorTests");
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
            try
            {
                var documents = new WallDocumentSet { Config = TestWall.LoadWithoutSwitches() };
                documents.Records[AppShellRegistrations.Profiles.Id] = Record;
                var result = WallDataStore.Save(folder, documents, new SortedDictionary<string, string>(), out _);
                CollectionAssert.Contains(result.Written, AppShellRegistrations.Profiles.Path, "the edited record is written");
                var again = WallDataStore.LoadRecords(folder, AppDocumentFamilies.Build()).Record(AppShellRegistrations.Profiles);
                Assert.AreEqual(JsonUtility.ToJson(Record), JsonUtility.ToJson(again), "and read back the same");
            }
            finally { if (Directory.Exists(folder)) Directory.Delete(folder, true); }
        }

        [UnityTest]
        public IEnumerator TheAudiences_AddRemoveAndMove_ThroughRealClicks_OneUndoEach_TheDefaultAndTheLastStay_AndTheBarFollows()
        {
            Open("s8look", ProfileRows.Audiences + "/expert");
            Open("s8look", ProfileRows.Audiences + "/fun");
            Open("s8look", ProfileRows.Audiences + "/family");
            yield return OpenApp();
            Func<string> ids = () => string.Join(",", Record.audiences.Select(a => a.id));
            Assert.AreEqual("expert,fun", ids(), "precondition: the framework's two audiences");

            // - Add: the author types the id; a taken or malformed id cannot be added
            int undo = _window.UndoStepsLeft;
            yield return _window.ReplaceText(ListKey(ProfileRows.Audiences, "", "new-id"), "fun");
            yield return Click(ListKey(ProfileRows.Audiences, "", "add"));
            Assert.AreEqual("expert,fun", ids(), "an id already in the list is refused");
            yield return _window.ReplaceText(ListKey(ProfileRows.Audiences, "", "new-id"), "family");
            yield return Click(ListKey(ProfileRows.Audiences, "", "add"));
            Assert.AreEqual("expert,fun,family", ids(), "Add put the new audience last");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "Add: one Undo step");
            Assert.AreEqual(JsonUtility.ToJson(new AudienceTraits()), JsonUtility.ToJson(Record.audiences[2].traits), "a new audience starts on a fresh item's values");
            Assert.AreEqual("Family", _items.Single(i => i.Id == "family").Header, "its id is its name until its words have their rows");
            Assert.AreEqual("Family", _bar["audience|family"].Name, "the scope bar lists it at once");
            Assert.IsTrue(_window.Unsaved);

            // - Move earlier / later
            undo = _window.UndoStepsLeft;
            yield return Click(ListKey(ProfileRows.Audiences, "family", "earlier"));
            Assert.AreEqual("expert,family,fun", ids(), "Move earlier");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "Move earlier: one Undo step");
            yield return Click(ListKey(ProfileRows.Audiences, "family", "later"));
            Assert.AreEqual("expert,fun,family", ids(), "Move later");
            Assert.AreEqual(undo + 2, _window.UndoStepsLeft, "Move later: one Undo step");
            yield return Click(ListKey(ProfileRows.Audiences, "expert", "earlier"));
            Assert.AreEqual("expert,fun,family", ids(), "the first cannot move earlier");
            Assert.AreEqual(undo + 2, _window.UndoStepsLeft);

            // - Remove: the visitor's default stays, with its reason; another goes in one Undo step
            StringAssert.Contains("default", ProfileRows.AudienceStays(new EditorPartContext("s8look", PartHost), Record.audiences[0]), "the default says why it stays");
            yield return Click(ListKey(ProfileRows.Audiences, "expert", "remove"));
            Assert.AreEqual("expert,fun,family", ids(), "Remove is greyed on the visitor's default");
            undo = _window.UndoStepsLeft;
            yield return Click(ListKey(ProfileRows.Audiences, "family", "remove"));
            Assert.AreEqual("expert,fun", ids(), "Remove took the audience out");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "Remove: one Undo step");
            Assert.IsFalse(_bar.ContainsKey("audience|family"), "and the bar's option went with it");
            yield return _window.PressUndo();
            yield return Repaint();
            Assert.AreEqual("expert,fun,family", ids(), "Undo brings it back");
            Assert.IsTrue(_bar.ContainsKey("audience|family"));

            // - the last audience stays whatever the default says
            var one = new ProfilesDefinition();
            one.audiences.RemoveAt(1);
            one.default_audience = "";
            var host = new StubHost(one);
            StringAssert.Contains("last", ProfileRows.AudienceStays(new EditorPartContext("s8look", host), one.audiences[0]));
            one.audiences.Add(new AudienceDefinition { id = "fun" });
            Assert.IsNull(ProfileRows.AudienceStays(new EditorPartContext("s8look", host), one.audiences[1]), "an audience that is neither may go");
        }

        [Test]
        public void TheProfilesRecord_ReachesARunningApp_ThroughItsLiveApplier()
        {
            var applier = LivePlayModeConfigPush.CreateDispatcher();
            var profiles = new LivePlayModeProfilesApplier();
            CollectionAssert.AreEqual(new[] { AppShellRegistrations.Profiles.Id }, profiles.Families.ToList(), "it reads the profiles family");
            var documents = new WallDocumentSet { Config = new WallConfigData() };
            var record = documents.Record(AppShellRegistrations.Profiles);
            var kept = LivePlayModeConfigPush.Records;
            try
            {
                LivePlayModeConfigPush.Records = documents;
                string before = profiles.Fingerprint(documents.Config);
                record.default_audience = "fun";
                Assert.AreNotEqual(before, profiles.Fingerprint(documents.Config), "an edit of the record moves the fingerprint");
                profiles.Apply(null, documents.Config);
                Assert.AreEqual("fun", AppProfileHost.Service.Resolved.Options.Audience, "the running app's profile resolves from the pushed record");
                record.default_audience = "expert";
                Assert.AreEqual("fun", AppProfileHost.Context().DefaultAudience, "the app holds a copy, never the Editor's record");
            }
            finally
            {
                LivePlayModeConfigPush.Records = kept;
                AppProfileHost.UseProfiles(null);
            }
            Assert.IsNotNull(applier);
        }

        // A host with one record and nothing else: the list's rules read the record through the context
        private sealed class StubHost : IEditorPartHost
        {
            private readonly ProfilesDefinition _record;
            public StubHost(ProfilesDefinition record) => _record = record;
            public T Record<T>(TileStories.Wall.WallDocumentFamily<T> family) where T : class, new() => _record as T;
            public object Document(string familyId) => null;
            public EditorField Field(string field) => null;
            public IReadOnlyList<string> Languages => new[] { "en" };
            public string DataFolder => "";
            public ScopeOptions Scope { get; set; } = new ScopeOptions();
            public ScopeDimensions Dimensions => new ScopeDimensions(null, null, null, null, null);
            public void Edit(Action edit) => edit();
            public bool FramedFoldout(bool expanded, string title, Action content) => expanded;
            public void SelectNode(string idOrNumber) { }
            public void Repaint() { }
        }
    }
}
