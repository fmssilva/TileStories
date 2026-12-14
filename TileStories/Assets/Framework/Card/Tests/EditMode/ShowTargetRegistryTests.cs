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
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // ShowTargetRegistry + CardShowTargets (DC-211, DC-213) on the shipped wall's data (no card on screen): one resolver per prefix,
    // a named error for a prefix nobody registers and for a wrong id (naming what exists), the reach of each node (Half · bar ·
    // scroll · link · none), "@" areas under a picture, a picture's named details (d:, its media record's regions, U-DC16), paths
    // relative to what is in view, and list_targets' rows (at most 60). A Best of tile named under its place comes back through its
    // section and block (Expand, two levels: U-MD12).
    [Category("Card")]
    public class ShowTargetRegistryTests
    {
        private const string Painting = "painting", Gallery = "block_5", ZoomImage = "block_10";
        private static WallConfigData _wall;

        private static ShowTargetRegistry Registry(IReadOnlyList<MediaRecord> media = null)
        {
            _wall ??= TestWall.Load();
            return AppShowTargets.Build(() => _wall.pois, () => _wall.card_settings, () => media);
        }

        // A media record for the gallery's 2nd picture with the tower and the fountain (the Lab's g3 regions)
        private static List<MediaRecord> GalleryDetails()
        {
            _wall ??= TestWall.Load();
            string file = BlockMediaRule.Images(_wall.pois.Single(p => p.id == Painting).card.blocks.Single(b => b.key == Gallery))[1];
            return new List<MediaRecord>
            {
                new MediaRecord
                {
                    id = "m_painting_1", file = file, regions = new List<MediaRegion>
                    {
                        new MediaRegion { id = "torreao", name = new List<ScopeCell> { new("en", "the tower"), new("pt", "o torreão") }, rect = new[] { 0f, 0.2f, 0.25f, 0.42f } },
                        new MediaRegion { id = "fonte", name = new List<ScopeCell> { new("en", "the fountain") }, rect = new[] { 0.34f, 0.5f, 0.34f, 0.34f } },
                    },
                },
            };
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
            StringAssert.Contains("the Media domain", error, "p: resolves under a 3D/360 item, in the Media domain");
            Assert.AreEqual(error, registry.LastError);
        }

        [Test]
        public void TheRunningApp_RegistersTheWallsW_ItsErrorsNamed()
        {
            var registry = AppShowTargets.Build();
            Assert.IsTrue(registry.Has(ShowTarget.Wall), "the app's registry holds the wall's w: (U-DC11)");
            Assert.IsNull(registry.Resolve("w:north_tower", "", out string error));
            StringAssert.Contains("no wall is running", error, "no wall: a named error, never a throw");
            var wall = new ShowTargetRegistry();
            new WallShowTargets(() => null).RegisterInto(wall);
            Assert.Throws<ArgumentException>(() => new WallShowTargets(() => null).RegisterInto(wall), "w: once");
            // - the box's sub-area: bilinear in the 4 corners (a box seen in perspective stays a quad)
            var box = new[] { new Vector3(0, 1, 0), new Vector3(2, 1, 0), new Vector3(2, -1, 0), new Vector3(0, -1, 0) };
            var q = WallShowTargets.Inside(box, new Rect(0.5f, 0.5f, 0.5f, 0.5f));
            Assert.AreEqual(new Vector3(1, 0, 0), q[0]);
            Assert.AreEqual(new Vector3(2, -1, 0), q[2]);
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
            StringAssert.Contains("no d:torreao in", error, "a picture with no details: the error says so");
            StringAssert.Contains("there is none", error);
        }

        [Test]
        public void ANamedDetail_ResolvesThroughThePicturesMediaRecord_ByName_UnderItsPictureOnly()
        {
            var registry = Registry(GalleryDetails());
            var nodes = registry.Resolve("poi:" + Painting + "/b:" + Gallery + "/m:1/d:torreao", "", out string error);
            Assert.IsNotNull(nodes, error);
            var detail = nodes[nodes.Count - 1];
            Assert.AreEqual(CardShowTargets.DetailKind, detail.Kind);
            Assert.AreEqual(ShowTarget.Detail, detail.Prefix);
            Assert.AreEqual("the tower", detail.Name, "by its name in the visitor's language (the author's view: the first), never its id");
            Assert.AreEqual(ReachKind.None, detail.Reach.Kind, "a detail is in its picture already");
            Assert.IsNull(detail.Rect(), "no card on screen: no live rect");

            // - the picture lists its details (list_targets, the 7.5 table, the picker)
            var picture = nodes[nodes.Count - 2];
            CollectionAssert.AreEqual(new[] { "torreao", "fonte" }, registry.Children(picture).Select(n => n.Id).ToList());
            Assert.IsTrue(registry.List(Painting, int.MaxValue).Any(r => r.Kind == CardShowTargets.DetailKind && r.Name == "the fountain"));

            // - a deleted detail: the error names the ones that are there; another picture of the block has none
            Assert.IsNull(registry.Resolve("poi:" + Painting + "/b:" + Gallery + "/m:1/d:palace", "", out error));
            StringAssert.Contains("the tower (d:torreao)", error);
            Assert.IsNull(registry.Resolve("poi:" + Painting + "/b:" + Gallery + "/m:0/d:torreao", "", out error), "the details belong to their picture");
            Assert.IsNull(registry.Resolve("poi:" + Painting + "/b:" + Gallery + "/d:torreao", "", out error));
            StringAssert.Contains("a detail sits under a picture", error);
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

        [Test]
        public void ABestOfTile_NamedUnderItsPlace_ComesBackThroughItsSectionAndBlock()
        {
            _wall ??= TestWall.Load();
            var images = BlockMediaRule.Images(_wall.pois.Single(p => p.id == Painting).card.blocks.Single(b => b.key == Gallery));
            var records = images.Select((f, i) => new MediaRecord { id = "m_t" + i, file = f, kind = i == 0 ? MediaRecordKinds.Animation : MediaRecordKinds.Picture }).ToList();
            var registry = Registry(records);
            var nodes = registry.Resolve("poi:" + Painting + "/m:m_t0", "", out string error);
            Assert.IsNotNull(nodes, error);
            var full = registry.Expand(nodes);
            StringAssert.EndsWith("/b:" + BlockStackBuilder.MediaMainKey + "/m:m_t0", full.Last().Path);
            CollectionAssert.AreEqual(new[] { ReachKind.SheetStop, ReachKind.BarItem, ReachKind.Scroll, ReachKind.Link }, full.Select(n => n.Reach.Kind).ToList(),
                "the card's bar item, the block, the tile (two levels put back)");
        }
    }
}
