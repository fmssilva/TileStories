// The App tab's level-4 demo screens and their prints.
// Over the two walls and the parts page (U-CL KIT-U4A); the top bars' disc and search picks (KIT-FIX; the band itself: TopBarSceneTests);
// print walks into the rounds' evidence.
using System.Collections;
using System.IO;
using System.Linq;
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
    public class ComponentsLevelSceneTests
    {
        private const string ScenePath = FrameworkPaths.ComponentGalleryScene;
        private static readonly ComponentGalleryHarness.Page[] Pages =
        {
            ComponentGalleryHarness.Page.DemoLevel4, ComponentGalleryHarness.Page.DemoLevel4Dark,
            ComponentGalleryHarness.Page.DemoComponents,
        };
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
                _harness = Object.FindFirstObjectByType<ComponentGalleryHarness>();
                yield return null;
            }
            Assert.IsNotNull(_harness, "the gallery scene holds ComponentGalleryHarness");
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            var scene = SceneManager.GetSceneByPath(ScenePath);
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterComponentsLevelTest"));
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        }

        [UnityTest]
        public IEnumerator TheDemoScreen_OpensOverTheTwoWalls_WithTheKitsBarsAndRows()
        {
            var root = _harness.GetComponent<UIDocument>().rootVisualElement;
            foreach (var page in new[] { ComponentGalleryHarness.Page.DemoLevel4, ComponentGalleryHarness.Page.DemoLevel4Dark })
            {
                _harness.Show(page, 0);
                for (int f = 0; f < 4; f++) yield return null;
                var screen = root.Q("level4");
                Assert.IsNotNull(screen, page + ": the level-4 screen");
                Assert.IsNotNull(screen.Q<TsGlassSource>("wall"), page + ": over its wall");
                var top = screen.Q<TsTopBar>("topbar");
                Assert.IsNotNull(top, page + ": the kit's top bar");
                Assert.AreEqual(DisplayStyle.Flex, top.TopBand.resolvedStyle.display, page + ": on level 1's top band");
                Assert.IsNull(top.SearchRow, page + ": no search under a top bar (search lives only on the wall, 29 Dec)");
                Assert.IsNotNull(screen.Q<TsFilterPanel>("panel")?.Q<SubRowView>("rows"), page + ": the filters panel holds the kit sub-row");
                Assert.IsNotNull(screen.Q<TsNavBar>("navbar"), page + ": the kit's card bar");
            }
        }

        [UnityTest]
        public IEnumerator TheDemoPages_NoClipNoOverlap()
        {
            var root = _harness.GetComponent<UIDocument>().rootVisualElement;
            var found = new System.Collections.Generic.List<string>();
            foreach (var page in Pages.Concat(ComponentGalleryLevel4.TopBarPages))
            {
                _harness.Show(page, 0);
                for (int f = 0; f < 6; f++) yield return null;
                found.AddRange(LayoutFit.NoClipNoOverlap(root).Select(f => page + ": " + f));
            }
            Assert.IsEmpty(found, string.Join("\n", found));
        }

        [UnityTest]
        public IEnumerator TheTopBarsDiscs_AndTheSearch_WearTheirLevel4Picks()
        {
            var root = _harness.GetComponent<UIDocument>().rootVisualElement;
            foreach (var page in ComponentGalleryLevel4.TopBarPages)
            {
                _harness.Show(page, 0);
                for (int f = 0; f < 6; f++) yield return null;
                foreach (var top in root.Q("level4").Query<TsTopBar>().ToList())
                    foreach (var b in top.Bar.Query<TsIconButton>().Where(b => b.resolvedStyle.display != DisplayStyle.None).ToList())
                        Assert.AreEqual(ButtonStateRule.NoFace, b.HeadPick, page + " " + top.name + " " + b.name + ": on the band, no face of its own (one surface, 29 Dec)");
            }
            // the search lives only on the wall (home), never under a top bar (29 Dec)
            _harness.Show(ComponentGalleryHarness.Page.DemoV12HomeBar, 0);
            for (int f = 0; f < 6; f++) yield return null;
            var field = root.Q<TsField>("search-bar");
            Assert.IsNotNull(field, "precondition: the home's search field");
            Assert.AreEqual(ComponentPicks.Search, field.PickToken, "the search field wears the search bar's pick");
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_Level4_FourLooks_TwoWalls()
        {
            string from = Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            string to = Path.Combine(Application.dataPath, "..", "TestEvidence", "rounds", "U-CL-KIT-U4A", "unity");
            Directory.CreateDirectory(to);
            _harness.WriteRects = true;
            try { yield return _harness.Capture(Pages, null, null, new[] { "phone" }); }
            finally { _harness.WriteRects = false; }
            int n = 0;
            foreach (var p in Pages)
                foreach (var (style, mode) in ComponentGalleryHarness.Looks)
                {
                    string stem = p.ToString().ToLowerInvariant() + "_" + style + "_" + mode + "_phone";
                    foreach (string ext in new[] { ".png", ".json" }) File.Copy(Path.Combine(from, stem + ext), Path.Combine(to, stem + ext), true);
                    n++;
                }
            Assert.AreEqual(12, n, "three pages in the four looks");
        }

        // U-KIT-LAYERS W4b walk: every App tab demo page, phone, the 4 looks (TestEvidence/DesignSystem/<page>_<style>_<mode>_phone.png;
        // the round's tools/walk copy them into rounds/U-KIT-LAYERS/walk/ beside the app's V8 sweep)
        [UnityTest, Explicit("prints: U-KIT-LAYERS W4b walk"), Timeout(1800000)]
        public IEnumerator Prints_Walk_EveryDemoPage_FourLooks()
        {
            var pages = (ComponentGalleryHarness.Page[])System.Enum.GetValues(typeof(ComponentGalleryHarness.Page));
            _harness.WriteRects = true; // the parts of each print, for the walk's index.json
            try { yield return _harness.Capture(pages, null, null, new[] { "phone" }); }
            finally { _harness.WriteRects = false; }
        }

        // U-KIT-LAYERS W4c decision sheet «chosen in a well» (print-time variants, nothing kept): the segmented's chosen key and the off switch's
        // track and knob inside a sunk well: (1) the effect only (W3 rule), (2) the solid face (W4c ink, --ts-surf-glass-solid), (3) the CTA accent fill.
        [UnityTest, Explicit("prints: U-KIT-LAYERS W4c chosen in a well"), Timeout(900000)]
        public IEnumerator Prints_ChosenInWell()
        {
            var face = typeof(TsVolume).GetField("_face", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            Assert.IsNotNull(face, "TsVolume._face");
            var pages = new[] { ComponentGalleryHarness.Page.Controls, ComponentGalleryHarness.Page.TplForm };
            string from = Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            string to = Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-KIT-LAYERS", "walk", "chosen_in_well");
            Directory.CreateDirectory(to);
            foreach (string variant in new[] { "1_effect", "2_solid", "3_accent" })
            {
                _harness.AfterBuild = root =>
                {
                    var volumes = root.Query<TsSegmented>().ToList().SelectMany(seg => seg.Chosen >= 0 && seg.Chosen < seg.Items.Count ? seg.Items[seg.Chosen].hierarchy.Children().OfType<TsVolume>() : Enumerable.Empty<TsVolume>())
                        .Concat(root.Query<TsSwitch>().ToList().Where(sw => !sw.value).SelectMany(sw => sw.Query<TsVolume>().ToList())).ToList();
                    foreach (var v in volumes)
                    {
                        v.Solid = variant != "1_effect";
                        if (variant == "3_accent" && ThemeController.TryResolverFor(v, out var theme) && theme.TryColour("--ts-accent", out var accent)) face.SetValue(v, accent);
                        v.MarkDirtyRepaint();
                    }
                    // (3) the accent fill wears its on-accent ink, as the CTA does
                    if (variant == "3_accent")
                        foreach (var seg in root.Query<TsSegmented>().ToList())
                            if (seg.Chosen >= 0 && seg.Chosen < seg.Items.Count && ThemeController.TryResolverFor(seg, out var t) && t.TryColour("--ts-on-accent", out var ink))
                                seg.Items[seg.Chosen].Query<TextElement>().ForEach(l => l.style.color = ink);
                };
                try { yield return _harness.Capture(pages, null, null, new[] { "phone" }); }
                finally { _harness.AfterBuild = null; }
                foreach (var p in pages)
                    foreach (var (style, mode) in ComponentGalleryHarness.Looks)
                    {
                        string stem = p.ToString().ToLowerInvariant() + "_" + style + "_" + mode + "_phone";
                        File.Copy(Path.Combine(from, stem + ".png"), Path.Combine(to, p.ToString().ToLowerInvariant() + "_" + style + "_" + mode + "_" + variant + ".png"), true);
                    }
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_KitFix()
        {
            var pages = new[] { ComponentGalleryHarness.Page.DemoLevel4, ComponentGalleryHarness.Page.DemoLevel4Dark, ComponentGalleryHarness.Page.DemoTopBars };
            string from = Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            string to = Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-CL-KIT-FIX", "unity");
            Directory.CreateDirectory(to);
            _harness.WriteRects = true;
            try { yield return _harness.Capture(pages, null, null, new[] { "phone" }); }
            finally { _harness.WriteRects = false; }
            int n = 0;
            foreach (var p in pages)
                foreach (var (style, mode) in ComponentGalleryHarness.Looks)
                {
                    string stem = p.ToString().ToLowerInvariant() + "_" + style + "_" + mode + "_phone";
                    foreach (string ext in new[] { ".png", ".json" }) File.Copy(Path.Combine(from, stem + ext), Path.Combine(to, stem + ext), true);
                    n++;
                }
            Assert.AreEqual(12, n, "two walls and the top bars in the four looks");
        }

        private static readonly System.Collections.Generic.Dictionary<string, ComponentGalleryHarness.Page[]> U4BGroups = new()
        {
            ["notice"] = new[] { ComponentGalleryHarness.Page.DemoMessages, ComponentGalleryHarness.Page.DemoV12Alerts },
            ["guide"] = new[] { ComponentGalleryHarness.Page.DemoV11Card, ComponentGalleryHarness.Page.DemoV11Chat, ComponentGalleryHarness.Page.DemoV11Cta },
            ["cards"] = new[] { ComponentGalleryHarness.Page.DemoV12Cards, ComponentGalleryHarness.Page.Downloads },
            ["balloon"] = new[] { ComponentGalleryHarness.Page.DemoV12OnTap, ComponentGalleryHarness.Page.DemoV12Parts },
            ["timeline"] = new[] { ComponentGalleryHarness.Page.Timeline },
            ["screen"] = new[] { ComponentGalleryHarness.Page.DemoLevel4, ComponentGalleryHarness.Page.DemoLevel4Dark },
        };

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_U4B([Values("notice", "guide", "cards", "balloon", "timeline", "screen")] string group)
        {
            var pages = U4BGroups[group];
            string from = Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            string to = Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-CL-KIT-U4B", "unity");
            Directory.CreateDirectory(to);
            _harness.WriteRects = true;
            try { yield return _harness.Capture(pages, null, null, new[] { "phone" }); }
            finally { _harness.WriteRects = false; }
            foreach (var p in pages)
                foreach (var (style, mode) in ComponentGalleryHarness.Looks)
                {
                    string stem = p.ToString().ToLowerInvariant() + "_" + style + "_" + mode + "_phone";
                    foreach (string ext in new[] { ".png", ".json" })
                        if (File.Exists(Path.Combine(from, stem + ext))) File.Copy(Path.Combine(from, stem + ext), Path.Combine(to, stem + ext), true);
                }
        }
    }
}
