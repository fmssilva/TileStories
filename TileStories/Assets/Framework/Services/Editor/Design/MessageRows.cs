// App > 1.2.5 Messages and Guide rows: surface picks and demo pages.
// Each message's, the Guide's and the small parts' level-1 surface per Theme x Mode (ElementRows.PickCell; U-CL KIT-U4B, D5); the pin
// face is derived (hsv on its group's hue), its row shows the theme's value; the page rows open the messages page and the place float, whose sizes are sliders.
using System.Collections.Generic;
using System.Linq;
using TileStories.DevTools;
using TileStories.Services;
using UnityEditor;
using UnityEngine;

namespace TileStories.Editor
{
    public static class MessageRows
    {
        public const string Node = "app.design-system.messages-guide", Part = "ap:messages-guide", Prefix = Node + ".";
        public const string PinFaceRow = Prefix + "pin-face", PageRow = Prefix + "messages-page", FloatRow = Prefix + "place-float";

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

        [EditorRow(FloatRow)]
        private static void DrawFloat(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!EditorRowDrawers.Press(row, "Open the place float >")) return;
            if (OpenForTest != null) OpenForTest(ComponentGalleryHarness.Page.DemoV12OnTap);
            else EditorApplication.delayCall += () => SurfaceRows.Open(ComponentGalleryHarness.Page.DemoV12OnTap);
        }

        [EditorRow(FloatRow + "-eyebrow-lines")]
        [EditorRow(FloatRow + "-eyebrow-share")]
        [EditorRow(FloatRow + "-body-cap")]
        [EditorRow(FloatRow + "-body-h")]
        [EditorRow(FloatRow + "-picture-top")]
        [EditorRow(FloatRow + "-portrait")]
        [EditorRow(FloatRow + "-sub-in")]
        [EditorRow(FloatRow + "-knot")]
        private static void DrawFloatSize(EditorPartContext ctx, EditorIndex.Row row)
        {
            var asset = Asset;
            string token = "--ts-cmp-" + row.Id.Substring(Prefix.Length);
            var shared = asset?.Shared;
            int n = shared?.numbers.FindIndex(t => t.name == token) ?? -1, l = shared?.lengths.FindIndex(t => t.name == token) ?? -1;
            if (n < 0 && l < 0)
            {
                EditorRowDrawers.Passive(row, "no " + token + " in the theme");
                return;
            }
            float now = n >= 0 ? shared.numbers[n].value : shared.lengths[l].value.value;
            var picked = EditorRowDrawers.Number(row, now, false);
            if (picked == null) return;
            Undo.RecordObject(asset, "Place float: " + row.Name);
            float v = Mathf.Round((float)picked.Value * 10f) / 10f;
            if (n >= 0) { var t = shared.numbers[n]; t.value = v; shared.numbers[n] = t; }
            else { var t = shared.lengths[l]; t.value.value = v; shared.lengths[l] = t; }
            SurfaceRows.Saved(asset);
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
