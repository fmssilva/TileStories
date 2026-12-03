// POIEditorToolWindow.CardTexts.cs
//
// Partial: 8 Languages & Terms > 8.3 Texts check: a read-only list of the interface's words. One line per language of the wall
// ("EN · words n of m"), then every word with no text in a language, by domain and element (TextsCheckList). No box here: a word
// is edited on its element.

using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor
{
    public partial class POIEditorToolWindow
    {
        // The most missing-word lines drawn; the rest is one closing line with its count
        internal const int TextsCheckMaxLines = 120;

        private static readonly Dictionary<GUIStyle, GUIStyle> TextsCheckStyles = new Dictionary<GUIStyle, GUIStyle>();
        private TextsCheckList _textsCheck;
        private string _textsCheckFor;

        // The list for this wall as it is now, built again only when its words, its languages or the audiences changed
        public TextsCheckList TextsCheck()
        {
            var s = _config.card_settings;
            var languages = WallLanguageRule.Codes(_config.langs);
            var audiences = Documents.Record(AppShellRegistrations.Profiles).audiences.Where(a => !string.IsNullOrEmpty(a.id)).Select(a => a.id).ToList();
            string key = string.Join(",", languages) + "|" + string.Join(",", audiences) + "|" + JsonUtility.ToJson(new WordFile { words = s.strings });
            if (_textsCheck != null && _textsCheckFor == key) return _textsCheck;
            _textsCheckFor = key;
            return _textsCheck = TextsCheckList.Of(AppWordsHost.Framework.WithWall(s.strings), languages, audiences, IndexPartName);
        }

        // An index part's name by its id; null when the index has no such part (a Lab part id with no node)
        internal static string IndexPartName(string partId)
        {
            if (string.IsNullOrEmpty(partId)) return null;
            foreach (var node in EditorIndex.Shared.AllNodes())
                foreach (var part in node.Parts)
                    if (part.Id == partId) return part.Name;
            return null;
        }

        private void DrawCardTextsSection()
        {
            var check = TextsCheck();
            DrawEditorRow(out float titleRow, out _);
            GUILayout.Label("Words with their text, per language", EditorStyles.miniBoldLabel, GUILayout.Width(Mathf.Max(40f, titleRow - 36f)), GUILayout.ExpandWidth(false));
            HelpInfoButton.Draw("Texts check", TextsCheckHelp);
            EditorRowEnd();
            if (check.Counts.Count == 0) EditorGUILayout.HelpBox(CardNoLanguageNote, MessageType.Warning);
            foreach (string line in check.Counts) TextsCheckLine(line, EditorStyles.boldLabel);

            EditorGUILayout.Space(4f);
            DrawEditorRow(out _, out _);
            GUILayout.Label(check.Missing.Count == 0 ? "No word is missing its text" : "Words with no text (" + check.MissingCells + ")", EditorStyles.miniBoldLabel);
            EditorRowEnd();
            int drawn = Mathf.Min(check.Missing.Count, TextsCheckMaxLines);
            for (int i = 0; i < drawn; i++) TextsCheckLine(check.Missing[i], EditorStyles.label, check.Lines[i]);
            if (check.Missing.Count > drawn) TextsCheckLine("and " + (check.Missing.Count - drawn) + " more lines", EditorStyles.miniLabel);
        }

        // One read-only line on one row, never wrapped: a missing word's element is cut to the row's width, so its language and its
        // audience stay in view (the whole line is the tooltip)
        private static void TextsCheckLine(string text, GUIStyle style, TextsCheckList.Line? parts = null)
        {
            DrawEditorRow(out float rowWidth, out _, IndentLevel1);
            if (!TextsCheckStyles.TryGetValue(style, out var clipped))
                TextsCheckStyles[style] = clipped = new GUIStyle(style) { wordWrap = false, clipping = TextClipping.Clip };
            float width = Mathf.Max(40f, rowWidth);
            string shown = parts.HasValue ? TextsCheckList.Fit(parts.Value, t => clipped.CalcSize(new GUIContent(t)).x <= width) : text;
            GUILayout.Label(new GUIContent(shown, text), clipped, GUILayout.Width(width), GUILayout.ExpandWidth(false));
            ReportTableCellRect("Texts check", 0);
            EditorRowEnd();
        }
    }
}
