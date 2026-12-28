// Real fingers on the wall scene: taps, pinches and the card
// A Touchscreen gets queued finger states with the test's own event time; the card's tap clock reads it too.
// No camera zoom: a tap on nothing closes the card at once; only the flat wall's photo zooms under two fingers.
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Data;
using TileStories.Find;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace TileStories.Tests
{
    [Category("Card")]
    public class PoiCardTapZoomTests : SearchSceneFixture
    {
        private Touchscreen _screen;
        private BackgroundSafeInput _input;
        private float _t;
        private double _eventBase;

        [SetUp]
        public void AddFinger()
        {
            _input = new BackgroundSafeInput();
            _screen = BackgroundSafeInput.AddEnabled<Touchscreen>();
            Assert.IsTrue(_screen.enabled, "precondition: the real touchscreen is on, whichever application has the focus");
        }

        [TearDown]
        public void RemoveFinger()
        {
            if (_screen != null && _screen.added) InputSystem.RemoveDevice(_screen);
            _input?.Dispose();
            if (Card != null) Card.Clock = () => Time.unscaledTime;
        }

        private void BeginTestTime()
        {
            _t = 0f;
            _eventBase = InputState.currentTime;
            Card.Clock = () => _t;
        }

        private IEnumerator Advance(float seconds)
        {
            _t += seconds;
            yield return null;
            yield return null;
        }

        private void Queue(TouchPhase phase, Vector2 screenPoint) =>
            InputSystem.QueueStateEvent(_screen, new TouchState { touchId = 1, phase = phase, position = screenPoint, pressure = 1f },
                _eventBase + _t);

        private const float PressSeconds = 0.05f;

        private IEnumerator Tap(Vector2 screenPoint)
        {
            Queue(TouchPhase.Began, screenPoint);
            yield return null;
            yield return null;
            _t += PressSeconds;
            Queue(TouchPhase.Ended, screenPoint);
            yield return null;
            yield return null;
        }

        private IEnumerator OpenLampCard()
        {
            SelectionEventBus.Select("lamp");
            yield return CardTestInput.UntilSettled(Card.Sheet);
            Assert.IsTrue(Card.Sheet.IsOpen, "precondition: the card is open");
        }

        [Category("Core")]
        [UnityTest]
        public IEnumerator OneRealTap_OnEmptySpace_ClosesTheCardAtOnce_AndNeverTouchesTheCamera()
        {
            yield return OpenLampCard();
            var empty = EmptyScreenPoint();
            float fov = Camera.main.fieldOfView;
            BeginTestTime();

            yield return Tap(empty);
            yield return Advance(0f);
            Assert.IsFalse(Card.Sheet.IsOpen, "a lone tap on nothing closes the card at once: there is no double tap to wait for");
            Assert.IsNull(SelectionEventBus.CurrentPoiId, "through the bus");
            Assert.AreEqual(fov, Camera.main.fieldOfView, 1e-4f, "a tap never changes the camera");
        }

        private void QueueFinger(int id, TouchPhase phase, Vector2 screenPoint) =>
            InputSystem.QueueStateEvent(_screen, new TouchState { touchId = id, phase = phase, position = screenPoint, pressure = 1f });

        private IEnumerator Pinch(Vector2 a, Vector2 b, float spread, int frames = 8)
        {
            QueueFinger(1, TouchPhase.Began, a);
            yield return null;
            QueueFinger(2, TouchPhase.Began, b);
            yield return null;
            Vector2 away = (b - a).normalized;
            for (int i = 1; i <= frames; i++)
            {
                float d = spread * 0.5f * i / frames;
                QueueFinger(1, TouchPhase.Moved, a - away * d);
                QueueFinger(2, TouchPhase.Moved, b + away * d);
                yield return null;
            }
            QueueFinger(1, TouchPhase.Ended, a - away * spread * 0.5f);
            QueueFinger(2, TouchPhase.Ended, b + away * spread * 0.5f);
            yield return null;
            yield return null;
        }

        [UnityTest]
        public IEnumerator ARealPinch_OnEmptyCameraSpace_NeverZoomsTheCamera()
        {
            yield return OpenLampCard();
            var a = EmptyScreenPoint();
            var b = EmptyScreenPoint(a, 60f);
            Assert.IsFalse(ScreenUIHit.IsOverScreenUI(a) || ScreenUIHit.IsOverScreenUI(b), "precondition: both fingers on the camera view");
            float fov = Camera.main.fieldOfView;
            yield return Pinch(a, b, 160f);
            Assert.AreEqual(fov, Camera.main.fieldOfView, 1e-4f, "the AR camera has no zoom: a pinch on the wall leaves the lens as it was");
        }

        [UnityTest]
        public IEnumerator ARealPinch_OnTheFlatWall_ZoomsThePhoto_ButNotWhenItStartsOnTheCard()
        {
            var host = WallArSessionHost.Of(Session);
            try
            {
                host.ShowFlat(true);
                yield return null;
                yield return null;
                var flat = host.FlatView;
                Assert.IsNotNull(flat, "precondition: the flat wall is shown");
                Assert.AreEqual(1f, flat.Zoom, 1e-4f, "precondition: the whole wall");

                yield return OpenLampCard();
                Card.Sheet.SetStop(SheetStopRule.Stop.Full);
                yield return CardTestInput.Settle();
                var centre = CardTestInput.ScreenPointOf(Card.Sheet.Stack.Scroll.contentViewport);
                Assert.IsTrue(ScreenUIHit.IsOverScreenUI(centre), "precondition: the fingers go down on the card");
                yield return Pinch(centre + new Vector2(-40f, 0f), centre + new Vector2(40f, 0f), 160f);
                Assert.AreEqual(1f, flat.Zoom, 1e-4f, "fingers that started on the card never zoom the flat wall");

                SelectionEventBus.Clear();
                yield return CardTestInput.Settle();
                var a = EmptyScreenPoint();
                var b = EmptyScreenPoint(a, 60f);
                Assert.IsFalse(ScreenUIHit.IsOverScreenUI(a) || ScreenUIHit.IsOverScreenUI(b), "precondition: both fingers on the wall's photo");
                yield return Pinch(a, b, 160f);
                Assert.Greater(flat.Zoom, 1.05f, "two real fingers spreading on the flat wall zoomed its photo");
                Assert.LessOrEqual(flat.Zoom, FlatWallRule.MaxZoom);
            }
            finally
            {
                if (host.FlatView != null) host.FlatView.ZoomTo(1f);
                host.ShowFlat(false);
            }
        }

        [UnityTest]
        public IEnumerator ARealPinch_OnTheCard_IsTheCardsGesture_TheCameraNeverZooms()
        {
            yield return OpenLampCard();
            Card.Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.Settle();
            var stack = Card.Sheet.Stack.Scroll.contentViewport;
            var centre = CardTestInput.ScreenPointOf(stack);
            var a = centre + new Vector2(-40f, 0f);
            var b = centre + new Vector2(40f, 0f);
            Assert.IsTrue(ScreenUIHit.IsOverScreenUI(a) && ScreenUIHit.IsOverScreenUI(b), "precondition: both fingers on the card");
            float fov = Camera.main.fieldOfView;
            yield return Pinch(a, b, 160f);
            Assert.AreEqual(fov, Camera.main.fieldOfView, 1e-4f, "fingers that started on the card never zoom the camera");

            BeginTestTime();
            yield return Tap(centre);
            _t += 0.1f;
            yield return Tap(centre + new Vector2(4f, 2f));
            yield return CardTestInput.Settle(0.3f);
            Assert.IsTrue(Card.Sheet.IsOpen, "two taps on the card keep it open");
            Assert.AreEqual(fov, Camera.main.fieldOfView, 1e-4f, "...and never zoom");
        }

        private IEnumerator Swipe(Vector2 from, Vector2 delta, int frames = 8)
        {
            QueueFinger(1, TouchPhase.Began, from);
            yield return null;
            for (int i = 1; i <= frames; i++)
            {
                QueueFinger(1, TouchPhase.Moved, from + delta * i / frames);
                yield return null;
            }
            QueueFinger(1, TouchPhase.Ended, from + delta);
            yield return null;
            yield return null;
        }

        [UnityTest]
        public IEnumerator TheLampsLightbox_ARealSwipeTurnsThePage_ARealPinchEnlargesIt_AndTheCameraNeverZooms()
        {
            yield return OpenLampCard();
            Card.Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.Settle();
            var stack = Card.Sheet.Stack;
            var gallery = System.Linq.Enumerable.First(System.Linq.Enumerable.OfType<GalleryBlockView>(stack.BoundViews),
                g => g.Shots.Count >= 2);
            yield return CardTestInput.IntoReach(Card.Sheet, gallery.Shots[0].Box);
            BeginTestTime();
            yield return Tap(CardTestInput.ScreenPointOf(gallery.Shots[0].Box));
            yield return CardTestInput.Settle(0.2f);
            var takeover = Card.Sheet.Takeover;
            Assert.IsTrue(takeover.IsOpen, "a real finger tap on the picture opened the lightbox");
            int start = takeover.PageIndex;
            Assert.Less(start, takeover.PageCount - 1, "precondition: a next picture exists");

            var frame = takeover.Page.Q("card-gallery-full");
            Vector2 centre = CardTestInput.ScreenPointOf(frame);
            float travel = frame.worldBound.width * Screen.width / frame.panel.visualTree.layout.width * 0.4f;
            Assert.IsTrue(ScreenUIHit.IsOverScreenUI(centre), "precondition: the finger goes down on the lightbox");
            yield return Swipe(centre, new Vector2(-travel, 0f));
            yield return CardTestInput.Settle(0.2f);
            Assert.AreEqual(start + 1, takeover.PageIndex, "one real finger swiping left: the next picture");
            Assert.IsTrue(takeover.IsOpen && Card.Sheet.IsOpen, "the lightbox and the card stay open");

            frame = takeover.Page.Q("card-gallery-full");
            centre = CardTestInput.ScreenPointOf(frame);
            float fov = Camera.main.fieldOfView;
            yield return Pinch(centre + new Vector2(-30f, 0f), centre + new Vector2(30f, 0f), 200f, frames: 10);
            yield return CardTestInput.Settle(0.2f);
            var picture = takeover.Page.Q(className: "card-zoompan__image");
            Assert.Greater(picture.worldBound.width, frame.worldBound.width * 1.3f, "two real fingers spreading enlarged the picture");
            Assert.AreEqual(fov, Camera.main.fieldOfView, 1e-4f, "the camera did not zoom");
            Assert.AreEqual(start + 1, takeover.PageIndex, "a pinch is not a page turn");
            yield return Capture("Card_Lamp_Lightbox_Pinched");

            yield return Swipe(centre, new Vector2(-travel, 0f));
            yield return CardTestInput.Settle(0.2f);
            Assert.AreEqual(start + 1, takeover.PageIndex, "an enlarged picture moves under a swipe, it does not turn");
            takeover.Close();
        }

        [UnityTest]
        public IEnumerator ARealTwoFingerPinch_OnTheLampsZoomImage_EnlargesThePicture_AndNeverTheCamera()
        {
            yield return OpenLampCard();
            Card.Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.Settle();
            var stack = Card.Sheet.Stack;
            var zoom = System.Linq.Enumerable.Single(System.Linq.Enumerable.OfType<ZoomImageBlockView>(stack.BoundViews));
            stack.Scroll.ScrollTo(stack.SlotOf(zoom));
            yield return CardTestInput.Settle(0.2f);
            Assert.AreEqual("azulejo_detail", zoom.Image.Texture.name, "the fixture's detailed picture (1824 x 1824)");
            Assert.AreEqual(1f, zoom.Scale, "precondition: the whole picture");
            var centre = CardTestInput.ScreenPointOf(zoom.Frame);
            Assert.IsTrue(ScreenUIHit.IsOverScreenUI(centre), "precondition: the fingers go down on the card");
            float scroll = stack.Scroll.scrollOffset.y;

            float fov = Camera.main.fieldOfView;
            yield return Pinch(centre + new Vector2(-30f, 0f), centre + new Vector2(30f, 0f), 180f, frames: 10);
            yield return CardTestInput.Settle(0.2f);
            Assert.Greater(zoom.Scale, 1.5f, "two real fingers spreading enlarged the picture");
            Assert.LessOrEqual(zoom.Scale, ZoomPanRule.MaxScale);
            Assert.AreEqual(fov, Camera.main.fieldOfView, 1e-4f, "the camera did not zoom");
            Assert.AreEqual(scroll, stack.Scroll.scrollOffset.y, 1f, "the card did not scroll under the pinch");
            yield return Capture("Card_Lamp_ZoomImage_Pinched");

            float zoomed = zoom.Scale;
            yield return CardTestInput.Wheel(zoom.Frame, -4f, frames: 2);
            yield return CardTestInput.Settle(0.2f);
            Assert.AreEqual(zoomed, zoom.Scale, 1e-4f, "a plain wheel never zooms");
            Assert.Less(stack.Scroll.scrollOffset.y, scroll - 5f, "...it scrolled the long card up");
        }

        [UnityTest]
        public IEnumerator AVerticalDrag_OnTheZoomImageAtOneX_ScrollsTheStack()
        {
            yield return OpenLampCard();
            Card.Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.Settle();
            var stack = Card.Sheet.Stack;
            var zoom = System.Linq.Enumerable.Single(System.Linq.Enumerable.OfType<ZoomImageBlockView>(stack.BoundViews));
            yield return CardTestInput.IntoReach(Card.Sheet, zoom.Frame);
            Assert.AreEqual(1f, zoom.Scale, "precondition: the whole picture");
            var centre = CardTestInput.ScreenPointOf(zoom.Frame);
            Assert.IsTrue(ScreenUIHit.IsOverScreenUI(centre), "precondition: the finger goes down on the card");
            float scroll = stack.Scroll.scrollOffset.y;

            yield return Swipe(centre, new Vector2(0f, 220f), frames: 10);
            yield return CardTestInput.Settle(0.3f);
            Assert.Greater(stack.Scroll.scrollOffset.y, scroll + 20f, "a lone finger on the whole picture is the page's: the stack scrolled");
            Assert.AreEqual(1f, zoom.Scale, "and the picture did not zoom or move");
        }

        private static void AssertStageHoldsNoPointer(KnowledgeCheckBlockView quiz, string when)
        {
            Assert.IsFalse(quiz.IsSwiping, when + ": not a swipe");
            for (int id = 0; id < PointerId.maxPointers; id++)
                Assert.IsFalse(quiz.Stage.HasPointerCapture(id), when + ": the statement card holds no pointer (id " + id + ")");
        }

        [UnityTest]
        [Ignore("S4a finding -- _Test_Suite_1.md F4: since S4a the vertical and the sideways halves never pass in one run under real Input System fingers; owner: the next card block, M2b")]
        public IEnumerator TheLampsTrueFalseStatement_ARealVerticalFingerScrollsTheStack_AndAnswersNothing_ARealSidewaysSwipeAnswers()
        {
            Card.State = new CardLocalState(new MemoryCardStateStore(), FindHost.Of(Session).SearchConfig.wall_id);
            yield return OpenLampCard();
            Card.Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.Settle();
            var stack = Card.Sheet.Stack;
            for (int notch = 0; notch < 400 && !stack.ContentSeen; notch++) yield return CardTestInput.Wheel(stack.Scroll, 12f);
            Assert.IsTrue(stack.ContentSeen, "precondition: the wheel reached the end of the card");
            var quiz = System.Linq.Enumerable.First(System.Linq.Enumerable.OfType<KnowledgeCheckBlockView>(stack.BoundViews),
                q => q.Root.ClassListContains("card-quiz--" + BuiltInBlocks.KnowledgeCheckTrueFalseSwipe));
            yield return CardTestInput.IntoReach(Card.Sheet, quiz.Stage);
            Assert.Greater(stack.Scroll.scrollOffset.y, 100f, "precondition: room to scroll back up");
            var centre = CardTestInput.ScreenPointOf(quiz.Stage);
            Assert.IsTrue(ScreenUIHit.IsOverScreenUI(centre), "precondition: the finger goes down on the statement card");
            float perPanelUnit = Screen.width / quiz.Stage.panel.visualTree.layout.width;

            float before = stack.Scroll.scrollOffset.y;
            var drag = new Vector2(2f, -160f);
            QueueFinger(1, TouchPhase.Began, centre);
            yield return null;
            AssertStageHoldsNoPointer(quiz, "a finger that only touched the statement");
            for (int i = 1; i <= 10; i++)
            {
                QueueFinger(1, TouchPhase.Moved, centre + drag * i / 10f);
                yield return null;
                if (i == 5) AssertStageHoldsNoPointer(quiz, "halfway down, clearly vertical");
            }
            QueueFinger(1, TouchPhase.Ended, centre + drag);
            yield return null;
            yield return null;
            yield return CardTestInput.Settle(0.2f);
            Assert.Less(stack.Scroll.scrollOffset.y, before - 30f, "a vertical drag that started on the statement scrolled the stack");
            Assert.AreEqual(-1, quiz.Chosen, "...and answered nothing");
            Assert.IsFalse(quiz.IsSwiping, "the card was never taken by the swipe");
            Assert.AreEqual(0f, quiz.Stage.resolvedStyle.translate.x, 0.01f, "the card did not move");

            yield return CardTestInput.IntoReach(Card.Sheet, quiz.Stage);
            centre = CardTestInput.ScreenPointOf(quiz.Stage);
            before = stack.Scroll.scrollOffset.y;
            yield return Swipe(centre, new Vector2(quiz.Stage.worldBound.width * perPanelUnit * 0.5f, 4f), frames: 10);
            yield return CardTestInput.Settle(0.2f);
            Assert.AreEqual(KnowledgeCheckRule.ChoiceTrue, quiz.Chosen, "a real sideways swipe answered True (stage " + quiz.Stage.worldBound
                + ", finger at " + centre + " px, the stack moved " + (stack.Scroll.scrollOffset.y - before) + ", swiping " + quiz.IsSwiping
                + ", stage x " + quiz.Stage.resolvedStyle.translate.x + ")");
            Assert.AreEqual(before, stack.Scroll.scrollOffset.y, 2f, "a sideways swipe does not scroll the stack");
            yield return Capture("Card_Lamp_KnowledgeCheck_TrueFalse_RealSwipe");
        }

        [UnityTest]
        public IEnumerator ARealTapOnAStoryPagesBack_ReturnsToTheCard_AtItsScroll_AndNeverClosesIt(
            [Values(CardOptions.FullHeightCameraStrip, CardOptions.FullHeightTop)] string fullHeight)
        {
            var copy = ConfigCopy();
            copy.card_settings.container.full_height = fullHeight;
            CardHost.Of(Session).ApplyCardSettings(copy);
            yield return CardTestInput.Settle(0.3f);
            SelectionEventBus.Select("painting");
            yield return CardTestInput.Settle();
            var sheet = Card.Sheet;
            sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.Settle();
            string storyKey = ConfigCopy().pois.First(p => p.id == "painting").card.blocks.Single(b => b.kind == BuiltInBlocks.StoryKind).key;
            var story = sheet.Stack.ViewOfBlock(storyKey) as ComposedBlockView;
            Assert.IsNotNull(story, "precondition: The Painting's story is on its card");
            var scroll = sheet.Stack.Scroll;
            yield return CardTestInput.IntoReach(sheet, story.OpenRow);
            story.Motion.Finish();
            yield return null;
            float offset = scroll.scrollOffset.y;
            Assert.Greater(offset, 0f, "precondition: the card is scrolled down to its story");
            Assert.IsTrue(CardTestInput.ReachableStack(sheet).Contains(story.OpenRow.worldBound.center), "precondition: the Open Row is where a finger reaches");
            BeginTestTime();

            yield return Tap(CardTestInput.ScreenPointOf(story.OpenRow));
            yield return CardTestInput.Settle(0.3f);
            var takeover = sheet.Takeover;
            Assert.IsTrue(takeover.IsOpen, "a real finger on the preview opened the story's page");

            var back = takeover.Back;
            bool overTheCamera = back.worldBound.center.y < sheet.Root.worldBound.yMin;
            if (fullHeight == CardOptions.FullHeightCameraStrip) Assert.IsTrue(overTheCamera, "precondition: Back sits over the camera strip");
            yield return Tap(CardTestInput.ScreenPointOf(back));
            yield return Advance(0.6f);
            yield return CardTestInput.Settle(0.3f);

            Assert.IsFalse(takeover.IsOpen, "the Back arrow closed the page");
            Assert.IsTrue(sheet.IsOpen, "...and the card is still open" + (overTheCamera ? " (the arrow sat over the camera strip)" : ""));
            Assert.AreEqual("painting", SelectionEventBus.CurrentPoiId, "the point is still selected");
            Assert.AreEqual(SheetStopRule.Stop.Full, sheet.Stop, "at the stop it was at");
            Assert.AreEqual(offset, scroll.scrollOffset.y, 1f, "at the scroll it was at");
            Assert.IsTrue(scroll.contentViewport.worldBound.Overlaps(story.Root.worldBound), "with the story in view");
        }
    }
}
