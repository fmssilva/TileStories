// How each section of an OPEN card looks, pure (_3.3 fourth round).
// The nearest level wins: a group's Section Style over Vary over the card's Start; the first section has no divider; every option
// reads with its default. The tint itself is the kit's TsWash (WashRule); the divider is a TsDivider form (DividerNameRule).
using UnityEngine;
using TileStories.LookKit;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    public static class SectionStyleRule
    {
        public static readonly string[] ByGroupStarts = { CardOptions.SectionStartFade, CardOptions.SectionStartWave, CardOptions.SectionStartTiles };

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

            public bool HasTint => WashRule.Tinted(Start);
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

        public static bool OrnamentStart(string start) => WashRule.Drawn(start);

        private static string Pick(string value, string[] options, string fallback)
        {
            foreach (string option in options)
                if (option == value) return value;
            return fallback;
        }
    }
}
