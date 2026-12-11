using System.Linq;
using NUnit.Framework;
using TileStories.Card;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The card's box per format (LY-08..10): across on a phone held up, a centred column on a tablet held up, a side sheet with one stop held
    // sideways; the hero never past the format's most
    [Category("Card")]
    public class CardBoxRuleTests
    {
        private static ScreenFormat F(string id) => ScreenFormats.Defaults().First(f => f.format == id);

        [Test]
        public void PhonePortrait_AcrossTheScreen_HalfAndFull()
        {
            var b = CardBoxRule.Of(F(ScreenFormats.PhonePortrait), 390, 844);
            Assert.AreEqual(CardBoxRule.Kind.Bottom, b.Kind);
            Assert.AreEqual((0f, 390f), (b.Left, b.Width));
            Assert.IsFalse(b.OneStop);
            Assert.AreEqual(SheetStopRule.Stop.Half, CardBoxRule.StopFor(b, SheetStopRule.Stop.Half));
            Assert.AreEqual(500f, CardBoxRule.Hero(b, 500f), "100 % of the height: no cap under it");
            Assert.AreEqual(CardBoxRule.Kind.Bottom, CardBoxRule.Of(null, 390, 844).Kind, "no format: across");
        }

        [Test]
        public void TabletPortrait_ACentredColumnOf640_TheHeroAtMost40Percent()
        {
            var b = CardBoxRule.Of(F(ScreenFormats.TabletPortrait), 820, 1180);
            Assert.AreEqual(CardBoxRule.Kind.Column, b.Kind);
            Assert.AreEqual((90f, 640f), (b.Left, b.Width));
            Assert.IsFalse(b.OneStop, "Half and Full as on the phone");
            Assert.AreEqual(472f, CardBoxRule.Hero(b, 1000f), 0.01f, "40 % of 1180");
            Assert.AreEqual(300f, CardBoxRule.Hero(b, 300f), "a shorter hero stays");
        }

        [Test]
        public void Landscape_ASideSheetOnTheRight_OneStop_TheCompactHeroOnAPhone()
        {
            var p = CardBoxRule.Of(F(ScreenFormats.PhoneLandscape), 844, 390);
            Assert.AreEqual(CardBoxRule.Kind.Side, p.Kind);
            Assert.AreEqual((484f, 360f), (p.Left, p.Width));
            Assert.IsTrue(p.OneStop && p.Compact);
            Assert.AreEqual(SheetStopRule.Stop.Full, CardBoxRule.StopFor(p, SheetStopRule.Stop.Half), "Half is Full");
            Assert.AreEqual(SheetStopRule.Stop.Peek, CardBoxRule.StopFor(p, SheetStopRule.Stop.Peek), "the Mini stays");
            Assert.AreEqual(214.5f, CardBoxRule.Hero(p, 390f), 0.01f, "55 % of the height");
            var t = CardBoxRule.Of(F(ScreenFormats.TabletLandscape), 1180, 820);
            Assert.AreEqual((740f, 440f), (t.Left, t.Width));
            Assert.IsTrue(t.OneStop && !t.Compact);
            Assert.AreEqual(300f, CardBoxRule.Hero(t, 820f), "300 pt");
            Assert.AreEqual(300f, CardBoxRule.Of(F(ScreenFormats.PhoneLandscape), 300, 390).Width, "never wider than the screen");
        }
    }
}
