// App > 1.2.6 Level 5: Pages and templates > Item page (U-KIT-ITEM).
// The divider's three sizes are sliders that write the theme's shared cm tokens (one option sheet for every look); the full view's seconds are
// 1.2.9's Media row (a reference row); the demo row opens the item page demo in the Game view at a picked moment; Scroll page in the world opens its page (U-MD11).
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.DevTools;
using TileStories.Services;

namespace TileStories.Editor
{
    public static class ItemPageRows
    {
        public const string Node = "app.design-system.templates", Part = "ap:item", Prefix = "app.design-system.templates.item-page.";
        public const string BlockMinRow = Prefix + "block-min", HideRow = Prefix + "panel-hide", MagnetRow = Prefix + "magnet",
            FullRow = Prefix + "full-controls", DemoRow = Prefix + "demo", ScrollWorldRow = Prefix + "scroll-page-world";
        public const string OpenWords = "\u25b6 Open the demo";

        public static readonly IReadOnlyDictionary<string, string> TokenOf = new Dictionary<string, string>
        {
            [BlockMinRow] = TsItemPage.BlockMinToken,
            [HideRow] = TsItemPage.HideToken,
            [MagnetRow] = TsItemPage.MagnetToken,
        };

        internal static ThemeAsset AssetForTest;
        internal static System.Action<string> OpenForTest;
        private static string _moment = ComponentGalleryItemPage.Rest;
        private static ThemeAsset Asset => AssetForTest != null ? AssetForTest : ThemeController.Load(ThemeController.DefaultThemeKey);

        public static float? Own(ThemeAsset asset, string token)
        {
            int n = asset?.Shared?.numbers.FindIndex(t => t.name == token) ?? -1;
            return n >= 0 ? asset.Shared.numbers[n].value : null;
        }

        public static bool Set(ThemeAsset asset, string token, float value)
        {
            int n = asset?.Shared?.numbers.FindIndex(t => t.name == token) ?? -1;
            if (n < 0) return false;
            var number = asset.Shared.numbers[n];
            number.value = Mathf.Round(value * 10f) / 10f;
            asset.Shared.numbers[n] = number;
            return true;
        }

        [EditorRow(BlockMinRow)]
        [EditorRow(HideRow)]
        [EditorRow(MagnetRow)]
        private static void DrawSize(EditorPartContext ctx, EditorIndex.Row row)
        {
            var asset = Asset;
            string token = TokenOf[row.Id];
            var now = Own(asset, token);
            if (now == null)
            {
                EditorRowDrawers.Passive(row, "no " + token + " in the theme");
                return;
            }
            var picked = EditorRowDrawers.Number(row, now.Value, false);
            if (picked == null) return;
            Undo.RecordObject(asset, "Item page: " + row.Name);
            if (Set(asset, token, (float)picked.Value)) SurfaceRows.Saved(asset);
        }

        [EditorRow(DemoRow)]
        private static void DrawDemo(EditorPartContext ctx, EditorIndex.Row row)
        {
            string picked = EditorRowDrawers.Choice(row, _moment, row.Options);
            if (picked != null && ComponentGalleryItemPage.Moments.Contains(picked)) _moment = picked;
            if (!EditorRowDrawers.Press(row, OpenWords + " at " + EditorRowDrawers.NameOf(_moment), "")) return;
            if (OpenForTest != null)
            {
                OpenForTest(_moment);
                return;
            }
            ComponentGalleryItemPage.Moment = _moment;
            EditorApplication.delayCall += () => SurfaceRows.Open(ComponentGalleryHarness.Page.DemoItem);
        }

        internal static System.Action OpenScrollWorldForTest;

        [EditorRow(ScrollWorldRow)]
        private static void DrawScrollWorld(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!EditorRowDrawers.Press(row, OpenWords, "")) return;
            if (OpenScrollWorldForTest != null) OpenScrollWorldForTest();
            else EditorApplication.delayCall += () => SurfaceRows.Open(ComponentGalleryHarness.Page.PageBars);
        }
    }
}
