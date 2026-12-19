// App > 1.2.15 Bars and rows (U-CL KIT-U4A, D6; 1.2.5 from U5): each bar's or row's part picks its level-1 surface per Theme x Mode
// (ElementRows.PickCell, the elements inside keep their level-3 picks); the bars' sizes are sliders (SurfaceRows.Cell; the label gap and
// the card's sections are references to their homes); the top bar and the search bar show what they wear; the demo rows open the
// level-4 screen and the components page.
using System.Collections.Generic;
using System.Linq;
using TileStories.DevTools;
using TileStories.Services;
using UnityEditor;

namespace TileStories.Editor
{
    public static class BarRows
    {
        public const string Node = "app.design-system.bars-rows", Part = "ap:bars-rows", Prefix = Node + ".";
        public const string TopRow = Prefix + "top-bar", SearchRow = Prefix + "search-bar", SectionsRow = Prefix + "card-bar-sections";
        public const string LabelGapRow = Prefix + "navbar-label-gap";
        public const string DemoRow = Prefix + "demo-screen", PageRow = Prefix + "components-page";
        public const string TopNote = "the level-1 top band", SearchNote = "filter: a bare icon, no disc";

        public static readonly IReadOnlyDictionary<string, ComponentGalleryHarness.Page> DemoOf = new Dictionary<string, ComponentGalleryHarness.Page>
        {
            ["normal"] = ComponentGalleryHarness.Page.DemoLevel4,
            ["sun"] = ComponentGalleryHarness.Page.DemoLevel4Sun,
            ["interior"] = ComponentGalleryHarness.Page.DemoLevel4Dark,
        };

        public static readonly IReadOnlyDictionary<string, string> MeasureOf = new Dictionary<string, string>
        {
            [Prefix + "commands-well"] = "--ts-commands-well",
            [Prefix + "commands-disc"] = "--ts-commands-disc",
            [Prefix + "commands-play"] = "--ts-commands-play",
            [Prefix + "commands-row2"] = "--ts-commands-row2",
            [Prefix + "commands-cta"] = "--ts-commands-cta",
            [Prefix + "commands-gap"] = "--ts-commands-gap",
            [Prefix + "navbar-height"] = "--ts-navbar-height",
            [Prefix + "navbar-chosen"] = "--ts-navbar-chosen",
            [Prefix + "navbar-icon"] = "--ts-navbar-icon",
            [Prefix + "navbar-guide"] = "--ts-navbar-guide",
            [Prefix + "navbar-hi-rise"] = "--ts-navbar-hi-rise",
            [Prefix + "navbar-hi-size"] = "--ts-navbar-hi-size",
            [Prefix + "navbar-bump-half"] = "--ts-navbar-bump-half",
        };

        // One pick row per level-4 token: the row's key is the token's name after --ts-cmp-
        public static IEnumerable<string> PickRows => ComponentPicks.Tokens.Select(t => Prefix + t.Substring(ComponentPicks.Prefix.Length));
        public static string TokenOf(string rowId) => ComponentPicks.Prefix + rowId.Substring(Prefix.Length);

        internal static ThemeAsset AssetForTest;
        internal static System.Action<ComponentGalleryHarness.Page> OpenForTest;
        private static string _wall = "";
        private static ThemeAsset Asset => AssetForTest != null ? AssetForTest : ThemeController.Load(ThemeController.DefaultThemeKey);

        [EditorRow(DemoRow)]
        private static void DrawDemo(EditorPartContext ctx, EditorIndex.Row row) => SurfaceRows.Demo(row, ref _wall, DemoOf, OpenForTest);

        [EditorRow(PageRow)]
        private static void DrawPage(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!EditorRowDrawers.Press(row, "Open the components page >")) return;
            if (OpenForTest != null) OpenForTest(ComponentGalleryHarness.Page.DemoComponents);
            else EditorApplication.delayCall += () => SurfaceRows.Open(ComponentGalleryHarness.Page.DemoComponents);
        }

        [EditorRow(TopRow)]
        private static void DrawTop(EditorPartContext ctx, EditorIndex.Row row) => EditorRowDrawers.Passive(row, TopNote);

        [EditorRow(SearchRow)]
        private static void DrawSearch(EditorPartContext ctx, EditorIndex.Row row) => EditorRowDrawers.Passive(row, SearchNote);

        [EditorRow(Prefix + "navbar-body")]
        [EditorRow(Prefix + "filters-body")]
        [EditorRow(Prefix + "filters-inner")]
        [EditorRow(Prefix + "subrow-body")]
        [EditorRow(Prefix + "subrow-well")]
        [EditorRow(Prefix + "subrow-day")]
        [EditorRow(Prefix + "commands-body")]
        [EditorRow(Prefix + "commands-item")]
        private static void DrawPick(EditorPartContext ctx, EditorIndex.Row row) => ElementRows.PickCell(ctx, row, Asset, TokenOf(row.Id), "Bars and rows");

        [EditorRow(Prefix + "commands-well")]
        [EditorRow(Prefix + "commands-disc")]
        [EditorRow(Prefix + "commands-play")]
        [EditorRow(Prefix + "commands-row2")]
        [EditorRow(Prefix + "commands-cta")]
        [EditorRow(Prefix + "commands-gap")]
        [EditorRow(Prefix + "navbar-height")]
        [EditorRow(Prefix + "navbar-chosen")]
        [EditorRow(Prefix + "navbar-icon")]
        [EditorRow(Prefix + "navbar-guide")]
        [EditorRow(Prefix + "navbar-hi-rise")]
        [EditorRow(Prefix + "navbar-hi-size")]
        [EditorRow(Prefix + "navbar-bump-half")]
        private static void DrawMeasure(EditorPartContext ctx, EditorIndex.Row row) => SurfaceRows.Cell(ctx, row, Asset, MeasureOf[row.Id], "Bars and rows");
    }
}
