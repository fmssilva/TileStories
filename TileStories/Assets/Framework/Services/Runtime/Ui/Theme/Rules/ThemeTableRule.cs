using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace TileStories.Services
{
    // Every token's value for one look, in the order the Lab first laid each name (a later set changes a value, never its place)
    public sealed class ResolvedTheme
    {
        private readonly List<string> names = new List<string>();
        private readonly Dictionary<string, string> values = new Dictionary<string, string>();

        public IReadOnlyList<string> Names => names;

        public string this[string name] => values.TryGetValue(name ?? "", out var v) ? v : null;

        public bool Has(string name) => values.ContainsKey(name ?? "");

        internal void Set(string name, string value)
        {
            if (!values.ContainsKey(name)) names.Add(name);
            values[name] = value;
        }
    }

    // The theme table resolved for a look (the Lab's core/theme.js themeResolve; the port of test10g's per-cell check): what every
    // token is for a mode and the knobs' picks, laid in Unity's order:
    //   - every style's palette, the shared values, the card-level metrics, the mode's values;
    //   - each knob's picked option in ThemeTable.KnobOrder (the style of the catalogue first): its shared values, then its mode's;
    //   - the style's derived glass (GlassRule: --ts-glass-over and --ts-glass-read);
    //   - the text step last: every --ts-size-* times the step (TextStepRule.Size: a tenth of a pixel, the 13 pt floor);
    //   - a role last: the value of the token it names, as the browser resolves var() (four hops at most).
    // An option the table lacks lays nothing. Pure: the table and the picks are arguments. The ThemeController and the probes read
    // the same values through the generated sheet; this is their reference.
    public static class ThemeTableRule
    {
        private static readonly Regex Ref = new Regex("^--ts-[a-z0-9-]+$");
        private static readonly Regex Colour = new Regex("^#([0-9A-Fa-f]{6})(?:@([0-9.]+))?$");

        // picks: knob -> option ("style" -> "balloons", "accent" -> "cobalt", ...); text: a step key (s, m, l, xl; else m)
        public static ResolvedTheme Resolve(ThemeTable table, string mode, IReadOnlyDictionary<string, string> picks, string text = TextStepRule.Medium)
        {
            if (table == null) throw new ArgumentNullException(nameof(table));
            var r = new ResolvedTheme();
            void Lay(TokenSet set)
            {
                if (set == null) return;
                foreach (var t in set.InOrder()) r.Set(t.Name, t.Value);
            }
            foreach (var s in table.StyleDefs) Lay(s.Palette);
            Lay(table.Shared);
            Lay(table.Card);
            Lay(table.ModeOrNull(mode));
            foreach (var k in ThemeTable.KnobOrder)
            {
                string option = picks != null && picks.TryGetValue(k, out var p) ? p : "";
                var o = table.Option(k, option);
                if (o == null) continue;
                Lay(o.Shared);
                Lay(o.ModeOrNull(mode));
            }
            var glass = GlassRule.At(table, picks != null && picks.TryGetValue("style", out var st) ? st : "", mode);
            if (glass != null)
            {
                r.Set(GlassRule.Over, glass.Css);
                r.Set(GlassRule.Read, glass.Css);
                r.Set(GlassRule.Tab, glass.Css);
            }
            double step = TextStepRule.Step(text);
            if (step != 1)
                foreach (var n in r.Names.Where(n => n.StartsWith("--ts-size-")).ToList())
                    r.Set(n, Stepped(r[n], step));
            foreach (var n in r.Names.ToList())
            {
                string v = r[n];
                int hops = 0;
                while (RefOf(v) != null && r.Has(v) && hops++ < 4) v = r[v];
                r.Set(n, v);
            }
            return r;
        }

        // A role's target: the token a value names ("--ts-line"), or null for a plain value (the Lab's themeRef)
        public static string RefOf(string value) => value != null && Ref.IsMatch(value) ? value : null;

        // A size times a text step, written as px (the Lab's themeStepped: parseFloat, a tenth of a pixel, the floor)
        public static string Stepped(string value, double step) => Number(TextStepRule.Size(Leading(value), step)) + "px";

        // "#RRGGBB" or "#RRGGBB@alpha" -> r, g, b (0-255) and alpha; null when the value is not a colour (the Lab's themeRgba)
        public static double[] Rgba(string value)
        {
            var m = Colour.Match((value ?? "").Trim());
            if (!m.Success) return null;
            int n = int.Parse(m.Groups[1].Value, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
            double a = m.Groups[2].Success ? double.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture) : 1;
            return new double[] { n >> 16 & 255, n >> 8 & 255, n & 255, a };
        }

        // A number as JavaScript writes it (String(n)): 17, 25.5, 0.549019635
        public static string Number(double n) => n.ToString("R", CultureInfo.InvariantCulture);

        // JavaScript's parseFloat on the value's leading number ("16px" -> 16); 0 when there is none
        public static double Leading(string value)
        {
            var m = Regex.Match(value ?? "", @"^\s*[-+]?(\d+\.?\d*|\.\d+)([eE][-+]?\d+)?");
            return m.Success ? double.Parse(m.Value, CultureInfo.InvariantCulture) : 0;
        }
    }
}
