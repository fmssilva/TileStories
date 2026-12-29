using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Data;
using TileStories.Find;
using TileStories.Services;
using TileStories.Wall;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace TileStories.Tests
{
    // The block frame and the two modes on the REAL card (_3.3 P4.4b, R13.1, R12.5-6, D2): every block of the scroll sits in an opaque
    // surface inside its rim, the bar and the footer do not; Emphasis quiet / featured; and the RENDER half of the measured palettes -- each
    // block's edge >= 3:1 against the sheet ground over the camera stand-in (P0 S5's sunny azulejo wall), in light and in dark, at the worst
    [Category("Services")]
    [Ignore("redesign: the block frame, its rim, emphasis shadow and glare on the Cards look; the Cards container look, superseded by Open, M2b")]
    public class ThemeFrameSceneTests : SearchSceneFixture
    {
        [UnitySetUp]
        public IEnumerator PinTheCardsLook()
        {
            var config = ConfigCopy();
            config.card_settings.container.blocks = CardOptions.BlocksCards;
            CardHost.Of(Session).ApplyCardSettings(config);
            yield return CardTestInput.Settle(0.3f);
        }

        private const string PhotoPath = FrameworkPaths.GalleryBackdrop;
        private const float SampleOffset = 3f;

        private VisualElement _photo;

        [UnityTearDown]
        public IEnumerator RestoreTheMode()
        {
            _photo?.RemoveFromHierarchy();
            ThemeController.SetMode("");
            yield return null;
        }

        private IEnumerator OpenAtFull(string poi)
        {
            SelectionEventBus.Select(poi);
            yield return CardTestInput.UntilSettled(Card.Sheet);
            Card.Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.UntilSettled(Card.Sheet);
            Assert.IsTrue(Card.Sheet.IsOpen, "precondition: " + poi + "'s card is open");
        }

        private float HeroHeight() => Card.Sheet.Stack.HeaderView?.HeroPart.layout.height ?? 0f;

        private List<VisualElement> FramedSlots() =>
            Card.Sheet.Stack.Scroll.contentContainer.Query(className: BlockFrame.FramedClass).ToList();

        [UnityTest]
        public IEnumerator EveryBlockOfTheScroll_SitsInAnOpaqueFrame_TheBarAndTheFooterDoNot()
        {
            yield return OpenAtFull("lamp");
            var stack = Card.Sheet.Stack;
            var scrollSlots = stack.Scroll.contentContainer.Query(className: "card-block-slot").ToList();
            Assert.Greater(scrollSlots.Count, 20, "precondition: The Lamp's scroll holds its blocks");
            float padding = CardTestInput.TokenPx("--ts-space-4");
            Color surface = default;
            Assert.IsTrue(ThemeController.TryResolverFor(stack.Scroll, out var theme) && theme.TryColour("--ts-surface", out surface),
                "precondition: the card sits under the theme");
            Assert.AreEqual(BlocksWaitingToBeRead("lamp"), scrollSlots.Count(s => s.resolvedStyle.display == DisplayStyle.None),
                "precondition: only the blocks that wait to be read are hidden");
            foreach (var slot in scrollSlots.Where(s => s.resolvedStyle.display != DisplayStyle.None))
            {
                Assert.IsTrue(slot.ClassListContains(BlockFrame.FramedClass), slot.name + ": every block of the scroll is framed");
                Assert.AreEqual(surface, slot.resolvedStyle.backgroundColor, "the frame is the theme's opaque surface");
                Assert.AreEqual(1f, slot.resolvedStyle.backgroundColor.a, "opaque: no text of a block sits on the glass");
                Assert.AreEqual(padding, slot.resolvedStyle.paddingLeft, 0.01f, "padding 16 on the 8 grid (--ts-space-4)");
                Assert.AreEqual(padding, slot.resolvedStyle.paddingTop, 0.01f);
                Assert.Greater(slot.resolvedStyle.borderLeftWidth, 0f, "the rim's outer line");
                Assert.AreEqual(DisplayStyle.Flex, slot.Q(className: BlockFrame.RimClass).resolvedStyle.display, "the rim band shows");
                Assert.AreEqual(DisplayStyle.Flex, slot.Q(className: BlockFrame.ShadowClass).resolvedStyle.display, "the shadow part shows");
            }
            foreach (var chrome in new[] { stack.HeaderSlot, stack.Footer })
                Assert.IsFalse(chrome.Query(className: BlockFrame.FramedClass).ToList().Any(), chrome.name + ": the bar and the footer are chrome, never framed");
            var heading = scrollSlots.Select(s => s.Q<Label>(className: "card-block-heading")).First(h => h != null && h.resolvedStyle.display == DisplayStyle.Flex);
            Assert.AreEqual(surface, CardTestInput.EffectiveBackground(heading), "a heading's ground is its frame, never the glass behind it");
        }

        [UnityTest]
        public IEnumerator PicturesAndTracks_RunToTheFramesInnerEdge_WordsKeepThePadding()
        {
            yield return OpenAtFull("lamp");
            float padding = CardTestInput.TokenPx("--ts-space-4");
            var regions = FramedSlots().SelectMany(slot => slot.Query(className: BlockFrame.BleedClass).ToList()
                    .Where(r => r.resolvedStyle.display == DisplayStyle.Flex && r.worldBound.width > 0f).Select(r => (slot, r))).ToList();
            var kinds = regions.Select(p => p.r.parent?.GetClasses().FirstOrDefault(c => c != "card-block") ?? "").Distinct().ToList();
            Assert.GreaterOrEqual(regions.Count, 5, "precondition: The Lamp holds several pictures and tracks in frames: " + string.Join(", ", kinds));
            foreach (var (slot, region) in regions)
            {
                float one = CardGalleryChecks.OnePixel(slot);
                string what = region.name + "." + string.Join(".", region.GetClasses()) + " in " + string.Join(".", region.parent.GetClasses());
                Assert.AreEqual(-padding, region.resolvedStyle.marginLeft, 0.01f, what + ": the bleed is minus the frame's padding");
                Assert.AreEqual(-padding, region.resolvedStyle.marginRight, 0.01f, what + ": on both sides");
                float inner = slot.worldBound.xMin + slot.resolvedStyle.borderLeftWidth;
                float innerEnd = slot.worldBound.xMax - slot.resolvedStyle.borderRightWidth;
                Assert.AreEqual(inner, region.worldBound.xMin, one, what + ": starts at the frame's inner edge");
                Assert.AreEqual(innerEnd, region.worldBound.xMax, one, what + ": ends at the frame's inner edge");
            }
            foreach (var slot in regions.Select(p => p.slot).Distinct())
            {
                var heading = slot.Q<Label>(className: "card-block-heading");
                if (heading == null || heading.resolvedStyle.display != DisplayStyle.Flex) continue;
                Assert.AreEqual(slot.worldBound.xMin + slot.resolvedStyle.borderLeftWidth + padding, heading.worldBound.xMin, CardGalleryChecks.OnePixel(slot),
                    slot.name + ": its heading keeps the 16 pt padding");
            }
        }

        [UnityTest]
        public IEnumerator Emphasis_QuietIsAHairlineWithNoBandOrShadow_FeaturedDeepensTheShadow_LiveFromTheConfig()
        {
            var lamp = FindHost.Of(Session).SearchPois.First(p => p.id == "lamp");
            var blocks = lamp.card.blocks;
            var sources = blocks.First(b => b.kind == "sources");
            var story = blocks.First(b => b.kind == "rich_text");
            string sourcesBefore = sources.emphasis, storyBefore = story.emphasis;
            try
            {
                sources.emphasis = CardOptions.EmphasisQuiet;
                story.emphasis = CardOptions.EmphasisFeatured;
                yield return OpenAtFull("lamp");
                var quiet = Card.Sheet.Stack.SlotOfBlock(sources.key);
                var featured = Card.Sheet.Stack.SlotOfBlock(story.key);
                var normal = FramedSlots().First(s => s != quiet && s != featured && s.ClassListContains("card-block-slot--normal"));
                Assert.IsTrue(quiet.ClassListContains("card-block-slot--quiet"), "the quiet class is on its slot");
                Assert.AreEqual(DisplayStyle.None, quiet.Q(className: BlockFrame.RimClass).resolvedStyle.display, "quiet: no rim band");
                Assert.AreEqual(DisplayStyle.None, quiet.Q(className: BlockFrame.ShadowClass).resolvedStyle.display, "quiet: no shadow");
                Assert.AreEqual(normal.resolvedStyle.borderTopWidth, quiet.resolvedStyle.borderTopWidth, "quiet keeps the hairline edge");
                Assert.LessOrEqual(quiet.Q<Label>(className: "card-block-heading").resolvedStyle.fontSize,
                    normal.Q<Label>(className: "card-block-heading").resolvedStyle.fontSize, "quiet: never a larger label (DC-305: the label row is the eyebrow, the smallest size)");
                Color deep = default;
                Assert.IsTrue(ThemeController.TryResolverFor(featured, out var theme) && theme.TryColour("--ts-elevation-2", out deep), "precondition: the theme's deeper shadow");
                Assert.AreEqual(deep, featured.Q(className: BlockFrame.ShadowClass).resolvedStyle.unityBackgroundImageTintColor, "featured: the deeper shadow");
                Assert.Greater(featured.Q<Label>(className: "card-block-heading").resolvedStyle.fontSize,
                    normal.Q<Label>(className: "card-block-heading").resolvedStyle.fontSize, "featured: a larger label");
                sources.emphasis = "loud";
                Card.Rebind();
                yield return CardTestInput.Settle();
                Assert.IsTrue(Card.Sheet.Stack.SlotOfBlock(sources.key).ClassListContains("card-block-slot--normal"), "an unknown emphasis is normal");
            }
            finally { sources.emphasis = sourcesBefore; story.emphasis = storyBefore; }
        }

        [UnityTest]
        public IEnumerator EveryBlocksEdge_ClearsThreeToOne_AgainstTheGlassOverTheSunnyWall_InBothModes([Values("light", "dark")] string mode)
        {
            yield return OpenAtFull("lamp");
            PutTheWallBehind();
            ThemeController.SetMode(mode);
            Card.Sheet.Stack.Scroll.scrollOffset = new Vector2(0f, HeroHeight() + 40f);
            yield return CardTestInput.Settle();
            yield return new WaitForEndOfFrame();
            var shot = ScreenCapture.CaptureScreenshotAsTexture();
            try
            {
                var viewport = CardTestInput.VisibleStack(Card.Sheet);
                var slots = FramedSlots().Where(s => viewport.Contains(s.worldBound.min) && viewport.Contains(s.worldBound.max)).ToList();
                Assert.Greater(slots.Count, 0, "precondition: at least one whole block is in view to measure, clear of the chrome: " + viewport);
                float worst = float.MaxValue; string worstAt = "";
                foreach (var slot in slots)
                    foreach (var (outside, line, inside) in EdgeSamples(slot.worldBound))
                    {
                        var sheet = Card.Sheet.Stack.Sheets.SheetOf(slot);
                        Assert.IsNotNull(sheet, slot.name + ": precondition -- a block of the scroll sits on its section sheet");
                        Assert.IsTrue(sheet.Root.worldBound.Contains(outside), slot.name + ": the ground sampled at " + outside + " is its own sheet's glass");
                        Color ground = PixelAt(shot, outside), rim = PixelAt(shot, line), surface = PixelAt(shot, inside);
                        float edge = Mathf.Max(UIAccessibility.ContrastRatio(rim, ground), UIAccessibility.ContrastRatio(surface, ground));
                        if (edge < worst) { worst = edge; worstAt = $"{slot.name} at {line} (rim {(Color32)rim}, surface {(Color32)surface}, ground {(Color32)ground})"; }
                    }
                File.WriteAllBytes(TestEvidence.PathFor("Theme", "frame_over_wall_" + mode + ".png"), shot.EncodeToPNG());
                File.AppendAllText(TestEvidence.PathFor("Theme", "frame_edges.txt"), $"{mode}: worst edge {worst:0.00}:1 -- {worstAt}\n");
                Assert.GreaterOrEqual(worst, UIAccessibility.MinRatioLargeTextOrUIComponent, mode + ": the worst block edge over the sunny wall -- " + worstAt);
            }
            finally { Object.Destroy(shot); }
        }

        [UnityTest]
        public IEnumerator TheCardUnderGlare_IsRendered_InBothModes([Values("light", "dark")] string mode)
        {
            yield return OpenAtFull("painting");
            PutTheWallBehind();
            ThemeController.SetMode(mode);
            var root = Card.Sheet.Root.panel.visualTree;
            var glare = new VisualElement { pickingMode = PickingMode.Ignore };
            glare.style.position = Position.Absolute;
            glare.style.left = 0; glare.style.top = 0; glare.style.right = 0; glare.style.bottom = 0;
            glare.style.backgroundColor = Color.white;
            glare.style.opacity = 0.35f;
            root.Add(glare);
            try
            {
                Card.Sheet.Stack.Scroll.scrollOffset = new Vector2(0f, HeroHeight());
                yield return CardTestInput.Settle();
                yield return new WaitForEndOfFrame();
                var shot = ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(TestEvidence.PathFor("Theme", "glare_painting_" + mode + ".png"), shot.EncodeToPNG());
                Assert.Greater(shot.width, 0, "the render was taken");
                Object.Destroy(shot);
            }
            finally { glare.RemoveFromHierarchy(); }
        }

        private void PutTheWallBehind()
        {
#if UNITY_EDITOR
            var photo = AssetDatabase.LoadAssetAtPath<Texture2D>(PhotoPath);
#else
            Texture2D photo = null;
#endif
            Assert.IsNotNull(photo, "the sunny-wall photo " + PhotoPath + " -- SETUP");
            var root = Card.Sheet.Layer.parent;
            _photo = new VisualElement { name = "test-camera-stand-in", pickingMode = PickingMode.Ignore };
            _photo.style.position = Position.Absolute;
            _photo.style.left = 0; _photo.style.top = 0; _photo.style.right = 0; _photo.style.bottom = 0;
            _photo.style.backgroundImage = photo;
            _photo.style.unityBackgroundScaleMode = ScaleMode.ScaleAndCrop;
            root.Insert(0, _photo);
        }

        private static IEnumerable<(Vector2 Outside, Vector2 Line, Vector2 Inside)> EdgeSamples(Rect box)
        {
            const int perSide = 6;
            for (int i = 1; i <= perSide; i++)
            {
                float tx = Mathf.Lerp(box.xMin + box.width * 0.25f, box.xMax - box.width * 0.25f, (i - 1f) / (perSide - 1f));
                float ty = Mathf.Lerp(box.yMin + box.height * 0.25f, box.yMax - box.height * 0.25f, (i - 1f) / (perSide - 1f));
                yield return (new Vector2(tx, box.yMin - SampleOffset), new Vector2(tx, box.yMin + 0.5f), new Vector2(tx, box.yMin + SampleOffset));
                yield return (new Vector2(tx, box.yMax + SampleOffset), new Vector2(tx, box.yMax - 0.5f), new Vector2(tx, box.yMax - SampleOffset));
                yield return (new Vector2(box.xMin - SampleOffset, ty), new Vector2(box.xMin + 0.5f, ty), new Vector2(box.xMin + SampleOffset, ty));
                yield return (new Vector2(box.xMax + SampleOffset, ty), new Vector2(box.xMax - 0.5f, ty), new Vector2(box.xMax - SampleOffset, ty));
            }
        }

        private Color PixelAt(Texture2D shot, Vector2 panelPoint)
        {
            float scale = shot.width / Card.Sheet.Layer.panel.visualTree.layout.width;
            int x = Mathf.Clamp(Mathf.FloorToInt(panelPoint.x * scale), 0, shot.width - 1);
            int y = Mathf.Clamp(shot.height - 1 - Mathf.FloorToInt(panelPoint.y * scale), 0, shot.height - 1);
            return shot.GetPixel(x, y);
        }
    }
}
