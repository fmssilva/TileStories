// How each section of an OPEN card looks, pure (_3.3 fourth round).
// The nearest level wins: a group's Section Style over Vary over the card's Start; the first section has no divider; every option
// reads with its default; the tint is v6's sRGB mix; the divider is a TsDivider form (DividerNameRule, U-KIT-SEP-1).
using System.Collections.Generic;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    public static class SectionStyleRule
    {
        public static readonly string[] ByGroupStarts = { CardOptions.SectionStartFade, CardOptions.SectionStartWave, CardOptions.SectionStartTiles };
        public const float BandsShare = 0.7f;
        public const string NeutralToken = "--ts-section-neutral";
        public const string AccentToken = "--ts-accent";
        public static string TextOf(string colourToken) => string.IsNullOrEmpty(colourToken) ? "--ts-ink" : colourToken + "-text";

        public readonly struct Style
        {
            public readonly string Start;
            public readonly string Divider;
            public readonly string Colour;
            public readonly float Intensity;
            public readonly string Motion;
            public readonly float TintDepth;
            public readonly bool Once;
            public readonly string DividerPattern;

            public Style(string start, string divider, string colour, float intensity, string motion,
                float tintDepth = CardSectionSettings.TintDepthDefault, bool once = false, string dividerPattern = null)
            {
                DividerPattern = dividerPattern;
                Start = start;
                Divider = divider;
                Colour = colour;
                Intensity = intensity;
                Motion = motion;
                TintDepth = tintDepth;
                Once = once;
            }

            public bool HasTint => Start != CardOptions.SectionStartPlain;
            public bool Moves => Motion != CardOptions.SectionMotionStill;
        }

        public static string Start(CardSectionSettings s) => Pick(s?.start, CardOptions.SectionStarts, CardOptions.SectionStartTiles);
        public static string Divider(CardSectionSettings s) => DividerNameRule.Section(s?.divider);
        public static string Colour(CardSectionSettings s) => Pick(s?.colour, CardOptions.SectionColours, CardOptions.SectionColourGroup);
        public static string Motion(CardSectionSettings s) => Pick(s?.motion, CardOptions.SectionMotions, CardOptions.SectionMotionReveal);
        public static string Vary(CardSectionSettings s) => Pick(s?.vary, CardOptions.SectionVaries, CardOptions.SectionVarySame);
        public static float Intensity(CardSectionSettings s) =>
            Mathf.Clamp(s?.intensity ?? 0.12f, CardSectionSettings.IntensityMin, CardSectionSettings.IntensityMax);
        public static string Replay(CardSectionSettings s) => Pick(s?.replay, CardOptions.SectionReplays, CardOptions.SectionReplayEveryPass);
        public static float TintDepth(CardSectionSettings s) =>
            s == null || float.IsNaN(s.tint_depth) ? CardSectionSettings.TintDepthDefault
            : Mathf.Clamp(s.tint_depth, CardSectionSettings.TintDepthMin, CardSectionSettings.TintDepthMax);
        public static bool IsOpen(CardContainerSettings c) => Pick(c?.blocks, CardOptions.Blocks, CardOptions.BlocksOpen) == CardOptions.BlocksOpen;

        public static Style Of(CardSectionSettings s, int position, int groupIndex, string groupStart)
        {
            string start = System.Array.IndexOf(CardOptions.SectionStarts, groupStart) >= 0 ? groupStart
                : Vary(s) == CardOptions.SectionVaryByGroup ? ByGroupStarts[Mathf.Max(0, groupIndex) % ByGroupStarts.Length]
                : Start(s);
            string divider = position == 0 || OrnamentStart(start) ? CardOptions.SectionDividerNone : Divider(s);
            string pattern = divider == TsDivider.Tiles ? DividerNameRule.SectionPattern(s?.divider) : null;
            return new Style(start, divider, Colour(s), Intensity(s), Motion(s), TintDepth(s), Replay(s) == CardOptions.SectionReplayOnce, pattern);
        }

        public static bool OrnamentStart(string start) => start == CardOptions.SectionStartTiles || start == CardOptions.SectionStartWave;

        public static string TintToken(string colour, string groupColourToken) =>
            colour == CardOptions.SectionColourAccent ? AccentToken
            : colour == CardOptions.SectionColourNeutral ? NeutralToken
            : string.IsNullOrEmpty(groupColourToken) ? AccentToken : groupColourToken;

        public static float AmountAt(Style style, int position, float y)
        {
            if (!style.HasTint || y < 0f) return 0f;
            if (style.Start == CardOptions.SectionStartBands) return position % 2 == 1 ? style.Intensity * BandsShare : 0f;
            return style.Intensity * Mathf.Clamp01(1f - y / Mathf.Max(1f, style.TintDepth));
        }

        public static Color Tint(Color sheet, Color tint, float amount)
        {
            if (amount <= 0f) return new Color(tint.r, tint.g, tint.b, 0f);
            float alpha = amount;
            void Needs(float s, float t)
            {
                float under = Mathf.GammaToLinearSpace(s), target = Mathf.GammaToLinearSpace(Mathf.Lerp(s, t, amount));
                if (target < under) alpha = Mathf.Max(alpha, (under - target) / under);
                else if (target > under && under < 1f) alpha = Mathf.Max(alpha, (target - under) / (1f - under));
            }
            Needs(sheet.r, tint.r);
            Needs(sheet.g, tint.g);
            Needs(sheet.b, tint.b);
            float Channel(float s, float t)
            {
                float under = Mathf.GammaToLinearSpace(s), target = Mathf.GammaToLinearSpace(Mathf.Lerp(s, t, amount));
                return Mathf.LinearToGammaSpace(Mathf.Clamp01(under + (target - under) / alpha));
            }
            return new Color(Channel(sheet.r, tint.r), Channel(sheet.g, tint.g), Channel(sheet.b, tint.b), Mathf.Min(1f, alpha));
        }

        public static Color BlendLinear(Color sheet, Color drawn)
        {
            float Channel(float s, float d) =>
                Mathf.LinearToGammaSpace(Mathf.GammaToLinearSpace(d) * drawn.a + Mathf.GammaToLinearSpace(s) * (1f - drawn.a));
            return new Color(Channel(sheet.r, drawn.r), Channel(sheet.g, drawn.g), Channel(sheet.b, drawn.b), 1f);
        }

        public static List<(float Offset, float Amount)> Stops(Style style, int position, float top)
        {
            var stops = new List<(float, float)>();
            if (!style.HasTint) return stops;
            stops.Add((top, 0f));
            if (style.Start == CardOptions.SectionStartBands)
            {
                stops.Add((top, AmountAt(style, position, 0f)));
                return stops;
            }
            const int samples = 8;
            for (int i = 0; i <= samples; i++)
            {
                float y = style.TintDepth * i / samples;
                stops.Add((top + y, AmountAt(style, position, y)));
            }
            return stops;
        }

        private static string Pick(string value, string[] options, string fallback)
        {
            foreach (string option in options)
                if (option == value) return value;
            return fallback;
        }
    }
}
