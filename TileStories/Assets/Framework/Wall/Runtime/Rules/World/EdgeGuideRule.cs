// Guiding to the place: the one mechanism for a place off the screen
using System;
using TileStories.Services;

namespace TileStories.Wall
{
    // Where a guided place stands against the screen this frame
    public enum EdgeStage { InView, Edge, Squeeze, Burst, Rest }

    // One frame of the guide: the stage, how far into it (0..1), the place's distance off the screen on the wall (m), and the edge the line
    // leaves by with its point there (the screen UI's points)
    public sealed class EdgeGuide
    {
        public EdgeStage Stage;
        public double T;
        public double OffM;
        public EdgeSide Side;
        public double X, Y;
    }

    // Guiding to the place (D3, AT-24/27/34..43, WP-68's last step; the plan WC's EdgeGuideRule; the OT5 board's injects, the Lab's
    // look-away.js states). One mechanism for every client: the open panel, the tour's balloon, a pointer to a place off the screen.
    //   - In view: the place on the screen;
    //   - Edge: off the screen, less than Squeezed from (2 m on the wall from its anchor): the panel slides to the edge the line leaves by,
    //     a soft chevron blinking there (AT-27);
    //   - Squeeze: from 2 m to Bursts at (4 m): the panel pressed against that edge, squeezed with the distance (AT-34), the chevron and the
    //     edge glow lit where the line leaves (AT-42; never at the panel's middle): the glow fixed on glass (Premium), blinking with the
    //     chevron without (Playful, AT-39);
    //   - Burst: 4 m or more, or the look gone (LookAwayRule: Away, Lost): the small panel at that edge, photo and name, a gold ring, the
    //     26 pt chevron blinking (~1.2 s fade) in both looks, the edge glow lit and fixed (AT-41);
    //   - Rest: the phone lowered (LookAwayRule: Lowered): nothing guides.
    // The edge: the first crossing of the line from the screen's middle to the place with the screen's rectangle; four edges (phone down:
    // the top edge, the chevron pointing up). Pure; distances on the wall from the anchor's pt off the screen and the wall's pt per cm there.
    public static class EdgeGuideRule
    {
        // The panel's share across the edge at the full squeeze (4 m), the chevron's size (pt) and the blink's period (s)
        public const double SqueezeMin = 0.7;
        public const double ChevronPt = 26;
        public const double BlinkS = 1.2;
        // The blink's lowest light (a soft fade, never off) and the Edge stage's chevron (soft: half the light)
        public const double BlinkLow = 0.25;
        public const double EdgeChevron = 0.5;

        // How far a screen point is off the screen's rectangle (pt; 0 on it)
        public static double OffPt(ScreenPoint p, double w, double h)
        {
            double dx = p.X < 0 ? -p.X : p.X > w ? p.X - w : 0, dy = p.Y < 0 ? -p.Y : p.Y > h ? p.Y - h : 0;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        // The same on the wall (m), the wall's points per cm there
        public static double OffM(ScreenPoint p, double w, double h, double ptPerCm) => ptPerCm > 0 ? OffPt(p, w, h) / ptPerCm / 100.0 : 0;

        // The stage at `offM` metres off the screen between Squeezed from and Bursts at (WorldClassResolver.GuideOf), the look's state
        // (null: no look rule runs) and how far into it
        public static (EdgeStage Stage, double T) StageOf(double offM, double squeezeM, double burstM, LookState? look = null)
        {
            if (look == LookState.Lowered) return (EdgeStage.Rest, 0);
            if (offM <= 0) return (EdgeStage.InView, 0);
            if (look == LookState.Away || look == LookState.Lost) return (EdgeStage.Burst, 1);
            if (offM < squeezeM) return (EdgeStage.Edge, squeezeM > 0 ? offM / squeezeM : 1);
            if (offM < burstM) return (EdgeStage.Squeeze, (offM - squeezeM) / Math.Max(1e-9, burstM - squeezeM));
            return (EdgeStage.Burst, 1);
        }

        // Where the line from `from` (on the screen) to `to` first leaves the screen's rectangle (w x h): the side and the point; None
        // when `to` is on the screen
        public static (EdgeSide Side, double X, double Y) Exit(ScreenPoint from, ScreenPoint to, double w, double h)
        {
            if (to.X >= 0 && to.X <= w && to.Y >= 0 && to.Y <= h) return (EdgeSide.None, to.X, to.Y);
            double dx = to.X - from.X, dy = to.Y - from.Y, t = double.MaxValue;
            var side = EdgeSide.None;
            void Try(double tt, EdgeSide s) { if (tt >= 0 && tt < t) { t = tt; side = s; } }
            if (dx < 0) Try((0 - from.X) / dx, EdgeSide.Left);
            if (dx > 0) Try((w - from.X) / dx, EdgeSide.Right);
            if (dy < 0) Try((0 - from.Y) / dy, EdgeSide.Top);
            if (dy > 0) Try((h - from.Y) / dy, EdgeSide.Bottom);
            if (side == EdgeSide.None) return (EdgeSide.None, to.X, to.Y);
            return (side, Math.Max(0, Math.Min(w, from.X + dx * t)), Math.Max(0, Math.Min(h, from.Y + dy * t)));
        }

        // One frame: the place seen at `place` on a w x h screen, the wall's pt per cm there, the levels' pair (m), the look's state
        public static EdgeGuide Of(ScreenPoint place, double w, double h, double ptPerCm, (double SqueezeM, double BurstM) guide, LookState? look = null)
        {
            double off = OffM(place, w, h, ptPerCm);
            var (stage, t) = StageOf(off, guide.SqueezeM, guide.BurstM, look);
            var (side, x, y) = stage == EdgeStage.InView || stage == EdgeStage.Rest ? (EdgeSide.None, place.X, place.Y)
                : Exit(new ScreenPoint(w / 2, h / 2), place, w, h);
            return new EdgeGuide { Stage = stage, T = t, OffM = off, Side = side, X = x, Y = y };
        }

        // The guiding rectangle's height with the card at Half (DC-87: «the screen» = the camera's area above the card): the sheet's top
        // (pt from the screen's top), never past the screen; no card (NaN, 0 or below) = the whole screen
        public static double ScreenAboveCard(double screenH, double cardTop) =>
            double.IsNaN(cardTop) || cardTop <= 0 ? screenH : Math.Min(screenH, cardTop);

        // The chosen place at Half (DC-80, DC-87, DC-88): always guided, whatever its distance. In view: InView; off the w x h camera
        // area (a marker under the card is off, by the bottom edge) the squeeze's lights at once (the chevron blinking, the edge's glow:
        // fixed on glass, blinking without), never the squeeze itself nor the small panel (no panel to press: T = 0, Squash 1). Behind
        // the camera: the point mirrored through the middle, pushed off, so the chevron points the way to turn
        public static EdgeGuide Always(ScreenPoint place, double w, double h)
        {
            var p = place;
            if (p.Behind)
            {
                double mx = w - p.X - w / 2, my = h - p.Y - h / 2, far = Math.Max(1e-6, Math.Max(Math.Abs(mx) / (w / 2), Math.Abs(my) / (h / 2)));
                double k = Math.Max(1.0, 2.0 / far);
                // - right behind: turn round, the bottom edge
                p = far < 1e-3 ? new ScreenPoint(w / 2, 2 * h) : new ScreenPoint(w / 2 + mx * k, h / 2 + my * k);
            }
            bool inView = p.X >= 0 && p.X <= w && p.Y >= 0 && p.Y <= h;
            if (inView) return new EdgeGuide { Stage = EdgeStage.InView, Side = EdgeSide.None, X = p.X, Y = p.Y };
            var (side, x, y) = Exit(new ScreenPoint(w / 2, h / 2), p, w, h);
            return new EdgeGuide { Stage = EdgeStage.Squeeze, T = 0, OffM = 0, Side = side, X = x, Y = y };
        }

        // The panel's share across the edge it is pressed against (1 until the squeeze, SqueezeMin at Bursts at)
        public static double Squash(EdgeGuide g) => g == null || g.Stage != EdgeStage.Squeeze ? 1 : 1 - (1 - SqueezeMin) * Math.Max(0, Math.Min(1, g.T));

        // The blink's light at `timeS` (a soft fade, BlinkLow..1, one period BlinkS; lit at 0)
        public static double Blink(double timeS) => BlinkLow + (1 - BlinkLow) * (0.5 + 0.5 * Math.Cos(2 * Math.PI * timeS / BlinkS));

        // The chevron's light: soft and blinking at the Edge, blinking from the squeeze on; none in view or at rest
        public static double ChevronAlpha(EdgeStage stage, double timeS) =>
            stage == EdgeStage.Edge ? EdgeChevron * Blink(timeS) : stage == EdgeStage.Squeeze || stage == EdgeStage.Burst ? Blink(timeS) : 0;

        // The chevron plate's steady light (the blink's top: only the gold blinks over it)
        public static double PlateAlpha(EdgeStage stage) =>
            stage == EdgeStage.Edge ? EdgeChevron : stage == EdgeStage.Squeeze || stage == EdgeStage.Burst ? 1 : 0;

        // The edge glow's light (a share of the look's EdgePeak/EdgeMid, GlowRule): from the squeeze, fixed on glass, blinking with the
        // chevron without; at the burst fixed in both
        public static double GlowAlpha(EdgeStage stage, bool glass, double timeS) =>
            stage == EdgeStage.Burst ? 1 : stage == EdgeStage.Squeeze ? (glass ? 1 : Blink(timeS)) : 0;

        // The chevron's direction (degrees, 0 = pointing right, clockwise on the screen: 90 down)
        public static double ChevronDeg(EdgeSide side) => side == EdgeSide.Left ? 180 : side == EdgeSide.Top ? 270 : side == EdgeSide.Bottom ? 90 : 0;
    }
}
