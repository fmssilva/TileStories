using NUnit.Framework;
using UnityEngine;
using TileStories.Data;
using TileStories.Media;

namespace TileStories.Editor.Tests
{
    // MediaKitRule (MD-313, 361): each kit field is this wall's change, else the App tab's, else the framework's; columns clamped 1-6;
    // world_breaks keeps two values; Where names the layer for the Editor's greyed «inherits · …» text.
    [Category("Media")]
    public class MediaKitRuleTests
    {
        private const string AppJson = "{\"format\":\"app.media\",\"version\":1,\"gallery\":{\"columns\":3,\"subrow\":\"on\"}}";
        private const string KitJson = "{\"format\":\"media-kit\",\"version\":1,\"set\":{\"items\":[\"m_wall_1\"]},\"changes\":{\"gallery\":{\"columns\":4}}}";

        [Test]
        public void TheBriefsKit_ColumnsFromThisWall_SubrowFromTheAppTab_TheRestFromTheFramework()
        {
            var app = JsonUtility.FromJson<AppMediaDocument>(AppJson);
            var kit = JsonUtility.FromJson<MediaKitDocument>(KitJson);
            var s = MediaKitRule.Resolve(app, kit);
            Assert.AreEqual((4, "on", "off"), (s.gallery.columns, s.gallery.subrow, s.gallery.single_opens));
            CollectionAssert.AreEqual(MediaKitDefaults.KindsOrder, s.gallery.kinds_order, "an empty kit order runs the framework's, md-22's (MD-683)");
            Assert.AreEqual((MediaKitRule.ThisWall, MediaKitRule.AppTab, MediaKitRule.Framework),
                (MediaKitRule.Where(app, kit, "gallery.columns"), MediaKitRule.Where(app, kit, "gallery.subrow"), MediaKitRule.Where(app, kit, "gallery.single_opens")));
        }

        [Test]
        public void NoFiles_GiveTheFrameworksValues_ForEveryField()
        {
            var s = MediaKitRule.Resolve(null, null);
            var g = s.gallery;
            Assert.AreEqual((MediaKitDefaults.Subrow, MediaKitDefaults.SingleOpens, MediaKitDefaults.FilterBarLook, MediaKitDefaults.Collapse, MediaKitDefaults.Columns),
                (g.subrow, g.single_opens, g.filter_bar_look, g.collapse, g.columns));
            Assert.AreEqual((MediaKitDefaults.PeriodsLook, MediaKitDefaults.PeriodsInnerOpen), (g.periods.look, g.periods.inner_open));
            CollectionAssert.AreEqual(MediaKitDefaults.WorldBreaks, g.world_breaks);
            Assert.AreEqual((MediaKitDefaults.Leaving, MediaKitDefaults.Stage3d, MediaKitDefaults.Invitations), (s.item.leaving, s.item.stage_3d, s.item.invitations));
            Assert.AreEqual((MediaKitDefaults.AnimateFilter, MediaKitDefaults.AnimateView, MediaKitDefaults.PlaysFirst, MediaKitDefaults.ScrollToList),
                (s.animate.filter, s.animate.view, s.animate.plays_first, s.animate.scroll_to_list));
            foreach (string field in MediaKitRule.Fields)
                Assert.AreEqual(MediaKitRule.Framework, MediaKitRule.Where(null, null, field), field);
        }

        [Test]
        public void ColumnsAreClamped_AndWorldBreaksNeedTwoValues()
        {
            var high = new MediaKitDocument { changes = { gallery = { columns = 9, world_breaks = new[] { 500f } } } };
            var s = MediaKitRule.Resolve(null, high);
            Assert.AreEqual(MediaKitDefaults.ColumnsMax, s.gallery.columns);
            CollectionAssert.AreEqual(MediaKitDefaults.WorldBreaks, s.gallery.world_breaks, "one value inherits");
            Assert.AreEqual(MediaKitRule.Framework, MediaKitRule.Where(null, high, "gallery.world_breaks"));
            var low = new MediaKitDocument { changes = { gallery = { columns = 0, world_breaks = new[] { 420f, 300f } } } };
            s = MediaKitRule.Resolve(null, low);
            Assert.AreEqual(MediaKitDefaults.ColumnsMin, s.gallery.columns, "0 is set (not -1) and clamps to 1");
            CollectionAssert.AreEqual(new[] { 420f, 300f }, s.gallery.world_breaks);
        }

        // U-MD6a (MD-485, 526, 72, 529): the point label and the full screen commands' seconds resolve like every field; empty = entry, 2 s
        [Test]
        public void PointLabel_AndFullControls_ResolveThroughTheLayers_EmptyIsEntryAndTwoSeconds_SecondsClamped()
        {
            var none = MediaKitRule.Resolve(null, null);
            Assert.AreEqual(("entry", 2f), (none.item.point_label, none.item.full_controls_s));
            var app = JsonUtility.FromJson<AppMediaDocument>("{\"item\":{\"point_label\":\"panel\",\"full_controls_s\":3}}");
            var s = MediaKitRule.Resolve(app, null);
            Assert.AreEqual(("panel", 3f), (s.item.point_label, s.item.full_controls_s));
            Assert.AreEqual((MediaKitRule.AppTab, MediaKitRule.AppTab), (MediaKitRule.Where(app, null, "item.point_label"), MediaKitRule.Where(app, null, "item.full_controls_s")));
            var kit = new MediaKitDocument { changes = { item = { full_controls_s = 1.5f } } };
            s = MediaKitRule.Resolve(app, kit);
            Assert.AreEqual(("panel", 1.5f), (s.item.point_label, s.item.full_controls_s), "the wall's seconds win, the App tab's label stays");
            Assert.AreEqual(MediaKitRule.ThisWall, MediaKitRule.Where(app, kit, "item.full_controls_s"));
            Assert.AreEqual(MediaKitDefaults.FullControlsMax, MediaKitRule.Resolve(null, new MediaKitDocument { changes = { item = { full_controls_s = 9f } } }).item.full_controls_s);
            Assert.AreEqual(MediaKitDefaults.FullControlsMin, MediaKitRule.Resolve(null, new MediaKitDocument { changes = { item = { full_controls_s = 0f } } }).item.full_controls_s,
                "0 is set (not -1) and clamps to 1");
            Assert.IsTrue(new MediaItemSettings().IsEmpty, "a fresh item section is empty (-1 = inherit)");
        }

        [Test]
        public void TheResolvedValues_AreCopies_NeverTheFilesOwnLists()
        {
            var app = new AppMediaDocument { gallery = { kinds_order = { "picture", "video" } } };
            var s = MediaKitRule.Resolve(app, null);
            s.gallery.kinds_order.Add("audio");
            CollectionAssert.AreEqual(new[] { "picture", "video" }, app.gallery.kinds_order);
            Assert.IsFalse(MediaKitRule.IsSet(app, "no.such.field"));
        }

        // MD-674: a card block's «Captions on at start» and «Speeds»: its own value wins; empty = As the media kit (the kit as resolved)
        [Test]
        public void ABlocksCaptions_OwnOnOrOff_ElseTheKits()
        {
            var on = MediaKitRule.Resolve(null, null);
            var off = MediaKitRule.Resolve(JsonUtility.FromJson<AppMediaDocument>("{\"item\":{\"captions\":\"off\"}}"), null);
            Assert.IsTrue(MediaKitRule.Captions("", on), "empty = the kit: the framework's On (MD-10)");
            Assert.IsFalse(MediaKitRule.Captions("", off), "empty = the kit: the App tab's Off");
            Assert.IsFalse(MediaKitRule.Captions("off", on), "a block's Off wins over the kit's On");
            Assert.IsTrue(MediaKitRule.Captions("on", off), "a block's On wins over the kit's Off");
            Assert.IsTrue(MediaKitRule.Captions("", null), "no kit = the framework's");
        }

        [Test]
        public void ABlocksSpeeds_OwnPreset_ElseTheKits()
        {
            var framework = MediaKitRule.Resolve(null, null);
            var wide = MediaKitRule.Resolve(JsonUtility.FromJson<AppMediaDocument>("{\"item\":{\"speeds\":\"wide\"}}"), null);
            Assert.AreEqual(MediaKitDefaults.Speeds, MediaKitRule.Speeds("", framework), "empty = the kit: Narration");
            Assert.AreEqual("wide", MediaKitRule.Speeds("", wide), "empty = the App tab's Wide");
            Assert.AreEqual("off", MediaKitRule.Speeds("off", wide), "a block's own preset wins");
            Assert.AreEqual((MediaKitDefaults.Captions, "wide", ""),
                (MediaKitRule.ItemValue(framework, "item.captions"), MediaKitRule.ItemValue(wide, "item.speeds"), MediaKitRule.ItemValue(wide, "item.other")));
        }

        // MD-156: the Best of tiles' Autoplay and Hand demo, On unless a layer says Off (WCAG 2.2.2: the author can stop the loop)
        [Test]
        public void BestOfAutoplayAndHandDemo_OnByDefault_TheWallsOffWins()
        {
            var s = MediaKitRule.Resolve(null, null);
            Assert.AreEqual((MediaKitDefaults.On, MediaKitDefaults.On), (s.gallery.autoplay, s.gallery.hand_demo));
            var app = JsonUtility.FromJson<AppMediaDocument>("{\"gallery\":{\"autoplay\":\"off\"}}");
            var kit = new MediaKitDocument { changes = { gallery = { hand_demo = "off", autoplay = "on" } } };
            s = MediaKitRule.Resolve(app, kit);
            Assert.AreEqual(("on", "off"), (s.gallery.autoplay, s.gallery.hand_demo));
            Assert.AreEqual((MediaKitRule.ThisWall, MediaKitRule.AppTab), (MediaKitRule.Where(app, kit, "gallery.hand_demo"), MediaKitRule.Where(app, null, "gallery.autoplay")));
            Assert.IsFalse(app.gallery.IsEmpty, "a set autoplay is not empty");
        }
    }
}
