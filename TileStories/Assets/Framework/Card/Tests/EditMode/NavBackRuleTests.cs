using NUnit.Framework;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // NavBackRule (_3.2 step 4, section 4.5): each system Back press undoes the innermost thing -- the full view closes first, whatever
    // the stop; else the sheet goes one stop down, Full -> Half -> Peek; at Peek the card closes. Back Button = none, or no card open,
    // leaves Back to the app; an unknown value reads as the default.
    [Category("Card")]
    public class NavBackRuleTests
    {
        private static readonly CardNavigationSettings StepDown = new() { back_button = CardOptions.BackButtonStepDown };
        private static readonly CardNavigationSettings None = new() { back_button = CardOptions.BackButtonNone };

        [Test]
        public void StepDown_WithNoFullView_LowersOneStopPerPress_AndClosesAtPeek()
        {
            Assert.AreEqual(NavBackRule.Step.LowerToHalf, NavBackRule.Next(StepDown, false, false, false, SheetStopRule.Stop.Full));
            Assert.AreEqual(NavBackRule.Step.LowerToPeek, NavBackRule.Next(StepDown, false, false, false, SheetStopRule.Stop.Half));
            Assert.AreEqual(NavBackRule.Step.CloseCard, NavBackRule.Next(StepDown, false, false, false, SheetStopRule.Stop.Peek), "at Peek Back closes, like the X");
        }

        [Test]
        public void AnOpenFullView_ClosesFirst_AtEveryStop()
        {
            foreach (var stop in new[] { SheetStopRule.Stop.Peek, SheetStopRule.Stop.Half, SheetStopRule.Stop.Full })
                Assert.AreEqual(NavBackRule.Step.CloseFullView, NavBackRule.Next(StepDown, true, false, false, stop), stop + ": the innermost thing is the full view");
        }

        [Test]
        public void TheWholeOrder_FromAFullViewOverAFullCard_TakesFourPresses()
        {
            // - the walk the Phase B test makes with real Escape presses: full view open over Full -> ... -> closed
            bool fullView = true;
            var stop = SheetStopRule.Stop.Full;
            var walked = new System.Collections.Generic.List<NavBackRule.Step>();
            for (int press = 0; press < 6 && stop != SheetStopRule.Stop.Dismissed; press++)
            {
                var step = NavBackRule.Next(StepDown, fullView, false, false, stop);
                walked.Add(step);
                if (step == NavBackRule.Step.CloseFullView) fullView = false;
                else if (step == NavBackRule.Step.LowerToHalf) stop = SheetStopRule.Stop.Half;
                else if (step == NavBackRule.Step.LowerToPeek) stop = SheetStopRule.Stop.Peek;
                else if (step == NavBackRule.Step.CloseCard) stop = SheetStopRule.Stop.Dismissed;
            }
            CollectionAssert.AreEqual(new[] { NavBackRule.Step.CloseFullView, NavBackRule.Step.LowerToHalf, NavBackRule.Step.LowerToPeek, NavBackRule.Step.CloseCard }, walked);
            Assert.AreEqual(NavBackRule.Step.LeaveToApp, NavBackRule.Next(StepDown, false, false, false, stop), "a fifth press: no card left, Back is the app's");
        }

        // Step 8: an open menu or list over the card (CardMenuOverlay) closes after the full view and BEFORE the sheet moves, at every stop
        [Test]
        public void AnOpenOverlay_ClosesBeforeTheSheetMoves_AtEveryStop_AndAFullViewStillGoesFirst()
        {
            foreach (var stop in new[] { SheetStopRule.Stop.Peek, SheetStopRule.Stop.Half, SheetStopRule.Stop.Full })
            {
                Assert.AreEqual(NavBackRule.Step.CloseOverlay, NavBackRule.Next(StepDown, false, true, false, stop), stop + ": the overlay, not the sheet");
                Assert.AreEqual(NavBackRule.Step.CloseFullView, NavBackRule.Next(StepDown, true, true, false, stop),
                    stop + ": a full view open over an overlay is the innermost thing");
                Assert.AreEqual(NavBackRule.Step.LeaveToApp, NavBackRule.Next(None, false, true, false, stop), stop + ": Back Button = none leaves it to the app");
            }
            Assert.AreEqual(NavBackRule.Step.LeaveToApp, NavBackRule.Next(StepDown, false, true, false, SheetStopRule.Stop.Dismissed), "no card: the app's");
        }

        // The acceptance walk of step 8: an overlay over a Full card -- the first Back closes the overlay and the card stays at Full; the
        // second lowers the sheet; then Peek, then closed. With a full view open over the overlay too, one press more, the full view first
        [Test]
        public void TheWholeOrder_FromAFullViewOverAnOverlayOverAFullCard_TakesFivePresses()
        {
            bool fullView = true, overlay = true;
            var stop = SheetStopRule.Stop.Full;
            var walked = new System.Collections.Generic.List<NavBackRule.Step>();
            for (int press = 0; press < 8 && stop != SheetStopRule.Stop.Dismissed; press++)
            {
                var step = NavBackRule.Next(StepDown, fullView, overlay, false, stop);
                walked.Add(step);
                if (step == NavBackRule.Step.CloseFullView) fullView = false;
                else if (step == NavBackRule.Step.CloseOverlay) overlay = false;
                else if (step == NavBackRule.Step.LowerToHalf) stop = SheetStopRule.Stop.Half;
                else if (step == NavBackRule.Step.LowerToPeek) stop = SheetStopRule.Stop.Peek;
                else if (step == NavBackRule.Step.CloseCard) stop = SheetStopRule.Stop.Dismissed;
            }
            CollectionAssert.AreEqual(new[]
            {
                NavBackRule.Step.CloseFullView, NavBackRule.Step.CloseOverlay, NavBackRule.Step.LowerToHalf, NavBackRule.Step.LowerToPeek,
                NavBackRule.Step.CloseCard,
            }, walked);
        }

        // Step 13: an open compact row closes after the overlay and before the sheet moves -- at Half and Full; at Peek the stack shows
        // nothing, so the press closes the card as before. The walk from a full view over an overlay over a Full card with two rows open
        [Test]
        public void AnOpenRow_ClosesAfterTheOverlayAndBeforeTheSheetMoves_TheLastOpenedFirst()
        {
            foreach (var stop in new[] { SheetStopRule.Stop.Half, SheetStopRule.Stop.Full })
            {
                Assert.AreEqual(NavBackRule.Step.CollapseRow, NavBackRule.Next(StepDown, false, false, true, stop), stop + ": the row, not the sheet");
                Assert.AreEqual(NavBackRule.Step.CloseOverlay, NavBackRule.Next(StepDown, false, true, true, stop), stop + ": the overlay is over the row");
                Assert.AreEqual(NavBackRule.Step.CloseFullView, NavBackRule.Next(StepDown, true, true, true, stop), stop + ": the full view first");
                Assert.AreEqual(NavBackRule.Step.LeaveToApp, NavBackRule.Next(None, false, false, true, stop), stop + ": Back Button = none");
            }
            Assert.AreEqual(NavBackRule.Step.CloseCard, NavBackRule.Next(StepDown, false, false, true, SheetStopRule.Stop.Peek),
                "at Peek the open row is out of sight: the press closes the card");

            var open = new System.Collections.Generic.List<string> { "block_3", "block_7" };
            bool fullView = true, overlay = true;
            var stopNow = SheetStopRule.Stop.Full;
            var walked = new System.Collections.Generic.List<string>();
            for (int press = 0; press < 10 && stopNow != SheetStopRule.Stop.Dismissed; press++)
            {
                var step = NavBackRule.Next(StepDown, fullView, overlay, open.Count > 0, stopNow);
                walked.Add(step == NavBackRule.Step.CollapseRow ? "row " + AccordionRule.ClosedByBack(open) : step.ToString());
                if (step == NavBackRule.Step.CloseFullView) fullView = false;
                else if (step == NavBackRule.Step.CloseOverlay) overlay = false;
                else if (step == NavBackRule.Step.CollapseRow) open.Remove(AccordionRule.ClosedByBack(open));
                else if (step == NavBackRule.Step.LowerToHalf) stopNow = SheetStopRule.Stop.Half;
                else if (step == NavBackRule.Step.LowerToPeek) stopNow = SheetStopRule.Stop.Peek;
                else if (step == NavBackRule.Step.CloseCard) stopNow = SheetStopRule.Stop.Dismissed;
            }
            CollectionAssert.AreEqual(new[] { "CloseFullView", "CloseOverlay", "row block_7", "row block_3", "LowerToHalf", "LowerToPeek", "CloseCard" },
                walked, "seven presses: full view, overlay, the row opened last, the other row, Half, Peek, closed");
        }

        [Test]
        public void BackButtonNone_LeavesEveryPressToTheApp()
        {
            foreach (var stop in new[] { SheetStopRule.Stop.Peek, SheetStopRule.Stop.Half, SheetStopRule.Stop.Full })
            {
                Assert.AreEqual(NavBackRule.Step.LeaveToApp, NavBackRule.Next(None, false, false, false, stop), stop.ToString());
                Assert.AreEqual(NavBackRule.Step.LeaveToApp, NavBackRule.Next(None, true, false, false, stop), stop + " with the full view open");
            }
            Assert.IsFalse(NavBackRule.StepsDown(None));
        }

        [Test]
        public void TheDefault_AnUnknownValue_AndNoSettings_StepDown_AndAClosedCardNeverTakesBack()
        {
            Assert.AreEqual(CardOptions.BackButtonStepDown, new CardNavigationSettings().back_button, "the default");
            Assert.IsTrue(NavBackRule.StepsDown(new CardNavigationSettings { back_button = "typo" }), "an unknown value reads as the default");
            Assert.IsTrue(NavBackRule.StepsDown(null), "no settings (a caller with none): the default");
            Assert.AreEqual(NavBackRule.Step.LowerToHalf, NavBackRule.Next(null, false, false, false, SheetStopRule.Stop.Full));
            Assert.AreEqual(NavBackRule.Step.LeaveToApp, NavBackRule.Next(StepDown, false, false, false, SheetStopRule.Stop.Dismissed), "no card: Back is the app's");
            Assert.AreEqual(NavBackRule.Step.LeaveToApp, NavBackRule.Next(StepDown, true, false, false, SheetStopRule.Stop.Dismissed));
            CollectionAssert.AreEqual(new[] { CardOptions.BackButtonStepDown, CardOptions.BackButtonNone }, CardOptions.BackButtons);
            Assert.AreEqual(CardOptions.BackButtons.Length, CardOptions.BackButtonLabels.Length, "one label per option");
        }
    }
}
