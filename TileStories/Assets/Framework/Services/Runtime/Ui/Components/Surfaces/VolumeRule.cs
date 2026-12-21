// Premium's volume as pure geometry: the Lab's shadow lists (--ts-glass-volume, --ts-solid-drop) in, bands of rows out (V7l layer table), each layer's alpha set for Unity's linear blend so its pixel is the Lab's (U-AT5 study).
// KIT-FIX: Warp bends a face's rows to the hand shape on a shared WarpPiece grid (rows share edge vertices, no seams); TopShare maps the top band:
// its content holds the fade to half the knee (TopHold), the tail fades the rest.
using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using TileStories.LookKit;

namespace TileStories.Services
{
    public struct ShadowLayer
    {
        public bool Inset, Graded;
        public float X, Y, Blur, Spread, MidAt;
        public Color Colour, Mid, Bottom;
    }

    public readonly struct RRect
    {
        public readonly float X, Y, W, H, Tl, Tr, Br, Bl;

        public RRect(float x, float y, float w, float h, float tl, float tr, float br, float bl)
        {
            X = x; Y = y; W = w; H = h;
            float cap = Mathf.Max(0f, Mathf.Min(w, h) / 2f);
            Tl = Mathf.Clamp(tl, 0f, cap); Tr = Mathf.Clamp(tr, 0f, cap); Br = Mathf.Clamp(br, 0f, cap); Bl = Mathf.Clamp(bl, 0f, cap);
        }

        public RRect Grow(float e, float dx = 0f, float dy = 0f) =>
            new(X - e + dx, Y - e + dy, W + 2f * e, H + 2f * e, Tl + e, Tr + e, Br + e, Bl + e);

        public bool Has(float y) => W > 0f && H > 0f && y >= Y && y <= Y + H;

        public bool Span(float y, out float x0, out float x1)
        {
            x0 = x1 = 0f;
            if (!Has(y)) return false;
            x0 = X + Inset(y, Tl, Bl);
            x1 = X + W - Inset(y, Tr, Br);
            return x1 > x0;
        }

        private float Inset(float y, float top, float bottom)
        {
            float r, dy;
            if (y < Y + top) { r = top; dy = Y + top - y; }
            else if (y > Y + H - bottom) { r = bottom; dy = y - (Y + H - bottom); }
            else return 0f;
            return r - Mathf.Sqrt(Mathf.Max(0f, r * r - dy * dy));
        }
    }

    public struct VolumeQuad
    {
        public float X0, X1, X0b, X1b, Y0, Y1;
        public Color Top, Bottom;
        public float D0, D1, D2, D3;
    }

    public static class VolumeRule
    {
        public const float Step = 1f;

        public static List<ShadowLayer> Parse(string list)
        {
            try { return ThemeShadowText.Layers(ThemeShadowText.Parse(list)); }
            catch (ArgumentException) { return new List<ShadowLayer>(); }
        }

        public static ShadowLayer OverGround(ShadowLayer s, Color ground)
        {
            s.Colour = Seen(s.Colour, ground);
            if (s.Graded) { s.Bottom = Seen(s.Bottom, ground); s.Mid = Seen(s.Mid, ground); }
            return s;
        }

        public static Color Seen(Color c, Color ground)
        {
            float lc = Lum(c), lg = Lum(ground);
            if (Mathf.Abs(lc - lg) < 1e-4f) return c;
            float lt = Lum(Color.Lerp(ground, c, c.a));
            c.a = Mathf.Clamp01((lt - lg) / (lc - lg));
            return c;
        }

        public static Color At(ShadowLayer s, RRect face, float y)
        {
            if (!s.Graded || face.H <= 0f) return s.Colour;
            float t = Mathf.Clamp01((y - face.Y) / face.H);
            if (s.MidAt <= 0f || s.MidAt >= 1f) return Color.Lerp(s.Colour, s.Bottom, t);
            return t < s.MidAt ? Color.Lerp(s.Colour, s.Mid, t / s.MidAt) : Color.Lerp(s.Mid, s.Bottom, (t - s.MidAt) / (1f - s.MidAt));
        }

        private static float Lum(Color c) => ToneRule.Luminance(c);

        public static List<VolumeQuad> Bands(ShadowLayer s, RRect face, Color? ground = null)
        {
            var quads = new List<VolumeQuad>();
            if (s.Inset) InsetBands(s, face, quads);
            else OuterBands(s, face, quads, ground);
            return quads;
        }

        public static List<VolumeQuad> Bend(List<VolumeQuad> quads, RRect face, float[] edge, float step)
        {
            if (edge == null || edge.Length == 0 || step <= 0f || face.H <= 0f) return quads;
            float E(float x)
            {
                float i = Mathf.Clamp(x / step, 0f, edge.Length - 1);
                int a = Mathf.FloorToInt(i), b = Mathf.Min(a + 1, edge.Length - 1);
                return Mathf.Lerp(edge[a], edge[b], i - a);
            }
            float Drop(float x, float y) => E(x) * Mathf.Clamp01(1f - (y - face.Y) / face.H);
            int first = System.Array.FindIndex(edge, e => Mathf.Abs(e) > 1e-3f), last = System.Array.FindLastIndex(edge, e => Mathf.Abs(e) > 1e-3f);
            if (first < 0) return quads;
            float from = Mathf.Max(0f, (first - 1) * step), to = (last + 1) * step;
            bool Bent(float l, float r) => r > from && l < to;
            VolumeQuad Piece(VolumeQuad q, float x0, float x1, float x0b, float x1b)
            {
                q.X0 = x0; q.X1 = x1; q.X0b = x0b; q.X1b = x1b;
                q.D0 = Drop(x0, q.Y0); q.D1 = Drop(x1, q.Y0); q.D2 = Drop(x1b, q.Y1); q.D3 = Drop(x0b, q.Y1);
                return q;
            }
            var bent = new List<VolumeQuad>(quads.Count);
            foreach (var q in quads)
            {
                float left = Mathf.Min(q.X0, q.X0b), right = Mathf.Max(q.X1, q.X1b);
                if (!Bent(left, right)) { bent.Add(q); continue; }
                float lo = Mathf.Max(q.X0, q.X0b), hi = Mathf.Min(q.X1, q.X1b);
                if (hi <= lo) { bent.Add(Piece(q, q.X0, q.X1, q.X0b, q.X1b)); continue; }
                if (lo > left + 1e-3f) bent.Add(Piece(q, q.X0, lo, q.X0b, lo));
                float a = Mathf.Clamp(from, lo, hi), z = Mathf.Clamp(to, lo, hi);
                if (a > lo + 1e-3f) bent.Add(Piece(q, lo, a, lo, a));
                for (float x = a; x < z - 1e-3f; x += step)
                {
                    float end = Mathf.Min(z, x + step);
                    bent.Add(Piece(q, x, end, x, end));
                }
                if (hi > z + 1e-3f) bent.Add(Piece(q, z, hi, z, hi));
                if (right > hi + 1e-3f) bent.Add(Piece(q, hi, q.X1, hi, q.X1b));
            }
            return bent;
        }

        public const float WarpPiece = 4f, TopHold = 0.5f;

        public static float TopShare(float y, float height, float foot, float knee)
        {
            if (height <= 0f) return 0f;
            if (float.IsNaN(foot) || foot <= 0f || foot >= height || knee <= 0f || knee >= 1f) return Mathf.Clamp01(y / height);
            float held = knee * TopHold;
            return y <= foot ? Mathf.Clamp01(y / foot) * held : held + (1f - held) * Mathf.Clamp01((y - foot) / (height - foot));
        }

        public static List<VolumeQuad> Warp(List<VolumeQuad> quads, RRect face, Func<float, float, Vector2> shift, float band, float reach)
        {
            if (shift == null) return quads;
            var warped = new List<VolumeQuad>(quads.Count * 2);
            float left = face.X, right = face.X + face.W;
            bool Banded(float y) => y < face.Y + band || y > face.Y + face.H - band;
            List<float> Edge(float x0, float x1, float y)
            {
                var xs = new List<float> { x0 };
                bool all = Banded(y);
                for (float c = Mathf.Floor(x0 / WarpPiece + 1f) * WarpPiece; c < x1 - 1e-3f; c += WarpPiece)
                    if (all || c <= left + reach || c >= right - reach) xs.Add(c);
                if (x1 > x0 + 1e-3f) xs.Add(x1);
                return xs;
            }
            foreach (var q in quads)
            {
                var top = Edge(q.X0, q.X1, q.Y0);
                var bottom = Edge(q.X0b, q.X1b, q.Y1);
                float DTop(float x) => q.X1 - q.X0 > 1e-4f ? Mathf.Lerp(q.D0, q.D1, (x - q.X0) / (q.X1 - q.X0)) : q.D0;
                float DBottom(float x) => q.X1b - q.X0b > 1e-4f ? Mathf.Lerp(q.D3, q.D2, (x - q.X0b) / (q.X1b - q.X0b)) : q.D3;
                if (top.Count == 2 && bottom.Count == 2) { warped.Add(Moved(q, q.X0, q.X1, q.X0b, q.X1b, DTop(q.X0), DTop(q.X1), DBottom(q.X1b), DBottom(q.X0b), shift)); continue; }
                int i = 0, j = 0;
                while (i < top.Count - 1 || j < bottom.Count - 1)
                {
                    bool alongTop = j >= bottom.Count - 1 || (i < top.Count - 1 && top[i + 1] <= bottom[j + 1]);
                    if (alongTop)
                    {
                        warped.Add(Moved(q, top[i], top[i + 1], bottom[j], bottom[j], DTop(top[i]), DTop(top[i + 1]), DBottom(bottom[j]), DBottom(bottom[j]), shift));
                        i++;
                    }
                    else
                    {
                        warped.Add(Moved(q, top[i], top[i], bottom[j], bottom[j + 1], DTop(top[i]), DTop(top[i]), DBottom(bottom[j + 1]), DBottom(bottom[j]), shift));
                        j++;
                    }
                }
            }
            return warped;
        }

        private static VolumeQuad Moved(VolumeQuad q, float x0, float x1, float x0b, float x1b, float d0, float d1, float d2, float d3, Func<float, float, Vector2> shift)
        {
            var a = shift(x0, q.Y0 + d0); var b = shift(x1, q.Y0 + d1); var c = shift(x1b, q.Y1 + d2); var d = shift(x0b, q.Y1 + d3);
            q.X0 = x0 + a.x; q.D0 = d0 + a.y; q.X1 = x1 + b.x; q.D1 = d1 + b.y;
            q.X1b = x1b + c.x; q.D2 = d2 + c.y; q.X0b = x0b + d.x; q.D3 = d3 + d.y;
            return q;
        }

        public static List<VolumeQuad> Fill(RRect face, Func<float, Color> at)
        {
            var quads = new List<VolumeQuad>();
            Rows(face, default, face.Y, face.Y + face.H, Color.clear, Color.clear, quads, Step, at);
            return quads;
        }

        private static void InsetBands(ShadowLayer s, RRect face, List<VolumeQuad> quads)
        {
            if (s.Blur <= 0f)
            {
                if (s.Spread == 0f && s.Y <= -1f)
                {
                    float sy = Mathf.Sign(s.Y) * 0.5f;
                    var lip = Split(s.Colour);
                    foreach (float dy in new[] { -sy, sy })
                        Rows(face, face.Grow(0f, s.X, s.Y + dy), face.Y, face.Y + face.H, lip, lip, quads, 0.5f, s.Graded ? y => Split(At(s, face, y)) : null);
                    return;
                }
                var hole = s.Spread != 0f ? face.Grow(-s.Spread) : face.Grow(0f, s.X, s.Y);
                Rows(face, hole, face.Y, face.Y + face.H, s.Colour, s.Colour, quads, 0.5f, Graded(s, face));
                return;
            }
            float centre = Mathf.Abs(s.Y) + s.Spread, half = s.Blur / 2f, from = Mathf.Max(0f, centre - half), to = centre + half;
            bool top = s.Y >= 0f;
            float y0 = top ? face.Y : face.Y + face.H - to, y1 = top ? face.Y + to : face.Y + face.H;
            Rows(face, default, Mathf.Max(face.Y, y0), Mathf.Min(face.Y + face.H, y1), s.Colour, s.Colour, quads, Step, y =>
            {
                float d = top ? y - face.Y : face.Y + face.H - y;
                float k = Mathf.Clamp01((to - d) / Mathf.Max(0.01f, to - from));
                var c = At(s, face, y);
                return new Color(c.r, c.g, c.b, c.a * k);
            });
        }

        private static void OuterBands(ShadowLayer s, RRect face, List<VolumeQuad> quads, Color? ground)
        {
            if (s.Blur <= 0f)
            {
                var flat = ground is { } g && !s.Graded ? Seen(s.Colour, g) : s.Colour;
                Rows(face.Grow(s.Spread, s.X, s.Y), face, face.Y - s.Spread + Mathf.Min(0f, s.Y), face.Y + face.H + s.Spread + Mathf.Max(0f, s.Y), flat, flat, quads, 0.5f, Graded(s, face));
                return;
            }
            if (ground is { } under && !s.Graded)
            {
                GaussianBands(s, face, quads, under);
                return;
            }
            int rings = Mathf.Clamp(Mathf.RoundToInt(s.Blur / 1.5f), 4, 14);
            for (int i = 0; i < rings; i++)
            {
                float e = s.Spread + s.Blur / 2f - (i + 0.5f) * s.Blur / rings;
                var shape = face.Grow(e, s.X, s.Y);
                var c = new Color(s.Colour.r, s.Colour.g, s.Colour.b, s.Colour.a / rings);
                Rows(shape, face, shape.Y, shape.Y + shape.H, c, c, quads, Step, s.Graded ? y => Ring(At(s, face, y), rings) : null);
            }
        }

        private static void GaussianBands(ShadowLayer s, RRect face, List<VolumeQuad> quads, Color under)
        {
            float sigma = s.Blur / 2f, below = 0f;
            int rings = Mathf.Clamp(Mathf.RoundToInt(2f * s.Blur / 1.5f), 6, 28);
            for (int i = 0; i < rings; i++)
            {
                float e = s.Spread + s.Blur - (i + 0.5f) * 2f * s.Blur / rings;
                float share = 1f - Cdf((e - s.Spread - s.Blur / rings) / sigma);
                float seen = Seen(new Color(s.Colour.r, s.Colour.g, s.Colour.b, s.Colour.a * share), under).a;
                float alpha = below >= 1f ? 0f : 1f - (1f - seen) / (1f - below);
                below = Mathf.Max(below, seen);
                var shape = face.Grow(e, s.X, s.Y);
                var c = new Color(s.Colour.r, s.Colour.g, s.Colour.b, Mathf.Clamp01(alpha));
                Rows(shape, face, shape.Y, shape.Y + shape.H, c, c, quads, Step);
            }
        }

        private static float Cdf(float z)
        {
            float t = 1f / (1f + 0.2316419f * Mathf.Abs(z));
            float tail = 0.3989423f * Mathf.Exp(-z * z / 2f) * t * (0.3193815f + t * (-0.3565638f + t * (1.781478f + t * (-1.821256f + t * 1.330274f))));
            return z >= 0f ? 1f - tail : tail;
        }

        private static Func<float, Color> Graded(ShadowLayer s, RRect face) => s.Graded ? y => At(s, face, y) : null;

        private static Color Ring(Color c, int rings) => new(c.r, c.g, c.b, c.a / rings);

        private static Color Split(Color c) => new(c.r, c.g, c.b, 1f - Mathf.Sqrt(Mathf.Clamp01(1f - c.a)));

        private static void Rows(RRect shape, RRect hole, float yFrom, float yTo, Color top, Color bottom, List<VolumeQuad> quads, float step, Func<float, Color> at = null)
        {
            for (float y = yFrom; y < yTo - 0.001f; y += step)
            {
                float y1 = Mathf.Min(y + step, yTo), mid = (y + y1) / 2f;
                if (!shape.Span(mid, out float a0, out float a1)) continue;
                Color c0 = at != null ? at(y) : top, c1 = at != null ? at(y1) : bottom;
                if (!shape.Span(y, out float t0, out float t1)) { t0 = a0; t1 = a1; }
                if (!shape.Span(y1, out float b0, out float b1)) { b0 = a0; b1 = a1; }
                if (hole.Span(mid, out float h0, out float h1))
                {
                    if (!hole.Span(y, out float ht0, out float ht1)) { ht0 = h0; ht1 = h1; }
                    if (!hole.Span(y1, out float hb0, out float hb1)) { hb0 = h0; hb1 = h1; }
                    if (h0 > a0)
                    {
                        float it = Mathf.Min(ht0, t1), ib = Mathf.Min(hb0, b1);
                        quads.Add(Quad(Mathf.Min(t0, it), it, Mathf.Min(b0, ib), ib, y, y1, c0, c1));
                    }
                    if (h1 < a1)
                    {
                        float it = Mathf.Max(ht1, t0), ib = Mathf.Max(hb1, b0);
                        quads.Add(Quad(it, Mathf.Max(t1, it), ib, Mathf.Max(b1, ib), y, y1, c0, c1));
                    }
                }
                else quads.Add(Quad(t0, t1, b0, b1, y, y1, c0, c1));
            }
        }

        private static VolumeQuad Quad(float x0, float x1, float x0b, float x1b, float y0, float y1, Color top, Color bottom) =>
            new() { X0 = x0, X1 = x1, X0b = x0b, X1b = x1b, Y0 = y0, Y1 = y1, Top = top, Bottom = bottom };

        public static bool TryGradient(string text, out Color top, out Color bottom) => TryGradient(text, out top, out _, out _, out bottom);

        public static bool TryGradient(string text, out Color top, out Color mid, out float midAt, out Color bottom)
        {
            top = mid = bottom = Color.clear;
            midAt = 0f;
            const string Head = "linear-gradient(";
            if (text == null || !text.StartsWith(Head) || !text.EndsWith(")")) return false;
            string inner = text.Substring(Head.Length, text.Length - Head.Length - 1);
            var parts = new List<string>();
            int depth = 0, from = 0;
            for (int i = 0; i <= inner.Length; i++)
            {
                char c = i < inner.Length ? inner[i] : ',';
                if (c == '(') depth++;
                else if (c == ')') depth--;
                else if (c == ',' && depth == 0) { parts.Add(inner.Substring(from, i - from).Trim()); from = i + 1; }
            }
            if (parts.Count == 2) return TryColour(parts[0], out top) && TryColour(parts[1], out bottom);
            if (parts.Count != 3 || !TryColour(parts[0], out top) || !TryColour(parts[2], out bottom)) return false;
            int at = parts[1].LastIndexOf(' ');
            if (at < 0 || !parts[1].EndsWith("%")) return false;
            string share = parts[1].Substring(at + 1, parts[1].Length - at - 2);
            if (!float.TryParse(share, NumberStyles.Float, CultureInfo.InvariantCulture, out midAt)) return false;
            midAt /= 100f;
            return midAt > 0f && midAt < 1f && TryColour(parts[1].Substring(0, at).Trim(), out mid);
        }

        public static bool TryColour(string text, out Color c)
        {
            c = Color.clear;
            if (text == "transparent") return true;
            if (text.StartsWith("#")) return ColorUtility.TryParseHtmlString(text, out c);
            int open = text.IndexOf('('), close = text.LastIndexOf(')');
            if (open < 0 || close < open) return false;
            var p = text.Substring(open + 1, close - open - 1).Split(',');
            if (p.Length < 3) return false;
            var n = new float[4] { 0, 0, 0, 1 };
            for (int i = 0; i < p.Length && i < 4; i++)
                if (!float.TryParse(p[i].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out n[i])) return false;
            c = new Color(n[0] / 255f, n[1] / 255f, n[2] / 255f, n[3]);
            return true;
        }
    }
}
