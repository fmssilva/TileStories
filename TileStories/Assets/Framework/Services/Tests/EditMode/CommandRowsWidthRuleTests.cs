// The world command bar's width and place (§20, §20b b4).
// = the piece; never below the buttons at a finger each, nor below its keys as laid out; never above 90 % of the screen; kept on screen at an edge; base below what is seen → up inside the piece.
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("Services")]
    public class CommandRowsWidthRuleTests
    {
        private const double Target = 48, Gap = 8, BarH = 64, ScreenW = 390;
        private static readonly ScreenRect Seen = new(0, 0, 390, 560);

        [Test]
        public void ANormalPiece_TheBarIsItsWidth_CentredOnItsBase()
        {
            var (bar, inside) = CommandRowsWidthRule.Of(new ScreenRect(70, 150, 250, 165), 4, Target, Gap, BarH, ScreenW, Seen, Gap);
            Assert.AreEqual(250, bar.W, 1e-9);
            Assert.AreEqual(70, bar.L, 1e-9, "centred on the base");
            Assert.AreEqual(315, bar.T, 1e-9, "under the piece");
            Assert.IsFalse(inside);
        }

        [Test]
        public void ATinyPiece_TheFingerMinimum()
        {
            double min = CommandRowsWidthRule.Min(4, Target, Gap);
            Assert.AreEqual(4 * 48 + 5 * 8, min, 1e-9);
            var (bar, _) = CommandRowsWidthRule.Of(new ScreenRect(160, 255, 70, 45), 4, Target, Gap, BarH, ScreenW, Seen, Gap);
            Assert.AreEqual(min, bar.W, 1e-9, "never below the buttons at a finger each");
            Assert.AreEqual(195 - min / 2, bar.L, 1e-9, "still centred on the base");
        }

        [Test]
        public void AHugePiece_NinetyPercent_UpInsideThePiece()
        {
            var (bar, inside) = CommandRowsWidthRule.Of(new ScreenRect(-205, 60, 800, 700), 4, Target, Gap, BarH, ScreenW, Seen, Gap);
            Assert.AreEqual(0.9 * ScreenW, bar.W, 1e-9, "never above 90 % of the screen");
            Assert.IsTrue(inside, "its base is below what is seen");
            Assert.AreEqual(Seen.Bottom - BarH - Gap, bar.T, 1e-9, "a lift above the seen bottom, inside the piece");
            Assert.AreEqual(195 - bar.W / 2, bar.L, 1e-9);
        }

        [Test]
        public void APieceAtAnEdge_TheBarStaysOnScreen()
        {
            var (bar, inside) = CommandRowsWidthRule.Of(new ScreenRect(250, 220, 140, 90), 4, Target, Gap, BarH, ScreenW, Seen, Gap);
            Assert.AreEqual(Seen.Right - bar.W, bar.L, 1e-9, "slides in, still under the piece");
            Assert.IsFalse(inside);
            var (left, _) = CommandRowsWidthRule.Of(new ScreenRect(-60, 220, 140, 90), 4, Target, Gap, BarH, ScreenW, Seen, Gap);
            Assert.AreEqual(0, left.L, 1e-9);
        }

        [Test]
        public void WiderKeysThanAFingerEach_TheBarTakesTheirLaidOutWidth_StillOnScreen()
        {
            var (bar, _) = CommandRowsWidthRule.Of(new ScreenRect(200, 160, 150, 120), 4, Target, Gap, BarH, ScreenW, Seen, Gap, 300);
            Assert.AreEqual(300, bar.W, 1e-9, "a page's keys (a speed pill) as laid out");
            Assert.AreEqual(Seen.Right - 300, bar.L, 1e-9, "slid in, never cut at the edge");
            var (wide, _) = CommandRowsWidthRule.Of(new ScreenRect(200, 160, 150, 120), 4, Target, Gap, BarH, ScreenW, Seen, Gap, 900);
            Assert.AreEqual(ScreenW, wide.W, 1e-9, "never wider than the screen");
        }
    }
}
