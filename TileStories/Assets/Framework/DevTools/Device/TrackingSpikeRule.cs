using System;
using System.Collections.Generic;
using UnityEngine;

namespace TileStories.DevTools
{
    // The tracking spike's numbers, pure: jitter, corrections, the drift walk, log lines.
    // The tracking spike's numbers (T4 tablet session), pure: pose jitter, a pose correction, the drift walk's summary and the log lines.
    //   - Jitter: how much a pose held still moves (positions from their mean, angles from the mean rotation; mm and degrees).
    //   - Correction: how far a localisation moved the wall (Immersal's success after success).
    //   - Drift walk: crosshair taps on the printed wall's end marks (Left, Right, Left again): the measured span against the frame's
    //     known 3.60 m, the loop's closure (the same mark aimed twice), each tap's nearest marker and aim error, the markers' anchor shift
    //     in the world between the first and the last tap, the camera's path walked.
    public struct JitterStats
    {
        public int Samples;
        public double PosRmsMm, PosMaxMm, RotRmsDeg, RotMaxDeg;
    }

    // One crosshair tap of the drift walk: where it hit (world and wall frame), the nearest marker and the markers' world positions then
    public sealed class DriftTap
    {
        public string Name = "";
        public double TimeS;
        public bool OnRealSurface;         // an AR plane (true) or the virtual wall's plane (false: no AR plane under the crosshair)
        public Vector3 HitWorld;
        public Vector3 HitWall;
        public string NearestMarker = "";
        public Vector3 NearestMarkerWall;
        public double PathM;               // the camera's path since the walk began
        public Dictionary<string, Vector3> MarkersWorld = new Dictionary<string, Vector3>();
    }

    public static class TrackingSpikeRule
    {
        // The printed frame's width (360 x 114 cm): the span the end marks measure
        public const double KnownSpanM = 3.60;
        public const float HoldStillSeconds = 5f;

        // How much a held pose moved: position RMS and max from the mean (mm), angle RMS and max from the mean rotation (deg)
        public static JitterStats Jitter(IReadOnlyList<Vector3> positions, IReadOnlyList<Quaternion> rotations)
        {
            var stats = new JitterStats { Samples = positions != null ? positions.Count : 0 };
            if (stats.Samples == 0) return stats;
            Vector3 mean = Vector3.zero;
            foreach (var p in positions) mean += p;
            mean /= positions.Count;
            double sum = 0, max = 0;
            foreach (var p in positions)
            {
                double d = (p - mean).magnitude * 1000.0;
                sum += d * d; max = Math.Max(max, d);
            }
            stats.PosRmsMm = Math.Sqrt(sum / positions.Count);
            stats.PosMaxMm = max;
            if (rotations == null || rotations.Count == 0) return stats;
            // - the mean of nearby rotations: their components summed on one hemisphere, normalised
            var first = rotations[0];
            Vector4 acc = Vector4.zero;
            foreach (var q in rotations)
            {
                float s = Quaternion.Dot(first, q) < 0f ? -1f : 1f;
                acc += new Vector4(q.x, q.y, q.z, q.w) * s;
            }
            acc.Normalize();
            var meanRot = new Quaternion(acc.x, acc.y, acc.z, acc.w);
            sum = 0; max = 0;
            foreach (var q in rotations)
            {
                double a = AngleDeg(meanRot, q);
                sum += a * a; max = Math.Max(max, a);
            }
            stats.RotRmsDeg = Math.Sqrt(sum / rotations.Count);
            stats.RotMaxDeg = max;
            return stats;
        }

        // How far a pose moved from a to b (mm, degrees)
        public static (double Mm, double Deg) Delta(Pose a, Pose b) =>
            ((b.position - a.position).magnitude * 1000.0, AngleDeg(a.rotation, b.rotation));

        // The angle between two rotations in degrees, exact for the small angles jitter is made of (Quaternion.Angle reads 0 under
        // ~0.08 degrees: it rounds a dot product near 1)
        public static double AngleDeg(Quaternion a, Quaternion b)
        {
            var d = Quaternion.Inverse(a) * b;
            double v = Math.Sqrt((double)d.x * d.x + (double)d.y * d.y + (double)d.z * d.z);
            return 2.0 * Math.Atan2(v, Math.Abs((double)d.w)) * 180.0 / Math.PI;
        }

        // The marker nearest a wall-frame point (its id and position); "" when there is none
        public static (string Id, Vector3 Wall) Nearest(Vector3 hitWall, IReadOnlyList<(string Id, Vector3 Wall)> markers)
        {
            (string, Vector3) best = ("", Vector3.zero);
            float bestD = float.MaxValue;
            if (markers == null) return best;
            foreach (var m in markers)
            {
                float d = (m.Wall - hitWall).sqrMagnitude;
                if (d < bestD) { bestD = d; best = (m.Id, m.Wall); }
            }
            return best;
        }

        // ---- the log lines (`adb logcat -s TileStories`) ----

        public static string StateLine(double t, string state, string reason, int ok, int fail) =>
            "Tracking: t=" + SpikeStatsRule.Num(t) + " state=" + state + " reason=" + reason + " ok=" + ok + " fail=" + fail;

        public static string JitterLine(JitterStats j, double seconds) =>
            "Tracking: hold-still secs=" + SpikeStatsRule.Num(seconds) + " n=" + j.Samples
            + " pos rms=" + SpikeStatsRule.Num(j.PosRmsMm) + "mm max=" + SpikeStatsRule.Num(j.PosMaxMm) + "mm"
            + " rot rms=" + SpikeStatsRule.Num(j.RotRmsDeg, "0.00") + "deg max=" + SpikeStatsRule.Num(j.RotMaxDeg, "0.00") + "deg";

        public static string SuccessLine(double t, int ok, string maps, double correctionMm, double correctionDeg) =>
            "Tracking: t=" + SpikeStatsRule.Num(t) + " localised ok=" + ok + " maps=" + maps + " correction="
            + (double.IsNaN(correctionMm) ? "na" : SpikeStatsRule.Num(correctionMm) + "mm/" + SpikeStatsRule.Num(correctionDeg, "0.00") + "deg");

        public static string RelocaliseLine(double seconds, string fromMaps, string toMaps, string why) =>
            "Tracking: relocalised secs=" + SpikeStatsRule.Num(seconds, "0.00") + " maps=" + fromMaps + "->" + toMaps + " (" + why + ")";

        public static string TapLine(DriftTap tap, double aimErrorCm) =>
            "Tracking: drift tap=" + tap.Name + " t=" + SpikeStatsRule.Num(tap.TimeS) + " surface=" + (tap.OnRealSurface ? "ar-plane" : "virtual-wall")
            + " hitWall=" + Cm(tap.HitWall) + " nearest=" + (tap.NearestMarker.Length > 0 ? tap.NearestMarker : "none")
            + " aim=" + SpikeStatsRule.Num(aimErrorCm) + "cm path=" + SpikeStatsRule.Num(tap.PathM, "0.00") + "m";

        // The drift walk's summary over its taps (Left, Right, then Left again when the walk came back)
        public static string DriftLine(IReadOnlyList<DriftTap> taps)
        {
            if (taps == null || taps.Count < 2) return "Tracking: drift needs two taps (Left, Right)";
            var left = taps[0];
            var right = taps[1];
            double span = (right.HitWorld - left.HitWorld).magnitude;
            string line = "Tracking: drift span=" + SpikeStatsRule.Num(span, "0.000") + "m known=" + SpikeStatsRule.Num(KnownSpanM, "0.00")
                + "m spanError=" + SpikeStatsRule.Num(Math.Abs(span - KnownSpanM) * 100.0) + "cm";
            var last = taps[taps.Count - 1];
            if (taps.Count >= 3) line += " loop=" + SpikeStatsRule.Num((last.HitWorld - left.HitWorld).magnitude * 100.0) + "cm";
            var shift = AnchorShiftCm(left, last);
            line += " anchorShift mean=" + SpikeStatsRule.Num(shift.Mean) + "cm max=" + SpikeStatsRule.Num(shift.Max) + "cm markers=" + shift.Count
                + " path=" + SpikeStatsRule.Num(last.PathM, "0.00") + "m";
            return line;
        }

        // How far the markers moved in the world between two taps (cm): their mean and max over the markers both taps saw
        public static (double Mean, double Max, int Count) AnchorShiftCm(DriftTap a, DriftTap b)
        {
            double sum = 0, max = 0;
            int n = 0;
            foreach (var pair in a.MarkersWorld)
            {
                if (!b.MarkersWorld.TryGetValue(pair.Key, out var later)) continue;
                double d = (later - pair.Value).magnitude * 100.0;
                sum += d; max = Math.Max(max, d); n++;
            }
            return n == 0 ? (double.NaN, double.NaN, 0) : (sum / n, max, n);
        }

        // A tap's aim error: the hit against its nearest marker, in the wall frame (cm); NaN without a marker
        public static double AimErrorCm(DriftTap tap) =>
            tap.NearestMarker.Length == 0 ? double.NaN : (tap.HitWall - tap.NearestMarkerWall).magnitude * 100.0;

        private static string Cm(Vector3 v) =>
            "(" + SpikeStatsRule.Num(v.x * 100.0, "0") + "," + SpikeStatsRule.Num(v.y * 100.0, "0") + "," + SpikeStatsRule.Num(v.z * 100.0, "0") + ")cm";
    }
}
