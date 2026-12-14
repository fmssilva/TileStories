using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Media;

namespace TileStories.Editor.Tests
{
    // MediaHighlightsRule (MD-141, 142, 156, 676): the Best of is exactly 3 tiles, 1 big + 2 stacked (MD-676 over MD-602/319): the big
    // slot moves (a starred animation or video, else the first animation, else video), the right column the next stars, else 3D then 360;
    // the card's blocks follow media.blocks (auto · best_of · none), a poor place a strip; the tiles each look shows (Tiles).
    [Category("Media")]
    public class MediaHighlightsRuleTests
    {
        private static MediaRecord R(string id, string kind, bool highlight = false, string now = "") =>
            new MediaRecord { id = id, kind = kind, highlight = highlight, then_now = { now = now } };

        private static MediaSet Rich() => new MediaSet("poi:p", new List<MediaRecord>
        {
            R("m_p1", MediaRecordKinds.Picture, true), R("m_v1", MediaRecordKinds.Video), R("m_p2", MediaRecordKinds.Picture),
            R("m_3d", MediaRecordKinds.Model), R("m_v2", MediaRecordKinds.Video), R("m_tn", MediaRecordKinds.Picture, false, "wall"),
            R("m_p3", MediaRecordKinds.Picture, true),
        });

        // MD-676: exactly 3 tiles; with no stars the big slot is the animation, the right column 3D then 360
        [Test]
        public void Pick_NoStars_BigIsTheAnimation_ThenThe3D_ThenThe360_ExactlyThree()
        {
            var set = new MediaSet("poi:p", new List<MediaRecord>
            {
                R("m_p1", MediaRecordKinds.Picture), R("m_360", MediaRecordKinds.Panorama), R("m_v1", MediaRecordKinds.Video),
                R("m_3d", MediaRecordKinds.Model), R("m_an", MediaRecordKinds.Animation), R("m_tn", MediaRecordKinds.Picture, false, "wall"),
            });
            CollectionAssert.AreEqual(new[] { "m_an", "m_3d", "m_360" }, MediaHighlightsRule.Pick(set).Select(r => r.id).ToArray());
            Assert.IsEmpty(MediaHighlightsRule.Pick(MediaSet.Empty));
        }

        [Test]
        public void Pick_NoAnimation_BigIsTheVideo_TheStarsFillTheRightColumnBeforeThe3D()
        {
            CollectionAssert.AreEqual(new[] { "m_v1", "m_p1", "m_p3" }, MediaHighlightsRule.Pick(Rich()).Select(r => r.id).ToArray(),
                "no animation: the video is big; the two starred pictures take the right column before the 3D");
        }

        // MD-676: a set with 4 starred highlights still gives 3; the big slot is a starred one that moves
        [Test]
        public void Pick_FourStarredHighlights_StillGivesThree_TheBigOneMoves()
        {
            var set = new MediaSet("poi:p", new List<MediaRecord>
            {
                R("s_p1", MediaRecordKinds.Picture, true), R("s_3d", MediaRecordKinds.Model, true), R("s_v1", MediaRecordKinds.Video, true),
                R("s_p2", MediaRecordKinds.Picture, true), R("m_an", MediaRecordKinds.Animation),
            });
            CollectionAssert.AreEqual(new[] { "s_v1", "s_p1", "s_3d" }, MediaHighlightsRule.Pick(set).Select(r => r.id).ToArray(),
                "the starred video is big (a starred one that moves beats an unstarred animation); then the next stars in set order");
        }

        // MD-676: the LivingRoom painting's own set (its card's files, read, never written) gives exactly 3 tiles
        [Test]
        public void Pick_TheLivingRoomPaintingSet_GivesExactlyThree()
        {
            var config = TileStories.Tests.TestWall.LoadWithoutSwitches();
            var place = UnityEngine.JsonUtility.FromJson<POIData>(UnityEngine.JsonUtility.ToJson(config.pois.Single(p => p.id == "painting")));
            var set = PlaceMediaSource.Set(place, new List<MediaRecord>(),
                TileStories.Card.CardMediaFilesRule.Files(place, config.card_settings, TileStories.Card.BlockRegistry.Shared));
            Assert.Greater(set.Items.Count, 3, "precondition: the painting has more than 3 media");
            Assert.AreEqual(MediaHighlightsRule.BestOfTiles, MediaHighlightsRule.Tiles(set, MediaHighlightsRule.BestOf).Count);
            Assert.AreEqual(MediaRecordKinds.Video, MediaKindsRule.KindOf(MediaHighlightsRule.Pick(set)[0]), "no animation there: the video is big");
        }

        [Test]
        public void Blocks_FollowThePlacesChoice_AndAutoAddsOneWowBlockOnShortCards()
        {
            var auto = MediaHighlightsRule.Blocks(Rich(), 6, "");
            Assert.AreEqual((MediaHighlightsRule.BestOf, MediaRecordKinds.Video), (auto.Main, auto.Extra), "two videos, a card of 6 blocks");
            var longCard = MediaHighlightsRule.Blocks(Rich(), 7, "");
            Assert.AreEqual((MediaHighlightsRule.BestOf, ""), (longCard.Main, longCard.Extra), "a card of 7 blocks: no extra");
            var bestOf = MediaHighlightsRule.Blocks(Rich(), 3, MediaHighlightsRule.BestOf);
            Assert.AreEqual((MediaHighlightsRule.BestOf, ""), (bestOf.Main, bestOf.Extra), "Best of only");
            var none = MediaHighlightsRule.Blocks(Rich(), 3, MediaHighlightsRule.None);
            Assert.AreEqual(("", ""), (none.Main, none.Extra));
        }

        [Test]
        public void APoorPlace_GetsAStrip_AndNoMediaGetsNothing()
        {
            var poor = new MediaSet("poi:p", new List<MediaRecord> { R("m_1", MediaRecordKinds.Picture), R("m_2", MediaRecordKinds.Video), R("m_3", MediaRecordKinds.Video) });
            var b = MediaHighlightsRule.Blocks(poor, 3, "");
            Assert.AreEqual((MediaHighlightsRule.Strip, ""), (b.Main, b.Extra), "fewer than 4 media");
            b = MediaHighlightsRule.Blocks(MediaSet.Empty, 3, "");
            Assert.AreEqual(("", ""), (b.Main, b.Extra));
        }

        [Test]
        public void TheExplicitExample_BestOfOnly()
        {
            var place = new MediaSet("poi:painting", new List<MediaRecord> { R("m_painting_2", MediaRecordKinds.Picture), R("m_painting_1", MediaRecordKinds.Picture) });
            var b = MediaHighlightsRule.Blocks(place, 8, "best_of");
            Assert.AreEqual((MediaHighlightsRule.BestOf, ""), (b.Main, b.Extra));
        }

        [Test]
        public void Tiles_TheBestOfIsThePick_TheWowTwoOfItsKind_TheStripTheWholeSet()
        {
            var set = new MediaSet("poi:p", new List<MediaRecord>
            {
                R("a", MediaRecordKinds.Picture), R("b", MediaRecordKinds.Model), R("c", MediaRecordKinds.Picture), R("d", MediaRecordKinds.Model),
            });
            CollectionAssert.AreEqual(new[] { "a", "b", "d" }, MediaHighlightsRule.Tiles(set, MediaHighlightsRule.BestOf).Select(r => r.id).ToArray(),
                "nothing moves: the first picture big, then the two 3D (md-25: 1 big + 2)");
            CollectionAssert.AreEqual(new[] { "b", "d" }, MediaHighlightsRule.Tiles(set, "wow", MediaRecordKinds.Model).Select(r => r.id).ToArray());
            CollectionAssert.AreEqual(new[] { "a", "b", "c", "d" }, MediaHighlightsRule.Tiles(set, MediaHighlightsRule.Strip).Select(r => r.id).ToArray());
            Assert.IsEmpty(MediaHighlightsRule.Tiles(null, MediaHighlightsRule.BestOf));
        }

        // MD-681: the gallery's big tile = the first starred highlight of any kind, else the first record; the Best of keeps Pick
        [Test]
        public void Lead_TheFirstStarredOfAnyKind_ElseTheFirstRecord()
        {
            var starred = new MediaSet("poi:p", new List<MediaRecord> { R("a", MediaRecordKinds.Video), R("b", MediaRecordKinds.Picture, true), R("c", MediaRecordKinds.Animation, true) });
            Assert.AreEqual("b", MediaHighlightsRule.Lead(starred).id, "the first star, a picture: no kind wins over the author's star");
            Assert.AreEqual("c", MediaHighlightsRule.Pick(starred)[0].id, "the Best of's big tile is still the starred one that moves");
            var plain = new MediaSet("poi:p", new List<MediaRecord> { R("x", MediaRecordKinds.Picture), R("y", MediaRecordKinds.Video) });
            Assert.AreEqual("x", MediaHighlightsRule.Lead(plain).id, "no star: the first record");
            Assert.IsNull(MediaHighlightsRule.Lead(MediaSet.Empty));
        }
    }
}
