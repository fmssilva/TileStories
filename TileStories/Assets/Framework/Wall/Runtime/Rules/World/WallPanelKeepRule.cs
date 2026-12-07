using System;
using TileStories.Services;

namespace TileStories.Wall
{
    // The wall panel's kept spot: solved once, then held as an offset from its anchor and slid back into the band as the phone moves.
    // The wall panel's kept spot (the Lab's on-tap.js tapSpotKeep, wall-panel.js wpFit / wpClampBand, round L3b; WP-47 one
    // fit to the band): solved once per size and zoom (WorldSpotRule), then kept as an offset from the anchor as the phone turns or pans;
    // the pose pushing it out of the band slides it back in (Fit), and a free spot on its own side within KeepNearPx of the clamped one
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
