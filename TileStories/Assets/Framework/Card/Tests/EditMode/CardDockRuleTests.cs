using System.Collections.Generic;
using NUnit.Framework;
using TileStories.Card;
using TileStories.Data;

namespace TileStories.Editor.Tests
{
    // How high a card block's dock opens and whether the block goes on the wall (CardDockRule, MD-191, 194, 399): the block's own, then the
    // wall's change for its family, then the framework's
    [Category("Card")]
    public class CardDockRuleTests
    {
        [Test]
        public void TheFramework_GivesEachFamilyItsHeight_AndAnyOtherThree()
        {
            Assert.AreEqual(4.5f, CardDockRule.FrameworkCm(BuiltInFamilies.About));
            Assert.AreEqual(3f, CardDockRule.FrameworkCm(BuiltInFamilies.Media));
            Assert.AreEqual(3.5f, CardDockRule.FrameworkCm(BuiltInFamilies.Stories));
            Assert.AreEqual(5.5f, CardDockRule.FrameworkCm(CardDockRule.Animate), "the Animate family when it exists");
            Assert.AreEqual(3f, CardDockRule.FrameworkCm(BuiltInFamilies.Play), "Games");
            Assert.AreEqual(2f, CardDockRule.FrameworkCm(BuiltInFamilies.Guides), "Guide / tour");
            foreach (string other in new[] { BuiltInFamilies.Ar, BuiltInFamilies.Community, "an_app_family", "", null })
                Assert.AreEqual(3f, CardDockRule.FrameworkCm(other), "'" + other + "' is any other family");
        }

        [Test]
        public void ANoDockCard_ReadsTheFrameworks_AWallChangeMovesOnlyItsFamily_AndABlocksOwnWins()
        {
            var none = new CardSettings();
            var media = new BlockInstanceData { kind = "gallery" };
            Assert.AreEqual(3f, CardDockRule.CmOf(none, media, BuiltInFamilies.Media), "card.json with no dock");
            Assert.AreEqual(3f, CardDockRule.CmOf(null, media, BuiltInFamilies.Media), "no settings at all");
            Assert.AreEqual(3f, CardDockRule.CmOf(none, null, BuiltInFamilies.Media), "no block at all");

            var changed = new CardSettings { dock = new CardDockSettings { height_cm = new List<CardDockHeight> { new CardDockHeight { family = BuiltInFamilies.About, cm = 5f } } } };
            Assert.AreEqual(5f, CardDockRule.CmOf(changed, new BlockInstanceData { kind = "rich_text" }, BuiltInFamilies.About), "About 5");
            Assert.AreEqual(3.5f, CardDockRule.CmOf(changed, new BlockInstanceData { kind = "timeline" }, BuiltInFamilies.Stories), "Stories stays the framework's");

            Assert.AreEqual(4.2f, CardDockRule.CmOf(changed, new BlockInstanceData { kind = "gallery", dock_cm = 4.2f }, BuiltInFamilies.Media), "a block's own");
            Assert.AreEqual(4.2f, CardDockRule.CmOf(changed, new BlockInstanceData { kind = "rich_text", dock_cm = 4.2f }, BuiltInFamilies.About), "over the wall's change too");
        }

        [Test]
        public void AnEmptyOrNullList_AndNullEntries_AreNoChange()
        {
            Assert.AreEqual(-1f, CardDockRule.FamilyChangeCm(new CardSettings { dock = null }, BuiltInFamilies.About));
            Assert.AreEqual(-1f, CardDockRule.FamilyChangeCm(new CardSettings { dock = new CardDockSettings { height_cm = null } }, BuiltInFamilies.About));
            var withNull = new CardSettings { dock = new CardDockSettings { height_cm = new List<CardDockHeight> { null, new CardDockHeight { family = BuiltInFamilies.About, cm = 6f } } } };
            Assert.AreEqual(6f, CardDockRule.FamilyChangeCm(withNull, BuiltInFamilies.About));
        }

        [Test]
        public void OnTheWall_VisitNever_ABlocksOnOrOffWins_ElseTheFamilysOn()
        {
            Assert.IsFalse(CardDockRule.OnWall(new BlockInstanceData { kind = "visit_hours", on_wall = "on" }, BuiltInFamilies.Visit), "Visit is screen only, even asked on");
            Assert.IsFalse(CardDockRule.OnWall(new BlockInstanceData(), BuiltInFamilies.Visit));
            Assert.IsTrue(CardDockRule.OnWall(new BlockInstanceData(), BuiltInFamilies.Media), "empty = the family's");
            Assert.IsFalse(CardDockRule.OnWall(new BlockInstanceData { on_wall = "off" }, BuiltInFamilies.Media));
            Assert.IsTrue(CardDockRule.OnWall(new BlockInstanceData { on_wall = "on" }, BuiltInFamilies.About));
            Assert.IsTrue(CardDockRule.OnWall(null, BuiltInFamilies.About));
        }
    }
}
