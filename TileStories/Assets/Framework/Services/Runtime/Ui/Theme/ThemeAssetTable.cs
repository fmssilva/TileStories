using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The ThemeAsset read as the kit's ThemeTable, values written the Lab's way.
    // The ThemeAsset as the kit's ThemeTable (decision: the asset stays the source; the table is a view of it): what the generator
    // (GeneratedSheetSpec), the parity test (ThemeTableRule) and the cells (ThemeCellRule) read. Every value is written the Lab's way
    // ("#RRGGBB@a", "16px", "0.22s", "ease-out-cubic", a role's token name), so the table compares with the Lab's own by text.
    // The card-level metrics (the Lab's card set: pill and chip radii, the system edge...) are the asset's too, on the app root.
    public static class ThemeAssetTable
    {
        // The asset as a table (built fresh each call: the Editor and tests read it, never a frame loop)
        public static ThemeTable ToTable(this ThemeAsset asset)
        {
            if (asset == null) throw new ArgumentNullException(nameof(asset));
            var t = new ThemeTable(asset.Key, asset.DefaultMode);
            Fill(t.Shared, asset.Shared);
            Fill(t.Card, asset.Card);
            foreach (var m in asset.Modes) Fill(t.AddMode(m.key), m.tokens);
            var type = asset.Type;
            if (type != null)
                t.Type = new ThemeTypeDef(type.displayFont, type.displayWeight, type.bodyFont, type.bodyMediumFont, type.bodyBoldFont);
            t.Formats.AddRange(asset.Formats);
            t.FormatRule = asset.FormatRule ?? new FormatRuleSettings();
            foreach (var k in asset.Knobs)
            {
                var o = new KnobOptionDef(k.knob, k.option, k.state, k.style ?? "");
                t.Knobs.Add(o);
                Fill(o.Shared, k.shared);
                foreach (var m in k.modes) Fill(o.ModeSet(m.key), m.tokens);
                if (k.cut != null && k.cut.Count > 0) Fill(o.Cut = new TokenSet(), k.cut);
                foreach (var own in k.own) o.Own[own.knob] = own.option;
                if (!string.IsNullOrEmpty(k.displayFont)) o.Type = new ThemeTypeDef(k.displayFont);
            }
            foreach (var st in asset.Styles)
            {
                var d = new StyleDef(st.key, st.name, st.@base, st.material, st.state);
                t.StyleDefs.Add(d);
                Fill(d.Palette, st.palette);
                Fill(d.Shared, st.shared);
                foreach (var m in st.modes) Fill(d.ModeSet(m.key), m.tokens);
                foreach (var own in st.own) d.Own[own.knob] = own.option;
                if (!string.IsNullOrEmpty(st.displayFont)) d.Type = new ThemeTypeDef(st.displayFont);
            }
            foreach (var th in asset.Themes) t.ThemeStyles.Add(new KeyValuePair<string, string>(th.theme, th.style));
            foreach (var m in asset.Materials)
            {
                var d = new MaterialDef(m.key, m.name, m.cls, m.glass);
                foreach (var o in m.options) d.Options.Add(new MaterialOptionDef(o.key, o.name, o.values, o.value));
                t.Materials.Add(d);
            }
            t.HandLines.AddRange(asset.HandLines);
            return t;
        }

        // One asset set into a table set, kind by kind (the TokenKind order; each kind keeps the asset's order)
        public static void Fill(TokenSet into, ThemeTokenSet from)
        {
            if (from == null) return;
            void Add<T>(List<ThemeToken<T>> list, TokenKind kind, Func<T, string> text)
            {
                foreach (var tk in list)
                    into.Add(new TokenDef(tk.name, kind, string.IsNullOrEmpty(tk.role) ? text(tk.value) : tk.role, tk.state));
            }
            Add(from.colours, TokenKind.Colours, ColourText);
            Add(from.lengths, TokenKind.Lengths, LengthText);
            Add(from.numbers, TokenKind.Numbers, Number);
            Add(from.durations, TokenKind.Durations, s => Number(s) + "s");
            Add(from.easings, TokenKind.Easings, EaseText);
            Add(from.tints, TokenKind.Tints, Number);
            Add(from.shadows, TokenKind.Shadows, ThemeShadowText.Write);
            // - a fade's stops sit with the shadows in the Lab's table (its text kind; U-CL K9b)
            Add(from.fadeStops, TokenKind.Shadows, ThemeShadowText.WriteStops);
            Add(from.gradients, TokenKind.Gradients, s => s ?? "");
        }

        // A colour the Lab's way: #RRGGBB, then @alpha when not opaque
        public static string ColourText(Color c)
        {
            string hex = "#" + Byte(c.r) + Byte(c.g) + Byte(c.b);
            return c.a >= 1f ? hex : hex + "@" + Number(c.a);
        }

        public static string LengthText(ThemeLength l) =>
            Number(l.value) + (l.unit == ThemeLengthUnit.Percent ? "%" : l.unit == ThemeLengthUnit.Em ? "em" : l.unit == ThemeLengthUnit.Deg ? "deg" : "px");

        // EaseOutCubic -> ease-out-cubic (USS's own keyword, the Lab's name)
        public static string EaseText(EasingMode e)
        {
            string n = e.ToString();
            var s = new System.Text.StringBuilder();
            for (int i = 0; i < n.Length; i++)
            {
                if (i > 0 && char.IsUpper(n[i])) s.Append('-');
                s.Append(char.ToLowerInvariant(n[i]));
            }
            return s.ToString();
        }

        public static string Number(float v) => v.ToString("R", CultureInfo.InvariantCulture);

        private static string Byte(float v) => Mathf.Clamp(Mathf.RoundToInt(v * 255f), 0, 255).ToString("X2");
    }
}
