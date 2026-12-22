// Kit scroll-to by the gate; taps through TsTap; the selection tick.
using System.Collections;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Tests
{
    [Category("Services")]
    public class KitMotionTapTests
    {
        private const float PageWidthPx = 390f, PageHeightPx = 700f;

        private GameObject _host;
        private PanelSettings _panel;
        private RenderTexture _texture;
        private VisualElement _root;

        [UnitySetUp]
        public IEnumerator OpenAPage()
        {
            var shared = AssetDatabase.LoadAssetAtPath<PanelSettings>(FrameworkPaths.PanelSettings);
            Assert.IsNotNull(shared, "precondition: the shared PanelSettings");
            _panel = Object.Instantiate(shared);
            _panel.scaleMode = PanelScaleMode.ConstantPixelSize;
            _panel.scale = 1f;
            _texture = new RenderTexture((int)PageWidthPx, (int)PageHeightPx, 24);
            _panel.targetTexture = _texture;
            _host = new GameObject("KitMotionTapTests") { hideFlags = HideFlags.HideAndDontSave };
            var document = _host.AddComponent<UIDocument>();
            document.panelSettings = _panel;
            _root = new VisualElement();
            _root.style.width = PageWidthPx;
            _root.style.height = PageHeightPx;
            ThemeController.ApplyLook(_root, "premium", "light");
            document.rootVisualElement.Add(_root);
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

        private TsScroll TallScroll()
        {
            var scroll = new TsScroll();
            scroll.style.height = PageHeightPx;
            for (int i = 0; i < 20; i++)
            {
                var block = new VisualElement { name = "block-" + i };
                block.style.height = 200f;
                scroll.Add(block);
            }
            _root.Add(scroll);
            return scroll;
        }

        private static IEnumerator Frames(int n)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        [UnityTest]
        public IEnumerator GlideTo_GlidesOverItsDuration_ReducedLandsAtOnce()
        {
            var scroll = TallScroll();
            yield return Frames(3);
            Assert.AreEqual(MotionForm.Play, UiMotion.Of(scroll, MotionRule.ScrollTo), "precondition: the page follows");
            var target = scroll.Q("block-10");
            float goal = target.worldBound.y - scroll.contentContainer.worldBound.y;
            bool done = false;
            var glide = scroll.GlideTo(target, () => done = true);
            Assert.IsNotNull(glide, "a glide is under way");
            float early = Time.realtimeSinceStartup + 0.12f;
            while (scroll.scrollOffset.y <= 0f && Time.realtimeSinceStartup < early) yield return null;
            float mid = scroll.scrollOffset.y;
            Assert.Greater(mid, 0f, "it has left");
            Assert.Less(mid, goal - 1f, "it is still on its way at the start");
            float until = Time.realtimeSinceStartup + 2f;
            while (!done && Time.realtimeSinceStartup < until) yield return null;
            Assert.IsTrue(done, "it arrives");
            Assert.AreEqual(goal, scroll.scrollOffset.y, 1f);

            scroll.EnableInClassList(UiMotion.ReducedClass, true);
            target = scroll.Q("block-2");
            goal = target.worldBound.y - scroll.contentContainer.worldBound.y;
            Assert.IsNull(scroll.GlideTo(target), "Reduced: scroll to is a cut");
            Assert.AreEqual(goal, scroll.scrollOffset.y, 1f, "landed at once");
        }

        [UnityTest]
        public IEnumerator ARowAndATile_TapThroughTsTap_ASwitchTicks()
        {
            var row = new TsListRow("Row");
            var tile = new TsMediaTile();
            tile.style.width = 120f;
            tile.style.height = 120f;
            var toggle = new TsSwitch(false);
            int rows = 0, tiles = 0;
            row.Tapped += () => rows++;
            tile.Tapped += () => tiles++;
            _root.Add(row);
            _root.Add(tile);
            _root.Add(toggle);
            yield return Frames(3);
            Assert.AreEqual(TsTap.Looks.Shade, row.Answer.Look, "rows: the shade");
            Assert.AreEqual(TsTap.Looks.Style, tile.Answer.Look, "tiles: the style's press");

            yield return CardTestInput.Tap(row.panel, row.worldBound.center);
            Assert.AreEqual(1, rows);
            Assert.AreEqual(UiCueRule.Tap, UiCueService.Last.Cue, "the row answers with the tap cue");
            yield return Frames(3);
            yield return CardTestInput.Tap(tile.panel, tile.worldBound.center);
            Assert.AreEqual(1, tiles);
            Assert.AreEqual(UiCueRule.Tap, UiCueService.Last.Cue, "the tile answers with the tap cue");
            yield return Frames(3);
            yield return CardTestInput.Tap(toggle.panel, toggle.worldBound.center);
            Assert.IsTrue(toggle.value, "the switch turned on");
            Assert.AreEqual(UiCueRule.Select, UiCueService.Last.Cue, "a switch plays the selection tick");
        }
    }
}
