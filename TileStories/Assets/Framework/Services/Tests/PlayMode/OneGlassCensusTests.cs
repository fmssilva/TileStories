// U-CL-PROP-MEDIA: every face on the App tab's demo pages and on the client pages (Media prints) is the one glass (--ts-surf-glass-*), or the solid on the approved list, in the four looks.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.DevTools;
using TileStories.Services;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace TileStories.Tests
{
    [Category("Services")]
    public class OneGlassCensusTests
    {
        private const string ScenePath = FrameworkPaths.ComponentGalleryScene;
        public static readonly string[] ApprovedSolid = { "ts-media-tile__chip", "ts-itembar__mark", "ts-badge--caption", "ts-media-stage--solid" };
        public static readonly string[] NotFaces =
            { "divider", "press-shade", "result-fill", "scrim", "progress-track", "hero-glow", "focus", "selection", "cursor", "text-halo", "shadow", "track", "letterbox" };
        public static readonly string[] Signals = { "ts-status-dot", "ts-dots__dot", "ts-avbtn__badge", "ts-grabber__bar", "ts-media__frame", "ts-masked", "ts-progress__", "unity-base-slider__fill" };
        public static readonly string[] Tones = { "--ts-accent", "--ts-family-", "--ts-system-", "--ts-navbar-main-chosen" };
        private ComponentGalleryHarness _harness;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
#if UNITY_EDITOR
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
#else
            Assert.Ignore("Needs the Editor to load the gallery scene by path.");
#endif
            for (int i = 0; i < 60 && _harness == null; i++)
            {
                _harness = UnityEngine.Object.FindFirstObjectByType<ComponentGalleryHarness>();
                yield return null;
            }
            Assert.IsNotNull(_harness, "the gallery scene holds ComponentGalleryHarness");
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            var scene = SceneManager.GetSceneByPath(ScenePath);
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterOneGlassCensusTest"));
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        }

        public sealed class Face
        {
            public string Page, Look, Owner, Classes, Tokens, Verdict;
            public Color Colour;
        }

        [UnityTest]
        public IEnumerator EveryFaceIsTheGlass()
        {
            var asset = Resources.Load<ThemeAsset>("TileStories/Themes/Theme.default");
            Assert.IsNotNull(asset, "precondition: the theme asset");
            var names = ColourNames(asset);
            var root = _harness.GetComponent<UIDocument>().rootVisualElement;
            var faces = new List<Face>();
            var pages = Enum.GetValues(typeof(ComponentGalleryHarness.Page)).Cast<ComponentGalleryHarness.Page>().Where(p => p.ToString().StartsWith("Demo")).ToList();
            foreach (var page in pages)
                for (int look = 0; look < ComponentGalleryHarness.Looks.Length; look++)
                {
                    _harness.Show(page, look);
                    for (int f = 0; f < 4; f++) yield return null;
                    string lookName = ComponentGalleryHarness.Looks[look].style + "_" + ComponentGalleryHarness.Looks[look].mode;
                    Census(root, page.ToString(), lookName, names, faces);
                }
            Write(faces, "surf_census.md", "the App tab's demo pages");
            var red = faces.Where(f => f.Verdict != "glass" && !f.Verdict.StartsWith("solid (approved") && !f.Verdict.StartsWith("signal")).ToList();
            Assert.IsEmpty(red, red.Count + " faces are not the glass (surf_census.md):\n" + string.Join("\n", red.Select(f => f.Owner + " ." + f.Classes + " #" + ColorUtility.ToHtmlStringRGBA(f.Colour) + " [" + f.Tokens + "]").Distinct().Take(40)));
        }

        public static List<string> ColourNames(ThemeAsset asset) => asset.Styles.SelectMany(s => s.modes).SelectMany(m => m.tokens.colours).Select(t => t.name).Distinct().ToList();

        public static readonly List<Face> Clients = new();

        public static void Client(VisualElement root, string page, string look)
        {
            var asset = Resources.Load<ThemeAsset>("TileStories/Themes/Theme.default");
            if (asset == null || root == null) return;
            Clients.RemoveAll(f => f.Page == page && f.Look == look);
            Census(root, page, look, ColourNames(asset), Clients);
            Write(Clients, "surf_census_clients.md", "the client pages (Media prints)");
        }

        public static void Census(VisualElement root, string page, string lookName, List<string> names, List<Face> faces)
        {
            var seen = new HashSet<string>();
            foreach (var e in root.Query<VisualElement>().ToList())
            {
                if (!Shown(e) || e is TextElement || e.GetType().Name.Contains("Icon") || e.GetClasses().Any(c => c.StartsWith("cg-"))) continue;
                if (e.resolvedStyle.backgroundImage.texture != null || e.resolvedStyle.backgroundImage.sprite != null || e.resolvedStyle.backgroundImage.renderTexture != null || e.resolvedStyle.backgroundImage.vectorImage != null) continue;
                Color c = e is TsVolume v && v.Surface != null ? v.FaceColour : e.resolvedStyle.backgroundColor;
                if (c.a < 0.01f) continue;
                if (!ThemeController.TryResolverFor(e, out var theme)) continue;
                var tokens = names.Where(n => theme.TryColour(n, out var t) && Near(t, c)).ToList();
                if (tokens.Count > 0 && tokens.All(n => NotFaces.Any(x => n.Contains(x)))) continue;
                theme.TryColour(SurfaceRule.GlassTint, out var tint);
                theme.TryNumber(SurfaceRule.GlassA, out float glassA);
                bool tinted = Mathf.Abs(c.r - tint.r) + Mathf.Abs(c.g - tint.g) + Mathf.Abs(c.b - tint.b) < 0.04f;
                var at = e is TsVolume && e.parent != null ? e.parent : e;
                string owner = Owner(at);
                string classes = string.Join(" ", at.GetClasses().Take(4));
                string verdict = tinted && Mathf.Abs(c.a - glassA) < 0.02f ? "glass"
                    : Signals.Any(s => classes.Contains(s)) ? "signal (not a surface)"
                    : tokens.Any(n => Tones.Any(x => n.StartsWith(x))) || classes.Contains("ts-surf--chosen") ? "solid (approved: state tone)"
                    : tokens.Any(n => n.StartsWith("--ts-mat-")) ? "solid (approved: Playful drawing)"
                    : classes.Contains("ts-screen--paper") ? "solid (approved: paper ground)"
                    : classes.Contains("ts-surface--sheet") && tokens.Contains("--ts-glass-sheet") ? "solid (approved: paper, the Sheet glass)"
                    : tinted && c.a > 0.98f ? (ApprovedSolid.Any(s => classes.Contains(s)) ? "solid (approved)" : "solid")
                    : "other";
                string key = owner + "|" + classes + "|" + ColorUtility.ToHtmlStringRGBA(c);
                if (!seen.Add(key)) continue;
                faces.Add(new Face { Page = page, Look = lookName, Owner = owner, Classes = classes, Colour = c, Tokens = string.Join(", ", tokens.OrderBy(n => n.Contains("face") || n.Contains("surf") || n.Contains("glass") || n.Contains("panel") || n.Contains("cta") ? 0 : 1).Take(4)), Verdict = verdict });
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_EveryDemoPage_FourLooks()
        {
            var pages = Enum.GetValues(typeof(ComponentGalleryHarness.Page)).Cast<ComponentGalleryHarness.Page>().Where(p => p.ToString().StartsWith("Demo")).ToArray();
            _harness.WriteRects = true;
            try { yield return _harness.Capture(pages, null, null, new[] { "phone" }); }
            finally { _harness.WriteRects = false; }
        }

        private static bool Shown(VisualElement e)
        {
            if (e.worldBound.width < 1f || e.worldBound.height < 1f || !e.visible) return false;
            for (var p = e; p != null; p = p.parent)
                if (p.resolvedStyle.display == DisplayStyle.None || p.resolvedStyle.opacity < 0.01f) return false;
            return true;
        }

        private static bool Near(Color a, Color b) => Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b) + Mathf.Abs(a.a - b.a) < 0.02f;

        private static string Owner(VisualElement e)
        {
            for (var p = e; p != null; p = p.parent)
            {
                var ns = p.GetType().Namespace ?? "";
                if (ns.StartsWith("TileStories")) return p == e ? p.GetType().Name : p.GetType().Name + " > " + e.GetType().Name;
            }
            return e.GetType().Name;
        }

        private static void Write(List<Face> faces, string file, string where)
        {
            var sb = new StringBuilder("# Surface census: every face on " + where + ", 4 looks\n\n");
            sb.Append("Glass = the look's `--ts-surf-glass-tint` at `--ts-surf-glass-a`. Text, icons, pictures and non-face tokens (dividers, scrims, tracks, rings) are out.\n\n## Counts\n\n| verdict | faces |\n|---|---|\n");
            foreach (var g in faces.GroupBy(f => f.Verdict)) sb.Append("| " + g.Key + " | " + g.Count() + " |\n");
            sb.Append("\n## By owner (not glass)\n\n| verdict | owner | classes | looks | colour | tokens with that colour | pages |\n|---|---|---|---|---|---|---|\n");
            foreach (var g in faces.Where(f => f.Verdict != "glass").GroupBy(f => f.Verdict + "|" + f.Owner + "|" + f.Classes + "|" + ColorUtility.ToHtmlStringRGBA(f.Colour)).OrderBy(g => g.Key))
            {
                var f = g.First();
                sb.Append("| " + f.Verdict + " | " + f.Owner + " | " + f.Classes + " | " + string.Join(" ", g.Select(x => x.Look).Distinct()) + " | #" + ColorUtility.ToHtmlStringRGBA(f.Colour) + " | " + f.Tokens + " | " + string.Join(" ", g.Select(x => x.Page).Distinct().Take(4)) + " |\n");
            }
            sb.Append("\n## Glass faces by owner\n\n| owner | faces |\n|---|---|\n");
            foreach (var g in faces.Where(f => f.Verdict == "glass").GroupBy(f => f.Owner).OrderBy(g => g.Key)) sb.Append("| " + g.Key + " | " + g.Count() + " |\n");
            string dir = Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-CL-PROP-MEDIA");
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir, file), sb.ToString());
        }
    }
}
