// TsSheet's stops form: stops from options, release, dismiss, Back.
// Its swipe zone and glide time are KitMotionTapTests'.
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("Services")]
    public class TsSheetStopsTests
    {
        private const float Available = 800f, Peek = 120f;
        private float _now;

        private TsSheet Sheet(SheetStopRule.Stop at = SheetStopRule.Stop.Half)
        {
            var sheet = new TsSheet(TsSheet.Form.Stops) { PeekFrom = () => Peek, HalfRatio = 0.45f, TopGap = () => 48f };
            sheet.Motion.Available = () => Available;
            Assert.IsTrue(sheet.Restop(), "precondition: the room is known");
            sheet.Rest(at);
            _now = 0f;
            sheet.Motion.Drag.Clock = () => _now;
            return sheet;
        }

        private void Drag(TsSheet sheet, float dy, int steps, float seconds)
        {
            sheet.Motion.Drag.Begin(500f);
            for (int i = 1; i <= steps; i++)
            {
                _now += seconds;
                sheet.Motion.Drag.To(500f + dy * i / steps);
            }
            sheet.Motion.Drag.End();
        }

        [Test]
        public void Back_InnerThingsFirst_ThenTheStopsDown_ThenAsksToClose_AtTheRootOnly()
        {
            var sheet = Sheet(SheetStopRule.Stop.Full);
            int inner = 1, closes = 0;
            sheet.InnerBack = () => inner-- > 0;
            sheet.CloseRequested += () => closes++;
            var page = new PathPage("demo", new VisualElement());
            bool root = false;
            sheet.AnswerBack(page, () => root);

            Assert.IsTrue(page.BackLast(), "‹ 1: the client's inner thing");
            Assert.AreEqual(SheetStopRule.Stop.Full, sheet.StopAt, "and only that");
            Assert.IsTrue(page.BackLast());
            Assert.AreEqual(SheetStopRule.Stop.Half, sheet.StopAt, "‹ 2: Full -> Half");
            Assert.IsTrue(page.BackLast());
            Assert.AreEqual(SheetStopRule.Stop.Peek, sheet.StopAt, "‹ 3: Half -> Peek");
            Assert.IsFalse(page.BackLast(), "‹ 4 at Peek, not the root: the path's");
            Assert.AreEqual(0, closes);
            root = true;
            Assert.IsTrue(page.BackLast(), "at the root it asks to close");
            Assert.AreEqual(1, closes);

            var linked = Sheet(SheetStopRule.Stop.Full);
            int menu = 1;
            linked.InnerBack = () => menu-- > 0;
            var linkedPage = new PathPage("demo", new VisualElement());
            linked.AnswerBack(linkedPage, () => false, () => false);
            Assert.IsTrue(linkedPage.BackLast(), "no stops (a linked line): its inner thing still closes first");
            Assert.IsFalse(linkedPage.BackLast(), "then the path's, never a stop down");
            Assert.AreEqual(SheetStopRule.Stop.Full, linked.StopAt);

            var none = Sheet(SheetStopRule.Stop.Full);
            none.BackSteps = false;
            Assert.IsFalse(none.Back(true), "BackSteps off: no step of its own");
            Assert.AreEqual(SheetStopRule.Stop.Full, none.StopAt);
            var one = Sheet(SheetStopRule.Stop.Full);
            one.OneStop = true;
            Assert.IsTrue(one.Back(true));
            Assert.AreEqual(SheetStopRule.Stop.Peek, one.StopAt, "one stop: Full -> Peek");
        }

        [Test]
        public void TheStops_ComeFromTheClientsPeek_HalfRatio_AndTopGap()
        {
            var sheet = Sheet();
            Assert.IsTrue(sheet.IsStops);
            Assert.IsFalse(sheet.IsDock);
            Assert.AreEqual(Peek, sheet.Motion.Stops.Peek, 0.01f, "Peek ends at the client's head foot");
            Assert.AreEqual(Available * 0.45f, sheet.Motion.Stops.Half, 0.01f, "Half at its ratio of the room");
            Assert.AreEqual(Available - 48f, sheet.Motion.Stops.Full, 0.01f, "Full leaves the gap");
            Assert.AreEqual(sheet.Motion.Stops.Half, sheet.Motion.TargetHeight, 0.01f, "it rests at Half");
            Assert.AreEqual(SheetStopRule.Stop.Half, sheet.StopAt);
        }

        [Test]
        public void OneStop_HalfIsFull_WithNoGap()
        {
            var sheet = Sheet();
            sheet.OneStop = true;
            sheet.Restop();
            sheet.Rest(SheetStopRule.Stop.Half);
            Assert.AreEqual(SheetStopRule.Stop.Full, sheet.StopAt, "held sideways Half is Full");
            Assert.AreEqual(Available, sheet.Motion.Stops.Full, 0.01f, "no gap above the one stop");
            Assert.AreEqual(sheet.Motion.Stops.Full, sheet.Motion.Stops.Half, 0.01f);
        }

        [Test]
        public void AFlickUp_SpringsToFull_ASlowDragRestsOnTheNearestStop()
        {
            var sheet = Sheet();
            Drag(sheet, -60f, 2, 0.01f);
            Assert.AreEqual(SheetStopRule.Stop.Full, sheet.StopAt, "a flick up from Half: Full");
            Assert.AreEqual(sheet.Motion.Stops.Full, sheet.Motion.TargetHeight, 0.01f);
            Drag(sheet, sheet.Motion.Stops.Full - sheet.Motion.Stops.Half - 20f, 20, 0.1f);
            Assert.AreEqual(SheetStopRule.Stop.Half, sheet.StopAt, "a slow drag rests on the nearest stop");
            Assert.AreEqual(sheet.Motion.Stops.Half, sheet.Motion.TargetHeight, 0.01f);
        }

        [Test]
        public void DraggedUnderPeek_AsksToClose_AndADismissRestsAtNothing()
        {
            var sheet = Sheet(SheetStopRule.Stop.Peek);
            int asked = 0;
            sheet.CloseRequested += () => asked++;
            Drag(sheet, Peek, 20, 0.1f);
            Assert.AreEqual(1, asked, "under Peek it asks its client to close");
            sheet.Rest(SheetStopRule.Stop.Dismissed);
            Assert.AreEqual(SheetStopRule.Stop.Dismissed, sheet.StopAt);
            Assert.AreEqual(0f, sheet.Motion.TargetHeight, 0.01f);
            Assert.IsFalse(sheet.Surface.ClassListContains(TsSheet.DraggingClass));
        }

        [Test]
        public void TheForm_HasNoHeadNoGrabberNoBody_ItsLayerTakesTheClientsSiblings_AndPaperOffClearsThePaper()
        {
            var sheet = Sheet();
            Assert.IsTrue(sheet.Surface.ClassListContains(TsSheet.StopsClass));
            Assert.IsNull(sheet.Top);
            Assert.IsNull(sheet.Surface.Q(className: TsSheet.Block + "__grab"));
            var beside = new VisualElement();
            sheet.Add(beside);
            Assert.AreSame(sheet, beside.hierarchy.parent, "the layer itself takes the client's other layers");
            Assert.IsTrue(sheet.Paper);
            sheet.Paper = false;
            Assert.IsTrue(sheet.Surface.ClassListContains(TsSheet.ClearClass));
        }

        [Test]
        public void ARestAndARelease_KeepStopAndStopChangedTrue()
        {
            var sheet = Sheet(SheetStopRule.Stop.Peek);
            var heard = new System.Collections.Generic.List<string>();
            sheet.StopChanged += heard.Add;
            sheet.Rest(SheetStopRule.Stop.Half);
            Assert.AreEqual("half", sheet.Stop);
            Drag(sheet, -60f, 2, 0.01f);
            Assert.AreEqual("full", sheet.Stop, "a release updates the stop");
            sheet.SetStop("peek");
            Assert.AreEqual(SheetStopRule.Stop.Peek, sheet.StopAt, "SetStop rests the stops form");
            CollectionAssert.AreEqual(new[] { "half", "full", "peek" }, heard, "one change per new stop");
        }
    }
}
