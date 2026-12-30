// The top bar skeleton on its demo page (his rule, 24 Dez).
// One band over the host's full width from its top edge, head inside; flat at the look's max to the middle of the lowest element, then
// smooth to nothing (U-KIT-TOPBAR-D); line A one gap from the words and the chips; no fade on an opaque still page; path calls; prints.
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
            if (bar.LargeTitle.resolvedStyle.display == DisplayStyle.Flex) foot = Mathf.Max(foot, bar.LargeTitle.worldBound.yMax);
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
                    Assert.AreEqual(phone.xMin, host.xMin, 0.6f, at + ": the demo host starts at the phone's left edge");
                    Assert.AreEqual(phone.width, host.width, 0.6f, at + ": the demo host is the phone's full width");
                    if (bar.FiltersShown)
                    {
                        Assert.AreEqual(host.width, bar.FiltersBox.worldBound.width, 0.6f, at + ": the filters span the host too");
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
            Assert.AreEqual(ComponentGalleryLevel4.TopBarHosts.Length + 1 + 1, count, "every demo case holds its bar (and the page's and the onboarding's)");
        }

        [UnityTest]
        public IEnumerator AnOpaquePage_ThatNeverScrolls_HasNoFade_ItsHeadInTheSamePlaces([Values(0, 3)] int look)
        {
            var screen = Screen(look, ComponentGalleryHarness.Page.DemoTopBarsShapes);
            for (int f = 0; f < 8; f++) yield return null;
            var entry = screen.Q<TsTopBar>("top-onboarding");
            var plain = screen.Q<TsTopBar>("top-hold");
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
                        else if (b.HeadPick != ButtonStateRule.NoFace) outside.Add(page + " " + bar.name + ": " + b.name + " wears a face of its own on the band");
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
        public IEnumerator TheBandsPixels_AreFlatAtTheMax_ToTheHoldPoint_ThenFallSmoothlyToNothing([Values(0, 3)] int look)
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
            float max = 0f;
            Assert.IsTrue(ThemeController.TryResolverFor(bar, out var theme) && theme.TryColour("--ts-surf-glass-tint", out ink), "the band's ink: the one glass");
            Assert.IsTrue(theme.TryNumber("--ts-surf-glass-a", out max) && max > 0.5f, "the look's one glass opacity");
            Assert.Greater(bar.HoldAt, 10f, "precondition: the hold point measured (the title's middle)");
            yield return new WaitForEndOfFrame();
            var shot = ScreenCapture.CaptureScreenshotAsTexture();
            try
            {
                var root = _harness.GetComponent<UIDocument>().rootVisualElement.worldBound;
                float scale = shot.width / root.width;
                var band = bar.TopBand.worldBound;
                int x = Mathf.RoundToInt((band.xMin + 3f) * scale);
                var shares = new List<float>();
                Color g = ground, k = ink; // the band is drawn seen-true (VolumeRule.Seen): its share reads in the screen's own (gamma) values
                int ch = Mathf.Abs(k.r - g.r) >= Mathf.Abs(k.g - g.g) ? (Mathf.Abs(k.r - g.r) >= Mathf.Abs(k.b - g.b) ? 0 : 2) : (Mathf.Abs(k.g - g.g) >= Mathf.Abs(k.b - g.b) ? 1 : 2);
                for (float y = band.yMin + 1f; y <= band.yMax - 1f; y += 1f)
                {
                    var p = shot.GetPixel(x, shot.height - 1 - Mathf.RoundToInt(y * scale));
                    shares.Add((p[ch] - g[ch]) / (k[ch] - g[ch]));
                }
                Assert.Greater(shares.Count, 40, "precondition: the band is sampled over its height");
                for (int i = 0; i < shares.Count && i + 1f < bar.HoldAt - 1f; i++)
                    Assert.AreEqual(max, shares[i], 0.05f, "flat at the look's max (" + max + ") down to the hold point (row " + i + ")");
                Assert.Less(shares[shares.Count - 1], 0.06f, "nothing at the band's foot");
                var under = shot.GetPixel(x, shot.height - 1 - Mathf.RoundToInt((band.yMax + 2f) * scale)).linear;
                Assert.AreEqual(0f, (under[ch] - g[ch]) / (k[ch] - g[ch]), 0.03f, "under the foot: the bare ground, no line or shadow");
                Assert.Less(Mathf.Abs(shares[shares.Count - 1] - (under[ch] - g[ch]) / (k[ch] - g[ch])), 0.06f, "no step across the foot");
                for (int i = 1; i < shares.Count; i++)
                {
                    Assert.LessOrEqual(shares[i], shares[i - 1] + 0.03f, "never rises (row " + i + ")");
                    Assert.Less(shares[i - 1] - shares[i], 0.08f, "no jump (row " + i + "): smooth from the hold point to the foot");
                }
            }
            finally
            {
                Object.Destroy(shot);
                flat.RemoveFromHierarchy();
            }
        }

        private static readonly Dictionary<string, string> Lowest = new()
        {
            ["top-title"] = "title", ["top-path"] = "path", ["top-buttons"] = "title", ["top-filters"] = "filters", ["top-card"] = "title",
            ["top-dock"] = "filters", ["top-large"] = "large", ["top-large-2"] = "large", ["top-max"] = "path", ["top-page"] = "path",
        };

        private static VisualElement LowestOf(TsTopBar bar) => Lowest[bar.name] switch
        {
            "path" => bar.Path, "filters" => bar.FiltersRow.Q<TsChip>(), "large" => bar.LargeTitle, _ => bar.Title,
        };

        [UnityTest]
        public IEnumerator TheHoldPoint_IsTheMiddleOfTheLowestElement_InEveryShape([Values(0, 1, 2, 3)] int look)
        {
            var seen = new List<string>();
            foreach (var page in ComponentGalleryLevel4.TopBarPages)
            {
                var screen = Screen(look, page);
                for (int f = 0; f < 8; f++) yield return null;
                foreach (var bar in Bars(screen).Where(b => b.FadeShown))
                {
                    var band = bar.TopBand.worldBound;
                    if (bar.name == "top-hold")
                    {
                        Assert.AreEqual(ComponentGalleryLevel4.DemoHold * band.height, bar.HoldAt, 1f, "a fixed hold point: that share of the band");
                        continue;
                    }
                    var e = LowestOf(bar);
                    Assert.AreSame(e, bar.HoldElement, bar.name + ": the lowest element is the " + Lowest[bar.name]);
                    Assert.AreEqual(e.worldBound.center.y - band.yMin, bar.HoldAt, 1f, bar.name + ": the hold point at its middle");
                    seen.Add(bar.name);
                }
                if (page != ComponentGalleryHarness.Page.DemoTopBarsShapes) continue;
                float one = screen.Q<TsTopBar>("top-large").LargeTitle.worldBound.height, two = screen.Q<TsTopBar>("top-large-2").LargeTitle.worldBound.height;
                Assert.Greater(two, one * 1.6f, "precondition: the long large title stands on two lines, the whole element counts");
            }
            CollectionAssert.IsSubsetOf(Lowest.Keys, seen, "every shape was measured");
        }

        [UnityTest]
        public IEnumerator ThePathToLine_EqualsLineToChips_AndTheLineIsUnderEveryDisc([Values(0, 1, 2, 3)] int look)
        {
            var screen = Screen(look, ComponentGalleryHarness.Page.DemoTopBarsMore);
            for (int f = 0; f < 8; f++) yield return null;
            float gap = 0f;
            Assert.IsTrue(ThemeController.TryResolverFor(screen, out var theme) && theme.TryPixels("--ts-surf-top-line-gap", out gap) && gap > 0f, "the one gap token");
            foreach (var name in new[] { "top-filters", "top-dock" })
            {
                var bar = screen.Q<TsTopBar>(name);
                var words = bar.Path.Shown ? (VisualElement)bar.Path : bar.Title;
                float line = bar.FiltersLine.worldBound.center.y;
                float above = line - words.worldBound.yMax, below = bar.FiltersRow.Q<TsChip>().worldBound.yMin - line;
                Assert.AreEqual(above, below, 1f, name + ": the words to line A = line A to the chips");
                Assert.AreEqual(gap, below, 1f, name + ": the gap is the token");
                foreach (var disc in bar.Bar.Query<TsIconButton>().ToList().Where(b => b.resolvedStyle.display == DisplayStyle.Flex && b.worldBound.height > 0f))
                    Assert.GreaterOrEqual(line, disc.DiscFace.worldBound.yMax - 0.6f, name + ": line A under " + disc.name + "'s disc");
            }
            Assert.IsTrue(screen.Q<TsTopBar>("top-filters").Path.Shown, "precondition: the filters case shows its path, as in the mockup");
        }

        [UnityTest]
        public IEnumerator APathSetAfterTheFirstLayout_MovesLineAAndKeepsTheHoldOnTheChips()
        {
            var screen = Screen(0, ComponentGalleryHarness.Page.DemoTopBarsMore);
            for (int f = 0; f < 8; f++) yield return null;
            var bar = screen.Q<TsTopBar>("top-dock");
            Assert.IsFalse(bar.Path.Shown, "precondition: title only");
            float before = bar.FiltersLine.worldBound.center.y;
            bar.Path.Use(() => new DemoPathRouter("Ribeira Palace", "Media"));
            for (int f = 0; f < 8; f++) yield return null;
            Assert.IsTrue(bar.Path.Shown, "precondition: the path shows now");
            float line = bar.FiltersLine.worldBound.center.y, chips = bar.FiltersRow.Q<TsChip>().worldBound.yMin;
            Assert.Greater(line, before + 4f, "line A moved down under the new path");
            Assert.AreEqual(line - bar.Path.worldBound.yMax, chips - line, 1f, "the same gap above and below it");
            var chip = bar.FiltersRow.Q<TsChip>();
            Assert.AreSame(chip, bar.HoldElement, "the hold stays on the chips");
            Assert.AreEqual(chip.worldBound.center.y - bar.TopBand.worldBound.yMin, bar.HoldAt, 1f, "at their new middle");
        }

        [UnityTest]
        public IEnumerator AScrolledPage_StaysUnderTheBand_ItsWordsNeverReadUnderTheBarsWords([Values(0, 1, 2, 3)] int look)
        {
            var screen = Screen(look, ComponentGalleryHarness.Page.DemoTopBarsPage);
            for (int f = 0; f < 10; f++) yield return null;
            var bar = screen.Q<TsTopBar>("top-page");
            var scroll = screen.Q<ScrollView>("top-page-scroll");
            Assert.Greater(scroll.scrollOffset.y, 0f, "precondition: scrolled");
            var band = bar.TopBand.worldBound;
            float flat = band.yMin + bar.HoldAt;
            var root = bar.Host;
            Assert.Less(root.IndexOf(scroll.parent), root.IndexOf(bar.Band), "the page is drawn first, the head's band over it");
            var under = scroll.Query<TextElement>().ToList().Where(t => !string.IsNullOrEmpty(t.text) && t.worldBound.yMin < flat && t.worldBound.yMax > band.yMin).ToList();
            var ink = Color.clear;
            Assert.IsTrue(ThemeController.TryResolverFor(bar, out var theme) && theme.TryColour("--ts-surf-glass-tint", out ink), "the band's ink: the one glass");
            yield return new WaitForEndOfFrame();
            var shot = ScreenCapture.CaptureScreenshotAsTexture();
            try
            {
                float scale = shot.width / _harness.GetComponent<UIDocument>().rootVisualElement.worldBound.width;
                var own = bar.Query<TextElement>().ToList().Where(t => t.resolvedStyle.display == DisplayStyle.Flex && t.worldBound.width > 0f).Select(t => new Rect(t.worldBound.x - 4f, t.worldBound.y - 4f, t.worldBound.width + 8f, t.worldBound.height + 8f)).ToList();
                own.AddRange(bar.Query<TsIconButton>().ToList().Select(b => b.worldBound));
                int sampled = 0;
                float worst = 0f;
                foreach (var t in under)
                    for (float y = Mathf.Max(t.worldBound.yMin, band.yMin + 1f); y < Mathf.Min(t.worldBound.yMax, flat - 1f); y += 1f)
                        for (float x = t.worldBound.xMin; x < t.worldBound.xMax; x += 1f)
                        {
                            if (own.Any(r => r.Contains(new Vector2(x, y)))) continue;
                            var p = shot.GetPixel(Mathf.RoundToInt(x * scale), shot.height - 1 - Mathf.RoundToInt(y * scale));
                            worst = Mathf.Max(worst, Mathf.Max(Mathf.Abs(p.r - ink.r), Mathf.Max(Mathf.Abs(p.g - ink.g), Mathf.Abs(p.b - ink.b))));
                            sampled++;
                        }
                Assert.Greater(sampled, 50, "precondition: page words lie under the band's flat part (" + under.Count + " words)");
                Assert.Less(worst, 0.16f, "look " + look + ": under the band's flat part the page's words keep to the band's ink (at most the 6-7 % the max lets through)");
            }
            finally
            {
                Object.Destroy(shot);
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
            string to = Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-KIT-TOPBAR-D", "unity");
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
