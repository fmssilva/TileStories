using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Editor
{
    // App > 1.2.9 Effect defaults (U-FX3, AT-07): the style's preset per effect role, one line per role (14), one cell per style: the
    // scope bar's Theme picks the style it wears. Each line offers only its own shelf of the library (an enter role the Enter presets,
    // a sound role the sounds...). The cell IS the style's pick in the theme asset (ThemeStyle.effects); an edit writes the asset and
    // drops the effects kit's library so the next play reads it (Play Mode too). A line whose pick is the Framework's default says so.
    public static class EffectRoleRows
    {
        public const string RowId = "app.design-system.effect-defaults.per-role";
        private const string UndoName = "Effect per role";

        private static ThemeAsset Asset => ThemeController.Load(ThemeController.DefaultThemeKey);

        // - an Undo or Redo of a pick: the kit reads the asset again
        [InitializeOnLoadMethod]
        private static void FollowUndo() => Undo.undoRedoPerformed += () => UiEffects.Library = null;

        // The style's pick for `role` in the asset (null: none of its own, the Framework's default plays)
        public static string Own(ThemeAsset asset, string style, string role)
        {
            var st = asset?.Styles.FirstOrDefault(s => s.key == style);
            int i = st?.effects?.FindIndex(e => e.role == role) ?? -1;
            return i >= 0 && !string.IsNullOrEmpty(st.effects[i].preset) ? st.effects[i].preset : null;
        }

        // Write `preset` as the style's pick for `role`; false when the style is not in the asset
        public static bool Set(ThemeAsset asset, string style, string role, string preset)
        {
            var st = asset?.Styles.FirstOrDefault(s => s.key == style);
            if (st == null) return false;
            st.effects ??= new List<ThemeEffectRole>();
            int i = st.effects.FindIndex(e => e.role == role);
            var entry = new ThemeEffectRole { role = role, preset = preset };
            if (i >= 0) st.effects[i] = entry;
            else st.effects.Add(entry);
            return true;
        }

        // The presets a role may pick (its shelf), as key and name
        public static IReadOnlyList<EditorIndex.Option> ShelfOf(EffectLibrary library, string role)
        {
            switch (EffectRoles.ChannelOf(role))
            {
                case EffectChannel.Sound: return library.Sound.Select(p => new EditorIndex.Option(p.Key, p.Name)).ToList();
                case EffectChannel.Haptic: return library.Haptic.Select(p => new EditorIndex.Option(p.Key, p.Name)).ToList();
                default:
                    var family = EffectRoles.FamilyOf(role);
                    return library.Motion.Where(p => p.Family == family).Select(p => new EditorIndex.Option(p.Key, p.Name)).ToList();
            }
        }

        [EditorRow(RowId)]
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
            string style = table.StyleOf(theme);
            string styleName = table.Style(style)?.Name ?? EditorRowDrawers.NameOf(style);
            var library = UiEffects.Library;
            if (!library.Defaults.ContainsKey(style))
            {
                EditorRowDrawers.Passive(row, styleName + " has no effect defaults");
                return;
            }
            EditorGUILayout.LabelField(row.Name, "Wearing " + styleName + " (" + EditorRowDrawers.NameOf(theme) + ")", EditorStyles.miniLabel);
            foreach (string role in EffectRoles.All)
            {
                string now = EffectRoleRule.DefaultOf(library, style, role);
                var line = new EditorIndex.Row
                {
                    Id = row.Id + "." + role, Name = EffectRoles.NameOf(role), Part = row.Part, Kind = EditorIndex.KindRow, Status = row.Status,
                    Help = row.Help, Default = EffectRoleRule.DefaultOf(EffectLibraryDefaults.Shared, style, role),
                };
                string mark = Own(asset, style, role) == null ? "" : " •";
                string picked = EditorRowDrawers.Choice(line, now, ShelfOf(library, role), mark: mark);
                if (picked == null) continue;
                Undo.RecordObject(asset, UndoName);
                if (!Set(asset, style, role, picked)) continue;
                EditorUtility.SetDirty(asset);
                AssetDatabase.SaveAssetIfDirty(asset);
                UiEffects.Library = null;
            }
        }
    }
}
