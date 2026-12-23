// Handling a laid piece: the visitor's turn and size, limits, magnets.
// _world-container.md §19 R2: twist in the wall's plane, tilt like a ball (axis across the drag, through the centre), size 0.25-4x never under the touch target (read untilted: Untilted); magnets near the automatic pose; one axis per two-finger gesture; tilt coasts after release.
// Pure: WorldPiece keeps the pose, PieceGestures feeds the fingers, 1.2.8 › Handling writes the limits (WorldClassResolver.HandlingOf).
using System;
using UnityEngine;

namespace TileStories.Wall
{
    public readonly struct PiecePose
    {
        public readonly float Twist, Scale;
        public readonly Quaternion Tilt;

        public PiecePose(float twist, Quaternion tilt, float scale) => (Twist, Tilt, Scale) = (twist, tilt, scale);

        public static readonly PiecePose Auto = new(0f, Quaternion.identity, 1f);

        public float TiltDeg => Vector3.Angle(Tilt * Vector3.forward, Vector3.forward);

        public Quaternion Turn => Tilt * Quaternion.AngleAxis(Twist, Vector3.forward);

        public bool IsAuto => Mathf.Abs(Twist) < 1e-4f && TiltDeg < 1e-3f && Mathf.Abs(Scale - 1f) < 1e-5f;

        public PiecePose With(float? twist = null, Quaternion? tilt = null, float? scale = null) => new(twist ?? Twist, tilt ?? Tilt, scale ?? Scale);
    }

    public readonly struct HandlingLimits
    {
        public const double SizeMinDefault = 0.25, SizeMaxDefault = 4, DegPerCmDefault = 15, InertiaDefault = 0.3, TiltMaxDefault = 75;
        public const double MagnetCmDefault = 10, MagnetTwistDefault = 10, MagnetTiltDefault = 3, MagnetScaleDefault = 0.1, HideDefault = 2;

        public readonly double SizeMin, SizeMax, DegPerCm, InertiaS, TiltMax, MagnetCm, MagnetTwist, MagnetTilt, MagnetScale, HideS;

        public HandlingLimits(double sizeMin, double sizeMax, double degPerCm, double inertiaS, double tiltMax, double magnetCm, double magnetTwist, double magnetTilt, double magnetScale, double hideS)
        {
            (SizeMin, SizeMax, DegPerCm, InertiaS, TiltMax) = (sizeMin, Math.Max(sizeMin, sizeMax), degPerCm, inertiaS, tiltMax);
            (MagnetCm, MagnetTwist, MagnetTilt, MagnetScale, HideS) = (magnetCm, magnetTwist, magnetTilt, magnetScale, hideS);
        }

        public static HandlingLimits Default => new(SizeMinDefault, SizeMaxDefault, DegPerCmDefault, InertiaDefault, TiltMaxDefault, MagnetCmDefault, MagnetTwistDefault, MagnetTiltDefault, MagnetScaleDefault, HideDefault);
    }

    public enum HandleAxis { None, Size, Twist, Tilt }

    public static class PieceTransformRule
    {
        public const double LockSpan = 0.08, LockTwistDeg = 8, LockTiltM = 0.005;

        public static float Size(float scale0, double span0, double span, HandlingLimits l, double seenMinPtAt1 = 0, double floorPt = 0)
        {
            double min = l.SizeMin;
            if (seenMinPtAt1 > 0 && floorPt > 0) min = Math.Max(min, floorPt / seenMinPtAt1);
            double s = span0 <= 0 ? scale0 : scale0 * span / span0;
            return (float)Math.Max(min, Math.Min(Math.Max(min, l.SizeMax), s));
        }

        public static float Twist(float twist0, double deg) => (float)Wrap(twist0 + deg);

        public static Quaternion Tilt(Quaternion tilt0, Vector2 dragM, HandlingLimits l)
        {
            float cm = dragM.magnitude * 100f;
            if (cm < 1e-6f) return tilt0;
            var axis = new Vector3(dragM.y, -dragM.x, 0f).normalized;
            var t = Quaternion.AngleAxis((float)(cm * l.DegPerCm), axis) * tilt0;
            return Clamp(t, l.TiltMax);
        }

        public static Quaternion Clamp(Quaternion tilt, double maxDeg)
        {
            float deg = Vector3.Angle(tilt * Vector3.forward, Vector3.forward);
            if (double.IsInfinity(maxDeg) || deg <= maxDeg + 1e-4) return tilt;
            return Quaternion.Slerp(Quaternion.identity, tilt, (float)(maxDeg / deg));
        }

        public static HandleAxis Split(double span0, double span, double twistDeg, Vector2 dragM, bool tilt)
        {
            double size = span0 > 0 ? Math.Abs(span / span0 - 1) / LockSpan : 0, twist = Math.Abs(Wrap(twistDeg)) / LockTwistDeg, roll = tilt ? dragM.magnitude / LockTiltM : 0;
            double best = Math.Max(size, Math.Max(twist, roll));
            if (best < 1) return HandleAxis.None;
            return best == size ? HandleAxis.Size : best == twist ? HandleAxis.Twist : HandleAxis.Tilt;
        }

        public static PiecePose Magnet(PiecePose raw, HandlingLimits l) => new(
            Math.Abs(raw.Twist) <= l.MagnetTwist ? 0f : raw.Twist,
            raw.TiltDeg <= l.MagnetTilt ? Quaternion.identity : raw.Tilt,
            Math.Abs(raw.Scale - 1f) <= l.MagnetScale ? 1f : raw.Scale);

        public static int Pulls(PiecePose raw, HandlingLimits l) =>
            (Math.Abs(raw.Twist) <= l.MagnetTwist ? 1 : 0) | (raw.TiltDeg <= l.MagnetTilt ? 2 : 0) | (Math.Abs(raw.Scale - 1f) <= l.MagnetScale ? 4 : 0);

        public static bool Entered(int before, int now) => (now & ~before) != 0;

        public static bool PullsPlace(double distanceM, HandlingLimits l) => distanceM * 100 <= l.MagnetCm;

        public static bool Resnaps(PiecePose shown) => shown.IsAuto;

        public static PiecePose Untilted(PiecePose p) => new(p.Twist, Quaternion.identity, 1f);

        public static double Coast(double speed, double sinceRelease, double inertiaS, bool reduce) =>
            reduce || inertiaS <= 0 || sinceRelease >= inertiaS ? 0 : speed * (1 - sinceRelease / inertiaS);

        public static double Wrap(double deg)
        {
            deg %= 360;
            return deg > 180 ? deg - 360 : deg <= -180 ? deg + 360 : deg;
        }
    }
}
