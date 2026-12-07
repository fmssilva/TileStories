// Tests for On tap's piece rules: depth, crop, row and exit
using System.Linq;
using NUnit.Framework;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The float's pieces (on-tap.js tapDepth, tapPictureCrop, tapClampFlat, tapSpotKeep, tapExit; on-tap-compose.js tcpFit; rounds L3b-L3c),
    // each matched with the Lab's own answers on fixed scenes (LabComposeExpected.Depths, Crops, Clamps, Rows, Exits)
    [Category("Wall")]
    public class WallOnTapPieceRulesTests
    {
        [Test]
        public void TheDepth_AsTheLab_FlatLiftedLayered_LoweredUntilItFits_NoLeanWhileLayeredOrTurned()
        {
            var scenes = LabComposeExpected.Depths();
            Assert.GreaterOrEqual(scenes.Count, 14);
            const double pxPerCm = 8 * 390 / 1000.0;
            foreach (var s in scenes)
            {
                // the float of 280 x 300 at (50, 100) whose seen box grows by G px a px of z, inside the band 8..382 x 60..780 (the Lab's z at 0.1 px)
                bool Fits(double z)
                {
                    double zr = System.Math.Round(z, 1), x = 50 - zr * s.G, y = 100 - zr * s.G, w = 280 + 2 * zr * s.G, h = 300 + 2 * zr * s.G;
                    return !(x < 8 - 1 || y < 60 - 1 || x + w > 382 + 1 || y + h > 780 + 1);
                }
                // - the scene's own turn (the Lab's hinge then; WallPanelTurnRule's now, OT-90): the depth given a turn is what is checked
                var facing = new TapFacing(s.Hinge, s.Yaw > 0, System.Math.Abs(s.Yaw) - System.Math.Abs(s.Hinge), 0);
                var d = OnTapDepthRule.Of(s.Lift, facing, s.Yaw, 0.5, 25, pxPerCm, Fits);
                string what = s.Lift + " g" + s.G + " yaw " + s.Yaw + " " + s.Facing;
                Assert.AreEqual(s.Joint, d.JointZ, 1e-5, what + ": where the line meets it");
                if (s.Want > 0)
                {
                    Assert.AreEqual(s.Want, d.WantPx, 1e-5, what + ": the lift wanted");
                    Assert.AreEqual(s.Z, d.Z, 1e-5, what + ": the lift after the refits");
                    Assert.AreEqual(s.Lean, d.LeanDeg, 1e-9, what + ": the lean");
                }
                else Assert.AreEqual(0, d.Z, what);
                if (s.Pieces.Length == 3)
                {
                    Assert.AreEqual(s.Pieces[0], d.PicZ, 0.051, what + ": the picture's plane");
                    Assert.AreEqual(s.Pieces[1], d.WordsZ, 0.051, what + ": the words' plane");
                    Assert.AreEqual(s.Pieces[2], d.BtnsZ, 0.051, what + ": the buttons' plane");
                }
            }
            var never = OnTapDepthRule.Of("lifted", default(TapFacing), 0, 0, 25, pxPerCm, z => false);
            Assert.AreEqual(4, never.Refits, "at most four refits");
            Assert.AreEqual(10 * pxPerCm * 0.6 * 0.6 * 0.6 * 0.6, never.Z, 1e-9);
        }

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
        public void TheClamp_AsTheLab_FromTheFrontAndTurned_BehindThePhoneLeavesTheWall()
        {
            var band = new TileStories.Services.ScreenBand(8, 60, 382, 780, 64, null);
            SpotBox? Seen(SpotBox b) => new SpotBox(1.1 * b.X + 5, 0.9 * b.Y - 3, 1.1 * b.W, 0.9 * b.H);
            SpotPoint Project(SpotPoint p) => new SpotPoint(1.1 * p.X + 5, 0.9 * p.Y - 3);
            SpotPoint Unproject(SpotPoint p) => new SpotPoint((p.X - 5) / 1.1, (p.Y + 3) / 0.9);
            foreach (var c in LabComposeExpected.Clamps)
            {
                var b = new SpotBox(c[2], c[3], c[4], c[5]);
                var r = c[1] == 1 ? WallPanelKeepRule.Clamp(b, band, false, x => null, Project, Unproject) : WallPanelKeepRule.Clamp(b, band, c[0] == 1, Seen, Project, Unproject);
                string what = string.Join(" ", c.Take(6));
                Assert.AreEqual(c[6], r.Box.X, 1e-5, what);
                Assert.AreEqual(c[7], r.Box.Y, 1e-5, what);
                Assert.AreEqual((c[10] == 1, c[11] == 1), (r.Wall, r.Moved), what + ": on the wall, moved");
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
