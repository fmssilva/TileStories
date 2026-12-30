// The glass glints of the V8 page (AT-236/238/239) as pure geometry.
// The lit line inside the top edge, the streak, the corner star, the low streak, a disc's star, Playful's shine strokes (never on a pill under
// 44 pt: U-KIT-FIX-C). Level 2 (AT-274): the light line fades along its stops, a disc wears the 10 o'clock arc, a state's halo a lit line.
// The light line is a curved glint (U-KIT-ONE-LOOK, 29 Dec): it runs along the part's top edge inset by its gap, bending down into the rounded
// corners (TopAt), never a straight bar across a pill.
using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Services
{
    public enum GlintForm { None, Panel, Button, Disc }

    public struct GlintSpec
    {
        public float Line, LineInset, LineY, LineWidth, Points, Streak, Star, HaloSize;
        public Vector2[] Fade;
        public float ArcWidth, ArcX, ArcY, ArcW, ArcH, ArcTurn, ArcAlpha;
        public float StateLine, StateInset, StateGlow, StatePool, StatePoolDrop, StatePoolInset, StatePoolAlpha;
        public bool Buttons, LowOnTop;
        public Color Glint, Halo, Stroke;
    }

    public struct GlintBlob
    {
        public Vector2 Centre;
        public float Rx, Ry, Angle, Alpha;
        public float[] Stops;
    }

    public struct GlintLine
    {
        public float X0, X1, Y, Alpha, Width;
        public Vector2[] Fade;
    }

    public struct GlintArc
    {
        public Rect Box;
        public float Turn, Alpha, Width;
    }

    public struct GlintState
    {
        public GlintLine Line;
        public float Glow;
        public GlintBlob Pool;
    }

    public struct GlintStroke
    {
        public Vector2 At;
        public float Scale;
    }

    public sealed class GlintShape
    {
        public readonly List<GlintLine> Lines = new();
        public readonly List<GlintBlob> Blobs = new();
        public readonly List<GlintStroke> Strokes = new();
        public readonly List<GlintArc> Arcs = new();
        public GlintState? State;
    }

    public static class GlintRule
    {
        public static readonly float[] StreakStops = { 0f, 1f, 0.22f, 0.75f, 0.70f, 0f };
        public static readonly float[] StarStops = { 0f, 1f, 0.18f, 0.7f, 0.60f, 0f };
        public static readonly float[] DiagonalStops = { 0f, 0.95f, 0.70f, 0f };
        public static readonly float[] PoolStops = { 0f, 1f, 1f, 0f };
        private const float Root2 = 1.41421356f;

        public static GlintShape Place(GlintForm form, float w, float h, float r, GlintSpec spec)
        {
            var shape = new GlintShape();
            if (form == GlintForm.None || w < 1f || h < 1f) return shape;
            if (form != GlintForm.Disc && spec.Line > 0f)
                shape.Lines.Add(new GlintLine { X0 = w * spec.LineInset, X1 = w * (1f - spec.LineInset), Y = spec.LineY, Alpha = spec.Line, Width = spec.LineWidth, Fade = spec.Fade });
            if (form == GlintForm.Disc && spec.ArcWidth > 0f && spec.ArcAlpha > 0f)
                shape.Arcs.Add(new GlintArc { Box = new Rect(w * spec.ArcX, h * spec.ArcY, w * spec.ArcW, h * spec.ArcH), Turn = spec.ArcTurn, Alpha = spec.ArcAlpha, Width = spec.ArcWidth });
            bool points = spec.Points > 0f && (form != GlintForm.Button || spec.Buttons);
            if (points && form == GlintForm.Disc && w >= 30f)
                Corner(shape, new Vector2(w * 0.12f + 6f, h * 0.12f + 6f), spec, spec.Points * (w > 40f ? 1f : 0.75f), -90f);
            else if (points && form != GlintForm.Disc)
            {
                float length = Mathf.Min(64f, w * 0.28f);
                Streak(shape, new Vector2(r * 0.9f + w * 0.06f + length / 2f, 0f), length, spec, 1f);
                Corner(shape, new Vector2(w - (r * 0.29f - 4f) - 6f, r * 0.29f - 6f + 6f), spec, spec.Points, 0f);
                if (h > 200f) Streak(shape, new Vector2(w - (r + 30f) - 20f, spec.LowOnTop ? 0f : h), 40f, spec, 0.55f);
            }
            if (spec.Stroke.a > 0f && (form != GlintForm.Button || spec.Buttons) && w >= 44f && (form == GlintForm.Disc || r < h / 2f - 1f || h >= 44f))
            {
                bool disc = form == GlintForm.Disc;
                shape.Strokes.Add(new GlintStroke
                {
                    At = disc ? new Vector2(w * 0.17f, h * 0.15f) : new Vector2(Mathf.Max(6f, r * 0.22f), Mathf.Max(4f, r * 0.18f)),
                    Scale = disc ? Mathf.Max(0.45f, w / 90f) : 0.7f,
                });
            }
            return shape;
        }

        private static void Streak(GlintShape shape, Vector2 centre, float length, GlintSpec spec, float alpha)
        {
            float k = spec.Points;
            shape.Blobs.Add(new GlintBlob { Centre = centre, Rx = length / 2f * Root2 * k, Ry = spec.Streak / 2f * Root2 * k, Alpha = alpha, Stops = StreakStops });
            shape.Blobs.Add(Star(centre, spec.Star * k, alpha));
        }

        private static void Corner(GlintShape shape, Vector2 centre, GlintSpec spec, float k, float angle)
        {
            shape.Blobs.Add(new GlintBlob { Centre = centre, Rx = 13f * Root2 * k, Ry = 1f * Root2 * k, Angle = 45f + angle, Alpha = 1f, Stops = DiagonalStops });
            shape.Blobs.Add(Star(centre, spec.Star * k, 1f));
        }

        private static GlintBlob Star(Vector2 centre, float size, float alpha) =>
            new() { Centre = centre, Rx = size / 2f * Root2, Ry = size / 2f * Root2, Alpha = alpha, Stops = StarStops };

        public static float AlphaAt(GlintBlob b, float d)
        {
            var s = b.Stops;
            if (d <= s[0]) return s[1] * b.Alpha;
            for (int i = 2; i < s.Length; i += 2)
                if (d <= s[i]) return Mathf.Lerp(s[i - 1], s[i + 1], (d - s[i - 2]) / (s[i] - s[i - 2])) * b.Alpha;
            return s[s.Length - 1] * b.Alpha;
        }

        public static float TopAt(RRect edge, float x)
        {
            x = Mathf.Clamp(x, edge.X, edge.X + edge.W);
            float dx = x < edge.X + edge.Tl ? edge.X + edge.Tl - x : x > edge.X + edge.W - edge.Tr ? x - (edge.X + edge.W - edge.Tr) : 0f;
            float r = x < edge.X + edge.W / 2f ? edge.Tl : edge.Tr;
            return dx <= 0f ? edge.Y : edge.Y + r - Mathf.Sqrt(Mathf.Max(0f, r * r - dx * dx));
        }

        public static RRect GlintEdge(float w, float h, float tl, float tr, GlintLine line)
        {
            float inset = Mathf.Max(0f, line.Y) + Mathf.Max(0.5f, line.Width) / 2f;
            return new RRect(inset, inset, w - 2f * inset, h - 2f * inset, tl - inset, tr - inset, 0f, 0f);
        }

        public static float LineAlphaAt(GlintLine l, float x)
        {
            float t = (x - l.X0) / Mathf.Max(0.01f, l.X1 - l.X0);
            if (t < 0f || t > 1f) return 0f;
            return l.Alpha * StopAt(l.Fade, t);
        }

        public static float StopAt(Vector2[] stops, float t)
        {
            if (stops == null || stops.Length == 0) return 1f;
            if (t <= stops[0].x) return stops[0].y;
            for (int i = 1; i < stops.Length; i++)
                if (t <= stops[i].x) return Mathf.Lerp(stops[i - 1].y, stops[i].y, (t - stops[i - 1].x) / Mathf.Max(1e-4f, stops[i].x - stops[i - 1].x));
            return stops[stops.Length - 1].y;
        }

        public static GlintState? State(float w, float h, GlintSpec spec)
        {
            if (spec.StateLine <= 0f || w < 1f || h < 1f) return null;
            var line = new GlintLine { X0 = w * spec.StateInset, X1 = w * (1f - spec.StateInset), Y = h - spec.StateLine / 2f, Alpha = 1f, Width = spec.StateLine };
            float poolH = spec.StatePool;
            var pool = new GlintBlob
            {
                Centre = new Vector2(w / 2f, h + spec.StatePoolDrop - poolH / 2f),
                Rx = w * (1f - 2f * spec.StatePoolInset) / 2f, Ry = poolH / 2f, Alpha = spec.StatePoolAlpha, Stops = PoolStops,
            };
            return new GlintState { Line = line, Glow = spec.StateGlow, Pool = pool };
        }
    }
}
