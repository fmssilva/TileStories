using System.Linq;
using NUnit.Framework;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The card's sections in family order, AR inside Visit (DC-16, DC-04).
    [Category("Card")]
    public class BuiltInFamiliesTests
    {
        [Test]
        public void TheSections_AreAboutStoriesMediaGamesVisit_InOrder_NoListen()
        {
            var hosts = NavBarRule.Items(new CardNavigationSettings(), BlockRegistry.Shared).Select(i => i.Key).ToList();
            CollectionAssert.AreEqual(new[] { BuiltInFamilies.About, BuiltInFamilies.Stories, BuiltInFamilies.Media, BuiltInFamilies.Play, BuiltInFamilies.Visit }, hosts);
            var hostOf = NavBarRule.SectionFamilies(new CardNavigationSettings(), BlockRegistry.Shared);
            Assert.AreEqual(BuiltInFamilies.Visit, hostOf[BuiltInFamilies.Ar], "AR reads as Visit (R2)");
            Assert.AreEqual(BuiltInFamilies.Play, hostOf[BuiltInFamilies.Community]);
            Assert.AreEqual(BuiltInFamilies.About, hostOf[BuiltInFamilies.About], "a host is its own section");
        }

        [Test]
        public void Play_ReadsGames_InEveryLanguage_WithTheKitsStar()
        {
            Assert.IsTrue(BlockRegistry.Shared.TryGetFamily(BuiltInFamilies.Play, out var play));
            Assert.AreEqual(CardIconKeys.Star, play.IconKey, "the kit's star");
            Assert.AreEqual(TsIcons.Rating, CardIconKeys.KitKeyOf(play.IconKey), "the kit's Rating function");
            Assert.AreEqual("Games", new CardStrings(AppWords.Table, "en", AppWords.Audience).Get(play.LabelKey));
            Assert.AreEqual("Jogos", new CardStrings(AppWords.Table, "pt", AppWords.Audience).Get(play.LabelKey));
        }

        [Test]
        public void TheFrameworksBlockOrder_IsByFamily_AndTheBarLeadsWithTheGuide()
        {
            Assert.AreEqual(CardOptions.BlockOrderByFamily, new CardNavigationSettings().block_order, "DC-04");
            CollectionAssert.AreEqual(new[] { CardNavBarSettings.GuideAction }, new CardNavBarSettings().actions.Select(a => a.action), "DC-97: the Guide item first");
        }
    }
}
