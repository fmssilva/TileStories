// The App tab's Styles numbered by level; level nodes hold value rows.
// A vacated number is retired and never used again, every retired or moved id still leads to its home through `moved`, and the level
// nodes 1.2.2-1.2.5 hold only rows that edit a value (or jump to their home): no planned, later or read-only line (1.2.4's Icons list excepted).
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace TileStories.Editor.Tests
{
    [Category("PoiEditor")]
    public class EditorIndexTests
    {
        private static EditorIndex Index => EditorIndex.Shared;
        private static EditorIndex.Node Styles => Index.Find("app.design-system").Node;

        private static readonly (string Number, string Name)[] Tree =
        {
            ("1.2.1", "Base"), ("1.2.2", "Level 1 · Surfaces"), ("1.2.3", "Level 2 · Lines and light"), ("1.2.4", "Level 3 · Elements"),
            ("1.2.5", "Level 4 · Components"), ("1.2.6", "Level 5 · Pages and templates"), ("1.2.7", "Effects and motion"), ("1.2.8", "In the world"),
            ("1.2.9", "Media kit"), ("1.2.10", "Lab tools"),
        };

        [Test]
        public void TheStyles_AreNumberedByLevel_InOrder()
        {
            CollectionAssert.AreEqual(Tree, Styles.Nodes.Select(n => (n.Number, n.Name)), "1.2.1 Base, the five levels in order, then the shared nodes (AT-270)");
        }

        [Test]
        public void AVacatedNumber_IsRetired_AndNeverUsedAgain()
        {
            foreach (string number in new[] { "1.2.11", "1.2.12", "1.2.13", "1.2.14", "1.2.15", "1.2.16" })
                CollectionAssert.Contains(Index.RetiredNumbers, number, number + " is retired");
            var used = Index.AllNodes().Where(n => Index.RetiredNumbers.Contains(n.Number)).Select(n => n.Number + " " + n.Name);
            CollectionAssert.IsEmpty(used, "no node uses a retired number");
        }

        [Test]
        public void EveryMovedId_LeadsToItsHome()
        {
            var rows = new HashSet<string>(Index.AllNodes().SelectMany(n => EditorIndex.AllRows(n.Rows)).Select(r => r.Id));
            var lost = Index.Moved.Where(m => m.FromId.StartsWith("app.design-system"))
                .Where(m => Index.Find(m.Id).Node == null && !rows.Contains(m.Id)).Select(m => m.FromId + " -> " + m.Id);
            CollectionAssert.IsEmpty(lost, "a retired or moved id resolves to a node or a row of the tree");
            foreach (string old in new[] { "app.design-system.bars-rows", "app.design-system.messages-guide", "app.design-system.primitives",
                         "app.design-system.panels", "app.design-system.materials", "app.design-system.effect-defaults" })
                Assert.IsNotNull(Index.Find(old).Node, old + ": the old node's id still finds its home");
        }

        [Test]
        public void TheLevelNodes_HoldOnlyRowsThatEditAValue_OrJumpToTheirHome()
        {
            var bad = new List<string>();
            foreach (var node in Styles.Nodes.Where(n => n.Number is "1.2.2" or "1.2.3" or "1.2.4" or "1.2.5"))
                foreach (var row in EditorIndex.AllRows(node.Rows).Where(r => r.Part != ElementRows.IconsPart))
                {
                    bool live = EditorRowDispatch.IsLive(Index, node, row);
                    bool edits = row.Kind != EditorIndex.KindPassive && row.Kind != "view" && row.Kind != EditorIndex.KindList;
                    if (!live || !edits || row.Status == EditorIndex.StatusLater)
                        bad.Add(node.Number + " " + row.Name + " (" + row.Kind + (live ? "" : ", not drawn") + ")");
                }
            CollectionAssert.IsEmpty(bad, "levels 1-4 hold no planned, later or read-only row");
        }

        [Test]
        public void BasesGlobalColours_EachRowHasItsOwner()
        {
            var node = Index.Find(ColourRows.Node).Node;
            var rows = node.RowsOf(ColourRows.Part).ToList();
            Assert.AreEqual(13, rows.Count, "precondition: the five groups, the accent and its colour, the CTA gold, the gold ink and the four states");
            CollectionAssert.IsEmpty(rows.Where(r => !EditorRowDispatch.IsBound(r)).Select(r => r.Id), "each row is drawn by its owner");
        }

        [Test]
        public void EveryLevelNode_OpensTheDemoScreen()
        {
            foreach (string id in new[] { ColourRows.DemoRow, SurfaceRows.DemoRow, LineRows.DemoRow, ElementRows.DemoRow, BarRows.DemoRow, DesignRows.TemplatesDemoRow })
                Assert.IsTrue(EditorRowDispatch.IsBound(EditorIndex.AllRows(Index.AllNodes().SelectMany(n => n.Rows)).Single(r => r.Id == id)), id + ": the node's Demo screen row is drawn");
        }
    }
}
