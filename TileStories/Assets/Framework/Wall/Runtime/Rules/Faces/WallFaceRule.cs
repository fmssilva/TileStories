// Map a developed x to its face, its cm and the world
// The faces (the U; _6.0 decision 6; Editor 3.1.2 places.the-wall.tracking). Pure: the developed x stays the one coordinate of sections, routes and the strip. A free face (joins "") starts a chain along +x; a joined face starts where the face it joins ends (EdgeToleranceCm), turned turn_deg (Unity's yaw: +90 turns +x to -z, toward the viewer); the U is one chain of three faces, two +90 turns. FaceAt: null in a gap, a shared edge belongs to the face starting there, a run's last face holds its right end (Slack: the data's floats); SpotOf; Frames (each chain at its own origin: its own tracking map; a broken chain has none, Problems names it); Position (metres in its chain's frame); Corners, CornerNear; Problems (English, names not ids: NameOf).
// U-WORLD-FACES: RootFrames (the spawn root's frame: a free chain at its x0_cm, so free faces are today's flat wall), Pose (a face's frame keeps the developed x as its local x), Nearest (least distance to a face's floor segment), FaceOrNearest (in a gap the nearest by x). Lab origin: none (one flat plane); cm on the wall, metres in the world.
using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;

namespace TileStories.Wall
{
    public static class WallFaceRule
    {
        public const double EdgeToleranceCm = 0.5;

        public const double Slack = 1e-3;

        public static WallFace FaceAt(IReadOnlyList<WallFace> faces, double xCm)
        {
            if (faces == null) return null;
            var ordered = faces.Where(f => f != null && f.w_cm > 0).OrderBy(f => f.x0_cm).ToList();
            for (int i = 0; i < ordered.Count; i++)
            {
                var f = ordered[i];
                double x1 = f.x0_cm + f.w_cm;
                bool lastOfRun = i == ordered.Count - 1 || ordered[i + 1].x0_cm > x1 + EdgeToleranceCm;
                if (xCm >= f.x0_cm - Slack && (xCm < x1 - Slack || (lastOfRun && xCm <= x1 + Slack))) return f;
            }
            return null;
        }

        public static FaceSpot? SpotOf(IReadOnlyList<WallFace> faces, double xCm, double yCm)
        {
            var f = FaceAt(faces, xCm);
            if (f == null || yCm < -Slack || (f.h_cm > 0 && yCm > f.h_cm + Slack)) return null;
            return new FaceSpot(f, xCm - f.x0_cm, yCm);
        }

        public static Dictionary<string, FaceFrame> Frames(IReadOnlyList<WallFace> faces)
        {
            var byId = new Dictionary<string, WallFace>();
            foreach (var f in faces ?? new List<WallFace>())
                if (f != null && !string.IsNullOrEmpty(f.id) && !byId.ContainsKey(f.id)) byId[f.id] = f;
            var frames = new Dictionary<string, FaceFrame>();
            foreach (var f in byId.Values) Resolve(f, byId, frames, new HashSet<string>());
            return frames;
        }

        private static FaceFrame? Resolve(WallFace f, Dictionary<string, WallFace> byId, Dictionary<string, FaceFrame> frames, HashSet<string> visiting)
        {
            if (frames.TryGetValue(f.id, out var done)) return done;
            if (!visiting.Add(f.id)) return null;
            FaceFrame? frame;
            if (string.IsNullOrEmpty(f.joins)) frame = new FaceFrame(f.id, 0, 0, 1, 0);
            else if (!byId.TryGetValue(f.joins, out var prev)) frame = null;
            else
            {
                var p = Resolve(prev, byId, frames, visiting);
                if (!p.HasValue) frame = null;
                else
                {
                    double len = prev.w_cm / 100.0;
                    var (dx, dz) = Yaw(p.Value.DirX, p.Value.DirZ, f.turn_deg);
                    frame = new FaceFrame(p.Value.Chain, p.Value.OriginX + p.Value.DirX * len, p.Value.OriginZ + p.Value.DirZ * len, dx, dz);
                }
            }
            visiting.Remove(f.id);
            if (frame.HasValue) frames[f.id] = frame.Value;
            return frame;
        }

        public static Dictionary<string, FaceFrame> RootFrames(IReadOnlyList<WallFace> faces)
        {
            var heads = new Dictionary<string, double>();
            foreach (var f in faces ?? new List<WallFace>())
                if (f != null && !string.IsNullOrEmpty(f.id) && string.IsNullOrEmpty(f.joins) && !heads.ContainsKey(f.id)) heads[f.id] = f.x0_cm / 100.0;
            var frames = new Dictionary<string, FaceFrame>();
            foreach (var kv in Frames(faces))
            {
                var fr = kv.Value;
                double shift = heads.TryGetValue(fr.Chain, out var x0) ? x0 : 0;
                frames[kv.Key] = new FaceFrame(fr.Chain, fr.OriginX + shift, fr.OriginZ, fr.DirX, fr.DirZ);
            }
            return frames;
        }

        public static (double X, double Z, double YawDeg) Pose(WallFace face, FaceFrame frame)
        {
            double x0 = face.x0_cm / 100.0, yaw = Math.Atan2(-frame.DirZ, frame.DirX) * 180 / Math.PI;
            return (Snap(frame.OriginX - frame.DirX * x0), Snap(frame.OriginZ - frame.DirZ * x0), Snap(yaw));
        }

        public static WallFace Nearest(IReadOnlyList<WallFace> faces, IReadOnlyDictionary<string, FaceFrame> frames, double x, double z)
        {
            WallFace best = null;
            double bestD = double.MaxValue;
            foreach (var f in faces ?? new List<WallFace>())
            {
                if (f == null || f.w_cm <= 0 || frames == null || !frames.TryGetValue(f.id ?? "", out var fr)) continue;
                double len = f.w_cm / 100.0, px = x - fr.OriginX, pz = z - fr.OriginZ;
                double t = Math.Max(0, Math.Min(len, px * fr.DirX + pz * fr.DirZ));
                double dx = px - fr.DirX * t, dz = pz - fr.DirZ * t, d = dx * dx + dz * dz;
                if (d < bestD - 1e-9) { bestD = d; best = f; }
            }
            return best;
        }

        public static WallFace FaceOrNearest(IReadOnlyList<WallFace> faces, double xCm)
        {
            var on = FaceAt(faces, xCm);
            if (on != null || faces == null) return on;
            WallFace best = null;
            double bestD = double.MaxValue;
            foreach (var f in faces)
            {
                if (f == null || f.w_cm <= 0) continue;
                double d = xCm < f.x0_cm ? f.x0_cm - xCm : Math.Max(0, xCm - f.x0_cm - f.w_cm);
                if (d < bestD) { bestD = d; best = f; }
            }
            return best;
        }

        public static WallSpot3? Position(IReadOnlyList<WallFace> faces, IReadOnlyDictionary<string, FaceFrame> frames, double xCm, double yCm)
        {
            var spot = SpotOf(faces, xCm, yCm);
            if (!spot.HasValue || frames == null || !frames.TryGetValue(spot.Value.Face.id, out var fr)) return null;
            double u = spot.Value.U / 100.0;
            return new WallSpot3(spot.Value.Face.id, fr.Chain, fr.OriginX + fr.DirX * u, -spot.Value.V / 100.0, fr.OriginZ + fr.DirZ * u);
        }

        public static List<FaceCorner> Corners(IReadOnlyList<WallFace> faces)
        {
            var byId = (faces ?? new List<WallFace>()).Where(f => f != null && !string.IsNullOrEmpty(f.id)).GroupBy(f => f.id).ToDictionary(g => g.Key, g => g.First());
            return byId.Values.Where(f => !string.IsNullOrEmpty(f.joins) && byId.ContainsKey(f.joins) && f.turn_deg != 0)
                .Select(f => new FaceCorner(f.joins, f.id, f.x0_cm, f.turn_deg)).OrderBy(c => c.XCm).ToList();
        }

        public static FaceCorner? CornerNear(IReadOnlyList<WallFace> faces, double xCm, double marginCm)
        {
            foreach (var c in Corners(faces))
                if (Math.Abs(xCm - c.XCm) <= marginCm) return c;
            return null;
        }

        public static List<string> Problems(IReadOnlyList<WallFace> faces, WallUnits units)
        {
            var result = new List<string>();
            var list = (faces ?? new List<WallFace>()).Where(f => f != null).ToList();
            var seen = new HashSet<string>();
            foreach (var f in list)
            {
                string n = NameOf(f);
                if (string.IsNullOrEmpty(f.id)) result.Add(n + ": no id");
                else if (!seen.Add(f.id)) result.Add(n + ": its id " + f.id + " is taken");
                if (f.w_cm <= 0 || f.h_cm <= 0) result.Add(n + ": no size");
                if (units != null && units.Width > 0 && (f.x0_cm < -EdgeToleranceCm || f.x0_cm + f.w_cm > units.WidthCm + EdgeToleranceCm))
                    result.Add(n + ": outside the wall (" + Cm(f.x0_cm) + " to " + Cm(f.x0_cm + f.w_cm) + " cm of " + Cm(units.WidthCm) + ")");
            }
            var ordered = list.Where(f => f.w_cm > 0).OrderBy(f => f.x0_cm).ToList();
            for (int i = 1; i < ordered.Count; i++)
                if (ordered[i].x0_cm < ordered[i - 1].x0_cm + ordered[i - 1].w_cm - EdgeToleranceCm)
                    result.Add(NameOf(ordered[i]) + ": overlaps " + NameOf(ordered[i - 1]));
            var byId = list.Where(f => !string.IsNullOrEmpty(f.id)).GroupBy(f => f.id).ToDictionary(g => g.Key, g => g.First());
            var frames = Frames(list);
            foreach (var f in list.Where(f => !string.IsNullOrEmpty(f.joins)))
            {
                if (!byId.TryGetValue(f.joins, out var prev)) result.Add(NameOf(f) + ": joins " + f.joins + ", which no face has");
                else if (!frames.ContainsKey(f.id ?? "")) result.Add(NameOf(f) + ": its chain of faces loops");
                else if (Math.Abs(prev.x0_cm + prev.w_cm - f.x0_cm) > EdgeToleranceCm)
                    result.Add(NameOf(f) + ": starts at " + Cm(f.x0_cm) + " cm, not where " + NameOf(prev) + " ends (" + Cm(prev.x0_cm + prev.w_cm) + " cm)");
            }
            return result;
        }

        public static (double X, double Z) Yaw(double x, double z, double deg)
        {
            double a = deg * Math.PI / 180, c = Math.Cos(a), s = Math.Sin(a);
            double rx = x * c + z * s, rz = -x * s + z * c;
            return (Snap(rx), Snap(rz));
        }

        private static double Snap(double v) => Math.Abs(v) < 1e-12 ? 0 : v;

        private static string Cm(double v) => v.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture);

        public static string NameOf(WallFace f)
        {
            var en = f?.name?.FirstOrDefault(c => c != null && c.key == "en" && !string.IsNullOrEmpty(c.value));
            return en != null ? en.value : string.IsNullOrEmpty(f?.id) ? "a face" : f.id;
        }
    }
}
