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
    // App > 1.5 Policy > Without a network on the real POI Editor window, drawn from the index's rows (M2a4).
    //   - Tell the visitor and A slow network waits, bound by `field` to app/policy.json: the index's name and (i), one Undo each,
    //     saved and read back; a fresh record writes no file.
    //   - Each feature without a network: one line per composed form (AppOfflineForms.Build), names never ids.
    //   - The record reaches a running app's network through its live applier: the banner's fold time follows.
    [Category("Services")]
    public class PolicyEditorTests
    {
        private const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;
        private const string Part = "pol:net", Group = "app.policy.without-a-network";
        private const string Tell = Group + ".tell-the-visitor", Slow = Group + ".a-slow-network-waits", Each = Group + ".each-feature";
        private static readonly string[] Rows = { Tell, Slow, Each };

        private PoiEditorWindowHost _window;
        private readonly List<(string Id, string Family, string Label, string Help, string Value)> _rows = new List<(string, string, string, string, string)>();

        private static EditorIndex.Node Node => EditorIndex.Shared.AllNodes().Single(n => n.Id == "app.policy");
        private static EditorIndex.Row Row(string id) => EditorIndex.AllRows(Node.Rows).Single(r => r.Id == id);
        private IEditorPartHost PartHost => (IEditorPartHost)typeof(POIEditorToolWindow).GetProperty("HostOfParts", Instance).GetValue(_window.Editor);
        private PolicySettings Record => PartHost.Record(AppShellRegistrations.Policy);

        [SetUp]
        public void SetUp()
        {
            EditorRowDrawers.DrawnProbe = (id, family, label, help, value) => _rows.Add((id, family, label, help, value));
            EditorPartContext.SetOpen(Part, null, true);
            EditorPartContext.SetOpen(Part, Group, true);
        }

        [TearDown]
        public void TearDown()
        {
            EditorRowDrawers.DrawnProbe = null;
            EditorRowDrawers.PickForTest = null;
            EditorPartContext.SetOpen(Part, null, false);
            EditorPartContext.SetOpen(Part, Group, false);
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
        public IEnumerator WithoutANetwork_DrawsItsRows_NamedAndHelpedByTheIndex_AndOneLinePerComposedForm()
        {
            yield return OpenApp();
            Assert.IsFalse(_window.Unsaved, "drawing writes nothing");
            CollectionAssert.AreEqual(Rows, _rows.Where(r => Rows.Contains(r.Id)).Select(r => r.Id).Distinct().ToList(), "the three rows, in the index's order");
            foreach (string id in Rows)
            {
                var drawn = _rows.First(r => r.Id == id);
                Assert.AreEqual((Row(id).Name, Row(id).Help), (drawn.Label, drawn.Help), id + ": the index's name and (i)");
                StringAssert.DoesNotContain("Lab", drawn.Help, id + ": its help reads true in Unity");
            }
            Assert.AreEqual(("choice", "number", "passive"), (_rows.First(r => r.Id == Tell).Family, _rows.First(r => r.Id == Slow).Family, _rows.First(r => r.Id == Each).Family));
            Assert.AreEqual("8 features", _rows.First(r => r.Id == Each).Value);

            var lines = NetworkRows.Lines();
            CollectionAssert.AreEqual(AppOfflineForms.Build().All.Select(f => f.Name).ToList(), lines.Select(l => l.Name).ToList(), "one line per composed form, by its name");
            Assert.IsTrue(lines.All(l => !l.Line.Contains("guide/") && !l.Line.Contains(".js")), "names, never module paths");
            Assert.AreEqual("Offline: The words shown, silent (a recorded clip still plays) · Slow: The words at once, the voice when it comes · shows on Ask, the card",
                lines.Single(l => l.Name.StartsWith("A live voice", StringComparison.Ordinal)).Line);
            Assert.AreEqual("Works the same, on the phone · shows on Main AR, Explore, the card",
                lines.Single(l => l.Name.StartsWith("The wall,", StringComparison.Ordinal)).Line);
        }

        [UnityTest]
        public IEnumerator EachRowsEdit_WritesItsField_OneUndoEach_AndTheRecordSavesAndReadsBack_AFreshOneWritesNothing()
        {
            yield return OpenApp();
            var edits = new (string Row, string Pick, Func<PolicySettings, string> Read)[]
            {
                (Tell, "mark", r => r.offline.notice),
                (Slow, "3", r => EditorRowBinding.Text(r.offline.slowWait)),
            };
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

            string folder = Path.Combine(Path.GetFullPath("Temp"), "__PolicyEditorTests");
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
            try
            {
                // - a fresh record writes no file (the canonical writer drops every value equal to its initializer)
                var fresh = new WallDocumentSet { Config = TestWall.LoadWithoutSwitches() };
                fresh.Records[AppShellRegistrations.Policy.Id] = new PolicySettings();
                var none = WallDataStore.Save(folder, fresh, new SortedDictionary<string, string>(), out _);
                CollectionAssert.DoesNotContain(none.Written, AppShellRegistrations.Policy.Path, "a fresh wall writes no app/policy.json");
                Assert.IsFalse(File.Exists(Path.Combine(folder, AppShellRegistrations.Policy.Path)));

                var documents = new WallDocumentSet { Config = TestWall.LoadWithoutSwitches() };
                documents.Records[AppShellRegistrations.Policy.Id] = Record;
                var result = WallDataStore.Save(folder, documents, new SortedDictionary<string, string>(), out _);
                CollectionAssert.Contains(result.Written, AppShellRegistrations.Policy.Path, "the edited record is written");
                var again = WallDataStore.LoadRecords(folder, AppDocumentFamilies.Build()).Record(AppShellRegistrations.Policy);
                Assert.AreEqual(JsonUtility.ToJson(Record), JsonUtility.ToJson(again), "and read back the same");
            }
            finally { if (Directory.Exists(folder)) Directory.Delete(folder, true); }
        }

        [Test]
        public void ThePolicyRecord_ReachesTheAppsNetwork_ThroughItsLiveApplier_TheFoldTimeFollows()
        {
            var applier = new LivePlayModePolicyApplier();
            CollectionAssert.AreEqual(new[] { AppShellRegistrations.Policy.Id }, applier.Families.ToList(), "it reads the policy family");
            var network = AppNetwork.Service;
            var records = LivePlayModeConfigPush.Records;
            var kept = AppPolicyHost.Policy;
            try
            {
                var service = new NetworkService(() => 2);
                AppNetwork.Service = service;
                var documents = new WallDocumentSet { Config = new WallConfigData() };
                var record = documents.Record(AppShellRegistrations.Policy);
                record.offline.slowWait = 3;
                LivePlayModeConfigPush.Records = documents;
                applier.Apply(null, null);
                Assert.AreEqual((3.0, false), (service.SlowWaitS, service.MarkOnly), "the slow network's seconds reach the network");
                service.Tick(0);
                service.Poll();
                service.StandIn = NetState.Offline;
                service.Tick(2999);
                Assert.AreEqual(NetNotice.Banner, service.Notice);
                service.Tick(3000);
                Assert.AreEqual(NetNotice.Mark, service.Notice, "the banner folds after the pushed 3 s");
                record.offline.notice = "mark";
                applier.Apply(null, null);
                Assert.IsTrue(service.MarkOnly, "A mark only reaches it too");
                Assert.AreNotSame(record, AppPolicyHost.Policy, "the app holds a private copy, never the Editor's record");
            }
            finally
            {
                AppNetwork.Service = network;
                LivePlayModeConfigPush.Records = records;
                AppPolicyHost.Use(kept);
            }
        }
    }
}
