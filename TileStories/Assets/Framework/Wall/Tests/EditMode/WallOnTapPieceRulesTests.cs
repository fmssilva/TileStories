// Tests for On tap's piece rules: crop, row and exit
// The Lab's on-tap.js tapPictureCrop, tapClampFlat, tapSpotKeep, tapExit; on-tap-compose.js tcpFit (rounds L3b-L3c),
// each matched with the Lab's own answers on fixed scenes (LabComposeExpected.Crops, Clamps, Rows, Exits).
using System.Linq;
using NUnit.Framework;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class WallOnTapPieceRulesTests
    {
        [Test]
        public void TheCrop_AsTheLab_CoverCentredOnThePlace_InsideThePicture_AtOneScale()
        {
            Assert.AreEqual(9, LabComposeExpected.Crops.Length);
            foreach (var c in LabComposeExpected.Crops)
            {
                var r = OnTapPictureRule.Crop(new WallBox(c[0], c[1], c[2], c[3]), c[4], c[5], c[6], c[7]);
                string what = string.Join(" ", c.Take(8));
                Assert.AreEqual(c[8], r.X0, 1e-5, what);
                Assert.AreEqual(c[9], r.Y0, 1e-5, what);
                Assert.AreEqual(c[10], r.W, 1e-5, what);
                Assert.AreEqual(c[11], r.H, 1e-5, what);
                Assert.AreEqual(c[12], r.Scale, 1e-5, what);
                Assert.AreEqual(c[4] / c[5], r.W / r.H, 1e-9, what + ": the frame's shape (never stretched)");
                Assert.IsTrue(r.X0 >= 0 && r.Y0 >= 0 && r.X0 + r.W <= c[6] + 1e-9 && r.Y0 + r.H <= c[7] + 1e-9, what + ": inside the picture");
            }
        }

        [Test]
        public void TheKeptSpot_FollowsTheAnchor_TakesANearSolvedSpot_AndEasesOut()
        {
            var o = WallPanelKeepRule.KeptOffset(new SpotPoint(40, -120), new SpotPoint(0, 0), new SpotPoint(0, 60));
            Assert.AreEqual((40.0, -180.0), (o.X, o.Y), "Media opened over the body: the float grew 60 at its top, the body stays");
            Assert.IsTrue(WallPanelKeepRule.TakeSolved(new SpotBox(100, 100, 50, 50), new SpotBox(105, 104, 50, 50)), "within 8 px: taken");
            Assert.IsFalse(WallPanelKeepRule.TakeSolved(new SpotBox(100, 100, 50, 50), new SpotBox(108, 100, 50, 50)), "8 px or more: the clamp holds");
            var half = WallPanelKeepRule.SlideAt(new SpotPoint(0, 0), new SpotPoint(100, 0), 150, 300);
            Assert.AreEqual(87.5, half.X, 1e-9, "an ease-out cubic: 1 - (1 - 0.5)^3");
            Assert.AreEqual(100, WallPanelKeepRule.SlideAt(new SpotPoint(0, 0), new SpotPoint(100, 0), 10, 0).X, "Reduce Motion: at once");
            Assert.AreEqual(100, WallPanelKeepRule.SlideAt(new SpotPoint(0, 0), new SpotPoint(100, 0), 900, 300).X, "done");
        }

        [Test]
        public void TheRowFit_AndTheClearPicture_AsTheLab()
        {
            Assert.AreEqual(8, LabComposeExpected.Rows.Length);
            foreach (var r in LabComposeExpected.Rows)
            {
                double D(int i) => double.Parse(r[i], System.Globalization.CultureInfo.InvariantCulture);
                string what = string.Join(" ", r.Take(7));
                Assert.AreEqual(r[7], OnTapRowRule.Fit(D(0), D(1), D(2)).ToString().ToLowerInvariant(), what + ": the row");
                Assert.AreEqual(D(9), OnTapRowRule.ClearPicturePt(D(4), D(3), 720, r[5] == "true", r[6] == "true"), 0.5, what + ": the clear picture (the Lab writes whole px)");
            }
            Assert.AreEqual(40, OnTapRowRule.ClearPicturePt(150, 2000, 720, true, false), "never under min_clear_pt");
        }

        [Test]
        public void TheExit_AsTheLab_BackTowardTheMarker_AtOnceForAnActionReduceMotionOrNoFloat()
        {
            Assert.AreEqual((LabComposeExpected.ExitShare, LabComposeExpected.ExitScale), (OnTapExitRule.Share, OnTapExitRule.Scale), "on-tap-compose.css tcpOut");
            foreach (var e in LabComposeExpected.Exits)
                Assert.AreEqual(e[3], OnTapExitRule.AtOnce(e[0], e[1], e[2]), "action " + e[0] + ", reduce " + e[1] + ", float " + e[2]);
            Assert.IsTrue(OnTapExitRule.AtOnce(false, false, true, 0), "a zero exit duration: at once");
            var t = OnTapExitRule.Toward(new SpotPoint(-100, 40));
            Assert.AreEqual((-30.0, 12.0), (t.X, t.Y));
        }
    }
}
