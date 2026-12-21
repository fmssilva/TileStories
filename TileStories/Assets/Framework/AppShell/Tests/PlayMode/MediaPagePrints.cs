// U-CL-PROP-MEDIA: one way to print a Media page -- the look set as the visitor sets it (profile + theme, as the V8 sweep), the flat
// wall at its farthest fit (normal, or interior: the kit demo's darker wall, ComponentGalleryLevels), one PNG per page, look and wall (Over: every print of a run on one wall).
// Out: TestEvidence/U-CL-PROP-MEDIA/<run>/<page>_<style>_<mode>_<wall>.png; the sheets come from the round's sheet script. Each print also feeds the client surface census and the composition proof (surf_census_clients.md, composition.md).
using System.Collections;
using System.IO;
using UnityEngine;
using TileStories.AppShell;
using TileStories.DevTools;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    public static class MediaPagePrints
    {
        public const string Round = "U-CL-PROP-MEDIA";
        public static readonly string[] Pairs = { "premium_light", "premium_dark", "playful_light", "playful_dark" };
        public static readonly string[] Walls = { "normal" };
        public const string Interior = "interior";
        private const float InteriorLight = 0.42f;

        public static string Look(string pair)
        {
            var parts = pair.Split('_');
            var service = AppProfileHost.Service;
            if (service != null)
            {
                service.Set(ProfileService.Theme, parts[0], ProfileService.SettingsSource);
                service.Set(ProfileService.Mode, parts[1], ProfileService.SettingsSource);
            }
            ThemeController.SetTheme(parts[0]);
            ThemeController.SetMode(parts[1]);
            return pair;
        }

        public static string Over = "";

        public static IEnumerator Wall(WallSession session, string wall)
        {
            if (Over != "") wall = Over;
            Hush();
            var host = WallArSessionHost.Of(session);
            host.ShowFlat(true, ComponentGalleryV12Page.Wall());
            ARZoomState.SetZoom(1f, 1f, 12f);
            for (int i = 0; i < 4; i++) yield return null;
            var photo = host.FlatView != null ? host.FlatView.Photo : null;
            if (photo != null) photo.color = wall == "interior" ? new Color(InteriorLight, InteriorLight, InteriorLight, 1f) : Color.white;
            yield return null;
        }

        private static AppUnpromptedHost _saved;

        private static void Hush()
        {
            if (_saved != null) return;
            _saved = AppUnprompted.Host;
            AppUnprompted.Host = new AppUnpromptedHost(AppUnprompted.Build(), () => 0, () => "prints");
        }

        public static void Leave(WallSession session)
        {
            if (session != null) WallArSessionHost.Of(session).ShowFlat(false);
            if (_saved != null) AppUnprompted.Host = _saved;
            _saved = null;
            Look("premium_light");
        }

        public static void Fit(UnityEngine.UIElements.VisualElement root, string page, string pair, System.Collections.Generic.List<string> found)
        {
            if (root == null) { found.Add(page + " " + pair + ": no page"); return; }
            foreach (string f in LayoutFit.NoClipNoOverlap(root)) found.Add(page + " " + pair + ": " + f);
        }

        public static IEnumerator Shot(string run, string page, string pair, string wall)
        {
            if (Over != "") wall = Over;
            yield return new WaitForSecondsRealtime(0.4f);
            Debug.Log("[GLASS] " + page + " " + pair + " " + wall + ": world " + (AppGlassHost.Source != null && AppGlassHost.Source.HasWorld) + ", last render " + AppGlassHost.LastRenderMs.ToString("0.00") + " ms CPU, renders " + AppGlassHost.Renders);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(TestEvidence.PathFor(Round + "/" + run, page + "_" + pair + "_" + wall + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
            var tree = Object.FindFirstObjectByType<UnityEngine.UIElements.UIDocument>()?.rootVisualElement?.panel?.visualTree;
            if (tree != null && tree.worldBound.width > 0f)
            {
                File.WriteAllText(TestEvidence.PathFor(Round + "/" + run, page + "_" + pair + "_" + wall + ".json"), ComponentGalleryHarness.Rects(tree, Screen.width / tree.worldBound.width));
                if (Over != "") yield break;
                OneGlassCensusTests.Client(tree, page, pair);
                CompositionTests.Client(tree, page, pair);
            }
        }
    }
}
