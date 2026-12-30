// GuideButtonRule: one picture of the mascot on screen.
// Developer, 29 Dec; DC-192/353.
using NUnit.Framework;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("Guide")]
    public class GuideButtonRuleTests
    {
        [Test]
        public void TheMascotOnScreen_TheButtonShowsTheAiSymbol()
        {
            foreach (var place in new[] { MascotPlace.Panel, MascotPlace.Show, MascotPlace.Mini, MascotPlace.Float, MascotPlace.Bar, MascotPlace.Out, MascotPlace.Wall })
            {
                Assert.IsTrue(GuideButtonRule.MascotSeen(place, false), place + ": he is drawn");
                Assert.IsFalse(GuideButtonRule.ShowsFace(place, false, false), place + ": a button that does not hold him shows the ✦");
            }
            Assert.IsFalse(GuideButtonRule.ShowsFace(MascotPlace.Home, true, false), "home, the walker shows him: the ✦");
            Assert.AreEqual(TsIcons.Guide, GuideButtonRule.Icon(false), "the AI symbol");
        }

        [Test]
        public void TheMascotNowhereOnScreen_TheButtonShowsHisFace()
        {
            Assert.IsFalse(GuideButtonRule.MascotSeen(MascotPlace.Home, false));
            Assert.IsTrue(GuideButtonRule.ShowsFace(MascotPlace.Home, false, false), "home, not drawn: the face");
            Assert.IsNull(GuideButtonRule.Icon(true), "a face, no glyph");
        }

        [Test]
        public void TheButtonThatHoldsHim_ShowsHim_AndOffShowsNoFace()
        {
            Assert.IsTrue(GuideButtonRule.ShowsFace(MascotPlace.Bar, false, true), "the card bar's Avatar holds the one Azu");
            foreach (bool walker in new[] { false, true })
            foreach (bool holds in new[] { false, true })
            {
                Assert.IsFalse(GuideButtonRule.MascotSeen(MascotPlace.Off, walker));
                Assert.IsFalse(GuideButtonRule.ShowsFace(MascotPlace.Off, walker, holds), "off: the ✦ on every button (DC-192)");
            }
        }

        // Never two pictures: for every holder, a button that does not hold him shows the face only when nothing else draws him
        [Test]
        public void NeverTwoPictures()
        {
            foreach (MascotPlace place in System.Enum.GetValues(typeof(MascotPlace)))
            foreach (bool walker in new[] { false, true })
                Assert.IsFalse(GuideButtonRule.MascotSeen(place, walker) && GuideButtonRule.ShowsFace(place, walker, false), place + " walker " + walker);
        }
    }
}
