using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Services
{
    // The Navigation Bar's drawn shape (_3.3 S4 third round, v5's renderVals; P3a review: a FLUID bump), pure: the ONE path the bar's surface
    // paints, and the motion its raised bump slides with.
    //   - Path: the bar's outline in its own box (x right, y down, panel units): a rounded rectangle whose top edge (at y = room) rises into one
    //     smooth bell centred on the chosen group's disc. The bell's height comes from the disc (BellHeight: the disc's centre on the flat
    //     edge, a fish-eye bell); its crest IS the disc's top arc (its peak exactly at the disc's top, no band of bar above it), hugging the
    //     disc's outline to HugDegrees each side, then it lands on the edge in a wide soft shoulder. Every join is tangent-continuous (C1).
    //     A bump of 0 is the flat edge, so one path draws every indicator; a negative one is a cradle (Deformation below 0: EdgeRise), the
    //     bell mirrored about the flat edge. At Top the path is mirrored in its box (Mirror): the bell hangs down
    //   - Radius: a floating bar's corner (a stadium, or v5's smaller corner under Raised so the bell has a straight edge to rise from)
    //   - BumpX: the bell's centre = the disc's, only held so the disc stays inside the bar; near a side the shoulder narrows into the top corner
    //     (the corner gives way only when the shoulder has no room left), so the first and last groups stay smooth
    //   - Slide: v5's cubic-bezier(.3, 1.4, .5, 1) over SlideSeconds -- the bump passes its target a little and settles back
    public static class NavBarShapeRule
    {
        // How long the bump (and the disc riding it) takes to slide to the next group
        public static float SlideSeconds => KitTheme.Number("--ts-duration-navbar-slide");
        // How far down the disc's outline the crest hugs it, each side of its top (P3b review: the developer's red line, ~50 deg)
        public const float HugDegrees = 50f;
        // A bell shallower than the hug (a small disc's): the crest follows the arc down this share of the bell, so a shoulder is left
        public const float LeaveShare = 0.6f;
        // How far the shoulder's foot handle reaches back along the edge, as a share of the room it has: the softness of the landing
        public const float ShoulderEase = 0.55f;

        public enum Op { Move, Line, Cubic, Quad, Close }

        // One step of the path: Move / Line to P1; Quad through control P1 to P2; Cubic through P1, P2 to P3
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

            // Where the step ends (Close: nowhere new)
            public Vector2 End => Op == Op.Cubic ? P3 : Op == Op.Quad ? P2 : P1;
        }

        // The corner of a bar: none at full width; floating, a stadium (half its height) -- or `raisedRadius` under Raised
        public static float Radius(bool floating, bool raised, float height, float raisedRadius) =>
            !floating ? 0f : raised ? Mathf.Min(raisedRadius, height * 0.5f) : height * 0.5f;

        // The bell's centre for a disc centred at `centre`: the disc's own, held so the disc stays inside the bar
        public static float BumpX(float centre, float width, float discRadius) =>
            width < discRadius * 2f ? width * 0.5f : Mathf.Clamp(centre, discRadius, width - discRadius);

        // How high the bell rises above the flat edge: the disc's radius -- the disc's centre sits on the edge, so the bell is as deep as the
        // disc drawn (never a fixed number that leaves the disc standing above a shallow bell)
        public static float BellHeight(float discRadius) => Mathf.Max(0f, discRadius);

        // Deformation (TsNavBar.AppDepth, App tab 1.2.4), -1..+1: how far the edge rises at the disc -- above 0 a bell `depth` of the disc's radius high
        // (+1: its peak the disc's top), 0 the flat edge, below 0 a CRADLE dipping |depth| of (radius + gap) under the edge (-1: concentric
        // with the disc, `gap` round it). Over a bell the disc's centre stays on the flat edge; in a cradle it sinks Sink under it (NB-101:
        // CradleSink of its radius, measured on the mockups) and the trough with it, concentric
        public static float EdgeRise(float depth, float discRadius, float gap)
        {
            float d = float.IsNaN(depth) ? 1f : Mathf.Clamp(depth, -1f, 1f);
            return d >= 0f ? d * BellHeight(discRadius) : d * (BellHeight(discRadius) + Mathf.Max(0f, gap)) - Sink(d, discRadius);
        }

        public const float CradleSink = 0.09f;

        public static float Sink(float depth, float discRadius) =>
            float.IsNaN(depth) || depth >= 0f ? 0f : Mathf.Min(1f, -depth) * CradleSink * Mathf.Max(0f, discRadius);

        // The arc the bell's crest follows (a rise above 0: the disc's own outline) or the cradle's trough (below 0: the disc's outline grown
        // by the gap)
        public static float CrestRadius(float rise, float discRadius, float gap) =>
            rise >= 0f ? Mathf.Max(0f, discRadius) : Mathf.Max(0f, discRadius) + Mathf.Max(0f, gap);

        // The raised disc's top in the bar's box (bottom bar: y down from the box's top, the edge at `room`): the bell's peak
        public static float DiscTop(float room, float bump) => room - bump;

        // The angle (radians, from the top of the disc) where the bell leaves the disc's arc for its shoulder: HugDegrees, or less when the
        // bell is too shallow to fall below that point (then LeaveShare of its height)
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

        // The outline of a bar `width` x `height` whose top edge sits `room` down its box, corners `radius`, a bell `bump` high and `bumpHalf`
        // half wide whose crest is an arc of `discRadius` centred at bumpX (CrestRadius); a NEGATIVE bump is a cradle -- the same bell mirrored
        // about the flat edge, dipping into the bar (its shoulders and every join as smooth as the bell's)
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
                // - a flat edge: the rounded rectangle alone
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
                // - the crest: the disc's arc from its top down to the leave angle, each side one cubic (handle 4/3 tan(phi / 4) R)
                k[i] = 4f / 3f * Mathf.Tan(phi * 0.25f) * R;
                peak[i] = new Vector2(bx, top);
                float leaveY = top + R * (1f - cos[i]);
                leaveL[i] = new Vector2(bx - R * sin[i], leaveY);
                leaveR[i] = new Vector2(bx + R * sin[i], leaveY);
                // - the shoulder leaves along the arc's tangent; its handle reaches down to the edge's height, so it lands flat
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
                // - a cradle: those four pieces mirrored about the flat edge (y = a): the bell turned into a dip, its feet still on the edge
                if (shown[i].Rise < 0f)
                {
                    Vector2 Down(Vector2 p) => new(p.x, 2f * a - p.y);
                    for (int j = edgeFrom; j < path.Count; j++)
                        path[j] = new Command(path[j].Op, Down(path[j].P1), Down(path[j].P2), Down(path[j].P3));
                }
                at = footR.x;
            }
            // - the edge on to the right corner, the corner, then the rest of the bar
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

        // One side's shoulder: its span from the leave point to its foot, the foot's handle, the leave handle's length and that side's top corner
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

        // `room`: from the leave point to the bar's side; `wanted`: the shoulder's own span; `radius`: the corner's own
        private static Side Shoulder(float room, float wanted, float radius, float reach, float cos)
        {
            // - the least span that keeps the shoulder monotone: its leave handle's own horizontal reach
            float least = reach * cos;
            // - the corner keeps its radius while the shoulder still fits beside it; past that it gives way, never the shoulder's smoothness --
            //   down to half the room at most, so a disc against the side keeps a round corner (never a point) and a short shoulder
            float corner = room - radius >= least ? radius : Mathf.Clamp(room - least, Mathf.Min(radius, room * 0.5f), radius);
            float span = Mathf.Max(0f, Mathf.Min(wanted, room - corner));
            // - a disc almost at the side: the leave handle shortens to half the room (still along the arc's tangent), so the foot keeps a
            //   handle of its own and lands flat -- a short shoulder, never a kink
            float reachHere = cos > 0f ? Mathf.Min(reach, 0.5f * span / cos) : reach;
            float handle = Mathf.Max(0f, span - reachHere * cos) * ShoulderEase;
            return new Side(span, handle, reachHere, corner);
        }

        // The bar's right side down, its foot and its left side up to where the path began
        private static void CloseBelow(List<Command> path, float width, float a, float b, float r, float leftCorner, float rightCorner)
        {
            if (b - r > a + rightCorner + 1e-3f) path.Add(new Command(Op.Line, new Vector2(width, b - r)));
            path.Add(new Command(Op.Quad, new Vector2(width, b), new Vector2(width - r, b)));
            path.Add(new Command(Op.Line, new Vector2(r, b)));
            path.Add(new Command(Op.Quad, new Vector2(0f, b), new Vector2(0f, b - r)));
            if (b - r > a + leftCorner + 1e-3f) path.Add(new Command(Op.Line, new Vector2(0f, a + leftCorner)));
            path.Add(new Command(Op.Close));
        }

        // The same path upside down in a box `boxHeight` tall (the bar at Top: its bell hangs below its foot)
        public static List<Command> Mirror(List<Command> path, float boxHeight)
        {
            Vector2 Flip(Vector2 p) => new(p.x, boxHeight - p.y);
            var mirrored = new List<Command>(path.Count);
            foreach (var c in path) mirrored.Add(new Command(c.Op, Flip(c.P1), Flip(c.P2), Flip(c.P3)));
            return mirrored;
        }

        // Where the slide is at `t` (0 = its start, 1 = its end; values past 1 lie beyond the target): v5's cubic-bezier(.3, 1.4, .5, 1)
        public static float Slide(float t)
        {
            if (t <= 0f) return 0f;
            if (t >= 1f) return 1f;
            const float x1 = 0.3f, y1 = 1.4f, x2 = 0.5f, y2 = 1f;
            // - the curve's x is monotone (both x controls in 0..1): find the parameter whose x is t by bisection, then read its y
            float lo = 0f, hi = 1f, s = t;
            for (int i = 0; i < 32; i++)
            {
                s = (lo + hi) * 0.5f;
                if (Bezier(x1, x2, s) < t) lo = s;
                else hi = s;
            }
            return Bezier(y1, y2, s);
        }

        // One coordinate of a cubic bezier from (0,0) to (1,1) with controls p1, p2, at parameter s
        private static float Bezier(float p1, float p2, float s)
        {
            float u = 1f - s;
            return 3f * u * u * s * p1 + 3f * u * s * s * p2 + s * s * s;
        }
    }
}
