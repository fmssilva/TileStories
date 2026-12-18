// The hero's title measured as a phone shows it (_3.3 P4.4b part 2): the default theme's DISPLAY face (its TextCore asset, the one
using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Services;
using FontAsset = UnityEngine.TextCore.Text.FontAsset;

namespace TileStories.Editor
{
    public static class HeroTitleMeasure
    {
        public const string ThemePath = FrameworkPaths.ThemeDefaultAsset;
        public const float PhoneWidth = 390f;
        public const string SizeToken = "--ts-size-hero-narrow";
        public const string FootPaddingToken = "--ts-space-5";

        private static readonly System.Collections.Generic.Dictionary<string, int> Measured = new();

        public static int Lines(string title)
        {
            title ??= "";
            if (Measured.TryGetValue(title, out int known)) return known;
            int lines = TryLine(out var font, out float size, out float width)
                ? HeroTitleFitRule.Lines(title, width, run => HeroTitleFitRule.AdvanceWidth(font, size, run)) : 0;
            if (Measured.Count > 512) Measured.Clear();
            Measured[title] = lines;
            return lines;
        }

        public static bool TryLine(out FontAsset font, out float size, out float width)
        {
            font = null;
            size = width = 0f;
            var theme = AssetDatabase.LoadAssetAtPath<ThemeAsset>(ThemePath);
            if (theme == null || theme.Type?.fontLibrary == null) return false;
            font = theme.Type.fontLibrary.GetUiFont(theme.Type.displayFont);
            float padding = Length(theme, FootPaddingToken);
            size = Length(theme, SizeToken);
            width = PhoneWidth - 2f * padding;
            return font != null && size > 0f && width > 0f;
        }

        private static float Length(ThemeAsset theme, string name)
        {
            foreach (var t in theme.Shared.lengths) if (t.name == name) return t.value.value;
            foreach (var mode in theme.Modes)
                foreach (var t in mode.tokens.lengths) if (t.name == name) return t.value.value;
            return 0f;
        }
    }
}
