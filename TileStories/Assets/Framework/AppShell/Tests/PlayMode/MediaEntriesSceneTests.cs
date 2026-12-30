// Entries into Media from the card on the real LivingRoom.
// A tile tap opens that item, Back returns to the card; "Explore all" opens the gallery.
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Card;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("AppShell")]
    [Category("Media")]
    public class MediaEntriesSceneTests : SearchSceneFixture
    {
        private const string Place = "painting";
        private MediaService Media => MediaService.Of(Session);
        private PlaceMediaSet _before;

        private static List<MediaRecord> Records() => new List<MediaRecord>
        {
            new MediaRecord { id = "m_e_anim", kind = MediaRecordKinds.Animation, preview = new MediaPreview { image = "images/paco_hotspots.jpg" } },
            new MediaRecord { id = "m_e_square", kind = MediaRecordKinds.Video, file = "images/paco_gallery_2.jpg", picture = new List<string> { "images/paco_gallery_2.jpg" } },
            new MediaRecord { id = "m_e_procession", file = "images/paco_hotspots.jpg" },
            new MediaRecord { id = "m_e_tower", file = "images/castle_photo_1.jpg" },
            new MediaRecord { id = "m_e_then", file = "images/paco_before_1755.jpg" },
        };

        private static List<MediaRecord> MotionRecords() => new List<MediaRecord>
        {
            new MediaRecord { id = "m_e_anim", kind = MediaRecordKinds.Animation, name = "Lights on at dusk", preview = new MediaPreview { image = "images/paco_hotspots.jpg" } },
            new MediaRecord { id = "m_e_model", kind = MediaRecordKinds.Model, file = "default:azulejo_arch" },
            new MediaRecord { id = "m_e_pano", kind = MediaRecordKinds.Panorama, file = "default:tiled_room_360" },
            new MediaRecord { id = "m_e_anim_2", kind = MediaRecordKinds.Animation, preview = new MediaPreview { image = "images/paco_gallery_2.jpg" } },
            new MediaRecord { id = "m_e_procession", file = "images/paco_hotspots.jpg" },
            new MediaRecord { id = "m_e_tower", file = "images/castle_photo_1.jpg" },
        };

        [UnityTearDown]
        public IEnumerator Restore()
        {
            VisitorMotion.Restore();
            if (Media.IsOpen) Media.Close();
            AppScreens.Router?.ClosePath();
            CardHost.Of(Session)?.UseMedia(null);
            var place = Session.Config?.pois?.FirstOrDefault(p => p != null && p.id == Place);
            if (place != null && _before != null) place.media = _before;
            yield return null;
        }

        private IEnumerator OpenCardAtTheBestOf(List<MediaRecord> records = null)
        {
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            records ??= Records();
            CardHost.Of(Session).UseMedia(records);
            var place = Session.Config.pois.First(p => p != null && p.id == Place);
            _before = place.media;
            place.media = new PlaceMediaSet { items = records.Select(r => r.id).ToList() };
            SelectionEventBus.Clear();
            yield return CardTestInput.UntilSettled(Card.Sheet);
            SelectionEventBus.Select(Place);
            yield return CardTestInput.UntilSettled(Card.Sheet);
            Card.ShowAt(Place, BlockStackBuilder.MediaMainKey);
            yield return CardTestInput.Settle(0.8f);
            Assert.IsNotNull(Look, "the painting's card shows the Best of (MD-142 auto, MD-669 in About)");
        }

        private VisualElement Look => Card.Sheet.Stack.Scroll.Q(className: MediaPreviewView.Block);

        private MediaPreviewView BestOf => Card.Sheet.Stack.BoundViews.OfType<MediaPreviewView>()
            .First(l => l != null && l.Root.ClassListContains(MediaPreviewView.Block + "--" + BuiltInBlocks.MediaPreviewBestOf));

        private static IEnumerator Until(System.Func<bool> done, float seconds)
        {
            float until = Time.realtimeSinceStartup + seconds;
            while (!done() && Time.realtimeSinceStartup < until) yield return null;
        }

        private static IEnumerator For(float seconds)
        {
            float until = Time.realtimeSinceStartup + seconds;
            while (Time.realtimeSinceStartup < until) yield return null;
        }

        private static IEnumerator Tap(VisualElement e)
        {
            Assert.IsNotNull(e?.panel, "a live element");
            Assert.Greater(e.worldBound.height, 0f, e.name + ": on the screen");
            var picked = e.panel.Pick(e.worldBound.center);
            Assert.IsTrue(picked == e || picked != null && (e.Contains(picked) || picked.Contains(e)), e.name + " " + e.worldBound + ": the tap lands on it (or the tap target holding it), not on " + (picked == null ? "nothing" : picked.name + " (" + picked.GetType().Name + ", " + string.Join(" ", picked.GetClasses()) + ")"));
            yield return CardTestInput.Tap(e.panel, e.worldBound.center);
            yield return CardTestInput.Settle(0.3f);
            yield return CardTestInput.EffectsDone();
        }

        [UnityTest]
        public IEnumerator ATileTap_OpensItsItem_AsACardBlockEntry_AndBackReturnsToTheCard()
        {
            yield return OpenCardAtTheBestOf();
            var tiles = Look.Query(className: MediaTileView.Block).ToList();
            Assert.AreEqual(3, tiles.Count, "1 big + 2 (md-25)");
            yield return Tap(tiles[1]);
            Assert.IsTrue(Media.IsOpen, "the tile opens Media");
            Assert.AreEqual(MediaDepthRule.Item, Media.Levels.Last(), "it lands on the item (MediaEntryRule: CardBlock)");
            Assert.AreEqual(MediaOrigin.Kind.CardBlock, Media.Origin.Way);
            Assert.AreEqual(CarouselRule.ListFor(Media.Set, "", false).Count, Media.State.List.Count, "the list is All");
            AppScreens.Router.Back();
            yield return CardTestInput.Settle(0.5f);
            Assert.IsFalse(Media.IsOpen, "the router's Back leaves the item");
            Assert.IsTrue(Card.Sheet.IsOpen, "back on the card");
        }

        [UnityTest]
        public IEnumerator ATileTap_AndBack_ReturnToTheSameStopAndScroll_AndNoAuthorMediaBlockIsOnTheCard()
        {
            yield return OpenCardAtTheBestOf();
            Card.Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.UntilSettled(Card.Sheet, 0.6f);
            Card.ShowAt(Place, BlockStackBuilder.MediaMainKey);
            yield return CardTestInput.Settle(0.8f);
            var stop = Card.Sheet.Stop;
            float scroll = Card.Sheet.Stack.Scroll.scrollOffset.y;
            Assert.Greater(scroll, 0f, "precondition: the card scrolled down to its preview");
            CollectionAssert.IsEmpty(Card.Sheet.Stack.BoundKinds.Where(RetiredMediaBlocks.IsRetired), "no author media block on the card");
            Assert.AreEqual(1, Card.Sheet.Stack.BoundKinds.Count(k => k == BuiltInBlocks.MediaPreviewKind), "the media show only through the preview");
            yield return Tap(Look.Query(className: MediaTileView.Block).ToList()[1]);
            Assert.IsTrue(Media.IsOpen, "precondition: the item page");
            AppScreens.Router.Back();
            yield return CardTestInput.Settle(0.6f);
            Assert.IsFalse(Media.IsOpen);
            Assert.AreEqual(stop, Card.Sheet.Stop, "Back: the same stop");
            Assert.AreEqual(scroll, Card.Sheet.Stack.Scroll.scrollOffset.y, 1f, "and the same scroll");
        }

        [UnityTest]
        public IEnumerator TheBarsMedia_OpensTheGallery_TheBarLightsMedia_AndBackReturnsToTheCard()
        {
            yield return OpenCardAtTheBestOf();
            var bar = Card.Sheet.Slots.Bar;
            int index = bar.Entries.ToList().FindIndex(e => e.Item.Families != null && e.Item.Families.Count > 0 && e.Item.Families[0] == BuiltInFamilies.Media);
            Assert.GreaterOrEqual(index, 0, "the place's media give the bar its Media item");
            var button = bar.Drawing.Items[index + bar.Actions.Count].Button;
            for (int i = 0; i < 120 && button.worldBound.height <= 0f; i++) yield return null;
            yield return Tap(button);
            yield return CardTestInput.Settle(0.5f);
            Assert.IsTrue(Media.IsOpen, "the bar's Media opens Media");
            Assert.AreEqual(MediaDepthRule.Gallery, Media.Levels.Last(), "on its gallery (md-01)");
            Assert.AreEqual(MediaOrigin.Kind.CardBar, Media.Origin.Way);
            Assert.AreEqual(index + bar.Actions.Count, bar.Drawing.ChosenIndex, "the bar lights Media while the gallery shows");
            Media.Back();
            yield return CardTestInput.Settle(0.4f);
            Assert.IsFalse(Card.Sheet.PageShown, "Back: the card's blocks again (the gallery is the card's own page, MD-677)");
            Assert.IsTrue(Card.Sheet.IsOpen, "back on the card");
        }

        [UnityTest]
        public IEnumerator Close_EmptiesThePath()
        {
            yield return OpenCardAtTheBestOf();
            yield return Tap(Look.Query(className: MediaTileView.Block).First());
            Assert.IsTrue(Media.IsOpen);
            AppScreens.Router.ClosePath();
            yield return CardTestInput.Settle(0.5f);
            Assert.IsFalse(Media.IsOpen, "the router's close empties the path (NB-71)");
        }

        [UnityTest]
        public IEnumerator ExploreAll_OpensMediasGallery_AsASeeAllEntry()
        {
            yield return OpenCardAtTheBestOf();
            string here = AppScreens.Router.Here;
            int rows = AppScreens.Router.List().Count;
            yield return Tap(Look.Q("explore"));
            Assert.IsTrue(Media.IsOpen, "Explore all opens Media");
            Assert.AreEqual(MediaDepthRule.Gallery, Media.Levels.Last(), "on its gallery (MediaEntryRule: SeeAll)");
            Assert.AreEqual(MediaOrigin.Kind.SeeAll, Media.Origin.Way);
            Assert.AreEqual(here, AppScreens.Router.Here, "MD-677: the gallery is the card's own page, no line on the path");
            Assert.AreEqual(rows, AppScreens.Router.List().Count);
            if (Card.Sheet.Flow.Shown) Assert.AreNotEqual(DisplayStyle.Flex, Card.Sheet.Flow.Back.resolvedStyle.display, "the card's down, no back (MD-677)");
            Assert.IsFalse(Card.Sheet.Takeover.IsOpen, "no lightbox any more");
            var page = MediaGalleryMount.Current?.Page;
            Assert.IsNotNull(page, "MD-597 (U-MD4b): the gallery page mounts");
            Assert.IsTrue(Card.Sheet.PageShown && page.Root.worldBound.height > 0f, "...and is visible in the card");
            Assert.AreEqual(Media.Set.Items.Count, page.Tiles.Count, "N counts all media: every record is a tile (the lightbox showed only pictures)");
            Media.Back();
            yield return CardTestInput.Settle(0.4f);
            Assert.IsFalse(Card.Sheet.PageShown, "Back: the card's blocks again");
        }

        [UnityTest]
        public IEnumerator TheWholeBestOf_OpensTheGallery_ATileOnlyItsItem([Values("sentence", "overline")] string part)
        {
            yield return OpenCardAtTheBestOf();
            var spot = Look.Q(part);
            Assert.IsNotNull(spot, "the Best of draws its " + part);
            Assert.IsTrue(Look.ClassListContains("card-tap"), "the block is a tap target");
            yield return Tap(spot);
            Assert.IsTrue(Media.IsOpen, "a tap on the " + part + " opens Media");
            Assert.AreEqual(MediaDepthRule.Gallery, Media.Levels.Last(), "on its gallery (MD-684)");
            Assert.AreEqual(MediaOrigin.Kind.SeeAll, Media.Origin.Way, "the same way in as Explore all");
            Media.Close();
            yield return CardTestInput.Settle(0.5f);
            Card.ShowAt(Place, BlockStackBuilder.MediaMainKey);
            yield return CardTestInput.Settle(0.8f);

            var tile = Look.Query(className: MediaTileView.Block).ToList()[1];
            yield return Tap(tile);
            Assert.IsTrue(Media.IsOpen, "the tile opens Media");
            Assert.AreEqual(MediaDepthRule.Item, Media.Levels.Last(), "the tile's item, not the gallery");
            Assert.IsFalse(Media.Levels.Contains(MediaDepthRule.Gallery), "the block's tap never also fires on a tile");
            Assert.AreEqual(MediaOrigin.Kind.CardBlock, Media.Origin.Way);
        }

        [UnityTest]
        public IEnumerator TheWholeStrip_OpensTheGallery_ATileOnlyItsItem()
        {
            var few = Records().Take(3).ToList();
            Assert.AreEqual(3, few.Count, "precondition: three records, the poor strip (MD-142)");
            yield return OpenCardAtTheBestOf(few);
            Assert.IsTrue(Look.ClassListContains(MediaPreviewView.Block + "--" + BuiltInBlocks.MediaPreviewStrip), "precondition: the strip look");
            Assert.IsTrue(Look.ClassListContains("card-tap"), "the block is a tap target");
            yield return Tap(Look.Q("overline"));
            Assert.IsTrue(Media.IsOpen, "a tap on the overline opens Media");
            Assert.AreEqual(MediaDepthRule.Gallery, Media.Levels.Last(), "on its gallery (MD-697)");
            Assert.AreEqual(MediaOrigin.Kind.SeeAll, Media.Origin.Way, "the same way in as Explore all");
            Media.Close();
            yield return CardTestInput.Settle(0.5f);
            Card.ShowAt(Place, BlockStackBuilder.MediaMainKey);
            yield return CardTestInput.Settle(0.8f);
            yield return Tap(Look.Query(className: MediaTileView.Block).First());
            Assert.AreEqual(MediaDepthRule.Item, Media.Levels.Last(), "the tile's item, not the gallery");
            Assert.IsFalse(Media.Levels.Contains(MediaDepthRule.Gallery), "the block's tap never also fires on a tile");
        }

        [UnityTest]
        public IEnumerator TheGuidesShow_OfABestOfRecord_WalksTheCardToTheTile_AndItsGoOpensIt()
        {
            yield return OpenCardAtTheBestOf();
            var registry = AppShowTargets.Current;
            var nodes = registry.Resolve("poi:" + Place + "/m:m_e_procession", "", out string error);
            Assert.IsNotNull(nodes, error);
            var full = registry.Expand(nodes);
            StringAssert.EndsWith("/b:" + BlockStackBuilder.MediaMainKey + "/m:m_e_procession", full.Last().Path);
            Assert.AreEqual(ReachKind.Link, full.Last().Reach.Kind);
            Assert.IsTrue(full.Last().Reach.Go());
            yield return CardTestInput.Settle(0.5f);
            Assert.IsTrue(Media.IsOpen, "the hand's tap on the tile opens the item");
        }


        [UnityTest]
        public IEnumerator The3DAnd360Tiles_GetTheRingOnce_FollowIt_ThenRest_AndTheStillAnimationHasNoTag()
        {
            yield return OpenCardAtTheBestOf(MotionRecords());
            var model = BestOf.MotionOf("m_e_model");
            var pano = BestOf.MotionOf("m_e_pano");
            Assert.AreEqual((MediaTileMotionRule.Motion.Ring, MediaTileMotionRule.Motion.Ring), (model.Motion, pano.Motion));
            yield return Until(() => model.IsReady && pano.IsReady, 10f);
            Assert.IsTrue(model.IsReady && pano.IsReady, "both tiles have their subject through the preview owner");
            Assert.AreEqual(DisplayStyle.Flex, model.Tile.Live.resolvedStyle.display, "the 3D tile shows its model");
            Color stage = new Color32(0xE2, 0xDA, 0xCD, 0xFF);
            Assert.AreEqual(stage, model.Tile.Root.resolvedStyle.backgroundColor, "the 3D on the beige stage (MD-679, --ts-media-stage light)");
            Assert.AreEqual(stage, pano.Tile.Root.resolvedStyle.backgroundColor, "the 360 too");
            yield return Until(() => model.Seconds > 1f, 5f);
            Assert.Greater(model.Seconds, 1f, "the ring started once the tile was wholly in view: stop " + Card.Sheet.Stop + ", tile " + model.Tile.Root.worldBound + ", view " + Card.Sheet.Stack.Scroll.contentViewport.worldBound);
            Assert.AreEqual(model.Seconds, pano.Seconds, 0.2f, "both run together, as the print");
            Assert.AreEqual(DisplayStyle.Flex, model.Ring.resolvedStyle.display, "the ring shows while it drags");
            Assert.AreEqual(DisplayStyle.Flex, model.Arc.resolvedStyle.display, "the dashed arc over the 3D while it turns");
            Assert.Greater(model.Turntable.Yaw, 0.5f, "the model follows the ring");
            yield return Until(() => model.Rested && pano.Rested, 6f);
            Assert.IsTrue(model.Rested && pano.Rested, "after 3 s and the fade, both rest");
            Assert.AreEqual(DisplayStyle.None, model.Ring.resolvedStyle.display, "the ring has gone");
            Assert.AreEqual(DisplayStyle.None, model.Arc.resolvedStyle.display);
            Assert.AreEqual(MediaTileMotionRule.Turn(TurntableState.Start, 1f).Yaw, model.Turntable.Yaw, 0.5f,
                "the model rests where the whole sweep left it (MD-676: " + MediaTileMotionRule.DemoSweepDegrees + " degrees, the real drag maths, never a snap back)");
            float rest = model.Turntable.Yaw;
            yield return For(0.6f);
            Assert.AreEqual(rest, model.Turntable.Yaw, 1e-3f, "once per card opening: no repeat");
            var anim = BestOf.MotionOf("m_e_anim");
            Assert.AreEqual(MediaTileMotionRule.Motion.Still, anim.Motion, "an animation with no painter yet stays still (U-MD9b)");
            Assert.AreEqual(DisplayStyle.None, anim.Tile.Tag.resolvedStyle.display, "no «Playing» tag while nothing moves (MD-588)");
        }

        [UnityTest]
        public IEnumerator OffScreen_TheRingPauses_BackInView_ItFinishesAndRests()
        {
            yield return OpenCardAtTheBestOf(MotionRecords());
            var model = BestOf.MotionOf("m_e_model");
            yield return Until(() => model.Seconds > 0.6f, 10f);
            Assert.Greater(model.Seconds, 0.6f, "precondition: the ring runs");
            var scroll = Card.Sheet.Stack.Scroll;
            var back = scroll.scrollOffset;
            scroll.scrollOffset = back + new Vector2(0f, 2000f);
            yield return For(0.2f);
            float at = model.Seconds;
            yield return For(0.6f);
            Assert.IsFalse(model.Tile.Root.worldBound.Overlaps(scroll.contentViewport.worldBound), "precondition: the tile left the view");
            Assert.IsTrue(model.Paused, "off screen: paused");
            Assert.AreEqual(at, model.Seconds, 1e-3f, "its clock stood still");
            Debug.Log("[U-MD12c] off screen: paused at " + at.ToString("0.00") + " s");
            scroll.scrollOffset = back;
            yield return Until(() => model.Rested, 6f);
            Assert.IsTrue(model.Rested, "back in view: the cut-short demo finishes and rests");
            Debug.Log("[U-MD12c] back in view: rested, yaw " + model.Turntable.Yaw.ToString("0.0"));
        }

        [UnityTest]
        public IEnumerator ReduceMotion_KeepsEveryTileStill_NoRing_The3DShowsItsEntryView()
        {
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            VisitorMotion.Reduced();
            yield return null;
            yield return OpenCardAtTheBestOf(MotionRecords());
            var model = BestOf.MotionOf("m_e_model");
            Assert.AreEqual(MediaTileMotionRule.Motion.Still, model.Motion);
            Assert.IsNull(model.Ring, "no ring");
            Assert.IsNull(model.Tile.Root.Q<TsDemoRing>(), "none on the tile");
            yield return Until(() => model.IsReady, 10f);
            yield return For(1f);
            Assert.AreEqual(DisplayStyle.Flex, model.Tile.Live.resolvedStyle.display, "a 3D with no cover picture shows its entry view");
            Assert.AreEqual(0f, model.Turntable.Yaw, 1e-3f, "and never turns");
        }
    }
}
