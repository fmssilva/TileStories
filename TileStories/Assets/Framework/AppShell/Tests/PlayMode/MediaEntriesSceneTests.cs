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
    // The entries into Media from the card on the REAL LivingRoom (U-MD12; MD-326 as MediaEntryRule reads it): the painting's set made
    // explicit gets the Best of in About; a real tap on a tile opens that item (the way in CardBlock, the list All), the router's Back
    // returns to the card and ClosePath empties the path; "Explore all" opens Media's gallery (SeeAll); the guide's show of a Best of
    // record walks the card (its section, the block) to the tile, and the tile's Go opens the item.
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

        [UnityTearDown]
        public IEnumerator Restore()
        {
            if (Media.IsOpen) Media.Close();
            AppScreens.Router?.ClosePath();
            CardHost.Of(Session)?.UseMedia(null);
            var place = Session.Config?.pois?.FirstOrDefault(p => p != null && p.id == Place);
            if (place != null && _before != null) place.media = _before;
            yield return null;
        }

        private IEnumerator OpenCardAtTheBestOf()
        {
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            var records = Records();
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

        private VisualElement Look => Card.Sheet.Stack.Scroll.Q(className: GalleryMediaLook.Block);

        private static IEnumerator Tap(VisualElement e)
        {
            Assert.IsNotNull(e?.panel, "a live element");
            Assert.Greater(e.worldBound.height, 0f, e.name + ": on the screen");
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
            yield return Tap(Look.Q("explore"));
            Assert.IsTrue(Media.IsOpen, "Explore all opens Media");
            Assert.AreEqual(MediaDepthRule.Gallery, Media.Levels.Last(), "on its gallery (MediaEntryRule: SeeAll)");
            Assert.AreEqual(MediaOrigin.Kind.SeeAll, Media.Origin.Way);
            Assert.IsFalse(Card.Sheet.Takeover.IsOpen, "no lightbox any more");
        }

        [UnityTest]
        public IEnumerator TheGuidesShow_OfABestOfRecord_WalksTheCardToTheTile_AndItsGoOpensIt()
        {
            yield return OpenCardAtTheBestOf();
            var registry = AppShowTargets.Current;
            var nodes = registry.Resolve("poi:" + Place + "/m:m_e_square", "", out string error);
            Assert.IsNotNull(nodes, error);
            var full = registry.Expand(nodes);
            StringAssert.EndsWith("/b:" + BlockStackBuilder.MediaMainKey + "/m:m_e_square", full.Last().Path);
            Assert.AreEqual(ReachKind.Link, full.Last().Reach.Kind);
            Assert.IsTrue(full.Last().Reach.Go());
            yield return CardTestInput.Settle(0.5f);
            Assert.IsTrue(Media.IsOpen, "the hand's tap on the tile opens the item");
        }
    }
}
