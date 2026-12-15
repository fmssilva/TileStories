using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace TileStories.Services
{
    // Premium's volume as pure geometry: the Lab's shadow lists (--ts-glass-volume, --ts-solid-drop) in, bands of rows out (V7l layer table), each layer's alpha set for Unity's linear blend so its pixel is the Lab's (U-AT5 study).
    public struct ShadowLayer
    {
        public bool Inset;
        public float X, Y, Blur, Spread;
        public Color Colour;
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
        public float X0, X1, Y0, Y1;
        public Color Top, Bottom;
    }

    public static class VolumeRule
    {
        public const float Step = 1f;

        public static List<ShadowLayer> Parse(string list)
        {
            var layers = new List<ShadowLayer>();
            if (string.IsNullOrWhiteSpace(list)) return layers;
            foreach (string part in Split(list))
            {
                var layer = new ShadowLayer { Colour = Color.clear };
                var lengths = new List<float>();
                bool ok = true;
                foreach (string word in Words(part))
                {
                    if (word == "inset") layer.Inset = true;
                    else if (word.StartsWith("#") || word.StartsWith("rgb") || word == "transparent") ok &= TryColour(word, out layer.Colour);
                    else if (TryLength(word, out float v)) lengths.Add(v);
                    else ok = false;
                }
                if (!ok || lengths.Count < 2) continue;
                layer.X = lengths[0]; layer.Y = lengths[1];
                layer.Blur = lengths.Count > 2 ? lengths[2] : 0f; layer.Spread = lengths.Count > 3 ? lengths[3] : 0f;
                if (layer.Colour.a > 0f) layers.Add(layer);
            }
            return layers;
        }

        public static ShadowLayer OverGround(ShadowLayer s, Color ground)
        {
            float a = s.Colour.a, lc = Lum(s.Colour), lg = Lum(ground);
            if (Mathf.Abs(lc - lg) < 1e-4f) return s;
            float lt = Lum(Color.Lerp(ground, s.Colour, a));
            var c = s.Colour;
            c.a = Mathf.Clamp01((lt - lg) / (lc - lg));
            s.Colour = c;
            return s;
        }

        private static float Lum(Color c) => 0.2126f * Mathf.GammaToLinearSpace(c.r) + 0.7152f * Mathf.GammaToLinearSpace(c.g) + 0.0722f * Mathf.GammaToLinearSpace(c.b);

        public static List<VolumeQuad> Bands(ShadowLayer s, RRect face)
        {
            var quads = new List<VolumeQuad>();
            if (s.Inset) InsetBands(s, face, quads);
            else OuterBands(s, face, quads);
            return quads;
        }

        private static void InsetBands(ShadowLayer s, RRect face, List<VolumeQuad> quads)
        {
            if (s.Blur <= 0f)
            {
                var hole = s.Spread != 0f ? face.Grow(-s.Spread) : face.Grow(0f, s.X, s.Y);
                Rows(face, hole, face.Y, face.Y + face.H, s.Colour, s.Colour, quads, 0.5f);
                return;
            }
            float centre = Mathf.Abs(s.Y) + s.Spread, half = s.Blur / 2f, from = Mathf.Max(0f, centre - half), to = centre + half;
            bool top = s.Y >= 0f;
            float y0 = top ? face.Y : face.Y + face.H - to, y1 = top ? face.Y + to : face.Y + face.H;
            Rows(face, default, Mathf.Max(face.Y, y0), Mathf.Min(face.Y + face.H, y1), s.Colour, s.Colour, quads, Step, y =>
            {
                float d = top ? y - face.Y : face.Y + face.H - y;
                float k = Mathf.Clamp01((to - d) / Mathf.Max(0.01f, to - from));
                return new Color(s.Colour.r, s.Colour.g, s.Colour.b, s.Colour.a * k);
            });
        }

        private static void OuterBands(ShadowLayer s, RRect face, List<VolumeQuad> quads)
        {
            if (s.Blur <= 0f)
            {
                Rows(face.Grow(s.Spread, s.X, s.Y), face, face.Y - s.Spread + Mathf.Min(0f, s.Y), face.Y + face.H + s.Spread + Mathf.Max(0f, s.Y), s.Colour, s.Colour, quads, 0.5f);
                return;
            }
            int rings = Mathf.Clamp(Mathf.RoundToInt(s.Blur / 2f), 4, 12);
            for (int i = 0; i < rings; i++)
            {
                float e = s.Spread + s.Blur / 2f - (i + 0.5f) * s.Blur / rings;
                var shape = face.Grow(e, s.X, s.Y);
                var c = new Color(s.Colour.r, s.Colour.g, s.Colour.b, s.Colour.a / rings);
                Rows(shape, face, shape.Y, shape.Y + shape.H, c, c, quads, 2f);
            }
        }

        private static void Rows(RRect shape, RRect hole, float yFrom, float yTo, Color top, Color bottom, List<VolumeQuad> quads, float step, Func<float, Color> at = null)
        {
            for (float y = yFrom; y < yTo - 0.001f; y += step)
            {
                float y1 = Mathf.Min(y + step, yTo), mid = (y + y1) / 2f;
                if (!shape.Span(mid, out float a0, out float a1)) continue;
                Color c0 = at != null ? at(y) : top, c1 = at != null ? at(y1) : bottom;
                if (hole.Span(mid, out float h0, out float h1))
                {
                    if (h0 > a0) quads.Add(Quad(a0, Mathf.Min(h0, a1), y, y1, c0, c1));
                    if (h1 < a1) quads.Add(Quad(Mathf.Max(h1, a0), a1, y, y1, c0, c1));
                }
                else quads.Add(Quad(a0, a1, y, y1, c0, c1));
            }
        }

        private static VolumeQuad Quad(float x0, float x1, float y0, float y1, Color top, Color bottom) =>
            new() { X0 = x0, X1 = x1, Y0 = y0, Y1 = y1, Top = top, Bottom = bottom };

        private static IEnumerable<string> Split(string list)
        {
            int depth = 0, from = 0;
            for (int i = 0; i <= list.Length; i++)
            {
                char c = i < list.Length ? list[i] : ',';
                if (c == '(') depth++;
                else if (c == ')') depth--;
                else if (c == ',' && depth == 0) { yield return list.Substring(from, i - from).Trim(); from = i + 1; }
            }
        }

        private static IEnumerable<string> Words(string layer)
        {
            int depth = 0, from = 0;
            for (int i = 0; i <= layer.Length; i++)
            {
                char c = i < layer.Length ? layer[i] : ' ';
                if (c == '(') depth++;
                else if (c == ')') depth--;
                else if (c == ' ' && depth == 0) { if (i > from) yield return layer.Substring(from, i - from); from = i + 1; }
            }
        }

        private static bool TryLength(string word, out float v) =>
            float.TryParse(word.EndsWith("px") ? word.Substring(0, word.Length - 2) : word, NumberStyles.Float, CultureInfo.InvariantCulture, out v);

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
