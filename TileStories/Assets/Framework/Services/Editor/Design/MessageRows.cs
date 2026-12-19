// App > 1.2.16 Messages and Guide (U-CL KIT-U4B, D5; 1.2.5 from U5): each message's, the Guide's and the small parts' surface picks
// its level-1 surface per Theme x Mode (ElementRows.PickCell, the elements inside keep their level-3 picks); the pin face is derived
// ("hsv S V" on its group's hue), so its row shows the theme's value; the page row opens the level-4 messages page.
using System.Collections.Generic;
using System.Linq;
using TileStories.DevTools;
using TileStories.Services;
using UnityEditor;

namespace TileStories.Editor
{
    public static class MessageRows
    {
        public const string Node = "app.design-system.messages-guide", Part = "ap:messages-guide", Prefix = Node + ".";
        public const string PinFaceRow = Prefix + "pin-face", PageRow = Prefix + "messages-page";

        // One pick row per level-4 surface token (the pin face is a value, not a surface): the row's key is the token's name after --ts-cmp-
        public static IEnumerable<string> PickRows => ComponentPicks.MessageTokens.Where(t => t != ComponentPicks.PinFace).Select(RowOf);
        public static string RowOf(string token) => Prefix + token.Substring(ComponentPicks.Prefix.Length);
        public static string TokenOf(string rowId) => ComponentPicks.Prefix + rowId.Substring(Prefix.Length);

        internal static ThemeAsset AssetForTest;
        internal static System.Action<ComponentGalleryHarness.Page> OpenForTest;
        private static ThemeAsset Asset => AssetForTest != null ? AssetForTest : ThemeController.Load(ThemeController.DefaultThemeKey);

        [EditorRow(PageRow)]
        private static void DrawPage(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!EditorRowDrawers.Press(row, "Open the messages page >")) return;
            if (OpenForTest != null) OpenForTest(ComponentGalleryHarness.Page.DemoMessages);
            else EditorApplication.delayCall += () => SurfaceRows.Open(ComponentGalleryHarness.Page.DemoMessages);
        }

        [EditorRow(PinFaceRow)]
        private static void DrawPinFace(EditorPartContext ctx, EditorIndex.Row row)
        {
            var asset = Asset;
            if (asset == null)
            {
                EditorRowDrawers.Passive(row, "no theme asset");
                return;
            }
            var (_, mode, style) = ElementRows.Scope(ctx, row, asset);
            EditorRowDrawers.Passive(row, ElementRows.OwnPick(asset, style, mode, ComponentPicks.PinFace) ?? "not set in " + EditorRowDrawers.NameOf(style));
        }

        [EditorRow(Prefix + "notice-plate")]
        [EditorRow(Prefix + "toast-plate")]
        [EditorRow(Prefix + "guide-body")]
        [EditorRow(Prefix + "guide-chip")]
        [EditorRow(Prefix + "bubble-mine")]
        [EditorRow(Prefix + "bubble-guide")]
        [EditorRow(Prefix + "choice")]
        [EditorRow(Prefix + "choice-on")]
        [EditorRow(Prefix + "mini-body")]
        [EditorRow(Prefix + "transfer-plate")]
        [EditorRow(Prefix + "transfer-action")]
        [EditorRow(Prefix + "balloon-body")]
        [EditorRow(Prefix + "balloon-tape")]
        [EditorRow(Prefix + "openrow-plate")]
        [EditorRow(Prefix + "animate-disc")]
        private static void DrawPick(EditorPartContext ctx, EditorIndex.Row row) => ElementRows.PickCell(ctx, row, Asset, TokenOf(row.Id), "Messages and Guide");
    }
}
