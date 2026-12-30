// The Gestures demo page (1.2.7): each gesture form, by hand.
// A scrolling page holds a sideways strip (Gesture.Swipe; an up or down drag stays the page's), a size key (Gesture.Press), a picture frame
// (Gesture.Pinch: pinch or Ctrl + wheel, an enlarged picture pans, a double tap puts it back) and a token held then carried (Gesture.Carry).
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.DevTools
{
    public static class ComponentGalleryGestures
    {
        public const string PageName = "gestures-page";
        private const float MaxScale = 4f;
        private const long TickMs = 16;

        public static string Thresholds =>
            "Swipe: past " + SwipeGrabRule.Slop + " pt · Hold-carry: " + GestureRule.CarryHold + " s, a drag past " + GestureRule.CarrySlop +
            " pt before it scrolls · Menu hold: " + LongPress.Seconds + " s, " + LongPress.Slop + " pt · Double tap: " + PinchRule.DoubleTapSeconds +
            " s · Ctrl + wheel: twice per " + GestureRule.WheelNotchesPerDoubling + " notches";

        public static VisualElement Build(Texture2D backdrop = null)
        {
            var scroll = new TsScroll { name = PageName };
            scroll.AddToClassList("cg-page");
            scroll.Add(new TsText(Thresholds, "caption") { name = "gestures-thresholds" });
            scroll.Add(Swipe(backdrop));
            scroll.Add(Press(backdrop));
            scroll.Add(Pinch(backdrop));
            scroll.Add(Carry(scroll, backdrop));
            return scroll;
        }

        private static VisualElement Section(string title, string name, Texture2D backdrop, out VisualElement stage, out TsText said)
        {
            var section = new VisualElement { name = name };
            section.AddToClassList("cg-section");
            section.Add(new TsText(title, "eyebrow"));
            stage = ComponentGalleryPages.Picture(backdrop, "cg-tap-stage"); // the wall the gesture's part sits on, never a stand-in sunk plate
            stage.name = name + "-stage";
            section.Add(stage);
            said = new TsText("", "caption") { name = name + "-said" };
            section.Add(said);
            return section;
        }

        private static VisualElement Thing(string name)
        {
            var thing = new TsPanel { name = name, pickingMode = PickingMode.Ignore }; // a kit panel the gesture moves, never a drawn stand-in
            thing.AddToClassList("cg-tap-cell");
            return thing;
        }

        private static VisualElement Swipe(Texture2D backdrop)
        {
            var section = Section("Swipe: sideways past the slop is the strip's; up or down stays the page's", "gestures-swipe", backdrop, out var stage, out var said);
            var thing = Thing("gestures-swipe-thing");
            stage.Add(thing);
            var swipe = Gesture.Swipe(stage, SwipeGrabRule.ClaimsPointer);
            swipe.Moved += travel => { thing.style.translate = new Translate(travel.x, 0f); said.text = "claimed · " + Mathf.RoundToInt(travel.x) + " pt"; };
            swipe.Released += travel => { thing.style.translate = new Translate(0f, 0f); said.text = "released at " + Mathf.RoundToInt(travel.x) + " pt"; };
            swipe.Cancelled += () => thing.style.translate = new Translate(0f, 0f);
            return section;
        }

        private static VisualElement Press(Texture2D backdrop)
        {
            var section = Section("Press: the finger is the key's at once (a sheet, a piece's size)", "gestures-press", backdrop, out var stage, out var said);
            var key = new TsIconButton(TsIcons.Scale) { name = "gestures-press-key" };
            stage.Add(key);
            var press = Gesture.Press(key, trickle: true, leftOnly: false);
            press.Swallows = false;
            press.Moved += (from, at) => said.text = "dragged " + Mathf.RoundToInt(Vector2.Distance(from, at)) + " pt";
            press.Ended += _ => said.text += " · let go";
            press.Cancelled += () => said.text = "cancelled";
            return section;
        }

        private static VisualElement Pinch(Texture2D backdrop)
        {
            var section = Section("Pinch-pan: two fingers or Ctrl + wheel size it; enlarged, one finger moves it; a double tap puts it back", "gestures-pinch", backdrop, out var stage, out var said);
            var thing = Thing("gestures-pinch-thing");
            stage.Add(thing);
            float scale = 1f;
            var offset = Vector2.zero;
            void Show()
            {
                thing.style.scale = new Scale(new Vector3(scale, scale, 1f));
                thing.style.translate = new Translate(offset.x, offset.y);
                said.text = "×" + scale.ToString("0.00");
            }
            var pinch = Gesture.Pinch(stage);
            pinch.TakesOneFinger = () => scale > 1.001f;
            pinch.Pinched += (factor, _) => { scale = Mathf.Clamp(scale * factor, 1f, MaxScale); if (scale <= 1.001f) offset = Vector2.zero; Show(); };
            pinch.Dragged += delta => { if (scale > 1.001f) offset += delta; Show(); };
            pinch.DoubleTapped += () => { scale = 1f; offset = Vector2.zero; Show(); };
            return section;
        }

        private static VisualElement Carry(ScrollView page, Texture2D backdrop)
        {
            var section = Section("Hold-carry: hold to lift it and carry it; a drag before the hold scrolls the page", "gestures-carry", backdrop, out var stage, out var said);
            var token = Thing("gestures-carry-token");
            token.pickingMode = PickingMode.Position;
            stage.Add(token);
            var carry = Gesture.Carry(token);
            var start = Vector2.zero;
            carry.Pressed += () => said.text = "held…";
            carry.Lifted += at => { start = at; said.text = "lifted"; };
            carry.Carried += at => token.style.translate = new Translate(at.x - start.x, at.y - start.y);
            carry.Dropped += _ => { token.style.translate = new Translate(0f, 0f); said.text = "dropped"; };
            carry.Scrolled += dy => { page.scrollOffset -= new Vector2(0f, dy); said.text = "scrolled the page"; };
            carry.Tapped += () => said.text = "a tap";
            token.schedule.Execute(() => carry.Tick(Time.frameCount)).Every(TickMs);
            return section;
        }
    }
}
