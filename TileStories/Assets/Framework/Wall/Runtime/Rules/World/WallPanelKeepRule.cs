using System;
using TileStories.Services;

namespace TileStories.Wall
{
    // The wall panel's kept spot: solved once, then held as an offset from its anchor and slid back into the band as the phone moves.
    // The wall panel's kept spot (the Lab's on-tap.js tapSpotKeep, tapClampFlat, wall-panel.js wpFit / wpClampBand, round L3b; WP-47 one
    // fit to the band): solved once per size and zoom (WorldSpotRule), then kept as an offset from the anchor as the phone turns or pans;
    // the pose pushing it out of the band slides it back in (Clamp), and a free spot on its own side within KeepNearPx of the clamped one
    // is taken instead (no jump); the move eases over the motion's slow duration. Every wall panel (On tap, the card on the wall) keeps
    // its spot this way.
    public static class WallPanelKeepRule
    {
        // How far a free spot on the kept side may be from the clamped one (flat px) and still be taken (TAP_NEAR_MAX): farther, the clamp holds
        public const double KeepNearPx = 8;

        // The first spot keeps this far (pt) inside the band, room for the phone to turn before the clamp moves it (TAP_TURN_ROOM)
        public const double TurnRoomPt = 12;

        // The move that brings a seen box inside the band (the Lab's wpFit): a box wider or taller than the band is centred on it
        public static (double dx, double dy) Fit(SpotBox sb, ScreenBand band)
        {
            double dx = 0, dy = 0;
            if (sb.W > band.X1 - band.X0) dx = (band.X0 + band.X1) / 2 - (sb.X + sb.W / 2);
            else if (sb.X < band.X0) dx = band.X0 - sb.X;
            else if (sb.X + sb.W > band.X1) dx = band.X1 - sb.X - sb.W;
            if (sb.H > band.Y1 - band.Y0) dy = (band.Y0 + band.Y1) / 2 - (sb.Y + sb.H / 2);
            else if (sb.Y < band.Y0) dy = band.Y0 - sb.Y;
            else if (sb.Y + sb.H > band.Y1) dy = band.Y1 - sb.Y - sb.H;
            return (dx, dy);
        }

        // A flat-frame box kept inside the band as the phone holds it (tapClampFlat). From the front (flat) the band itself; turned, its
        // seen box (seen: its corners through the pose; null when a corner is behind the phone) is moved into the band and the move taken
        // back onto the wall's plane (project / unproject the flat frame's point), up to 6 times. Wall false: the pose leaves no room on the
        // wall's plane, the panel then faces the phone
        public static PanelClamp Clamp(SpotBox b, ScreenBand band, bool flat, Func<SpotBox, SpotBox?> seen = null, Func<SpotPoint, SpotPoint> project = null,
            Func<SpotPoint, SpotPoint> unproject = null)
        {
            if (flat || seen == null || project == null || unproject == null)
            {
                double x = Math.Max(band.X0, Math.Min(band.X1 - b.W, b.X)), y = Math.Max(band.Y0, Math.Min(band.Y1 - b.H, b.Y));
                return new PanelClamp(new SpotBox(x, y, b.W, b.H), true, Math.Abs(x - b.X) + Math.Abs(y - b.Y) > 0.5);
            }
            var cur = b;
            bool moved = false;
            for (int it = 0; it < 6; it++)
            {
                var sb = seen(cur);
                if (sb == null) return new PanelClamp(cur, false, true);
                var mv = Fit(sb.Value, band);
                if (Math.Abs(mv.dx) < 0.5 && Math.Abs(mv.dy) < 0.5) return new PanelClamp(cur, true, moved);
                var c = project(new SpotPoint(cur.X + cur.W / 2, cur.Y + cur.H / 2));
                var u = unproject(new SpotPoint(c.X + mv.dx, c.Y + mv.dy));
                moved = true;
                cur = new SpotBox(u.X - cur.W / 2, u.Y - cur.H / 2, cur.W, cur.H);
            }
            var last = seen(cur);
            bool wall = false;
            if (last != null)
            {
                var f = Fit(last.Value, band);
                wall = Math.Abs(f.dx) < 2 && Math.Abs(f.dy) < 2;
            }
            return new PanelClamp(cur, wall, true);
        }

        // Facing the phone: the panel's middle where the wall's spot is seen, kept inside the band; its line from the anchor on the screen
        // to the box's nearest point
        public static (SpotBox box, SpotPoint end) Facing(SpotBox spot, ScreenPoint seenMiddle, ScreenBand band, SpotPoint anchorOnScreen)
        {
            double x = Math.Max(band.X0, Math.Min(band.X1 - spot.W, seenMiddle.X - spot.W / 2));
            double y = Math.Max(band.Y0, Math.Min(band.Y1 - spot.H, seenMiddle.Y - spot.H / 2));
            var b = new SpotBox(x, y, spot.W, spot.H);
            return (b, WorldSpotRule.Near(b, anchorOnScreen));
        }

        // The content growing or shrinking never moves its body: the kept offset follows the panel's anchor (the body's corner inside it)
        public static SpotPoint KeptOffset(SpotPoint offset, SpotPoint oldAnchor, SpotPoint newAnchor) =>
            new SpotPoint(offset.X + oldAnchor.X - newAnchor.X, offset.Y + oldAnchor.Y - newAnchor.Y);

        // The solved spot on the kept side is taken when it lies within KeepNearPx of the clamped box, else the clamp holds (no jump)
        public static bool TakeSolved(SpotBox clamped, SpotBox solved) =>
            Math.Sqrt((solved.X - clamped.X) * (solved.X - clamped.X) + (solved.Y - clamped.Y) * (solved.Y - clamped.Y)) < KeepNearPx;

        // The shown offset easing from one offset to the next (an ease-out cubic over the motion's slow duration; Reduce Motion: at once)
        public static SpotPoint SlideAt(SpotPoint from, SpotPoint to, double elapsedMs, double durationMs)
        {
            if (durationMs <= 0) return to;
            double k = Math.Min(1, Math.Max(0, elapsedMs / durationMs)), e = 1 - Math.Pow(1 - k, 3);
            return new SpotPoint(from.X + (to.X - from.X) * e, from.Y + (to.Y - from.Y) * e);
        }
    }
}
