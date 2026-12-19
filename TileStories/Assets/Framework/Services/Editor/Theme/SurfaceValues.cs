// The App tab's level-1 and level-2 values read from valores.md (never retyped): each token per look, as the theme stores it («—» = the
// look has none). The geometry the table states in words becomes its own token; a line's gradient becomes its stop colours and mid share.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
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
        }

        private static readonly Regex Row = new(@"^\|\s*`(--ts-[a-z0-9-]+)`\s*\|\s*[12]\s*\|([^|]*)\|(.*)\|\s*$");
        public const string None = "—";
        private static readonly Regex Px = new(@"\(?(-?[\d]+(?:,\d+)?)\s*px");
        private static readonly Regex Spread = new(@"spread\s*[\u2212-]\s*([\d,]+)\s*px");
        private static readonly Regex Reach = new(@"0\s*\u2192\s*(\d+)\s*%");
        private static readonly Regex TopFade = new(@"^\|\s*--ts-surf-top-fade\s*\|\s*(\d+)\s*%\s*\u2192\s*(\d+)\s*%\s*a\s*(\d+)\s*%\s*\u2192\s*(\d+)\s*%\s*em\s*(\d+)\s*px;.*?m\u00e1scara\s*(\d+)\s*%");

        public static string Text() => File.ReadAllText(ValoresPath);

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
            }
            return cells;
        }

        private static void Table(List<Cell> cells, string token, string about, string[] values)
        {
            if (values.Length != Looks.Length) throw new FormatException(token + ": " + values.Length + " looks, not 4");
            for (int i = 0; i < Looks.Length; i++)
            {
                if (values[i] == None) continue;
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
            Each(cells, SurfaceRule.TopFade, "0 " + a(1) + ", " + a(3) + " " + a(2) + ", 1 " + a(4), TokenKind.Gradients);
            Each(cells, SurfaceRule.TopFadeHeight, f.Groups[5].Value + "px", TokenKind.Lengths);
            Each(cells, SurfaceRule.TopBlurMask, a(6), TokenKind.Numbers);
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
