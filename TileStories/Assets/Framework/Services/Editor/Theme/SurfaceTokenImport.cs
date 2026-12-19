// Lays the App tab's level-1 and level-2 values (SurfaceValues, from valores.md) into each style x mode of the theme asset and regenerates
// its sheet; a token whose kind changed (a share become a colour) leaves its old list.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Editor
{
    public static class SurfaceTokenImport
    {
        public const string Note = "AT-263 (U-CL KIT-U1): App tab level 1, from valores.md";
        public const string LineNote = "AT-274/275 (U-CL KIT-U2): App tab level 2, from valores.md";
        public const string ElementNote = "AT-272/269 (U-CL KIT-U3): App tab level 3 (picks, group colours), from valores.md";

        [MenuItem("TileStories/Theme/Import the App tab's surfaces and lines (valores.md)")]
        public static void ImportShipped()
        {
            var asset = AssetDatabase.LoadAssetAtPath<ThemeAsset>(ThemeTableImport.AssetPath) ?? throw new InvalidOperationException("no theme asset");
            Undo.RecordObject(asset, "Import the surfaces");
            int n = Apply(asset, SurfaceValues.Read(SurfaceValues.Text()));
            EditorUtility.SetDirty(asset);
            asset.ForgetResolvers();
            AssetDatabase.SaveAssetIfDirty(asset);
            ThemeUssGenerator.Write(asset);
            TsLog.Info("[Theme] " + n + " surface and line values laid from " + SurfaceValues.ValoresPath);
        }

        public static int Apply(ThemeAsset asset, IEnumerable<SurfaceValues.Cell> cells)
        {
            int n = 0;
            foreach (var c in cells)
            {
                var set = SetOf(asset, c.Style, c.Mode) ?? throw new InvalidOperationException("no " + c.Style + "/" + c.Mode + " set in the theme");
                Put(set, c);
                n++;
            }
            return n;
        }

        public static ThemeTokenSet SetOf(ThemeAsset asset, string style, string mode) =>
            asset.Styles.FirstOrDefault(s => s.key == style)?.modes.FirstOrDefault(m => m.key == mode)?.tokens;

        private static void Put(ThemeTokenSet set, SurfaceValues.Cell c)
        {
            string note = c.Token.StartsWith(SurfaceRule.Prefix) ? Note : c.Pick || c.Token.StartsWith(ButtonStateRule.FamilyPrefix) ? ElementNote : LineNote;
            if (c.Pick) { Replace(set.picks, c.Token, c.Text, note); return; }
            if (c.Kind != TokenKind.Colours) set.colours.RemoveAll(t => t.name == c.Token);
            if (c.Kind != TokenKind.Lengths) set.lengths.RemoveAll(t => t.name == c.Token);
            if (c.Kind != TokenKind.Numbers) set.numbers.RemoveAll(t => t.name == c.Token);
            if (c.Kind != TokenKind.Shadows) set.shadows.RemoveAll(t => t.name == c.Token);
            if (c.Kind != TokenKind.Gradients) set.fadeStops.RemoveAll(t => t.name == c.Token);
            switch (c.Kind)
            {
                case TokenKind.Colours: Replace(set.colours, c.Token, Colour(c), note); break;
                case TokenKind.Lengths: Replace(set.lengths, c.Token, new ThemeLength { value = Num(c.Text.Replace("px", "")), unit = ThemeLengthUnit.Px }, note); break;
                case TokenKind.Numbers: Replace(set.numbers, c.Token, Num(c.Text), note); break;
                case TokenKind.Shadows: Replace(set.shadows, c.Token, ThemeShadowText.Parse(c.Text), note); break;
                case TokenKind.Gradients: Replace(set.fadeStops, c.Token, ThemeShadowText.ParseStops(c.Text), note); break;
                default: throw new ArgumentException(c.Token + ": no slot for " + c.Kind);
            }
        }

        public static Color Colour(SurfaceValues.Cell c) =>
            VolumeRule.TryColour(c.Text, out var colour) ? colour : throw new FormatException(c.Token + ": '" + c.Text + "' is not a colour");

        private static float Num(string s) => float.Parse(s.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture);

        private static void Replace<T>(List<ThemeToken<T>> list, string name, T value, string note)
        {
            int i = list.FindIndex(t => t.name == name);
            var token = new ThemeToken<T> { name = name, value = value, role = "", state = TokenState.Unity, note = note };
            if (i >= 0) list[i] = token;
            else list.Add(token);
        }
    }
}
