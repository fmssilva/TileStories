using System.Linq;
using NUnit.Framework;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The card's sections (DC-16, U-DC7): About · Stories · Media · Games · Visit in the families' order, the audio guide inside Media (no
    // Listen section), Play read as Games with the kit's star; the framework orders the stack by family (DC-04)
    [Category("Card")]
    public class BuiltInFamiliesTests
    {
        [Test]
        public void TheSections_AreAboutStoriesMediaGamesVisit_InOrder_TheGuideJoinsMedia_NoListen()
        {
            var hosts = NavBarRule.Items(new CardNavigationSettings(), BlockRegistry.Shared).Select(i => i.Key).ToList();
            CollectionAssert.AreEqual(new[] { BuiltInFamilies.About, BuiltInFamilies.Stories, BuiltInFamilies.Media, BuiltInFamilies.Play, BuiltInFamilies.Visit }, hosts);
            Assert.AreEqual(BuiltInFamilies.Media, NavBarRule.DefaultJoins[BuiltInFamilies.Guides], "the audio guide plays in Media");
            var hostOf = NavBarRule.SectionFamilies(new CardNavigationSettings(), BlockRegistry.Shared);
            Assert.AreEqual(BuiltInFamilies.Media, hostOf[BuiltInFamilies.Guides], "its blocks read as Media's section");
            Assert.AreEqual(BuiltInFamilies.Media, hostOf[BuiltInFamilies.Ar]);
            Assert.AreEqual(BuiltInFamilies.Play, hostOf[BuiltInFamilies.Community]);
            Assert.AreEqual(BuiltInFamilies.About, hostOf[BuiltInFamilies.About], "a host is its own section");
        }

        [Test]
        public void Play_ReadsGames_InEveryLanguage_WithTheKitsStar()
        {
            Assert.IsTrue(BlockRegistry.Shared.TryGetFamily(BuiltInFamilies.Play, out var play));
            Assert.AreEqual(CardIcons.Star, play.IconKey, "the kit's star");
            CollectionAssert.Contains(CardIcons.KitKeys, play.IconKey, "drawn by the kit's TsIcon");
            Assert.AreEqual("Games", new CardStrings(AppWords.Table, "en", AppWords.Audience).Get(play.LabelKey));
            Assert.AreEqual("Jogos", new CardStrings(AppWords.Table, "pt", AppWords.Audience).Get(play.LabelKey));
        }

        [Test]
        public void TheFrameworksBlockOrder_IsByFamily_AndTheLocateButtonOff()
        {
            Assert.AreEqual(CardOptions.BlockOrderByFamily, new CardNavigationSettings().block_order, "DC-04");
            Assert.IsFalse(new CardNavBarSettings().locate_button, "DC-79: the bar holds the Guide, not Locate");
            CollectionAssert.AreEqual(new[] { CardNavBarSettings.GuideAction }, new CardNavBarSettings().actions.Select(a => a.action), "DC-97: the Guide item first");
        }
    }
}
