// The window's icon library and the categories' line symbol column.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Editor
{
    public partial class POIEditorToolWindow
    {
        private void DrawWallIconLibrarySelector()
        {
            EnsureDefaultIconLibraryLoaded();

            if (_wallIconLibrary == null)
                CreateOrAssignWallIconLibrary();
        }

        private void CreateOrAssignWallIconLibrary()
        {
            string directory = GetWallLibraryDirectory();
            string wallName = _config != null && !string.IsNullOrWhiteSpace(_config.wall_id) ? _config.wall_id : "Wall";
            string fileName = SanitizeFileName(wallName) + "_IconLibrary.asset";
            string assetPath = directory + "/" + fileName;

            EnsureAssetDirectory(directory);

            var existing = AssetDatabase.LoadAssetAtPath<SpriteKeyLibrary>(assetPath);
            if (existing != null)
            {
                _wallIconLibrary = existing;
            }
            else
            {
                var created = CreateInstance<SpriteKeyLibrary>();
                if (_defaultIconLibrary != null)
                    created.CopyFrom(_defaultIconLibrary);

                AssetDatabase.CreateAsset(created, assetPath);
                AssetDatabase.SaveAssets();
                _wallIconLibrary = created;
            }

            WallSymbolAddresses.Assign(assetPath, TileStories.Wall.WallSymbolLibraries.IconsAddress(wallName), wallName);
            EditorUtility.SetDirty(this);
            Repaint();
        }

        private string AssignSpriteToLibraryAndGetKey(Sprite sprite, string suggestedName)
        {
            if (sprite == null)
                return null;

            var library = GetEditableIconLibrary();
            if (library == null)
                return null;

            Undo.RecordObject(library, "Assign Marker Symbol");
            string key = library.EnsureKeyForSprite(sprite, suggestedName);
            EditorUtility.SetDirty(library);
            AssetDatabase.SaveAssets();
            return key;
        }

        private Sprite ResolveSpriteForKey(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                return null;

            var wall = _wallIconLibrary != null ? _wallIconLibrary.Get(key) : null;
            if (wall != null)
                return wall;

            EnsureDefaultIconLibraryLoaded();
            return _defaultIconLibrary != null ? _defaultIconLibrary.Get(key) : null;
        }

        private SpriteKeyLibrary GetEditableIconLibrary()
        {
            if (_wallIconLibrary != null)
                return _wallIconLibrary;

            EnsureDefaultIconLibraryLoaded();
            return _defaultIconLibrary;
        }

        internal static Action<string, int, Rect> TableCellRectProbe;

        private static void ReportTableCellRect(string table, int row) =>
            ReportTableCellRect(table, row, GUILayoutUtility.GetLastRect());

        private static void ReportTableCellRect(string table, int row, Rect rect)
        {
            if (TableCellRectProbe != null && Event.current.type == EventType.Repaint)
                TableCellRectProbe(table, row, rect);
        }

        private void DrawSymbolTable<T>(
            List<T> entries,
            Func<T> createNew,
            Func<T, string> getPrimaryLabel,
            Action<T, string> setPrimaryLabel,
            Func<T, string> getIconKey,
            Action<T, string> setIconKey,
            Func<T, string> getColorHex,
            Action<T, string> setColorHex,
            Func<T, string> getDetails,
            Action<T, string> setDetails,
            Func<T, bool> showColorPicker,
            string addButtonLabel,
            string primaryLabelHeader,
            string detailsColumnHelp = "",
            string symbolColumnHelp = "",
            bool showSearchKeywords = false,
            Func<T, List<string>> getSearchKeywords = null,
            Action<T, List<string>> setSearchKeywords = null,
            Func<T, int> countPoiReferences = null,
            Func<T, string> getLineSymbol = null,
            Action<T, string> setLineSymbol = null,
            Action<Rect, Rect, Rect, Rect, Rect> captureFirstRowRects = null) where T : class
        {
            using (new TableRowScope())
            {
                EditorGUILayout.LabelField(primaryLabelHeader, EditorStyles.miniBoldLabel, GUILayout.Width(130f));
                GUILayout.Space(TableGapWithinGroup);
                HelpInfoButton.Draw(primaryLabelHeader + " Notes", detailsColumnHelp, 26f);

                GUILayout.Space(TableGapBetweenGroups);

                EditorGUILayout.LabelField("Symbol", EditorStyles.miniBoldLabel, GUILayout.Width(140f));
                GUILayout.Space(SymbolColumnPad);
                HelpInfoButton.Draw(primaryLabelHeader + " Symbols", symbolColumnHelp, 36f);

                GUILayout.Space(TableGapBeforeColor);

                EditorGUILayout.LabelField("Color", EditorStyles.miniBoldLabel, GUILayout.Width(ColorGroupWidth));

                if (getLineSymbol != null)
                {
                    GUILayout.Space(TableGapWithinGroup);
                    EditorGUILayout.LabelField("Line symbol", EditorStyles.miniBoldLabel, GUILayout.Width(LineSymbolWidth));
                    HelpInfoButton.Draw("Line symbol", LineSymbolHelp, 22f);
                }

                GUILayout.Space(TableGapBetweenGroups);
                if (showSearchKeywords)
                    EditorGUILayout.LabelField("Search Keywords", EditorStyles.miniBoldLabel);

                GUILayout.Space(TableGapBeforeDelete);
                EditorGUILayout.LabelField("", GUILayout.Width(26f));

                GUILayout.Space(AddButtonRowRightMargin);
            }

            for (int i = 0; i < entries.Count; i++)
            {
                var entry = entries[i];
                using (new TableRowScope())
                {
                    setPrimaryLabel(entry, EditorGUILayout.TextField(getPrimaryLabel(entry), GUILayout.Width(130f)));
                    ReportTableCellRect(primaryLabelHeader, i);

                    GUILayout.Space(TableGapWithinGroup);
                    if (GUILayout.Button(DetailsIcon, GUILayout.Width(26f), GUILayout.Height(20f)))
                        EditorPopup.ShowAt(CreateDetailsPopup(getPrimaryLabel(entry), () => getDetails(entry), v => setDetails(entry, v)), GUILayoutUtility.GetLastRect());

                    GUILayout.Space(TableGapBetweenGroups);

                    Sprite current = ResolveSpriteForKey(getIconKey(entry));
                    Sprite chosen = (Sprite)EditorGUILayout.ObjectField(current, typeof(Sprite), false, GUILayout.Width(140f));
                    if (chosen != current)
                        setIconKey(entry, AssignSpriteToLibraryAndGetKey(chosen, getPrimaryLabel(entry)));

                    GUILayout.Space(TableGapWithinGroup);

                    var previewEntry = entry;
                    DrawSpritePreview(chosen != null ? chosen : current,
                        () => EditorPopup.ShowAt(CreateSymbolPickerPopup(key => setIconKey(previewEntry, key)), GUILayoutUtility.GetLastRect()));
                    Rect previewRect = GUILayoutUtility.GetLastRect();

                    GUILayout.Space(TableGapBeforeColor);

                    Rect colorPickerRect = default, colorHexRect = default;
                    if (showColorPicker(entry))
                    {
                        string colorHex = getColorHex(entry);
                        DrawColorSwatchAndHex(ref colorHex, out colorPickerRect, out colorHexRect);
                        setColorHex(entry, colorHex);
                    }
                    else
                    {
                        GUILayout.Space(ColorGroupWidth);
                    }

                    if (getLineSymbol != null)
                    {
                        GUILayout.Space(TableGapWithinGroup);
                        DrawLineSymbolPicker(entry, getLineSymbol, setLineSymbol);
                        ReportTableCellRect("Line symbol", i);
                        GUILayout.Space(22f);
                    }

                    GUILayout.Space(TableGapBetweenGroups);

                    Rect keywordsTailRect = default;
                    if (showSearchKeywords && getSearchKeywords != null)
                    {
                        var targetEntry = entry;
                        var keywords = getSearchKeywords(targetEntry) ?? new List<string>();
                        var edited = DrawKeywordListField(keywords, GUILayout.ExpandWidth(true));
                        if (!ReferenceEquals(edited, keywords))
                            setSearchKeywords(targetEntry, edited);

                        GUILayout.Space(TableGapWithinGroup);
                        if (GUILayout.Button("Edit", GUILayout.Width(60f)))
                        {
                            EditorPopup.ShowAt(CreateDetailsPopup("Search Keywords",
                                    () => KeywordListText.Join(getSearchKeywords(targetEntry)),
                                    v => setSearchKeywords(targetEntry, KeywordListText.Parse(v))), GUILayoutUtility.GetLastRect());
                        }
                        keywordsTailRect = GUILayoutUtility.GetLastRect();
                    }

                    GUILayout.Space(TableGapBeforeDelete);
                    bool deleteClicked = DeleteButton.DrawLayout($"Delete {primaryLabelHeader}: {getPrimaryLabel(entry)}");
                    Rect deleteRect = GUILayoutUtility.GetLastRect();

                    GUILayout.Space(AddButtonRowRightMargin);

                    if (i == 0)
                        captureFirstRowRects?.Invoke(previewRect, colorPickerRect, colorHexRect, keywordsTailRect, deleteRect);

                    if (deleteClicked)
                    {
                        int references = countPoiReferences != null ? countPoiReferences(entry) : 0;
                        if (IdentityDeleteGuard.Confirm(primaryLabelHeader, getPrimaryLabel(entry), references))
                        {
                            entries.RemoveAt(i);
                            i--;
                            continue;
                        }
                    }
                }
            }

            DrawAddButtonRow(addButtonLabel, () => entries.Add(createNew()), out _, out Rect addRect);
            ReportTableCellRect(addButtonLabel, 0, addRect);
        }

        private const float LineSymbolWidth = 90f;
        internal const string LineSymbolHelp = "The small line symbol drawn before this category's name on a place's card (above the picture's foot, e.g. 'symbol Category name'). None = no symbol. Used by every place of this category that has no subtitle of its own.";
        internal static readonly string[] LineSymbolNames = new[] { "None" }.Concat(TsIcons.Symbols.OrderBy(k => k, StringComparer.Ordinal)).ToArray();

        internal static string LineSymbolOf(int picked) => picked <= 0 || picked >= LineSymbolNames.Length ? "" : LineSymbolNames[picked];

        private static void DrawLineSymbolPicker<T>(T entry, Func<T, string> get, Action<T, string> set)
        {
            int at = Mathf.Max(0, Array.IndexOf(LineSymbolNames, get(entry) ?? ""));
            int picked = EditorGUILayout.Popup(at, LineSymbolNames, GUILayout.Width(LineSymbolWidth));
            if (picked != at) set(entry, LineSymbolOf(picked));
        }

        internal static void DrawAddButtonRow(string label, Action onAdd, out Rect spacerRect, out Rect addRect)
        {
            DrawEditorRow(out float rowWidth, out spacerRect);

            if (GUILayout.Button(label, GUILayout.Width(rowWidth), GUILayout.ExpandWidth(false)))
                onAdd();
            addRect = GUILayoutUtility.GetLastRect();

            EditorRowEnd();
        }

        private void DrawSpritePreview(Sprite sprite, System.Action onPick = null)
        {
            Texture preview = null;
            if (sprite != null)
                preview = AssetPreview.GetAssetPreview(sprite) ?? AssetPreview.GetMiniThumbnail(sprite);

            if (onPick == null)
            {
                GUILayout.Box(preview ?? Texture2D.grayTexture, GUILayout.Width(36f), GUILayout.Height(36f));
                return;
            }

            Texture display = preview ?? SelectIcon.image;
            var content = new GUIContent(display,
                "Click to choose a symbol from this wall + framework defaults");
            if (GUILayout.Button(content, GUILayout.Width(36f), GUILayout.Height(36f)))
                onPick();
        }

        internal static void DrawColorSwatchAndHex(ref string colorHex, out Rect pickerRect, out Rect hexRect)
        {
            Color parsed = TryParseHexColor(colorHex, out var c) ? c : Color.white;

            int savedIndent = EditorGUI.indentLevel;
            EditorGUI.indentLevel = 0;
            try
            {
                EditorGUI.BeginChangeCheck();
                Color picked = EditorGUILayout.ColorField(GUIContent.none, parsed, false, false, false,
                    GUILayout.Width(ColorPickerWidth), GUILayout.ExpandWidth(false));
                if (EditorGUI.EndChangeCheck())
                    colorHex = ToHexRgb(picked);
                pickerRect = GUILayoutUtility.GetLastRect();

                colorHex = EditorGUILayout.TextField(colorHex ?? string.Empty,
                    GUILayout.Width(ColorHexFieldWidth), GUILayout.ExpandWidth(false));
                hexRect = GUILayoutUtility.GetLastRect();
            }
            finally
            {
                EditorGUI.indentLevel = savedIndent;
            }
        }

        private static bool TryParseHexColor(string hex, out Color color)
        {
            color = default;
            if (string.IsNullOrWhiteSpace(hex))
                return false;

            string normalized = hex.Trim();
            if (!normalized.StartsWith("#", StringComparison.Ordinal))
                normalized = "#" + normalized;

            return ColorUtility.TryParseHtmlString(normalized, out color);
        }

        private static string ToHexRgb(Color color)
        {
            Color32 c32 = color;
            return $"#{c32.r:X2}{c32.g:X2}{c32.b:X2}";
        }

        private static List<string> DrawKeywordListField(List<string> keywords, params GUILayoutOption[] options)
        {
            keywords ??= new List<string>();
            string joined = KeywordListText.Join(keywords);
            string edited = EditorGUILayout.TextField(joined, options);
            return edited == joined ? keywords : KeywordListText.Parse(edited);
        }
    }
}
