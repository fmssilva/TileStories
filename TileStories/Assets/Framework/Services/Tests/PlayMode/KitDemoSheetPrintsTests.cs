// U-KIT-DEMO-SHEET prints: every App tab demo page and the bars situations.
// 390x844, 1x through ScreenPrint, 4 looks; a page taller than the screen is printed screen by screen down its scroll; the old gallery pages apart.
using System.Collections;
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
using Page = TileStories.DevTools.ComponentGalleryHarness.Page;

namespace TileStories.Tests
{
    [Category("Services")]
    public class KitDemoSheetPrintsTests
    {
        private const string ScenePath = FrameworkPaths.ComponentGalleryScene;
        private const string Folder = "rounds/U-KIT-DEMO-SHEET/";
        private const int MostScreens = 6;
        private static readonly float[] ScrollStops = { 0f, 300f, 900f };
        private ComponentGalleryHarness _harness;

        public static readonly Page[] DemoPages =
        {
            Page.DemoLevel1, Page.DemoLevel1Dark, Page.DemoTopBarsShapes, Page.DemoLevel2, Page.DemoLevel2Dark, Page.DemoSeparators, Page.DemoSeparatorsDark,
            Page.CardMarks, Page.DemoLevel3, Page.DemoLevel3Dark, Page.DemoDiscStates, Page.DemoV12Controls, Page.Icons, Page.DemoLevel4, Page.DemoLevel4Dark,
            Page.DemoComponents, Page.DemoTopBars, Page.DemoTopBarsMore, Page.DemoTopBarsPage, Page.DemoMessages, Page.DemoV12OnTap, Page.DemoItem, Page.PageBars,
            Page.Sheet, Page.TplSheet, Page.TplFull, Page.TplList, Page.TplForm, Page.TplAr, Page.Helpers, Page.HelpersDark, Page.Celebrations, Page.CelebrationsDark,
            Page.Gestures, Page.Timeline, Page.MediaControls, Page.Effects,
        };

        public static readonly Page[] OldPages =
        {
            Page.Controls, Page.Fields, Page.States, Page.Lists, Page.Talk, Page.Overlays, Page.Nav, Page.Media, Page.Marks, Page.PageMarks,
            Page.Avatar, Page.Recorder, Page.Read, Page.Downloads,
        };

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
            ComponentGallerySituations.Bar = ComponentGallerySituations.MainBar;
            ComponentGallerySituations.Spot = 0;
            var scene = SceneManager.GetSceneByPath(ScenePath);
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterKitDemoSheetTest"));
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        }

        private static string LookTag(int look) => ComponentGalleryHarness.Looks[look].style + "_" + ComponentGalleryHarness.Looks[look].mode;

        private IEnumerator Settled(Page page, int look, int frames = 12)
        {
            _harness.Show(page, look);
            for (int f = 0; f < frames; f++) yield return null;
        }

        [UnityTest, Explicit("prints"), Timeout(600000)]
        public IEnumerator Prints_Bars_OverContentAndOverTheWall()
        {
            var root = _harness.GetComponent<UIDocument>().rootVisualElement;
            using (new CardTestInput.FixedGameViewSize(390, 844))
                for (int look = 0; look < ComponentGalleryHarness.Looks.Length; look++)
                {
                    foreach (string bar in new[] { ComponentGallerySituations.MainBar, ComponentGallerySituations.CardBar })
                    {
                        ComponentGallerySituations.Bar = bar;
                        ComponentGallerySituations.Spot = 0;
                        yield return Settled(Page.SituationContent, look);
                        var scroll = root.Q<TsScroll>("scroll");
                        Assert.IsNotNull(scroll, "the content page scrolls");
                        foreach (float y in ScrollStops)
                        {
                            scroll.scrollOffset = new Vector2(0f, y);
                            yield return ScreenPrint.Save(Folder + "bars", "content_" + bar + "_" + (int)y + "_" + LookTag(look) + ".png", 0.4f);
                        }
                    }
                    foreach (string bar in new[] { ComponentGallerySituations.MainBar, ComponentGallerySituations.CardBar, ComponentGallerySituations.DockHead })
                        for (int spot = 0; spot < ComponentGallerySituations.Spots.Length; spot++)
                        {
                            ComponentGallerySituations.Bar = bar;
                            ComponentGallerySituations.Spot = spot;
                            yield return Settled(Page.SituationWall, look);
                            yield return ScreenPrint.Save(Folder + "bars", "wall_" + bar + "_" + ComponentGallerySituations.Spots[spot] + "_" + LookTag(look) + ".png", 0.4f);
                        }
                }
        }

        [UnityTest, Explicit("prints"), Timeout(1800000)]
        public IEnumerator Prints_DemoPages_AtTheirDefaults() => PrintPages(DemoPages, "pages");

        [UnityTest, Explicit("prints"), Timeout(1800000)]
        public IEnumerator Prints_OldGalleryPages_NotOnTheAppTab() => PrintPages(OldPages, "old");

        private IEnumerator PrintPages(Page[] pages, string sub)
        {
            var root = _harness.GetComponent<UIDocument>().rootVisualElement;
            using (new CardTestInput.FixedGameViewSize(390, 844))
                foreach (var page in pages)
                    for (int look = 0; look < ComponentGalleryHarness.Looks.Length; look++)
                    {
                        yield return Settled(page, look);
                        var scroll = root.Q<ScrollView>();
                        float hidden = scroll == null || root.Q(className: ComponentGalleryHarness.FixedClass) != null ? 0f
                            : scroll.contentContainer.layout.height - scroll.contentViewport.layout.height;
                        float step = scroll == null ? 1f : Mathf.Max(1f, scroll.contentViewport.layout.height - 40f);
                        int screens = Mathf.Min(MostScreens, 1 + Mathf.CeilToInt(Mathf.Max(0f, hidden) / step));
                        for (int s = 0; s < screens; s++)
                        {
                            if (scroll != null && screens > 1) scroll.scrollOffset = new Vector2(0f, Mathf.Min(hidden, s * step));
                            yield return ScreenPrint.Save(Folder + sub, page + "_" + LookTag(look) + "_" + s + ".png", 0.3f);
                        }
                    }
        }
    }
}
