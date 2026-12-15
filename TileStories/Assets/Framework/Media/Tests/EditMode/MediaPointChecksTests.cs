using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.AppShell;
using TileStories.Card;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // Points & links, read for the Editor (MediaPointChecks, MD-441..443) on the shipped wall's data in code: a record's home is the
    // first place, in the wall's order, whose set holds it (none = ""); a broken link says why by name (gone, or needs a place), an empty
    // opens is a label and never broken; 9.6's «Broken links» line holds each by place, media and point NAME, never an id; «Linked from»
    // lists the points that open a record or one of its points, and no other.
    [Category("Media")]
    public class MediaPointChecksTests
    {
        private const string Painting = "painting", Gallery = "block_5", Lamp = "lamp";

        private static WallDocumentSet Wall(out List<MediaRecord> records)
        {
            var documents = new WallDocumentSet { Config = TestWall.LoadWithoutSwitches() };
            documents.FillMissing(AppDocumentFamilies.Build());
            records = documents.Items(WallRegistrations.Media);
            string file = BlockMediaRule.Images(documents.Config.pois.Single(p => p.id == Painting).card.blocks.Single(b => b.key == Gallery))[1];
            // - the painting's picture (a box, a gone link, an empty one), a 360 in no place's set that links by a relative path, the
            //   lamp's 3D that opens the picture's box by an absolute path
            records.Add(new MediaRecord
            {
                id = "m_painting_1", file = file, name = "Before 1755", regions = new List<MediaRegion>
                {
                    new MediaRegion { id = "dtower", name = new List<ScopeCell> { new("en", "The tower") }, rect = new[] { 0f, 0.2f, 0.25f, 0.42f } },
                    new MediaRegion { id = "dkiln", name = new List<ScopeCell> { new("en", "The kiln") }, rect = new[] { 0.5f, 0.5f, 0.1f, 0.1f }, opens = "m:m_gone" },
                },
            });
            records.Add(new MediaRecord
            {
                id = "m_view", kind = MediaRecordKinds.Panorama, file = "view.jpg", name = "The view",
                panorama = new MediaPanorama { points = new List<MediaPoint> { new MediaPoint { id = "pa1b2c3", name = new List<ScopeCell> { new("en", "Chapel") }, opens = "m:m_painting_1/d:dtower" } } },
            });
            records.Add(new MediaRecord
            {
                id = "m_lamp_3d", kind = MediaRecordKinds.Model, file = "lamp.glb", name = "Lamp",
                model = new MediaModel { points = new List<MediaPoint> { new MediaPoint { id = "p8c01d2", name = new List<ScopeCell> { new("en", "Look up") }, opens = "poi:painting/m:m_painting_1/d:dtower" } } },
            });
            documents.Config.pois.Single(p => p.id == Lamp).media = new PlaceMediaSet { items = new List<string> { "m_lamp_3d" } };
            return documents;
        }

        private static MediaRecord Rec(List<MediaRecord> records, string id) => records.Single(r => r.id == id);

        [Test]
        public void TheHome_IsTheFirstPlaceInTheWallsOrder_NoneIsEmpty()
        {
            var docs = Wall(out var records);
            Assert.AreEqual("poi:" + Painting, MediaRecordRows.HomeOf(docs, Rec(records, "m_painting_1")), "the card's picture, implicitly in the painting's set");
            Assert.AreEqual("poi:" + Lamp, MediaRecordRows.HomeOf(docs, Rec(records, "m_lamp_3d")));
            Assert.AreEqual("", MediaRecordRows.HomeOf(docs, Rec(records, "m_view")), "in no place's set: it needs a place");

            // - in two places' sets: the first in the wall's order, whichever that is
            var lamp = docs.Config.pois.Single(p => p.id == Lamp);
            lamp.media.items.Add("m_painting_1");
            var places = MediaRecordRows.PlacesOf(docs, Rec(records, "m_painting_1"));
            CollectionAssert.AreEqual(new[] { Painting, Lamp }.OrderBy(id => docs.Config.pois.FindIndex(p => p.id == id)).ToList(), places.Select(p => p.id).ToList());
            Assert.AreEqual("poi:" + places[0].id, MediaRecordRows.HomeOf(docs, Rec(records, "m_painting_1")));
        }

        [Test]
        public void ABrokenLink_SaysWhyByName_AnEmptyOpensIsALabel_AWholeLinkIsFine()
        {
            var docs = Wall(out var records);
            var broken = MediaPointChecks.Broken(docs);
            CollectionAssert.AreEquivalent(new[] { ("m_painting_1", "dkiln"), ("m_view", "pa1b2c3") }, broken.Select(b => (b.Record.id, b.PointId)).ToList(),
                "the tower has no opens (a label), the 3D's link is whole");
            string nearest = MediaPointChecks.RegistryOf(docs, records).Resolve("poi:" + Painting).Last().Name;
            Assert.AreEqual(MediaPointChecks.Gone + "; the nearest is " + nearest, broken.Single(b => b.PointId == "dkiln").Words, "gone: the nearest by name");
            Assert.AreEqual(MediaPointChecks.NeedsAPlace, broken.Single(b => b.PointId == "pa1b2c3").Words, "no place: it needs one");
            Assert.AreEqual("2. The kiln", broken.Single(b => b.PointId == "dkiln").Title, "the point's table title");
        }

        [Test]
        public void TheWords_NeedAPlaceOnlyForARelativeLinkWithNoRoot()
        {
            Assert.AreEqual(MediaPointChecks.Gone, MediaPointChecks.Words("poi:gone", new ShowNearest(null, "poi:gone", "")), "an absolute link: gone, nothing nearer");
            Assert.AreEqual(MediaPointChecks.NeedsAPlace, MediaPointChecks.Words("b:b_story", new ShowNearest(null, "b:b_story", "")));
        }

        [Test]
        public void Line96_HoldsEachBrokenLinkByNames_NeverAnId_AndNothingIsUnplaced()
        {
            var docs = Wall(out _);
            CollectionAssert.IsEmpty(PublishChecks.Problems, "every [PublishCheck] fits and names one row");
            CollectionAssert.IsEmpty(PublishChecks.Unplaced(EditorIndex.Shared, PublishChecks.All.Keys), "every check's row carries a check in the index");
            var line = PublishChecks.Lines(EditorIndex.Shared, "publish.data-checks", docs, PublishChecks.All).Single(l => l.RowId == MediaPointRows.PointsRow);
            Assert.AreEqual(("Broken links", PublishLine.States.ToLookAt, "warn"), (line.Name, line.State, line.Severity), "a warning, never 9.7's block");
            Assert.AreEqual(0, PublishChecks.Lines(EditorIndex.Shared, "publish.before-a-build", docs, PublishChecks.All).Count(l => l.RowId == MediaPointRows.PointsRow), "9.7 has no such line");
            var painting = MediaRecordRows.PlaceName(docs.Config.pois.Single(p => p.id == Painting));
            Assert.AreEqual(2, line.Count);
            Assert.IsTrue(line.Items.Any(i => i.StartsWith(painting + " · Before 1755 › 2. The kiln: " + MediaPointChecks.Gone)), "by place, media and point");
            Assert.IsTrue(line.Items.Contains("No place · The view › 1. Chapel: " + MediaPointChecks.NeedsAPlace));
            foreach (string id in new[] { "m_painting_1", "m_view", "dkiln", "dtower", "pa1b2c3", "m_gone", "m:" })
                foreach (string item in line.Items) StringAssert.DoesNotContain(id, item, "no id in any item");
        }

        [Test]
        public void TheLivingRoom_HasNoBrokenLink()
        {
            var docs = new WallDocumentSet { Config = TestWall.LoadWithoutSwitches() };
            docs.FillMissing(AppDocumentFamilies.Build());
            var line = PublishChecks.Lines(EditorIndex.Shared, "publish.data-checks", docs, PublishChecks.All).Single(l => l.RowId == MediaPointRows.PointsRow);
            Assert.AreEqual(PublishLine.States.Ready, line.State);
        }

        [Test]
        public void LinkedFrom_ListsThePointsThatOpenTheRecordOrItsPoints_AndNoOther()
        {
            var docs = Wall(out var records);
            var from = MediaPointChecks.LinkedFrom(docs, Rec(records, "m_painting_1"));
            Assert.AreEqual(new[] { ("m_lamp_3d", "p8c01d2", "1. Look up") }, from.Select(s => (s.Record.id, s.PointId, s.Title)).ToArray(),
                "a 3D's point opens the picture's box; the 360's relative link has no place, so it is broken, not linked");
            Assert.IsEmpty(MediaPointChecks.LinkedFrom(docs, Rec(records, "m_lamp_3d")), "nothing opens the lamp");
            Assert.IsEmpty(MediaPointChecks.LinkedFrom(docs, Rec(records, "m_view")), "a link to another record is not listed here");
        }
    }
}
