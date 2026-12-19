// Writes a ThemeAsset as the ONE theme stylesheet every UI Toolkit panel reads (M2.0, decision 1): GeneratedSheetSpec.Rules in order
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Editor
{
    public static class ThemeUssGenerator
    {
        public const string GeneratedFolder = FrameworkPaths.ThemeGenerated;
        private const int NoteWidth = 128;

        private static readonly Regex TokenName = new(@"^--[a-z0-9-]+$");

        public static string PathFor(ThemeAsset theme) => GeneratedFolder + "/Theme." + theme.Key + ".uss";

        public static string Generate(ThemeAsset theme, string assetPath)
        {
            if (theme == null) throw new ArgumentNullException(nameof(theme));
            if (theme.Modes.Count == 0) throw new ArgumentException("Theme '" + theme.Key + "' has no mode: nothing to generate");
            RequireNames(theme);
            RequireSameColours(theme);
            var library = theme.Type?.fontLibrary;
            var rules = GeneratedSheetSpec.Rules(theme.ToTable(), key => library != null);
            var notes = NotesOf(theme);
            string root = GeneratedSheetSpec.Root(theme.ToTable());
            var text = new StringBuilder();
            text.Append("/* GENERATED from ").Append(assetPath).Append(" by ThemeUssGenerator -- do not edit by hand: change the asset and\n");
            text.Append("   press Regenerate USS in its Inspector (ThemeUssStaleTests fails while this file is stale).\n");
            text.Append("   The theme's tokens on the app root ThemeController marks: one sheet, every look a root class; every screen inherits them. */\n");
            for (int i = 0; i < rules.Count; i++)
            {
                var merged = new List<SheetDeclaration>();
                string selector = rules[i].Selector;
                for (; i < rules.Count && rules[i].Selector == selector; i++) merged.AddRange(rules[i].Declarations.Where(d => d.InUss && !IsEm(d)));
                i--;
                var shown = merged.Where((d, k) => merged.FindLastIndex(x => x.Name == d.Name) == k).ToList();
                if (shown.Count == 0) continue;
                text.Append('\n').Append(selector).Append(" {\n");
                foreach (var d in shown)
                {
                    if (notes.TryGetValue(d.Name, out var note)) { AppendNote(text, note); notes.Remove(d.Name); }
                    bool font = d.Kind == null && d.Name.StartsWith("--ts-font-");
                    text.Append("    ").Append(d.Name).Append(": ").Append(font ? FontUrl(theme, d.Uss, d.Name.EndsWith("-halo")) : d.Uss).Append(";\n");
                }
                if (selector == root && shown.Any(d => d.Name == "--ts-font-body")) text.Append("    -unity-font-definition: var(--ts-font-body);\n");
                text.Append("}\n");
            }
            AppendDisplaySelectors(text, theme, root);
            AppendMediumRole(text, theme, root);
            return text.ToString();
        }

        private static bool IsEm(SheetDeclaration d) => d.Kind == TokenKind.Lengths && d.Uss.EndsWith("em");

        private static void RequireNames(ThemeAsset theme)
        {
            void Check(ThemeTokenSet set, string where)
            {
                if (set == null) return;
                var seen = new HashSet<string>();
                foreach (string name in Names(set))
                {
                    if (name == null || !TokenName.IsMatch(name))
                        throw new ArgumentException(where + ": '" + name + "' is not a USS custom property name (--lowercase-words)");
                    if (!seen.Add(name)) throw new ArgumentException(where + ": " + name + " is defined twice");
                }
            }
            Check(theme.Shared, theme.Key + "/shared");
            Check(theme.Card, theme.Key + "/card");
            foreach (var m in theme.Modes) Check(m.tokens, theme.Key + "/" + m.key);
            foreach (var k in theme.Knobs)
            {
                string where = theme.Key + "/" + k.knob + "-" + k.option;
                Check(k.shared, where);
                Check(k.cut, where + "/cut");
                foreach (var m in k.modes) Check(m.tokens, where + "/" + m.key);
            }
        }

        private static void RequireSameColours(ThemeAsset theme)
        {
            var first = theme.Modes[0];
            var expected = new HashSet<string>(first.tokens.colours.Select(t => t.name));
            foreach (var mode in theme.Modes.Skip(1))
            {
                var names = new HashSet<string>(mode.tokens.colours.Select(t => t.name));
                string missing = expected.FirstOrDefault(n => !names.Contains(n)) ?? names.FirstOrDefault(n => !expected.Contains(n));
                if (missing != null)
                    throw new ArgumentException(theme.Key + ": modes '" + first.key + "' and '" + mode.key + "' differ at colour " + missing +
                        " -- every mode defines the same colours");
            }
        }

        private static readonly Regex OneClass = new(@"^\.[a-z0-9_-]+$");

        private static void AppendDisplaySelectors(StringBuilder text, ThemeAsset theme, string root)
        {
            var type = theme.Type;
            if (type == null || type.fontLibrary == null || type.displaySelectors.Count == 0) return;
            text.Append('\n');
            for (int i = 0; i < type.displaySelectors.Count; i++)
            {
                string selector = type.displaySelectors[i];
                if (selector == null || !OneClass.IsMatch(selector))
                    throw new ArgumentException(theme.Key + "/type: display selector '" + selector + "' is not one class (.lowercase-words)");
                text.Append(root).Append(' ').Append(selector).Append(i < type.displaySelectors.Count - 1 ? ",\n" : " {\n");
            }
            text.Append("    -unity-font-definition: var(--ts-font-display);\n");
            text.Append("}\n");
        }

        private static void AppendMediumRole(StringBuilder text, ThemeAsset theme, string root)
        {
            var type = theme.Type;
            if (type == null || type.fontLibrary == null || string.IsNullOrEmpty(type.bodyMediumFont) || type.fontLibrary.GetUiFont(type.bodyMediumFont) == null) return;
            text.Append('\n').Append(root).Append(" .").Append(GeneratedSheetSpec.MediumClass).Append(" {\n");
            text.Append("    -unity-font-definition: var(").Append(GeneratedSheetSpec.BodyMediumFontToken).Append(");\n");
            text.Append("}\n");
        }

        private static string FontUrl(ThemeAsset theme, string key, bool halo)
        {
            var asset = theme.Type.fontLibrary.GetUiFont(key);
            if (asset == null)
                throw new ArgumentException(theme.Key + "/type: font key '" + key + "' has no UI Toolkit font in " + theme.Type.fontLibrary.name);
            if (halo && (asset = FontAtlasBuilder.HaloTwinOf(asset)) == null)
                throw new ArgumentException(theme.Key + "/type: font key '" + key + "' has no halo twin (TileStories > Fonts > Rebuild Theme Font Atlases)");
            return "url(\"/" + AssetDatabase.GetAssetPath(asset) + "\")";
        }

        public static string Write(ThemeAsset theme)
        {
            string path = PathFor(theme);
            Directory.CreateDirectory(GeneratedFolder);
            File.WriteAllText(path, Generate(theme, AssetDatabase.GetAssetPath(theme)), new UTF8Encoding(false));
            AssetDatabase.ImportAsset(path);
            Debug.Log("[Theme] " + path + " regenerated from " + AssetDatabase.GetAssetPath(theme));
            return path;
        }

        private static Dictionary<string, string> NotesOf(ThemeAsset theme)
        {
            var notes = new Dictionary<string, string>();
            void Take(ThemeTokenSet set)
            {
                if (set == null) return;
                foreach (var (name, note) in Notes(set))
                    if (!string.IsNullOrWhiteSpace(note) && !notes.ContainsKey(name)) notes[name] = note;
            }
            Take(theme.Shared);
            Take(theme.Card);
            foreach (var m in theme.Modes) Take(m.tokens);
            return notes;
        }

        private static IEnumerable<(string, string)> Notes(ThemeTokenSet s) =>
            s.colours.Select(t => (t.name, t.note)).Concat(s.lengths.Select(t => (t.name, t.note))).Concat(s.numbers.Select(t => (t.name, t.note)))
                .Concat(s.durations.Select(t => (t.name, t.note))).Concat(s.easings.Select(t => (t.name, t.note))).Concat(s.tints.Select(t => (t.name, t.note)));

        private static IEnumerable<string> Names(ThemeTokenSet s) => Notes(s).Select(n => n.Item1)
            .Concat(s.fontStyles.Select(t => t.name)).Concat(s.shadows.Select(t => t.name)).Concat(s.fadeStops.Select(t => t.name)).Concat(s.gradients.Select(t => t.name)).Concat(s.picks.Select(t => t.name));

        private static void AppendNote(StringBuilder text, string note)
        {
            var line = new StringBuilder("    /* ");
            foreach (string word in Regex.Split(note.Trim(), @"\s+"))
            {
                if (line.Length + word.Length + 1 > NoteWidth && line.Length > 7)
                {
                    text.Append(line.ToString().TrimEnd()).Append('\n');
                    line.Clear().Append("       ");
                }
                line.Append(word).Append(' ');
            }
            text.Append(line.ToString().TrimEnd()).Append(" */\n");
        }
    }
}
