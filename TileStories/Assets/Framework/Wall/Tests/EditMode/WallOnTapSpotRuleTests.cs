// Tests for OnTapSpotRule against the Lab's spot answers
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // Where the On-tap float stands (src/world/on-tap.js tapSpotSolve; test15j [world]'s kernels: beside its place, clear of its place,
    // the markers, a model, the search and the bar, within Line at most; 20 cm: docked; MUTATE world "the solver blind to obstacles"):
    // the Lab's own answers on 18 scenes (LabSpotExpected, written by the Lab), then each rule alone
    [Category("Wall")]
    public class WallOnTapSpotRuleTests
    {
        private static readonly SpotBand Band = new SpotBand(LabSpotExpected.Band[0], LabSpotExpected.Band[1], LabSpotExpected.Band[2], LabSpotExpected.Band[3]);

        private static SpotBox Box(double[] b) => new SpotBox(b[0], b[1], b[2], b[3]);

        private static TapTagPlace PlaceOf(string p) => p == "above" ? TapTagPlace.Above : p == "below" ? TapTagPlace.Below : TapTagPlace.Auto;

        private static TapSpot Solve(LabSpotExpected.Scene s) =>
            OnTapSpotRule.Solve(new SpotPoint(s.Ax, s.Ay), s.W, s.H, PlaceOf(s.Place), s.Gap, 8, s.MaxPx,
                new[] { Box(s.Own) }.Concat(s.Obstacles.Select(Box)).ToList(), Band, s.Prev);

        [Test]
        public void EveryScene_TheLabsSide_Box_LineAndScore_OrDocked()
        {
            foreach (var s in LabSpotExpected.Scenes())
            {
                var r = Solve(s);
                if (s.Side == null)
                {
                    Assert.IsNull(r, s.Name + ": no free spot within reach: docked");
                    continue;
                }
                Assert.IsNotNull(r, s.Name);
                Assert.AreEqual(s.Side, r.Side, s.Name);
                Assert.AreEqual(s.X, r.Box.X, 1e-6, s.Name + " x");
                Assert.AreEqual(s.Y, r.Box.Y, 1e-6, s.Name + " y");
                Assert.AreEqual(s.Len, r.Length, 1e-6, s.Name + " line");
                Assert.AreEqual(s.Score, r.Score, 1e-6, s.Name + " score");
            }
        }

        private static LabSpotExpected.Scene Scene(string name) => LabSpotExpected.Scenes().Single(s => s.Name == name);

        [Test]
        public void TheSpot_ClearOfItsPlaceAndEveryObstacle_InsideTheBand_WithinReach()
        {
            foreach (var s in LabSpotExpected.Scenes().Where(x => x.Side != null))
            {
                var r = Solve(s);
                foreach (var o in new[] { s.Own }.Concat(s.Obstacles))
                    Assert.IsFalse(OnTapSpotRule.Hit(r.Box, Box(o), 8), s.Name + ": clear of " + Box(o));
                Assert.IsTrue(r.Box.X >= Band.X0 && r.Box.X + r.Box.W <= Band.X1 && r.Box.Y >= Band.Y0 && r.Box.Y + r.Box.H <= Band.Y1, s.Name + ": in the band");
                Assert.LessOrEqual(r.Length, s.MaxPx, s.Name);
                var e = OnTapSpotRule.Near(r.Box, r.Anchor);
                Assert.AreEqual((e.X, e.Y), (r.End.X, r.End.Y), "the line ends on the box's nearest point");
            }
        }

        [Test]
        public void NoSpotWithinReach_Docked()
        {
            Assert.IsNull(Solve(Scene("boxed_in")), "eight markers round it");
            Assert.IsNull(Solve(Scene("a_big_place_short_line")), "its own box wider than the line reaches");
            Assert.IsNotNull(Solve(Scene("a_big_place")), "a longer line: a spot");
            var s = Scene("free_wall");
            s.MaxPx = 10;
            Assert.IsNull(Solve(s), "20 cm and the float 26 px away: docked (test15j [world])");
        }

        [Test]
        public void Sticky_TheSideShownBefore_KeptWhileItFits_NotOnceBlocked()
        {
            Assert.AreEqual("t", Solve(Scene("small_float")).Side, "fresh: the most free wall");
            Assert.AreEqual("r", Solve(Scene("small_float_sticky_right")).Side, "shown on the right before: kept");
            Assert.AreEqual("b", Solve(Scene("sticky_bottom_when_it_fits")).Side);
            Assert.AreEqual("t", Solve(Scene("sticky_side_no_longer_fits")).Side, "a marker now on the right: the side moves");
            Assert.AreEqual(Solve(Scene("small_float_sticky_right")).Score, OnTapSpotRule.StickyBonus + 4, 1e-6);
        }

        [Test]
        public void TheTagPlace_AboveOrBelowOnly()
        {
            Assert.IsTrue(Solve(Scene("tag_above")).Side.Contains("t"));
            Assert.IsTrue(Solve(Scene("tag_below")).Side.Contains("b"));
            Assert.AreEqual("b", Solve(Scene("under_the_search")).Side, "no room under the search: below");
            Assert.AreEqual("l", Solve(Scene("near_the_right_edge")).Side, "the band's edge: the other side");
            Assert.AreEqual("tr", Solve(Scene("only_a_corner_free")).Side, "a marker on each side: a corner");
        }

        [Test]
        public void AProjection_EveryCornerInFrontAndInTheBand()
        {
            var s = Scene("small_float");
            var flat = Solve(s);
            // the phone turned: everything above the marker is behind the camera
            var turned = OnTapSpotRule.Solve(new SpotPoint(s.Ax, s.Ay), s.W, s.H, TapTagPlace.Auto, 0, 8, s.MaxPx,
                new[] { Box(s.Own) }, Band, null, (x, y) => new ScreenPoint(x, y, y < s.Ay - 20));
            Assert.AreEqual("t", flat.Side);
            Assert.IsFalse(turned.Side.Contains("t"), "above is behind the camera: " + turned.Side);
        }

        [Test]
        public void ReachScaleAndFacing()
        {
            Assert.AreEqual(120, OnTapSpotRule.ReachPx(60, 2));
            Assert.AreEqual(120, OnTapSpotRule.ReachPx(0, 2), "no Line at most: 60 cm");
            var spot = Solve(Scene("small_float"));
            Assert.AreEqual(13, OnTapSpotRule.LengthCm(spot, 2), 1e-9, "26 px at 2 px per cm");
            Assert.AreEqual((1d, 1.1, 1.25), (OnTapSpotRule.Scale(0.5), OnTapSpotRule.Scale(1.1), OnTapSpotRule.Scale(3)));
            var (box, end) = OnTapSpotRule.Facing(spot.Box, new ScreenPoint(380, 100), Band, new SpotPoint(195, 420));
            Assert.AreEqual((Band.X1 - box.W, Band.Y0), (box.X, box.Y), "seen past the band's corner: kept inside it");
            Assert.AreEqual((box.X, box.Y + box.H), (end.X, end.Y), "the line to the box's nearest corner");
            var band = SpotBand.Of(390, 844, 48, 16, 64);
            Assert.AreEqual((16d, 112d, 374d, 764d), (band.X0, band.Y0, band.X1, band.Y1), "the Lab's tapBand");
        }
    }
}
