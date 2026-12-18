// Lays the App tab's level-1 values (SurfaceValues, from valores.md) into each style x mode of the theme asset and regenerates its sheet.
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

        [MenuItem("TileStories/Theme/Import the App tab's surfaces (valores.md)")]
        public static void ImportShipped()
        {
            var asset = AssetDatabase.LoadAssetAtPath<ThemeAsset>(ThemeTableImport.AssetPath) ?? throw new InvalidOperationException("no theme asset");
            Undo.RecordObject(asset, "Import the surfaces");
            int n = Apply(asset, SurfaceValues.Read(SurfaceValues.Text()));
            EditorUtility.SetDirty(asset);
            asset.ForgetResolvers();
            AssetDatabase.SaveAssetIfDirty(asset);
            ThemeUssGenerator.Write(asset);
            TsLog.Info("[Theme] " + n + " surface values laid from " + SurfaceValues.ValoresPath);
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
            switch (c.Kind)
            {
                case TokenKind.Colours: Replace(set.colours, c.Token, Colour(c)); break;
                case TokenKind.Lengths: Replace(set.lengths, c.Token, new ThemeLength { value = Num(c.Text.Replace("px", "")), unit = ThemeLengthUnit.Px }); break;
                case TokenKind.Numbers: Replace(set.numbers, c.Token, Num(c.Text)); break;
                case TokenKind.Shadows: Replace(set.shadows, c.Token, ThemeShadowText.Parse(c.Text)); break;
                case TokenKind.Gradients: Replace(set.fadeStops, c.Token, ThemeShadowText.ParseStops(c.Text)); break;
                default: throw new ArgumentException(c.Token + ": no slot for " + c.Kind);
            }
        }

        public static Color Colour(SurfaceValues.Cell c) =>
            VolumeRule.TryColour(c.Text, out var colour) ? colour : throw new FormatException(c.Token + ": '" + c.Text + "' is not a colour");

        private static float Num(string s) => float.Parse(s.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture);

        private static void Replace<T>(List<ThemeToken<T>> list, string name, T value)
        {
            int i = list.FindIndex(t => t.name == name);
            var token = new ThemeToken<T> { name = name, value = value, role = "", state = TokenState.Unity, note = Note };
            if (i >= 0) list[i] = token;
            else list.Add(token);
        }
    }
}
