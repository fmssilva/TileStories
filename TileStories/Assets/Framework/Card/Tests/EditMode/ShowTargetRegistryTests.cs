using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TileStories.AppShell;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;
using TileStories.Tests;

namespace TileStories.Editor.Tests
{
    // ShowTargetRegistry + CardShowTargets (DC-211, DC-213) on the shipped wall's data (no card on screen): one resolver per prefix,
    // a named error for a prefix nobody registers and for a wrong id (naming what exists), the reach of each node (Half · bar ·
    // scroll · link · none), "@" areas under a picture, paths relative to what is in view, and list_targets' rows (at most 60).
    [Category("Card")]
    public class ShowTargetRegistryTests
    {
        private const string Painting = "painting", Gallery = "block_5", ZoomImage = "block_10";
        private static WallConfigData _wall;

        private static ShowTargetRegistry Registry()
        {
            _wall ??= TestWall.Load();
            return AppShowTargets.Build(() => _wall.pois, () => _wall.card_settings);
        }

        private sealed class Fake : IShowResolver
        {
            public ShowNode Resolve(ShowNode parent, ShowTarget.Segment segment, out string error) { error = ""; return null; }
            public IReadOnlyList<ShowNode> Children(ShowNode node) => Array.Empty<ShowNode>();
        }

        [Test]
        public void APrefixRegisteredTwice_StopsTheBoot()
        {
            var registry = new ShowTargetRegistry();
            registry.Register("w", new Fake());
            var e = Assert.Throws<ArgumentException>(() => registry.Register("w", new Fake()));
            StringAssert.Contains("\"w:\"", e.Message);
            Assert.Throws<ArgumentException>(() => Registry().Register(ShowTarget.Block, new Fake()), "the card holds b:");
        }

        [Test]
        public void APrefixNobodyRegisters_IsANamedError()
        {
            var registry = Registry();
            Assert.IsNull(registry.Resolve("w:north_tower", "", out string error));
            StringAssert.Contains("no resolver for w:", error);
            StringAssert.Contains("the Wall domain", error);
            Assert.IsNull(registry.Resolve("poi:painting/b:" + Gallery + "/p:apex", "", out error));
            StringAssert.Contains("the Media domain", error, "Media's p: is an empty extension point");
            Assert.AreEqual(error, registry.LastError);
        }

        [Test]
        public void TheCard_GivesEachNodeItsReach_HalfBarScrollLinkNone()
        {
            var registry = Registry();
            var section = registry.Children(registry.Resolve("poi:" + Painting)[0]).First(n => n.Kind == CardShowTargets.SectionKind
                && registry.Children(n).Any(b => b.Id == Gallery));
            var nodes = registry.Resolve("poi:" + Painting + "/s:" + section.Id + "/b:" + Gallery + "/m:0", "", out string error);
            Assert.IsNotNull(nodes, error);
            CollectionAssert.AreEqual(new[] { ReachKind.SheetStop, ReachKind.BarItem, ReachKind.Scroll, ReachKind.Link }, nodes.Select(n => n.Reach.Kind).ToList());
            Assert.AreEqual("poi:painting/s:" + section.Id + "/b:block_5/m:0", nodes[3].Path);
            Assert.IsNotEmpty(nodes[0].Name);
            Assert.AreNotEqual(Painting, nodes[0].Name, "the place by its name, never its id");

            var inline = registry.Resolve("poi:" + Painting + "/b:" + ZoomImage + "/m:0", "", out error);
            Assert.IsNotNull(inline, error);
            Assert.AreEqual(ReachKind.None, inline[2].Reach.Kind, "an inline picture is already there");
            var area = registry.Resolve("poi:" + Painting + "/b:" + ZoomImage + "/m:0/@0.1,0.2,0.06,0.06", "", out error);
            Assert.IsNotNull(area, error);
            Assert.AreEqual(CardShowTargets.AreaKind, area[3].Kind);
            Assert.AreEqual(ReachKind.None, area[3].Reach.Kind);
        }

        [Test]
        public void AWrongId_ListsTheNamesThatExist()
        {
            var registry = Registry();
            var section = registry.Children(registry.Resolve("poi:" + Painting)[0]).First(n => registry.Children(n).Any(b => b.Id == Gallery));
            Assert.IsNull(registry.Resolve(section.Path + "/b:no_such_block", "", out string error));
            StringAssert.Contains("no b:no_such_block in " + section.Name, error);
            StringAssert.Contains("(b:" + Gallery + ")", error, "the section's blocks are named, with their ids for the agent");
            Assert.IsNull(registry.Resolve("poi:nowhere", "", out error));
            StringAssert.Contains("(poi:painting)", error);
            Assert.IsNull(registry.Resolve("poi:" + Painting + "/b:" + Gallery + "/m:0/d:torreao", "", out error));
            StringAssert.Contains("@x,y,w,h", error, "named details come with U-DC16: the error says what works today");
        }

        [Test]
        public void APathWithNoRoot_IsReadUnderWhatIsInView()
        {
            var registry = Registry();
            var nodes = registry.Resolve("b:" + Gallery, "poi:" + Painting + "/s:about/b:block_2", out string error);
            Assert.IsNotNull(nodes, error);
            Assert.AreEqual("poi:painting/b:block_5", nodes[nodes.Count - 1].Path);
            Assert.IsNull(registry.Resolve("b:" + Gallery, "", out error), "nothing in view: no place to read it under");
        }

        [Test]
        public void ListTargets_IsTheTreeRootFirst_AtMost60Rows_NamesNotIds()
        {
            var registry = Registry();
            var rows = registry.List(Painting);
            Assert.LessOrEqual(rows.Count, ShowTargetRegistry.ListMax);
            Assert.Greater(rows.Count, 10);
            Assert.AreEqual("poi:painting", rows[0].Path);
            Assert.AreEqual(CardShowTargets.PlaceKind, rows[0].Kind);
            Assert.IsTrue(rows.Any(r => r.Kind == CardShowTargets.SectionKind));
            Assert.IsTrue(rows.Any(r => r.Path.EndsWith("/b:" + Gallery)));
            Assert.IsTrue(rows.All(r => !string.IsNullOrEmpty(r.Name)));
            Assert.IsTrue(rows.All(r => registry.Resolve(r.Path) != null), "every listed path resolves");
            Assert.AreEqual(5, registry.List(Painting, 5).Count);
        }
    }
}
