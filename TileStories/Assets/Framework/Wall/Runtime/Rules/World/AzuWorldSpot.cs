// Where Azu stands on the wall when the guide shows something there (DC-178, DC-197; the world container's client 4, class azu). Pure.
using System;
using System.Collections.Generic;
using TileStories.Services;

namespace TileStories.Wall
{
    // Home: in his corner (looking at the thing, or idle when nothing is shown) · Beside: the free spot by the thing · Edge: leaning on the
    // screen edge the edge guide points from (the thing off the screen)
    public enum AzuWorldKind { Home, Beside, Edge }

    // His box on the screen (the screen UI's points), mirrored (the stills face right), the contract pose played, the edge he leans on
    public readonly struct AzuWorldPlace
    {
        public readonly AzuWorldKind Kind;
        public readonly SpotBox Box;
        public readonly bool FacesLeft;
        public readonly string Pose;
        public readonly EdgeSide Edge;
        // The free-side solver's side (kept while it fits, WorldSpotRule's sticky side)
        public readonly string Side;

        public AzuWorldPlace(AzuWorldKind kind, SpotBox box, bool facesLeft, string pose, EdgeSide edge = EdgeSide.None, string side = null)
        {
            Kind = kind;
            Box = box;
            FacesLeft = facesLeft;
            Pose = pose;
            Edge = edge;
            Side = side;
        }

        public bool Out => Kind != AzuWorldKind.Home;
    }

    // What the guide shows on the wall this frame (ChosenPlaceGuide's answers): the frame's box when on the band, else the edge guide's
    // side and point
    public readonly struct AzuWorldTarget
    {
        public readonly bool OnBand;
        public readonly ScreenRect Frame;
        public readonly EdgeSide Edge;
        public readonly ScreenPoint Toward;

        public AzuWorldTarget(bool onBand, ScreenRect frame, EdgeSide edge, ScreenPoint toward)
        {
            OnBand = onBand;
            Frame = frame;
            Edge = edge;
            Toward = toward;
        }
    }

    // DC-178, DC-197, DC-199, LY2-08 (the Lab's world/guide-button.js azHomeBox, mascot/walk.js azWallStand):
    //   - his size: the Azu class (15 cm on the wall at the visitor's distance, 64-96 px), the seen figure never under 56 pt (LY2-08);
    //   - home: the band's bottom left corner, 8 pt in; it rises in 8 pt steps (at most 3 touch targets) off the markers, their names
    //     and an open wall panel (the ladder: the open panel first), else stays (a tap passes through him);
    //   - nothing shown: home, idle. Premium (walks off): home, looking toward the thing;
    //   - Playful (walks on): the thing on the band -> WorldSpotRule's free spot beside it (never over the corners, the markers, their
    //     names, On tap, the screen's pieces; within the reach), pointing at it; none -> home, looking. Off the band -> leaning on the exit
    //     edge (a third past it) beside the edge guide's chevron, pointing that way.
    public static class AzuWorldSpot
    {
        public const string Idle = "idle", Look = "look", Point = "point", Walk = "walk";
        // LY2-08: the seen figure's least height (pt); the world's scale only raises it
        public const double FloorPt = 56;
        // The still pictures' box and its seen share (the mascot contract's stills, AzuPlacement.Width/Height, HeadAt..FeetAt)
        public const double Aspect = 76.0 / 88.0, SeenShare = 0.72;
        // Home: 8 pt in from the band's edge, risen in 8 pt steps up to 3 touch targets
        public const double Inset = 8, RiseStep = 8, Touch = 44, RiseMax = 3 * Touch;
        // The gap to the thing and to every obstacle (--ts-space-2)
        public const double Gap = 8;
        // The share of him past the screen edge while leaning (DC-195's), the chevron's half and the gap beside it
        public const double LeanOut = 0.3, ChevronHalf = EdgeGuideRule.ChevronPt / 2, ChevronGap = 4;

        // The seen figure's height (pt): the Azu class at d metres on a screen w pt wide, never under the floor
        public static double SeenPt(WorldClassEntry azu, double d, double screenW, double? shortSide = null) =>
            Math.Max(FloorPt, azu != null ? WorldSizeRule.Px(azu, d, screenW, WorldSizeRule.FovDeg, shortSide) : FloorPt);

        // His box's size (pt) for a seen height: the still's whole box
        public static (double W, double H) BoxOf(double seenPt)
        {
            double h = seenPt / SeenShare;
            return (h * Aspect, h);
        }

        // Home's box: the band's bottom corner (left by default), risen off the obstacles
        public static SpotBox Home(ScreenBand band, double w, double h, IReadOnlyList<SpotBox> obstacles, bool left = true)
        {
            double x = left ? band.X0 + Inset : band.X1 - Inset - w, y0 = band.Y1 - h;
            bool Under(double y)
            {
                var b = new SpotBox(x, y, w, h);
                foreach (var o in obstacles ?? Array.Empty<SpotBox>()) if (WorldSpotRule.Hit(b, o, 0)) return true;
                return false;
            }
            double at = y0;
            while (Under(at) && y0 - (at - RiseStep) <= RiseMax && at - RiseStep >= band.Y0) at -= RiseStep;
            return new SpotBox(x, Under(at) ? y0 : at, w, h);
        }

        // Where he stands this frame. target: null = nothing shown; walks: the Style's cell (DC-197); home: Home's box; obstacles: what
        // he never stands on (the frame's box is added); reachPt: how far from the thing (pt); prevSide: the side kept
        public static AzuWorldPlace Place(AzuWorldTarget? target, bool walks, ScreenBand band, SpotBox home, IReadOnlyList<SpotBox> obstacles,
            double reachPt, string prevSide = null)
        {
            if (!target.HasValue) return new AzuWorldPlace(AzuWorldKind.Home, home, false, Idle);
            var t = target.Value;
            double hx = home.X + home.W / 2;
            if (!t.OnBand)
            {
                if (!walks || t.Edge == EdgeSide.None) return new AzuWorldPlace(AzuWorldKind.Home, home, t.Toward.X < hx, Look);
                var lean = Lean(t.Edge, t.Toward, band, home.W, home.H);
                return new AzuWorldPlace(AzuWorldKind.Edge, lean, t.Edge == EdgeSide.Left, Point, t.Edge);
            }
            double cx = t.Frame.L + t.Frame.W / 2, cy = t.Frame.T + t.Frame.H / 2;
            if (!walks) return new AzuWorldPlace(AzuWorldKind.Home, home, cx < hx, Look);
            var all = new List<SpotBox>(obstacles ?? Array.Empty<SpotBox>()) { new SpotBox(t.Frame.L, t.Frame.T, t.Frame.W, t.Frame.H) };
            // - the first box past the frame's half (Solve's distance runs from the thing's centre)
            var look = new WorldSpotLook(SpotPlace.Auto, Math.Max(t.Frame.W, t.Frame.H) / 2 + Gap);
            var spot = WorldSpotRule.Solve(new SpotPoint(cx, cy), home.W, home.H, look, Gap, reachPt, all, band, prevSide);
            if (spot == null) return new AzuWorldPlace(AzuWorldKind.Home, home, cx < hx, Look);
            var b = spot.Box;
            return new AzuWorldPlace(AzuWorldKind.Beside, b, cx < b.X + b.W / 2, Point, EdgeSide.None, spot.Side);
        }

        // Leaning on an edge beside the chevron (below it on a side edge, else after it; the other way when that leaves the band)
        public static SpotBox Lean(EdgeSide edge, ScreenPoint toward, ScreenBand band, double w, double h)
        {
            double Clamp(double v, double lo, double hi) => hi < lo ? lo : Math.Max(lo, Math.Min(hi, v));
            if (edge == EdgeSide.Left || edge == EdgeSide.Right)
            {
                double x = edge == EdgeSide.Right ? band.X1 - w * (1 - LeanOut) : band.X0 - w * LeanOut;
                double y = toward.Y + ChevronHalf + ChevronGap;
                if (y + h > band.Y1) y = toward.Y - ChevronHalf - ChevronGap - h;
                return new SpotBox(x, Clamp(y, band.Y0, band.Y1 - h), w, h);
            }
            double bx = toward.X + ChevronHalf + ChevronGap;
            if (bx + w > band.X1) bx = toward.X - ChevronHalf - ChevronGap - w;
            double by = edge == EdgeSide.Top ? band.Y0 : band.Y1 - h;
            return new SpotBox(Clamp(bx, band.X0, band.X1 - w), by, w, h);
        }

        // DC-191/DC-172: how he travels: a walk (pace below) with the comet, or (Reduce Motion) he appears there
        // The Lab's azWallPace: 240 pt a --ts-duration-long (1.1 s); the bob |sin| x size x 0.05 per step of 0.35 his size
        public const double PacePtPerS = 240 / 1.1, Bob = 0.05, StepShare = 0.35;

        // One frame of the walk: from `at` toward `to` (pt) over dt seconds; the new point, arrived, the bob's lift (pt) at the phase
        public static (ScreenPoint At, bool Arrived, double Lift, double Phase) Step(ScreenPoint at, ScreenPoint to, double dt, double size, double phase)
        {
            double dx = to.X - at.X, dy = to.Y - at.Y, d = Math.Sqrt(dx * dx + dy * dy), st = Math.Min(d, PacePtPerS * Math.Max(0, dt));
            if (d <= 1) return (to, true, 0, 0);
            var n = new ScreenPoint(at.X + dx / d * st, at.Y + dy / d * st);
            double ph = phase + st / Math.Max(1, size * StepShare);
            return (n, false, Math.Abs(Math.Sin(ph * Math.PI)) * size * Bob, ph);
        }
    }
}
