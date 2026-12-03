using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Editor
{
    // Lays the Lab's theme table into the ThemeAsset, keeping Unity's named exceptions.
    // Lays a ThemeTable (the Lab's theme, from the kit's exporter) into a ThemeAsset: every token, option, style's own picks, cut set
    // and display face, each value parsed into the asset's kind. Lab-only tokens stay out. Notes the asset already holds are kept by
    // name. One Undo step. Run again when the Lab's theme moves; the parity test then shows nothing left.
    public static class ThemeTableImport
    {
        // Where Unity keeps its own value over the Lab's, each with its reason (the parity test lists these as the named differences):
        // mode ("" = shared), token, Unity's value as the Lab writes it
        public static readonly (string mode, string token, string value, string reason)[] UnityKeeps =
        {
            ("dark", "--ts-surface-2", "#26231F", "the Lab's #302D28 fails Unity's linear-light contrast audit (ThemeContrastTests): --ts-line 4.40, " +
                "status-3 4.47, status-4 4.18 under 4.5; --ts-wrong 6.80 under 7; --ts-ink-2 APCA 74.6 under 75"),
        };

        // Replace the asset's values with the table's
        public static void Apply(ThemeAsset asset, ThemeTable table)
        {
            if (asset == null || table == null) throw new ArgumentNullException(asset == null ? nameof(asset) : nameof(table));
            var notes = NotesOf(asset);
            var shared = SetOf(table.Shared, notes);
            var card = SetOf(table.Card, notes);
            var modes = table.Modes.Select(m => new ThemeMode { key = m.Key, tokens = SetOf(m.Tokens, notes) }).ToList();
            foreach (var keep in UnityKeeps)
            {
                var set = keep.mode == "" ? shared : keep.mode == "card" ? card : modes.First(m => m.key == keep.mode).tokens;
                if (!Keep(set, keep.token, keep.value)) throw new ArgumentException("Unity keeps " + keep.token + " in " + keep.mode + ", which the table lacks");
            }
            var knobs = table.Knobs.Select(o => new ThemeKnobOption
            {
                knob = o.Knob,
                option = o.Option,
                style = o.Style,
                state = o.State,
                shared = SetOf(o.Shared, notes),
                modes = o.Modes.Select(m => new ThemeMode { key = m.Key, tokens = SetOf(m.Tokens, notes) }).ToList(),
                cut = o.Cut != null ? SetOf(o.Cut, notes) : new ThemeTokenSet(),
                own = o.Own.Select(kv => new ThemeKnobOwn { knob = kv.Key, option = kv.Value }).Concat(OwnBeyondTheKnobs(asset, o)).ToList(),
                displayFont = o.Type?.DisplayFont ?? "",
            }).ToList();
            Undo.RecordObject(asset, "Import the Lab's theme");
            asset.ReplaceValues(shared, card, modes, knobs);
            EditorUtility.SetDirty(asset);
        }

        // A style's own picks the asset holds for keys that are no theme knob (data another domain declares on the style, e.g. On tap's
        // recipe, OnTapComposeRule.StyleRecipeKey): the Lab's theme table does not carry them, so a re-import keeps them
        private static IEnumerable<ThemeKnobOwn> OwnBeyondTheKnobs(ThemeAsset asset, KnobOptionDef option) =>
            (asset.Knobs.FirstOrDefault(k => k.knob == option.Knob && k.option == option.Option && k.style == option.Style)?.own ?? new List<ThemeKnobOwn>())
            .Where(own => !ThemeTable.KnobOrder.Contains(own.knob) && !option.Own.ContainsKey(own.knob));

        // Unity's own value of one token over the table's, in its kind (a colour, a length or a number)
        private static bool Keep(ThemeTokenSet set, string name, string value)
        {
            var def = new TokenDef(name, TokenKind.Colours, value);
            int i;
            if ((i = set.colours.FindIndex(t => t.name == name)) >= 0) { var t = set.colours[i]; t.value = Colour(def); set.colours[i] = t; return true; }
            if ((i = set.lengths.FindIndex(t => t.name == name)) >= 0) { var t = set.lengths[i]; t.value = Length(def); set.lengths[i] = t; return true; }
            if ((i = set.numbers.FindIndex(t => t.name == name)) >= 0) { var t = set.numbers[i]; t.value = Float(def, value); set.numbers[i] = t; return true; }
            return false;
        }

        private static Dictionary<string, string> NotesOf(ThemeAsset asset)
        {
            var notes = new Dictionary<string, string>();
            void Take(ThemeTokenSet s)
            {
                if (s == null) return;
                foreach (var t in s.colours) Keep(t.name, t.note);
                foreach (var t in s.lengths) Keep(t.name, t.note);
                foreach (var t in s.numbers) Keep(t.name, t.note);
                foreach (var t in s.durations) Keep(t.name, t.note);
                foreach (var t in s.easings) Keep(t.name, t.note);
            }
            void Keep(string name, string note)
            {
                if (!string.IsNullOrWhiteSpace(note) && !notes.ContainsKey(name)) notes[name] = note;
            }
            Take(asset.Shared);
            foreach (var m in asset.Modes) Take(m.tokens);
            return notes;
        }

        // One table set as an asset set; a value that does not parse as its kind is refused, naming the token
        private static ThemeTokenSet SetOf(TokenSet from, IReadOnlyDictionary<string, string> notes)
        {
            var s = new ThemeTokenSet();
            foreach (var t in from.InOrder())
            {
                if (t.LabOnly) continue;
                string role = ThemeTableRule.RefOf(t.Value) ?? "";
                string note = notes.TryGetValue(t.Name, out var n) ? n : "";
                bool r = role != "";
                switch (t.Kind)
                {
                    case TokenKind.Colours: s.colours.Add(Tok(t, r ? default : Colour(t), role, note)); break;
                    case TokenKind.Lengths: s.lengths.Add(Tok(t, r ? default : Length(t), role, note)); break;
                    case TokenKind.Numbers: s.numbers.Add(Tok(t, r ? 0f : Float(t, t.Value), role, note)); break;
                    case TokenKind.Durations: s.durations.Add(Tok(t, r ? 0f : Float(t, t.Value.TrimEnd('s')), role, note)); break;
                    case TokenKind.Easings: s.easings.Add(Tok(t, r ? default : Ease(t), role, note)); break;
                    case TokenKind.Tints: s.tints.Add(Tok(t, r ? 0f : Float(t, t.Value), role, note)); break;
                    case TokenKind.Shadows: s.shadows.Add(Tok(t, t.Value, "", note)); break;
                    case TokenKind.Gradients: s.gradients.Add(Tok(t, t.Value, "", note)); break;
                }
            }
            return s;
        }

        private static ThemeToken<T> Tok<T>(TokenDef t, T value, string role, string note) =>
            new ThemeToken<T> { name = t.Name, value = value, role = role, state = t.State, note = note };

        private static Color Colour(TokenDef t)
        {
            var c = ThemeTableRule.Rgba(t.Value) ?? throw new ArgumentException(t.Name + ": '" + t.Value + "' is not a colour");
            return new Color((float)(c[0] / 255.0), (float)(c[1] / 255.0), (float)(c[2] / 255.0), (float)c[3]);
        }

        private static ThemeLength Length(TokenDef t)
        {
            string v = t.Value.Trim();
            var unit = v.EndsWith("%") ? ThemeLengthUnit.Percent : v.EndsWith("em") ? ThemeLengthUnit.Em : ThemeLengthUnit.Px;
            string num = v.EndsWith("%") ? v.TrimEnd('%') : v.EndsWith("em") ? v.Substring(0, v.Length - 2) : v.EndsWith("px") ? v.Substring(0, v.Length - 2) : v;
            return new ThemeLength { value = Float(t, num), unit = unit };
        }

        private static float Float(TokenDef t, string text)
        {
            if (!float.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var f))
                throw new ArgumentException(t.Name + ": '" + t.Value + "' is not a number");
            return f;
        }

        private static EasingMode Ease(TokenDef t)
        {
            string name = string.Concat(t.Value.Split('-').Select(w => w.Length == 0 ? "" : char.ToUpperInvariant(w[0]) + w.Substring(1)));
            if (!Enum.TryParse(name, out EasingMode e)) throw new ArgumentException(t.Name + ": '" + t.Value + "' is no UI Toolkit easing");
            return e;
        }
    }
}
