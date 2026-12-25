// App > 1.2.7 Effects and motion > Effect defaults (U-FX3, AT-07).
// One line per effect role, the scope bar's Theme picks the style; each line offers its own shelf and writes the theme asset (ThemeStyle.effects).
// Celebrate is read only: the snap form is 1.2.7 Celebration's (app/helpers.json, U-KIT-HELPERS-3).
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Editor
{
    public static class EffectRoleRows
    {
        public const string RowId = "app.design-system.effect-defaults.per-role";
        private const string UndoName = "Effect per role";
        public const string CelebrateWords = "edit in 1.2.7 Celebration";

        private static ThemeAsset Asset => ThemeController.Load(ThemeController.DefaultThemeKey);

        [InitializeOnLoadMethod]
        private static void FollowUndo() => Undo.undoRedoPerformed += () => UiEffects.Library = null;

        public static string Own(ThemeAsset asset, string style, string role)
        {
            var st = asset?.Styles.FirstOrDefault(s => s.key == style);
            int i = st?.effects?.FindIndex(e => e.role == role) ?? -1;
            return i >= 0 && !string.IsNullOrEmpty(st.effects[i].preset) ? st.effects[i].preset : null;
        }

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
                if (role == EffectRoles.Celebrate)
                {
                    EditorRowDrawers.Passive(line, EditorRowDrawers.NameOf(Helpers.SnapForm) + " (" + CelebrateWords + ")");
                    continue;
                }
                string mark = Own(asset, style, role) == null ? "" : " \u2022";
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
