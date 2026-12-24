// The top bar skeleton on its demo page (his rule, 24 Dez).
// One band over the host's full width from its top edge, head inside; the band's pixels fall smoothly from 90 % to nothing over a
// flat ground; no fade on an opaque page that never scrolls; ✕, ‹ and the held ‹ keep their path calls; the page's print.
using System.Collections;
using System.Collections.Generic;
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
    public class TopBarSceneTests
    {
        private const string ScenePath = FrameworkPaths.ComponentGalleryScene;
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
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTopBarSceneTest"));
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        }

        private VisualElement Screen(int look, ComponentGalleryHarness.Page page = ComponentGalleryHarness.Page.DemoTopBars)
        {
            _harness.Show(page, look);
            return _harness.GetComponent<UIDocument>().rootVisualElement.Q("level4");
        }

        private static IEnumerable<TsTopBar> Bars(VisualElement screen) => screen.Query<TsTopBar>().ToList().Where(b => b.name.StartsWith("top-"));

        private static float Foot(TsTopBar bar)
        {
            float foot = bar.Bar.worldBound.yMax;
            if (bar.FiltersShown) foot = Mathf.Max(foot, bar.FiltersBox.worldBound.yMax);
            return foot;
        }

        [UnityTest]
        public IEnumerator TheBand_SpansItsHost_FromItsTopEdge_ToTheContentsFoot_InEveryLook([Values(0, 1, 2, 3)] int look)
        {
            int count = 0;
            foreach (var page in ComponentGalleryLevel4.TopBarPages)
            {
                var screen = Screen(look, page);
                for (int f = 0; f < 8; f++) yield return null;
                var bars = Bars(screen).ToList();
                count += bars.Count;
                float tail = 0f;
                Assert.IsTrue(ThemeController.TryResolverFor(screen, out var theme) && theme.TryPixels(TsTopBar.FadeTail, out tail) && tail > 0f, "the theme holds the foot's reach");
                var phone = screen.worldBound;
                foreach (var bar in bars.Where(b => b.FadeShown))
                {
                    string at = page + " " + bar.name;
                    var host = bar.Host.worldBound;
                    var band = bar.TopBand.worldBound;
                    Assert.AreEqual(host.xMin, band.xMin, 0.6f, at + ": the band starts at the host's left edge");
                    Assert.AreEqual(host.width, band.width, 0.6f, at + ": the band spans the host's full width");
                    Assert.AreEqual(host.yMin, band.yMin, 0.6f, at + ": the band reaches the host's top edge");
                    Assert.AreEqual(Foot(bar) + tail, band.yMax, 0.6f, at + ": the band ends the tail under the content's foot");
                    Assert.LessOrEqual(band.yMax, host.yMax + 0.6f, at + ": the whole band inside its host, nothing cuts its foot");
                    if (!bar.name.StartsWith("top-curve-"))
                    {
                        Assert.AreEqual(phone.xMin, host.xMin, 0.6f, at + ": the demo host starts at the phone's left edge");
                        Assert.AreEqual(phone.width, host.width, 0.6f, at + ": the demo host is the phone's full width");
                    }
                    if (bar.FiltersShown)
                    {
                        Assert.AreEqual(host.width, bar.FiltersBox.worldBound.width, 0.6f, at + ": the filters span the host too");
                        Assert.AreEqual(bar.Bar.worldBound.yMax, bar.FiltersBox.worldBound.yMin, 0.6f, at + ": the filters start where the row ends");
                        Assert.Greater(bar.FiltersLine.Drawn, 0f, at + ": line A drawn on the seam");
                    }
                }
                if (page == ComponentGalleryHarness.Page.DemoTopBarsPage)
                {
                    var view = screen.Q<TsTopBar>("top-page");
                    Assert.IsTrue(view.FadeShown, "a real page that scrolls keeps its fade");
                    Assert.Greater(screen.Q<ScrollView>("top-page-scroll").scrollOffset.y, 0f, "precondition: its content scrolled under the bar");
                }
                Assert.IsTrue(screen.Q<TsTopBar>("top-path") is not { } path || path.FadeShown, "a page with a path keeps its fade");
            }
            Assert.AreEqual(ComponentGalleryLevel4.TopBarHosts.Length + 1 + 1 + TopBarRule.Curves.Length, count, "every demo case holds its bar");
        }

        [UnityTest]
        public IEnumerator AnOpaquePage_ThatNeverScrolls_HasNoFade_ItsHeadInTheSamePlaces([Values(0, 3)] int look)
        {
            var screen = Screen(look, ComponentGalleryHarness.Page.DemoTopBarsCurves);
            for (int f = 0; f < 8; f++) yield return null;
            var entry = screen.Q<TsTopBar>("top-onboarding");
            var plain = screen.Q<TsTopBar>("top-curve-" + TopBarRule.Default);
            Assert.AreEqual(TsTopBar.FadeAuto, entry.Fade, "no page code: the skeleton's default");
            Assert.IsInstanceOf<TsScreen>(entry.Host, "precondition: an onboarding step's screen");
            Assert.IsFalse(entry.FadeShown, "opaque and still: the fade is off by itself");
            Assert.AreEqual(DisplayStyle.None, entry.TopBand.resolvedStyle.display, "no band drawn");
            Assert.IsTrue(plain.FadeShown, "over the world: the fade stays");
            Vector2 At(TsTopBar bar, VisualElement e) => e.worldBound.position - bar.Host.worldBound.position;
            Assert.AreEqual(At(plain, plain.Close).x, At(entry, entry.Close).x, 0.6f, "✕ in the same place");
            Assert.AreEqual(At(plain, plain.Close).y, At(entry, entry.Close).y, 0.6f, "✕ at the same height");
            Assert.AreEqual(At(plain, plain.Title).x, At(entry, entry.Title).x, 0.6f, "the title starts in the same place");
            Assert.AreEqual(plain.Bar.layout.height, entry.Bar.layout.height, 0.6f, "the same row");
            entry.Host.Add(new ScrollView { name = "long", style = { height = 30f } });
            for (int f = 0; f < 4; f++) yield return null;
            Assert.IsFalse(entry.FadeShown, "precondition: an empty list added later does not scroll");
            entry.Host.Q<ScrollView>("long").Add(new VisualElement { style = { height = 400f } });
            yield return new WaitForSecondsRealtime(TsTopBar.RecheckMs / 1000f * 2f + 0.1f);
            Assert.IsTrue(entry.FadeShown, "content added later, no page call: the fade comes back by itself");
            entry.Host.Q<ScrollView>("long").RemoveFromHierarchy();
            entry.Fade = TsTopBar.FadeOn;
            Assert.IsTrue(entry.FadeShown, "a skeleton can force it on");
        }

        [UnityTest]
        public IEnumerator EveryHeadElement_IsInsideItsBar_AKitDiscOnTheBand()
        {
            var outside = new List<string>();
            foreach (var page in ComponentGalleryLevel4.TopBarPages)
            {
                var screen = Screen(0, page);
                for (int f = 0; f < 8; f++) yield return null;
                foreach (var bar in Bars(screen))
                {
                    var band = bar.TopBand.worldBound;
                    foreach (var b in bar.Host.Query<TsIconButton>().ToList().Where(b => b.resolvedStyle.display == DisplayStyle.Flex && b.worldBound.Overlaps(band)))
                    {
                        if (!bar.Contains(b)) outside.Add(page + " " + bar.name + ": " + b.name + " sits on the band outside the bar");
                        else if (b.HeadPick != ComponentPicks.TopBarDisc) outside.Add(page + " " + bar.name + ": " + b.name + " is not the bar's kit disc");
                    }
                }
                if (page == ComponentGalleryHarness.Page.DemoTopBars)
                    Assert.AreEqual(DisplayStyle.Flex, screen.Q<TsTopBar>("top-path").Path.resolvedStyle.display, "the path line shows in its head");
                if (page != ComponentGalleryHarness.Page.DemoTopBarsMore) continue;
                var card = screen.Q<TsTopBar>("top-card");
                Assert.AreEqual(DisplayStyle.Flex, card.Close.resolvedStyle.display, "the card case's ✕ is the bar's own");
                Assert.IsTrue(card.Bar.Contains(card.Close) && card.Bar.Contains(card.Where) && card.Bar.Contains(card.Down), "✕, the other place and ⌄ in the row");
            }
            Assert.IsEmpty(outside, string.Join("\n", outside));
        }

        [UnityTest]
        public IEnumerator TheBandsPixels_FallSmoothly_FromNinetyPercent_ToNothing([Values(0, 3)] int look)
        {
            var screen = Screen(look);
            var flat = new VisualElement { name = "flat-host" };
            flat.AddToClassList(TsTopBar.HostClass);
            flat.style.position = Position.Absolute;
            flat.style.left = 20f;
            flat.style.top = 300f;
            flat.style.width = 300f;
            flat.style.height = 140f;
            var ground = look == 0 ? Color.black : Color.white;
            flat.style.backgroundColor = ground;
            var bar = new TsTopBar(() => { }, null, null) { name = "flat-bar" };
            bar.SetTitle("Flat");
            flat.Add(bar);
            screen.parent.Add(flat);
            for (int f = 0; f < 8; f++) yield return null;
            var ink = Color.clear;
            Assert.IsTrue(ThemeController.TryResolverFor(bar, out var theme) && theme.TryColour(SurfaceRule.PageTop, out ink), "the band's ink");
            yield return new WaitForEndOfFrame();
            var shot = ScreenCapture.CaptureScreenshotAsTexture();
            try
            {
                var root = _harness.GetComponent<UIDocument>().rootVisualElement.worldBound;
                float scale = shot.width / root.width;
                var band = bar.TopBand.worldBound;
                int x = Mathf.RoundToInt((band.xMin + 3f) * scale);
                var shares = new List<float>();
                Color g = ground.linear, k = ink.linear;
                int ch = Mathf.Abs(k.r - g.r) >= Mathf.Abs(k.g - g.g) ? (Mathf.Abs(k.r - g.r) >= Mathf.Abs(k.b - g.b) ? 0 : 2) : (Mathf.Abs(k.g - g.g) >= Mathf.Abs(k.b - g.b) ? 1 : 2);
                for (float y = band.yMin + 1f; y <= band.yMax - 1f; y += 1f)
                {
                    var p = shot.GetPixel(x, shot.height - 1 - Mathf.RoundToInt(y * scale)).linear;
                    shares.Add((p[ch] - g[ch]) / (k[ch] - g[ch]));
                }
                Assert.Greater(shares.Count, 40, "precondition: the band is sampled over its height");
                Assert.AreEqual(0.9f, shares[0], 0.08f, "90 % at the host's top edge");
                Assert.Less(shares[shares.Count - 1], 0.06f, "nothing at the band's foot");
                var under = shot.GetPixel(x, shot.height - 1 - Mathf.RoundToInt((band.yMax + 2f) * scale)).linear;
                Assert.AreEqual(0f, (under[ch] - g[ch]) / (k[ch] - g[ch]), 0.03f, "under the foot: the bare ground, no line or shadow");
                Assert.Less(Mathf.Abs(shares[shares.Count - 1] - (under[ch] - g[ch]) / (k[ch] - g[ch])), 0.06f, "no step across the foot");
                for (int i = 1; i < shares.Count; i++)
                {
                    Assert.LessOrEqual(shares[i], shares[i - 1] + 0.03f, "never rises (row " + i + ")");
                    Assert.Less(shares[i - 1] - shares[i], 0.08f, "no jump (row " + i + "): smooth over the whole height");
                }
            }
            finally
            {
                Object.Destroy(shot);
                flat.RemoveFromHierarchy();
            }
        }

        [UnityTest]
        public IEnumerator ThePathsWords_ReadOnTheBand_RingedInItsInk_InEveryLook([Values(0, 1, 2, 3)] int look)
        {
            var screen = Screen(look);
            for (int f = 0; f < 8; f++) yield return null;
            var bar = screen.Q<TsTopBar>("top-path");
            Assert.IsTrue(bar.Path.ClassListContains(TsTopBar.PathOnBandClass), "the path line on the band, not in its capsule");
            var parts = bar.Path.Query<TextElement>().ToList().Where(t => t.resolvedStyle.display == DisplayStyle.Flex && !string.IsNullOrEmpty(t.text) && t.resolvedStyle.unityTextOutlineWidth > 0f).ToList();
            Assert.IsNotEmpty(parts, "the path's words wear the ring");
            foreach (var t in parts)
            {
                var ink = t.resolvedStyle.color;
                var ring = t.resolvedStyle.unityTextOutlineColor;
                Assert.GreaterOrEqual(UIAccessibility.ContrastRatio(ink, ring), 4.5f, look + " '" + t.text + "': the path ink on the band's ink that rings it");
            }
        }

        [UnityTest]
        public IEnumerator TheBarsButtons_KeepTheirPathCalls_Close_Back_AndTheHeldBackOpensTheList()
        {
            var screen = Screen(0);
            int closed = 0, back = 0, list = 0;
            var host = new VisualElement { name = "nav-host" };
            host.AddToClassList(TsTopBar.HostClass);
            host.style.position = Position.Absolute;
            host.style.left = 20f;
            host.style.top = 300f;
            host.style.width = 340f;
            host.style.height = 120f;
            var bar = new TsTopBar(() => closed++, () => back++, () => list++) { name = "nav-bar" };
            bar.SetTitle("Path");
            bar.SetEnd(true, false);
            host.Add(bar);
            screen.parent.Add(host);
            for (int f = 0; f < 8; f++) yield return null;
            var panel = bar.panel;
            yield return CardTestInput.Tap(panel, bar.Close.worldBound.center);
            Assert.AreEqual(1, closed, "✕ ends the path");
            yield return CardTestInput.Tap(panel, bar.Back.worldBound.center);
            yield return new WaitForSeconds(0.1f);
            Assert.AreEqual(1, back, "‹ goes one page back");
            yield return CardTestInput.Hold(panel, bar.Back.worldBound.center, LongPress.Seconds + 0.3f);
            Assert.AreEqual(1, list, "‹ held opens the path's list");
            Assert.AreEqual(1, back, "and does not also go back");
            host.RemoveFromHierarchy();
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_TopBars()
        {
            var pages = ComponentGalleryLevel4.TopBarPages;
            string from = Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            string to = Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-KIT-TOPBAR-C", "unity");
            Directory.CreateDirectory(to);
            yield return _harness.Capture(pages, null, null, new[] { "phone" });
            foreach (var page in pages)
                foreach (var (style, mode) in ComponentGalleryHarness.Looks)
                {
                    string stem = page.ToString().ToLowerInvariant() + "_" + style + "_" + mode + "_phone.png";
                    File.Copy(Path.Combine(from, stem), Path.Combine(to, stem), true);
                }
        }
    }
}
