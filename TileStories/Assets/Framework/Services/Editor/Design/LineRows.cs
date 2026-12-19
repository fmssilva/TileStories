// App > 1.2.13 Lines and light (U-CL KIT-U2, AT-274/275; 1.2.3 from U5): one slider per level-2 look (the outline's widths, the light
// line, the disc arc, the CTA and state halos, the divider, the Playful brush), one cell per Theme x Mode like 1.2.2 Surfaces; an edit
// writes the theme asset and its one sheet (SurfaceRows.Cell), so the level-2 demo screen follows.
using System.Collections.Generic;
using TileStories.DevTools;
using TileStories.Services;

namespace TileStories.Editor
{
    public static class LineRows
    {
        public const string Node = "app.design-system.lines", Part = "ap:lines", Prefix = Node + ".";
        public const string DemoRow = Prefix + "demo-screen";

        public static readonly IReadOnlyDictionary<string, ComponentGalleryHarness.Page> DemoOf = new Dictionary<string, ComponentGalleryHarness.Page>
        {
            ["normal"] = ComponentGalleryHarness.Page.DemoLevel2,
            ["sun"] = ComponentGalleryHarness.Page.DemoLevel2Sun,
            ["interior"] = ComponentGalleryHarness.Page.DemoLevel2Dark,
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
            [Prefix + "divider"] = LineRule.Divider,
            [Prefix + "brush"] = LineRule.HandNormal,
        };

        internal static ThemeAsset AssetForTest;
        internal static System.Action<ComponentGalleryHarness.Page> OpenForTest;
        private static string _wall = "";
        private static ThemeAsset Asset => AssetForTest != null ? AssetForTest : ThemeController.Load(ThemeController.DefaultThemeKey);

        [EditorRow(DemoRow)]
        private static void DrawDemo(EditorPartContext ctx, EditorIndex.Row row) => SurfaceRows.Demo(row, ref _wall, DemoOf, OpenForTest);

        [EditorRow(Prefix + "outline-normal")]
        [EditorRow(Prefix + "outline-fine")]
        [EditorRow(Prefix + "outline-cta")]
        [EditorRow(Prefix + "outline-chosen")]
        [EditorRow(Prefix + "light-line")]
        [EditorRow(Prefix + "disc-arc")]
        [EditorRow(Prefix + "halo-cta")]
        [EditorRow(Prefix + "halo-state")]
        [EditorRow(Prefix + "divider")]
        [EditorRow(Prefix + "brush")]
        private static void Draw(EditorPartContext ctx, EditorIndex.Row row) => SurfaceRows.Cell(ctx, row, Asset, TokenOf[row.Id], "Lines and light");
    }
}
