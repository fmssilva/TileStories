// The glass glints of the decided V8 page (AT-236/238/239) as pure geometry: the lit line inside the top edge, the streak on the top edge,
// the corner star, the low streak of a tall panel, a disc's star at 10 o'clock and Playful's two hand-drawn shine strokes.
// Positions and sizes are the page's (design_examples/glass_panels/v8_mock/mock.html, glints() and hands()); TsGlint paints them.
using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Services
{
    public enum GlintForm { None, Panel, Button, Disc }

    public struct GlintSpec
    {
        public float Line, LineInset, LineY, LineWidth, Points, Streak, Star, HaloSize;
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
        // Width: 1 = the crisp lit line; more = a soft band that far tall, brightest at its middle (AT-254: the light spread, not a point)
        public float X0, X1, Y, Alpha, Width;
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
    }

    public static class GlintRule
    {
        public static readonly float[] StreakStops = { 0f, 1f, 0.22f, 0.75f, 0.70f, 0f };
        public static readonly float[] StarStops = { 0f, 1f, 0.18f, 0.7f, 0.60f, 0f };
        public static readonly float[] DiagonalStops = { 0f, 0.95f, 0.70f, 0f };
        private const float Root2 = 1.41421356f;

        public static GlintShape Place(GlintForm form, float w, float h, float r, GlintSpec spec)
        {
            var shape = new GlintShape();
            if (form == GlintForm.None || w < 1f || h < 1f) return shape;
            if (form != GlintForm.Disc && spec.Line > 0f)
                shape.Lines.Add(new GlintLine { X0 = w * spec.LineInset, X1 = w * (1f - spec.LineInset), Y = spec.LineY, Alpha = spec.Line, Width = Mathf.Max(1f, spec.LineWidth) });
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
            if (spec.Stroke.a > 0f && form != GlintForm.Button && w >= (form == GlintForm.Disc ? 44f : 38f))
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

        public static float LineAlphaAt(GlintLine l, float x)
        {
            float t = (x - l.X0) / Mathf.Max(0.01f, l.X1 - l.X0);
            if (t <= 0f || t >= 1f) return 0f;
            return l.Alpha * (t < 0.3f ? t / 0.3f : t > 0.7f ? (1f - t) / 0.3f : 1f);
        }
    }
}
