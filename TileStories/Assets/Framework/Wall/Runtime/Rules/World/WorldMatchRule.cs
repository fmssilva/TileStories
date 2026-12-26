// The item's spot from point pairs, item to wall and back
// U-WC2-6 (_world-container.md §13, §19 R9): the first 3 pairs solve position, turn and scale by least squares (Horn's quaternion); a 4th only measures (ErrorCm); too few or collinear = null (the w: box: Box, the place's outline round the item at its aspect, a model's back face by its bounds: +z goes into the wall, so a model stands in front of it, U-MD-3D-WORLD).
// A picture's points are [u, v] from its top-left (0..1, v times height/width, y up), its corners [u, v] times width; a model's model-local metres, its corners and size its bounds' back face; wall points the place's data frame in metres (x developed, y up, as POIData.position).
using System;
using System.Collections.Generic;
using TileStories.Data;
using UnityEngine;

namespace TileStories.Wall
{
    public readonly struct WorldMatch
    {
        public readonly Vector3 Position;
        public readonly Quaternion Rotation;
        public readonly float Scale;

        public WorldMatch(Vector3 position, Quaternion rotation, float scale)
        {
            Position = position;
            Rotation = rotation;
            Scale = scale;
        }

        public Vector3 Apply(Vector3 item) => Position + Rotation * (item * Scale);

        public Vector3 Back(Vector3 wall) => Quaternion.Inverse(Rotation) * (wall - Position) / Scale;
    }

    public static class WorldMatchRule
    {
        public const int Solving = 3, AtMost = 4;
        private const double Flat = 1e-8;

        public static Vector3 Item(float[] item, double aspect)
        {
            if (item == null || item.Length < 2) return Vector3.zero;
            return item.Length >= 3 ? new Vector3(item[0], item[1], item[2]) : new Vector3(item[0], (float)(-item[1] * aspect), 0f);
        }

        public static Vector3 Wall(float[] wall) =>
            wall == null || wall.Length < 2 ? Vector3.zero : new Vector3(wall[0], wall[1], wall.Length > 2 ? wall[2] : 0f);

        public static bool Whole(MediaMatch pair) => pair != null && pair.item != null && pair.item.Length >= 2 && pair.wall != null && pair.wall.Length >= 2;

        public static int Count(IReadOnlyList<MediaMatch> match)
        {
            int n = 0;
            if (match != null) foreach (var p in match) if (Whole(p)) n++;
            return n;
        }

        public static WorldMatch? Solve(IReadOnlyList<MediaMatch> match, double aspect)
        {
            var item = new List<Vector3>(Solving);
            var wall = new List<Vector3>(Solving);
            if (match != null)
                foreach (var p in match)
                {
                    if (!Whole(p)) continue;
                    item.Add(Item(p.item, aspect));
                    wall.Add(Wall(p.wall));
                    if (item.Count == Solving) break;
                }
            return item.Count < Solving ? null : Solve(item, wall);
        }

        public static WorldMatch? Solve(IReadOnlyList<Vector3> item, IReadOnlyList<Vector3> wall)
        {
            int n = Math.Min(item?.Count ?? 0, wall?.Count ?? 0);
            if (n < Solving || Collinear(item) || Collinear(wall)) return null;
            Vector3 ca = Vector3.zero, cb = Vector3.zero;
            for (int i = 0; i < n; i++) { ca += item[i]; cb += wall[i]; }
            ca /= n;
            cb /= n;
            var s = new double[3, 3];
            double aa = 0;
            for (int i = 0; i < n; i++)
            {
                Vector3 a = item[i] - ca, b = wall[i] - cb;
                aa += a.sqrMagnitude;
                for (int r = 0; r < 3; r++)
                    for (int c = 0; c < 3; c++) s[r, c] += a[r] * b[c];
            }
            if (aa < Flat) return null;
            var q = Largest(Horn(s));
            var turn = new Quaternion((float)q[1], (float)q[2], (float)q[3], (float)q[0]).normalized;
            double ab = 0;
            for (int i = 0; i < n; i++) ab += Vector3.Dot(wall[i] - cb, turn * (item[i] - ca));
            float scale = (float)(ab / aa);
            if (scale <= 0) return null;
            return new WorldMatch(cb - turn * (ca * scale), turn, scale);
        }

        public static double? ErrorCm(IReadOnlyList<MediaMatch> match, double aspect)
        {
            if (Count(match) < AtMost) return null;
            var m = Solve(match, aspect);
            if (m == null) return null;
            int seen = 0;
            foreach (var p in match)
            {
                if (!Whole(p) || ++seen <= Solving) continue;
                return Vector3.Distance(m.Value.Apply(Item(p.item, aspect)), Wall(p.wall)) * 100.0;
            }
            return null;
        }

        public static Vector3[] Corners(WorldMatch m, double aspect, Bounds? model = null)
        {
            if (model is Bounds b)
            {
                Vector3 lo = b.min, hi = b.max;
                return new[] { m.Apply(new Vector3(lo.x, hi.y, hi.z)), m.Apply(new Vector3(hi.x, hi.y, hi.z)), m.Apply(new Vector3(hi.x, lo.y, hi.z)), m.Apply(new Vector3(lo.x, lo.y, hi.z)) };
            }
            float h = (float)aspect;
            return new[] { m.Apply(new Vector3(0, 0, 0)), m.Apply(new Vector3(1, 0, 0)), m.Apply(new Vector3(1, -h, 0)), m.Apply(new Vector3(0, -h, 0)) };
        }

        public static Vector3 Centre(WorldMatch m, double aspect, Bounds? model = null)
        {
            var c = Corners(m, aspect, model);
            return (c[0] + c[2]) / 2f;
        }

        public static Vector2 SizeM(WorldMatch m, double aspect, Bounds? model = null) =>
            model is Bounds b ? new Vector2(b.size.x * m.Scale, b.size.y * m.Scale) : new Vector2(m.Scale, (float)(m.Scale * aspect));

        public static List<MediaMatch> PicturePairs(WorldMatch m, double aspect)
        {
            var pairs = new List<MediaMatch>(Solving);
            foreach (var uv in new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1) })
                pairs.Add(Pair(new[] { uv.x, uv.y }, m.Apply(Item(new[] { uv.x, uv.y }, aspect))));
            return pairs;
        }

        public static List<MediaMatch> ModelPairs(WorldMatch m, Bounds box)
        {
            var pairs = new List<MediaMatch>(Solving);
            Vector3 lo = box.min, hi = box.max;
            foreach (var p in new[] { lo, new Vector3(hi.x, lo.y, lo.z), new Vector3(lo.x, lo.y, hi.z) })
                pairs.Add(Pair(new[] { p.x, p.y, p.z }, m.Apply(p)));
            return pairs;
        }

        public static WorldMatch? Box(POIData place, WallPlaneData plane, double aspect, Bounds? model = null)
        {
            if (place?.regions == null || place.regions.Count == 0) return null;
            double cmPerUnit = plane != null && plane.cm_per_unit > 0 ? plane.cm_per_unit : 1.0;
            var points = new List<WallPoint>();
            foreach (var shape in place.regions)
            {
                if (shape?.knots == null || shape.type == "point") continue;
                if (!string.IsNullOrEmpty(shape.role) && shape.role != "outline") continue;
                foreach (var k in shape.knots) if (k != null) points.Add(new WallPoint(k.x, k.y));
            }
            if (points.Count < 2) return null;
            var b = WallShapeRule.Box(points);
            double w = (b.X1 - b.X0) * cmPerUnit / 100.0, h = (b.Y1 - b.Y0) * cmPerUnit / 100.0;
            double cx = (b.X0 + b.X1) / 2 * cmPerUnit / 100.0, cy = -(b.Y0 + b.Y1) / 2 * cmPerUnit / 100.0;
            if (w <= 0 || h <= 0) return null;
            if (model is Bounds m)
            {
                if (m.size.x <= 0 || m.size.y <= 0) return null;
                float s = (float)Math.Min(w / m.size.x, h / m.size.y);
                var front = new Vector3(m.center.x, m.center.y, m.max.z);
                return new WorldMatch(new Vector3((float)cx, (float)cy, 0f) - front * s, Quaternion.identity, s);
            }
            if (aspect <= 0) return null;
            double scale = Math.Min(w, h / aspect);
            return new WorldMatch(new Vector3((float)(cx - scale / 2), (float)(cy + scale * aspect / 2), 0f), Quaternion.identity, (float)scale);
        }

        private static MediaMatch Pair(float[] item, Vector3 wall) => new() { item = item, wall = new[] { wall.x, wall.y, wall.z } };

        private static bool Collinear(IReadOnlyList<Vector3> p)
        {
            Vector3 e = p[1] - p[0], f = p[2] - p[0];
            return Vector3.Cross(e, f).sqrMagnitude <= Flat * Math.Max(1e-12, e.sqrMagnitude * f.sqrMagnitude);
        }

        private static double[,] Horn(double[,] s)
        {
            double xx = s[0, 0], xy = s[0, 1], xz = s[0, 2], yx = s[1, 0], yy = s[1, 1], yz = s[1, 2], zx = s[2, 0], zy = s[2, 1], zz = s[2, 2];
            return new[,]
            {
                { xx + yy + zz, yz - zy, zx - xz, xy - yx },
                { yz - zy, xx - yy - zz, xy + yx, zx + xz },
                { zx - xz, xy + yx, -xx + yy - zz, yz + zy },
                { xy - yx, zx + xz, yz + zy, -xx - yy + zz },
            };
        }

        private static double[] Largest(double[,] a)
        {
            const int n = 4;
            var v = new double[n, n];
            for (int i = 0; i < n; i++) v[i, i] = 1;
            for (int sweep = 0; sweep < 50; sweep++)
            {
                double off = 0;
                for (int p = 0; p < n; p++)
                    for (int q = p + 1; q < n; q++) off += a[p, q] * a[p, q];
                if (off < 1e-24) break;
                for (int p = 0; p < n; p++)
                    for (int q = p + 1; q < n; q++)
                    {
                        if (Math.Abs(a[p, q]) < 1e-30) continue;
                        double theta = (a[q, q] - a[p, p]) / (2 * a[p, q]);
                        double t = Math.Sign(theta == 0 ? 1 : theta) / (Math.Abs(theta) + Math.Sqrt(theta * theta + 1));
                        double c = 1 / Math.Sqrt(t * t + 1), sn = t * c;
                        for (int k = 0; k < n; k++)
                        {
                            double akp = a[k, p], akq = a[k, q];
                            a[k, p] = c * akp - sn * akq;
                            a[k, q] = sn * akp + c * akq;
                        }
                        for (int k = 0; k < n; k++)
                        {
                            double apk = a[p, k], aqk = a[q, k];
                            a[p, k] = c * apk - sn * aqk;
                            a[q, k] = sn * apk + c * aqk;
                        }
                        for (int k = 0; k < n; k++)
                        {
                            double vkp = v[k, p], vkq = v[k, q];
                            v[k, p] = c * vkp - sn * vkq;
                            v[k, q] = sn * vkp + c * vkq;
                        }
                    }
            }
            int best = 0;
            for (int i = 1; i < n; i++) if (a[i, i] > a[best, best]) best = i;
            return new[] { v[0, best], v[1, best], v[2, best], v[3, best] };
        }
    }
}
