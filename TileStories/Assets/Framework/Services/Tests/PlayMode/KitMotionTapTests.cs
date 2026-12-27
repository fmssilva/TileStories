// Kit scroll-to, Place, glide time, paged glide, swipe zone, taps.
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
        public IEnumerator Place_MovesAtOnce_AndGlideToSeconds_TravelsForTheClientsTime()
        {
            var scroll = TallScroll();
            yield return Frames(3);
            TsScroll.Place(scroll, 640f);
            Assert.AreEqual(640f, scroll.scrollOffset.y, 0.5f, "placed in the same call");
            yield return Frames(3);
            Assert.AreEqual(640f, scroll.scrollOffset.y, 0.5f, "and it stays: no glide moved it");

            const float seconds = 0.6f;
            bool done = false;
            float started = Time.realtimeSinceStartup;
            Assert.IsNotNull(TsScroll.GlideTo(scroll, () => 1640f, () => done = true, seconds: seconds), "1000 to travel: a glide");
            float half = started + seconds * 0.5f;
            while (Time.realtimeSinceStartup < half) yield return null;
            Assert.IsFalse(done, "half its time in, still on its way");
            Assert.That(scroll.scrollOffset.y, Is.GreaterThan(641f).And.LessThan(1639f), "part way there");
            float until = started + seconds * 3f;
            while (!done && Time.realtimeSinceStartup < until) yield return null;
            Assert.IsTrue(done, "it arrives");
            Assert.AreEqual(seconds, Time.realtimeSinceStartup - started, 0.2f, "over the client's seconds, not the token's");
            Assert.AreEqual(1640f, scroll.scrollOffset.y, 0.5f);
        }

        [UnityTest]
        public IEnumerator GlidePage_GlidesTheValueOverTheDuration_AFingerStopsIt_ReducedLandsAtOnce()
        {
            var scroll = TallScroll();
            yield return Frames(3);
            float seconds = (float)EnterExitPresetRule.Seconds(UiMotion.TokenReader(scroll)(TsScroll.PageToken));
            Assert.Greater(seconds, 0f, "precondition: the page turn's --ts-duration");
            var seen = new System.Collections.Generic.List<float>();
            bool done = false;
            float started = Time.realtimeSinceStartup;
            Assert.IsNotNull(TsScroll.GlidePage(scroll, 0f, -300f, seen.Add, () => done = true), "a turn under way");
            float until = started + seconds * 4f + 1f;
            while (!done && Time.realtimeSinceStartup < until) yield return null;
            Assert.IsTrue(done, "it lands");
            Assert.AreEqual(-300f, seen[seen.Count - 1], 0.5f, "on the value asked");
            Assert.IsTrue(seen.Exists(v => v < -1f && v > -299f), "through the values between: a glide, not a jump");
            for (int i = 1; i < seen.Count; i++) Assert.LessOrEqual(seen[i], seen[i - 1] + 0.01f, "one way only");
            Assert.AreEqual(seconds, Time.realtimeSinceStartup - started, 0.25f, "over --ts-duration");
            Assert.AreEqual(StyleKeyword.Null, scroll.style.translate.keyword, "the scroll's own translate is never written: the client draws");

            done = false;
            seen.Clear();
            Assert.IsNotNull(TsScroll.GlidePage(scroll, 0f, 300f, seen.Add, () => done = true));
            using (var down = PointerDownEvent.GetPooled())
            {
                down.target = scroll.contentViewport;
                scroll.contentViewport.SendEvent(down);
            }
            int stoppedAt = seen.Count;
            float past = Time.realtimeSinceStartup + seconds * 2f;
            while (Time.realtimeSinceStartup < past) yield return null;
            Assert.IsFalse(done, "a finger stopped it: no landing");
            Assert.AreEqual(stoppedAt, seen.Count, "and it draws no more");

            scroll.EnableInClassList(UiMotion.ReducedClass, true);
            done = false;
            seen.Clear();
            Assert.IsNull(TsScroll.GlidePage(scroll, 0f, -300f, seen.Add, () => done = true), "Reduced: a transition is no glide");
            Assert.IsTrue(done, "landed at once");
            CollectionAssert.AreEqual(new[] { -300f }, seen, "one value: the landing");
        }

        [UnityTest]
        public IEnumerator AStopsSheet_SwipeZone_TakesAVerticalDrag_NotASidewaysOne()
        {
            var sheet = new TsSheet(TsSheet.Form.Stops) { PeekFrom = () => 100f };
            var strip = new VisualElement { name = "strip" };
            strip.style.height = 60f;
            strip.Add(new TsIconButton(TsIcons.More, "glass", "m") { name = "strip-key" });
            sheet.Surface.Add(strip);
            sheet.GrabZone(strip, swipe: true);
            _root.Add(sheet);
            yield return Frames(3);
            sheet.Rest(SheetStopRule.Stop.Half);
            yield return Frames(3);
            float half = sheet.Motion.TargetHeight;
            Assert.Greater(half, 100f, "precondition: the sheet rests at Half");
            yield return CardTestInput.TouchDrag(_root.panel, strip.worldBound.center, new Vector2(120f, 0f));
            Assert.AreEqual(half, sheet.Motion.TargetHeight, 0.5f, "a sideways swipe is not the sheet's");
            yield return CardTestInput.TouchDrag(_root.panel, sheet.Q("strip-key").worldBound.center, new Vector2(0f, -300f), 4);
            Assert.AreEqual(SheetStopRule.Stop.Full, sheet.StopAt, "a swipe up from the key's row raises the sheet");
            Assert.AreEqual("full", sheet.Stop);
            Assert.AreEqual(sheet.Motion.Stops.Full, sheet.Motion.TargetHeight, 0.5f);
            sheet.RemoveFromHierarchy();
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
