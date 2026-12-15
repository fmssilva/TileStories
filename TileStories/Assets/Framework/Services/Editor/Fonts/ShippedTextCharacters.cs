using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Editor
{
    // Every character a visitor can be shown, each with one place it comes from: the base set, every word of the framework's word
    // files (each domain's <Domain>.words.json), every option label of the block kinds and every string of the wall's data (its
    // content and its own wording, words/card.json). ONE list for the
    // two readers that must agree: FontAtlasBuilder, which puts these glyphs in the static atlases, and ShippedTextGlyphTests, which fails
    // naming the character and its source the day a text holds one an atlas lacks (_3.3 R12.3; the marker fonts since _3.2 step 13).
    public static class ShippedTextCharacters
    {
        public const string WallDataFolder = EditorPaths.DefaultWallData;

        // Printable ASCII and the Portuguese letters, upper and lower case: what any marker label of a Latin / Portuguese wall may hold even
        // before a config types it (a POI renamed live in the POI Editor must not need a font rebuild)
        public const string BaseCharacters =
            " !\"#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`abcdefghijklmnopqrstuvwxyz{|}~" +
            "ÀÁÂÃÇÉÊÍÓÔÕÚÜ" +
            "àáâãçéêíóôõúü";

        // The characters the interface's words hold that no theme face has a glyph for: signs the Lab's browser draws from a system
        // font, each in a word of a screen Unity has not built yet. They are left out of the list (no atlas can hold them). Shrink-only:
        // the block that builds the word's screen gives it an icon or a face that has it, and its line goes (ShippedTextGlyphTests
        // fails on a line no word needs or a face now has).
        public static readonly IReadOnlyDictionary<char, string> NoGlyphYet = new Dictionary<char, string>
        {
            ['\u2713'] = "the check mark of AppShell's st_heard: an icon when that screen is built",
            ['\u2726'] = "the star of Guide's settings_tips_off_note: an icon when the guide's tips are built",
            ['\u23F8'] = "the pause sign of Guide's gd_tryhow_pause: an icon when the guide's try-how is built",
            ['\u25CF'] = "the on-the-wall dot of Media's md_gal_strip: the amber wall dot (an element) in the low dock's head (U-MD4b part 2)",
        };

        // The character -> where it was first met. Throws when a source is missing (a list built without it would be silently short).
        // interfaceWords false: what a marker's label can hold (the base set, the kinds' option labels, the wall's data), never an
        // interface word (no screen's label is drawn in a marker font)
        public static Dictionary<char, string> Collect(bool interfaceWords = true)
        {
            var found = new Dictionary<char, string>();
            Add(found, BaseCharacters, "the base set");
            if (interfaceWords)
                foreach (var met in WordCharacters())
                    if (!NoGlyphYet.ContainsKey(met.Key) && !found.ContainsKey(met.Key)) found[met.Key] = met.Value;
            foreach (var kind in BlockRegistry.Shared.All)
                foreach (var field in kind.Fields)
                    if (field.OptionLabels != null)
                        foreach (string label in field.OptionLabels)
                            Add(found, label, "the option labels of " + kind.Key + "." + field.Key);
            var config = TileStories.Wall.AuthoringWallDataSource.LoadFolder(WallDataFolder);
            if (config == null) throw new InvalidOperationException("[Fonts] the wall's data does not load: " + WallDataFolder);
            WalkStrings(config, s => Add(found, s, "the wall's data"));
            return found;
        }

        // Every character of every framework word file (each domain's <Domain>.words.json), with the word it was first met in
        public static Dictionary<char, string> WordCharacters()
        {
            var found = new Dictionary<char, string>();
            var wordFiles = WordImportMenu.WordFilePaths(FrameworkPaths.Framework);
            if (wordFiles.Count == 0) throw new InvalidOperationException("[Fonts] no word file under " + FrameworkPaths.Framework);
            foreach (string path in wordFiles)
            {
                var file = WordImportMenu.ReadFile(File.ReadAllText(path, System.Text.Encoding.UTF8));
                foreach (var word in file.words)
                    foreach (var cell in word.cells)
                        Add(found, cell.value, Path.GetFileName(path) + " word " + word.key + " (" + cell.key + ")");
            }
            return found;
        }

        private static void Add(Dictionary<char, string> found, string text, string where)
        {
            if (string.IsNullOrEmpty(text)) return;
            foreach (char c in text)
            {
                // - a line break or a tab is layout, never a glyph
                if (char.IsControl(c) || found.ContainsKey(c)) continue;
                found[c] = where;
            }
        }

        // Every string field reachable from `node` (the config's serializable classes and their lists: a JsonUtility tree, no cycles)
        private static void WalkStrings(object node, Action<string> visit)
        {
            if (node == null) return;
            foreach (var field in node.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
            {
                object value = field.GetValue(node);
                if (value is string s) visit(s);
                else if (value is IList list)
                {
                    foreach (object item in list)
                        if (item is string si) visit(si);
                        else if (item != null && item.GetType().IsClass) WalkStrings(item, visit);
                }
                else if (value != null && field.FieldType.IsClass && field.FieldType.IsSerializable) WalkStrings(value, visit);
            }
        }
    }
}
