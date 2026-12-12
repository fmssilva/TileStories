using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace TileStories.Services
{
    // The glass over the camera per style x mode, and Bright light's floor.
    // The Lab's core/theme.js themeGlassOwn / themeGlassTint / themeGlassCss / themeGlassAt (round V7c, one density, 30 S3.5). A style
    // draws glass when its mode set (or its base's) carries --ts-glass-tint and --ts-glass-opacity (Glass and its copies; Balloons draws
    // none). The opacity is linear (Unity blends in linear light: its alpha is the opacity as is); the sheet's colour is the CSS alpha that
    // gives the same pixel over the ink's worst ground (white under a dark glass, black under a light one), the Lab's parity value. Bright
    // light raises the opacity to BrightFloor at least, never lower. The Theme's Glass opacity cell, when set, replaces the style's own.
    public static class GlassRule
    {
        public const string Tint = "--ts-glass-tint", Opacity = "--ts-glass-opacity";
        // The tokens the derived glass writes (the reading glass and the button tab's glass are the same density: MD-312)
        public const string Over = "--ts-glass-over", Read = "--ts-glass-read", Tab = "--ts-glass-tab";
        // Bright light's floor (the Lab's THEME_GLASS_BRIGHT)
        public const double BrightFloor = 0.96;

        // The style's own glass opacity in a mode (its base's when it has none); null when it draws no glass
        public static double? Own(ThemeTable table, string style, string mode)
        {
            var t = Find(table, style, mode, s => s.Numbers(Opacity));
            return t != null && double.TryParse(t, NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : (double?)null;
        }

        // The style's glass tint in a mode ("#RRGGBB"), its base's when it has none; null when it draws no glass
        public static string TintOf(ThemeTable table, string style, string mode) => Find(table, style, mode, s => s.Colours(Tint));

        // The glass a style draws in a mode: null when it draws none. cell: the Theme's Glass opacity (null or out of range = the style's own)
        public static GlassAt At(ThemeTable table, string style, string mode, double? cell = null)
        {
            var own = Own(table, style, mode);
            string tint = TintOf(table, style, mode);
            if (own == null || string.IsNullOrEmpty(tint)) return null;
            double op = cell.HasValue && cell.Value > 0 && cell.Value <= 1 ? cell.Value : own.Value;
            return new GlassAt(tint, op, own.Value, Css(tint, op), Css(tint, Math.Max(op, BrightFloor)));
        }

        // The Lab's CSS colour for a tint at a linear opacity: "#RRGGBB@a" (a to three decimals)
        public static string Css(string tint, double op)
        {
            var c = ThemeTableRule.Rgba(tint) ?? new double[] { 0, 0, 0, 1 };
            double lt = Lum(c);
            bool dark = lt < 0.18;
            double lu = dark ? 1 : 0, lc = op * lt + (1 - op) * lu;
            int st = Gamma(lt), sc = Gamma(lc), su = dark ? 255 : 0;
            double a = su == st ? 1 : (double)(su - sc) / (su - st);
            return tint.Substring(0, 7) + "@" + ThemeTableRule.Number(Math.Floor(Math.Max(0, Math.Min(1, a)) * 1000 + 0.5) / 1000);
        }

        // The first set up the style's base chain (eight hops at most) whose mode set holds the token: its value
        private static string Find(ThemeTable table, string style, string mode, Func<TokenSet, string> read)
        {
            var s = table?.Style(style);
            for (int hops = 0; s != null && hops < 8; hops++)
            {
                var set = s.ModeOrNull(mode);
                string v = set != null ? read(set) : null;
                if (v != null) return v;
                s = string.IsNullOrEmpty(s.Base) ? null : table.Style(s.Base);
            }
            return null;
        }

        private static string Numbers(this TokenSet set, string name) => set.All.FirstOrDefault(t => t.Kind == TokenKind.Numbers && t.Name == name)?.Value;
        private static string Colours(this TokenSet set, string name) => set.All.FirstOrDefault(t => t.Kind == TokenKind.Colours && t.Name == name)?.Value;

        private static double Lin(double c)
        {
            c /= 255;
            return c <= 0.04045 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
        }

        private static int Gamma(double l)
        {
            double c = l <= 0.0031308 ? l * 12.92 : 1.055 * Math.Pow(l, 1 / 2.4) - 0.055;
            // - JavaScript's Math.round: half up
            return (int)Math.Floor(Math.Max(0, Math.Min(1, c)) * 255 + 0.5);
        }

        private static double Lum(IReadOnlyList<double> c) => 0.2126 * Lin(c[0]) + 0.7152 * Lin(c[1]) + 0.0722 * Lin(c[2]);
    }

    // One style's glass in one mode: tint, the opacity drawn (the cell or the style's own), the style's own, the sheet's colour, Bright light's
    public sealed class GlassAt
    {
        public readonly string Tint;
        public readonly double Opacity;
        public readonly double Own;
        public readonly string Css;
        public readonly string Bright;

        public GlassAt(string tint, double opacity, double own, string css, string bright)
        {
            Tint = tint;
            Opacity = opacity;
            Own = own;
            Css = css;
            Bright = bright;
        }
    }
}
