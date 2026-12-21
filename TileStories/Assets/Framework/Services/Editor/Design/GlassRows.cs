using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Editor
{
    // The old panels' glass rows of App > 1.2.2 Level 1 · Surfaces (U-AT1; ST-84/85; until U6): Glass opacity (the bars' density,
    // --ts-glass-opacity), Panel glass (--ts-surf-glass-panel's alpha), Sheet glass (--ts-glass-sheet's alpha) and Stacked sheet glass (--ts-glass-stack's
    // alpha, ST-88: a sheet over another). One design cell per Theme x Mode: the scope bar's Theme
    public static class GlassRows
    {
        public const string OpacityRow = "app.design-system.looks.glass-opacity";
        public const string PanelRow = "app.design-system.looks.panel-glass";
        public const string SheetRow = "app.design-system.looks.sheet-glass";
        public const string StackRow = "app.design-system.looks.stacked-sheet-glass";
        public const string MediaRow = "app.design-system.looks.media-glass";
        public const string StageRow = "app.design-system.looks.stage-glass";

        public static readonly IReadOnlyDictionary<string, string> TokenOf = new Dictionary<string, string>
        {
            [OpacityRow] = GlassRule.Opacity,
            [PanelRow] = "--ts-surf-glass-panel",
            [SheetRow] = "--ts-glass-sheet",
            [StackRow] = "--ts-glass-stack",
            [MediaRow] = "--ts-glass-media",
            [StageRow] = "--ts-glass-stage",
        };

        private static ThemeAsset Asset => ThemeController.Load(ThemeController.DefaultThemeKey);
        private static bool _regenerate;
        private static readonly Dictionary<string, (string Theme, string Mode)> LayoutCell = new Dictionary<string, (string, string)>();

        [InitializeOnLoadMethod]
        private static void FollowUndo() => Undo.undoRedoPerformed += () =>
        {
            if (!_edited) return;
            var asset = Asset;
            if (asset == null) return;
            string path = ThemeUssGenerator.PathFor(asset);
            if (!System.IO.File.Exists(path) || System.IO.File.ReadAllText(path) != ThemeUssGenerator.Generate(asset, AssetDatabase.GetAssetPath(asset)))
                Regenerate(asset);
        };

        private const string UndoPrefix = "Glass: ";
        private static bool _edited;

        public static float? Own(ThemeAsset asset, string style, string mode, string token)
        {
            var set = SetOf(asset, style, mode);
            if (set == null) return null;
            int c = set.colours.FindIndex(t => t.name == token);
            if (c >= 0) return set.colours[c].value.a;
            int n = set.numbers.FindIndex(t => t.name == token);
            return n >= 0 ? set.numbers[n].value : (float?)null;
        }

        public static bool Set(ThemeAsset asset, string style, string mode, string token, float value)
        {
            var set = SetOf(asset, style, mode);
            if (set == null) return false;
            value = Mathf.Round(Mathf.Clamp01(value) * 100f) / 100f;
            int c = set.colours.FindIndex(t => t.name == token);
            if (c >= 0)
            {
                var t = set.colours[c];
                t.value.a = value;
                set.colours[c] = t;
                return true;
            }
            int n = set.numbers.FindIndex(t => t.name == token);
            if (n < 0) return false;
            var num = set.numbers[n];
            num.value = value;
            set.numbers[n] = num;
            return true;
        }

        private static ThemeTokenSet SetOf(ThemeAsset asset, string style, string mode) =>
            asset?.Styles.FirstOrDefault(s => s.key == style)?.modes.FirstOrDefault(m => m.key == mode)?.tokens;

        [EditorRow(OpacityRow)]
        [EditorRow(PanelRow)]
        [EditorRow(SheetRow)]
        [EditorRow(StackRow)]
        [EditorRow(MediaRow)]
        [EditorRow(StageRow)]
        private static void Draw(EditorPartContext ctx, EditorIndex.Row row)
        {
            var asset = Asset;
            if (asset == null)
            {
                EditorRowDrawers.Passive(row, "no theme asset");
                return;
            }
            var table = asset.ToTable();
            string theme = ctx.Scope.Theme != "" ? ctx.Scope.Theme : table.Themes.FirstOrDefault() ?? "";
            string mode = ctx.Scope.Mode != "" ? ctx.Scope.Mode : asset.DefaultMode;
            if (Event.current.type == EventType.Layout) LayoutCell[row.Id] = (theme, mode);
            else if (LayoutCell.TryGetValue(row.Id, out var cell)) (theme, mode) = cell;
            string style = table.StyleOf(theme);
            string styleName = table.Style(style)?.Name ?? EditorRowDrawers.NameOf(style);
            string token = TokenOf[row.Id];
            var now = Own(asset, style, mode, token);
            if (now == null)
            {
                EditorRowDrawers.Passive(row, "Solid: " + styleName + " draws its own ground");
                EditorGUILayout.LabelField(" ", " ", EditorStyles.miniLabel);
                return;
            }
            EditorGUI.BeginChangeCheck();
            var picked = EditorRowDrawers.Number(row, now.Value, false);
            if (!EditorGUI.EndChangeCheck()) picked = null;
            string other = asset.ModeKeys.FirstOrDefault(m => m != mode);
            var otherValue = other != null ? Own(asset, style, other, token) : null;
            EditorGUILayout.LabelField(" ", otherValue == null ? " " : EditorRowDrawers.NameOf(theme) + " · " + EditorRowDrawers.NameOf(other) + ": "
                + Percent(otherValue.Value), EditorStyles.miniLabel);
            if (picked == null) return;
            Undo.RecordObject(asset, UndoPrefix + row.Name);
            if (!Set(asset, style, mode, token, (float)picked.Value)) return;
            EditorUtility.SetDirty(asset);
            _edited = true;
            if (_regenerate) return;
            _regenerate = true;
            EditorApplication.delayCall += () =>
            {
                _regenerate = false;
                Regenerate(Asset);
            };
        }

        public static string Percent(float v) => Mathf.RoundToInt(v * 100f).ToString(CultureInfo.InvariantCulture) + " %";

        private static void Regenerate(ThemeAsset asset)
        {
            if (asset == null) return;
            AssetDatabase.SaveAssetIfDirty(asset);
            ThemeUssGenerator.Write(asset);
        }
    }
}
