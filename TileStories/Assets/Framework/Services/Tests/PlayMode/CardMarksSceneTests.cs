// The card's marks on the App tab's CardMarks page, four looks.
// U-CL-CARD-3 slice A: ring marks, fact rows, the reading light, the wash (U-CL-CARD-3-D2) and their option sheets.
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
    public class CardMarksSceneTests
    {
        private const string ScenePath = FrameworkPaths.ComponentGalleryScene;
        private ComponentGalleryHarness _harness;

        private VisualElement Root => _harness.GetComponent<UIDocument>().rootVisualElement;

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
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterCardMarksTest"));
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        }

        private IEnumerator Show(int look)
        {
            _harness.Show(ComponentGalleryHarness.Page.CardMarks, look);
            for (int f = 0; f < 6; f++) yield return null;
        }

        private static string Where(int look) => ComponentGalleryHarness.Looks[look].style + " " + ComponentGalleryHarness.Looks[look].mode;

        [UnityTest]
        public IEnumerator TheRingMark_WearsItsStatusTone_AtItsTokenSide_InEveryLook()
        {
            for (int look = 0; look < ComponentGalleryHarness.Looks.Length; look++)
            {
                yield return Show(look);
                for (int i = 0; i < RingMarkRule.Lines.Length; i++)
                {
                    var ring = Root.Q<TsRingMark>("marks-ring-" + RingMarkRule.Lines[i]);
                    Assert.IsNotNull(ring, Where(look) + ": the " + RingMarkRule.Lines[i] + " ring");
                    Assert.IsTrue(ThemeController.TryResolverFor(ring, out var theme), "precondition: the look's theme");
                    Assert.IsTrue(theme.TryColour("--ts-status-" + i, out var tone), "precondition: --ts-status-" + i);
                    Assert.IsTrue(theme.TryPixels("--ts-el-ring-mark-m", out float side), "the theme holds the ring's side");
                    Assert.Less(Vector4.Distance(tone, ring.Drawn), 0.01f, Where(look) + ": " + ring.name + " is drawn in --ts-status-" + i);
                    Assert.AreEqual(side, ring.layout.width, 0.5f, Where(look) + ": " + ring.name + " side");
                }
                var small = Root.Q<TsRingMark>("marks-ring-s-dotted");
                float s = 0f;
                Assert.IsTrue(ThemeController.TryResolverFor(small, out var t) && t.TryPixels("--ts-el-ring-mark-s", out s));
                Assert.AreEqual(s, small.layout.width, 0.5f, Where(look) + ": the small ring");
            }
        }

        [UnityTest]
        public IEnumerator AFactRow_KeepsAShortValueOnItsLine_AndDropsALongOneUnderItsWords()
        {
            for (int look = 0; look < ComponentGalleryHarness.Looks.Length; look++)
            {
                yield return Show(look);
                var shortRow = Root.Q<TsListRow>("marks-fact-short");
                var longRow = Root.Q<TsListRow>("marks-fact-long");
                Assert.IsTrue(shortRow.ClassListContains(TsListRow.FactClass), "a row with a value is a fact row");
                var sWords = shortRow.Q(className: TsListRow.Block + "__text").worldBound;
                var sValue = shortRow.Q(className: TsListRow.Block + "__value").worldBound;
                var lWords = longRow.Q(className: TsListRow.Block + "__text").worldBound;
                var lValue = longRow.Q(className: TsListRow.Block + "__value").worldBound;
                Assert.Less(sValue.yMin, sWords.yMax, Where(look) + ": a short value sits on its words' line");
                Assert.Greater(sValue.xMin, sWords.xMax - 0.5f, Where(look) + ": after its words");
                Assert.GreaterOrEqual(lValue.yMin, lWords.yMax - 0.5f, Where(look) + ": a long value drops under its words (DC-306)");
                Assert.LessOrEqual(lValue.xMax, longRow.worldBound.xMax + 0.5f, Where(look) + ": the long value stays inside its row");
            }
        }

        [UnityTest]
        public IEnumerator TheReadingLight_LightsOneBlock_AndMovesToTheNextWithoutTwoLit()
        {
            yield return Show(0);
            var stories = Root.Q<TsPanel>("marks-reading-stories");
            var about = Root.Q<TsPanel>("marks-reading-about");
            var layers = Root.Query(className: TsReadingLight.Block).ToList();
            Assert.AreEqual(1, layers.Count, "one light");
            Assert.AreSame(stories, layers[0].parent, "the block being read holds it");
            var lit = layers[0].resolvedStyle.unityMaterial.material;
            Assert.IsNotNull(lit, "TsLight sweeps it");
            Vector4 size = lit.GetVector(TsLight.SizeId), sweep = lit.GetVector(TsLight.SweepId);
            string seen = $"layout {layers[0].layout}, size {size}, sweep {sweep}, arc {lit.GetFloat(TsLight.ArcId)}, opacity {layers[0].resolvedStyle.opacity}";
            Assert.IsTrue(layers[0].layout.width > 0f && size.w > 0f && sweep.w > 0f && layers[0].resolvedStyle.opacity > 0.99f, "the light is seen: " + seen);
            var reading = new TsReadingLight(TsLight.Of(about));
            reading.Light(about, 0, "about");
            for (int f = 0; f < 3; f++) yield return null;
            Assert.AreSame(about, reading.Layer.parent, "a first light lands at once");
            bool fades = UiMotion.Plays(reading.Layer, MotionRule.Transition);
            reading.Light(stories, 0, "stories");
            Assert.AreEqual(!fades, reading.Layer.ClassListContains(TsReadingLight.StillClass), "it fades only when the motion gate plays a transition");
            if (fades) Assert.AreSame(about, reading.Layer.parent, "it fades out of the block before it moves");
            else Assert.AreSame(stories, reading.Layer.parent, "without a transition it moves at once");
            for (float t = 0f; t < 2f && reading.Layer.parent != stories; t += Time.unscaledDeltaTime) yield return null;
            Assert.AreSame(stories, reading.Layer.parent, "then lights the next block");
            Assert.IsFalse(about.Contains(reading.Layer), "never two lit: the block before is dark");
            reading.Off();
            Assert.IsNull(reading.Layer.parent);
        }

        [UnityTest]
        public IEnumerator TheStrongBadge_ReadsOnItsAccentFace_AndStandsOffThePage_InEveryLook()
        {
            for (int look = 0; look < ComponentGalleryHarness.Looks.Length; look++)
            {
                _harness.Show(ComponentGalleryHarness.Page.Marks, look);
                for (int f = 0; f < 6; f++) yield return null;
                var badge = Root.Q<TsBadge>("marks-badge-strong");
                Assert.IsNotNull(badge, Where(look) + ": the strong badge");
                Assert.IsTrue(ThemeController.TryResolverFor(badge, out var theme), "precondition: the look's theme");
                Assert.IsTrue(theme.TryColour("--ts-accent", out var accent), "precondition: --ts-accent");
                Assert.IsTrue(theme.TryColour("--ts-bg", out var ground), "precondition: --ts-bg");
                var volume = badge.hierarchy.Children().OfType<TsVolume>().FirstOrDefault();
                Assert.IsNotNull(volume, Where(look) + ": the badge paints its face");
                Assert.Less(Vector4.Distance(accent, volume.FaceColour), 0.01f, Where(look) + ": its face is the accent");
                Assert.GreaterOrEqual(UIAccessibility.ContrastRatio(volume.Composite, badge.Text.resolvedStyle.color), UIAccessibility.MinRatioNormalText, Where(look) + ": its words read");
                Assert.GreaterOrEqual(UIAccessibility.ContrastRatio(accent, ground), 3f, Where(look) + ": its shape stands off the page");
            }
        }

        [UnityTest]
        public IEnumerator ThePointDots_StandOffThePage_AndThisPlaceIsTheAccent_InEveryLook()
        {
            for (int look = 0; look < ComponentGalleryHarness.Looks.Length; look++)
            {
                yield return Show(look);
                var point = Root.Q<TsStatusDot>("marks-axis-point");
                var here = Root.Q<TsStatusDot>("marks-axis-here");
                Assert.IsNotNull(point, Where(look) + ": a point on the axis");
                Assert.IsTrue(ThemeController.TryResolverFor(point, out var theme), "precondition: the look's theme");
                Assert.IsTrue(theme.TryColour("--ts-accent", out var accent), "precondition: --ts-accent");
                foreach (string ground in new[] { "--ts-bg", "--ts-surface" })
                {
                    Assert.IsTrue(theme.TryColour(ground, out var page), "precondition: " + ground);
                    Assert.GreaterOrEqual(UIAccessibility.ContrastRatio(point.resolvedStyle.backgroundColor, page), 3f, Where(look) + ": a point stands off " + ground);
                }
                Assert.Less(Vector4.Distance(accent, here.resolvedStyle.backgroundColor), 0.01f, Where(look) + ": this place is the accent");
                Assert.Greater(here.layout.width, point.layout.width, Where(look) + ": this place is larger");
            }
        }

        [UnityTest]
        public IEnumerator TheTypeSizes_StepEachRoleUp_SmallToLarge_InEveryLook()
        {
            for (int look = 0; look < ComponentGalleryHarness.Looks.Length; look++)
            {
                yield return Show(look);
                var section = Root.Q<VisualElement>("marks-type-sizes");
                section.GetFirstAncestorOfType<ScrollView>().ScrollTo(section);
                for (int f = 0; f < 4; f++) yield return null;
                foreach (string role in new[] { "title", "heading", "eyebrow", "lede", "body", "quote" })
                {
                    float s = Root.Q<TsText>("marks-type-" + role + "-s").resolvedStyle.fontSize;
                    float m = Root.Q<TsText>("marks-type-" + role + "-m").resolvedStyle.fontSize;
                    float l = Root.Q<TsText>("marks-type-" + role + "-l").resolvedStyle.fontSize;
                    string what = role + " in " + ComponentGalleryHarness.Looks[look];
                    Assert.Less(s, m, what + ": s under m");
                    Assert.LessOrEqual(m, l, what + ": l at least m");
                    Assert.GreaterOrEqual(s, 13f, what + ": never under the smallest words");
                }
                var (style, mode) = ComponentGalleryHarness.Looks[look];
                yield return ThemePixelSet.GrabStill("type_sizes", section, render =>
                {
                    string to = Path.Combine(Application.dataPath, "..", "TestEvidence", "rounds", "U-CL-CARD-3");
                    Directory.CreateDirectory(to);
                    File.WriteAllBytes(Path.Combine(to, "type_sizes_" + style + "_" + mode + ".png"), render.EncodeToPNG());
                    Object.Destroy(render);
                });
            }
        }

        [UnityTest]
        public IEnumerator AReadingList_ShowsItsMarkerOnly_NoDividersNoFrame_AndAStrongBarWearsItsInk_InEveryLook()
        {
            for (int look = 0; look < ComponentGalleryHarness.Looks.Length; look++)
            {
                yield return Show(look);
                var section = Root.Q<VisualElement>("marks-reading-lists");
                section.GetFirstAncestorOfType<ScrollView>().ScrollTo(section);
                for (int f = 0; f < 4; f++) yield return null;
                string what = "in " + ComponentGalleryHarness.Looks[look];
                var bullets = Root.Q<TsList>("marks-list-bullet");
                foreach (var frame in bullets.Query(className: "ts-frame").ToList())
                    Assert.AreEqual(DisplayStyle.None, frame.resolvedStyle.display, what + ": a reading list wears no frame");
                foreach (var point in bullets.Query<TsListPoint>().ToList())
                {
                    Assert.GreaterOrEqual(point.Bullet.worldBound.xMin, bullets.worldBound.xMin, what + ": the bullet sits inside its list");
                    Assert.AreEqual(DisplayStyle.Flex, point.Bullet.resolvedStyle.display, what + ": a bullet list shows its bullets");
                    Assert.AreEqual(DisplayStyle.None, point.Number.resolvedStyle.display, what + ": ...and no numbers");
                    Assert.AreEqual(0f, point.resolvedStyle.borderBottomWidth, what + ": no divider under a point");
                    Assert.Greater(point.Bullet.worldBound.yMin, point.Words.worldBound.yMin, what + ": the bullet sits down in the first line");
                    Assert.Less(point.Bullet.worldBound.yMax, point.Words.worldBound.yMin + point.Words.resolvedStyle.fontSize * 1.4f, what + ": ...not under it");
                }
                var numbers = Root.Q<TsList>("marks-list-number").Query<TsListPoint>().ToList();
                for (int i = 0; i < numbers.Count; i++)
                {
                    Assert.AreEqual(DisplayStyle.None, numbers[i].Bullet.resolvedStyle.display, what + ": a numbered list shows no bullets");
                    Assert.AreEqual((i + 1) + ".", numbers[i].Number.text, what + ": its number");
                }
                foreach (string bar in new[] { "marks-bar-down", "marks-bar-across" })
                {
                    var line = Root.Q<TsDivider>(bar);
                    Assert.IsTrue(ThemeController.TryResolverFor(line, out var theme), what + ": a theme");
                    bool weighed = theme.TryPixels("--ts-cmp-divider-strong", out float strong);
                    bool inked = theme.TryColour("--ts-accent", out var accent);
                    Assert.IsTrue(weighed && inked, what + ": the strong weight and the ink are theme tokens");
                    float side = line.Down ? line.resolvedStyle.width : line.resolvedStyle.height;
                    Assert.AreEqual(strong, side, 0.5f, what + ": " + bar + " is as thick as the strong token");
                    Assert.Greater(line.Down ? line.resolvedStyle.height : line.resolvedStyle.width, strong * 4f, what + ": " + bar + " has its length");
                    Assert.AreEqual(accent, line.Painted, what + ": " + bar + " is painted in its ink");
                    Assert.AreEqual(0f, line.resolvedStyle.backgroundColor.a, what + ": " + bar + " shows no hairline under its ink");
                }
                var (style, mode) = ComponentGalleryHarness.Looks[look];
                yield return ThemePixelSet.GrabStill("reading_lists", section, render =>
                {
                    string to = Path.Combine(Application.dataPath, "..", "TestEvidence", "rounds", "U-CL-CARD-3");
                    Directory.CreateDirectory(to);
                    File.WriteAllBytes(Path.Combine(to, "reading_lists_" + style + "_" + mode + ".png"), render.EncodeToPNG());
                    Object.Destroy(render);
                });
            }
        }

        [UnityTest]
        public IEnumerator TheWash_TintsItsTopInItsFamilysColour_FadesOut_AndDrawsOnlyItsStart_InEveryLook()
        {
            for (int look = 0; look < ComponentGalleryHarness.Looks.Length; look++)
            {
                yield return Show(look);
                foreach (string start in LookKit.WashRule.Starts)
                {
                    var paper = Root.Q("marks-wash-" + start + "-about-" + TsWash.FamilyTone);
                    Assert.IsNotNull(paper, "precondition: the demo shows the " + start + " start");
                    var ground = paper.Q(className: TsWash.GroundClass);
                    Assert.AreEqual(paper.layout.width, ground.layout.width, 1f, Where(look) + " " + start + ": the ground fills its part");
                    Assert.AreEqual(start == LookKit.WashRule.Wave, paper.Q(className: TsWash.WaveClass).resolvedStyle.display == DisplayStyle.Flex, start + ": the wave only under Wave");
                    Assert.AreEqual(start == LookKit.WashRule.Tiles, paper.Q(className: TsWash.TilesClass).resolvedStyle.display == DisplayStyle.Flex, start + ": the tiles only under Tiles");
                }
                var fade = Root.Q("marks-wash-" + LookKit.WashRule.Fade + "-about-" + TsWash.FamilyTone);
                Assert.IsTrue(ThemeController.TryResolverFor(fade, out var theme), "precondition: the look's theme");
                Assert.IsTrue(theme.TryColour("--ts-family-about", out Color about), "precondition: the family colour");
                Assert.IsTrue(theme.TryColour(TsWash.TextTokenOf("about"), out Color words), "precondition: the family's text colour");
                var name = fade.Q(className: "cg-wash__eyebrow").Q<TsText>();
                Assert.Less(((Vector4)words - (Vector4)name.resolvedStyle.color).magnitude, 0.02f, Where(look) + ": the eyebrow in the family's words colour");
                var mark = fade.Q(className: "cg-wash__mark");
                Assert.Less(((Vector4)about - (Vector4)mark.resolvedStyle.backgroundColor).magnitude, 0.02f, Where(look) + ": the mark in the family's colour");
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_Wash_FourLooks_AndItsOptions()
        {
            string to = Path.Combine(Application.dataPath, "..", "TestEvidence", "rounds", "U-CL-CARD-3-D2", "wash_options");
            Directory.CreateDirectory(to);
            var asset = ThemeController.Load(ThemeController.DefaultThemeKey);
            var plan = ComponentGalleryStudy.Variants.Where(v => v.Family == "f25").Select(v => (v, v.Page, v.Ground)).ToList();
            yield return ComponentGalleryStudy.Run(_harness, asset, plan, a => "", to);
            Assert.AreEqual(plan.Count * ComponentGalleryHarness.Looks.Length, Directory.GetFiles(to, "f25*_cardmarks_*.png").Length, "every option in the four looks");
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_CardMarks_FourLooks_AndTheirOptions()
        {
            string to = Path.Combine(Application.dataPath, "..", "TestEvidence", "rounds", "U-CL-CARD-3", "kit_gaps");
            Directory.CreateDirectory(to);
            var asset = ThemeController.Load(ThemeController.DefaultThemeKey);
            var plan = ComponentGalleryStudy.Variants.Where(v => v.Family == "f23" || v.Family == "f24").Select(v => (v, v.Page, v.Ground)).ToList();
            yield return ComponentGalleryStudy.Run(_harness, asset, plan, a => "", to);
            Assert.AreEqual(plan.Count * ComponentGalleryHarness.Looks.Length, Directory.GetFiles(to, "f2*_cardmarks_*.png").Length, "every option in the four looks");
        }
    }
}
