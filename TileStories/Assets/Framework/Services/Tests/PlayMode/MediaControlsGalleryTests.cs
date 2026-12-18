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
    // U-MD2b's pieces on the Component Gallery's Media controls page, real taps on the real panel (Premium light).
    // The Field button takes one tap anywhere on it; the compact Segmented stands 40 pt on one row; the Sub-row's keys keep 2 pt between
    // them and its dots are 22 pt; a tap in the pill's panel ends the pill; the animated icon rests on its still frame.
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
            // - md-10 R13 (2 px per pt): the chosen thumb flush with the track, 12 pt each side of a segment's words; the widths are judged on
            //   the x2 print beside the mockup (text measured at x1 runs ~1 % wider than at the print's x2)
            Assert.AreEqual(0f, animate.resolvedStyle.paddingLeft + animate.resolvedStyle.paddingTop, 0.01f, "no track padding: the thumb flush");
            // - V12d (AT-255, G-A D1): a key keeps its words and check at the mock's 4 pt sides (the md-10 12 pt superseded)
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
        public IEnumerator TheFadingField_TheWordsLoseTheirAlpha_NoBandOverThem()
        {
            var field = Find<TsField>("field-fading");
            yield return null;
            var alphas = TsField.AlphasOf(field.Words.text);
            Assert.Greater(alphas.Length, 0, "precondition: too long, the words fade");
            Assert.AreEqual(1f, alphas[0], 1e-3f, "the first letter whole");
            Assert.Less(alphas[alphas.Length - 1], 0.05f, "gone under the icon");
            foreach (var child in field.Box.Children())
                Assert.IsFalse(child.resolvedStyle.backgroundColor.a > 0.01f && child.worldBound.Overlaps(field.Words.worldBound) && child != field.Words.parent,
                    "no painted band over the words: " + child.name);
        }

        [UnityTest]
        public IEnumerator SubRowKeysAndDots_4PtGaps_22PtDots()
        {
            var row = Find<SubRowView>("period-raised");
            // - V12d (AT-252(2), AT-255, G-A D15): the era keys raised in the well, 4 pt apart (the md 2 pt superseded)
            float gap = CardTestInput.TokenPx("--ts-era-key-gap");
            float dot = CardTestInput.TokenPx("--ts-subrow-kind-disc-h");
            Assert.AreEqual(4f, gap, 0.01f, "precondition: the gap token");
            var a = row.PeriodKeys[0].worldBound;
            var b = row.PeriodKeys[1].worldBound;
            Assert.AreEqual(gap, b.xMin - a.xMax, 0.6f, "4 pt between keys");
            var d = row.PeriodDots[0].Q<TsStatusDot>().layout;
            Assert.AreEqual((dot, dot), (d.width, d.height), "22 pt dots");
            yield return null;
        }

        [UnityTest]
        public IEnumerator TheFiltersPanelHead_NoLineNorChevron_RoundKinds_ThePrintsWordSizes_ARaisedWhen()
        {
            var row = Find<SubRowView>("md22-subrow");
            Assert.AreEqual(DisplayStyle.None, row.Arc.resolvedStyle.display, "MD-481: no long line");
            Assert.AreEqual(DisplayStyle.None, row.Chevron.resolvedStyle.display, "no close chevron: the field closes it");
            // - V12d (AT-255, G-A D14): the head's kinds are the mock's 40 pt discs over tab-size words, no check badge; the era keys' words
            //   the key role (10.5, D15): the md-22 36 pt discs, 14/13 words and badge superseded
            float disc = CardTestInput.TokenPx("--ts-subrow-head-disc");
            var all = row.Kinds[0].Q(className: "ts-ibtn__disc");
            Assert.AreEqual((disc, disc), (all.layout.width, all.layout.height), "round discs, the chrome size");
            Assert.AreEqual(CardTestInput.TokenPx("--ts-chosen-border"), all.resolvedStyle.borderTopWidth, 0.01f, "the chosen's accent ring");
            Assert.AreEqual(DisplayStyle.None, row.Kinds[0].Dot.resolvedStyle.display, "no check badge (V12d)");
            Assert.IsTrue(row.Kinds[0].Q(className: "ts-ibtn__label").worldBound.yMin >= all.worldBound.yMax, "the word under its disc");
            Assert.IsNotNull(row.Kinds[3].Q<TsHalo>(), "the CTA kind lit gold");
            float words = CardTestInput.TokenPx("--ts-size-caption"), caps = CardTestInput.TokenPx("--ts-size-key"), kinds = CardTestInput.TokenPx("--ts-navbar-label");
            Assert.AreEqual((14f, 10.5f, 11.5f), (words, caps, kinds), "precondition: the V12d sizes, pt for pt");
            Assert.AreEqual(caps, row.PeriodKeys[0].Q<Label>().resolvedStyle.fontSize, 0.01f, "key words (capitals)");
            Assert.AreEqual(words, row.PeriodDots[0].Q<Label>().resolvedStyle.fontSize, 0.01f, "dot words");
            Assert.AreEqual(kinds, row.Kinds[0].Q<Label>().resolvedStyle.fontSize, 0.01f, "kind words (the tab size)");
            var volume = row.Periods.Q<TsVolume>();
            Assert.AreEqual(("well", DisplayStyle.Flex), (volume.Kind, volume.resolvedStyle.display), "the When block: the raised well's own shadow (AT-108)");
            Assert.Greater(volume.LayerCount, 0, "its raised shadow drawn");
            yield return null;
        }

        [UnityTest]
        public IEnumerator TheCountdownPill_ATapInItsPanel_EndsIt_KeepOpenToo()
        {
            var panel = Find<VisualElement>("md22-subrow");
            var host = panel.parent;
            var pill = new TsCountdownPill(8f);
            host.Add(pill);
            pill.Clock = () => 0;
            TsCountdownPill.EndReason? why = null;
            pill.Ended += r => why = r;
            pill.Start(host);
            yield return null;
            yield return null;
            Assert.AreEqual("Closes in 8", pill.Words.text, "precondition: counting");
            var scroll = _root.Q<ScrollView>();
            yield return CardTestInput.TapInView(scroll, pill.KeepOpen);
            Assert.AreEqual(TsCountdownPill.EndReason.KeepOpen, why, "Keep open, not a panel tap");
            Assert.IsNull(pill.parent, "gone");

            var second = new TsCountdownPill(8f);
            host.Add(second);
            second.Clock = () => 0;
            TsCountdownPill.EndReason? why2 = null;
            second.Ended += r => why2 = r;
            second.Start(host);
            yield return null;
            var sub = (SubRowView)panel;
            yield return CardTestInput.TapInView(scroll, sub.PeriodKeys[0]);
            Assert.AreEqual(TsCountdownPill.EndReason.PanelTap, why2, "any tap in its panel");
            Assert.IsNull(second.parent);
        }

        [UnityTest]
        public IEnumerator TheAnimatedIcon_EndsOnItsRestFrame()
        {
            var button = Find<TsIconButton>("animated-animate");
            var icon = button.Animated;
            Assert.IsNotNull(icon, "precondition: the moving glyph");
            double now = 0;
            icon.Clock = () => now;
            icon.Play();
            Assert.AreEqual(0, icon.Frame, "starts on frame 0");
            now = 0.3;
            yield return null;
            yield return null;
            Assert.AreEqual(AnimatedIconRule.FrameAt(0.3f, AnimatedIconRule.Animate, false), icon.Frame, "frame by the rule");
            now = AnimatedIconRule.Ends(AnimatedIconRule.Animate) + 0.1;
            yield return null;
            yield return null;
            Assert.AreEqual(AnimatedIconRule.Animate.Rest, icon.Frame, "rests on its frame (the 3rd)");
            Assert.AreEqual("animate_" + AnimatedIconRule.Animate.Rest, icon.Key);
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
