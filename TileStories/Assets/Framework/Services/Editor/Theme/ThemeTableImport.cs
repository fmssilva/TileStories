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
    // Lays a ThemeTable (the Lab's theme.json, LabThemeJson) into a ThemeAsset: every token, knob option, cut set, the style catalogue
    // (own picks, face, palette, material), the Themes and the materials' options, each value parsed into the asset's kind. Lab-only
    // tokens stay out. Notes the asset already holds are kept by name. One Undo step. Menu: TileStories > Theme > Import the Lab's
    // theme (then Regenerate USS in the asset's Inspector); ThemeParityTests then shows nothing left.
    public static class ThemeTableImport
    {
        public const string AssetPath = "Assets/Framework/Services/Runtime/Resources/TileStories/Themes/Theme.default.asset";

        // Import LabExport/theme.json into the shipped theme asset and regenerate its stylesheet
        [MenuItem("TileStories/Theme/Import the Lab's theme")]
        public static void ImportShipped()
        {
            var asset = AssetDatabase.LoadAssetAtPath<ThemeAsset>(AssetPath) ?? throw new InvalidOperationException("no theme asset at " + AssetPath);
            Apply(asset, LabThemeJson.Load().Table);
            AssetDatabase.SaveAssetIfDirty(asset);
            ThemeUssGenerator.Write(asset);
            TsLog.Info("[Theme] imported " + LabThemeJson.ThemePath + " into " + AssetPath + " and regenerated its stylesheet");
        }

        // Where Unity keeps its own value over the Lab's, each with its reason (the parity test lists these as the named differences):
        // mode ("" = shared), token, Unity's value as the Lab writes it
        public static readonly (string mode, string token, string value, string reason)[] UnityKeeps =
        {
            ("dark", "--ts-surface-2", "#26231F", "the Lab's #302D28 fails Unity's linear-light contrast audit (ThemeContrastTests): --ts-line 4.40, " +
                "status-3 4.47, status-4 4.18 under 4.5; --ts-wrong 6.80 under 7; --ts-ink-2 APCA 74.6 under 75"),
        };

        // Tokens the Lab retired that a Unity reader still draws with, each until the round that moves its reader (the parity test lists
        // them as named differences): mode, token, Unity's value as the Lab writes it, reason
        private const string CardSheetGlass = "the card's closed section sheets are their family's glass (SectionSheets, D8); the Lab retired the family " +
            "glass with V7a: out when the card's restyle moves the sheets onto a material";
        private const string AnimateFamily = "MD-623 + Arq 14 dez: the Animate family (md-14 rgb(147,50,34)); its variants keep the Games family's OKLab relation";
        private const string MediaStage = "MD-679 the 3D and 360 tiles' stage: light beige in every look, as the mockup (md-01, ly_gal_s_pd/yd)";
        // A Unity add is a length when it is written in px (mode "": every mode), else a colour of its mode
        public static TokenKind KindOf(string value) => value != null && value.EndsWith("px") ? TokenKind.Lengths : TokenKind.Colours;
        public static readonly (string mode, string token, string value, string reason)[] UnityAdds =
        {
            ("light", "--ts-family-meta-glass", "#DFDAD0@0.55", CardSheetGlass),
            ("dark", "--ts-family-meta-glass", "#282621@0.7", CardSheetGlass),
            ("light", "--ts-family-about-glass", "#F0DAC0@0.55", CardSheetGlass),
            ("dark", "--ts-family-about-glass", "#362614@0.7", CardSheetGlass),
            ("light", "--ts-family-media-glass", "#CED7E5@0.55", CardSheetGlass),
            ("dark", "--ts-family-media-glass", "#1A2332@0.7", CardSheetGlass),
            ("light", "--ts-family-guides-glass", "#CEE0CB@0.55", CardSheetGlass),
            ("dark", "--ts-family-guides-glass", "#1A2A1D@0.7", CardSheetGlass),
            ("light", "--ts-family-stories-glass", "#E4CFDF@0.55", CardSheetGlass),
            ("dark", "--ts-family-stories-glass", "#2C1C2D@0.7", CardSheetGlass),
            ("light", "--ts-family-ar-glass", "#CCE1D8@0.55", CardSheetGlass),
            ("dark", "--ts-family-ar-glass", "#182B27@0.7", CardSheetGlass),
            ("light", "--ts-family-play-glass", "#EFD0C4@0.55", CardSheetGlass),
            ("dark", "--ts-family-play-glass", "#351D17@0.7", CardSheetGlass),
            ("light", "--ts-family-visit-glass", "#DAD2E3@0.55", CardSheetGlass),
            ("dark", "--ts-family-visit-glass", "#241F30@0.7", CardSheetGlass),
            ("light", "--ts-family-community-glass", "#EDDEC2@0.55", CardSheetGlass),
            ("dark", "--ts-family-community-glass", "#332915@0.7", CardSheetGlass),
            ("light", "--ts-family-navigation-glass", "#DDDEC2@0.55", CardSheetGlass),
            ("dark", "--ts-family-navigation-glass", "#262915@0.7", CardSheetGlass),
            ("light", "--ts-family-animate", "#933222", AnimateFamily),
            ("dark", "--ts-family-animate", "#E9A491", AnimateFamily),
            ("light", "--ts-family-animate-ink", "#FFFFFF", AnimateFamily),
            ("dark", "--ts-family-animate-ink", "#14110D", AnimateFamily),
            ("light", "--ts-family-animate-text", "#5C1E13", AnimateFamily),
            ("dark", "--ts-family-animate-text", "#EDCDC6", AnimateFamily),
            ("light", "--ts-family-animate-light", "#D66148@0.549019635", AnimateFamily),
            ("dark", "--ts-family-animate-light", "#D66148@0.419607848", AnimateFamily),
            ("light", "--ts-family-animate-light-2", "#E7AB5D@0.4509804", AnimateFamily),
            ("dark", "--ts-family-animate-light-2", "#E7AB5D@0.298039228", AnimateFamily),
            ("light", "--ts-family-animate-sweep", "#FFFFFF", AnimateFamily),
            ("dark", "--ts-family-animate-sweep", "#E7AB5D@0.4509804", AnimateFamily),
            ("light", "--ts-family-animate-glass", "#E5D0C5@0.55", AnimateFamily),
            ("dark", "--ts-family-animate-glass", "#2E1E19@0.7", AnimateFamily),
            ("light", "--ts-media-stage", "#E2DACD", MediaStage),
            ("dark", "--ts-media-stage", "#CEC6B9", MediaStage),
            ("", "--ts-best-of-height", "212px", "MD-676 the card's Best of mosaic (md-25): its height, the big tile beside two of 102 pt and a gap of 8"),
            ("", "--ts-wow-height", "150px", "MD-142 the wow block's one wide tile (ly_best_c2)"),
            ("", "--ts-subrow-dot-chosen", "30px", "MD-680 the chosen point disc of the periods (md-22: ~30 pt, print over MD-185's 22)"),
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
            foreach (var add in UnityAdds)
            {
                var set = add.mode == "" ? shared : modes.First(m => m.key == add.mode).tokens;
                if (set.colours.Any(t => t.name == add.token) || set.lengths.Any(t => t.name == add.token))
                    throw new ArgumentException("Unity adds " + add.token + ", which the table now holds: drop it from UnityAdds");
                var def = new TokenDef(add.token, KindOf(add.value), add.value);
                if (def.Kind == TokenKind.Lengths) set.lengths.Add(new ThemeToken<ThemeLength> { name = add.token, value = Length(def), note = add.reason });
                else set.colours.Add(new ThemeToken<Color> { name = add.token, value = Colour(def), note = add.reason });
            }
            var knobs = table.Knobs.Where(o => o.Knob != "style").Select(o => new ThemeKnobOption
            {
                knob = o.Knob,
                option = o.Option,
                style = o.Style,
                state = o.State,
                shared = SetOf(o.Shared, notes),
                modes = o.Modes.Select(m => new ThemeMode { key = m.Key, tokens = SetOf(m.Tokens, notes) }).ToList(),
                cut = o.Cut != null ? SetOf(o.Cut, notes) : new ThemeTokenSet(),
                displayFont = o.Type?.DisplayFont ?? "",
            }).ToList();
            var styles = table.StyleDefs.Select(st => new ThemeStyle
            {
                key = st.Option,
                name = st.Name,
                @base = st.Base,
                material = st.Material,
                state = st.State,
                own = st.Own.Select(kv => new ThemeKnobOwn { knob = kv.Key, option = kv.Value }).Concat(OwnBeyondTheKnobs(asset, table, st)).ToList(),
                displayFont = st.Type?.DisplayFont ?? "",
                palette = SetOf(st.Palette, notes),
                shared = SetOf(st.Shared, notes),
                modes = st.Modes.Select(m => new ThemeMode { key = m.Key, tokens = SetOf(m.Tokens, notes) }).ToList(),
            }).ToList();
            var themes = table.ThemeStyles.Select(kv => new ThemeOfStyle { theme = kv.Key, style = kv.Value }).ToList();
            var materials = table.Materials.Select(m => new ThemeMaterial
            {
                key = m.Key,
                name = m.Name,
                cls = m.Class,
                glass = m.Glass,
                options = m.Options.Select(o => new ThemeMaterialOption { key = o.Key, name = o.Name, values = o.Values.ToList(), value = o.Value }).ToList(),
            }).ToList();
            Undo.RecordObject(asset, "Import the Lab's theme");
            asset.ReplaceValues(shared, card, modes, knobs, styles, themes, materials,
                table.HandLines.Select(h => new ThemeHandLine { key = h.key, lo = h.lo, hi = h.hi, breaks = h.breaks }).ToList());
            EditorUtility.SetDirty(asset);
        }

        // A style's own picks the asset holds for keys that are no theme knob (data another domain declares on the style, e.g. On tap's
        // recipe, OnTapComposeRule.StyleRecipeKey): the Lab's theme table does not carry them, so a re-import keeps them
        private static IEnumerable<ThemeKnobOwn> OwnBeyondTheKnobs(ThemeAsset asset, ThemeTable table, StyleDef style) =>
            // - an asset from before the catalogue held them on the style knob's option of the Theme wearing this style
            (asset.Styles.FirstOrDefault(s => s.key == style.Option)?.own
                ?? asset.Knobs.FirstOrDefault(k => k.knob == "style" && table.StyleOf(k.option) == style.Option)?.own ?? new List<ThemeKnobOwn>())
            .Where(own => !ThemeTable.KnobOrder.Contains(own.knob) && !RetiredKnobs.Contains(own.knob) && !style.Own.ContainsKey(own.knob));

        // Knobs the Lab retired (V7a: Glass -> the material's Glass opacity, Block cards -> Roundness): an old style's pick of them is dropped
        private static readonly string[] RetiredKnobs = { "glass", "cards" };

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
                if (t.LabOnly && t.Kind != TokenKind.Shadows) continue;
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

        private static Color Colour(TokenDef t) =>
            ThemeTableRule.Rgba(t.Value) != null ? ThemeAsset.ColourOf(t.Value) : throw new ArgumentException(t.Name + ": '" + t.Value + "' is not a colour");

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
