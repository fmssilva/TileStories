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

namespace TileStories.Tests
{
    // U-MD2b's pieces on the gallery's Media controls page, real taps.
    // The Field button takes one tap anywhere on it; the compact Segmented stands 40 pt on one row; the Sub-row's keys keep 2 pt between
    // them and its dots are 22 pt; the animated icon rests on its still frame.
    [Category("Services")]
    public class MediaControlsGalleryTests
    {
        private const string ScenePath = FrameworkPaths.ComponentGalleryScene;
        private ComponentGalleryHarness _harness;
        private VisualElement _root;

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
            _harness.Show(ComponentGalleryHarness.Page.MediaControls, 0);
            _root = _harness.GetComponent<UIDocument>().rootVisualElement;
            for (int i = 0; i < 4; i++) yield return null;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            var scene = SceneManager.GetSceneByPath(ScenePath);
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterMediaControlsGalleryTest"));
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        }

        private T Find<T>(string name) where T : VisualElement
        {
            var e = _root.Q<T>(name);
            Assert.IsNotNull(e, "precondition: the page shows " + name);
            return e;
        }

        [UnityTest]
        public IEnumerator TheFieldButton_OneTapAnywhere_ClicksOnce()
        {
            var field = Find<TsField>("field-normal");
            int clicks = 0;
            field.Clicked += () => clicks++;
            var scroll = _root.Q<ScrollView>();
            yield return CardTestInput.TapInView(scroll, field.Box);
            Assert.AreEqual(1, clicks, "the box's middle");
            var icon = field.FilterIcon.worldBound.center;
            yield return CardTestInput.Tap(field.panel, icon);
            Assert.AreEqual(2, clicks, "on the icon: the same one target");
            var words = field.Words.worldBound;
            yield return CardTestInput.Tap(field.panel, new Vector2(words.xMin + 2f, words.center.y));
            Assert.AreEqual(3, clicks, "on the words");
        }

        [UnityTest]
        public IEnumerator TheCompactRow_40Pt_OneLine_TheFieldNoWiderThanItsWords()
        {
            var seg = Find<TsSegmented>("md10-media-seg");
            var field = Find<TsField>("md10-media-field");
            float compact = CardTestInput.TokenPx("--ts-button-height-s");
            Assert.AreEqual(compact, seg.layout.height, 1f, "the Segmented: 40 pt");
            Assert.AreEqual(compact, field.Box.layout.height, 1f, "the Field: 40 pt");
            Assert.IsFalse(seg.IsList, "compact never becomes the list");
            Assert.AreEqual(seg.Items[0].worldBound.center.y, seg.Items[1].worldBound.center.y, 1f, "one row");
            var wide = Find<TsField>("md10-animate-field");
            Assert.Less(field.layout.width, field.parent.layout.width * 0.75f, "sized to its words, not the row (MD-480)");
            Assert.AreEqual(field.parent.contentRect.xMax, field.layout.xMax, 2f, "right-aligned");
            Assert.Greater(wide.layout.width, 0f);
            yield return null;
        }

        [UnityTest]
        public IEnumerator TheCompactSegmented_AsMd10_TheThumbFlush_TheCountsLighterAndSmaller()
        {
            yield return null;
            var media = Find<TsSegmented>("md10-media-seg");
            var animate = Find<TsSegmented>("md10-wall-seg");
            Debug.Log("[U-FX5] compact widths: Grid|Timeline " + media.layout.width + " pt, Wall 3|Pictures 4|3D 1 " + animate.layout.width + " pt");
            Assert.AreEqual(0f, animate.resolvedStyle.paddingLeft + animate.resolvedStyle.paddingTop, 0.01f, "no track padding: the thumb flush");
            Assert.AreEqual(CardTestInput.TokenPx("--ts-seg-pad-x"), animate.Items[1].resolvedStyle.paddingLeft, 0.01f, "the V12d sides of the words");
            Assert.AreEqual(CardTestInput.TokenPx("--ts-size-chip"), animate.Items[1].Q<Label>("words").resolvedStyle.fontSize, 0.01f, "the words at the chip size");
            var chosen = animate.Items[0];
            Assert.AreEqual(animate.layout.height - animate.resolvedStyle.borderTopWidth - animate.resolvedStyle.borderBottomWidth, chosen.layout.height, 1f, "the chosen thumb fills the track's height (flush, md-10)");
            Assert.AreEqual((3, 4, 1), (animate.CountOf(0), animate.CountOf(1), animate.CountOf(2)), "the counts after the words");
            Assert.AreEqual(-1, media.CountOf(0), "no count given: none shown");
            var words = chosen.Q<Label>("words");
            var count = chosen.Q<Label>("count");
            Assert.AreEqual("Wall", words.text);
            Assert.AreEqual(FontStyle.Bold, words.resolvedStyle.unityFontStyleAndWeight, "precondition: the words bold");
            Assert.AreEqual(FontStyle.Normal, count.resolvedStyle.unityFontStyleAndWeight, "the count in the regular weight");
            Assert.Less(count.resolvedStyle.fontSize, words.resolvedStyle.fontSize, "the count smaller than its words");
            Assert.AreEqual(animate.Items[1].Q<Label>("words").resolvedStyle.color, count.resolvedStyle.color, "the count in the softer ink, chosen or not");
            Assert.Greater(count.worldBound.xMin, words.worldBound.xMax, "after its words");
        }

        [UnityTest]
        public IEnumerator TheTooLongField_DropsWholeParts_NoCutWord_NoBandOverThem()
        {
            var field = Find<TsField>("field-fading");
            yield return null;
            string shown = System.Text.RegularExpressions.Regex.Replace(field.Words.text, "<[^>]*>", "");
            string all = field.Lead + field.Rest;
            Assert.Less(shown.Length, all.Length, "precondition: too long, some parts drop");
            StringAssert.StartsWith(shown, all, "the first parts, in order");
            Assert.IsTrue(shown.Length == all.Length || all.Substring(shown.Length).TrimStart().StartsWith(TsField.PartBreak.ToString()), "cut only before a part: never a word (" + shown + ")");
            float need = field.Words.MeasureTextSize(field.Words.text, 0f, VisualElement.MeasureMode.Undefined, 0f, VisualElement.MeasureMode.Undefined).x;
            Assert.LessOrEqual(need, field.Words.parent.contentRect.width + 1f, "what shows fits its room");
            foreach (var child in field.Box.Children())
                Assert.IsFalse(child.resolvedStyle.backgroundColor.a > 0.01f && child.worldBound.Overlaps(field.Words.worldBound) && child != field.Words.parent,
                    "no painted band over the words: " + child.name);
        }

        [UnityTest]
        public IEnumerator SubRowKeysAndDots_4PtGaps_22PtDots()
        {
            var row = Find<SubRowView>("period-raised");
            float gap = CardTestInput.TokenPx("--ts-era-key-gap");
            float dot = CardTestInput.TokenPx("--ts-disc-point");
            Assert.AreEqual(4f, gap, 0.01f, "precondition: the gap token");
            var a = row.PeriodKeys[0].worldBound;
            var b = row.PeriodKeys[1].worldBound;
            Assert.AreEqual(gap, b.xMin - a.xMax, 0.6f, "4 pt between keys");
            var d = row.PeriodDots[0].Q<TsStatusDot>().layout;
            Assert.AreEqual((dot, dot), (d.width, d.height), "the dots not chosen: --ts-disc-point");
            yield return null;
        }

        [UnityTest]
        public IEnumerator TheFiltersPanelHead_NoLineNorChevron_RoundKinds_ThePrintsWordSizes_ARaisedWhen()
        {
            var row = Find<SubRowView>("md22-subrow");
            Assert.AreEqual(DisplayStyle.None, row.Arc.resolvedStyle.display, "MD-481: no long line");
            Assert.AreEqual(DisplayStyle.None, row.Chevron.resolvedStyle.display, "no close chevron: the field closes it");
            float disc = CardTestInput.TokenPx("--ts-subrow-head-disc");
            var all = row.Kinds[0].Q(className: "ts-ibtn__disc");
            Assert.AreEqual((disc, disc), (all.layout.width, all.layout.height), "round discs, the chrome size");
            Assert.AreEqual(LineMark.Chosen, TsSurface.MarkOf(all) & LineMark.Chosen, "the chosen's accent ring (U-CL KIT-U4A: the Selected disc's line mark, no border)");
            Assert.AreEqual(DisplayStyle.None, row.Kinds[0].Dot.resolvedStyle.display, "no check badge (V12d)");
            Assert.IsTrue(row.Kinds[0].Q(className: "ts-ibtn__label").worldBound.yMin >= all.worldBound.yMax, "the word under its disc");
            Assert.AreNotEqual(LineMark.None, TsSurface.MarkOf(row.Kinds[3].Q(className: "ts-ibtn__disc")) & LineMark.Cta, "the CTA kind lit gold (U-CL KIT-U4A: the disc-cta pick 'raised n2 +cta', the CTA mark on its disc, no halo)");
            float words = CardTestInput.TokenPx("--ts-size-caption"), caps = CardTestInput.TokenPx("--ts-size-key"), kinds = CardTestInput.TokenPx("--ts-navbar-label");
            Assert.AreEqual((14f, 10.5f, 11.5f), (words, caps, kinds), "precondition: the V12d sizes, pt for pt");
            Assert.AreEqual(caps, row.PeriodKeys[0].Q<Label>().resolvedStyle.fontSize, 0.01f, "key words (capitals)");
            Assert.AreEqual(words, row.PeriodDots[0].Q<Label>().resolvedStyle.fontSize, 0.01f, "dot words");
            Assert.AreEqual(kinds, row.Kinds[0].Q<Label>().resolvedStyle.fontSize, 0.01f, "kind words (the tab size)");
            var volume = row.Periods.Q<TsVolume>();
            Assert.AreEqual(((SurfaceDepth?)SurfaceDepth.Sunk, DisplayStyle.Flex), (TsSurface.DepthOf(row.Periods), volume.resolvedStyle.display), "the When block: the kit's sub-row well (U-CL KIT-U4A: --ts-cmp-subrow-well 'sunk', supersedes AT-108's raised well)");
            Assert.Greater(volume.LayerCount, 0, "its raised shadow drawn");
            yield return null;
        }

        [UnityTest]
        public IEnumerator TheAnimatedIcon_LoopsForEver_FrameByTheRule()
        {
            var button = Find<TsIconButton>("animated-animate");
            var icon = button.Animated;
            Assert.IsNotNull(icon, "precondition: the moving glyph");
            double now = 0;
            icon.Clock = () => now;
            icon.Play();
            Assert.AreEqual(0, icon.Frame, "starts on frame 0");
            now = 0.35;
            yield return null;
            yield return null;
            int frame = AnimatedIconRule.FrameAt(0.35f, AnimatedIconRule.Animate, false);
            Assert.AreEqual(frame, icon.Frame, "frame by the rule");
            now = 0.35 + 10 * AnimatedIconRule.Animate.Cycle;
            yield return null;
            yield return null;
            Assert.AreEqual(frame, icon.Frame, "ten loops later it still moves, on the same beat (U-ICONS-1)");
            Assert.AreEqual("animate_" + frame, icon.Key);
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_MediaControlsPage()
        {
            string written = null;
            yield return _harness.Capture(new[] { ComponentGalleryHarness.Page.MediaControls }, w => written = w, null, new[] { "phone" });
            Debug.Log("[U-FX5] " + written);
        }
    }
}
