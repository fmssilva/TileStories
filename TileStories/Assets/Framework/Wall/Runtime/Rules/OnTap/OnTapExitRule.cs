// On tap's exit: recede toward the marker, scale and when to skip
using System;

namespace TileStories.Wall
{
    // The float's exit (the Lab's on-tap.js tapClose, tapExit; on-tap-compose.css tcpOut, round L3c): closed by the visitor (a tap on the
    // wall), the piece recedes toward its marker by Share of its offset, scales to Scale and fades, in the motion's "exit" duration (170 ms,
    // ease-in, no stagger). At once for a button's own action (its own motion follows), Reduce Motion, a zero duration, or no float (a
    // docked card, the sheet). A fixed behaviour, not a part.
    public static class OnTapExitRule
    {
        public const double Share = 0.3;
        public const double Scale = 0.7;
        public const string MotionKind = "exit";

        public static bool AtOnce(bool buttonAction, bool reduceMotion, bool hasFloat, double durationMs = 170) =>
            buttonAction || reduceMotion || durationMs <= 0 || !hasFloat;

        // Where the piece ends, from its centre: Share of the way to the marker (--fx, --fy: the marker's offset from the piece's centre)
        public static SpotPoint Toward(SpotPoint markerOffset) => new SpotPoint(markerOffset.X * Share, markerOffset.Y * Share);
    }
}
