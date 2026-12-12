using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Editor
{
    // The glass rows of App > 1.2.1 Tokens (U-AT1; ST-84/85): Glass opacity (the bars' density, --ts-glass-opacity), Panel glass
    // (--ts-glass-panel's alpha), Sheet glass (--ts-glass-sheet's alpha) and Stacked sheet glass (--ts-glass-stack's
    // alpha, ST-88: a sheet over another). One design cell per Theme x Mode: the scope bar's Theme
    // picks the style it wears, its Mode the set; the cell IS that style's own value in the theme asset (no wall copy: a USS custom
    // property cannot be set at run time). An edit writes the asset, regenerates the one theme sheet (ThemeUssGenerator) and so
    // reaches every screen at once, in Play Mode too (the sheet's reimport restyles the live panels). A style that sets no value of its
    // own draws a solid ground (Playful): the row says so, greyed. Undo restores the asset and the sheet.
    public static class GlassRows
    {
        public const string OpacityRow = "app.design-system.looks.glass-opacity";
        public const string PanelRow = "app.design-system.looks.panel-glass";
        public const string SheetRow = "app.design-system.looks.sheet-glass";
        public const string StackRow = "app.design-system.looks.stacked-sheet-glass";
        // - U-MD2a: the see-through behind media on the camera (MD-02), the 3D stage (MD-252) and the button tab under a piece (MD-312)
        public const string MediaRow = "app.design-system.looks.media-glass";
        public const string StageRow = "app.design-system.looks.stage-glass";
        public const string TabRow = "app.design-system.looks.tab-glass";

        // Each row's token: a number (the opacity) or a colour whose alpha the row edits
        public static readonly IReadOnlyDictionary<string, string> TokenOf = new Dictionary<string, string>
        {
            [OpacityRow] = GlassRule.Opacity,
            [PanelRow] = "--ts-glass-panel",
            [SheetRow] = "--ts-glass-sheet",
            [StackRow] = "--ts-glass-stack",
            [MediaRow] = "--ts-glass-media",
            [StageRow] = "--ts-glass-stage",
        };

        private static ThemeAsset Asset => ThemeController.Load(ThemeController.DefaultThemeKey);
        private static bool _regenerate;
        private static readonly Dictionary<string, (string Theme, string Mode)> LayoutCell = new Dictionary<string, (string, string)>();

        // - after an Undo or Redo of a glass edit the sheet follows the asset (regenerated only when it no longer matches)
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

        // The value of `token` in `style`'s own `mode` set (a colour's alpha, a number as is); null when the style sets none
        public static float? Own(ThemeAsset asset, string style, string mode, string token)
        {
            var set = SetOf(asset, style, mode);
            if (set == null) return null;
            int c = set.colours.FindIndex(t => t.name == token);
            if (c >= 0) return set.colours[c].value.a;
            int n = set.numbers.FindIndex(t => t.name == token);
            return n >= 0 ? set.numbers[n].value : (float?)null;
        }

        // Write `value` into `style`'s own `mode` set (rounded to the hundredth); false when the style sets none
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
            // - the cell the layout pass drew stays this pass's cell (a pick earlier in the event may move the scope; IMGUI needs the
            //   layout pass and the event to draw the same controls); the next pass shows the new one
            if (Event.current.type == EventType.Layout) LayoutCell[row.Id] = (theme, mode);
            else if (LayoutCell.TryGetValue(row.Id, out var cell)) (theme, mode) = cell;
            string style = table.StyleOf(theme);
            string styleName = table.Style(style)?.Name ?? EditorRowDrawers.NameOf(style);
            string token = TokenOf[row.Id];
            var now = Own(asset, style, mode, token);
            // - the same two lines in every case: an edit earlier in the event may change the scope's Theme, and IMGUI needs the
            //   layout pass and the event to draw the same controls
            if (now == null)
            {
                EditorRowDrawers.Passive(row, "Solid: " + styleName + " draws its own ground");
                EditorGUILayout.LabelField(" ", " ", EditorStyles.miniLabel);
                return;
            }
            // - only a real move of this slider writes (a pick on another row's event never reaches the asset)
            EditorGUI.BeginChangeCheck();
            var picked = EditorRowDrawers.Number(row, now.Value, false);
            if (!EditorGUI.EndChangeCheck()) picked = null;
            // - the other mode beside it, read only
            string other = asset.ModeKeys.FirstOrDefault(m => m != mode);
            var otherValue = other != null ? Own(asset, style, other, token) : null;
            EditorGUILayout.LabelField(" ", otherValue == null ? " " : EditorRowDrawers.NameOf(theme) + " · " + EditorRowDrawers.NameOf(other) + ": "
                + Percent(otherValue.Value), EditorStyles.miniLabel);
            if (picked == null) return;
            Undo.RecordObject(asset, UndoPrefix + row.Name);
            if (!Set(asset, style, mode, token, (float)picked.Value)) return;
            EditorUtility.SetDirty(asset);
            _edited = true;
            // - one regeneration per frame however far the slider moves
            if (_regenerate) return;
            _regenerate = true;
            EditorApplication.delayCall += () =>
            {
                _regenerate = false;
                Regenerate(Asset);
            };
        }

        // Tab glass: the over glass the style derives (the bars' density), read only: edit Glass opacity to move it
        [EditorRow(TabRow)]
        private static void DrawTab(EditorPartContext ctx, EditorIndex.Row row)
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
            string style = table.StyleOf(theme);
            string styleName = table.Style(style)?.Name ?? EditorRowDrawers.NameOf(style);
            var glass = GlassRule.At(table, style, mode);
            EditorRowDrawers.Passive(row, glass == null ? "Solid: " + styleName + " draws its own ground"
                : "The over glass, derived: " + Percent((float)glass.Opacity));
        }

        // "72 %"
        public static string Percent(float v) => Mathf.RoundToInt(v * 100f).ToString(CultureInfo.InvariantCulture) + " %";

        private static void Regenerate(ThemeAsset asset)
        {
            if (asset == null) return;
            AssetDatabase.SaveAssetIfDirty(asset);
            ThemeUssGenerator.Write(asset);
        }
    }
}
