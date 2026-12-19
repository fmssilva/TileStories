// App > 1.2.1 Base > Global colours (U-CL KIT-U5, AT-269): the one home of the app's colours, one design cell per Theme x Mode in the
// theme asset: the five group colours, the accent picked for the cell, the CTA gold, the gold ink and the four state colours. An edit
// writes the style's own value (or the picked accent's), regenerates the theme sheet and reaches the navigation bar, every element and
// the demo screen at once; one Undo step restores it. The Demo screen row opens the level-4 demo screen, where every one of them shows.
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.AppShell;
using TileStories.DevTools;
using TileStories.Services;

namespace TileStories.Editor
{
    public static class ColourRows
    {
        public const string Node = "app.design-system.looks", Part = "ap:colours", Prefix = Node + ".";
        public const string AccentRow = Prefix + "accent-colour", DemoRow = Prefix + "demo-screen";
        public const string CtaGold = "--ts-cta-gold", Accent = "--ts-accent", AccentKnob = "accent";

        public static readonly string[] Groups = { "about", "stories", "media", "play", "visit" };

        public static string GroupRow(string group) => ElementRows.Prefix + "group-" + group;

        // Each style-cell row's token (the accent's is the picked option's)
        public static readonly IReadOnlyDictionary<string, string> TokenOf = Groups
            .ToDictionary(GroupRow, g => ButtonStateRule.FamilyPrefix + g)
            .Concat(new Dictionary<string, string>
            {
                [Prefix + "cta-gold"] = CtaGold,
                [Prefix + "gold-ink"] = "--ts-gold-ink",
                [Prefix + "status-info"] = "--ts-system-info",
                [Prefix + "status-warn"] = "--ts-system-warn",
                [Prefix + "status-ok"] = "--ts-system-ok",
                [Prefix + "status-error"] = "--ts-dot-error",
            }).ToDictionary(kv => kv.Key, kv => kv.Value);

        public static readonly IReadOnlyDictionary<string, ComponentGalleryHarness.Page> DemoOf = BarRows.DemoOf;

        internal static ThemeAsset AssetForTest;
        internal static System.Action<ComponentGalleryHarness.Page> OpenForTest;
        // The accent option the cell wears when no wall is loaded (tests)
        internal static string AccentForTest;
        private static string _wall = "";
        private static bool _regenerate;
        private static ThemeAsset Asset => AssetForTest != null ? AssetForTest : ThemeController.Load(ThemeController.DefaultThemeKey);

        [EditorRow(ElementRows.Prefix + "group-about")]
        [EditorRow(ElementRows.Prefix + "group-stories")]
        [EditorRow(ElementRows.Prefix + "group-media")]
        [EditorRow(ElementRows.Prefix + "group-play")]
        [EditorRow(ElementRows.Prefix + "group-visit")]
        private static void DrawGroup(EditorPartContext ctx, EditorIndex.Row row) => DrawStyleCell(ctx, row);

        [EditorRow(Prefix + "cta-gold")]
        [EditorRow(Prefix + "gold-ink")]
        [EditorRow(Prefix + "status-info")]
        [EditorRow(Prefix + "status-warn")]
        [EditorRow(Prefix + "status-ok")]
        [EditorRow(Prefix + "status-error")]
        private static void DrawStyleCell(EditorPartContext ctx, EditorIndex.Row row)
        {
            var asset = Asset;
            if (asset == null)
            {
                EditorRowDrawers.Passive(row, "no theme asset");
                return;
            }
            var (_, mode, style) = ElementRows.Scope(ctx, row, asset);
            string token = TokenOf[row.Id];
            var now = Seen(asset, style, mode, token);
            if (now == null)
            {
                EditorRowDrawers.Passive(row, "not set in " + EditorRowDrawers.NameOf(style));
                return;
            }
            var picked = EditorRowDrawers.Colour(row, now.Value);
            if (picked == null) return;
            Undo.RecordObject(asset, "Global colours: " + row.Name);
            Put(StyleSet(asset, style, mode), token, picked.Value);
            Changed(asset);
        }

        [EditorRow(AccentRow)]
        private static void DrawAccent(EditorPartContext ctx, EditorIndex.Row row)
        {
            var asset = Asset;
            if (asset == null)
            {
                EditorRowDrawers.Passive(row, "no theme asset");
                return;
            }
            var (theme, mode, style) = ElementRows.Scope(ctx, row, asset);
            string option = AccentOf(ctx, asset, theme, mode);
            var set = AccentSet(asset, option, style, mode);
            int i = set?.colours.FindIndex(t => t.name == Accent) ?? -1;
            if (i < 0)
            {
                EditorRowDrawers.Passive(row, "no accent " + EditorRowDrawers.NameOf(option) + " in " + EditorRowDrawers.NameOf(mode));
                return;
            }
            var picked = EditorRowDrawers.Colour(row, set.colours[i].value);
            EditorGUILayout.LabelField(" ", "the accent " + EditorRowDrawers.NameOf(option), EditorStyles.miniLabel);
            if (picked == null) return;
            Undo.RecordObject(asset, "Global colours: " + row.Name);
            Put(set, Accent, picked.Value);
            Changed(asset);
        }

        [EditorRow(DemoRow)]
        private static void DrawDemo(EditorPartContext ctx, EditorIndex.Row row) => SurfaceRows.Demo(row, ref _wall, DemoOf, OpenForTest);

        // What the cell shows: the token as the style x mode resolves it (its own value, the mode's, or the palette it names)
        public static Color? Seen(ThemeAsset asset, string style, string mode, string token) =>
            asset.ResolverFor(mode, new[] { "style-" + style }) is ThemeResolver r && r.TryColour(token, out var c) ? c : (Color?)null;

        public static ThemeTokenSet StyleSet(ThemeAsset asset, string style, string mode) => SurfaceTokenImport.SetOf(asset, style, mode);

        // The accent option the cell wears: the scope's wall or the App's pick, else the style's own
        public static string AccentOf(EditorPartContext ctx, ThemeAsset asset, string theme, string mode)
        {
            if (AccentForTest != null) return AccentForTest;
            var table = asset.ToTable();
            var knob = ThemeCellRule.KnobsOf(table).FirstOrDefault(k => k.Key == AccentKnob);
            var design = ctx.Record(AppShellRegistrations.Design);
            var cells = design?.theme.knobs.FirstOrDefault(k => k.knob == AccentKnob)?.cells;
            return knob == null ? "" : ThemeCellRule.Resolve(knob, cells, null, theme, mode).Value;
        }

        // The accent option's set for the mode: the style's own option first, else the one for every style
        public static ThemeTokenSet AccentSet(ThemeAsset asset, string option, string style, string mode)
        {
            var options = asset.Knobs.Where(o => o.knob == AccentKnob && o.option == option).ToList();
            var own = options.FirstOrDefault(o => o.style == style) ?? options.FirstOrDefault(o => string.IsNullOrEmpty(o.style));
            return own?.modes.Find(m => m.key == mode)?.tokens;
        }

        // Write the colour as the set's own value (a palette reference becomes the value itself)
        public static void Put(ThemeTokenSet set, string token, Color colour)
        {
            if (set == null) return;
            int i = set.colours.FindIndex(t => t.name == token);
            var t = i >= 0 ? set.colours[i] : new ThemeToken<Color> { name = token, note = "U-CL KIT-U5 (AT-269): Global colours" };
            t.value = colour;
            t.role = "";
            if (i >= 0) set.colours[i] = t;
            else set.colours.Add(t);
        }

        private static void Changed(ThemeAsset asset)
        {
            asset.ForgetResolvers();
            ButtonStates.Restyle();
            if (!AssetDatabase.Contains(asset)) return;
            EditorUtility.SetDirty(asset);
            if (_regenerate) return;
            _regenerate = true;
            EditorApplication.delayCall += () =>
            {
                _regenerate = false;
                if (asset == null) return;
                AssetDatabase.SaveAssetIfDirty(asset);
                ThemeUssGenerator.Write(asset);
            };
        }
    }
}
