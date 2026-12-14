using System;

namespace TileStories.Services
{
    // A tap versus a drag or a long press, pure (MD-415).
    // Read by the card's tap outside and the 3D and 360 stages.
    public static class TapRule
    {
        // Movement allowed for a tap, as a share of the screen height (about a fingertip's wobble)
        public const double MaxMoveScreenRatio = 0.02;

        // Longest press that still counts as a tap
        public const double MaxTapSeconds = 0.35;

        // A press that moved `distance` px over `seconds` on a screen `screenHeight` px tall
        public static bool IsTap(double distance, double seconds, double screenHeight) =>
            seconds <= MaxTapSeconds && distance <= MaxMoveScreenRatio * Math.Max(1.0, screenHeight);
    }
}
