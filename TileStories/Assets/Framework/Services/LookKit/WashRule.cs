// The Wash, pure: how much colour a ground holds at a depth.
// That colour is mixed over the paper in linear light.
// Starts: plain (none), bands (every other part, flat), fade, wave and tiles (deepest at the top, gone at Depth); the drawn colour
// is the one whose blend over the paper in linear light equals v6's sRGB mix, so the panel's linear blend shows the mockup's tint.
using System.Collections.Generic;
using UnityEngine;

namespace TileStories.LookKit
{
    public static class WashRule
    {
        public const string Plain = "plain", Bands = "bands", Fade = "fade", Wave = "wave", Tiles = "tiles";
        public static readonly string[] Starts = { Plain, Bands, Fade, Wave, Tiles };
        public const float BandsShare = 0.7f;
        public const int Samples = 8;

        public static bool Tinted(string start) => start != Plain && System.Array.IndexOf(Starts, start) >= 0;

        public static bool Drawn(string start) => start == Wave || start == Tiles;

        public static float AmountAt(string start, float amount, float depth, bool band, float y)
        {
            if (!Tinted(start) || y < 0f) return 0f;
            if (start == Bands) return band ? amount * BandsShare : 0f;
            return amount * Mathf.Clamp01(1f - y / Mathf.Max(1f, depth));
        }

        public static List<(float Offset, float Amount)> Stops(string start, float amount, float depth, bool band, float top)
        {
            var stops = new List<(float, float)>();
            if (!Tinted(start)) return stops;
            stops.Add((top, 0f));
            if (start == Bands)
            {
                stops.Add((top, AmountAt(start, amount, depth, band, 0f)));
                return stops;
            }
            for (int i = 0; i <= Samples; i++)
            {
                float y = depth * i / Samples;
                stops.Add((top + y, AmountAt(start, amount, depth, band, y)));
            }
            return stops;
        }

        public static Color Tint(Color paper, Color tint, float amount)
        {
            if (amount <= 0f) return new Color(tint.r, tint.g, tint.b, 0f);
            float alpha = amount;
            void Needs(float s, float t)
            {
                float under = Mathf.GammaToLinearSpace(s), target = Mathf.GammaToLinearSpace(Mathf.Lerp(s, t, amount));
                if (target < under) alpha = Mathf.Max(alpha, (under - target) / under);
                else if (target > under && under < 1f) alpha = Mathf.Max(alpha, (target - under) / (1f - under));
            }
            Needs(paper.r, tint.r);
            Needs(paper.g, tint.g);
            Needs(paper.b, tint.b);
            float Channel(float s, float t)
            {
                float under = Mathf.GammaToLinearSpace(s), target = Mathf.GammaToLinearSpace(Mathf.Lerp(s, t, amount));
                return Mathf.LinearToGammaSpace(Mathf.Clamp01(under + (target - under) / alpha));
            }
            return new Color(Channel(paper.r, tint.r), Channel(paper.g, tint.g), Channel(paper.b, tint.b), Mathf.Min(1f, alpha));
        }

        public static Color BlendLinear(Color paper, Color drawn)
        {
            float Channel(float s, float d) =>
                Mathf.LinearToGammaSpace(Mathf.GammaToLinearSpace(d) * drawn.a + Mathf.GammaToLinearSpace(s) * (1f - drawn.a));
            return new Color(Channel(paper.r, drawn.r), Channel(paper.g, drawn.g), Channel(paper.b, drawn.b), 1f);
        }
    }
}
