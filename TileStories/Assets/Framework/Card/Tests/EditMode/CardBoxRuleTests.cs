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

        // A phone held sideways with the guide's panel: its room is what the hero at its least leaves above the bar; the hero then gives way
        // to the panel it has, never under its least nor over the format's most (the panel moves with the hero's foot, one for one)
        [Test]
        public void PhoneLandscape_ThePanelsRoom_ThenTheHeroGivesWay()
        {
            // - 360 high: the hero starts at 0, the panel must end by 246 (8 over the bar's discs at 254); the title starts 90 over the
            //   hero's foot, the top row ends at 48: the least hero is 138; the panel starts at the hero's foot
            float least = CardBoxRule.Least(48f, 0f, 90f);
            Assert.AreEqual(138f, least, 0.01f, "the title right under the top row");
            Assert.AreEqual(108f, CardBoxRule.PieceRoom(246f, 0f, least, 0f), 0.01f, "the panel's room with the hero at its least");
            Assert.IsNaN(CardBoxRule.PieceRoom(float.NaN, 0f, least, 0f), "not laid out: no room");
            Assert.AreEqual(0f, CardBoxRule.PieceRoom(100f, 0f, least, 0f), "never under nothing");
            Assert.AreEqual(155f, CardBoxRule.HeroBeside(198f, 0f, 91f, 246f, least), 0.01f, "a 91 panel: the hero gives way to 155");
            Assert.AreEqual(198f, CardBoxRule.HeroBeside(198f, 0f, 20f, 246f, least), 0.01f, "a small panel: the format's most");
            Assert.AreEqual(least, CardBoxRule.HeroBeside(198f, 0f, 200f, 246f, least), 0.01f, "...never under its least");
            Assert.AreEqual(198f, CardBoxRule.HeroBeside(198f, 0f, float.NaN, 246f, least), "a panel not laid out: the format's most");
        }
    }
}
