using NUnit.Framework;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // A wall panel's size by the screen (WP-118..121, study WC-S1 model C): opens at 6 cm, 20-60 % of the short side, follows walking at
    // 50 % from its opening at 2 m; the WC-S1 table (phone 6.5 cm, tablet 16.0 x 22.9 cm) within 0.2 cm; the pinch's limits; the calm
    [Category("Wall")]
    public class WallWorldOpenSizeTests
    {
        private const double PhoneShortCm = 6.5, TabletShortCm = 16.0;

        private static double Cm(double shortCm, double atM, double openedAtM = 2)
        {
            var panel = WorldClasses.Of(WorldClasses.Panel);
            double pt = WorldSizeRule.AutoPt(panel, shortCm * WorldSizeRule.DpPerCm, openedAtM, atM);
            return pt / WorldSizeRule.DpPerCm;
        }

        // The WC-S1 table, model C (opened at 2 m, then walking to 1 m and 4 m): portrait and landscape share the short side
        [TestCase("phone portrait", PhoneShortCm, 1, 3.9)]
        [TestCase("phone portrait", PhoneShortCm, 2, 3.9)]
        [TestCase("phone portrait", PhoneShortCm, 4, 2.8)]
        [TestCase("tablet portrait", TabletShortCm, 1, 8.5)]
        [TestCase("tablet portrait", TabletShortCm, 2, 6.0)]
        [TestCase("tablet portrait", TabletShortCm, 4, 4.2)]
        [TestCase("tablet landscape", TabletShortCm, 1, 8.5)]
        [TestCase("tablet landscape", TabletShortCm, 2, 6.0)]
        [TestCase("tablet landscape", TabletShortCm, 4, 4.2)]
        public void TheStudysTable_WithinTwoMillimetres(string format, double shortCm, double atM, double expectCm)
        {
            Assert.AreEqual(expectCm, Cm(shortCm, atM), 0.2, format + " at " + atM + " m");
        }

        [Test]
        public void ItOpensAtSixCm_AtAnyDistance_UnderTheShortSidesLimits()
        {
            foreach (double d in new[] { 0.5, 1, 3, 6 })
            {
                Assert.AreEqual(6.0, Cm(TabletShortCm, d, d), 1e-9, "the tablet opens at 6 cm wherever the visitor stands (" + d + " m)");
                Assert.AreEqual(0.6 * PhoneShortCm, Cm(PhoneShortCm, d, d), 1e-9, "the phone: 60 % of its short side wins");
            }
            Assert.AreEqual(0.2 * TabletShortCm, Cm(TabletShortCm, 40), 1e-9, "far away: never under 20 % of the short side");
            Assert.AreEqual(0.6 * TabletShortCm, Cm(TabletShortCm, 0.1), 1e-9, "close: never over 60 %");
        }

        [Test]
        public void FollowingAtHalf_DoublingTheDistance_IsTimesPointSevenOne()
        {
            Assert.AreEqual(System.Math.Sqrt(0.5), WorldSizeRule.Follow(2, 4, 0.5), 1e-12);
            Assert.AreEqual(1, WorldSizeRule.Follow(2, 4, 0), 1e-12, "0 % = fixed on the screen");
            Assert.AreEqual(0.5, WorldSizeRule.Follow(2, 4, 1), 1e-12, "100 % = a real object");
            Assert.AreEqual(1, WorldSizeRule.Follow(0, 4, 0.5), 1e-12, "not opened yet: no change");
        }

        [Test]
        public void TheResolver_ReadsOpensAtFollowAndPinch_DownTheChain()
        {
            var code = WorldClassResolver.Of(WorldClasses.Panel);
            Assert.AreEqual(6, code.OpenCm);
            Assert.AreEqual(0.5, code.Follow, 1e-9);
            Assert.AreEqual(90, code.PinchMax.Value.Value, 1e-9);
            var app = new WorldDocument();
            app.classes.panel.size_open_cm = 5;
            var wall = new WorldDocument();
            wall.classes.panel.follow = 0.25f;
            var cell = new WorldCell { pinch_max = 80 };
            var r = WorldClassResolver.Of(WorldClasses.Panel, cell, wall, app);
            Assert.AreEqual(5, r.OpenCm, "the App tab's opens at");
            Assert.AreEqual(0.25, r.Follow, 1e-6, "the wall's follow");
            Assert.AreEqual(80, r.PinchMax.Value.Value, 1e-6, "the client's pinch");
            Assert.IsNull(WorldClassResolver.Of(WorldClasses.Panel, new WorldCell { size_open_cm = 0 }).OpenCm, "0 = keeps its cm on the wall");
            Assert.IsNull(WorldClassResolver.Of(WorldClasses.Azu).OpenCm, "only the panel opens by the screen");
            CollectionAssert.Contains(WorldClassResolver.Changed(WorldClasses.Panel, cell), "pinch at most 80 %");
        }

        [Test]
        public void ThePinch_BetweenTheTouchFloorAndItsMost()
        {
            Assert.AreEqual(1.5, WorldSizeRule.PinchZoom(1.5, 200, 150, 900), 1e-9, "inside: as pinched");
            Assert.AreEqual(2.0, WorldSizeRule.PinchZoom(3, 200, 150, 400), 1e-9, "never past its most (90 % of the short side)");
            Assert.AreEqual(0.75, WorldSizeRule.PinchZoom(0.6, 200, 150, 900), 1e-9, "never under the touch floor");
            Assert.AreEqual(1, WorldSizeRule.PinchZoom(0.6, 100, 150, 900), 1e-9, "already under the floor: it cannot shrink");
            var panel = WorldClasses.Of(WorldClasses.Panel);
            double shortPt = PhoneShortCm * WorldSizeRule.DpPerCm, auto = WorldSizeRule.AutoPt(panel, shortPt, 2, 2);
            Assert.AreEqual(0.9 * shortPt, auto * WorldSizeRule.PinchZoom(3, auto, 0, panel.PinchMax.Value.Px(shortPt)), 1e-9,
                "on the phone the pinch reaches 90 % of the short side, past the 60 % of its own size");
        }

        [Test]
        public void TheCalm_DeadZone_Smoothing_AndReduceMotion()
        {
            var calm = new SizeCalm();
            calm.Step(2, 0, false);
            for (int i = 0; i < 60; i++) calm.Step(i % 2 == 0 ? 2.1 : 2.0, 1 / 60.0, false);
            Assert.AreEqual(2, calm.Shown, 1e-9, "a jitter inside 10 % never moves it");
            for (int i = 0; i < 18; i++) calm.Step(4, 1 / 60.0, false);
            Assert.That(calm.Shown, Is.InRange(2.5, 3.5), "a walk past 10 %: it moves smoothly, not at once (0.3 s in)");
            for (int i = 0; i < 120; i++) calm.Step(4, 1 / 60.0, false);
            Assert.AreEqual(4, calm.Shown, 0.01, "after 2 s: there");
            for (int i = 0; i < 90; i++) calm.Step(4.2, 1 / 60.0, false);
            Assert.AreEqual(4.2, calm.Shown, 0.02, "standing still it settles on S exactly, even inside the dead zone");

            var reduced = new SizeCalm();
            reduced.Step(2, 0, true);
            for (int i = 0; i < 30; i++) reduced.Step(2 + i * 0.1, 1 / 60.0, true);
            Assert.AreEqual(2, reduced.Shown, 1e-9, "Reduce Motion: nothing while the visitor walks");
            for (int i = 0; i < 30; i++) reduced.Step(5, 1 / 60.0, true);
            Assert.AreEqual(5, reduced.Shown, 1e-9, "then at once when the visitor stops");
        }
    }
}
