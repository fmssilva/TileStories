// Open Block buttons and system Back (Escape), with real input.
// Back closes the full view, steps the sheet down, closes at Peek; nothing when Back Button = none.
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Data;
using TileStories.Wall;
using TileStories.Services;

namespace TileStories.Tests
{
    public partial class PoiCardNavSceneTests
    {
        private BackgroundSafeInput _backgroundInput;
        private Keyboard _keyboard;

        [UnityTearDown]
        public IEnumerator RemoveTheTestKeyboard()
        {
            if (_keyboard != null) InputSystem.RemoveDevice(_keyboard);
            _keyboard = null;
            _backgroundInput?.Dispose();
            _backgroundInput = null;
            yield break;
        }

        private IEnumerator PressEscape()
        {
            if (_keyboard == null)
            {
                _backgroundInput = new BackgroundSafeInput();
                _keyboard = BackgroundSafeInput.AddEnabled<Keyboard>();
            }
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState(Key.Escape));
            yield return null;
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState());
            yield return null;
        }

        [UnityTest]
        public IEnumerator Escape_WhileTheSearchFieldHoldsTheWords_LeavesTheSearchAsItWas()
        {
            var field = Host.Root.Q<TextField>("search-field");
            Assert.IsNotNull(Object.FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>(),
                "precondition: the wall scene has the EventSystem its UI takes input from");
            var cancels = new List<VisualElement>();
            Host.Root.RegisterCallback<NavigationCancelEvent>(e => cancels.Add(e.target as VisualElement), TrickleDown.TrickleDown);
            field.Focus();
            string typed = PlaceText.Editor(ConfigCopy().pois.Single(p => p.id == "lamp").name);
            field.value = typed;
            yield return Wait(0.4f);
            Assert.AreEqual(typed, Host.Query, "precondition: the search ran on the typed words");
            var focused = field.panel.focusController.focusedElement;
            Assert.IsNotNull(focused, "precondition: the field holds the focus");
            var results = ListIds();
            Assert.IsNotEmpty(results, "precondition: the search found something");

            yield return PressEscape();
            yield return Wait(0.4f);

            Assert.AreEqual(1, cancels.Count, "precondition: the real Escape reached the search's panel, as one Cancel");
            Assert.IsTrue(cancels[0] == field || field.Contains(cancels[0]), "precondition: ... sent to the focused field (its inner text element)");
            Assert.AreEqual(typed, field.value, "Escape leaves the typed words");
            Assert.AreEqual(typed, Host.Query, "and the search");
            CollectionAssert.AreEquivalent(results, ListIds(), "and its results");
            Assert.AreSame(focused, field.panel.focusController.focusedElement, "and the focus");
        }

        private (string Block, List<string> Targets) LampsOpenBlockButtons()
        {
            var lamp = ConfigCopy().pois.Single(p => p.id == Lamp);
            foreach (var block in lamp.card.blocks)
            {
                if (block.kind != BuiltInBlocks.ActionsKind || block.variant != BuiltInBlocks.ActionsPillRow) continue;
                var read = new BlockFieldReader(block, new WordAt("en", "expert"));
                var targets = read.Items(BuiltInBlocks.ActionsItemsField)
                    .Where(r => read.ItemValue(r, BuiltInBlocks.ActionsActionField) == BuiltInBlocks.ActionOpenBlock)
                    .Select(r => read.ItemValue(r, BuiltInBlocks.ActionsTargetField)).ToList();
                if (targets.Count > 0) return (block.key, targets);
            }
            Assert.Fail("precondition: The Lamp has a pill-row Actions block with Open Block rows");
            return default;
        }

        private ActionsBlockView.Action OpenBlockButton(string actionsBlock, string target)
        {
            var slot = Slot(actionsBlock);
            Assert.IsNotNull(slot, "precondition: " + actionsBlock + " is on the card");
            var view = Sheet.Stack.BoundViews.OfType<ActionsBlockView>().Single(v => Sheet.Stack.SlotOf(v) == slot);
            return view.Actions.Single(a => a.Kind == BuiltInBlocks.ActionOpenBlock && a.Target == target);
        }

        [UnityTest]
        public IEnumerator ARealTapOnAnOpenBlockButton_RaisesTheCard_AndLandsItsBlockAtTheTopOfTheViewport_ThroughTheNavController()
        {
            var (actions, targets) = LampsOpenBlockButtons();
            Assert.AreEqual(2, targets.Count, "precondition: two Open Block rows, to two DIFFERENT blocks");
            Assert.AreNotEqual(targets[0], targets[1]);
            yield return Open(Lamp, SheetStopRule.Stop.Full);
            Assert.Less(Sheet.Stack.LandingTop(Slot(targets[0])), Range - OnePixel, "precondition: " + targets[0] + " can land at the top without the clamp");
            var view = Sheet.Stack.BoundViews.OfType<ActionsBlockView>().Single(v => Sheet.Stack.SlotOf(v) == Slot(actions));
            CollectionAssert.AreEqual(new[] { BuiltInBlocks.ActionShowOnWall, BuiltInBlocks.ActionOpenBlock, BuiltInBlocks.ActionOpenBlock },
                view.Actions.Select(a => a.Kind), "every row drawn: both targets are blocks the card scrolls to");
            Assert.AreEqual(Sheet.Stack.HeadingOf(Sheet.Stack.BoundViews.Single(v => Sheet.Stack.SlotOf(v) == Slot(targets[0]))).Words,
                OpenBlockButton(actions, targets[0]).Label.text, "a button with no words of its own says its block's heading");

            Scroll.ScrollTo(view.Root);
            yield return CardTestInput.Settle(0.3f);
            yield return Capture("Card_OpenBlock_PillRow_Lamp_390");

            Sheet.SetStop(SheetStopRule.Stop.Half);
            yield return CardTestInput.Settle();
            yield return CardTestInput.TapInReach(Sheet, OpenBlockButton(actions, targets[0]).Button);
            Assert.AreEqual(SheetStopRule.Stop.Full, Sheet.Stop, "Jump Opens Card To = Full: the tap raised the card");
            yield return Landed();
            Assert.AreEqual(0f, TopInViewport(targets[0]), OnePixel, targets[0] + "'s slot top meets the viewport's top (offset " + Scroll.scrollOffset.y + ")");
            var jump = NavJumps.Last();
            Assert.AreEqual(targets[0], jump.BlockKey, "nav_jump: the block landed on");
            Assert.AreEqual(BuiltInBlocks.ActionsKind, jump.Variant, "nav_jump: the asking block's kind");

            yield return CardTestInput.TapInReach(Sheet, OpenBlockButton(actions, targets[1]).Button);
            yield return Landed();
            Assert.AreEqual(Mathf.Min(Sheet.Stack.LandingTop(Slot(targets[1])), Range), Scroll.scrollOffset.y, OnePixel, targets[1] + ": landed, clamped to the range");
            Assert.AreEqual(targets[1], NavJumps.Last().BlockKey);
            Assert.AreEqual(2, NavJumps.Count, "one nav_jump per tap");
        }

        [UnityTest]
        public IEnumerator AnOpenBlockButton_WhoseTargetIsGone_IsNotDrawn_AfterALiveEdit()
        {
            var (actions, targets) = LampsOpenBlockButtons();
            yield return Push(c =>
            {
                var lamp = c.pois.Single(p => p.id == Lamp);
                lamp.card.blocks.RemoveAll(b => b.key == targets[0]);
            });
            yield return Open(Lamp, SheetStopRule.Stop.Full);
            var view = Sheet.Stack.BoundViews.OfType<ActionsBlockView>().Single(v => Sheet.Stack.SlotOf(v) == Slot(actions));
            CollectionAssert.AreEqual(new[] { "", targets[1] }, view.Actions.Select(a => a.Target),
                "the button to the deleted block is gone; Show On The Wall and the other Open Block stay");
        }

        [UnityTest]
        public IEnumerator RealEscapePresses_CloseTheFullView_ThenStepFullHalfPeek_ThenCloseTheCardLikeTheX()
        {
            yield return Open(Lamp, SheetStopRule.Stop.Full);
            IBlockHost host = Sheet;
            host.OpenTakeover("Back test", 1, 0, (takeover, container, media, page) => container.Add(new Label("page")));
            yield return null;
            Assert.IsTrue(Sheet.Takeover.IsOpen, "precondition: the full view is open over the full card");

            yield return PressEscape();
            Assert.IsFalse(Sheet.Takeover.IsOpen, "press 1: the full view closes");
            Assert.AreEqual(SheetStopRule.Stop.Full, Sheet.Stop, "press 1: and only that");
            yield return CardTestInput.Settle();

            yield return PressEscape();
            Assert.AreEqual(SheetStopRule.Stop.Half, Sheet.Stop, "press 2: Full -> Half");
            yield return CardTestInput.Settle();
            yield return PressEscape();
            Assert.AreEqual(SheetStopRule.Stop.Peek, Sheet.Stop, "press 3: Half -> Peek");
            Assert.AreEqual(Lamp, SelectionEventBus.CurrentPoiId, "still selected at peek");
            yield return CardTestInput.Settle();

            yield return PressEscape();
            Assert.IsFalse(Sheet.IsOpen, "press 4: at Peek the card closes");
            Assert.IsNull(SelectionEventBus.CurrentPoiId, "through the selection bus, like the X: the marker is no longer selected");
            Assert.IsNull(Card.ShownPoiId);

            yield return PressEscape();
            Assert.IsFalse(Sheet.IsOpen, "press 5: no card, nothing happens (Back is the app's)");
        }

        [UnityTest]
        public IEnumerator BackButtonNone_RealEscapeGoesBackAlongThePath_AndSwitchingItBackLiveStepsDownAgain()
        {
            yield return Push(c => c.card_settings.navigation.back_button = CardOptions.BackButtonNone);
            yield return Open(Lamp, SheetStopRule.Stop.Full);
            Assert.AreEqual(CardPath.AddressOf(Lamp), ScreenRouter.Current.Here, "precondition: the card's line is the path's page shown");

            yield return PressEscape();
            yield return CardTestInput.Settle();
            Assert.IsFalse(Sheet.IsOpen, "none: no step down, the path's Back closes the card");
            Assert.AreEqual("", ScreenRouter.Current.Here, "its line left the path");
            Assert.IsNull(SelectionEventBus.CurrentPoiId, "like the X");

            yield return Push(c => c.card_settings.navigation.back_button = CardOptions.BackButtonStepDown);
            yield return Open(Lamp, SheetStopRule.Stop.Full);
            yield return PressEscape();
            Assert.AreEqual(SheetStopRule.Stop.Half, Sheet.Stop, "step_down again: Full -> Half");
        }

        [UnityTest]
        public IEnumerator TheRoutersBack_WalksTheCardsInnerSteps_ThroughItsPathPage_ThenItsLine()
        {
            var router = ScreenRouter.Current;
            Assert.IsNotNull(router, "precondition: the app's router");
            yield return Open(Lamp, SheetStopRule.Stop.Full);
            string card = CardPath.AddressOf(Lamp);
            Assert.AreEqual(card, router.Here, "precondition: the card's line is Here");

            Sheet.Overlay.Open("back-test", new VisualElement(), null);
            Assert.IsTrue(Sheet.Overlay.IsOpen, "precondition: a menu over the card");
            Assert.AreEqual("inner", router.Back(), "‹ 1: an inner step");
            Assert.IsFalse(Sheet.Overlay.IsOpen, "the menu closed");
            Assert.AreEqual(SheetStopRule.Stop.Full, Sheet.Stop, "and only that");
            Assert.AreEqual(card, router.Here);

            string block = Nav.Model.Sections[0].Targets[0];
            Sheet.OpenFullView(block);
            yield return CardTestInput.Settle(0.4f);
            Assert.IsTrue(Sheet.Takeover.IsOpen, "precondition: the block's full view");
            Assert.AreNotEqual(card, router.Here, "precondition: its own line on the path (" + router.Here + ")");
            router.Back();
            yield return CardTestInput.Settle(0.4f);
            Assert.IsFalse(Sheet.Takeover.IsOpen, "‹ 2: the full view closed");
            Assert.AreEqual(card, router.Here, "the card's line again");
            Assert.AreEqual(SheetStopRule.Stop.Full, Sheet.Stop, "the card where it was");

            Assert.AreEqual("inner", router.Back());
            Assert.AreEqual(SheetStopRule.Stop.Half, Sheet.Stop, "‹ 3: Full -> Half");
            yield return CardTestInput.Settle();
            Assert.AreEqual("inner", router.Back());
            Assert.AreEqual(SheetStopRule.Stop.Peek, Sheet.Stop, "‹ 4: Half -> Peek");
            Assert.AreEqual(card, router.Here, "still the card's line");
            yield return CardTestInput.Settle();
            router.Back();
            yield return CardTestInput.Settle();
            Assert.IsFalse(Sheet.IsOpen, "‹ 5: at Peek the card closes like the X");
            Assert.IsNull(SelectionEventBus.CurrentPoiId);
            Assert.AreEqual("", router.Here, "the path is empty");
        }
    }
}
