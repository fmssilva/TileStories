using System;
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
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The packs, tier, offer and Downloads rows on the real POI Editor window.
    // App > 1.5 > Packs and downloads, Performance's tier, Library > 5.5's offer and 1.3.3's Downloads on the real POI Editor window,
    // drawn from the index's rows (M2a4 part 2): the index's names and (i); each edit one Undo, Redo back; 5.5's reference prints the
    // Wi-Fi rule's pick by its name and follows it; the tier's three lines are the policy's; the record reaches a running app's pack.
    [Category("Services")]
    public class PacksEditorTests
    {
        private const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;
        private const string Essential = "app.policy.packs.essential-budget", Full = "app.policy.packs.visit-pack-budget",
            Wifi = "app.policy.packs.visit-pack-downloads", Stream = "app.policy.packs.showcase-streams", Tier = "app.policy.performance.device-tier",
            Offer = "library.packs.what-is-offered-before-the-visit", Ref = "library.packs.the-budgets-and-the-wi-fi-rule",
            Downloads = "app.screens.settings-and-you.downloads";
        private static readonly string[] Parts = { "pol:packs", "pol:perf", "ml:offer", "set:downloads" };

        private PoiEditorWindowHost _window;
        private readonly List<(string Id, string Family, string Label, string Help, string Value)> _rows = new List<(string, string, string, string, string)>();

        private static EditorIndex.Row Row(string id) => EditorIndex.Shared.AllNodes().SelectMany(n => EditorIndex.AllRows(n.Rows)).Single(r => r.Id == id);
        private IEditorPartHost PartHost => (IEditorPartHost)typeof(POIEditorToolWindow).GetProperty("HostOfParts", Instance).GetValue(_window.Editor);
        private PolicySettings Policy => PartHost.Record(AppShellRegistrations.Policy);
        private AppScreensSettings Screens => PartHost.Record(AppShellRegistrations.Screens);

        [SetUp]
        public void SetUp()
        {
            EditorRowDrawers.DrawnProbe = (id, family, label, help, value) => _rows.Add((id, family, label, help, value));
            foreach (string p in Parts) EditorPartContext.SetOpen(p, null, true);
        }

        [TearDown]
        public void TearDown()
        {
            EditorRowDrawers.DrawnProbe = null;
            EditorRowDrawers.PickForTest = null;
            foreach (string p in Parts) EditorPartContext.SetOpen(p, null, false);
            _window?.Close();
            _window = null;
        }

        private IEnumerator Open(string tab)
        {
            if (_window == null) _window = new PoiEditorWindowHost(TestWall.Load(), "_showGlobalMarker");
            _window.SetWindowField("_selectedTab", tab);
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

        private (string Id, string Family, string Label, string Help, string Value) Drawn(string id) => _rows.First(r => r.Id == id);

        [UnityTest]
        public IEnumerator TheRows_NamedAndHelpedByTheIndex_TheTiersLinesThePolicys()
        {
            yield return Open("app");
            Assert.IsFalse(_window.Unsaved, "drawing writes nothing");
            foreach (string id in new[] { Essential, Full, Wifi, Stream, Tier, Downloads })
            {
                Assert.IsTrue(_rows.Any(r => r.Id == id), id + " is drawn");
                Assert.AreEqual((Row(id).Name, Row(id).Help), (Drawn(id).Label, Drawn(id).Help), id + ": the index's name and (i)");
                StringAssert.DoesNotContain("Lab", Drawn(id).Help);
            }
            Assert.AreEqual(("Measured on the phone at its start", "passive"), (Drawn(Tier).Value, Drawn(Tier).Family));
            CollectionAssert.AreEqual(new[] { "Low: 1 loop in view, showcases still, the Calm form", "Mid: 3 loops in view, showcases play, the Full form",
                "High: 5 loops in view, showcases play, the Full form" }, DeviceRows.Lines(new DeviceTierPolicy()), "the three tiers' lines");
            yield return Open("library");
            Assert.AreEqual(Row(Offer).Name, Drawn(Offer).Label);
            Assert.AreEqual(("ref", "On Wi-Fi only · 1.5 Policy"), (Drawn(Ref).Family, Drawn(Ref).Value), "5.5's reference prints the Wi-Fi rule by its name");
        }

        [UnityTest]
        public IEnumerator EachEdit_WritesItsField_OneUndoEach_AndTheReferenceFollowsTheWifiRule()
        {
            yield return Open("app");
            var edits = new (string Tab, string Row, string Pick, Func<string> Read)[]
            {
                ("app", Essential, "100", () => EditorRowBinding.Text(Policy.packs.essential)),
                ("app", Full, "300", () => EditorRowBinding.Text(Policy.packs.full)),
                ("app", Wifi, "any", () => Policy.packs.wifi),
                ("app", Stream, "any", () => Policy.packs.stream),
                ("library", Offer, "never", () => Policy.packs.offer),
                ("app", Downloads, "false", () => EditorRowBinding.Text(Screens.settings.downloads)),
            };
            foreach (var edit in edits)
            {
                yield return Open(edit.Tab);
                Assert.IsTrue(_rows.Any(r => r.Id == edit.Row), "precondition: " + edit.Row + " is drawn");
                string before = edit.Read();
                Assert.AreNotEqual(edit.Pick, before, "precondition: the pick differs");
                int undo = _window.UndoStepsLeft;
                Pick(edit.Row, edit.Pick);
                Assert.AreEqual(edit.Pick, edit.Read(), edit.Row + " writes its field");
                Assert.AreEqual(undo + 1, _window.UndoStepsLeft, edit.Row + ": one Undo step");
                yield return _window.PressUndo();
                Assert.AreEqual(before, edit.Read(), edit.Row + ": Undo restores it");
                yield return _window.PressRedo();
                Assert.AreEqual(edit.Pick, edit.Read(), edit.Row + ": Redo puts it back");
            }
            yield return Open("library");
            Assert.AreEqual("On any network · 1.5 Policy", Drawn(Ref).Value, "the reference follows the Wi-Fi rule's pick at once");
        }

        [Test]
        public void ThePacksRecord_ReachesTheAppsPack_ThroughTheLiveApplier()
        {
            var applier = new LivePlayModePolicyApplier();
            var pack = AppPacks.Service;
            var records = LivePlayModeConfigPush.Records;
            var kept = AppPolicyHost.Policy;
            try
            {
                AppPacks.Service = new PackService(new StandInPackSource(), () => NetState.Mobile, null, () => new MemoryCardStateStore());
                var documents = new WallDocumentSet { Config = new WallConfigData() };
                documents.Record(AppShellRegistrations.Policy).packs.wifi = "any";
                LivePlayModeConfigPush.Records = documents;
                applier.Apply(null, null);
                Assert.AreEqual((true, true), (AppPacks.Service.AnyNetwork, AppPacks.Service.MayLoad), "On any network reaches the pack: mobile data may load");
                documents.Record(AppShellRegistrations.Policy).packs.offer = "never";
                applier.Apply(null, null);
                Assert.IsFalse(AppPacks.Service.OfferOn, "Never reaches it too");
            }
            finally
            {
                AppPacks.Service = pack;
                LivePlayModeConfigPush.Records = records;
                AppPolicyHost.Use(kept);
            }
        }
    }
}
