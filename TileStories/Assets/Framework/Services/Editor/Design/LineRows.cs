// App > 1.2.3 Lines and light: one slider per level-2 look.
// Outline widths, the light line, the disc arc, CTA and state halos, the divider and its light form (its glow follows), the Playful brush (U-CL KIT-U2, U-KIT-TOPBAR);
// one cell per Theme x Mode; an edit writes the theme asset and its sheet (SurfaceRows.Cell), so the level-2 demo screen follows.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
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
            [Prefix + "divider-light"] = TsDivider.LightInk,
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

        [EditorRow(Prefix + "divider-light")]
        private static void DrawLight(EditorPartContext ctx, EditorIndex.Row row)
        {
            var asset = Asset;
            var before = asset == null ? new List<(string, string, float)>() : Looks(asset).ToList();
            SurfaceRows.Cell(ctx, row, asset, TsDivider.LightInk, "Lines and light");
            foreach (var (style, mode, ink) in before) FollowGlow(asset, style, mode, ink);
        }

        public static void FollowGlow(ThemeAsset asset, string style, string mode, float inkBefore)
        {
            float? ink = SurfaceRows.Own(asset, style, mode, TsDivider.LightInk), glow = SurfaceRows.Own(asset, style, mode, TsDivider.LightGlow);
            if (ink == null || glow == null || inkBefore <= 0f || Mathf.Abs(ink.Value - inkBefore) < 1e-4f) return;
            SurfaceRows.Set(asset, style, mode, TsDivider.LightGlow, glow.Value * ink.Value / inkBefore);
            asset.ForgetResolvers();
        }

        private static IEnumerable<(string, string, float)> Looks(ThemeAsset asset) =>
            from s in asset.Styles from m in s.modes let ink = SurfaceRows.Own(asset, s.key, m.key, TsDivider.LightInk) where ink != null select (s.key, m.key, ink.Value);
    }
}
