using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Data;
using TileStories.Tests;
using Debug = UnityEngine.Debug;

namespace TileStories.Editor.Tests
{
    // The POI Editor's part registry against its index (EditorIndex.json; `_6.1_Editor_Index/README.md` "How Unity reads it" step 5,
    // the Unity twin of the Lab's tree.js placement checks): every part Unity holds or builds now has a drawer, every drawer names a
    // part, every row's `to` names a node. Each check is also shown failing on a case made to fail, so it cannot pass empty.
    // Then the shell's measurement (`_6.0` section 7): ms per repaint of the Places tab with a synthetic wall of 300 places.
    public class EditorPartRegistryTests
    {
        private static EditorIndex Index => EditorIndex.Shared;

        [Test]
        public void TheIndex_IsTheProjectsCopy_WithItsEightTabsAndEditorTools()
        {
            Assert.IsTrue(File.Exists(EditorPaths.EditorIndex), "PoiEditor/EditorIndex.json is the source");
            CollectionAssert.AreEqual(new[] { "tools", "app", "global", "places", "card", "library", "exp", "guide", "words" }, Index.Tabs.Select(t => t.Id));
            Assert.Greater(Index.AllNodes().Count(), 70);
            var time = Index.AllNodes().Single(n => n.Id == "places.the-wall.the-wall-s-time");
            Assert.AreEqual(("3.1.4", "wall:time"), (time.Number, time.Parts.Single().Id));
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
        public void EveryDrawer_NamesAPartOfTheIndex()
        {
            CollectionAssert.IsEmpty(EditorPartRegistry.UnknownIds(Index, EditorPartRegistry.Drawers.Keys.Concat(EditorPartRegistry.CoveredBy.Keys)));
            CollectionAssert.AreEqual(new[] { "g:99" }, EditorPartRegistry.UnknownIds(Index, new[] { "wall:time", "places:pois", "g:99" }),
                "a drawer on no node fails; a list's items id is a node's");
        }

        [Test]
        public void EveryRowsLink_NamesANode()
        {
            CollectionAssert.IsEmpty(EditorPartRegistry.BrokenLinks(Index));
            var made = EditorIndex.Parse("{\"tabs\":[{\"id\":\"t\",\"nodes\":[{\"id\":\"n\",\"number\":\"1.1\",\"parts\":[],"
                + "\"rows\":[{\"id\":\"n.r\",\"to\":\"9.9\",\"rows\":[{\"id\":\"n.r.s\",\"to\":\"1.1\"}]}]}]}]}");
            CollectionAssert.AreEqual(new[] { "n.r -> 9.9" }, EditorPartRegistry.BrokenLinks(made));
        }

        // The repaint cost the shell's form is decided on (redteam: a budget of about 16 ms, inferred): the Places tab of a wall with 300
        // places (the LivingRoom's 26 copied with new ids, cards and all), every POI collapsed as the tab opens, and the Marker Config
        // tab beside it. Reported in the log and TestEvidence/editor/shell_300_places.txt; the form is the Architect's decision.
        [UnityTest]
        public IEnumerator TheShell_300Places_MsPerRepaint()
        {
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
                copy.name = originals[i % originals.Count].name + " " + i;
                config.pois.Add(copy);
            }
            config.pois.RemoveRange(count, config.pois.Count - count);
            return config;
        }
    }
}
