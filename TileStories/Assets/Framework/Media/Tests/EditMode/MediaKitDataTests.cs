using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Media;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The media kit's two files as data (U-MD1a; MD-313, 314): app/media.json (family app.media) and media-kit.json (family media-kit):
    // both round-trip, an empty document inherits everything, the families are composed once, and the framework's values are the ones decided.
    [Category("Media")]
    public class MediaKitDataTests
    {
        private const string AppJson = "{\"format\":\"app.media\",\"version\":1,\"gallery\":{\"columns\":3,\"kinds_order\":[]}}";
        private const string KitJson = "{\"format\":\"media-kit\",\"version\":1,\"set\":{\"items\":[\"m_tinoco_1650\"]},\"changes\":{\"gallery\":{\"subrow\":\"on\"}}}";

        [Test]
        public void TheAppFile_AndTheWallsFile_ReadTheirExamples_AndRoundTrip()
        {
            var app = JsonUtility.FromJson<AppMediaDocument>(AppJson);
            Assert.AreEqual(("app.media", 1, 3), (app.format, app.version, app.gallery.columns));
            Assert.IsEmpty(app.gallery.kinds_order, "an empty list inherits the framework's order");
            Assert.AreEqual(JsonUtility.ToJson(app), JsonUtility.ToJson(JsonUtility.FromJson<AppMediaDocument>(JsonUtility.ToJson(app))));

            var kit = JsonUtility.FromJson<MediaKitDocument>(KitJson);
            Assert.AreEqual(("media-kit", 1), (kit.format, kit.version));
            CollectionAssert.AreEqual(new[] { "m_tinoco_1650" }, kit.set.items);
            Assert.AreEqual("on", kit.changes.gallery.subrow);
            Assert.AreEqual(JsonUtility.ToJson(kit), JsonUtility.ToJson(JsonUtility.FromJson<MediaKitDocument>(JsonUtility.ToJson(kit))));
        }

        [Test]
        public void EveryField_RoundTrips_ThroughTheCanonicalWriter()
        {
            var settings = new MediaKitSettings
            {
                gallery = new MediaGallerySettings
                {
                    subrow = "on", single_opens = "off", kinds_order = { "picture", "model" }, filter_bar_look = "tabs", collapse = "off", columns = 6,
                    periods = new MediaPeriodsSettings { look = "tabs", inner_open = "open" }, world_breaks = new[] { 420f, 300f },
                },
                item = new MediaItemSettings { leaving = "floating_video", stage_3d = "solid", invitations = "off" },
                animate = new MediaAnimateSettings { filter = "chips", view = "grid", plays_first = "off", scroll_to_list = "off" },
            };
            var app = new AppMediaDocument { gallery = settings.gallery, item = settings.item, animate = settings.animate };
            string text = CanonicalJsonWriter.RecordText(app, MediaRegistrations.AppMedia);
            Assert.AreEqual(JsonUtility.ToJson(app), JsonUtility.ToJson(JsonUtility.FromJson<AppMediaDocument>(text)));
            var kit = new MediaKitDocument { set = { items = { "m_a_1", "m_b_1" } }, changes = settings };
            Assert.AreEqual(JsonUtility.ToJson(kit), JsonUtility.ToJson(JsonUtility.FromJson<MediaKitDocument>(CanonicalJsonWriter.RecordText(kit, MediaRegistrations.Kit))));
        }

        [Test]
        public void AnEmptyDocument_InheritsEverything_AndWritesNothingButItsHeader()
        {
            var empty = new MediaKitSettings();
            Assert.IsTrue(empty.IsEmpty);
            var g = empty.gallery;
            Assert.AreEqual(("", "", "", "", -1), (g.subrow, g.single_opens, g.filter_bar_look, g.collapse, g.columns));
            Assert.IsEmpty(g.kinds_order);
            Assert.IsEmpty(g.world_breaks);
            Assert.AreEqual(("", ""), (g.periods.look, g.periods.inner_open));
            Assert.AreEqual(("", "", ""), (empty.item.leaving, empty.item.stage_3d, empty.item.invitations));
            Assert.AreEqual(("", "", "", ""), (empty.animate.filter, empty.animate.view, empty.animate.plays_first, empty.animate.scroll_to_list));
            Assert.IsFalse(new MediaKitSettings { gallery = { columns = 2 } }.IsEmpty);

            var app = (JsonObject)JsonTree.Parse(CanonicalJsonWriter.RecordText(new AppMediaDocument(), MediaRegistrations.AppMedia));
            CollectionAssert.AreEquivalent(new[] { "format", "version" }, app.Keys.ToArray());
            var kit = (JsonObject)JsonTree.Parse(CanonicalJsonWriter.RecordText(new MediaKitDocument(), MediaRegistrations.Kit));
            CollectionAssert.AreEquivalent(new[] { "format", "version" }, kit.Keys.ToArray());
        }

        [Test]
        public void TheTwoFamilies_AreComposedOnce_AtTheirFiles_AndHoldNoItemBar()
        {
            var all = AppDocumentFamilies.Build().All;
            Assert.AreEqual(1, all.Count(f => f.Id == "app.media"));
            Assert.AreEqual(1, all.Count(f => f.Id == "media-kit"));
            Assert.AreEqual(1, all.Count(f => f.Id == "media"), "the records family is still Wall's, once");
            var app = all.Single(f => f.Id == "app.media");
            var kit = all.Single(f => f.Id == "media-kit");
            Assert.AreEqual(("app/media.json", WallDocumentScope.App, WallDocumentKind.Record), (app.Path, app.Scope, app.Kind));
            Assert.AreEqual(("media-kit.json", WallDocumentScope.Wall, WallDocumentKind.Record), (kit.Path, kit.Scope, kit.Kind));
            Assert.AreEqual((typeof(AppMediaDocument), typeof(MediaKitDocument)), (app.RecordType, kit.RecordType));
            Assert.IsNull(typeof(MediaItemSettings).GetField("item_bar"), "the item bar has one home, 1.2.8 Page templates (MD-304)");
            CollectionAssert.IsEmpty(WallDocumentFamilyRegistry.Problems(all), "no two families claim one file or folder");
        }

        [Test]
        public void TheFrameworksValues_AreTheDecidedOnes()
        {
            Assert.AreEqual(("off", "off"), (MediaKitDefaults.Subrow, MediaKitDefaults.SingleOpens), "MD-129, 131");
            CollectionAssert.AreEqual(new[] { "model", "panorama", "animation", "then_now", "picture", "video", "audio" }, MediaKitDefaults.KindsOrder, "MD-128, MD-683: 3D . 360 . Animations . Then & now . Photos . Videos . Audio");
            Assert.AreEqual(("subrow", "header", "closed"), (MediaKitDefaults.FilterBarLook, MediaKitDefaults.PeriodsLook, MediaKitDefaults.PeriodsInnerOpen), "MD-127, 120, 147");
            CollectionAssert.AreEqual(new[] { 400f, 280f }, MediaKitDefaults.WorldBreaks, "MD-248");
            Assert.AreEqual("on", MediaKitDefaults.Collapse, "MD-130");
            Assert.AreEqual((2, 1, 6), (MediaKitDefaults.Columns, MediaKitDefaults.ColumnsMin, MediaKitDefaults.ColumnsMax), "MD-133, 338");
            Assert.AreEqual(("mini", "see_through", "on"), (MediaKitDefaults.Leaving, MediaKitDefaults.Stage3d, MediaKitDefaults.Invitations), "MD-274, 252, 118");
            Assert.AreEqual(("by_group", "list", "on", "on"), (MediaKitDefaults.AnimateFilter, MediaKitDefaults.AnimateView, MediaKitDefaults.PlaysFirst, MediaKitDefaults.ScrollToList), "MD-265, 255, 140, 153");
        }
    }
}
