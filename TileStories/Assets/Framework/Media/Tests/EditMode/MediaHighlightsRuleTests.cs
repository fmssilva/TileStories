using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Media;

namespace TileStories.Editor.Tests
{
    // MediaHighlightsRule (MD-141, 142, 156, 319): the Best of picks one of each wow kind (animation · 3D · then & now · 360 · video),
    // then the starred pictures, 1 big + 3 at most; the card's blocks follow media.blocks (auto · best_of · none), a poor place a strip;
    // the tiles each look shows (Tiles).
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

        [Test]
        public void Pick_WowKindsInTheirOrder_ThenStarredPictures_FourAtMost()
        {
            CollectionAssert.AreEqual(new[] { "m_3d", "m_tn", "m_v1", "m_p1" }, MediaHighlightsRule.Pick(Rich()).Select(r => r.id).ToArray(),
                "3D · then & now · video (the first), then the first starred picture");
            CollectionAssert.AreEqual(new[] { "m_3d", "m_tn", "m_v1", "m_p1", "m_p3" }, MediaHighlightsRule.Pick(Rich(), 9).Select(r => r.id).ToArray());
            Assert.IsEmpty(MediaHighlightsRule.Pick(MediaSet.Empty));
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
        public void Tiles_TheBestOfFillsToThree_TheWowTwoOfItsKind_TheStripTheWholeSet()
        {
            var set = new MediaSet("poi:p", new List<MediaRecord>
            {
                R("a", MediaRecordKinds.Picture), R("b", MediaRecordKinds.Model), R("c", MediaRecordKinds.Picture), R("d", MediaRecordKinds.Model),
            });
            CollectionAssert.AreEqual(new[] { "b", "a", "c" }, MediaHighlightsRule.Tiles(set, MediaHighlightsRule.BestOf).Select(r => r.id).ToArray(),
                "the pick, then the set's first others: 1 big + 2 (md-25)");
            CollectionAssert.AreEqual(new[] { "b", "d" }, MediaHighlightsRule.Tiles(set, "wow", MediaRecordKinds.Model).Select(r => r.id).ToArray());
            CollectionAssert.AreEqual(new[] { "a", "b", "c", "d" }, MediaHighlightsRule.Tiles(set, MediaHighlightsRule.Strip).Select(r => r.id).ToArray());
            Assert.IsEmpty(MediaHighlightsRule.Tiles(null, MediaHighlightsRule.BestOf));
        }
    }
}
