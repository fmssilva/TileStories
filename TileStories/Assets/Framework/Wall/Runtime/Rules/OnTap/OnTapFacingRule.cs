// On tap's hinge: how the float faces the phone
using System;

namespace TileStories.Wall
{
    // The composed float facing the wall as the phone turns (the Lab's src/world/on-tap.js tapDepth, round L2b; R3 §2.2; Editor 1.3.5
    // Compose › Facing, its passive row "the hinge"): a float on the wall stays on the wall's plane; past the hinge angle it turns on its
    // near edge toward the phone by the angle past it (hinge = sign(yaw) x (|yaw| - 30)), so it is never seen at more than 30 degrees. The
    // pivot is the right edge when the yaw is positive (the Lab's ox = the float's width), else the left. While hinged it does not lean
    // (LeanToCameraRule's lean is 0). A lectern leans 9 degrees toward the phone about its foot. Facing the phone: no hinge.
    // The host still measures: a hinged, lifted or leaning float that leaves the screen's band lies flat (depth and tilt off), then
    // unhinged (the Lab's fits()).
    public static class OnTapFacingRule
    {
        public const double LecternTiltDeg = 9;

        public static TapFacing Of(double yawDeg, string facing, string body, double hingeDeg = OnTapDecl.HingeDeg)
        {
            double a = Math.Abs(yawDeg);
            double hinge = facing == "wall" && a > hingeDeg ? (a - hingeDeg) * (yawDeg > 0 ? 1 : -1) : 0;
            return new TapFacing(hinge, yawDeg > 0, a - Math.Abs(hinge), body == "lectern" ? LecternTiltDeg : 0);
        }

        // The lean toward the phone (LeanToCameraRule's, clamped to its max) while not hinged; 0 while hinged
        public static double Lean(double lean, TapFacing facing) => facing.HingeDeg != 0 ? 0 : lean;
    }
}
