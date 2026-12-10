using System.Collections;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Tests
{
    // The App tab's read-along on real text (DC-175, DC-176, LY2-07): a block's three lines, a caption on dark glass and a bubble, laid
    // out on a real runtime panel (the shared PanelSettings' copy drawing into a texture, on a host the scene never saves). The glyph
    // quads group into the text's words (DC-234), one band per line from the tail to the head, the tail kept on the line above at a
    // break; the head glides through its word, Reduce Motion steps word by word; the look's head and tail tokens per mode; Detach
    // leaves no layer.
    [Category("Services")]
    public class TsReadAlongViewTests
    {
        private const string Words = "For about 250 years the kings of Portugal lived by the river, in a palace that opened straight onto the Tagus.";
        private const int WordCount = 21, MaxFrames = 240;
        private const float PageWidthPx = 330f, PageHeightPx = 600f;

        private GameObject _host;
        private PanelSettings _panel;
        private RenderTexture _texture;
        private VisualElement _light, _dark;
        private double _now;

        [UnitySetUp]
        public IEnumerator OpenAPanel()
        {
            var shared = AssetDatabase.LoadAssetAtPath<PanelSettings>(FrameworkPaths.PanelSettings);
            Assert.IsNotNull(shared, "precondition: the shared PanelSettings at " + FrameworkPaths.PanelSettings);
            _panel = Object.Instantiate(shared);
            _panel.scaleMode = PanelScaleMode.ConstantPixelSize;
            _panel.scale = 1f;
            _texture = new RenderTexture((int)PageWidthPx, (int)PageHeightPx, 24);
            _panel.targetTexture = _texture;
            _host = new GameObject("TsReadAlongViewTests") { hideFlags = HideFlags.HideAndDontSave };
            var document = _host.AddComponent<UIDocument>();
            document.panelSettings = _panel;
            _light = Look(document.rootVisualElement, "premium", "light", 0f);
            _dark = Look(document.rootVisualElement, "premium", "dark", PageHeightPx / 2f);
            _now = 10;
            yield return null;
        }

        [TearDown]
        public void Close()
        {
            Object.DestroyImmediate(_host);
            Object.DestroyImmediate(_panel);
            _texture.Release();
            Object.DestroyImmediate(_texture);
        }

        private static VisualElement Look(VisualElement top, string style, string mode, float y)
        {
            var root = new VisualElement { name = style + "-" + mode };
            root.style.position = Position.Absolute;
            root.style.top = y;
            root.style.width = PageWidthPx;
            root.style.height = PageHeightPx / 2f;
            ThemeController.ApplyLook(root, style, mode);
            top.Add(root);
            return root;
        }

        // A body text on `root` with the read-along on it, once its glyphs are grouped into words
        private IEnumerator Read(VisualElement root, System.Action<TsReadAlong> got, TextElement text = null, VisualElement holder = null)
        {
            text ??= new TsText(Words, "body");
            root.Add(holder ?? text);
            var read = TsReadAlong.On(text);
            read.Clock = () => _now;
            read.Reduced = () => false;
            for (int f = 0; f < MaxFrames && read.WordTexts.Count < WordCount; f++) yield return null;
            got(read);
        }

        [UnityTest]
        public IEnumerator TheGlyphs_GroupIntoTheTextsWords_InReadingOrder_OnSeveralLines()
        {
            TsReadAlong read = null;
            yield return Read(_light, r => read = r);
            Assert.AreEqual(WordCount, read.WordTexts.Count, "every word, spaces between them never a word (DC-234)");
            Assert.AreEqual("Portugal", read.WordTexts[7]);
            Assert.AreEqual("Tagus.", read.WordTexts[WordCount - 1]);
            int[] line = ReadAlongBandRule.Lines(read.Words);
            Assert.GreaterOrEqual(line[WordCount - 1], 2, "three lines at this width");
            for (int i = 1; i < WordCount; i++)
                if (line[i] == line[i - 1]) Assert.Greater(read.Words[i].xMin, read.Words[i - 1].xMax, "word " + i + " right of the word before");
        }

        [UnityTest]
        public IEnumerator TheComet_OneBandPerLine_TheTailAcrossTheBreak_TheHeadUnderlined()
        {
            TsReadAlong read = null;
            yield return Read(_light, r => read = r);
            int[] line = ReadAlongBandRule.Lines(read.Words);
            int first2 = System.Array.IndexOf(line, 1);
            read.Pose(first2 + 1.6);
            yield return null;
            var paint = read.LastPaint;
            Assert.AreEqual(2, paint.Bands.Count, "the tail's 6 words: the end of line 1 and line 2's start, one band each");
            Assert.AreEqual(read.Words[first2 - 1].xMax, paint.Bands[0].X1, 0.5f, "line 1's band runs to its last word: the tail stays there");
            Assert.AreEqual(first2 + 1, paint.HeadWord);
            Assert.IsTrue(paint.HasUnderline, "the head word underlined");
            Assert.LessOrEqual(paint.Bands[1].X1, paint.Head.Value.xMin + 0.5f, "the band stops where the head starts (never lit twice)");
            Assert.Greater(paint.Bands[1].X1, read.Words[first2].xMax, "the space before the head is lit too: no hole");
            Assert.AreEqual(0.58f, paint.HeadAlpha, 0.01f, "Premium light head: 46 % as seen (58 % in the linear blend)");
            Assert.AreEqual(0.44f, read.TailColour.a, 0.01f, "the tail's strongest: 34 % as seen (44 % linear)");
        }

        [UnityTest]
        public IEnumerator TheDarkLook_HasTheLighterHead()
        {
            TsReadAlong read = null;
            yield return Read(_dark, r => read = r);
            read.Pose(5.5);
            yield return null;
            Assert.AreEqual(0.24f, read.HeadColour.a, 0.01f, "LY2-07: the dark head, text >= 4.5:1 (24 % linear)");
            Assert.AreEqual(0.24f, read.LastPaint.HeadAlpha, 0.01f);
        }

        [UnityTest]
        public IEnumerator TheHead_GlidesThroughItsWord_ReduceMotion_StepsWordByWord()
        {
            TsReadAlong read = null;
            yield return Read(_light, r => read = r);
            read.Follow(3, 400);
            Assert.IsTrue(read.Moving, "a gliding head ticks");
            _now += 0.2;
            for (int f = 0; f < 30; f++) { _now += 0.016; yield return null; }
            Assert.Greater(read.Head, 3.2, "half the word said: the head inside it");
            Assert.LessOrEqual(read.Head, 3 + ReadAlongRule.MaxShare + 1e-6, "never past 97 % of it");
            read.Reduced = () => true;
            read.Follow(4, 400);
            yield return null;
            Assert.AreEqual(5.0, read.Head, 1e-3, "Reduce Motion: on the whole word at once");
            Assert.AreEqual(4, read.LastPaint.HeadWord);
            Assert.Greater(read.LastPaint.Bands.Count, 0, "the tail stays");
        }

        [UnityTest]
        public IEnumerator TheLineSaid_LeavesTheTail_ThenFadesOut()
        {
            TsReadAlong read = null;
            yield return Read(_light, r => read = r);
            read.Follow(WordCount - 1, 300);
            read.Finish();
            yield return null;
            Assert.IsFalse(read.LastPaint.Head.HasValue, "no head once said");
            Assert.Greater(read.LastPaint.Bands.Count, 0, "the tail stays");
            _now += TsReadAlong.FadeMs / 1000 + 0.1;
            for (int f = 0; f < 5; f++) yield return null;
            Assert.Less(read.Head, 0, "faded: nothing lit");
        }

        [UnityTest]
        public IEnumerator ACaption_AndABubble_TakeTheSameLight()
        {
            var cap = new TsText(Words, "caption");
            TsReadAlong onCap = null;
            yield return Read(_dark, r => onCap = r, cap);
            onCap.Pose(4.5);
            yield return null;
            Assert.AreEqual(4, onCap.LastPaint.HeadWord, "the caption lit");
            var bubble = new TsBubble(Words, "none");
            TsReadAlong onBubble = null;
            yield return Read(_light, r => onBubble = r, bubble.WordsText, bubble);
            onBubble.Pose(2.5);
            yield return null;
            Assert.AreEqual(WordCount, onBubble.WordTexts.Count, "the bubble's words");
            Assert.AreEqual(2, onBubble.LastPaint.HeadWord, "the bubble lit");
        }

        [UnityTest]
        public IEnumerator Detach_LeavesNoLayer_AndGivesTheTextItsGlyphsBack()
        {
            TsReadAlong read = null;
            yield return Read(_light, r => read = r);
            var text = read.Text;
            Assert.AreEqual(read.Layer.hierarchy.parent, text.hierarchy.parent, "the layer is the text's sibling");
            Assert.AreEqual(text.hierarchy.parent.hierarchy.IndexOf(text) - 1, text.hierarchy.parent.hierarchy.IndexOf(read.Layer), "just behind it");
            Assert.AreEqual(PickingMode.Ignore, read.Layer.pickingMode, "it never takes a tap");
            read.Detach();
            Assert.IsNull(read.Layer.hierarchy.parent, "the layer is gone");
            Assert.IsNull(TsReadAlong.Of(text), "nothing on the text");
            Assert.IsNull(text.PostProcessTextVertices, "the text's own glyph hook back (none)");
        }
    }
}
