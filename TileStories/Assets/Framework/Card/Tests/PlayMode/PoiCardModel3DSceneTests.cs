// model_3d turntable and Display Takeover on the real LivingRoomScene.
// Closing the card releases every preview slot; the room scan fixture covers Fit = Visible.
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Data;
using TileStories.Wall;
using TileStories.Services;
using TileStories.Media;

namespace TileStories.Tests
{
    [Category("Card")]
    public class PoiCardModel3DSceneTests : SearchSceneFixture
    {
        private PoiCardSheetView Sheet => Card.Sheet;

        private IEnumerator OpenFull(string poiId)
        {
            SelectionEventBus.Select(poiId);
            yield return CardTestInput.UntilSettled(Card.Sheet);
            Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.UntilSettled(Card.Sheet);
        }

        private System.Collections.Generic.List<ModelTurntableBlockView> Models =>
            Sheet.Stack.BoundViews.OfType<ModelTurntableBlockView>().ToList();

        [UnityTest]
        public IEnumerator TheLamp_HoldsBothTurntableBlocks_TheTakeoverTeaserAndTheInlineRoomScan()
        {
            yield return OpenFull("lamp");
            var models = Models;
            Assert.AreEqual(2, models.Count, "the Lamp's two model_3d blocks (the takeover teaser + the inline room scan) are both bound");

            var teaser = models[0];
            Sheet.Stack.Scroll.ScrollTo(Sheet.Stack.SlotOf(teaser));
            yield return CardTestInput.Settle(0.2f);
            Assert.AreEqual(CardOptions.DisplayTakeover, teaser.Display, "block_58's real config display");
            Assert.IsTrue(teaser.ShowsModel, "the real CardPreviewStage rendered the teaser's own first render");
            Assert.IsNotNull(teaser.Texture);
            yield return Capture("Model3D_Default_Idle");
            float teaserYaw = teaser.State.Yaw;
            yield return CardTestInput.DragFrom(teaser.Frame.panel, teaser.Frame.worldBound.center, new Vector2(150f, 0f));
            yield return null;
            Assert.AreEqual(teaserYaw, teaser.State.Yaw, "the teaser itself never rotates on drag");

            var roomScan = models[1];
            Sheet.Stack.Scroll.ScrollTo(Sheet.Stack.SlotOf(roomScan));
            yield return CardTestInput.Settle(0.2f);
            Assert.AreEqual(CardOptions.DisplayInline, roomScan.Display);
            Assert.AreEqual(ModelFitMode.Visible, roomScan.Fit, "block_59's authored Fit reached the real card");
            Assert.AreEqual(ModelFitMode.YawSafe, teaser.Fit, "block_58 sets no Fit: the default Yaw Safe");
            Assert.IsTrue(roomScan.ShowsModel, "the real CardPreviewStage rendered this block's model");
            Assert.IsNotNull(roomScan.Texture);
            yield return Capture("Model3D_RoomScan_Idle");
            float before = roomScan.State.Yaw;
            yield return CardTestInput.DragFrom(roomScan.Frame.panel, roomScan.Frame.worldBound.center, new Vector2(150f, 0f));
            yield return null;
            Assert.AreNotEqual(before, roomScan.State.Yaw, "a real one-finger drag rotated the inline room scan");
            yield return CardTestInput.Settle(0.1f);
            PreviewPixels.AssertDrawnInsideWithMargin(roomScan.Texture, "the inline room scan after a real drag");
            yield return Capture("Model3D_RoomScan_Dragged");

            SelectionEventBus.Clear();
            yield return CardTestInput.Settle();
        }

        [Category("Core")]
        [UnityTest]
        public IEnumerator TheLamp_TakeoverTeaser_ARealTapOpensItFullScreen_ARealDragRotatesIt_BackKeepsTheCardsStopAndScroll()
        {
            yield return OpenFull("lamp");
            var teaser = Models[0];
            yield return CardTestInput.IntoReach(Sheet, teaser.TeaserOpenButton);
            var scroll = Sheet.Stack.Scroll;
            float scrollOffset = scroll.scrollOffset.y;
            Assert.Greater(scrollOffset, 0f, "precondition: the card is really scrolled to the teaser");

            yield return CardTestInput.Tap(teaser.TeaserOpenButton.panel, teaser.TeaserOpenButton.worldBound.center);
            yield return CardTestInput.Settle(0.15f);
            var takeover = Sheet.Takeover;
            Assert.IsTrue(takeover.IsOpen, "a real tap opened the model full screen");
            Assert.IsTrue(TileStories.Services.ScreenUIHit.IsOverAnything(CardTestInput.ScreenPointOf(takeover.Page)), "a tap on the full-screen view is on the UI: never 'empty space'");
            Assert.AreEqual("lamp", SelectionEventBus.CurrentPoiId, "the selection stays while the full-screen view is open");
            Assert.AreEqual("The stone arch", takeover.TitleText, "the head's title: the model's authored one");
            var full = teaser.FullScreenView;
            Assert.IsNotNull(full);
            Assert.IsTrue(full.ShowsModel);
            yield return Capture("Model3D_Takeover_FullScreen");

            float before = full.State.Yaw;
            yield return CardTestInput.DragFrom(full.Frame.panel, full.Frame.worldBound.center, new Vector2(150f, 0f));
            yield return null;
            Assert.AreNotEqual(before, full.State.Yaw, "a real one-finger drag rotates it full screen");

            yield return CardTestInput.Tap(takeover.Back.panel, takeover.Back.worldBound.center);
            yield return CardTestInput.Settle(0.15f);
            Assert.IsFalse(takeover.IsOpen, "Back closed it");
            Assert.IsNull(teaser.FullScreenView, "and released the second slot");
            Assert.AreEqual(SheetStopRule.Stop.Full, Sheet.Stop, "the card kept the stop it had");
            Assert.AreEqual(scrollOffset, scroll.scrollOffset.y, 1f, "and the scroll it had");
            Assert.IsTrue(teaser.ShowsModel, "the card's own teaser picture is untouched");

            SelectionEventBus.Clear();
            yield return CardTestInput.Settle();
        }

        [Category("CardSmoke")]
        [UnityTest]
        public IEnumerator LampReligious_HeaderShowsTheModel_AtHalfAndFull_OnlyTheTitleAtPeek_ARealDragRotatesIt()
        {
            SelectionEventBus.Select("lamp_religious");
            yield return CardTestInput.Settle();
            var header = (HeaderBlockView)Sheet.Stack.BoundViews[0];
            Assert.IsTrue(header.HasHero, "the real config's model_turntable header has a hero");
            var model = header.ModelView;
            Assert.AreEqual(SheetStopRule.Stop.Peek, Sheet.Stop);
            if (Card.PeekIsTheMini) Assert.AreEqual(DisplayStyle.None, Sheet.Root.resolvedStyle.display, "at Peek the Mini holds the stop: no card drawn");
            else Assert.IsTrue(header.PeekPart.worldBound.height > 0f, "the title part is what the peek stop shows");

            Sheet.SetStop(SheetStopRule.Stop.Half);
            yield return CardTestInput.Settle(0.4f);
            Assert.IsTrue(model.ShowsModel, "the real CardPreviewStage rendered the header's model");
            var hero = header.HeroPart.worldBound;
            Assert.GreaterOrEqual(model.Frame.worldBound.width, hero.width - 2f, "the model's stage fills the hero's whole width, not a corner of it");
            Assert.GreaterOrEqual(model.Frame.worldBound.height, hero.height - 2f, "and its whole height");
            Assert.AreEqual(model.Frame.worldBound.width / model.Frame.worldBound.height, (float)model.Texture.width / model.Texture.height, 0.05f,
                "the RenderTexture has the hero stage's aspect");
            Assert.IsFalse(model.Hint.resolvedStyle.display == DisplayStyle.Flex, "the hero shows no caption line");
            yield return Capture("Religious_Header_Model_Half");

            float before = model.State.Yaw;
            var reach = CardTestInput.ReachableStack(Sheet);
            var frame = model.Frame.worldBound;
            float top = Mathf.Max(frame.yMin, reach.yMin), bottom = Mathf.Min(frame.yMax, reach.yMax);
            Assert.Greater(bottom - top, 40f, "precondition: a finger's room of the stage is reachable at Half: " + frame + " in " + reach);
            yield return CardTestInput.DragFrom(model.Frame.panel, new Vector2(frame.center.x, (top + bottom) / 2f), new Vector2(120f, 0f));
            yield return null;
            Assert.AreNotEqual(before, model.State.Yaw, "a real one-finger drag rotates the header's model");

            Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.Settle(0.4f);
            Assert.IsTrue(model.ShowsModel);
            PreviewPixels.AssertDrawnInsideWithMargin(model.Texture, "the header's model after a real drag, at full");
            yield return Capture("Religious_Header_Model_Full");

            SelectionEventBus.Clear();
            yield return CardTestInput.Settle();
        }

        [UnityTest]
        public IEnumerator LampReligious_HeaderModelAutoSpin_TicksOnlyWhileTheCardIsAbovePeek()
        {
            SelectionEventBus.Select("lamp_religious");
            yield return CardTestInput.Settle();
            var model = ((HeaderBlockView)Sheet.Stack.BoundViews[0]).ModelView;
            Assert.AreEqual(SheetStopRule.Stop.Peek, Sheet.Stop, "precondition: the card opened at peek");
            for (int i = 0; i < 120 && !model.ShowsModel; i++) yield return null;
            Assert.IsTrue(model.ShowsModel, "precondition: the real stage rendered the header's model (nothing else can stop the clock)");

            float atPeek = model.State.IdleSeconds;
            yield return CardTestInput.Settle(0.5f);
            Assert.AreEqual(atPeek, model.State.IdleSeconds, 0f, "at peek the hidden header model asked for nothing: its idle clock did not move");

            Sheet.SetStop(SheetStopRule.Stop.Half);
            for (int i = 0; i < 120 && model.State.IdleSeconds <= atPeek; i++) yield return null;
            float atHalf = model.State.IdleSeconds;
            Assert.Greater(atHalf, atPeek, "at half the same model ticks: its idle clock moved (" + atPeek + " -> " + atHalf + ")");

            Sheet.SetStop(SheetStopRule.Stop.Peek);
            yield return CardTestInput.Settle(0.1f);
            float backAtPeek = model.State.IdleSeconds;
            yield return CardTestInput.Settle(0.5f);
            Assert.AreEqual(backAtPeek, model.State.IdleSeconds, 0f, "lowered back to peek it stops again");

            SelectionEventBus.Clear();
            yield return CardTestInput.Settle();
        }

        [UnityTearDown]
        public IEnumerator RestoreVisitorMotion()
        {
            VisitorMotion.Restore();
            yield return null;
        }

        [UnityTest]
        public IEnumerator LampReligious_HeaderTurntable_StandsStillUnderReduceMotion_AndTurnsWithout([Values(true, false)] bool reduceMotion)
        {
            if (reduceMotion) VisitorMotion.Reduced();
            else VisitorMotion.Full();
            yield return CardTestInput.Settle(0.3f);
            SelectionEventBus.Select("lamp_religious");
            yield return CardTestInput.Settle();
            Sheet.SetStop(SheetStopRule.Stop.Half);
            yield return CardTestInput.Settle(0.4f);
            var model = ((HeaderBlockView)Sheet.Stack.BoundViews[0]).ModelView;
            for (int i = 0; i < 120 && !model.ShowsModel; i++) yield return null;
            Assert.IsTrue(model.ShowsModel, "precondition: the real stage rendered the header's model at Half");

            float yaw = model.State.Yaw, idle = model.State.IdleSeconds;
            float wait = TurntableRule.AutoSpinResumeAfter + 2f;
            float start = Time.unscaledTime;
            while (Time.unscaledTime - start < wait && Mathf.Approximately(yaw, model.State.Yaw)) yield return null;
            if (reduceMotion)
            {
                Assert.AreEqual(yaw, model.State.Yaw, 0f, "Reduce Motion: the header's turntable did not turn in " + wait + " s");
                Assert.AreEqual(idle, model.State.IdleSeconds, 0f, "and asked for no tick (its idle clock stands)");
            }
            else
                Assert.AreNotEqual(yaw, model.State.Yaw, "without Reduce Motion the same model turned within " + wait + " s (idle " + model.State.IdleSeconds + ")");

            SelectionEventBus.Clear();
            yield return CardTestInput.Settle();
        }

        [UnityTest]
        public IEnumerator TheLamp_InlineRoomScanAutoSpin_TicksOnlyWhileInViewAndAbovePeek()
        {
            SelectionEventBus.Select("lamp");
            yield return CardTestInput.Settle();
            Sheet.SetStop(SheetStopRule.Stop.Half);
            yield return CardTestInput.Settle();
            var roomScan = Models[1];
            Assert.AreEqual(CardOptions.DisplayInline, roomScan.Display, "precondition: block_59 is the inline room scan");
            Sheet.Stack.Scroll.ScrollTo(Sheet.Stack.SlotOf(roomScan));
            yield return CardTestInput.Settle(0.2f);
            for (int i = 0; i < 120 && !roomScan.ShowsModel; i++) yield return null;
            Assert.IsTrue(roomScan.ShowsModel, "precondition: the real stage rendered the room scan");
            var viewport = Sheet.Stack.Scroll.contentViewport.worldBound;
            Assert.IsTrue(roomScan.Frame.worldBound.Overlaps(viewport), "precondition: the block is in view at half: " + roomScan.Frame.worldBound + " in " + viewport);

            float start = roomScan.State.IdleSeconds;
            for (int i = 0; i < 120 && roomScan.State.IdleSeconds <= start; i++) yield return null;
            Assert.Greater(roomScan.State.IdleSeconds, start, "in view at half the room scan ticks (Auto Spin)");

            Sheet.SetStop(SheetStopRule.Stop.Peek);
            yield return CardTestInput.Settle(0.3f);
            float atPeek = roomScan.State.IdleSeconds;
            yield return CardTestInput.Settle(0.5f);
            Assert.AreEqual(atPeek, roomScan.State.IdleSeconds, 0f,
                "at peek the block asks for nothing (its stage " + roomScan.Frame.worldBound + ", the card " + Sheet.Root.worldBound + ")");

            Sheet.SetStop(SheetStopRule.Stop.Half);
            yield return CardTestInput.Settle(0.3f);
            Sheet.Stack.Scroll.scrollOffset = Vector2.zero;
            yield return CardTestInput.Settle(0.3f);
            Assert.IsFalse(roomScan.Frame.worldBound.Overlaps(Sheet.Stack.Scroll.contentViewport.worldBound),
                "precondition: scrolled to the top, the room scan is out of the viewport");
            float scrolledAway = roomScan.State.IdleSeconds;
            yield return CardTestInput.Settle(0.5f);
            Assert.AreEqual(scrolledAway, roomScan.State.IdleSeconds, 0f, "scrolled out of view it asks for nothing");

            SelectionEventBus.Clear();
            yield return CardTestInput.Settle();
        }

        private IEnumerator OpenAndCloseOnceToBuildTheRig()
        {
            yield return OpenFull("lamp");
            foreach (var model in Models)
            {
                Sheet.Stack.Scroll.ScrollTo(Sheet.Stack.SlotOf(model));
                yield return CardTestInput.Settle(0.15f);
            }
            SelectionEventBus.Clear();
            yield return CardTestInput.Settle();
        }

        [Category("Core")]
        [UnityTest]
        public IEnumerator ClosingTheCard_ReleasesBothModelSlots_NoLeftoverGameObjects()
        {
            yield return OpenAndCloseOnceToBuildTheRig();
            int baseline = Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None).Length;

            yield return OpenFull("lamp");
            Assert.AreEqual(2, Models.Count);
            foreach (var model in Models)
            {
                Sheet.Stack.Scroll.ScrollTo(Sheet.Stack.SlotOf(model));
                yield return CardTestInput.Settle(0.2f);
                Assert.IsTrue(model.ShowsModel);
            }

            SelectionEventBus.Clear();
            yield return CardTestInput.Settle();
            yield return null;

            int after = Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None).Length;
            Assert.AreEqual(baseline, after, "closing the card released both preview slots: no leftover GameObjects");
        }

        [UnityTest]
        public IEnumerator OpeningAndClosingTheLampThreeTimes_NeverLeaksAModelHandle()
        {
            yield return OpenAndCloseOnceToBuildTheRig();
            int baseline = Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None).Length;
            for (int i = 0; i < 3; i++)
            {
                yield return OpenFull("lamp");
                foreach (var model in Models)
                {
                    Sheet.Stack.Scroll.ScrollTo(Sheet.Stack.SlotOf(model));
                    yield return CardTestInput.Settle(0.15f);
                }
                SelectionEventBus.Clear();
                yield return CardTestInput.Settle();
            }
            yield return null;
            int after = Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None).Length;
            Assert.AreEqual(baseline, after, "three open/close cycles left nothing behind");
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_GestureMid([Values("before", "after")] string run)
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                PickLook("premium", "light");
                SelectionEventBus.Select("lamp_religious");
                yield return CardTestInput.UntilSettled(Sheet);
                Sheet.SetStop(SheetStopRule.Stop.Half);
                yield return CardTestInput.Settle(0.4f);
                var model = ((HeaderBlockView)Sheet.Stack.BoundViews[0]).ModelView;
                for (int i = 0; i < 120 && !model.ShowsModel; i++) yield return null;
                var panel = model.Frame.panel;
                var at = model.Frame.worldBound.center;
                CardTestInput.TouchDown(panel, at);
                yield return null;
                for (int i = 1; i <= 8; i++) { CardTestInput.TouchMove(panel, at + new Vector2(-12f * i, 0f)); yield return null; }
                yield return RoundPrint("U-KIT-GESTURE", "model3d_" + run);
                CardTestInput.TouchUp(panel, at + new Vector2(-96f, 0f));
                yield return null;
                SelectionEventBus.Clear();
                yield return CardTestInput.Settle(0.4f);
            }
        }
    }
}
