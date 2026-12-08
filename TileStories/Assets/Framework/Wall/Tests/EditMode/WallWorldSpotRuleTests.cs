using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // Where a panel stands (src/world/wall-panel.js wpSpotSolve, On tap's tapSpotSolve made general; WC-W0): the Lab's own answers on 38
    // scenes whose bands are the 18 screens of WallScreenBandRuleTests (so the band and the solver are proved together), then each rule alone.
    // The Lab's On tap spot scenes run on the same solver in WallWorldSpotOnTapScenesTests; the kept spot (Clamp, KeptOffset, SlideAt)
    // is WallPanelKeepRule's (WallOnTapPieceRulesTests)
    [Category("Wall")]
    public class WallWorldSpotRuleTests
    {
        private static SpotBox Box(double[] b) => new SpotBox(b[0], b[1], b[2], b[3]);

        private static SpotPlace PlaceOf(string p) => p == "above" ? SpotPlace.Above : p == "below" ? SpotPlace.Below : SpotPlace.Auto;

        private static ScreenPoint Project(double x, double y) =>
            new ScreenPoint(x * LabWorldExpected.ProjectScale + LabWorldExpected.ProjectX, y * LabWorldExpected.ProjectScale + LabWorldExpected.ProjectY, y > LabWorldExpected.BehindAboveY);

        private static ScreenBand BandOf(LabWorldExpected.SpotScene s) => WallScreenBandRuleTests.BandNamed(s.Band);

        private static IReadOnlyList<SpotBox> ObstaclesOf(LabWorldExpected.SpotScene s) => new[] { Box(s.Own) }.Concat(s.Obstacles.Select(Box)).ToList();

        private static WorldSpot Solve(LabWorldExpected.SpotScene s, ScreenBand band = null, IReadOnlyList<SpotBox> obstacles = null)
        {
            var look = new WorldSpotLook(PlaceOf(s.Place), s.Gap, s.Inset, s.Only, s.Near == null ? (SpotBox?)null : new SpotBox(s.Near[0], s.Near[1], 0, 0));
            System.Func<SpotBox, string, IEnumerable<SpotBox>> own = s.OwnBox == null ? null
                : (b, side) => s.OwnSides.Contains(side) ? new[] { Box(s.OwnBox) } : new SpotBox[0];
            return WorldSpotRule.Solve(new SpotPoint(s.Ax, s.Ay), s.W, s.H, look, 8, s.MaxPx, obstacles ?? ObstaclesOf(s), band ?? BandOf(s), s.Prev,
                s.Project ? (System.Func<double, double, ScreenPoint>)Project : null, own);
        }

        private static LabWorldExpected.SpotScene Scene(string name) => LabWorldExpected.Spots().Single(s => s.Name == name);

        [Test]
        public void EveryScene_TheLabsSide_Box_LineAndScore_OrDocked()
        {
            Assert.GreaterOrEqual(LabWorldExpected.Spots().Count, 38);
            foreach (var s in LabWorldExpected.Spots())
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

        [Test]
        public void TheSpot_ClearOfItsPlaceAndEveryObstacle_InsideTheBand_WithinReach()
        {
            foreach (var s in LabWorldExpected.Spots().Where(x => x.Side != null))
            {
                var r = Solve(s);
                var band = BandOf(s);
                foreach (var o in ObstaclesOf(s)) Assert.IsFalse(WorldSpotRule.Hit(r.Box, o, 8), s.Name + ": clear of " + o);
                double ins = s.Inset;
                if (!s.Project)
                    Assert.IsTrue(r.Box.X >= band.X0 + ins && r.Box.X + r.Box.W <= band.X1 - ins && r.Box.Y >= band.Y0 + ins && r.Box.Y + r.Box.H <= band.Y1 - ins, s.Name + ": in the band");
                Assert.LessOrEqual(r.Length, s.MaxPx, s.Name);
                var e = WorldSpotRule.Near(r.Box, r.Anchor);
                Assert.AreEqual((e.X, e.Y), (r.End.X, r.End.Y), "the line ends on the box's nearest point");
            }
        }

        [Test]
        public void TheSolver_SeesItsObstacles_BlindToThem_ItWouldLandOnThePlace()
        {
            var s = Scene("free_wall");
            Assert.IsFalse(WorldSpotRule.Hit(Solve(s).Box, Box(s.Own), 8), "a panel never covers its own place");
            var place = Box(s.Own);
            // the whole wall around is blocked except one side: only that side can answer
            var blocked = new[] { place, new SpotBox(0, 0, 390, 380), new SpotBox(0, 460, 390, 380) };
            var r = Solve(s, null, blocked);
            Assert.IsTrue(r == null || !blocked.Any(o => WorldSpotRule.Hit(r.Box, o, 8)), "every candidate is checked against every obstacle");
        }

        [Test]
        public void TheBand_AHalfSheetOrTheMini_MovesTheSpotOutOfIt()
        {
            var plain = Solve(Scene("free_wall"));
            Assert.IsNotNull(plain);
            var sheet = Solve(Scene("half_sheet_band"));
            Assert.Less(sheet.Box.Y + sheet.Box.H, 414 + 1e-6, "the half sheet's band ends at 414");
            var mini = Solve(Scene("mini_band_low_marker"));
            Assert.LessOrEqual(mini.Box.Y + mini.Box.H, 632, "the Mini's band ends at 632");
            var notch = Solve(Scene("notch_band_high_marker"));
            Assert.GreaterOrEqual(notch.Box.Y, 111, "under the notch and the search");
            var rail = Solve(Scene("landscape_rail_right_marker"));
            Assert.LessOrEqual(rail.Box.X + rail.Box.W, 756, "the landscape rail's band ends at 756");
            Assert.AreEqual("l", rail.Side, "the right is the rail's: the left");
        }

        [Test]
        public void NoSpotWithinReach_Docked()
        {
            Assert.IsNull(Solve(Scene("boxed_in")), "eight markers round it");
            Assert.IsNull(Solve(Scene("a_big_place_short_line")), "its own box wider than the line reaches");
            Assert.IsNotNull(Solve(Scene("a_big_place")), "a longer line: a spot");
            var s = Scene("free_wall");
            s.MaxPx = 10;
            Assert.IsNull(Solve(s), "20 cm and the panel 26 px away: docked (test15j [world])");
            Assert.IsNull(Solve(Scene("only_left_blocked")), "only one side tried, and it is blocked");
        }

        [Test]
        public void Sticky_TheSideShownBefore_KeptWhileItFits_NotOnceBlocked()
        {
            Assert.AreEqual("t", Solve(Scene("small_float")).Side, "fresh: the most free wall");
            Assert.AreEqual("r", Solve(Scene("small_float_sticky_right")).Side, "shown on the right before: kept");
            Assert.AreEqual("b", Solve(Scene("sticky_bottom_when_it_fits")).Side);
            Assert.AreEqual("t", Solve(Scene("sticky_side_no_longer_fits")).Side, "a marker now on the right: the side moves");
            Assert.AreEqual(WorldSpotRule.StickyBonus + 4, Solve(Scene("small_float_sticky_right")).Score, 1e-6);
            Assert.AreEqual(44.5, Solve(Scene("projected_sticky_top")).Score, 1e-6, "kept on a projected frame too");
        }

        [Test]
        public void TheTagPlace_AboveOrBelowOnly_AndTheCorners()
        {
            Assert.IsTrue(Solve(Scene("tag_above")).Side.Contains("t"));
            Assert.IsTrue(Solve(Scene("tag_below")).Side.Contains("b"));
            Assert.AreEqual("b", Solve(Scene("under_the_search")).Side, "no room under the search: below");
            Assert.IsNull(Solve(Scene("tag_above_no_room")), "a tag above where there is no room above: docked, never below");
            Assert.IsNull(Solve(Scene("tag_below_no_room")), "a tag below at the foot of the band: docked, never above");
            Assert.AreEqual("l", Solve(Scene("near_the_right_edge")).Side, "the band's edge: the other side");
            Assert.AreEqual("tr", Solve(Scene("only_a_corner_free")).Side, "a marker on each side: a corner");
        }

        [Test]
        public void TheLooksGap_TheInset_Only_Near()
        {
            Assert.AreEqual(40, Solve(Scene("look_gap_40")).Length, 1e-6, "the look's gap: the line starts 40 px out");
            var inset = Solve(Scene("inset_near_the_edge"));
            Assert.LessOrEqual(inset.Box.X + inset.Box.W, 374 - 24, "an inset of 24 shrinks the band all round");
            Assert.AreEqual("b", Solve(Scene("only_below")).Side, "Only: that side or none");
            Assert.AreEqual("t", Solve(Scene("no_inset_the_only_side_fits")).Side);
            Assert.IsNull(Solve(Scene("inset_blocks_the_only_side")), "the same side, the band shrunk by 24: no room, docked");
            var kept = Solve(Scene("near_a_kept_box"));
            Assert.AreEqual(163, kept.Box.X, 1e-6, "Near: the free fit nearest to the kept box, not the first (115)");
            Assert.AreNotEqual(Solve(Scene("free_wall")).Box.X, kept.Box.X);
            Assert.AreEqual("b", Solve(Scene("near_pushed_by_a_marker")).Side, "Near blocked on its side by a marker: the next free side");
        }

        [Test]
        public void ACandidatesOwnObstacles_AzusFeetOnlyBlockTheSidesTheyStandOn()
        {
            var open = Solve(Scene("free_wall"));
            Assert.AreEqual("t", open.Side, "nothing in the way: above");
            var s = Scene("own_feet_block_the_top");
            var r = Solve(s);
            Assert.AreNotEqual("t", r.Side, "the feet stand on the top and its corners: the answer is elsewhere");
            Assert.IsFalse(r.Side.Contains("t"), r.Side);
            var one = Solve(Scene("own_feet_on_the_top_side_only"));
            Assert.AreNotEqual("t", one.Side, "the top side alone is blocked");
            Assert.IsTrue(one.Side.Contains("t") || one.Side == "b" || one.Side == "l" || one.Side == "r", one.Side);
            Assert.IsFalse(WorldSpotRule.Hit(r.Box, Box(s.OwnBox), 8) && s.OwnSides.Contains(r.Side), "never on its feet");
        }

        [Test]
        public void AProjection_EveryCornerInFrontAndInTheBand()
        {
            var s = Scene("projected_in_view");
            Assert.AreEqual("t", Solve(s).Side);
            var behind = Solve(Scene("projected_corners_behind"));
            Assert.IsNotNull(behind);
            Assert.LessOrEqual(Project(behind.Box.X, behind.Box.Y + behind.Box.H).Y, 720 * 0.9 + 30 + 1e-6);
            // the phone turned: everything above the marker is behind the camera
            var plain = new WorldSpotLook();
            var flat = WorldSpotRule.Solve(new SpotPoint(195, 420), 110, 60, plain, 8, 120, new[] { Box(Scene("small_float").Own) }, BandOf(Scene("small_float")));
            var turned = WorldSpotRule.Solve(new SpotPoint(195, 420), 110, 60, plain, 8, 120, new[] { Box(Scene("small_float").Own) }, BandOf(Scene("small_float")), null,
                (x, y) => new ScreenPoint(x, y, y < 400));
            Assert.AreEqual("t", flat.Side);
            Assert.IsFalse(turned.Side.Contains("t"), "above is behind the camera: " + turned.Side);
        }

        [Test]
        public void TheHelpers_Near_Hit_Free_AndTheSides()
        {
            var b = new SpotBox(10, 10, 20, 20);
            var n = WorldSpotRule.Near(b, new SpotPoint(0, 5));
            Assert.AreEqual((10d, 10d), (n.X, n.Y), "a point left of and above the box: its corner");
            var m = WorldSpotRule.Near(b, new SpotPoint(20, 50));
            Assert.AreEqual((20d, 30d), (m.X, m.Y), "below it: straight up to its foot");
            Assert.IsTrue(WorldSpotRule.Hit(b, new SpotBox(35, 10, 10, 10), 8), "5 px apart, a gap of 8");
            Assert.IsFalse(WorldSpotRule.Hit(b, new SpotBox(35, 10, 10, 10), 4));
            var band = new ScreenBand(0, 0, 100, 100, 0, null);
            Assert.AreEqual(10, WorldSpotRule.Free(b, band, null), "10 px to the band's edge");
            Assert.AreEqual(5, WorldSpotRule.Free(b, band, new[] { new SpotBox(35, 10, 10, 10) }), "5 px to the nearest obstacle");
            Assert.AreEqual(60, WorldSpotRule.Free(new SpotBox(100, 100, 20, 20), new ScreenBand(0, 0, 400, 400, 0, null), null), "capped at 60");
            Assert.AreEqual(new[] { "r", "l", "t", "b", "tr", "tl", "br", "bl" }, WorldSpotRule.Sides.Select(s => s.side));
        }

        // The fit ladder (WP-68; the Lab's wpSpotFit): every obstacle; then the soft ones give way; then one scale in 4 % steps down to the
        // floor, clear of the hard ones; else none (never over its own place)
        [Test]
        public void TheFitLadder_AllThenTheSoftGiveWayThenShrinkToTheFloor_ElseNone()
        {
            var anchor = new SpotPoint(195, 400);
            var own = new List<SpotBox> { new SpotBox(173, 378, 44, 44) };
            var look = new WorldSpotLook(SpotPlace.Auto, 32);
            var open = new ScreenBand(0, 0, 390, 844, 0, null);
            var all = WorldSpotRule.Fit(anchor, 200, 150, look, 8, 1e4, own, null, open, 0);
            Assert.AreEqual((FitTier.All, 1.0), (all.Tier, all.K), "room: every obstacle kept, full size");

            var everywhere = new List<SpotBox> { new SpotBox(0, 0, 390, 844) };
            var hard = WorldSpotRule.Fit(anchor, 200, 150, look, 8, 1e4, own, everywhere, open, 0);
            Assert.AreEqual((FitTier.Hard, 1.0), (hard.Tier, hard.K), "the other markers give way when nothing else fits");
            Assert.IsFalse(WorldSpotRule.Hit(hard.Spot.Box, own[0], 8), "never over its own place");
            Assert.IsNull(WorldSpotRule.Fit(anchor, 200, 150, look, 8, 1e4, everywhere, null, open, 0), "a hard obstacle everywhere: none");

            // - a band 140 tall: 150 never fits; 200 x 0.8 = 160 beside the anchor (227 + 160 <= 390) is the first 4 % step that does
            var low = new ScreenBand(0, 330, 390, 470, 0, null);
            var shrunk = WorldSpotRule.Fit(anchor, 200, 150, look, 8, 1e4, own, null, low, 0);
            Assert.AreEqual(FitTier.Shrink, shrunk.Tier);
            Assert.AreEqual(0.8, shrunk.K, 1e-9, "one scale, 4 % steps");
            Assert.AreEqual((160.0, 120.0), (shrunk.Spot.Box.W, shrunk.Spot.Box.H), "both sides by the one scale");
            Assert.IsNull(WorldSpotRule.Fit(anchor, 200, 150, look, 8, 1e4, own, null, low, 170), "its floor (170 px) before the fit: none");
            Assert.AreEqual(0.8, WorldSpotRule.Fit(anchor, 200, 150, look, 8, 1e4, own, null, low, 160).K, 1e-9, "exactly at its floor: taken");
        }

        // The Lab's wpSpotFit on its fit scenes (the exporter's 5b): the tier, the scale, the side and the box
        [Test]
        public void TheFitLadder_TheLabsAnswers_OnItsScenes()
        {
            Assert.GreaterOrEqual(LabWorldExpected.Fits().Count, 6);
            foreach (var s in LabWorldExpected.Fits())
            {
                var hard = new[] { Box(s.Own) }.Concat(s.Hard.Select(Box)).ToList();
                var r = WorldSpotRule.Fit(new SpotPoint(s.Ax, s.Ay), s.W, s.H, new WorldSpotLook(SpotPlace.Auto, 32), 8, s.MaxPx, hard, s.Soft.Select(Box).ToList(),
                    WallScreenBandRuleTests.BandNamed(s.Band), s.Floor);
                if (s.Tier == null)
                {
                    Assert.IsNull(r, s.Name + ": nothing fits down to its floor");
                    continue;
                }
                Assert.IsNotNull(r, s.Name);
                Assert.AreEqual(s.Tier, r.Tier.ToString().ToLowerInvariant(), s.Name + " tier");
                Assert.AreEqual(s.K, r.K, 1e-9, s.Name + " k");
                Assert.AreEqual(s.Side, r.Spot.Side, s.Name + " side");
                Assert.AreEqual(s.X, r.Spot.Box.X, 1e-6, s.Name + " x");
                Assert.AreEqual(s.Y, r.Spot.Box.Y, 1e-6, s.Name + " y");
                Assert.AreEqual(s.BoxW, r.Spot.Box.W, 1e-6, s.Name + " w");
            }
        }

        // WP-68: the shrink never goes under the class's floor, whatever the floor (it stops there, then the edge guide takes over)
        [Test]
        public void TheFitLadder_NeverShrinksUnderItsFloor()
        {
            var anchor = new SpotPoint(195, 400);
            var own = new List<SpotBox> { new SpotBox(173, 378, 44, 44) };
            var look = new WorldSpotLook(SpotPlace.Auto, 32);
            var low = new ScreenBand(10, 330, 380, 470, 0, null);
            for (double floor = 0; floor <= 220; floor += 7)
            {
                var r = WorldSpotRule.Fit(anchor, 200, 150, look, 8, 1e4, own, null, low, floor);
                if (r != null) Assert.GreaterOrEqual(200 * r.K, floor - 0.5, "floor " + floor + ": shrunk to " + 200 * r.K);
            }
        }
    }
}
