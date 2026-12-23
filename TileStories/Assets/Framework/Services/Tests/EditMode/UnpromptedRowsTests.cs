using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine.TestTools;
using TileStories.AppShell;
using TileStories.Services;
using TileStories.Tests;

namespace TileStories.Editor.Tests
{
    // 1.5 Policy, Unprompted things, on the real POI Editor window (M2a6).
    // The index's name and (i), one line per composed record in the manager's order (system notices first, then one at a time);
    // names and node names, never ids or module paths; drawing writes nothing.
    [Category("Services")]
    public class UnpromptedRowsTests
    {
        private const string Part = "pol:fx", Group = "app.policy.what-plays-at-once", Id = Group + ".unprompted";

        private PoiEditorWindowHost _window;
        private readonly List<(string Id, string Family, string Label, string Help, string Value)> _rows = new List<(string, string, string, string, string)>();

        private static EditorIndex.Row Row => EditorIndex.AllRows(EditorIndex.Shared.AllNodes().Single(n => n.Id == "app.policy").Rows).Single(r => r.Id == Id);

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
            EditorPartContext.SetOpen(Part, null, false);
            EditorPartContext.SetOpen(Part, Group, false);
            _window?.Close();
            _window = null;
        }

        [UnityTest]
        public IEnumerator UnpromptedThings_IsTheComposedRegistry_InTheManagersOrder_NamedByTheIndex()
        {
            _window = new PoiEditorWindowHost(TestWall.Load(), "_showGlobalMarker");
            _window.SetWindowField("_selectedTab", "app");
            yield return _window.WaitForRepaint();
            _rows.Clear();
            _window.PaintNow();
            var drawn = _rows.FirstOrDefault(r => r.Id == Id);
            Assert.AreEqual(Id, drawn.Id, "the row is drawn on its index part");
            Assert.AreEqual(("passive", Row.Name, Row.Help, AppUnprompted.Build().InOrder.Count + " things"), (drawn.Family, drawn.Label, drawn.Help, drawn.Value), "the index's name and (i), the count of the composed registry");
            StringAssert.DoesNotContain("Lab", drawn.Help);
            Assert.IsFalse(_window.Unsaved, "drawing writes nothing");

            var lines = UnpromptedRows.Lines();
            CollectionAssert.AreEqual(AppUnprompted.Build().InOrder.Select(d => d.Name).ToList(), lines.Select(l => l.Name).ToList(), "one line per composed record, in the manager's order");
            Assert.AreEqual(("The consent (once, after Start)", "How was your visit? (once a visit, a row in What next?)", "Take the visit with you? (once, after the consent, on Wi-Fi)"),
                (lines[9].Name, lines[10].Name, lines[11].Name),
                "the nine system notices first (the main AR screen's hint, Too close and the voice's two among them), then the two asks, then the offer");
            Assert.AreEqual("System notice · while its state holds · node 1.5 Policy",
                lines.Single(l => l.Name.StartsWith("Network: the banner", System.StringComparison.Ordinal)).Line, "class · pacing · node by name");
            Assert.IsTrue(lines.All(l => !l.Line.Contains(".js") && !l.Name.Contains("net.notice")), "names, never ids or module paths");
            StringAssert.StartsWith("Its owner: NetworkNoticeView. A system notice", lines.Single(l => l.Name.StartsWith("Network: the banner", System.StringComparison.Ordinal)).Help);
            StringAssert.StartsWith("Its owner: StandingPillView.", lines.First().Help, "Too close, a safety notice, leads the dock");
        }
    }
}
