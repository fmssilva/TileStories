using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Data;
using TileStories.Tests;
using TileStories.Wall;
using Debug = UnityEngine.Debug;

namespace TileStories.Editor.Tests
{
    // The POI Editor's part registry against its index (EditorIndex.json; `_6.1_Editor_Index/README.md` "How Unity reads it" step 5,
    // the Unity twin of the Lab's tree.js placement checks): every part Unity holds or builds now has a drawer, every drawer names a
    // part, every row's `to` names a node. Each check is also shown failing on a case made to fail, so it cannot pass empty.
    // Then the shell's measurement (`_6.0` section 7): ms per repaint of the Places tab with a synthetic wall of 300 places.
    [Category("PoiEditor")]
    public class EditorPartRegistryTests
    {
        private static EditorIndex Index => EditorIndex.Shared;

        [Test]
        public void TheIndex_IsTheProjectsCopy_WithItsNineTabsAndEditorTools()
        {
            Assert.IsTrue(File.Exists(EditorPaths.EditorIndex), "PoiEditor/EditorIndex.json is the source");
            CollectionAssert.AreEqual(new[] { "tools", "app", "global", "places", "card", "library", "exp", "guide", "words", "publish" }, Index.Tabs.Select(t => t.Id));
            Assert.Greater(Index.AllNodes().Count(), 70);
            var time = Index.AllNodes().Single(n => n.Id == "places.the-wall.the-wall-s-time");
            Assert.AreEqual(("3.1.4", "wall:time"), (time.Number, time.Parts[0].Id));
        }

        [Test]
        public void TheIndexsRows_AreReadWithTheirFields_AndBuiltBlocksIsTheIndexs()
        {
            var json = (JsonObject)JsonTree.Parse(File.ReadAllText(EditorPaths.EditorIndex));
            CollectionAssert.AreEqual(((JsonArray)json.Get("builtBlocks")).Items.Select(b => ((JsonString)b).Value), EditorPartRegistry.BuiltBlocks, "the index's builtBlocks");
            CollectionAssert.AreEqual(new[] { "M1", "M2.0", "M2a1", "M2a2", "M2b1", "M2b3", "M2a4", "M2bE", "M3b", "M4", "M5a", "M5a2", "M13", "APPU-B2", "U-MD1b", "U-MD2a", "U-MD3a" }, Index.BuiltBlocks);
            var row = Index.AllNodes().Single(n => n.Id == "app.policy").Rows.SelectMany(r => r.Rows).Single(r => r.Id == "app.policy.performance.bright-light-from");
            Assert.AreEqual(("row", "none", "0.8", "app.design:bright_light.threshold", "pol:perf"), (row.Kind, row.Cell, row.Default, row.Field, row.Part),
                "kind, cell, default and field; a nested row takes its parent's part");
            Assert.AreEqual((0.5, 1.0, 0.05), (row.Range.Min, row.Range.Max, row.Range.Step), "its range is the JSON's");
            var light = Index.AllNodes().Single(n => n.Id == "app.design-system.looks").Rows.Single(r => r.Id == "app.design-system.looks.bright-light");
            CollectionAssert.AreEqual(new[] { "auto:Auto", "off:Off" }, light.Options.Select(o => o.Key + ":" + o.Name), "its typed options");
            StringAssert.StartsWith("Auto", light.Help, "the (i) text");
            var onboarding = Index.AllNodes().Single(n => n.Id == "app.screens.start-and-first-run");
            Assert.AreEqual("M2b1", onboarding.BlockOf(onboarding.Parts.Single(p => p.Id == "ap:start")), "a part's own block wins over its node's");
        }

        [Test]
        public void EveryDrawer_IsCallable_AndOwnsOneId()
        {
            CollectionAssert.IsEmpty(EditorPartRegistry.Problems);
            Assert.GreaterOrEqual(EditorPartRegistry.Drawers.Count, 20, "today's sections, tab 0's chrome and the wall's time are registered");
        }

        [Test]
        public void EveryPartUnityHoldsOrBuildsNow_HasADrawer()
        {
            var required = EditorPartRegistry.Required(Index).Select(x => x.Part.Id).ToList();
            CollectionAssert.IsSupersetOf(required, new[] { "tools:editing", "tools:nav", "tools:chrome", "g:0", "g:6", "g:2", "g:7", "g:8", "g:9", "g:10", "lib:stock" },
                "the rule reads Unity-only and block M1");
            CollectionAssert.DoesNotContain(required, "tools:scene", "the Scene view's node hands off to the Scene view");
            CollectionAssert.DoesNotContain(required, "tools:preview", "a LAB part is never built");

            var drawers = EditorPartRegistry.Drawers.Keys.ToList();
            var covered = EditorPartRegistry.CoveredBy.Keys.ToList();
            CollectionAssert.IsEmpty(EditorPartRegistry.MissingDrawers(Index, drawers, covered));
            CollectionAssert.AreEqual(new[] { "g:0 on 2.3 Labels and tags" },
                EditorPartRegistry.MissingDrawers(Index, drawers.Where(d => d != "g:0").ToList(), covered), "a node without its drawer fails");
            CollectionAssert.Contains(EditorPartRegistry.MissingDrawers(Index, drawers, new List<string>()), "tpl:blocks on 4.5 Templates",
                "the block templates have no drawer of their own: the Block Library covers them");
        }

        [Test]
        public void BuiltBlocks_IsASet_AndAPartOfASecondBuiltBlockWithoutADrawer_IsReported()
        {
            CollectionAssert.Contains(EditorPartRegistry.BuiltBlocks, "M1");
            var made = EditorIndex.Parse("{\"tabs\":[{\"id\":\"t\",\"nodes\":["
                + "{\"id\":\"a\",\"number\":\"1.1\",\"name\":\"First\",\"block\":\"M1\",\"parts\":[{\"id\":\"p:one\",\"name\":\"One\",\"status\":\"decided\"}]},"
                + "{\"id\":\"b\",\"number\":\"1.2\",\"name\":\"Second\",\"block\":\"M2.0\",\"parts\":[{\"id\":\"p:two\",\"name\":\"Two\",\"status\":\"decided\"}]},"
                + "{\"id\":\"c\",\"number\":\"1.3\",\"name\":\"Both\",\"block\":\"M1 \u00b7 M2.0\",\"parts\":[{\"id\":\"p:both\",\"name\":\"Both\",\"status\":\"decided\"}]}]}]}");
            var drawers = new List<string> { "p:one" };
            var none = new List<string>();
            CollectionAssert.IsEmpty(EditorPartRegistry.MissingDrawers(made, drawers, none, new[] { "M1" }), "only M1 built: its part has its drawer");
            CollectionAssert.AreEqual(new[] { "p:two on 1.2 Second" }, EditorPartRegistry.MissingDrawers(made, drawers, none, new[] { "M1", "M2.0" }),
                "a second built block: its part without a drawer fails; a compound block is not required");
        }

        [EditorPart("planted:static")]
        private static void PlantedStaticDrawer(EditorPartContext ctx) { }

        [EditorPart("planted:wrong")]
        private static void PlantedWrongSignature(EditorPartContext ctx, int extra) { }

        [EditorPart("planted:static")]
        private static void PlantedSecondOfOneId(EditorPartContext ctx) { }

        [EditorPart("planted:counted", Count = nameof(PlantedCount))]
        private static void PlantedCountedDrawer(EditorPartContext ctx) { }
        private static int PlantedCount(EditorPartContext ctx) => 3;

        [EditorPart("planted:badcount", Count = nameof(PlantedCountWithoutContext))]
        private static void PlantedBadCountDrawer(EditorPartContext ctx) { }
        private static int PlantedCountWithoutContext() => 3;

        private static MethodInfo Planted(string name) => typeof(EditorPartRegistryTests).GetMethod(name, BindingFlags.NonPublic | BindingFlags.Static);

        // A list drawer counts its own items: a fitting count method is read, one that does not fit the drawer's form is reported,
        // and the POIs list's count is the legacy window's own method
        [Test]
        public void AListDrawersCount_IsItsOwnMethod_AndAWrongCountSignatureIsReported()
        {
            var drawers = new Dictionary<string, MethodInfo>();
            var covered = new Dictionary<string, string>();
            var counters = new Dictionary<string, MethodInfo>();
            var problems = EditorPartRegistry.Read(new[] { Planted(nameof(PlantedCountedDrawer)), Planted(nameof(PlantedBadCountDrawer)) }, drawers, covered, counters);
            CollectionAssert.AreEqual(new[] { "planted:counted" }, counters.Keys);
            Assert.AreEqual(1, problems.Count);
            StringAssert.Contains("its Count 'PlantedCountWithoutContext' is not `static int PlantedCountWithoutContext(EditorPartContext)`", problems[0]);

            Assert.IsTrue(EditorPartRegistry.Counters.ContainsKey("places:pois"), "the POIs list counts through its drawer");
            Assert.AreEqual(typeof(POIEditorToolWindow), EditorPartRegistry.Counters["places:pois"].DeclaringType);
        }

        // Every quoted string of a source (comments blanked) that equals one of the ids, outside an [EditorPart(...)] attribute
        public static List<string> PartIdsOutsideAttributes(IEnumerable<(string Path, string Source)> sources, ICollection<string> ids)
        {
            var comment = new System.Text.RegularExpressions.Regex(@"//[^\n]*|/\*.*?\*/", System.Text.RegularExpressions.RegexOptions.Singleline);
            var literal = new System.Text.RegularExpressions.Regex(@"(?<attr>\[EditorPart\(\s*)?""(?<text>(?:[^""\\\n]|\\.)*)""");
            var found = new List<string>();
            foreach (var (path, source) in sources)
                foreach (System.Text.RegularExpressions.Match m in literal.Matches(comment.Replace(source, " ")))
                    if (!m.Groups["attr"].Success && ids.Contains(m.Groups["text"].Value)) found.Add(path + ": " + m.Groups["text"].Value);
            return found;
        }

        // The shell names no part: a part's id lives on its drawer's attribute, never in a switch or a table of the shell
        [Test]
        public void TheShell_HoldsNoPartIdOutsideAnEditorPartAttribute()
        {
            var ids = new HashSet<string>(Index.AllNodes().SelectMany(n => n.Parts.Select(p => p.Id)));
            ids.UnionWith(Index.AllNodes().Where(n => !string.IsNullOrEmpty(n.ListItems)).Select(n => n.ListItems));
            Assert.Greater(ids.Count, 100, "precondition: the index's part ids were read");
            var shell = Directory.GetFiles(EditorPaths.Root + "/Shell", "*.cs").Select(p => (p.Replace('\\', '/'), File.ReadAllText(p))).ToList();
            Assert.GreaterOrEqual(shell.Count, 4, "precondition: the shell's sources were read");
            CollectionAssert.IsEmpty(PartIdsOutsideAttributes(shell, ids), "a part id in the shell: give the part's drawer the behaviour instead");

            var planted = new[]
            {
                ("Planted.cs", "[EditorPart(\"tools:nav\")] void A() { }\n// \"wall:time\" in a comment\nint? N(string id) => id switch { \"places:pois\" => 1, _ => null };"),
            };
            CollectionAssert.AreEqual(new[] { "Planted.cs: places:pois" }, PartIdsOutsideAttributes(planted, ids));
        }

        [Test]
        public void AStaticDrawer_IsAccepted_AWrongSignatureAndASecondOfOneId_AreReported_AndOnlyTheEditorAssemblyIsRead()
        {
            var drawers = new Dictionary<string, MethodInfo>();
            var covered = new Dictionary<string, string>();
            CollectionAssert.IsEmpty(EditorPartRegistry.Read(new[] { Planted(nameof(PlantedStaticDrawer)) }, drawers, covered));
            CollectionAssert.AreEqual(new[] { "planted:static" }, drawers.Keys);

            var problems = EditorPartRegistry.Read(new[] { Planted(nameof(PlantedWrongSignature)), Planted(nameof(PlantedSecondOfOneId)) }, drawers, covered);
            Assert.AreEqual(2, problems.Count);
            StringAssert.Contains("PlantedWrongSignature (part planted:wrong): a drawer is `static void Draw(EditorPartContext)`", problems[0]);
            StringAssert.Contains("part planted:static has two drawers", problems[1]);

            // - the three planted methods above sit in the test assembly: the registry never reads them
            CollectionAssert.IsEmpty(EditorPartRegistry.Drawers.Keys.Where(id => id.StartsWith("planted:")));
            Assert.IsTrue(EditorPartRegistry.IsStaticDrawer(EditorPartRegistry.Drawers["wall:time"]), "the wall's time is drawn by a static drawer");
            Assert.AreEqual("WallTimeEditorPart", EditorPartRegistry.Drawers["wall:time"].DeclaringType.Name);
        }

        [Test]
        public void EveryDrawer_NamesAPartOfTheIndex()
        {
            CollectionAssert.IsEmpty(EditorPartRegistry.UnknownIds(Index, EditorPartRegistry.Drawers.Keys.Concat(EditorPartRegistry.CoveredBy.Keys)));
            CollectionAssert.AreEqual(new[] { "g:99" }, EditorPartRegistry.UnknownIds(Index, new[] { "wall:time", "places:pois", "g:99" }),
                "a drawer on no node fails; a list's items id is a node's");
        }

        [Test]
        public void EveryRowsLink_NamesANodeOrARow()
        {
            CollectionAssert.IsEmpty(EditorPartRegistry.BrokenLinks(Index));
            var made = EditorIndex.Parse("{\"tabs\":[{\"id\":\"t\",\"nodes\":[{\"id\":\"t.n\",\"number\":\"1.1\",\"parts\":[],"
                + "\"rows\":[{\"id\":\"t.n.r\",\"to\":\"t.gone\",\"rows\":[{\"id\":\"t.n.s\",\"to\":\"1.1\"},"
                + "{\"id\":\"t.n.u\",\"to\":\"t.n\"},{\"id\":\"t.n.v\",\"to\":\"t.n.s\"},{\"id\":\"t.n.w\",\"to\":\"t.old\"},"
                + "{\"id\":\"t.n.x\",\"to\":\"t.lost\"}]}]}]}],"
                + "\"moved\":[{\"fromId\":\"t.old\",\"id\":\"t.n\"},{\"fromId\":\"t.lost\",\"id\":\"t.nowhere\"}]}");
            CollectionAssert.AreEqual(new[] { "t.n.r -> t.gone", "t.n.s -> 1.1", "t.n.x -> t.lost" }, EditorPartRegistry.BrokenLinks(made),
                "a node id, a row id and a moved node's old id resolve; an unknown id, a number (ED-13: nodes by id only), or an old id whose new one is gone, does not");
        }

        // The repaint cost the shell's form is decided on (redteam: a budget of about 16 ms, inferred): the Places tab of a wall with 300
        // places (the LivingRoom's 26 copied with new ids, cards and all), every POI collapsed as the tab opens, and the Marker Config
        // tab beside it. Reported in the log and TestEvidence/editor/shell_300_places.txt; the form is the Architect's decision.
        // A measurement (`40` §3): runs only while TestEvidence/editor/MEASURING exists.
        [UnityTest]
        public IEnumerator TheShell_300Places_MsPerRepaint()
        {
            if (!TestEvidence.IsOn("editor", "MEASURING"))
                Assert.Ignore("A measurement: create TestEvidence/editor/MEASURING to run it (the shell's repaint cost)");
            var lines = new List<string>();
            foreach (int places in new[] { 26, 300 })
            {
                var host = new PoiEditorWindowHost(WallOf(places), "_showGlobalMarker");
                try
                {
                    yield return host.WaitForRepaint();
                    foreach (string tab in new[] { "places", "global" })
                    {
                        host.SetWindowField("_selectedTab", tab);
                        for (int i = 0; i < 5; i++) host.PaintNow();     // warm: styles, the index, the delegates
                        const int Paints = 40;
                        var clock = Stopwatch.StartNew();
                        for (int i = 0; i < Paints; i++) host.PaintNow();
                        clock.Stop();
                        double ms = clock.Elapsed.TotalMilliseconds / Paints;
                        Assert.Greater(ms, 0.0);
                        lines.Add(places + " places, tab " + tab + ": " + ms.ToString("0.00") + " ms per repaint (layout + repaint, " + Paints + " paints)");
                    }
                    Assert.AreEqual(places, host.Config.pois.Count);
                }
                finally { host.Close(); }
            }
            string report = string.Join("\n", lines);
            Debug.Log("[EditorShell] " + report.Replace("\n", " | "));
            string path = TestEvidence.PathFor("editor", "shell_300_places.txt");
            File.WriteAllText(path, report + "\n");
        }

        // The LivingRoom's places copied up to `count`, each copy with its own id and name
        private static WallConfigData WallOf(int count)
        {
            var config = TestWall.Load();
            var originals = config.pois.ToList();
            for (int i = originals.Count; i < count; i++)
            {
                var copy = JsonUtility.FromJson<POIData>(JsonUtility.ToJson(originals[i % originals.Count]));
                copy.id = originals[i % originals.Count].id + "_copy" + i;
                copy.name = PlaceText.Words(PlaceText.Editor(originals[i % originals.Count].name) + " " + i);
                config.pois.Add(copy);
            }
            config.pois.RemoveRange(count, config.pois.Count - count);
            return config;
        }
    }
}
