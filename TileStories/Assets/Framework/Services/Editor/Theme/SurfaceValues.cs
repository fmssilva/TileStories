// The App tab level 1-3 values, read from valores.md.
// Each token per look as the theme stores it («—» = none; glass / solid / inverse = the one glass, the glass tint opaque, or the other mode's tint opaque);
// geometry in words becomes its own token (the top band's height and mask), a line's gradient its stops and mid share; a pick stays words.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Editor
{
    public static class SurfaceValues
    {
        public const string ValoresPath = "../proj_guides/domains/app-tab/valores.md";
        public static readonly (string style, string mode)[] Looks = { ("glass", "light"), ("glass", "dark"), ("balloons", "light"), ("balloons", "dark") };

        public sealed class Cell
        {
            public string Token, Style, Mode, Text;
            public TokenKind Kind;
            public bool Pick;
        }

        private static readonly Regex Row = new(@"^\|\s*`(--ts-[a-z0-9-]+)`\s*\|\s*[1-4]\s*\|([^|]*)\|(.*)\|\s*$");
        public const string None = "—", Glass = "glass", Solid = "solid", Inverse = "inverse";
        private static readonly Regex Px = new(@"\(?(-?[\d]+(?:,\d+)?)\s*px");
        private static readonly Regex Spread = new(@"spread\s*[\u2212-]\s*([\d,]+)\s*px");
        private static readonly Regex Reach = new(@"0\s*\u2192\s*(\d+)\s*%");
        private static readonly Regex TopFade = new(@"^\|\s*--ts-surf-top-fade-height\s*\u00b7\s*--ts-surf-top-blur-mask\s*\|\s*(\d+)\s*px;.*?m\u00e1scara\s*(\d+)\s*%");

        public const string DiscPrefix = "--ts-disc-";
        public static readonly string[] BarPrefixes = { "--ts-navbar-", "--ts-commands-", "--ts-topbar-" };
        public static readonly string[] BarNumbers = { "--ts-navbar-height", "--ts-navbar-chosen", "--ts-navbar-bump-half", "--ts-navbar-hi-rise", "--ts-navbar-hi-size" };
        private static readonly Regex DiscMeasure = new(@"^\|\s*(--ts-(?:disc|navbar|commands|topbar)-[^|]*?)\s*\|\s*([^|;]*?)\s*(?:;[^|]*)?\|[^|]*\|\s*$");

        public static string Text() => File.ReadAllText(ValoresPath);

        private static void Measures(List<Cell> cells, string names, string values)
        {
            string[] n = names.Split('\u00b7').Select(x => x.Trim()).ToArray();
            string[] v = values.Replace("px", "").Split('\u00b7').Select(x => x.Trim().Replace(',', '.')).ToArray();
            if (n.Length != v.Length) throw new FormatException(names + ": " + n.Length + " names, " + v.Length + " values");
            string stem = n[0].Substring(0, n[0].LastIndexOf('-'));
            for (int i = 0; i < n.Length; i++)
            {
                string token = n[i].StartsWith("--") ? n[i] : stem + n[i];
                if (Array.IndexOf(BarPrefixes, token.Substring(0, token.IndexOf('-', 5) + 1)) >= 0)
                {
                    bool number = Array.IndexOf(BarNumbers, token) >= 0;
                    Each(cells, token, number ? v[i] : v[i] + "px", number ? TokenKind.Numbers : TokenKind.Lengths);
                    continue;
                }
                if (!token.StartsWith(DiscPrefix)) continue;
                bool stroke = token.EndsWith("stroke");
                Each(cells, token, stroke ? v[i] : v[i] + "px", stroke ? TokenKind.Numbers : TokenKind.Lengths);
            }
        }

        public static List<Cell> Read(string text)
        {
            var cells = new List<Cell>();
            foreach (string raw in text.Split('\n'))
            {
                string line = raw.TrimEnd('\r');
                var m = Row.Match(line);
                if (m.Success) Table(cells, m.Groups[1].Value, m.Groups[2].Value, m.Groups[3].Value.Split('|').Select(v => v.Trim().Trim('`')).ToArray());
                var f = TopFade.Match(line);
                if (f.Success) Fade(cells, f);
                var d = DiscMeasure.Match(line);
                if (d.Success) Measures(cells, d.Groups[1].Value, d.Groups[2].Value);
            }
            return Glassed(cells);
        }

        private static bool IsGlass(string text) => text == Glass || text == Solid || text == Inverse;

        private static List<Cell> Glassed(List<Cell> cells)
        {
            foreach (var c in cells.Where(c => IsGlass(c.Text)).ToList())
            {
                string tintMode = c.Text == Inverse ? (c.Mode == "light" ? "dark" : "light") : c.Mode;
                var tint = cells.FirstOrDefault(x => x.Token == SurfaceRule.GlassTint && x.Style == c.Style && x.Mode == tintMode);
                var alpha = cells.FirstOrDefault(x => x.Token == SurfaceRule.GlassA && x.Style == c.Style && x.Mode == c.Mode);
                if (tint == null || alpha == null || !VolumeRule.TryColour(tint.Text, out var colour))
                    throw new FormatException(c.Token + ": «" + c.Text + "» needs " + SurfaceRule.GlassTint + " and " + SurfaceRule.GlassA + " in " + c.Style + "/" + c.Mode);
                float a = c.Text == Glass ? float.Parse(alpha.Text, NumberStyles.Float, CultureInfo.InvariantCulture) : 1f;
                c.Text = string.Format(CultureInfo.InvariantCulture, "rgba({0},{1},{2},{3})", Mathf.RoundToInt(colour.r * 255f), Mathf.RoundToInt(colour.g * 255f), Mathf.RoundToInt(colour.b * 255f), a);
            }
            return cells;
        }

        private static void Table(List<Cell> cells, string token, string about, string[] values)
        {
            if (values.Length != Looks.Length) throw new FormatException(token + ": " + values.Length + " looks, not 4");
            for (int i = 0; i < Looks.Length; i++)
            {
                if (values[i] == None) continue;
                if (IsGlass(values[i])) { cells.Add(new Cell { Token = token, Style = Looks[i].style, Mode = Looks[i].mode, Text = values[i], Kind = TokenKind.Colours }); continue; }
                if (token.StartsWith(ButtonStateRule.PickPrefix) || token.StartsWith(ComponentPicks.Prefix)) { cells.Add(new Cell { Token = token, Style = Looks[i].style, Mode = Looks[i].mode, Text = values[i], Pick = true }); continue; }
                if (values[i].StartsWith(LineRule.GradientHead)) Stops(cells, token, i, values[i]);
                else Add(cells, token, i, values[i], KindOf(values[i]));
            }
            if (token == SurfaceRule.SunkShadowBlur) Each(cells, SurfaceRule.SunkShadowSpread, "-" + Number(Spread, about) + "px", TokenKind.Lengths);
            if (token == SurfaceRule.Gradient) Each(cells, SurfaceRule.GradientReach, Pct(Number(Reach, about)), TokenKind.Numbers);
            var width = new Dictionary<string, string>
            {
                [SurfaceRule.SunkEdge] = SurfaceRule.SunkEdgeWidth, [SurfaceRule.SunkRing] = SurfaceRule.SunkRingWidth,
                [SurfaceRule.SunkLip] = SurfaceRule.SunkLipWidth, [SurfaceRule.SunkLipOut] = SurfaceRule.SunkLipOutWidth,
            };
            if (width.TryGetValue(token, out string w)) Each(cells, w, Number(Px, about) + "px", TokenKind.Lengths);
        }

        private static void Stops(List<Cell> cells, string token, int look, string gradient)
        {
            var stops = LineRule.GradientStops(gradient);
            if (stops.Count < 2 || stops.Count > 3) throw new FormatException(token + ": a line gradient has 2 or 3 stops, not " + stops.Count);
            Add(cells, token + LineRule.Top, look, stops[0].colour, TokenKind.Colours);
            if (stops.Count == 3)
            {
                Add(cells, token + LineRule.Mid, look, stops[1].colour, TokenKind.Colours);
                Add(cells, token + LineRule.MidAt, look, (stops[1].at ?? 0.5f).ToString("0.###", CultureInfo.InvariantCulture), TokenKind.Numbers);
            }
            Add(cells, token + LineRule.Bottom, look, stops[stops.Count - 1].colour, TokenKind.Colours);
        }

        private static void Fade(List<Cell> cells, Match f)
        {
            string a(int g) => Pct(f.Groups[g].Value);
            Each(cells, SurfaceRule.TopFadeHeight, f.Groups[1].Value + "px", TokenKind.Lengths);
            Each(cells, SurfaceRule.TopBlurMask, a(2), TokenKind.Numbers);
        }

        private static void Each(List<Cell> cells, string token, string value, TokenKind kind)
        {
            for (int i = 0; i < Looks.Length; i++) Add(cells, token, i, value, kind);
        }

        private static void Add(List<Cell> cells, string token, int look, string value, TokenKind kind) =>
            cells.Add(new Cell { Token = token, Style = Looks[look].style, Mode = Looks[look].mode, Text = value, Kind = kind });

        private static string Number(Regex r, string about)
        {
            var m = r.Match(about);
            if (!m.Success) throw new FormatException("no number in '" + about.Trim() + "'");
            return m.Groups[1].Value.Replace(',', '.');
        }

        private static string Pct(string percent) =>
            (float.Parse(percent, CultureInfo.InvariantCulture) / 100f).ToString("0.###", CultureInfo.InvariantCulture);

        public static TokenKind KindOf(string v)
        {
            if (ThemeShadowText.IsStops(v)) return TokenKind.Gradients;
            if (v.Contains(",") && v.Contains("px")) return TokenKind.Shadows;
            if (v.StartsWith("rgb") || v.StartsWith("#")) return TokenKind.Colours;
            if (v.EndsWith("px")) return TokenKind.Lengths;
            return TokenKind.Numbers;
        }
    }
}
