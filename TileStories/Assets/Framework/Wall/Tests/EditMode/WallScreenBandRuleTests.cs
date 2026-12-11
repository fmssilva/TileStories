using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The one free band (src/world/world.js worldBand; V9; WC-W0): the Lab's own answers on 18 screens (LabWorldExpected.Bands: a phone's
    // notch, search, bar, route strip, half sheet, Mini, the landscape rail, a tablet's), then each rule alone
    [Category("Wall")]
    public class WallScreenBandRuleTests
    {
        public const double Margin = 16, Gap = 8;

        public static ScreenRect R(double[] r) => new ScreenRect(r[0], r[1], r[2], r[3]);

        // The band of one Lab scene, through the kit's rule (the Lab's selectors become the rule's lists)
        public static ScreenBand BandOf(LabWorldExpected.BandScene s) =>
            ScreenBandRule.Of(s.W, s.H, Margin, Gap, s.Top.Select(R), s.Bar == null ? (ScreenRect?)null : R(s.Bar), s.Controls.Select(R));

        public static ScreenBand BandNamed(string name) => BandOf(LabWorldExpected.Bands().Single(b => b.Name == name));

        [Test]
        public void EveryScreen_TheLabsBand_AndFoot()
        {
            foreach (var s in LabWorldExpected.Bands())
            {
                var b = BandOf(s);
                Assert.AreEqual(s.X0, b.X0, 1e-6, s.Name + " x0");
                Assert.AreEqual(s.Y0, b.Y0, 1e-6, s.Name + " y0");
                Assert.AreEqual(s.X1, b.X1, 1e-6, s.Name + " x1");
                Assert.AreEqual(s.Y1, b.Y1, 1e-6, s.Name + " y1");
                Assert.AreEqual(s.Foot, b.Foot, 1e-6, s.Name + " foot");
                Assert.AreEqual(s.Controls.Count, b.Controls.Count, s.Name + " controls");
            }
        }

        // LY-11, LY-09: on a landscape screen a low control narrower than half its width (the Mini at the foot's left) is an obstacle, not
        // the floor; a column at a side (the side sheet) bounds that side; a full-width sheet still bounds the band from below
        [Test]
        public void Landscape_ANarrowLowControlIsAnObstacle_ASideColumnBoundsItsSide()
        {
            var mini = new ScreenRect(16, 300, 360, 74);
            var b = ScreenBandRule.Of(844, 390, Margin, Gap, null, null, new[] { mini });
            Assert.AreEqual(390 - Margin, b.Y1, 1e-6, "the Mini is not the floor");
            Assert.AreEqual(1, b.Obstacles.Count, "it is an obstacle");
            var side = new ScreenRect(484, 0, 360, 390);
            b = ScreenBandRule.Of(844, 390, Margin, Gap, null, null, new[] { side });
            Assert.AreEqual(484 - Gap, b.X1, 1e-6, "the side sheet bounds the right");
            Assert.AreEqual(390 - Margin, b.Y1, 1e-6, "...not the foot");
            b = ScreenBandRule.Of(390, 844, Margin, Gap, null, null, new[] { new ScreenRect(16, 700, 180, 100) });
            Assert.AreEqual(700 - Gap, b.Y1, 1e-6, "held up a low control stays the floor");
            CollectionAssert.IsEmpty(b.Obstacles);
        }

        [Test]
        public void ThePlainScreen_ItsMarginAllRound()
        {
            var b = ScreenBandRule.Of(390, 844, 16, 8);
            Assert.AreEqual((16d, 16d, 374d, 828d, 16d), (b.X0, b.Y0, b.X1, b.Y1, b.Foot));
        }

        [Test]
        public void TheNotch_TheStatusDockOrTheInsets_ThePhoneAndTheTablet()
        {
            Assert.AreEqual(55, BandNamed("phone_notch_status_dock").Y0, "47 px of status dock and a gap");
            Assert.AreEqual(96, BandNamed("tablet_portrait").Y0, "the lower of the status dock and the search");
            // the same notch as SafeAreaHelper's insets: on top of the margin, all round
            var b = ScreenBandRule.Of(390, 844, 16, 8, insets: new ScreenInsets(10, 47, 20, 34));
            Assert.AreEqual((26d, 63d, 354d, 794d, 50d), (b.X0, b.Y0, b.X1, b.Y1, b.Foot));
            // a top row lower than the insets wins; an inset lower than the rows wins
            Assert.AreEqual(111, ScreenBandRule.Of(390, 844, 16, 8, new[] { new ScreenRect(16, 55, 358, 48) }, insets: new ScreenInsets(0, 47, 0, 0)).Y0);
            Assert.AreEqual(63, ScreenBandRule.Of(390, 844, 16, 8, new[] { new ScreenRect(16, 0, 358, 20) }, insets: new ScreenInsets(0, 47, 0, 0)).Y0);
        }

        [Test]
        public void TheBar_FromBelow_OrARailAtTheSide()
        {
            Assert.AreEqual(772, BandNamed("phone_nav_bar").Y1, "a 64 px bar at the foot");
            Assert.AreEqual(374, BandNamed("phone_nav_bar").X1);
            var rail = BandNamed("phone_landscape_rail");
            Assert.AreEqual(756, rail.X1, "taller than wide: the band stops a gap before it");
            Assert.AreEqual(374, rail.Y1, "and leaves the foot alone");
            Assert.AreEqual(1092, BandNamed("tablet_landscape_rail").X1);
        }

        [Test]
        public void AnOpenControl_HalfSheetOrMini_BoundsTheBandFromBelow_ADropdownHighUpDoesNot()
        {
            Assert.AreEqual(414, BandNamed("phone_half_sheet").Y1, "a half sheet: a gap above it");
            Assert.AreEqual(632, BandNamed("phone_mini").Y1, "the Mini");
            Assert.AreEqual(772, BandNamed("phone_popover_high_ignored").Y1, "a popover over the top: ignored (only the bar bounds it)");
            Assert.AreEqual(492, BandNamed("phone_two_controls_the_lowest_wins").Y1, "two controls: the higher edge wins");
            Assert.AreEqual(472, BandNamed("tablet_landscape_half_sheet").Y1);
            Assert.AreEqual(352, BandNamed("phone_two_controls_the_lowest_wins").Foot);
            // the 60 % line (LowShare): a control ending at 65 % of 844 px stands low, one ending at 55 % does not
            Assert.AreEqual(392, ScreenBandRule.Of(390, 844, 16, 8, controls: new[] { new ScreenRect(16, 400, 358, 148.6) }).Y1);
            Assert.AreEqual(828, ScreenBandRule.Of(390, 844, 16, 8, controls: new[] { new ScreenRect(16, 400, 358, 64.2) }).Y1);
        }

        [Test]
        public void TheBand_NeverInverts_AndAnEmptyRowIsIgnored()
        {
            var tall = BandNamed("phone_sheet_taller_than_the_screen");
            Assert.AreEqual(tall.Y0, tall.Y1, "a sheet up to the search: no room, a zero height, never negative");
            Assert.AreEqual(0, tall.Height);
            var tiny = BandNamed("tiny_screen_band_never_inverts");
            Assert.GreaterOrEqual(tiny.Y1, tiny.Y0, "a short screen with a bar and a sheet: a thin band, never inverted");
            var hidden = ScreenBandRule.Of(390, 844, 16, 8, new[] { new ScreenRect(16, 40, 358, 0) });
            Assert.AreEqual(16, hidden.Y0, "a hidden row has no height: it takes no room");
        }

        [Test]
        public void UnderAControl_APointWithItsTouchTarget_ABox_AMiddle()
        {
            var b = BandNamed("phone_half_sheet");
            Assert.IsTrue(ScreenBandRule.UnderControl(b, 195, 500, 48));
            Assert.IsTrue(ScreenBandRule.UnderControl(b, 195, 422 - 20, 48), "its touch target reaches into the sheet");
            Assert.IsFalse(ScreenBandRule.UnderControl(b, 195, 300, 48));
            Assert.IsTrue(ScreenBandRule.BoxUnder(b, new ScreenRect(100, 400, 100, 40)));
            Assert.IsFalse(ScreenBandRule.BoxUnder(b, new ScreenRect(100, 300, 100, 40)));
            Assert.IsFalse(ScreenBandRule.MiddleUnder(b, new ScreenRect(100, 340, 100, 100)), "an edge under the sheet: its middle is not");
            Assert.IsTrue(ScreenBandRule.MiddleUnder(b, new ScreenRect(100, 400, 100, 100)));
        }
    }
}
