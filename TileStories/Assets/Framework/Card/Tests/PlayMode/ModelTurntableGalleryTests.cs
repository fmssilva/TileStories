// The model_3d turntable on the gallery card, through the real preview stage.
// A real one-finger drag turns the model; the pinch goes through ModelTurntableBlockView.Pinch; auto-spin rests under Reduced and Calm.
// Generic fit, contrast and tap-target checks are CardGalleryTests' own.
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;
using TileStories.Media;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace TileStories.Tests
{
    [Category("Card")]
    public class ModelTurntableGalleryTests
    {
        private const string ScenePath = FrameworkPaths.CardGalleryScene;
        private CardGalleryHarness _harness;

        private static int IndexOf(string name) => CardGalleryDefinitions.All.ToList().FindIndex(e => e.Name == name);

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
                _harness = Object.FindFirstObjectByType<CardGalleryHarness>();
                yield return null;
            }
            Assert.IsNotNull(_harness, "the gallery scene holds CardGalleryHarness");
            _harness.EnsureBuilt();
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            var scene = SceneManager.GetSceneByPath(ScenePath);
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterModelTurntableGalleryTest"));
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        }

        private IEnumerator ShowBlock(string name, System.Action<ModelTurntableBlockView> got)
        {
            _harness.Show(IndexOf(name));
            yield return CardGalleryChecks.SettledBlock(_harness, name, v => got((ModelTurntableBlockView)v));
        }

        private static Color AverageColorOf(RenderTexture tex)
        {
            var prev = RenderTexture.active;
            RenderTexture.active = tex;
            var pixels = new Texture2D(tex.width, tex.height, TextureFormat.RGBA32, false);
            pixels.ReadPixels(new Rect(0, 0, tex.width, tex.height), 0, 0);
            pixels.Apply();
            RenderTexture.active = prev;
            var raw = pixels.GetPixels32();
            long r = 0, g = 0, b = 0;
            foreach (var p in raw) { r += p.r; g += p.g; b += p.b; }
            Object.Destroy(pixels);
            int n = raw.Length;
            return new Color(r / (255f * n), g / (255f * n), b / (255f * n));
        }

        [UnityTest]
        public IEnumerator DefaultModel_LoadsAndRenders_ARealDragRotatesIt_APinchZoomsWithinLimits()
        {
            ModelTurntableBlockView view = null;
            yield return ShowBlock("model_3d_turntable_default", v => view = v);
            yield return null;

            Assert.IsTrue(view.ShowsModel, "the Framework's own default model loaded and is drawn");
            Assert.AreEqual("Drag to rotate, pinch to zoom", view.Hint.text);

            Color before = AverageColorOf(view.Texture);

            yield return CardTestInput.DragFrom(view.Frame.panel, view.Frame.worldBound.center, new Vector2(120f, 0f));
            yield return null;
            Assert.AreNotEqual(0f, view.State.Yaw, "a real one-finger drag rotated the model");

            Color afterDrag = AverageColorOf(view.Texture);
            Assert.AreNotEqual(before, afterDrag, "the rotation actually changed what is drawn, not just the state");

            float yawAfterDrag = view.State.Yaw;
            view.Pinch(1.5f);
            yield return null;
            Assert.AreEqual(yawAfterDrag, view.State.Yaw, "a pinch never turns the model, only its zoom");
            Assert.AreEqual(1.5f, view.State.Zoom, 0.001f);

            view.Pinch(100f);
            yield return null;
            Assert.AreEqual(TurntableRule.MaxZoom, view.State.Zoom, 0.001f, "zoom stays inside TurntableRule's own limits");
        }

        [UnityTest]
        public IEnumerator DefaultModel_ARealNinetyDegreeDrag_KeepsEveryPixelInsideTheStage()
        {
            ModelTurntableBlockView view = null;
            yield return ShowBlock("model_3d_turntable_default", v => view = v);
            yield return null;
            Assert.IsTrue(view.ShowsModel, "precondition: the model is drawn");
            PreviewPixels.AssertDrawnInsideWithMargin(view.Texture, "at rest");

            yield return CardTestInput.DragFrom(view.Frame.panel, view.Frame.worldBound.center, new Vector2(300f, 0f));
            yield return null;
            Assert.AreEqual(90f, view.State.Yaw, 1f, "precondition: the real drag turned the model a quarter turn");
            PreviewPixels.AssertDrawnInsideWithMargin(view.Texture, "after a real 90 degree drag");
        }

        [UnityTest]
        public IEnumerator AutoSpin_TurnsOnItsOwnAfterAPause_AndAFingerStopsIt()
        {
            ModelTurntableBlockView view = null;
            yield return ShowBlock("model_3d_turntable_autospin", v => view = v);
            yield return null;
            Assert.IsTrue(view.ShowsModel);

            float startYaw = view.State.Yaw;
            yield return new WaitForSecondsRealtime(2.6f);
            Assert.AreNotEqual(startYaw, view.State.Yaw, "auto spin turned the model on its own after the pause");

            float yawOnTouch = view.State.Yaw;
            yield return CardTestInput.DragFrom(view.Frame.panel, view.Frame.worldBound.center, Vector2.zero, frames: 1);
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.AreEqual(yawOnTouch, view.State.Yaw, 0.5f, "just touched: the pause has not elapsed again yet, so no new spin");
        }

        [UnityTest]
        public IEnumerator AutoSpin_StandsStillUnderReducedAndCalm_TurnsWhenMotionComesBack()
        {
            var before = ThemeController.Motion;
            bool cut = ThemeController.ReduceCut;
            try
            {
                ModelTurntableBlockView view = null;
                yield return ShowBlock("model_3d_turntable_autospin", v => view = v);
                yield return null;
                Assert.IsTrue(view.ShowsModel);
                foreach (var level in new[] { MotionLevel.Reduced, MotionLevel.Calm })
                {
                    ThemeController.SetMotion(level, false);
                    yield return null;
                    float yaw = view.State.Yaw;
                    yield return new WaitForSecondsRealtime(TurntableRule.AutoSpinResumeAfter + 0.6f);
                    Assert.AreEqual(yaw, view.State.Yaw, 0f, level + ": the 3D auto-spin kind is off, the model stands still");
                }
                ThemeController.SetMotion(MotionLevel.Follow, false);
                float still = view.State.Yaw;
                yield return new WaitForSecondsRealtime(TurntableRule.AutoSpinResumeAfter + 0.6f);
                Assert.AreNotEqual(still, view.State.Yaw, "motion back: it turns again, no rebind");
            }
            finally { ThemeController.SetMotion(before, cut); }
        }

        [UnityTest]
        public IEnumerator AutoSpin_StopsAdvancing_WhileScrolledOutOfTheViewport_AndResumesBackInView()
        {
            ModelTurntableBlockView view = null;
            yield return ShowBlock("model_3d_turntable_autospin", v => view = v);
            yield return null;
            Assert.IsTrue(view.ShowsModel);

            var stack = _harness.Sheet.Stack;
            var slot = stack.SlotOf(view);
            var farAway = new VisualElement { style = { height = 4000f } };
            stack.Scroll.contentContainer.Add(farAway);
            yield return null;
            stack.Scroll.ScrollTo(farAway);
            yield return CardTestInput.Settle(0.2f);
            Assert.IsFalse(slot.worldBound.Overlaps(stack.Scroll.contentViewport.worldBound), "the block's slot is really out of the viewport now");

            float yawWhileHidden = view.State.Yaw;
            yield return new WaitForSecondsRealtime(2.6f);
            Assert.AreEqual(yawWhileHidden, view.State.Yaw, "scrolled out: auto spin asked for nothing, so the state never advanced");

            stack.Scroll.ScrollTo(slot);
            yield return CardTestInput.Settle(0.2f);
            Assert.IsTrue(slot.worldBound.Overlaps(stack.Scroll.contentViewport.worldBound), "back in the viewport");
            yield return new WaitForSecondsRealtime(2.6f);
            Assert.AreNotEqual(yawWhileHidden, view.State.Yaw, "back in view: auto spin resumed on its own, no rebind needed");

            stack.Scroll.contentContainer.Remove(farAway);
        }

        [UnityTest]
        public IEnumerator AMissingModel_WithAFallbackPicture_ShowsTheFallback_NeverTheSurface()
        {
            ModelTurntableBlockView view = null;
            yield return ShowBlock("model_3d_turntable_missing-with-fallback", v => view = v);
            yield return null;
            Assert.IsFalse(view.ShowsModel);
            Assert.AreEqual(DisplayStyle.Flex, view.Fallback.Root.resolvedStyle.display);
            Assert.IsNotNull(view.Fallback.Texture, "the authored Fallback Picture loaded and shows in place of the model");
        }

        [UnityTest]
        public IEnumerator AMissingModel_WithNoFallbackPicture_ShowsCardImagesOwnUnavailableWords()
        {
            ModelTurntableBlockView view = null;
            yield return ShowBlock("model_3d_turntable_missing-no-fallback", v => view = v);
            yield return null;
            Assert.IsFalse(view.ShowsModel);
            Assert.AreEqual(DisplayStyle.Flex, view.Fallback.Root.resolvedStyle.display);
            Assert.AreNotEqual("", view.Fallback.Unavailable.text, "no Fallback Picture authored: CardImage's own 'unavailable' words");
        }

        [UnityTest]
        public IEnumerator DisplayTakeover_IsANonInteractiveTeaser_ARealTapOpensItFullScreen_ARealDragRotatesIt_BackReleasesTheSecondSlot()
        {
            ModelTurntableBlockView view = null;
            yield return ShowBlock("model_3d_turntable_takeover", v => view = v);
            yield return null;
            Assert.AreEqual(CardOptions.DisplayTakeover, view.Display);
            Assert.AreEqual(DisplayStyle.None, view.Hint.resolvedStyle.display, "no drag hint on a teaser that cannot be dragged");
            Assert.AreEqual(DisplayStyle.Flex, view.TeaserOpenButton.resolvedStyle.display);
            Assert.AreEqual("The stone arch", view.TeaserName.text);
            Assert.IsTrue(view.ShowsModel, "the teaser's own static first render (no fallback authored)");
            Assert.IsTrue(UIAccessibility.MeetsMinTapTarget(view.TeaserOpenButton.worldBound.width, view.TeaserOpenButton.worldBound.height));
            yield return CardGalleryChecks.Render("Card_model3d_takeover_teaser");

            float restingYaw = view.State.Yaw;
            yield return CardTestInput.DragFrom(view.Frame.panel, view.Frame.worldBound.center, new Vector2(120f, 0f));
            yield return null;
            Assert.AreEqual(restingYaw, view.State.Yaw, "the teaser itself does not rotate on drag");

            int before = Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None).Length;

            yield return CardTestInput.Tap(view.TeaserOpenButton.panel, view.TeaserOpenButton.worldBound.center);
            yield return CardTestInput.Settle(0.15f);
            var takeover = _harness.Sheet.Takeover;
            Assert.IsTrue(takeover.IsOpen, "a real tap on the teaser's button opened it full screen");
            Assert.AreEqual("The stone arch", takeover.TitleText, "the head's title: the model's own");

            var full = view.FullScreenView;
            Assert.IsNotNull(full, "a second instance over a second preview slot");
            Assert.AreEqual(CardOptions.DisplayInline, full.Display, "full screen is never itself a teaser");
            Assert.AreEqual(DisplayStyle.Flex, full.Hint.resolvedStyle.display, "the full-screen view offers the real drag/pinch hint");
            Assert.AreNotSame(view.Texture, full.Texture, "a second slot: its own RenderTexture, not the teaser's");
            Assert.IsTrue(full.ShowsModel);
            yield return CardGalleryChecks.Render("Card_model3d_takeover_fullscreen");

            float before2 = full.State.Yaw;
            yield return CardTestInput.DragFrom(full.Frame.panel, full.Frame.worldBound.center, new Vector2(120f, 0f));
            yield return null;
            Assert.AreNotEqual(before2, full.State.Yaw, "a real one-finger drag rotates it full screen");
            Assert.AreEqual(restingYaw, view.State.Yaw, "and never touches the teaser's own (resting) state");

            yield return CardTestInput.Tap(takeover.Back.panel, takeover.Back.worldBound.center);
            yield return CardTestInput.Settle(0.15f);
            Assert.IsFalse(takeover.IsOpen, "Back closed it");
            Assert.IsNull(view.FullScreenView, "and the second slot was let go");
            Assert.IsTrue(view.ShowsModel, "the card's own teaser picture is untouched");

            yield return null;
            int after = Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None).Length;
            Assert.AreEqual(before, after, "nothing was left behind: the second slot's model/root are gone, the shared rig stays");
        }
    }
}
