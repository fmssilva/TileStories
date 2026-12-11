using System.Collections.Generic;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Guide;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // Azu on the wall (DC-178, DC-197, LY2-08; U-DC21): where he stands (home, beside the thing, leaning on the edge), his size from the
    // Azu class, the walk's step, the Style's cell. A 390 x 844 phone: the band under the top row and above the bar.
    [Category("Wall")]
    public class AzuWorldSpotTests
    {
        private static readonly ScreenBand Band = new ScreenBand(16, 112, 374, 744, 80, null);
        private const double W = 60, H = 88, Reach = 190;

        private static SpotBox Home(IReadOnlyList<SpotBox> obstacles = null) => AzuWorldSpot.Home(Band, W, H, obstacles);

        private static AzuWorldTarget On(double x, double y, double size = 44) => new AzuWorldTarget(true, new ScreenRect(x - size / 2, y - size / 2, size, size), EdgeSide.None, default);

        private static bool Hit(SpotBox a, ScreenRect r) => WorldSpotRule.Hit(a, new SpotBox(r.L, r.T, r.W, r.H), 0);

        [Test]
        public void Home_IsTheBandsBottomLeftCorner_8In_RisenOffAMarker_InSteps_AtMost3TouchTargets()
        {
            var home = Home();
            Assert.AreEqual(Band.X0 + 8, home.X, 1e-9);
            Assert.AreEqual(Band.Y1 - H, home.Y, 1e-9, "standing on the band's foot");
            var marker = new SpotBox(20, Band.Y1 - 40, 44, 44);
            var risen = Home(new[] { marker });
            Assert.IsFalse(WorldSpotRule.Hit(risen, marker, 0), "off the marker");
            Assert.AreEqual(0, (home.Y - risen.Y) % 8, 1e-9, "8 pt steps");
            Assert.LessOrEqual(home.Y - risen.Y, AzuWorldSpot.RiseMax);
            // - a piece too tall to rise off: he stays (a tap passes through him)
            var tall = new SpotBox(0, Band.Y1 - 400, 100, 400);
            Assert.AreEqual(home.Y, Home(new[] { tall }).Y, 1e-9, "stays at home's height");
        }

        [Test]
        public void NothingShown_Home_Idle_Premium_HomeLookingTowardTheThing()
        {
            var home = Home();
            var none = AzuWorldSpot.Place(null, true, Band, home, null, Reach);
            Assert.AreEqual((AzuWorldKind.Home, AzuWorldSpot.Idle), (none.Kind, none.Pose));
            Assert.IsFalse(none.Out);
            var premium = AzuWorldSpot.Place(On(250, 300), false, Band, home, null, Reach);
            Assert.AreEqual((AzuWorldKind.Home, AzuWorldSpot.Look), (premium.Kind, premium.Pose), "DC-197: Premium stays home and looks");
            Assert.AreEqual(home.X, premium.Box.X);
            Assert.IsFalse(premium.FacesLeft, "the thing at his right: the still as drawn");
            var left = AzuWorldSpot.Place(On(250, 300), false, new ScreenBand(16, 112, 374, 744, 80, null), AzuWorldSpot.Home(Band, W, H, null, left: false), null, Reach);
            Assert.IsTrue(left.FacesLeft, "home at the right, the thing at his left: mirrored");
            var off = AzuWorldSpot.Place(new AzuWorldTarget(false, default, EdgeSide.Right, new ScreenPoint(374, 300)), false, Band, home, null, Reach);
            Assert.AreEqual(AzuWorldKind.Home, off.Kind, "Premium off the screen: home, looking that way (the edge guide guides)");
        }

        [Test]
        public void Playful_TheFreeSpotBesideTheThing_OffTheModelLabelsOnTapAndThePanel_Pointing()
        {
            var frame = new ScreenRect(170, 280, 50, 50);
            var target = new AzuWorldTarget(true, frame, EdgeSide.None, default);
            var marker = new SpotBox(180, 340, 44, 44);
            var label = new SpotBox(150, 386, 110, 24);
            var onTap = new SpotBox(228, 250, 140, 120);
            var obstacles = new List<SpotBox> { marker, label, onTap };
            var p = AzuWorldSpot.Place(target, true, Band, Home(obstacles), obstacles, Reach);
            Assert.AreEqual(AzuWorldKind.Beside, p.Kind);
            Assert.AreEqual(AzuWorldSpot.Point, p.Pose);
            Assert.IsTrue(p.Out);
            Assert.IsFalse(Hit(p.Box, frame), "never over the corners");
            foreach (var o in obstacles) Assert.IsFalse(WorldSpotRule.Hit(p.Box, o, 0), "clear of " + o);
            Assert.IsTrue(p.Box.X >= Band.X0 && p.Box.X + p.Box.W <= Band.X1 && p.Box.Y >= Band.Y0 && p.Box.Y + p.Box.H <= Band.Y1, "inside the band");
            double cx = frame.L + frame.W / 2;
            Assert.AreEqual(cx < p.Box.X + p.Box.W / 2, p.FacesLeft, "facing the thing");
            var near = WorldSpotRule.Near(p.Box, new SpotPoint(cx, frame.T + frame.H / 2));
            Assert.LessOrEqual(System.Math.Sqrt((near.X - cx) * (near.X - cx) + (near.Y - frame.T - 25) * (near.Y - frame.T - 25)), Reach, "within reach");
            // - the side kept while it fits (WorldSpotRule's sticky side)
            var again = AzuWorldSpot.Place(target, true, Band, Home(obstacles), obstacles, Reach, p.Side);
            Assert.AreEqual(p.Side, again.Side);
        }

        [Test]
        public void Playful_NoFreeSpotWithinReach_HomeLooking_ThereIsNoSecondSearch()
        {
            var frame = new ScreenRect(170, 280, 50, 50);
            var wall = new List<SpotBox> { new SpotBox(Band.X0, Band.Y0, Band.Width, 500) };
            var p = AzuWorldSpot.Place(new AzuWorldTarget(true, frame, EdgeSide.None, default), true, Band, Home(), wall, Reach);
            Assert.AreEqual((AzuWorldKind.Home, AzuWorldSpot.Look), (p.Kind, p.Pose), "everything taken: home, looking");
            var tight = AzuWorldSpot.Place(new AzuWorldTarget(true, frame, EdgeSide.None, default), true, Band, Home(), null, 5);
            Assert.AreEqual(AzuWorldKind.Home, tight.Kind, "beyond the reach: home");
            // - one solver: the spot is WorldSpotRule's own answer
            var free = AzuWorldSpot.Place(new AzuWorldTarget(true, frame, EdgeSide.None, default), true, Band, Home(), null, Reach);
            var solver = WorldSpotRule.Solve(new SpotPoint(195, 305), W, H, new WorldSpotLook(SpotPlace.Auto, 25 + AzuWorldSpot.Gap), AzuWorldSpot.Gap, Reach,
                new[] { new SpotBox(170, 280, 50, 50) }, Band);
            Assert.AreEqual(solver.Box.ToString(), free.Box.ToString());
        }

        [Test]
        public void Playful_OffTheScreen_LeansOnTheExitEdge_BesideTheChevron_PointingThatWay()
        {
            var home = Home();
            foreach (var (edge, toward) in new[] { (EdgeSide.Right, new ScreenPoint(374, 300)), (EdgeSide.Left, new ScreenPoint(16, 300)),
                         (EdgeSide.Top, new ScreenPoint(200, 112)), (EdgeSide.Bottom, new ScreenPoint(200, 744)) })
            {
                var p = AzuWorldSpot.Place(new AzuWorldTarget(false, default, edge, toward), true, Band, home, null, Reach);
                Assert.AreEqual((AzuWorldKind.Edge, edge, AzuWorldSpot.Point), (p.Kind, p.Edge, p.Pose), edge.ToString());
                var chevron = new SpotBox(toward.X - 13, toward.Y - 13, 26, 26);
                Assert.IsFalse(WorldSpotRule.Hit(p.Box, chevron, 0), edge + ": beside the chevron, never over it");
                if (edge == EdgeSide.Right) Assert.AreEqual(Band.X1 - W * 0.7, p.Box.X, 1e-9, "a third past the edge");
                if (edge == EdgeSide.Left) Assert.AreEqual(Band.X0 - W * 0.3, p.Box.X, 1e-9);
                Assert.AreEqual(edge == EdgeSide.Left, p.FacesLeft, edge + ": facing the way out");
            }
            // - at the band's foot the chevron's other side
            var low = AzuWorldSpot.Lean(EdgeSide.Right, new ScreenPoint(374, 730), Band, W, H);
            Assert.LessOrEqual(low.Y + low.H, Band.Y1, "inside the band");
        }

        [Test]
        public void TheSize_TheAzuClass_64To96_TheSeenFigureNeverUnder56_ItsOwnCellWins()
        {
            var azu = WorldClasses.Of(WorldClasses.Azu);
            Assert.AreEqual(64, AzuWorldSpot.SeenPt(azu, 1, 390), 1e-9, "1 m: the class's least");
            Assert.AreEqual(64, AzuWorldSpot.SeenPt(azu, 3, 390), 1e-9, "3 m: the class's least");
            Assert.AreEqual(96, AzuWorldSpot.SeenPt(azu, 0.2, 390), 1e-9, "close: the class's most");
            var cell = new AzuWorldCell { size_min = 30, size_max = 40 };
            var small = WorldClassResolver.Of(WorldClasses.Azu, cell);
            Assert.AreEqual(AzuWorldSpot.FloorPt, AzuWorldSpot.SeenPt(small, 3, 390), 1e-9, "LY2-08: never under 56 pt seen");
            var (w, h) = AzuWorldSpot.BoxOf(64);
            Assert.AreEqual(64 / AzuWorldSpot.SeenShare, h, 1e-9);
            Assert.AreEqual(h * AzuPlacement.Width / AzuPlacement.Height, w, 1e-6, "the stills' box (the mascot contract's, AzuPlacement)");
            Assert.AreEqual(AzuPlacement.FeetAt - AzuPlacement.HeadAt, AzuWorldSpot.SeenShare, 1e-6, "the seen share of the still");
        }

        [Test]
        public void TheWalk_TheLabsPace_ItsBob_ArrivesWithinAPoint()
        {
            var (at, arrived, lift, _) = AzuWorldSpot.Step(new ScreenPoint(0, 0), new ScreenPoint(1000, 0), 1.1, 64, 0);
            Assert.IsFalse(arrived);
            Assert.AreEqual(240, at.X, 1e-6, "240 pt a 1.1 s (the Lab's azWallPace)");
            Assert.LessOrEqual(lift, 64 * AzuWorldSpot.Bob + 1e-9, "the bob at most 5 % of his size");
            var (end, done, l, _) = AzuWorldSpot.Step(new ScreenPoint(999.5, 0), new ScreenPoint(1000, 0), 0.016, 64, 3);
            Assert.IsTrue(done);
            Assert.AreEqual((1000.0, 0.0), (end.X, l));
            // - home and the wall are one plane: the presence never jumps between them (he walks)
            Assert.AreEqual(MascotJump.None, MascotPresence.Moves(MascotPlace.Home, MascotPlace.Wall, true, MotionLevel.Follow));
            Assert.AreEqual(MascotJump.None, MascotPresence.Moves(MascotPlace.Wall, MascotPlace.Home, true, MotionLevel.Follow));
            Assert.AreEqual(MascotJump.Arc, MascotPresence.Moves(MascotPlace.Wall, MascotPlace.Panel, true, MotionLevel.Follow), "to the panel: the jump");
        }

        [Test]
        public void TheStylesCell_PlayfulWalks_PremiumLooks_AnEmptyCellTheDefault()
        {
            Assert.IsTrue(AzuPlacement.OnWall(new AzuWorldCell().walks, "playful"));
            Assert.IsFalse(AzuPlacement.OnWall(new AzuWorldCell().walks, "premium"));
            Assert.IsFalse(AzuPlacement.OnWall(new List<ScopeCell>(), "premium"));
            Assert.IsTrue(AzuPlacement.OnWall(null, "playful"), "no cells: the default's");
            Assert.IsTrue(AzuPlacement.OnWall(new List<ScopeCell> { new ScopeCell("theme:premium", "walk") }, "premium"), "a wall may let Premium walk");
            Assert.IsTrue(AzuPlacement.OnWall(new List<ScopeCell> { new ScopeCell("theme:premium", "bogus") }, "playful"), "unknown: the default's");
        }
    }
}
