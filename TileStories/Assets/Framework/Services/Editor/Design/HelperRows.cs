// App > 1.2.5 Level 4: Components > Helpers (U-KIT-HELPERS-1).
// Run length and Edge light are the index's field rows (app/helpers.json, AppHelpersSettings); this part draws only the Helpers page row,
// which opens the demo page on the normal or the interior wall.
using System.Collections.Generic;
using TileStories.DevTools;

namespace TileStories.Editor
{
    public static class HelperRows
    {
        public const string Node = "app.design-system.ui-components", Part = "ap:helpers", Prefix = "app.design-system.helpers.";
        public const string RunLengthRow = Prefix + "run-length", EdgeLightRow = Prefix + "edge-light", PageRow = Prefix + "helpers-page";

        public static readonly IReadOnlyDictionary<string, ComponentGalleryHarness.Page> PageOf = new Dictionary<string, ComponentGalleryHarness.Page>
        {
            ["normal"] = ComponentGalleryHarness.Page.Helpers,
            ["interior"] = ComponentGalleryHarness.Page.HelpersDark,
        };

        internal static System.Action<ComponentGalleryHarness.Page> OpenForTest;
        private static string _wall = "";

        [EditorRow(PageRow)]
        private static void DrawPage(EditorPartContext ctx, EditorIndex.Row row) => SurfaceRows.Demo(row, ref _wall, PageOf, OpenForTest);
    }
}
