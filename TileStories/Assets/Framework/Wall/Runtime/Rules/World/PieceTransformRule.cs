// Handling a laid piece: turn, size, depth, the move arrows, limits, magnets.
// §19 R2: twist in the wall's plane, tilt like a ball by the fingers' travel (Roll: degrees per finger cm at any distance, U-WC2-8QA), size 0.25-4x never under the touch target (Untilted); magnets near the automatic pose; one axis per two-finger gesture, locked on the fingers (Split); tilt coasts; a re-snap after the first needs every magnet, the place's too (Resnaps). §19 R3: an arrow moves one axis (Along: the finger's ray on the axis; z along its screen line, the mockup's diagonal when seen head-on), depth -0.5..2 m never nearer the camera than near_m, the face cut at the wall plane (Clip: front, ghost), the back seen from between, the shadow grows with depth (ShadowGrowPerM, --ts-cmp-piece-shadow-grow). A 3D model turns free and never goes behind the wall (ForModel, U-MD-3D-WORLD).
// Pure: WorldPiece keeps the pose, PieceGestures feeds the fingers, 1.2.8 › Handling writes the limits (WorldClassResolver.HandlingOf).
using System;
using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Wall
{
    public readonly struct PiecePose
    {
        public readonly float Twist, Scale, Depth;
        public readonly Quaternion Tilt;

        public PiecePose(float twist, Quaternion tilt, float scale, float depth = 0f) => (Twist, Tilt, Scale, Depth) = (twist, tilt, scale, depth);

        public static readonly PiecePose Auto = new(0f, Quaternion.identity, 1f);

        public float TiltDeg => Vector3.Angle(Tilt * Vector3.forward, Vector3.forward);

        public Quaternion Turn => Tilt * Quaternion.AngleAxis(Twist, Vector3.forward);

        public bool IsAuto => Mathf.Abs(Twist) < 1e-4f && TiltDeg < 1e-3f && Mathf.Abs(Scale - 1f) < 1e-5f && Mathf.Abs(Depth) < 1e-5f;

        public PiecePose With(float? twist = null, Quaternion? tilt = null, float? scale = null, float? depth = null) => new(twist ?? Twist, tilt ?? Tilt, scale ?? Scale, depth ?? Depth);
    }

    public readonly struct HandlingLimits
    {
        public const double SizeMinDefault = 0.25, SizeMaxDefault = 4, DegPerCmDefault = 15, InertiaDefault = 0.3, TiltMaxDefault = 75;
        public const double MagnetCmDefault = 10, MagnetTwistDefault = 10, MagnetTiltDefault = 3, MagnetScaleDefault = 0.1, HideDefault = 2;
        public const double DepthMinDefault = -0.5, DepthMaxDefault = 2, NearDefault = 0.3, GizmoHideDefault = 6;

        public readonly double SizeMin, SizeMax, DegPerCm, InertiaS, TiltMax, MagnetCm, MagnetTwist, MagnetTilt, MagnetScale, HideS;
        public readonly double DepthMin, DepthMax, NearM, GizmoHideS;

        public HandlingLimits(double sizeMin, double sizeMax, double degPerCm, double inertiaS, double tiltMax, double magnetCm, double magnetTwist, double magnetTilt, double magnetScale, double hideS,
            double depthMin = DepthMinDefault, double depthMax = DepthMaxDefault, double nearM = NearDefault, double gizmoHideS = GizmoHideDefault)
        {
            (SizeMin, SizeMax, DegPerCm, InertiaS, TiltMax) = (sizeMin, Math.Max(sizeMin, sizeMax), degPerCm, inertiaS, tiltMax);
            (MagnetCm, MagnetTwist, MagnetTilt, MagnetScale, HideS) = (magnetCm, magnetTwist, magnetTilt, magnetScale, hideS);
            (DepthMin, DepthMax, NearM, GizmoHideS) = (Math.Min(0, depthMin), Math.Max(0, depthMax), Math.Max(0, nearM), gizmoHideS);
        }

        public HandlingLimits ForModel => new(SizeMin, SizeMax, DegPerCm, InertiaS, double.PositiveInfinity, MagnetCm, MagnetTwist, MagnetTilt, MagnetScale, HideS, 0, DepthMax, NearM, GizmoHideS);

        public static HandlingLimits Default => new(SizeMinDefault, SizeMaxDefault, DegPerCmDefault, InertiaDefault, TiltMaxDefault, MagnetCmDefault, MagnetTwistDefault, MagnetTiltDefault, MagnetScaleDefault, HideDefault);
    }

    public enum HandleAxis { None, Size, Twist, Tilt }

    public enum GizmoAxis { None, X, Y, Z }

    public static class PieceTransformRule
    {
        public const double LockSpan = 0.08, LockTwistDeg = 8, LockTiltPt = 12;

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

        public static Vector2 Roll(Vector2 fingerPt, float ptPerCm) => ptPerCm <= 0f ? Vector2.zero : new Vector2(fingerPt.x, -fingerPt.y) / (ptPerCm * 100f);

        public static HandleAxis Split(double span0, double span, double twistDeg, Vector2 pushPt, bool tilt)
        {
            double size = span0 > 0 ? Math.Abs(span / span0 - 1) / LockSpan : 0, twist = Math.Abs(Wrap(twistDeg)) / LockTwistDeg, roll = tilt ? pushPt.magnitude / LockTiltPt : 0;
            double best = Math.Max(size, Math.Max(twist, roll));
            if (best < 1) return HandleAxis.None;
            return best == size ? HandleAxis.Size : best == twist ? HandleAxis.Twist : HandleAxis.Tilt;
        }

        public const int PullTwist = 1, PullTilt = 2, PullScale = 4, PullPlace = 8, PullDepth = 16, PullAll = 31;

        public static PiecePose Magnet(PiecePose raw, HandlingLimits l) => new(
            Math.Abs(raw.Twist) <= l.MagnetTwist ? 0f : raw.Twist,
            raw.TiltDeg <= l.MagnetTilt ? Quaternion.identity : raw.Tilt,
            Math.Abs(raw.Scale - 1f) <= l.MagnetScale ? 1f : raw.Scale,
            DepthPulled(raw.Depth, l) ? 0f : raw.Depth);

        public static int Pulls(PiecePose raw, HandlingLimits l) =>
            (Math.Abs(raw.Twist) <= l.MagnetTwist ? PullTwist : 0) | (raw.TiltDeg <= l.MagnetTilt ? PullTilt : 0) | (Math.Abs(raw.Scale - 1f) <= l.MagnetScale ? PullScale : 0)
            | (DepthPulled(raw.Depth, l) ? PullDepth : 0);

        public static bool DepthPulled(double depthM, HandlingLimits l) => Math.Abs(depthM) * 100 <= l.MagnetCm;

        public static bool Entered(int before, int now) => (now & ~before) != 0;

        public static bool PullsPlace(double distanceM, HandlingLimits l) => distanceM * 100 <= l.MagnetCm;

        public static bool Resnaps(PiecePose shown, double distanceM, bool again, HandlingLimits l) => shown.IsAuto && (!again || PullsPlace(distanceM, l));

        public static PiecePose Untilted(PiecePose p) => new(p.Twist, Quaternion.identity, 1f, p.Depth);

        public static double Coast(double speed, double sinceRelease, double inertiaS, bool reduce) =>
            reduce || inertiaS <= 0 || sinceRelease >= inertiaS ? 0 : speed * (1 - sinceRelease / inertiaS);

        public const float ZLeanDeg = 35f, GrazeCos = 0.2f;
        public const string ShadowGrowToken = "--ts-cmp-piece-shadow-grow";
        public static float ShadowGrowPerM => TileStories.Services.KitTheme.Number(ShadowGrowToken);

        public static float Along(Vector3 origin, Vector3 axis, Ray ray)
        {
            var a = axis.normalized;
            var d = ray.direction.normalized;
            var w = origin - ray.origin;
            float b = Vector3.Dot(a, d), den = 1f - b * b;
            if (den < 1e-6f) return 0f;
            return (b * Vector3.Dot(d, w) - Vector3.Dot(a, w)) / den;
        }

        public static bool OnPlane(Ray ray, Vector3 planeNormal) => Mathf.Abs(Vector3.Dot(ray.direction.normalized, planeNormal.normalized)) > GrazeCos;

        public static float Along(Vector3 origin, Vector3 axis, Vector3 planeNormal, Ray ray, bool onPlane)
        {
            var n = planeNormal.normalized;
            float den = Vector3.Dot(ray.direction.normalized, n);
            if (onPlane && Mathf.Abs(den) > 1e-6f)
            {
                float t = Vector3.Dot(origin - ray.origin, n) / den;
                if (t > 0f) return Vector3.Dot(ray.origin + ray.direction.normalized * t - origin, axis.normalized);
            }
            return Along(origin, axis, ray);
        }

        public static float AlongScreen(Vector2 deltaPt, Vector2 dirPt, float ptPerM) =>
            ptPerM <= 1e-6f || dirPt.sqrMagnitude < 1e-12f ? 0f : Vector2.Dot(deltaPt, dirPt.normalized) / ptPerM;

        public static float Depth(double depth, double start, HandlingLimits l, double camDepth, double camLateral)
        {
            double h = camLateral < l.NearM ? Math.Sqrt(l.NearM * l.NearM - camLateral * camLateral) : 0;
            double d = KeepSide(Math.Max(l.DepthMin, Math.Min(l.DepthMax, depth)), start, camDepth, h);
            return d >= l.DepthMin && d <= l.DepthMax ? (float)d : (float)Math.Max(l.DepthMin, Math.Min(l.DepthMax, start));
        }

        public static double KeepSide(double s, double start, double centre, double half) => start <= centre ? Math.Min(s, centre - half) : Math.Max(s, centre + half);

        public static float NearOnAxis(float s, Vector3 origin, Vector3 axis, Vector3 eye, Vector3 planeNormal, float nearM)
        {
            var n = planeNormal.normalized;
            var a = axis.normalized;
            float off = Vector3.Dot(eye - origin, n), r2 = nearM * nearM - off * off;
            var on = eye - n * off - origin;
            float c = Vector3.Dot(on, a), perp2 = (on - a * c).sqrMagnitude;
            return r2 <= perp2 ? s : (float)KeepSide(s, 0, c, Math.Sqrt(r2 - perp2));
        }

        public static Vector3 OffNear(Vector3 seat, Vector3 eye, Vector3 planeNormal, Vector3 fallback, float nearM)
        {
            var n = planeNormal.normalized;
            float off = Vector3.Dot(eye - seat, n), r2 = nearM * nearM - off * off;
            if (r2 <= 0f) return seat;
            var on = eye - n * off;
            var v = seat - on;
            float r = Mathf.Sqrt(r2);
            if (v.sqrMagnitude >= r2) return seat;
            return on + (v.sqrMagnitude > 1e-10f ? v.normalized : fallback.normalized) * r;
        }

        public static Vector3 PastPlane(Ray ray, Vector3 planePoint, Vector3 planeNormal, Vector3 fallback, float nearM)
        {
            var n = planeNormal.normalized;
            var on = ray.origin - n * Vector3.Dot(ray.origin - planePoint, n);
            var d = ray.direction - n * Vector3.Dot(ray.direction, n);
            return on + (d.sqrMagnitude > 1e-10f ? d.normalized : fallback.normalized) * nearM;
        }

        public const float StepShare = 0.05f;

        public static float Step(float v) => v <= 0f ? v : Mathf.Exp(Mathf.Round(Mathf.Log(v) / Mathf.Log(1f + StepShare)) * Mathf.Log(1f + StepShare));

        public static bool Guided(double depthM) => depthM == 0;

        public static bool BackSeen(Vector3 eye, Vector3 centre, Vector3 frontNormal) => Vector3.Dot(eye - centre, frontNormal) < 0f;

        public static float ShadowScale(double depthM) => depthM <= 0 ? 0f : 1f + (float)(ShadowGrowPerM * depthM);

        public static bool HeadOn(Vector2 projectedPt, float minPt) => projectedPt.magnitude < minPt;

        public static Vector2 ArrowScreenDir(Vector2 projectedPt, float minPt) =>
            !HeadOn(projectedPt, minPt) && projectedPt.sqrMagnitude > 0f ? projectedPt.normalized : new Vector2(-1f, 1f).normalized;

        public readonly struct FaceCut
        {
            public readonly List<Vector3> Front, Back;
            public readonly List<Vector2> FrontUv, BackUv;
            public readonly List<bool> BackEdge;

            public FaceCut(List<Vector3> f, List<Vector2> fu, List<Vector3> b, List<Vector2> bu, List<bool> be) => (Front, FrontUv, Back, BackUv, BackEdge) = (f, fu, b, bu, be);
        }

        public static FaceCut Clip(IReadOnlyList<Vector3> poly, IReadOnlyList<Vector2> uv, IReadOnlyList<float> distance)
        {
            List<Vector3> f = new(), b = new();
            List<Vector2> fu = new(), bu = new();
            var be = new List<bool>();
            int n = poly.Count;
            for (int i = 0; i < n; i++)
            {
                int j = (i + 1) % n;
                float di = distance[i], dj = distance[j];
                bool inF = di >= 0f, jnF = dj >= 0f;
                if (inF) { f.Add(poly[i]); fu.Add(uv[i]); }
                else { b.Add(poly[i]); bu.Add(uv[i]); be.Add(true); }
                if (inF != jnF)
                {
                    float t = di / (di - dj);
                    var p = Vector3.Lerp(poly[i], poly[j], t);
                    var q = Vector2.Lerp(uv[i], uv[j], t);
                    f.Add(p); fu.Add(q);
                    b.Add(p); bu.Add(q);
                    be.Add(inF);
                }
            }
            return new FaceCut(f, fu, b, bu, be);
        }

        public static double Wrap(double deg)
        {
            deg %= 360;
            return deg > 180 ? deg - 360 : deg <= -180 ? deg + 360 : deg;
        }
    }
}
