// Map a developed x to its face, cm and metres in its chain's frame
using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;

namespace TileStories.Wall
{
    // The faces (the U; _6.0 decision 6 and plan.md 2.3's first trap: "wall-space x must be the developed (unrolled) length with a
    // list of faces mapping x to 3D"; Editor node 3.1.2 places.the-wall.tracking). Pure: the developed x stays the one coordinate of
    // sections, routes, the strip and the strip camera; this rule maps a wall point to its face, to its face's cm, and to metres in
    // its chain's frame.
    //   - A free-standing face (joins "") starts a chain: its top-left corner at the origin, running along +x. Each dev-wall print
    //     is its own chain, placed by its own tracking map.
    //   - A joined face starts at the end of the face it joins, turned turn_deg about the vertical (+ toward the viewer). The U is
    //     one chain of three faces with two +90 turns.
    // Lab origin: none (the Lab's wall is one flat plane, D.wall.plane). Every value here is in cm on the wall and metres in the world.
    public static class WallFaceRule
    {
        // Two faces closer than this are one edge (cm): a joined face starts where the face it joins ends, within it
        public const double EdgeToleranceCm = 0.5;

        // The data's floats against a double position: an edge holds what lies within this of it (cm)
        public const double Slack = 1e-3;

        // The face a developed x (cm) lies on, or null in a gap (a stretch no face shows: the dev wall's unprinted panel). A shared
        // edge belongs to the face starting there; the last face of a run holds its own right end.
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

        // Where a wall point (cm) sits on its face, or null in a gap or past the face's height
        public static FaceSpot? SpotOf(IReadOnlyList<WallFace> faces, double xCm, double yCm)
        {
            var f = FaceAt(faces, xCm);
            if (f == null || yCm < -Slack || (f.h_cm > 0 && yCm > f.h_cm + Slack)) return null;
            return new FaceSpot(f, xCm - f.x0_cm, yCm);
        }

        // Every face's frame, by id. A face whose chain is broken (it joins an unknown face, or a loop) has no frame: Problems names it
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

        // A wall point (cm) in metres in its chain's frame: along its face from the face's top-left corner, down by v. Null in a gap
        // or on a face whose chain is broken
        public static WallSpot3? Position(IReadOnlyList<WallFace> faces, IReadOnlyDictionary<string, FaceFrame> frames, double xCm, double yCm)
        {
            var spot = SpotOf(faces, xCm, yCm);
            if (!spot.HasValue || frames == null || !frames.TryGetValue(spot.Value.Face.id, out var fr)) return null;
            double u = spot.Value.U / 100.0;
            return new WallSpot3(spot.Value.Face.id, fr.Chain, fr.OriginX + fr.DirX * u, -spot.Value.V / 100.0, fr.OriginZ + fr.DirZ * u);
        }

        // The corners between joined faces (the U's two), left to right
        public static List<FaceCorner> Corners(IReadOnlyList<WallFace> faces)
        {
            var byId = (faces ?? new List<WallFace>()).Where(f => f != null && !string.IsNullOrEmpty(f.id)).GroupBy(f => f.id).ToDictionary(g => g.Key, g => g.First());
            return byId.Values.Where(f => !string.IsNullOrEmpty(f.joins) && byId.ContainsKey(f.joins) && f.turn_deg != 0)
                .Select(f => new FaceCorner(f.joins, f.id, f.x0_cm, f.turn_deg)).OrderBy(c => c.XCm).ToList();
        }

        // The corner within marginCm of a developed x, or null: a marker standing there, or a camera framing it, sees two faces
        public static FaceCorner? CornerNear(IReadOnlyList<WallFace> faces, double xCm, double marginCm)
        {
            foreach (var c in Corners(faces))
                if (Math.Abs(xCm - c.XCm) <= marginCm) return c;
            return null;
        }

        // What the Editor and the build check say of the faces (English, naming each face; empty = none)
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

        // Unity's yaw (Quaternion.Euler(0, deg, 0) on a floor vector): +90 turns +x to -z
        public static (double X, double Z) Yaw(double x, double z, double deg)
        {
            double a = deg * Math.PI / 180, c = Math.Cos(a), s = Math.Sin(a);
            double rx = x * c + z * s, rz = -x * s + z * c;
            return (Snap(rx), Snap(rz));
        }

        private static double Snap(double v) => Math.Abs(v) < 1e-12 ? 0 : v;

        private static string Cm(double v) => v.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture);

        // A face named by its English name, else its id ("Editor messages name things, not ids")
        public static string NameOf(WallFace f)
        {
            var en = f?.name?.FirstOrDefault(c => c != null && c.key == "en" && !string.IsNullOrEmpty(c.value));
            return en != null ? en.value : string.IsNullOrEmpty(f?.id) ? "a face" : f.id;
        }
    }
}
