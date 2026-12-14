using System.IO;
using NUnit.Framework;
using UnityEngine;
using TileStories.Tests;
using TileStories.Card;
using TileStories.Data;

namespace TileStories.Editor.Tests
{
    // The conditions of Detail Card > Navigation's notes (_3.2 section 7), pure, read from the REAL card maps of the shipped wall.
    // (The Navigation Bar's own "more groups than a phone's bar holds" note is NavigationBarEditorTabTests'.)
    [Category("PoiEditor")]
    public class NavigationWarningRuleTests
    {
        private static WallConfigData Shipped() =>
            TestWall.Load();

        [Test]
        public void CardShowsNavigation_IsTheCardsOwnAnswer_ForALongCardAndForOneWithNoBlocks()
        {
            var config = Shipped();
            int lamp = config.pois.FindIndex(p => p.id == "lamp");
            int blockless = config.pois.FindIndex(p => p.card.blocks.Count == 0);
            Assert.GreaterOrEqual(blockless, 0, "precondition: the wall has points with no blocks (25 of 26)");
            Assert.IsTrue(NavigationWarningRule.CardShowsNavigation(config.card_settings, config.pois, lamp, BlockRegistry.Shared));
            Assert.IsFalse(NavigationWarningRule.CardShowsNavigation(config.card_settings, config.pois, blockless, BlockRegistry.Shared));
            Assert.IsFalse(NavigationWarningRule.CardShowsNavigation(config.card_settings, config.pois, -1, BlockRegistry.Shared));
            Assert.IsFalse(NavigationWarningRule.CardShowsNavigation(config.card_settings, config.pois, config.pois.Count, BlockRegistry.Shared));
        }

        [Test]
        public void TheBarCrowds_AboveSixEntries_CountingTheShownActions()
        {
            var nav = new CardNavigationSettings();
            Assert.AreEqual(1, NavigationWarningRule.ShownActions(nav), "the Guide, on by default");
            Assert.IsFalse(NavigationWarningRule.Crowded(5, NavigationWarningRule.ShownActions(nav)), "5 groups + the Guide = 6: fits");
            Assert.IsTrue(NavigationWarningRule.Crowded(6, NavigationWarningRule.ShownActions(nav)), "6 groups + the Guide = 7: warns");
            nav.bar.actions[0].on = false;
            Assert.AreEqual(0, NavigationWarningRule.ShownActions(nav), "an action turned off is no entry");
            Assert.IsFalse(NavigationWarningRule.Crowded(6, NavigationWarningRule.ShownActions(nav)), "6 groups alone fit");
            Assert.IsFalse(NavigationWarningRule.Crowded(0, NavigationWarningRule.ShownActions(null)), "no settings: nothing to count");
        }
    }
}
