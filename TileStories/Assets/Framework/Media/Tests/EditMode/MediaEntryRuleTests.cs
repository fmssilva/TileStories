using NUnit.Framework;
using TileStories.Media;
using K = TileStories.Media.MediaOrigin.Kind;
using L = TileStories.Media.MediaEntryRule.Lands;
using S = TileStories.Media.MediaEntryRule.List;

namespace TileStories.Editor.Tests
{
    // MediaEntryRule (MD-326, 601): every way in lands where the table says, with its list; the rule carries no back or close target (MD-601: RouterRule.Back, ClosePath).
    [Category("Media")]
    public class MediaEntryRuleTests
    {
        [TestCase(K.CardBar, "", L.Gallery, S.All)]
        [TestCase(K.CardBlock, "m_1", L.Item, S.All)]
        [TestCase(K.SeeAll, "", L.Gallery, S.All)]
        [TestCase(K.OnTap, "", L.Gallery, S.All)]
        [TestCase(K.GuideShow, "m_1", L.Item, S.All)]
        [TestCase(K.Link, "m_1", L.Item, S.All)]
        [TestCase(K.WallPin, "m_1", L.Item, S.Spot)]
        [TestCase(K.TourStop, "", L.Tab, S.All)]
        [TestCase(K.GalleryTile, "m_1", L.Item, S.Filtered)]
        public void EveryWayIn_LandsAsTheTable(K way, string item, L lands, S list)
        {
            var e = MediaEntryRule.Of(way, item);
            Assert.AreEqual(lands, e.Lands, way + " lands");
            Assert.AreEqual(list, e.List, way + " list");
        }

        [Test]
        public void AnOpenThatNamesNoWay_IsTheItemWhenNamed_ElseTheGallery()
        {
            Assert.AreEqual(L.Item, MediaEntryRule.Of(K.None, "m_1").Lands);
            Assert.AreEqual(L.Gallery, MediaEntryRule.Of(K.None, "").Lands);
            Assert.AreEqual(L.Gallery, MediaEntryRule.Of(K.None, null).Lands);
            Assert.AreEqual(S.All, MediaEntryRule.Of(K.None, "m_1").List);
        }

        [Test]
        public void TheRule_NamesNoBackOrCloseTarget()
        {
            foreach (var f in typeof(MediaEntryRule.Entry).GetFields())
                Assert.That(f.Name, Is.EqualTo("Lands").Or.EqualTo("List"), "an Entry field that is no landing: " + f.Name);
        }
    }
}
