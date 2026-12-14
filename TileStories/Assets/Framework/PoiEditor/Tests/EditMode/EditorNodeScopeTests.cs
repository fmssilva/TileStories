using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine.TestTools;
using TileStories.Tests;

namespace TileStories.Editor.Tests
{
    // Every node's scope (App, Wall, Editor) and its chip in the real outline.
    // The index gives each node one scope; the loader reads the node's own (never an item list's `scope`); the outline draws a chip
    // with its words after every node title, a dimmed node's line included. The probe reports the chip with each title.
    [Category("PoiEditor")]
    public class EditorNodeScopeTests
    {
        private PoiEditorWindowHost _window;

        [TearDown]
        public void TearDown()
        {
            POIEditorToolWindow.OutlineTitleProbe = null;
            _window?.Close();
            _window = null;
        }

        [Test]
        public void EveryNode_HasAScopeOfAppWallOrEditor_AndTheLegendSaysWhatEachMeans()
        {
            var nodes = EditorIndex.Shared.AllNodes().ToList();
            Assert.GreaterOrEqual(nodes.Count, 90, "precondition: the whole tree was read");
            var counts = new Dictionary<string, int> { { EditorIndex.ScopeApp, 0 }, { EditorIndex.ScopeWall, 0 }, { EditorIndex.ScopeEditor, 0 } };
            foreach (var node in nodes)
            {
                Assert.IsTrue(counts.ContainsKey(node.Scope), node.Number + " " + node.Name + ": scope '" + node.Scope + "' is app, wall or editor");
                Assert.IsNotEmpty(EditorIndex.ScopeName(node.Scope), node.Number + ": the chip has words");
                counts[node.Scope]++;
            }
            Assert.AreEqual(nodes.Count, counts.Values.Sum(), "every node counted once");
            foreach (var kind in counts) Assert.Greater(kind.Value, 0, kind.Key + ": at least one node");
            foreach (string scope in counts.Keys) Assert.IsNotEmpty(EditorIndex.Shared.ScopeHelp[scope], scope + ": the legend's sentence (the chip's tooltip)");
            Assert.AreEqual("", EditorIndex.ScopeName("nobody"), "an unknown scope has no chip");
            TestContext.WriteLine("scope count: " + string.Join(", ", counts.Select(c => c.Key + " " + c.Value)) + " of " + nodes.Count + " nodes");
        }

        [UnityTest]
        public IEnumerator TheOutline_ReportsTheChip_OfANodeOfEachScope_BuiltOrDimmed()
        {
            var seen = new List<(string Title, string Chip)>();
            POIEditorToolWindow.OutlineTitleProbe = (title, chip) => seen.Add((title, chip));
            _window = new PoiEditorWindowHost(TestWall.Load(), "_showGlobalMarker");
            foreach (var (tab, number, chip) in new[] { ("app", "1.2.3", "App"), ("global", "2.1", "Wall"), ("publish", "9.7", "Editor") })
            {
                seen.Clear();
                _window.SetWindowField("_selectedTab", tab);
                yield return _window.WaitForRepaint();
                _window.PaintNow();
                var title = seen.FirstOrDefault(t => t.Title.StartsWith(number + " "));
                Assert.IsNotNull(title.Title, number + ": the outline draws its title (" + string.Join(" / ", seen.Select(t => t.Title)) + ")");
                Assert.AreEqual(chip, title.Chip, number + ": its chip");
            }
            var dimmed = seen.Where(t => t.Title.Contains("  --  planned")).ToList();
            Assert.IsNotEmpty(dimmed, "precondition: the Publish tab draws dimmed lines (" + string.Join(" / ", seen.Select(t => t.Title)) + ")");
            var nodes = EditorIndex.Shared.AllNodes().ToList();
            foreach (var line in dimmed)
            {
                var node = nodes.First(n => line.Title.StartsWith(n.Number + " "));
                Assert.AreEqual(EditorIndex.ScopeName(node.Scope), line.Chip, node.Number + ": a dimmed line still carries its chip");
            }
        }
    }
}
