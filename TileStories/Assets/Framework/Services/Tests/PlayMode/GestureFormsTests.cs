// Each gesture form driven by real finger events on a real panel.
// A lost capture or a detach ends the gesture; a cancel never taps; the demo page's carry token lifts, carries and drops.
// Each case goes red when its form's handler is taken out (U-KIT-GESTURE review B2, B3, L1).
using System.Collections;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.DevTools;
using TileStories.Services;

namespace TileStories.Tests
{
    [Category("Services")]
    public class GestureFormsTests
    {
        private const float PageWidthPx = 390f, PageHeightPx = 1600f;
        private const string GalleryStyle = FrameworkPaths.ServicesRoot + "/Dev/ComponentGallery/ComponentGallery.uss";

        private GameObject _host;
        private PanelSettings _panel;
        private RenderTexture _texture;
        private VisualElement _root, _thief;

        [UnitySetUp]
        public IEnumerator OpenAPanel()
        {
            var shared = AssetDatabase.LoadAssetAtPath<PanelSettings>(FrameworkPaths.PanelSettings);
            Assert.IsNotNull(shared, "precondition: the shared PanelSettings");
            _panel = Object.Instantiate(shared);
            _panel.scaleMode = PanelScaleMode.ConstantPixelSize;
            _panel.scale = 1f;
            _texture = new RenderTexture((int)PageWidthPx, (int)PageHeightPx, 24);
            _panel.targetTexture = _texture;
            _host = new GameObject("GestureFormsTests") { hideFlags = HideFlags.HideAndDontSave };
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

        private VisualElement Area(float x, float y, float w, float h)
        {
            var area = new VisualElement();
            area.style.position = Position.Absolute;
            area.style.left = x;
            area.style.top = y;
            area.style.width = w;
            area.style.height = h;
            _root.Add(area);
            return area;
        }

        private static int Id(int finger) => PointerId.touchPointerIdBase + finger;

        private IEnumerator Finger(int finger, TouchPhase phase, Vector2 at)
        {
            var touch = new Touch { fingerId = finger, position = at, phase = phase, pressure = 1f };
            EventBase evt = phase switch
            {
                TouchPhase.Began => PointerDownEvent.GetPooled(touch, EventModifiers.None),
                TouchPhase.Moved => PointerMoveEvent.GetPooled(touch, EventModifiers.None),
                TouchPhase.Ended => PointerUpEvent.GetPooled(touch, EventModifiers.None),
                _ => PointerCancelEvent.GetPooled(touch, EventModifiers.None),
            };
            using (evt) _root.panel.visualTree.SendEvent(evt);
            yield return null;
        }

        private IEnumerator Steal(int finger)
        {
            _thief = Area(0f, 0f, 1f, 1f);
            yield return null;
            _thief.CapturePointer(Id(finger));
            yield return Finger(finger, TouchPhase.Moved, Vector2.zero);
        }

        private static IEnumerator Frames(int n)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        [UnityTest]
        public IEnumerator Swipe_ClaimsPastTheSlop_CapturesTheFinger_ADetachCancelsIt()
        {
            var area = Area(0f, 0f, 300f, 100f);
            yield return null;
            var swipe = Gesture.Swipe(area, SwipeGrabRule.ClaimsPointer);
            Vector2 released = Vector2.zero;
            int cancelled = 0;
            swipe.Released += travel => released = travel;
            swipe.Cancelled += () => cancelled++;

            yield return Finger(0, TouchPhase.Began, new Vector2(150f, 50f));
            yield return Finger(0, TouchPhase.Moved, new Vector2(150f + SwipeGrabRule.Slop, 50f));
            Assert.IsFalse(swipe.IsClaimed, "exactly the slop: still the page's");
            yield return Finger(0, TouchPhase.Moved, new Vector2(150f + SwipeGrabRule.Slop + 6f, 50f));
            Assert.IsTrue(swipe.IsClaimed, "past the slop sideways: the strip's");
            Assert.IsTrue(area.HasPointerCapture(Id(0)), "a claimed finger is captured");
            yield return Finger(0, TouchPhase.Ended, new Vector2(180f, 50f));
            Assert.AreEqual(30f, released.x, 0.5f, "released with its travel");

            yield return Finger(0, TouchPhase.Began, new Vector2(150f, 50f));
            yield return Finger(0, TouchPhase.Moved, new Vector2(190f, 50f));
            Assert.IsTrue(swipe.IsClaimed);
            area.RemoveFromHierarchy();
            yield return null;
            Assert.AreEqual(1, cancelled, "the area left the panel mid-swipe: cancelled");
            Assert.IsFalse(swipe.IsClaimed);
        }

        [UnityTest]
        public IEnumerator Press_FollowsTheFinger_ALostCaptureCancels_ThenTheLiftIsNobodys()
        {
            var area = Area(0f, 0f, 200f, 200f);
            yield return null;
            var press = Gesture.Press(area);
            int started = 0, ended = 0, cancelled = 0;
            Vector2 from = Vector2.zero, at = Vector2.zero;
            press.Started += _ => started++;
            press.Moved += (f, a) => { from = f; at = a; };
            press.Ended += _ => ended++;
            press.Cancelled += () => cancelled++;

            yield return Finger(0, TouchPhase.Began, new Vector2(100f, 100f));
            Assert.AreEqual(1, started, "the finger is the part's at touch-down");
            Assert.IsTrue(area.HasPointerCapture(Id(0)));
            yield return Finger(0, TouchPhase.Moved, new Vector2(100f, 140f));
            Assert.AreEqual(new Vector2(100f, 100f), from);
            Assert.AreEqual(new Vector2(100f, 140f), at);
            yield return Steal(0);
            Assert.AreEqual(1, cancelled, "another element took the finger: the drag ends");
            Assert.IsFalse(press.IsDragging);
            yield return Finger(0, TouchPhase.Ended, new Vector2(100f, 150f));
            Assert.AreEqual(0, ended, "the lift after a lost capture ends nothing");
        }

        [UnityTest]
        public IEnumerator PinchPan_TwoFingersPinch_ALostFingerIsLifted_SoTheNextFingerDrags_AndTwoTapsAreADoubleTap()
        {
            var frame = Area(0f, 0f, 300f, 300f);
            yield return null;
            var pinch = Gesture.Pinch(frame);
            float factor = 0f;
            int dragged = 0, pinched = 0, doubled = 0;
            pinch.Pinched += (f, _) => { factor = f; pinched++; };
            pinch.Dragged += _ => dragged++;
            pinch.DoubleTapped += () => doubled++;

            yield return Finger(0, TouchPhase.Began, new Vector2(100f, 150f));
            yield return Finger(1, TouchPhase.Began, new Vector2(200f, 150f));
            yield return Finger(1, TouchPhase.Moved, new Vector2(250f, 150f));
            Assert.AreEqual(1.5f, factor, 0.01f, "the spread grew by half");
            yield return Finger(1, TouchPhase.Ended, new Vector2(250f, 150f));

            yield return Steal(0);
            Assert.IsFalse(pinch.IsTouched, "the lost finger is lifted");
            yield return Finger(0, TouchPhase.Ended, new Vector2(100f, 150f));
            pinched = dragged = 0;
            yield return Finger(2, TouchPhase.Began, new Vector2(150f, 150f));
            yield return Finger(2, TouchPhase.Moved, new Vector2(150f, 190f));
            Assert.AreEqual(0, pinched, "one finger alone never pinches");
            Assert.Greater(dragged, 0, "one finger drags");
            yield return Finger(2, TouchPhase.Ended, new Vector2(150f, 190f));

            yield return Frames(2);
            for (int i = 0; i < 2; i++)
            {
                yield return Finger(3, TouchPhase.Began, new Vector2(150f, 150f));
                yield return Finger(3, TouchPhase.Ended, new Vector2(150f, 150f));
            }
            Assert.AreEqual(1, doubled, "two quick taps on one spot: a double tap");
        }

        [UnityTest]
        public IEnumerator PinchPan_AFingerTheScrollTook_LeavesTheFrame_SoTheNextFingerNeverPinchesAt1x()
        {
            var frame = Area(0f, 0f, 300f, 300f);
            yield return null;
            var pinch = Gesture.Pinch(frame);
            pinch.TakesOneFinger = () => false;
            int pinched = 0;
            float factor = 0f;
            pinch.Pinched += (f, _) => { factor = f; pinched++; };

            yield return Finger(0, TouchPhase.Began, new Vector2(100f, 150f));
            Assert.IsFalse(frame.HasPointerCapture(Id(0)), "at 1x one finger stays the page's");
            yield return Steal(0);
            yield return Finger(1, TouchPhase.Began, new Vector2(200f, 150f));
            yield return Finger(1, TouchPhase.Moved, new Vector2(250f, 150f));
            Assert.AreEqual(0, pinched, "the scroll's finger is not half of a pinch: no jump");
            Assert.IsTrue(_thief.HasPointerCapture(Id(0)), "the scroll keeps its finger");
            yield return Finger(1, TouchPhase.Ended, new Vector2(250f, 150f));
            _thief.ReleasePointer(Id(0));
            yield return Finger(0, TouchPhase.Ended, Vector2.zero);

            yield return Finger(2, TouchPhase.Began, new Vector2(100f, 150f));
            yield return Finger(3, TouchPhase.Began, new Vector2(200f, 150f));
            yield return Finger(3, TouchPhase.Moved, new Vector2(250f, 150f));
            Assert.AreEqual(1.5f, factor, 0.01f, "two fresh fingers at 1x still pinch");
            yield return Finger(3, TouchPhase.Ended, new Vector2(250f, 150f));
            yield return Finger(2, TouchPhase.Ended, new Vector2(100f, 150f));
        }

        [UnityTest]
        public IEnumerator TwoFingerPinch_ALostFingerEndsThePinch()
        {
            var area = Area(0f, 0f, 300f, 300f);
            yield return null;
            var spread = new TwoFingerPinch();
            area.AddManipulator(spread);
            int ended = 0;
            spread.Ended += _ => ended++;

            yield return Finger(0, TouchPhase.Began, new Vector2(100f, 150f));
            yield return Finger(1, TouchPhase.Began, new Vector2(200f, 150f));
            Assert.IsTrue(spread.Active, "two fingers: a pinch");
            yield return Steal(1);
            Assert.AreEqual(1, ended, "another element took a finger: the pinch ends");
            Assert.IsFalse(spread.Active);
        }

        [UnityTest]
        public IEnumerator Watch_TellsAFingerDownAndLifted_ACancelLifts_AndThePartUnderStillGetsTheFinger()
        {
            var area = Area(0f, 0f, PageWidthPx, PageHeightPx);
            var part = new VisualElement { style = { flexGrow = 1 } };
            area.Add(part);
            yield return null;
            int down = 0, lifted = 0, partUp = 0;
            Gesture.Watch(area, () => down++, () => lifted++);
            part.RegisterCallback<PointerUpEvent>(_ => partUp++);

            yield return Finger(0, TouchPhase.Began, new Vector2(100f, 150f));
            Assert.AreEqual((1, 0), (down, lifted), "a finger down is told");
            yield return Finger(0, TouchPhase.Ended, new Vector2(100f, 150f));
            Assert.AreEqual((1, 1), (down, lifted), "the lift is told");
            Assert.AreEqual(1, partUp, "Watch never claims the finger: the part under still gets it");
            yield return Finger(1, TouchPhase.Began, new Vector2(100f, 150f));
            yield return Finger(1, TouchPhase.Canceled, new Vector2(100f, 150f));
            Assert.AreEqual((2, 2), (down, lifted), "a cancel is a lift");
        }

        [UnityTest]
        public IEnumerator HoldCarry_ACancelOrALostCaptureNeverTaps_AnotherFingersCancelLeavesTheHold()
        {
            var area = Area(0f, 0f, 100f, 100f);
            yield return null;
            var hold = Gesture.Carry(area);
            int tapped = 0;
            hold.Tapped += () => tapped++;

            yield return Finger(0, TouchPhase.Began, new Vector2(50f, 50f));
            yield return Finger(1, TouchPhase.Canceled, new Vector2(60f, 60f));
            Assert.IsTrue(hold.IsDown, "another finger's cancel is not this hold's");
            yield return Finger(0, TouchPhase.Canceled, new Vector2(50f, 50f));
            Assert.IsFalse(hold.IsDown);
            Assert.AreEqual(0, tapped, "a cancel is not a tap");

            yield return Finger(0, TouchPhase.Began, new Vector2(50f, 50f));
            yield return Steal(0);
            Assert.IsFalse(hold.IsDown);
            Assert.AreEqual(0, tapped, "a lost capture is not a tap");
            _thief.ReleasePointer(Id(0));
            yield return Finger(0, TouchPhase.Ended, new Vector2(50f, 50f));

            yield return Finger(0, TouchPhase.Began, new Vector2(50f, 50f));
            yield return Finger(0, TouchPhase.Ended, new Vector2(50f, 50f));
            Assert.AreEqual(1, tapped, "a still, short press and lift: a tap");
        }

        [UnityTest]
        public IEnumerator GesturesPage_TheCarryToken_HeldLifts_ThenCarries_AndDrops()
        {
            var style = AssetDatabase.LoadAssetAtPath<StyleSheet>(GalleryStyle);
            Assert.IsNotNull(style, "precondition: the gallery's stylesheet");
            _root.styleSheets.Add(style);
            _root.AddToClassList("cg-root");
            var column = new VisualElement();
            column.AddToClassList("cg-col");
            column.AddToClassList("cg-col--full");
            column.style.flexGrow = 1f;
            ThemeController.ApplyLook(column, "premium", "light");
            column.Add(ComponentGalleryGestures.Build());
            _root.Add(column);
            yield return Frames(6);
            var token = _root.Q("gestures-carry-token");
            var said = _root.Q<Label>("gestures-carry-said");
            Assert.Greater(token.worldBound.height, 10f, "precondition: the token is laid out");
            Assert.Less(token.worldBound.yMax, PageHeightPx, "precondition: the token is on the page");
            Vector2 at = token.worldBound.center;

            yield return Finger(0, TouchPhase.Began, at);
            Assert.AreEqual("held…", said.text, "the token got the press");
            yield return new WaitForSecondsRealtime(GestureRule.CarryHold + 0.15f);
            yield return Frames(3);
            Assert.AreEqual("lifted", said.text, "held past the hold: lifted");
            yield return Finger(0, TouchPhase.Moved, at + new Vector2(0f, 40f));
            Assert.AreEqual(40f, token.resolvedStyle.translate.y, 0.5f, "carried with the finger");
            yield return Finger(0, TouchPhase.Ended, at + new Vector2(0f, 40f));
            Assert.AreEqual("dropped", said.text);
        }
    }
}
