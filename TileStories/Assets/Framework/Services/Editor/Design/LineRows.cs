// App > 1.2.3 Lines and light, and its Separators group.
// One cell per level-2 look per Theme x Mode: outline widths, the light line, the disc arc, halos, the Playful brush; Separators
// (U-KIT-SEP-1): TsDivider's strengths, sizes and picks, and its demo page. An edit writes the theme asset and its sheet.
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.DevTools;
using TileStories.Services;

namespace TileStories.Editor
{
    public static class LineRows
    {
        public const string Node = "app.design-system.lines", Part = "ap:lines", Prefix = Node + ".";
        public const string SeparatorsPart = "ap:separators";
        public const string DemoRow = Prefix + "demo-screen", SeparatorsDemoRow = Prefix + "separators-demo";
        public const string LightRow = Prefix + "divider-light", FineRow = Prefix + "divider-light-fine";
        public const string ReadingLightRow = Prefix + "reading-light";

        public static readonly IReadOnlyDictionary<string, ComponentGalleryHarness.Page> MarksDemoOf = new Dictionary<string, ComponentGalleryHarness.Page>
        {
            ["normal"] = ComponentGalleryHarness.Page.CardMarks,
        };

        public static readonly IReadOnlyDictionary<string, ComponentGalleryHarness.Page> DemoOf = new Dictionary<string, ComponentGalleryHarness.Page>
        {
            ["normal"] = ComponentGalleryHarness.Page.DemoLevel2,
            ["interior"] = ComponentGalleryHarness.Page.DemoLevel2Dark,
        };

        public static readonly IReadOnlyDictionary<string, ComponentGalleryHarness.Page> SeparatorsDemoOf = new Dictionary<string, ComponentGalleryHarness.Page>
        {
            ["normal"] = ComponentGalleryHarness.Page.DemoSeparators,
            ["interior"] = ComponentGalleryHarness.Page.DemoSeparatorsDark,
        };

        public static readonly IReadOnlyDictionary<string, string> TokenOf = new Dictionary<string, string>
        {
            [Prefix + "outline-normal"] = LineRule.OutlineWidth,
            [Prefix + "outline-fine"] = LineRule.OutlineFineWidth,
            [Prefix + "outline-cta"] = LineRule.OutlineCtaWidth,
            [Prefix + "outline-chosen"] = LineRule.ChosenWidth,
            [Prefix + "light-line"] = LineRule.GlintLine,
            [Prefix + "disc-arc"] = LineRule.ArcAlpha,
            [Prefix + "halo-cta"] = LineRule.HaloCta,
            [Prefix + "halo-state"] = LineRule.StatePoolAlpha,
            [Prefix + "brush"] = LineRule.HandNormal,
        };

        public static readonly IReadOnlyDictionary<string, string> SeparatorTokenOf = new Dictionary<string, string>
        {
            [Prefix + "divider"] = LineRule.Divider,
            [LightRow] = TsDivider.LightInk,
            [FineRow] = TsDivider.FineInk,
            [Prefix + "separator-symbol-size"] = TsDivider.SymbolSize,
            [Prefix + "separator-tile-size"] = TsDivider.TileSize,
            [Prefix + "separator-flourish-height"] = TsDivider.FlourishHeight,
        };

        public static readonly IReadOnlyDictionary<string, string> SeparatorPickOf = new Dictionary<string, string>
        {
            [Prefix + "separator-symbol"] = TsDivider.PickSymbol,
            [Prefix + "separator-arms"] = TsDivider.PickArms,
            [Prefix + "separator-pattern"] = TsDivider.PickPattern,
            [Prefix + "separator-tiles-motion"] = TsDivider.PickTilesMotion,
            [Prefix + "separator-flourish-motion"] = TsDivider.PickFlourishMotion,
        };

        private static readonly IReadOnlyDictionary<string, string> GlowOf = new Dictionary<string, string>
        {
            [TsDivider.LightInk] = TsDivider.LightGlow,
            [TsDivider.FineInk] = TsDivider.FineGlow,
        };

        internal static ThemeAsset AssetForTest;
        internal static System.Action<ComponentGalleryHarness.Page> OpenForTest;
        private static string _wall = "", _separatorsWall = "", _readingWall = "";
        private static bool _save;
        private static ThemeAsset Asset => AssetForTest != null ? AssetForTest : ThemeController.Load(ThemeController.DefaultThemeKey);

        [EditorRow(DemoRow)]
        private static void DrawDemo(EditorPartContext ctx, EditorIndex.Row row) => SurfaceRows.Demo(row, ref _wall, DemoOf, OpenForTest);

        [EditorRow(SeparatorsDemoRow)]
        private static void DrawSeparatorsDemo(EditorPartContext ctx, EditorIndex.Row row) => SurfaceRows.Demo(row, ref _separatorsWall, SeparatorsDemoOf, OpenForTest);

        [EditorRow(ReadingLightRow)]
        private static void DrawReadingLight(EditorPartContext ctx, EditorIndex.Row row) => SurfaceRows.Demo(row, ref _readingWall, MarksDemoOf, OpenForTest);

        [EditorRow(Prefix + "outline-normal")]
        [EditorRow(Prefix + "outline-fine")]
        [EditorRow(Prefix + "outline-cta")]
        [EditorRow(Prefix + "outline-chosen")]
        [EditorRow(Prefix + "light-line")]
        [EditorRow(Prefix + "disc-arc")]
        [EditorRow(Prefix + "halo-cta")]
        [EditorRow(Prefix + "halo-state")]
        [EditorRow(Prefix + "brush")]
        private static void Draw(EditorPartContext ctx, EditorIndex.Row row) => SurfaceRows.Cell(ctx, row, Asset, TokenOf[row.Id], "Lines and light");

        [EditorRow(Prefix + "divider")]
        [EditorRow(Prefix + "separator-symbol-size")]
        [EditorRow(Prefix + "separator-tile-size")]
        [EditorRow(Prefix + "separator-flourish-height")]
        private static void DrawSeparator(EditorPartContext ctx, EditorIndex.Row row) => SurfaceRows.Cell(ctx, row, Asset, SeparatorTokenOf[row.Id], "Separators");

        [EditorRow(LightRow)]
        [EditorRow(FineRow)]
        private static void DrawLight(EditorPartContext ctx, EditorIndex.Row row)
        {
            var asset = Asset;
            string ink = SeparatorTokenOf[row.Id];
            var before = asset == null ? new List<(string, string, float)>() : Looks(asset, ink).ToList();
            SurfaceRows.Cell(ctx, row, asset, ink, "Separators");
            foreach (var (style, mode, was) in before) FollowGlow(asset, style, mode, ink, was);
        }

        [EditorRow(Prefix + "separator-symbol")]
        [EditorRow(Prefix + "separator-arms")]
        [EditorRow(Prefix + "separator-pattern")]
        [EditorRow(Prefix + "separator-tiles-motion")]
        [EditorRow(Prefix + "separator-flourish-motion")]
        private static void DrawPick(EditorPartContext ctx, EditorIndex.Row row)
        {
            var asset = Asset;
            if (asset == null)
            {
                EditorRowDrawers.Passive(row, "no theme asset");
                return;
            }
            string token = SeparatorPickOf[row.Id];
            var (_, mode, style) = ElementRows.Scope(ctx, row, asset);
            string now = ElementRows.OwnPick(asset, style, mode, token);
            if (now == null)
            {
                EditorRowDrawers.Passive(row, "not set in " + EditorRowDrawers.NameOf(style));
                return;
            }
            string picked = EditorRowDrawers.Choice(row, now, row.Options);
            if (picked == null || picked == now) return;
            Undo.RecordObject(asset, "Separators: " + row.Name);
            if (!SetPick(asset, style, mode, token, picked)) return;
            asset.ForgetResolvers();
            if (!AssetDatabase.Contains(asset)) return;
            EditorUtility.SetDirty(asset);
            if (_save) return;
            _save = true;
            EditorApplication.delayCall += () =>
            {
                _save = false;
                if (asset == null) return;
                AssetDatabase.SaveAssetIfDirty(asset);
                ThemeUssGenerator.Write(asset);
            };
        }

        public static bool SetPick(ThemeAsset asset, string style, string mode, string token, string value)
        {
            var set = SurfaceTokenImport.SetOf(asset, style, mode);
            int i = set?.picks.FindIndex(t => t.name == token) ?? -1;
            if (i < 0) return false;
            var t = set.picks[i];
            t.value = value;
            set.picks[i] = t;
            return true;
        }

        public static void FollowGlow(ThemeAsset asset, string style, string mode, float inkBefore) => FollowGlow(asset, style, mode, TsDivider.LightInk, inkBefore);

        public static void FollowGlow(ThemeAsset asset, string style, string mode, string inkToken, float inkBefore)
        {
            string glowToken = GlowOf[inkToken];
            float? ink = SurfaceRows.Own(asset, style, mode, inkToken), glow = SurfaceRows.Own(asset, style, mode, glowToken);
            if (ink == null || glow == null || inkBefore <= 0f || Mathf.Abs(ink.Value - inkBefore) < 1e-4f) return;
            SurfaceRows.Set(asset, style, mode, glowToken, glow.Value * ink.Value / inkBefore);
            asset.ForgetResolvers();
        }

        private static IEnumerable<(string, string, float)> Looks(ThemeAsset asset, string inkToken) =>
            from s in asset.Styles from m in s.modes let ink = SurfaceRows.Own(asset, s.key, m.key, inkToken) where ink != null select (s.key, m.key, ink.Value);
    }
}
