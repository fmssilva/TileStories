// The Navigation Bar's drawn shape (_3.3 S4 third round, v5's renderVals; P3a review: a FLUID bump), pure: the ONE path the bar's surface
using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Services
{
    public static class NavBarShapeRule
    {
        public static float SlideSeconds => KitTheme.Number("--ts-duration-navbar-slide");
        public const float HugDegrees = 50f;
        public const float LeaveShare = 0.6f;
        public const float ShoulderEase = 0.55f;

        public enum Op { Move, Line, Cubic, Quad, Close }

        public readonly struct Command
        {
            public readonly Op Op;
            public readonly Vector2 P1, P2, P3;

            public Command(Op op, Vector2 p1 = default, Vector2 p2 = default, Vector2 p3 = default)
            {
                Op = op;
                P1 = p1;
                P2 = p2;
                P3 = p3;
            }

            public Vector2 End => Op == Op.Cubic ? P3 : Op == Op.Quad ? P2 : P1;
        }

        public static float Radius(bool floating, bool raised, float height, float raisedRadius) =>
            !floating ? 0f : raised ? Mathf.Min(raisedRadius, height * 0.5f) : height * 0.5f;

        public static float BumpX(float centre, float width, float discRadius) =>
            width < discRadius * 2f ? width * 0.5f : Mathf.Clamp(centre, discRadius, width - discRadius);

        public static float CradleX(float centre, float width, float crest, float corner, float gap)
        {
            float margin = Mathf.Max(0f, crest) + Mathf.Max(0f, corner) * CornerKeep + Mathf.Max(0f, gap);
            return width < margin * 2f ? width * 0.5f : Mathf.Clamp(centre, margin, width - margin);
        }

        public const float CornerKeep = 0.55f;
        public const float CornerRoom = 0.8f;

        public static float BellHeight(float discRadius) => Mathf.Max(0f, discRadius);

        public static float EdgeRise(float depth, float discRadius, float gap)
        {
            float d = float.IsNaN(depth) ? 1f : Mathf.Clamp(depth, -1f, 1f);
            return d >= 0f ? d * BellHeight(discRadius) : d * (BellHeight(discRadius) + Mathf.Max(0f, gap)) - Sink(d, discRadius);
        }

        public const float CradleSink = 0.09f;

        public static float Sink(float depth, float discRadius) =>
            float.IsNaN(depth) || depth >= 0f ? 0f : Mathf.Min(1f, -depth) * CradleSink * Mathf.Max(0f, discRadius);

        public static float CrestRadius(float rise, float discRadius, float gap) =>
            rise >= 0f ? Mathf.Max(0f, discRadius) : Mathf.Max(0f, discRadius) + Mathf.Max(0f, gap);

        public static float DiscTop(float room, float bump) => room - bump;

        public static float LeaveAngle(float bump, float discRadius)
        {
            if (!(bump > 0f) || !(discRadius > 0f)) return 0f;
            float shallow = Mathf.Acos(Mathf.Clamp(1f - LeaveShare * bump / discRadius, -1f, 1f));
            return Mathf.Min(HugDegrees * Mathf.Deg2Rad, shallow);
        }

        public readonly struct Bump
        {
            public readonly float X, Rise, Crest;

            public Bump(float x, float rise, float crest)
            {
                X = x;
                Rise = rise;
                Crest = crest;
            }
        }

        public static List<Command> Path(float width, float height, float room, float radius, float bump, float bumpHalf, float bumpX, float discRadius) =>
            Path(width, height, room, radius, new[] { new Bump(bumpX, bump, discRadius) }, bumpHalf);

        public static List<Command> Path(float width, float height, float room, float radius, IReadOnlyList<Bump> bumps, float bumpHalf)
        {
            float a = room, b = room + height, r = Mathf.Clamp(radius, 0f, height * 0.5f);
            var path = new List<Command>();
            var shown = new List<Bump>();
            if (bumps != null)
                foreach (var one in bumps)
                    if (Mathf.Abs(one.Rise) > 0f && one.Crest > 0f) shown.Add(one);
            shown.Sort((x, y) => x.X.CompareTo(y.X));
            if (shown.Count == 0)
            {
                path.Add(new Command(Op.Move, new Vector2(0f, a + r)));
                path.Add(new Command(Op.Quad, new Vector2(0f, a), new Vector2(r, a)));
                path.Add(new Command(Op.Line, new Vector2(width - r, a)));
                path.Add(new Command(Op.Quad, new Vector2(width, a), new Vector2(width, a + r)));
                CloseBelow(path, width, a, b, r, r, r);
                return path;
            }

            int n = shown.Count;
            var leaveL = new Vector2[n];
            var leaveR = new Vector2[n];
            var peak = new Vector2[n];
            var sin = new float[n];
            var cos = new float[n];
            var k = new float[n];
            var reach = new float[n];
            for (int i = 0; i < n; i++)
            {
                float bump = Mathf.Abs(shown[i].Rise), R = shown[i].Crest, bx = shown[i].X, top = a - bump, phi = LeaveAngle(bump, R);
                sin[i] = Mathf.Sin(phi);
                cos[i] = Mathf.Cos(phi);
                k[i] = 4f / 3f * Mathf.Tan(phi * 0.25f) * R;
                peak[i] = new Vector2(bx, top);
                float leaveY = top + R * (1f - cos[i]);
                leaveL[i] = new Vector2(bx - R * sin[i], leaveY);
                leaveR[i] = new Vector2(bx + R * sin[i], leaveY);
                reach[i] = sin[i] > 0f ? (a - leaveY) / sin[i] : 0f;
            }
            var lefts = new Side[n];
            var rights = new Side[n];
            for (int i = 0; i < n; i++)
            {
                float wanted = bumpHalf - shown[i].Crest * sin[i];
                float roomL = i == 0 ? leaveL[i].x : Mathf.Max(0f, (leaveL[i].x - leaveR[i - 1].x) * 0.5f);
                float roomR = i == n - 1 ? width - leaveR[i].x : Mathf.Max(0f, (leaveL[i + 1].x - leaveR[i].x) * 0.5f);
                lefts[i] = Shoulder(roomL, wanted, i == 0 ? r : 0f, reach[i], cos[i]);
                rights[i] = Shoulder(roomR, wanted, i == n - 1 ? r : 0f, reach[i], cos[i]);
            }

            path.Add(new Command(Op.Move, new Vector2(0f, a + lefts[0].Corner)));
            path.Add(new Command(Op.Quad, new Vector2(0f, a), new Vector2(lefts[0].Corner, a)));
            float at = lefts[0].Corner;
            for (int i = 0; i < n; i++)
            {
                var left = lefts[i];
                var right = rights[i];
                var footL = new Vector2(leaveL[i].x - left.Span, a);
                if (footL.x - at > 1e-3f) path.Add(new Command(Op.Line, footL));
                int edgeFrom = path.Count;
                path.Add(new Command(Op.Cubic, footL + new Vector2(left.Handle, 0f), leaveL[i] + left.Reach * new Vector2(-cos[i], sin[i]), leaveL[i]));
                path.Add(new Command(Op.Cubic, leaveL[i] + k[i] * new Vector2(cos[i], -sin[i]), peak[i] - new Vector2(k[i], 0f), peak[i]));
                path.Add(new Command(Op.Cubic, peak[i] + new Vector2(k[i], 0f), leaveR[i] - k[i] * new Vector2(cos[i], sin[i]), leaveR[i]));
                var footR = new Vector2(leaveR[i].x + right.Span, a);
                path.Add(new Command(Op.Cubic, leaveR[i] + right.Reach * new Vector2(cos[i], sin[i]), footR - new Vector2(right.Handle, 0f), footR));
                if (shown[i].Rise < 0f)
                {
                    Vector2 Down(Vector2 p) => new(p.x, 2f * a - p.y);
                    for (int j = edgeFrom; j < path.Count; j++)
                        path[j] = new Command(path[j].Op, Down(path[j].P1), Down(path[j].P2), Down(path[j].P3));
                }
                at = footR.x;
            }
            float rightCorner = rights[n - 1].Corner;
            if (width - rightCorner - at > 1e-3f) path.Add(new Command(Op.Line, new Vector2(width - rightCorner, a)));
            path.Add(new Command(Op.Quad, new Vector2(width, a), new Vector2(width, a + rightCorner)));
            CloseBelow(path, width, a, b, r, lefts[0].Corner, rightCorner);
            return path;
        }

        public static float[] EdgeProfile(IReadOnlyList<Command> path, float room, float width, float step)
        {
            int count = step > 0f && width > 0f ? Mathf.CeilToInt(width / step) + 1 : 0;
            var offsets = new float[count];
            var points = new List<Vector2>();
            var from = Vector2.zero;
            foreach (var c in path)
            {
                if (c.Op == Op.Cubic)
                    for (int s = 0; s <= 16; s++)
                    {
                        float t = s / 16f, u = 1f - t;
                        points.Add(u * u * u * from + 3f * u * u * t * c.P1 + 3f * u * t * t * c.P2 + t * t * t * c.P3);
                    }
                if (c.Op != Op.Close) from = c.End;
            }
            for (int i = 0; i < count; i++)
            {
                float x = i * step;
                for (int p = 1; p < points.Count; p++)
                {
                    Vector2 p0 = points[p - 1], p1 = points[p];
                    if (p1.x <= p0.x || x < p0.x || x > p1.x) continue;
                    offsets[i] = Mathf.Lerp(p0.y, p1.y, (x - p0.x) / (p1.x - p0.x)) - room;
                    break;
                }
            }
            return offsets;
        }

        private readonly struct Side
        {
            public readonly float Span, Handle, Reach, Corner;

            public Side(float span, float handle, float reach, float corner)
            {
                Span = span;
                Handle = handle;
                Reach = reach;
                Corner = corner;
            }
        }

        private static Side Shoulder(float room, float wanted, float radius, float reach, float cos)
        {
            float least = reach * cos;
            float floor = Mathf.Min(radius * CornerKeep, room * CornerRoom);
            float corner = room - radius >= least ? radius : Mathf.Clamp(room - least, floor, radius);
            float span = Mathf.Max(0f, Mathf.Min(wanted, room - corner));
            float reachHere = cos > 0f ? Mathf.Min(reach, 0.5f * span / cos) : reach;
            float handle = Mathf.Max(0f, span - reachHere * cos) * ShoulderEase;
            return new Side(span, handle, reachHere, corner);
        }

        private static void CloseBelow(List<Command> path, float width, float a, float b, float r, float leftCorner, float rightCorner)
        {
            if (b - r > a + rightCorner + 1e-3f) path.Add(new Command(Op.Line, new Vector2(width, b - r)));
            path.Add(new Command(Op.Quad, new Vector2(width, b), new Vector2(width - r, b)));
            path.Add(new Command(Op.Line, new Vector2(r, b)));
            path.Add(new Command(Op.Quad, new Vector2(0f, b), new Vector2(0f, b - r)));
            if (b - r > a + leftCorner + 1e-3f) path.Add(new Command(Op.Line, new Vector2(0f, a + leftCorner)));
            path.Add(new Command(Op.Close));
        }

        public static List<Command> Mirror(List<Command> path, float boxHeight)
        {
            Vector2 Flip(Vector2 p) => new(p.x, boxHeight - p.y);
            var mirrored = new List<Command>(path.Count);
            foreach (var c in path) mirrored.Add(new Command(c.Op, Flip(c.P1), Flip(c.P2), Flip(c.P3)));
            return mirrored;
        }

        public static float Slide(float t)
        {
            if (t <= 0f) return 0f;
            if (t >= 1f) return 1f;
            const float x1 = 0.3f, y1 = 1.4f, x2 = 0.5f, y2 = 1f;
            float lo = 0f, hi = 1f, s = t;
            for (int i = 0; i < 32; i++)
            {
                s = (lo + hi) * 0.5f;
                if (Bezier(x1, x2, s) < t) lo = s;
                else hi = s;
            }
            return Bezier(y1, y2, s);
        }

        private static float Bezier(float p1, float p2, float s)
        {
            float u = 1f - s;
            return 3f * u * u * s * p1 + 3f * u * s * s * p2 + s * s * s;
        }
    }
}
