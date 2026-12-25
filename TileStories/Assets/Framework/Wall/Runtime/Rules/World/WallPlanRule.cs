// The wall plan from above: segments, places, viewer, cone, seen, seat.
// Plan metres: x along the root, y = -z, turned so the longest face runs along the top with the visitor below; faces from WallFaceRule.RootFrames, else the plane's width, else none (a room: its places).
// Seen: a place, or the wall's quads (camera space, +z ahead; no faces: its places' box, PlacesBox, unless the visitor stands inside it, a room) clipped at the near plane, projected inside the free area. Seat: top right, slid down past what it meets. Pure.
using System;
using System.Collections.Generic;
using TileStories.Data;
using TileStories.Services;
using UnityEngine;

namespace TileStories.Wall
{
    public static class WallPlanRule
    {
        public static Vector2 ToPlan(Vector3 local) => new(local.x, -local.z);

        public static List<(Vector2 A, Vector2 B)> Segments(IReadOnlyList<WallFace> faces, double planeWidthM)
        {
            var o = new List<(Vector2, Vector2)>();
            if (faces != null && faces.Count > 0)
            {
                var frames = WallFaceRule.RootFrames(faces);
                foreach (var f in faces)
                {
                    if (f == null || f.w_cm <= 0 || !frames.TryGetValue(f.id ?? "", out var fr)) continue;
                    double len = f.w_cm / 100.0;
                    o.Add((new Vector2((float)fr.OriginX, (float)-fr.OriginZ), new Vector2((float)(fr.OriginX + fr.DirX * len), (float)-(fr.OriginZ + fr.DirZ * len))));
                }
                if (o.Count > 0) return o;
            }
            if (planeWidthM > 0) o.Add((Vector2.zero, new Vector2((float)planeWidthM, 0f)));
            return o;
        }

        public static MiniPlanWall Of(List<(Vector2 A, Vector2 B)> segments, IReadOnlyList<Vector3> places, int lit, Vector3 viewer, Vector3 forward, double hfovDeg, string metre)
        {
            segments ??= new List<(Vector2, Vector2)>();
            var at = ToPlan(viewer);
            float turn = Turn(segments, at);
            var plan = new MiniPlanWall { Lit = lit, Viewer = Rotate(at, turn), Metre = metre ?? "", HalfFov = (float)(hfovDeg / 2) };
            foreach (var (a, b) in segments) plan.Segments.Add((Rotate(a, turn), Rotate(b, turn)));
            if (places != null) foreach (var p in places) plan.Places.Add(Rotate(ToPlan(p), turn));
            var f = Rotate(new Vector2(forward.x, -forward.z), turn);
            plan.Bearing = Mathf.Atan2(f.x, -f.y) * Mathf.Rad2Deg;
            return plan;
        }

        public static float Turn(List<(Vector2 A, Vector2 B)> segments, Vector2 viewer)
        {
            if (segments == null || segments.Count == 0) return 0f;
            var (a, b) = segments[0];
            foreach (var s in segments)
                if ((s.B - s.A).sqrMagnitude > (b - a).sqrMagnitude) (a, b) = s;
            var d = b - a;
            float turn = -Mathf.Atan2(d.y, d.x);
            return Rotate(viewer, turn).y < Rotate(a, turn).y ? turn + Mathf.PI : turn;
        }

        public static Vector2 Rotate(Vector2 p, float rad)
        {
            float c = Mathf.Cos(rad), s = Mathf.Sin(rad);
            return new Vector2(p.x * c - p.y * s, p.x * s + p.y * c);
        }

        public static List<Vector3[]> Quads(List<(Vector2 A, Vector2 B)> segments, float yLo, float yHi)
        {
            var o = new List<Vector3[]>();
            foreach (var (a, b) in segments)
                o.Add(new[] { new Vector3(a.x, yLo, -a.y), new Vector3(b.x, yLo, -b.y), new Vector3(b.x, yHi, -b.y), new Vector3(a.x, yHi, -a.y) });
            return o;
        }

        public static List<Vector3[]> PlacesBox(IReadOnlyList<Vector3> places, Vector3 viewer)
        {
            var o = new List<Vector3[]>();
            if (places == null || places.Count == 0) return o;
            Vector3 lo = places[0], hi = places[0];
            foreach (var p in places) { lo = Vector3.Min(lo, p); hi = Vector3.Max(hi, p); }
            if (viewer.x > lo.x && viewer.x < hi.x && viewer.z > lo.z && viewer.z < hi.z) return o;
            Vector3 C(int i) => new((i & 1) == 0 ? lo.x : hi.x, (i & 2) == 0 ? lo.y : hi.y, (i & 4) == 0 ? lo.z : hi.z);
            foreach (var f in new[] { new[] { 0, 1, 3, 2 }, new[] { 4, 5, 7, 6 }, new[] { 0, 1, 5, 4 }, new[] { 2, 3, 7, 6 }, new[] { 0, 2, 6, 4 }, new[] { 1, 3, 7, 5 } })
                o.Add(new[] { C(f[0]), C(f[1]), C(f[2]), C(f[3]) });
            return o;
        }

        public static (float Lo, float Hi) Height(IReadOnlyList<Vector3> places, double faceHeightM)
        {
            if (places == null || places.Count == 0) return (0f, (float)Math.Max(faceHeightM, 0));
            float lo = float.MaxValue, hi = float.MinValue;
            foreach (var p in places) { lo = Mathf.Min(lo, p.y); hi = Mathf.Max(hi, p.y); }
            if (faceHeightM > hi - lo)
            {
                float mid = (lo + hi) / 2f, half = (float)faceHeightM / 2f;
                return (mid - half, mid + half);
            }
            return (lo, hi);
        }

        public static bool Seen(IReadOnlyList<Vector3[]> cameraQuads, IReadOnlyList<Vector3> cameraPlaces, Func<Vector3, Vector2> project, float near, Rect area)
        {
            if (project == null || area.width <= 0f || area.height <= 0f) return false;
            if (cameraPlaces != null)
                foreach (var p in cameraPlaces)
                    if (p.z >= near && area.Contains(project(p))) return true;
            if (cameraQuads == null) return false;
            foreach (var quad in cameraQuads)
            {
                var ahead = ClipNear(quad, near);
                if (ahead.Count < 3) continue;
                var flat = new List<Vector2>(ahead.Count);
                foreach (var p in ahead) flat.Add(project(p));
                if (Meets(flat, area)) return true;
            }
            return false;
        }

        public static Rect? Seat(Rect area, float size, IEnumerable<Rect> avoid, float gap)
        {
            if (size <= 0f || area.width < size) return null;
            var at = new Rect(area.xMax - size, area.yMin, size, size);
            var list = avoid != null ? new List<Rect>(avoid) : new List<Rect>();
            list.Sort((a, b) => a.yMin.CompareTo(b.yMin));
            for (int pass = 0; pass < 2; pass++)
                foreach (var r in list)
                    if (r.width > 0f && r.height > 0f && at.Overlaps(r)) at.y = r.yMax + gap;
            return at.yMax <= area.yMax ? at : null;
        }

        private static List<Vector3> ClipNear(Vector3[] poly, float near)
        {
            var o = new List<Vector3>();
            for (int i = 0; i < poly.Length; i++)
            {
                Vector3 a = poly[i], b = poly[(i + 1) % poly.Length];
                bool ina = a.z >= near, inb = b.z >= near;
                if (ina) o.Add(a);
                if (ina != inb) o.Add(Vector3.Lerp(a, b, (near - a.z) / (b.z - a.z)));
            }
            return o;
        }

        private static bool Meets(List<Vector2> poly, Rect r)
        {
            var o = poly;
            o = Clip(o, p => p.x >= r.xMin, (a, b) => Cut(a, b, (r.xMin - a.x) / (b.x - a.x)));
            o = Clip(o, p => p.x <= r.xMax, (a, b) => Cut(a, b, (r.xMax - a.x) / (b.x - a.x)));
            o = Clip(o, p => p.y >= r.yMin, (a, b) => Cut(a, b, (r.yMin - a.y) / (b.y - a.y)));
            o = Clip(o, p => p.y <= r.yMax, (a, b) => Cut(a, b, (r.yMax - a.y) / (b.y - a.y)));
            return o.Count >= 3;
        }

        private static Vector2 Cut(Vector2 a, Vector2 b, float t) => Vector2.Lerp(a, b, t);

        private static List<Vector2> Clip(List<Vector2> poly, Func<Vector2, bool> inside, Func<Vector2, Vector2, Vector2> cut)
        {
            var o = new List<Vector2>();
            for (int i = 0; i < poly.Count; i++)
            {
                Vector2 a = poly[i], b = poly[(i + 1) % poly.Count];
                bool ina = inside(a), inb = inside(b);
                if (ina) o.Add(a);
                if (ina != inb) o.Add(cut(a, b));
            }
            return o;
        }
    }
}
