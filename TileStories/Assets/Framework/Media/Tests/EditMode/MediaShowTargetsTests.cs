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
    // MediaShowTargets (U-MD16a; MD-411, 425) through the app's registry on the shipped wall's data: m:<record> under a place resolves
    // only when the record is in that place's set (implicit: the card's files; explicit: media.items), else the error names the set's
    // items; d: under the item is its region; p: under a 360's or 3D's item is its point; the backlinks and the broken links read the
    // same registry (Nearest), and a record in no place's set is broken: it needs a place (MD-430). With an opener (the running app) an
    // item is a Link its show opens, and a point's show moves the open page (U-MD12).
    [Category("Media")]
    public class MediaShowTargetsTests
    {
        private const string Painting = "painting", Gallery = "block_5", Lamp = "lamp";
        private static WallConfigData _wall;

        private static POIData Place(string id) => (_wall ??= TestWall.Load()).pois.Single(p => p.id == id);

        // The gallery's 2nd picture with two regions (implicitly in the painting's set), a 360 in no place's set, a 3D for the lamp
        private static List<MediaRecord> Records()
        {
            string file = BlockMediaRule.Images(Place(Painting).card.blocks.Single(b => b.key == Gallery))[1];
            return new List<MediaRecord>
            {
                new MediaRecord
                {
                    id = "m_painting_1", file = file, name = "Before 1755", regions = new List<MediaRegion>
                    {
                        new MediaRegion { id = "torreao", name = new List<ScopeCell> { new("en", "the tower") }, rect = new[] { 0f, 0.2f, 0.25f, 0.42f } },
                        new MediaRegion { id = "kiln", name = new List<ScopeCell> { new("en", "the kiln") }, time = new[] { 12.5f }, opens = "m:m_gone" },
                    },
                },
                new MediaRecord
                {
                    id = "m_view", kind = MediaRecordKinds.Panorama, file = "view.jpg",
                    panorama = new MediaPanorama { points = new List<MediaPoint> { new MediaPoint { id = "p1a2b3c", opens = "m:m_painting_1/d:torreao" } } },
                },
                new MediaRecord
                {
                    id = "m_lamp_3d", kind = MediaRecordKinds.Model, file = "lamp.glb",
                    model = new MediaModel { points = new List<MediaPoint> { new MediaPoint { id = "p8c01d2", name = new List<ScopeCell> { new("en", "the wick") }, opens = "poi:painting/m:m_painting_1/d:torreao" } } },
                },
            };
        }

        private static ShowTargetRegistry Registry(List<MediaRecord> records) =>
            AppShowTargets.Build(() => (_wall ??= TestWall.Load()).pois, () => _wall.card_settings, () => records);

        // The lamp's set made explicit (its 3D only) for the test's length
        private static T WithLampSet<T>(System.Func<T> body)
        {
            var place = Place(Lamp);
            var before = place.media;
            place.media = new PlaceMediaSet { items = new List<string> { "m_lamp_3d" } };
            try { return body(); }
            finally { place.media = before; }
        }

        [Test]
        public void AnItem_ResolvesUnderAPlace_OnlyWhenInItsSet()
        {
            var registry = Registry(Records());
            var nodes = registry.Resolve("poi:" + Painting + "/m:m_painting_1", "", out string error);
            Assert.IsNotNull(nodes, error);
            var item = nodes.Last();
            Assert.AreEqual((MediaShowTargets.ItemKind, "Before 1755", ReachKind.None), (item.Kind, item.Name, item.Reach.Kind));
            Assert.IsFalse(item.Show(""), "no item page until U-MD6");

            Assert.IsNull(registry.Resolve("poi:" + Painting + "/m:m_view", "", out error), "a record in no place's set");
            StringAssert.Contains("no m:m_view in", error);
            StringAssert.Contains("Before 1755 (m:m_painting_1)", error, "the error names the set's items");

            WithLampSet(() =>
            {
                Assert.IsNotNull(registry.Resolve("poi:" + Lamp + "/m:m_lamp_3d", "", out string e), e);
                Assert.IsNull(registry.Resolve("poi:" + Lamp + "/m:m_painting_1", "", out e), "explicit: only its items");
                StringAssert.Contains("there is: lamp.glb (m:m_lamp_3d)", e, "no name: the file's name");
                return 0;
            });
        }

        [Test]
        public void PointsUnderAnItem_DUnderAPicture_PUnderA3DOr360()
        {
            var registry = Registry(Records());
            var detail = registry.Resolve("poi:" + Painting + "/m:m_painting_1/d:kiln", "", out string error);
            Assert.IsNotNull(detail, error);
            Assert.AreEqual((MediaShowTargets.PointKind, "the kiln"), (detail.Last().Kind, detail.Last().Name));
            CollectionAssert.AreEqual(new[] { "torreao", "kiln" }, registry.Children(detail[detail.Count - 2]).Select(n => n.Id).ToList());

            WithLampSet(() =>
            {
                var point = registry.Resolve("poi:" + Lamp + "/m:m_lamp_3d/p:p8c01d2", "", out string e);
                Assert.IsNotNull(point, e);
                Assert.AreEqual("the wick", point.Last().Name);
                Assert.IsNull(registry.Resolve("poi:" + Lamp + "/m:m_lamp_3d/p:pnone00", "", out e));
                StringAssert.Contains("the wick (p:p8c01d2)", e, "an unknown point: the registry names the ones there");
                return 0;
            });
            Assert.IsNull(registry.Resolve("poi:" + Painting + "/m:m_painting_1/p:p1a2b3c", "", out error), "a picture has no p:");
            StringAssert.Contains("the Media domain", error);

            // - the gallery's picture by index is still the card's, with its details as before
            var byIndex = registry.Resolve("poi:" + Painting + "/b:" + Gallery + "/m:1/d:torreao", "", out error);
            Assert.IsNotNull(byIndex, error);
            Assert.AreEqual(CardShowTargets.DetailKind, byIndex.Last().Kind);
        }

        [Test]
        public void Backlinks_AndBrokenLinks_ReadTheRegistry()
        {
            var records = Records();
            var registry = Registry(records);
            string RootOf(MediaRecord r) => r.id == "m_painting_1" ? "poi:" + Painting : r.id == "m_lamp_3d" ? "poi:" + Lamp : "";

            var back = BacklinkRule.Of(records, RootOf, ShowTarget.Absolute);
            CollectionAssert.AreEquivalent(new[] { ("m_lamp_3d", "p8c01d2") }, back["poi:painting/m:m_painting_1/d:torreao"]);
            CollectionAssert.AreEquivalent(new[] { ("m_painting_1", "kiln") }, back["poi:painting/m:m_gone"]);
            CollectionAssert.AreEquivalent(new[] { ("m_view", "p1a2b3c") }, back["m:m_painting_1/d:torreao"], "no place: stays as written");

            var broken = WithLampSet(() => LinkCheckRule.Broken(records, RootOf, registry.Nearest));
            CollectionAssert.AreEquivalent(new[] { ("m_painting_1", "kiln"), ("m_view", "p1a2b3c") }, broken.Select(b => (b.Record, b.Point)).ToList(),
                "the 3D's link is whole");
            var gone = broken.Single(b => b.Point == "kiln").Nearest;
            Assert.AreEqual(("m:m_gone", "poi:painting"), (gone.Missing, gone.Deepest.Path));
            var noPlace = broken.Single(b => b.Point == "p1a2b3c").Nearest;
            Assert.IsEmpty(noPlace.Found);
            StringAssert.Contains("needs a place", noPlace.Why, "a record in no place's set: broken, it needs a place (MD-430)");
        }

        [Test]
        public void AnItemUnderAPlace_IsALinkThatOpensIt_AndItsPointMovesTheOpenPage()
        {
            string opened = "", followed = "";
            var records = Records();
            var set = new MediaSet("poi:p", records);
            var targets = new MediaShowTargets(() => records, _ => set, null,
                (subject, record) => { opened = subject + " " + record; return true; }, path => { followed = path; return true; });
            var place = new ShowNode { Path = "poi:p", Prefix = ShowTarget.Place, Id = "p", Name = "P" };
            var item = targets.Resolve(place, new ShowTarget.Segment(ShowTarget.Media, "m_view"), out string error);
            Assert.IsNotNull(item, error);
            Assert.AreEqual(ReachKind.Link, item.Reach.Kind, "it lands on the item (MD-326: GuideShow)");
            Assert.IsTrue(item.Show(""));
            Assert.AreEqual("poi:p m_view", opened);
            var point = targets.Children(item).Single(n => n.Id == "p1a2b3c");
            Assert.IsTrue(point.Show(""));
            Assert.AreEqual("poi:p/m:m_view/p:p1a2b3c", followed, "the open page moves to the point (MediaService.Follow)");
            var plain = new MediaShowTargets(() => records, _ => set, null).Resolve(place, new ShowTarget.Segment(ShowTarget.Media, "m_view"), out error);
            Assert.AreEqual(ReachKind.None, plain.Reach.Kind, "no opener (the Editor's table): no reach");
        }
    }
}
