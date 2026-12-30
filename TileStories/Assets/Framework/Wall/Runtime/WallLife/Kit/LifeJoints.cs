// A wall picture's tile joints as a map the kit's materials read.
// R = the distance to the nearest column joint, G = to the nearest row joint, in cm over ReachCm: a material holds the joints still, opens them into cracks or chips their corners by geometry, never by the picture's colour (the drawing's blue is no joint).
// Rows first (their pitch is the tile), then the columns of each row of tiles (a stitched picture's columns drift); a picture with no regular rows has no map (no joints held). AR on real tiles: the camera copy's map is not verified until the 20 Jan session.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Wall
{
    public static class LifeJoints
    {
        // The map's resolution: a 0.3 cm joint is about one pixel
        public const float PxPerCm = 4f;
        // The farthest distance the map holds; beyond it a pixel is inside its tile
        public const float ReachCm = 2f;
        // Azulejos and wall tiles: 8 to 30 cm a side
        private const float MinPitchCm = 8f, MaxPitchCm = 30f;
        // Rows found where the joints' darkness repeats at one pitch at least this much (an autocorrelation, 0..1)
        private const float MinRegularity = 0.08f;
        // A joint is darker than the 1 cm either side of it (a high pass: the drawing's broad strokes are no joints)
        private const float AroundCm = 1f;
        // A joint is searched between 0.8 and 1.2 pitches from the last: hand-laid tiles drift, never a whole joint
        private const float Drift = 0.2f, DriftCost = 0.5f;
        // Columns are searched in bands of this many tiles' width for the rows
        private const int RowBandTiles = 4;

        public sealed class Map
        {
            public Texture2D Texture;
            public float PitchCm;
            public readonly List<float> RowsCm = new List<float>();
        }

        private static readonly Dictionary<Texture, Map> Maps = new Dictionary<Texture, Map>();

        public static Map Of(Texture picture, double wCm, double hCm)
        {
            if (picture == null || wCm <= 0 || hCm <= 0) return null;
            if (Maps.TryGetValue(picture, out var known) && (known == null || known.Texture != null)) return known;
            var map = Find(picture, wCm, hCm);
            Maps[picture] = map;
            return map;
        }

        public static void Forget()
        {
            foreach (var m in Maps.Values)
            {
                if (m == null || m.Texture == null) continue;
                if (Application.isPlaying) UnityEngine.Object.Destroy(m.Texture);
                else UnityEngine.Object.DestroyImmediate(m.Texture);
            }
            Maps.Clear();
        }

        private static Map Find(Texture picture, double wCm, double hCm)
        {
            int w = Mathf.Clamp(Mathf.RoundToInt((float)wCm * PxPerCm), 16, SystemInfo.maxTextureSize), h = Mathf.Clamp(Mathf.RoundToInt((float)hCm * PxPerCm), 16, SystemInfo.maxTextureSize);
            var lum = Read(picture, w, h);
            int pitch = Pitch(lum, w, h);
            if (pitch <= 0) return null;
            // the rows' phase from the whole width (a drawing's long stroke in one band cannot pass for a row), each band then walks its own drift
            int phase = Phase(Dark(Profile(lum, w, h, 0, w)), pitch);
            var rows = new List<int>[Math.Max(1, (w + pitch * RowBandTiles - 1) / (pitch * RowBandTiles))];
            for (int b = 0; b < rows.Length; b++)
            {
                int x0 = b * pitch * RowBandTiles, x1 = Math.Min(w, x0 + pitch * RowBandTiles);
                rows[b] = Chain(Dark(Profile(lum, w, h, x0, x1)), pitch, phase);
            }
            var map = new Map { PitchCm = pitch / PxPerCm };
            foreach (var r in rows[rows.Length / 2]) map.RowsCm.Add(r / PxPerCm);
            var px = new Color32[w * h];
            float reach = ReachCm * PxPerCm;
            byte Byte(float d) => (byte)Mathf.RoundToInt(Mathf.Clamp01(d / reach) * 255f);
            for (int b = 0; b < rows.Length; b++)
            {
                int x0 = b * pitch * RowBandTiles, x1 = Math.Min(w, x0 + pitch * RowBandTiles);
                var joints = rows[b];
                for (int y = 0; y < h; y++)
                {
                    float d = Nearest(joints, y);
                    for (int x = x0; x < x1; x++) px[y * w + x].g = Byte(d);
                }
            }
            var middle = rows[rows.Length / 2];
            for (int k = -1; k < middle.Count; k++)
            {
                int y0 = k < 0 ? 0 : middle[k], y1 = k + 1 < middle.Count ? middle[k + 1] : h;
                if (y1 - y0 < 2) continue;
                // Its own row of tiles, the rows above and below at half weight: one drawn stroke never reads as a joint
                int a0 = k - 1 < 0 ? 0 : middle[k - 1], a1 = k + 2 < middle.Count ? middle[k + 2] : h;
                var prof = new float[w];
                for (int x = 0; x < w; x++)
                {
                    float s = 0, n = 0;
                    for (int y = a0; y < a1; y++)
                    {
                        float wt = y >= y0 && y < y1 ? 1f : 0.5f;
                        s += lum[y * w + x] * wt;
                        n += wt;
                    }
                    prof[x] = s / Math.Max(1e-3f, n);
                }
                var cols = Chain(Dark(prof), pitch);
                for (int x = 0; x < w; x++)
                {
                    byte d = Byte(Nearest(cols, x));
                    for (int y = y0; y < y1; y++)
                    {
                        px[y * w + x].r = d;
                        px[y * w + x].a = 255;
                    }
                }
            }
            var flipped = new Color32[w * h];
            for (int y = 0; y < h; y++) Array.Copy(px, y * w, flipped, (h - 1 - y) * w, w);
            map.Texture = new Texture2D(w, h, TextureFormat.RGBA32, false, true) { name = "WallLife joints " + picture.name, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave };
            map.Texture.SetPixels32(flipped);
            map.Texture.Apply(false, true);
            return map;
        }

        // Luminance, top row first
        private static float[] Read(Texture picture, int w, int h)
        {
            // halved step by step (each bilinear blit a 2x2 average), so a picture without mips is not point-sampled: thin joints survive
            Texture from = picture;
            RenderTexture step = null;
            for (int sw = picture.width / 2, sh = picture.height / 2; sw >= w * 2 && sh >= h * 2; sw /= 2, sh /= 2)
            {
                var next = RenderTexture.GetTemporary(sw, sh, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
                next.filterMode = FilterMode.Bilinear;
                Graphics.Blit(from, next);
                if (step != null) RenderTexture.ReleaseTemporary(step);
                from = step = next;
            }
            var rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            Graphics.Blit(from, rt);
            if (step != null) RenderTexture.ReleaseTemporary(step);
            var was = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply(false);
            RenderTexture.active = was;
            RenderTexture.ReleaseTemporary(rt);
            var src = tex.GetPixels32();
            if (Application.isPlaying) UnityEngine.Object.Destroy(tex);
            else UnityEngine.Object.DestroyImmediate(tex);
            var lum = new float[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    var c = src[(h - 1 - y) * w + x];
                    lum[y * w + x] = (0.299f * c.r + 0.587f * c.g + 0.114f * c.b) / 255f;
                }
            return lum;
        }

        // The rows' pitch: where the darkness of the row profiles repeats best, averaged over bands two of the largest tiles wide (a tilted row stays one in a band)
        private static int Pitch(float[] lum, int w, int h)
        {
            int lo = Mathf.RoundToInt(MinPitchCm * PxPerCm), hi = Mathf.Min(h / 2, Mathf.RoundToInt(MaxPitchCm * PxPerCm)), band = hi * 2;
            int far = Mathf.Min(h / 2, hi * 2 + 1);
            if (hi <= lo) return 0;
            var rs = new float[far + 2];
            float bands = 0;
            for (int x0 = 0, x1; x0 < w; x0 = x1)
            {
                // the last band takes the remainder (a sliver of a few px is noise, not a profile); each band weighs its width
                x1 = w - (x0 + band) < band / 2 ? w : x0 + band;
                var prof = new float[h];
                for (int y = 0; y < h; y++)
                {
                    float s = 0;
                    for (int x = x0; x < x1; x++) s += lum[y * w + x];
                    prof[y] = s / (x1 - x0);
                }
                var dark = Dark(prof);
                float mean = 0, var = 0;
                foreach (var v in dark) mean += v;
                mean /= dark.Length;
                foreach (var v in dark) var += (v - mean) * (v - mean);
                if (var <= 1e-9f) continue;
                for (int lag = lo; lag <= far + 1 && lag < dark.Length; lag++)
                {
                    float s = 0;
                    for (int y = 0; y + lag < dark.Length; y++) s += (dark[y] - mean) * (dark[y + lag] - mean);
                    rs[lag] += s / var * dark.Length / Math.Max(1, dark.Length - lag) * (x1 - x0);
                }
                bands += x1 - x0;
            }
            if (bands == 0) return 0;
            // each lag scored with its double (a true period comes back at twice its lag; a drawing's stray rhythm does not), the best one wins;
            // a lag whose double the picture cannot hold is no candidate
            float top = 0, best = 0;
            int at = 0;
            for (int lag = lo; lag <= hi; lag++)
            {
                top = Math.Max(top, rs[lag] / bands);
                if (2 * lag + 1 > far) break;
                float score = (Near(rs, lag) + Near(rs, 2 * lag)) / 2;
                if (score > best) (best, at) = (score, lag);
            }
            return top < MinRegularity ? 0 : at;
        }

        private static float Near(float[] rs, int lag) => Math.Max(rs[lag], Math.Max(rs[lag - 1], rs[lag + 1]));

        // How much darker each sample is than the AroundCm either side
        private static float[] Dark(float[] prof)
        {
            int n = prof.Length, half = Math.Max(1, Mathf.RoundToInt(AroundCm * PxPerCm));
            var sum = new float[n + 1];
            for (int i = 0; i < n; i++) sum[i + 1] = sum[i] + prof[i];
            var d = new float[n];
            for (int i = 0; i < n; i++)
            {
                int a = Math.Max(0, i - half), b = Math.Min(n, i + half + 1);
                d[i] = (sum[b] - sum[a]) / (b - a) - prof[i];
            }
            return d;
        }

        // The comb of one pitch that sits on the most darkness (never one dark stroke of the drawing), then from its middle tooth one joint a pitch
        // (give or take the drift) on each side, to both ends
        // The row profile of the columns x0..x1: each row's mean luminance
        private static float[] Profile(float[] lum, int w, int h, int x0, int x1)
        {
            var prof = new float[h];
            for (int y = 0; y < h; y++)
            {
                float s = 0;
                for (int x = x0; x < x1; x++) s += lum[y * w + x];
                prof[y] = s / Math.Max(1, x1 - x0);
            }
            return prof;
        }

        // The comb's phase with the most darkness under its teeth
        private static int Phase(float[] dark, int pitch)
        {
            int phase = 0;
            float best = float.MinValue;
            for (int p = 0; p < Math.Min(pitch, dark.Length); p++)
            {
                float s = 0;
                for (int i = p; i < dark.Length; i += pitch) s += dark[i];
                if (s > best) { best = s; phase = p; }
            }
            return phase;
        }

        private static List<int> Chain(float[] dark, int pitch, int phase = -1)
        {
            var o = new List<int>();
            int n = dark.Length;
            if (n == 0 || pitch <= 0) return o;
            if (phase < 0) phase = Phase(dark, pitch);
            int start = phase + (n - phase) / pitch / 2 * pitch;
            o.Add(start);
            int near = Mathf.RoundToInt(pitch * (1 - Drift)), far = Mathf.RoundToInt(pitch * (1 + Drift));
            foreach (int dir in new[] { 1, -1 })
            {
                int x = start;
                while (true)
                {
                    int a = x + dir * near, b = x + dir * far;
                    int lo = Math.Max(0, Math.Min(a, b)), hi = Math.Min(n - 1, Math.Max(a, b));
                    if (lo > hi || dir > 0 && a >= n || dir < 0 && a < 0) break;
                    // the darkest, a step off the exact pitch costing up to half its darkness at the drift's end (a stroke beside a joint loses to the joint)
                    int at = x + dir * pitch, pick = -1;
                    float best = float.MinValue;
                    for (int i = lo; i <= hi; i++)
                    {
                        float v = dark[i] - Math.Abs(dark[i]) * DriftCost * Math.Abs(i - at) / Math.Max(1f, pitch * Drift);
                        if (v > best) (best, pick) = (v, i);
                    }
                    o.Add(pick);
                    x = pick;
                }
            }
            o.Sort();
            return o;
        }

        private static float Nearest(List<int> joints, int at)
        {
            float d = float.MaxValue;
            foreach (int j in joints) d = Math.Min(d, Math.Abs(j - at));
            return d;
        }
    }
}
