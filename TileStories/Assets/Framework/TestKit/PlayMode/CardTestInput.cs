using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    // Real pointer input for the POI Detail Card tests: UI Toolkit pointer events sent to the panel at a panel
    // position, so the panel itself picks the element under the point (and pointer capture routes the moves),
    // exactly as a finger's events would. A drag is spread over frames so the sheet measures a real speed.
    public static class CardTestInput
    {
        // The screen point (pixels) at the centre of a card element: where a finger on that element touches the screen
        public static Vector2 ScreenPointOf(VisualElement e)
        {
            var panelSize = e.panel.visualTree.layout.size;
            var c = e.worldBound.center;
            return new Vector2(c.x * Screen.width / panelSize.x, Screen.height - c.y * Screen.height / panelSize.y);
        }

        // A slow drag's per-frame time (seconds) when `slowSheet` drives it (Drag below): comfortably under the flick
        // threshold for any pair of stops (a stop distance never exceeds the available height -- SheetStopRule.Compute
        // clamps every stop to it -- so this margin holds regardless of the wall or device), whatever the real frame rate is
        private const float SlowDragFrameSeconds = 0.1f;

        // Drag from the centre of `from` by `deltaY` panel units (negative = up), over `frames` frames. `slowSheet`, when
        // given, is a PoiCardSheetView whose drag's Clock (SheetDrag.Clock) this drives on a fixed per-frame timestep instead of real time, so a
        // deliberately "slow" drag (the default frame count, no flick intended) reads as slow to SheetStopRule.Snap on any
        // machine: real `yield return null` frames can run faster than intended, which would otherwise misread the same
        // drag as a flick and overshoot a stop (_3.1 [7B], the sheet's own version of PoiCardHost.Clock's fix). Leave it
        // null for a drag that must stay real-time (a flick test drives its own explicit low frame count on purpose).
        public static IEnumerator Drag(VisualElement from, float deltaY, int frames = 12, PoiCardSheetView slowSheet = null)
        {
            Assert.IsNotNull(from?.panel, "the drag starts on an element of a live panel");
            var panel = from.panel;
            Vector2 start = from.worldBound.center;
            float fakeTime = 0f;
            if (slowSheet != null) slowSheet.Drag.Clock = () => fakeTime;
            Send(panel, EventType.MouseDown, start);
            yield return null;
            for (int i = 1; i <= frames; i++)
            {
                if (slowSheet != null) fakeTime += SlowDragFrameSeconds;
                Send(panel, EventType.MouseDrag, start + new Vector2(0f, deltaY * i / frames));
                yield return null;
            }
            Send(panel, EventType.MouseUp, start + new Vector2(0f, deltaY));
            yield return null;
            if (slowSheet != null) slowSheet.Drag.Clock = () => Time.unscaledTime;
        }

        // Drag from panel position `start` by `delta` (panel units, any direction), over `frames` frames
        public static IEnumerator DragFrom(IPanel panel, Vector2 start, Vector2 delta, int frames = 12)
        {
            Send(panel, EventType.MouseDown, start);
            yield return null;
            for (int i = 1; i <= frames; i++)
            {
                Send(panel, EventType.MouseDrag, start + delta * i / frames);
                yield return null;
            }
            Send(panel, EventType.MouseUp, start + delta);
            yield return null;
        }

        // Ctrl + mouse wheel at a panel position (the desktop's pinch: a trackpad pinch arrives as exactly this); + = out
        public static IEnumerator CtrlWheel(IPanel panel, Vector2 at, float notches, int frames = 1)
        {
            for (int i = 0; i < frames; i++)
            {
                var e = new Event { type = EventType.ScrollWheel, mousePosition = at, delta = new Vector2(0f, notches / frames), modifiers = EventModifiers.Control };
                using (var evt = WheelEvent.GetPooled(e)) panel.visualTree.SendEvent(evt);
                yield return null;
            }
        }

        // A tap (press + release, no move) at a panel position: the panel picks the element under it
        public static IEnumerator Tap(IPanel panel, Vector2 position)
        {
            Send(panel, EventType.MouseDown, position);
            yield return null;
            Send(panel, EventType.MouseUp, position);
            yield return null;
        }

        // A real press held `seconds` at `position` (a long press: NB-70 on ‹), then -- as a finger does -- held on until `until` shows what
        // the hold opens (at most 3 s more), then released
        public static IEnumerator Hold(IPanel panel, Vector2 position, float seconds, System.Func<bool> until = null)
        {
            Send(panel, EventType.MouseDown, position);
            // - the panel's scheduler runs on its own clock (a pinned frame rate steps game time per frame): the hold waits in game time,
            //   then for what it opens
            yield return new WaitForSeconds(seconds);
            for (float end = Time.realtimeSinceStartup + 3f; until != null && !until() && Time.realtimeSinceStartup < end;) yield return null;
            Send(panel, EventType.MouseUp, position);
            yield return null;
        }

        // A real tap on `target` after scrolling `scroll` to it and asserting it is inside the visible part (40-testing 4.2.4b):
        // scrolled to as a whole, a block taller than the viewport lines up its far edge and can leave a button outside the
        // view, where the tap would land on something else -- the precondition names that instead of a confusing later failure.
        // Only for a ScrollView nothing floats over (a takeover page): on the card's stack the Navigation Bar floats over the viewport's
        // foot -- TapInReach there
        public static IEnumerator TapInView(ScrollView scroll, VisualElement target)
        {
            scroll.ScrollTo(target);
            yield return Settle(0.15f);
            Rect visible = scroll.contentViewport.worldBound;
            Assert.IsTrue(visible.Contains(target.worldBound.center),
                "precondition: " + target.name + " is inside the visible part of the card: " + target.worldBound + " in " + visible);
            yield return Tap(target.panel, target.worldBound.center);
        }

        // Scroll the mouse wheel over the centre of `over` (panel units per notch as the ScrollView defines them; + = down),
        // one notch per frame: the panel picks the element under the point, exactly as a real wheel's events are routed
        public static IEnumerator Wheel(VisualElement over, float notches, int frames = 1)
        {
            Assert.IsNotNull(over?.panel, "the wheel turns over an element of a live panel");
            Vector2 at = over.worldBound.center;
            for (int i = 0; i < frames; i++)
            {
                var e = new Event { type = EventType.ScrollWheel, mousePosition = at, delta = new Vector2(0f, notches / frames) };
                using (var evt = WheelEvent.GetPooled(e)) over.panel.visualTree.SendEvent(evt);
                yield return null;
            }
        }

        // The colour actually behind an element: its own and its ancestors' backgrounds composited, from the nearest
        // opaque one inwards (a translucent chip over the card is judged against what it really covers)
        public static Color EffectiveBackground(VisualElement element)
        {
            var chain = new System.Collections.Generic.List<Color>();
            for (var e = element; e != null; e = e.parent)
            {
                var c = e.resolvedStyle.backgroundColor;
                chain.Add(c);
                if (c.a >= 0.999f) break;
            }
            Color result = Color.black;
            for (int i = chain.Count - 1; i >= 0; i--)
                result = Color.Lerp(result, new Color(chain[i].r, chain[i].g, chain[i].b, 1f), chain[i].a);
            return result;
        }

        // The ground an element's own and its ancestors' see-through backgrounds make over `backdrop` (what lies behind the card: the darkest
        // and the lightest a camera can show), blended in LINEAR light as the project renders -- an alpha dims less than its number says
        // (_3.3 section 2). Stops at the first opaque one, or at `upTo` (exclusive: the card layer, under which only the camera lies)
        public static Color GroundOver(VisualElement element, Color backdrop, VisualElement upTo = null)
        {
            var chain = new System.Collections.Generic.List<Color>();
            for (var e = element; e != null && e != upTo; e = e.parent)
            {
                var c = e.resolvedStyle.backgroundColor;
                chain.Add(c);
                if (c.a >= 0.999f) break;
            }
            Color result = backdrop.linear;
            for (int i = chain.Count - 1; i >= 0; i--)
            {
                var c = chain[i].linear;
                result = Color.Lerp(result, new Color(c.r, c.g, c.b, 1f), chain[i].a);
            }
            return result.gamma;
        }

        // The name of the picture an element's background draws (a sprite or a texture), or null
        public static string BackgroundPictureName(VisualElement element)
        {
            var bg = element.resolvedStyle.backgroundImage;
            return bg.sprite != null ? bg.sprite.name : bg.texture != null ? bg.texture.name : null;
        }

        // The text of the two places a --ts-* token is defined: the card's own (CardTokens.uss) and the app theme (generated from the theme
        // asset; ThemeUssStaleTests holds it equal to the asset). One place each, never both (ThemeTokenGuardTests)
        public static string TokenFiles() =>
            System.IO.File.ReadAllText(FrameworkPaths.CardTokensUss) + "\n" +
            System.IO.File.ReadAllText(FrameworkPaths.NavTokensUss) + "\n" +
            System.IO.File.ReadAllText(FrameworkPaths.TimelineTokensUss) + "\n" +
            System.IO.File.ReadAllText(FrameworkPaths.ThemeDefaultUss);

        // A --ts-* size token as its one source defines it (the card's tokens or the theme): "24px", or a plain number the C#
        // reads (panel units, like --ts-sheet-top-gap)
        public static float TokenPx(string token)
        {
            var match = System.Text.RegularExpressions.Regex.Match(TokenFiles(), token + @":\s*([0-9.]+)(px)?\s*;");
            Assert.IsTrue(match.Success, token + " is defined in CardTokens.uss or the theme");
            float value = float.Parse(match.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
            Assert.Greater(value, 0f, token);
            return value;
        }

        // Whether an element is laid out as shown (it and every ancestor up to `root` displayed)
        public static bool IsShown(VisualElement element, VisualElement root)
        {
            for (var e = element; e != null; e = e.parent)
            {
                if (e.resolvedStyle.display == DisplayStyle.None) return false;
                if (e == root) return true;
            }
            return false;
        }

        // Which of `slots` (each section's first slot, or each target's, in the stack's order) the reader is in, read from the SCREEN:
        // each top is measured where the slot is DRAWN (its distance below the viewport's top, plus the offset) and NavScrollRule's own
        // spy answers -- the rule is the spec (NavScrollRuleTests), the screen is the input, never the controller's bookkeeping. A slot
        // not shown (none, display none, set aside) has reached no line. One helper for every fixture: the spy's rule changed once
        // (_3.3 P1b, a short section at the top is the one read) and nine private copies of the old one had to follow
        // The element a slot's chapter starts at: its section sheet when the slot is the first block the sheet shows, else the slot (read
        // from the tree itself, not from the stack's own answer)
        public static VisualElement ChapterStart(VisualElement slot)
        {
            var sheet = slot.parent;
            if (sheet == null || !sheet.ClassListContains(SectionSheets.SheetClass)) return slot;
            var first = sheet.Children().FirstOrDefault(c => c.ClassListContains("card-block-slot") && c.resolvedStyle.display == DisplayStyle.Flex);
            return first == slot ? sheet : slot;
        }

        // The foot of the chrome floating over the stack's view, read from the screen like the sheet measures it (BlockStackView.LandingInset):
        // the top strip's foot while an element is bound in it, else the bar's
        public static float LandingInsetOf(ScrollView scroll)
        {
            var root = scroll.parent;
            var top = root?.Q("poi-card-nav-top");
            var header = root?.Q("poi-card-header");
            bool strip = top != null && top.resolvedStyle.display == DisplayStyle.Flex && top.childCount > 0;
            float foot = strip ? top.layout.yMax : header != null ? header.layout.yMax : 0f;
            return float.IsNaN(foot) ? 0f : Mathf.Max(0f, foot - scroll.layout.yMin);
        }

        public static int UnderTheSpyLine(ScrollView scroll, System.Collections.Generic.IEnumerable<VisualElement> slots)
        {
            var viewport = scroll.contentViewport.worldBound;
            float offset = scroll.scrollOffset.y;
            // - _3.3 S4a: the spy reads from the landing line, under the chrome floating over the view (the card's LandingTop does too)
            float inset = LandingInsetOf(scroll);
            // - _3.3 P4.4c1: a section's place is where its chapter starts -- the sheet's top, when its first block is the sheet's first shown
            var tops = slots.Select(s => s == null || !IsShown(s, scroll.contentContainer) ? float.PositiveInfinity
                : ChapterStart(s).worldBound.yMin - viewport.yMin + offset - inset).ToList();
            return NavScrollRule.CurrentSection(tops, offset, scroll.contentContainer.layout.height, scroll.contentViewport.layout.height);
        }

        // The SECTION the reader is in, read from the screen (_3.3 R10.7): the card's targets cut by hand into runs (a new run wherever the
        // section changes, from the model's own Targets and SectionOf -- never Model.Runs, the code under test), the run under the spy line
        // found by UnderTheSpyLine over each run's first slot, and its section named. With one run per section it is the old per-section
        // reading exactly; under an interleaved order a family that comes back is named again
        public static int SectionUnderTheSpyLine(ScrollView scroll, CardNavModel model, System.Func<string, VisualElement> slotOf)
        {
            var firsts = new System.Collections.Generic.List<string>();
            var sections = new System.Collections.Generic.List<int>();
            foreach (string target in model.Targets)
            {
                int section = model.SectionOf(target);
                if (sections.Count > 0 && sections[sections.Count - 1] == section) continue;
                firsts.Add(target);
                sections.Add(section);
            }
            int run = UnderTheSpyLine(scroll, firsts.Select(slotOf));
            return run >= 0 ? sections[run] : -1;
        }

        // A finger's drag from panel position `start` by `delta` (panel units), over `frames` frames: touch pointer events, what a
        // phone sends and what a ScrollView drag-scrolls its content on
        public static IEnumerator TouchDrag(IPanel panel, Vector2 start, Vector2 delta, int frames = 12)
        {
            Send(panel, EventType.MouseDown, start, UnityEngine.PointerType.Touch);
            yield return null;
            for (int i = 1; i <= frames; i++)
            {
                Send(panel, EventType.MouseDrag, start + delta * i / frames, UnityEngine.PointerType.Touch);
                yield return null;
            }
            Send(panel, EventType.MouseUp, start + delta, UnityEngine.PointerType.Touch);
            yield return null;
        }

        // A finger put down, moved and lifted BY HAND, one event each, for a test that must look at the card while the finger is still down
        // (TouchDrag does the whole motion in one go): the same touch events TouchDrag sends
        public static void TouchDown(IPanel panel, Vector2 position) => Send(panel, EventType.MouseDown, position, UnityEngine.PointerType.Touch);
        public static void TouchMove(IPanel panel, Vector2 position) => Send(panel, EventType.MouseDrag, position, UnityEngine.PointerType.Touch);
        public static void TouchUp(IPanel panel, Vector2 position) => Send(panel, EventType.MouseUp, position, UnityEngine.PointerType.Touch);

        private static void Send(IPanel panel, EventType type, Vector2 position, UnityEngine.PointerType pointer = UnityEngine.PointerType.Mouse)
        {
            var e = new Event { type = type, mousePosition = position, button = 0, clickCount = 1, pointerType = pointer };
            EventBase evt = type switch
            {
                EventType.MouseDown => PointerDownEvent.GetPooled(e),
                EventType.MouseUp => PointerUpEvent.GetPooled(e),
                _ => PointerMoveEvent.GetPooled(e),
            };
            using (evt) panel.visualTree.SendEvent(evt);
        }

        // _3.3 S4a: the hero is the screen and no chrome cuts it -- the top strip, the bottom bar and the footer come once the visitor scrolled
        // it away (CardChromeRule's hero layer; the floating strip after the bars and its own height). A test of the chrome at Full scrolls
        // the hero just out of the view first, then lets the chrome decide
        public static IEnumerator PastTheHero(PoiCardSheetView sheet)
        {
            var header = sheet.Stack.HeaderView;
            float bottom = header != null ? header.HeroBottom() : float.NaN;
            var scroll = sheet.Stack.Scroll;
            float past = float.IsNaN(bottom) ? 0f : bottom;
            // - just past it, then a small move back up (a reader looking for the bottom area Hide While Scrolling slid away), the hero still away
            scroll.scrollOffset = new Vector2(0f, past + 40f);
            for (int frame = 0; frame < 20; frame++) yield return null;
            scroll.scrollOffset = new Vector2(0f, past + 10f);
            for (int frame = 0; frame < 20; frame++) yield return null;
            yield return Settle(0.3f);
        }

        // The part of the stack's viewport a finger reaches: the stack runs UNDER the floating header and strip since _3.3 S4a (a finger
        // there takes the sheet or a tab, not the stack), and stops at the bottom area while it shows and at the floating bar over its
        // foot. Where a test drags the stack or
        // taps a block, and what "in view" means for a tap target
        public static Rect ReachableStack(PoiCardSheetView sheet)
        {
            var view = sheet.Stack.Scroll.contentViewport.worldBound;
            float top = Mathf.Max(view.yMin, sheet.Stack.HeaderSlot.worldBound.yMax);
            var strip = sheet.Slots.Top;
            if (strip.resolvedStyle.display == DisplayStyle.Flex && !strip.ClassListContains(CardChromeView.TopHiddenClass))
                top = Mathf.Max(top, strip.worldBound.yMax);
            float bottom = view.yMax;
            if (!sheet.BottomArea.ClassListContains(CardChromeView.BottomHiddenClass))
            {
                bottom = Mathf.Min(bottom, sheet.BottomArea.worldBound.yMin);
                // - the Navigation Bar floats over the stack's foot, above the bottom area (its host holds the bar and the bump's room)
                var floating = sheet.Slots.Bottom;
                if (floating.ClassListContains(NavSlots.BottomBarClass) && floating.resolvedStyle.display == DisplayStyle.Flex)
                    bottom = Mathf.Min(bottom, floating.worldBound.yMin);
            }
            return Rect.MinMaxRect(view.xMin, top, view.xMax, Mathf.Max(top, bottom));
        }

        // The part of the stack a visitor SEES bare: ReachableStack below the chrome band while it shows (_3.3 P2: past the hero the band
        // behind the chrome row dissolves the blocks under it on purpose; a finger reaches through it -- it ignores the pointer -- an eye
        // does not). Where a test measures what a block looks like
        public static Rect VisibleStack(PoiCardSheetView sheet)
        {
            var reach = ReachableStack(sheet);
            var band = sheet.ChromeBand;
            if (band.resolvedStyle.display == DisplayStyle.None || band.resolvedStyle.opacity < 0.01f) return reach;
            float top = Mathf.Max(reach.yMin, band.worldBound.yMax);
            return Rect.MinMaxRect(reach.xMin, top, reach.xMax, Mathf.Max(top, reach.yMax));
        }

        // Scroll an element of the card's stack to the middle of ReachableStack and prove it is there AND still: ScrollTo alone brings it only
        // just into the viewport, which can leave it under the floating header or strip, or behind the bottom area (_3.3 S4a); and setting the
        // offset does not stop a fling that is still running -- a finger put on a moving stack is the stack's (it stops the fling), never the
        // block's. So it waits on the condition (three frames unmoved inside the reach), placing it again while the stack drifts
        public static IEnumerator IntoReach(PoiCardSheetView sheet, VisualElement e)
        {
            var scroll = sheet.Stack.Scroll;
            Rect last = default;
            int still = 0;
            for (int frame = 0; frame < 240 && still < 3; frame++)
            {
                var reach = ReachableStack(sheet);
                if (!reach.Contains(e.worldBound.center) || Mathf.Abs(e.worldBound.center.y - reach.center.y) > reach.height * 0.25f)
                    scroll.scrollOffset = new Vector2(0f, scroll.scrollOffset.y + e.worldBound.center.y - reach.center.y);
                yield return null;
                var now = e.worldBound;
                still = now == last && ReachableStack(sheet).Contains(now.center) ? still + 1 : 0;
                last = now;
            }
            Assert.IsTrue(ReachableStack(sheet).Contains(e.worldBound.center), "precondition: " + e.name + " is where a finger reaches: "
                + e.worldBound + " in " + ReachableStack(sheet));
            Assert.AreEqual(3, still, "precondition: " + e.name + " holds still before the finger (no fling left running)");
        }

        // Every open section held still before a render: the Drift clocks frozen at this moment, so a sliding divider stands where it is. The
        // Reveal needs no hold: it is a function of the row's place, so a still scroll is a still row (the stack held still: UntilStill)
        public static void HoldSectionsStill(PoiCardSheetView sheet)
        {
            double at = Time.realtimeSinceStartupAsDouble;
            foreach (var section in sheet.Stack.Sheets.All)
                section.Open.Clock = () => at;
        }

        // Wait until the stack stops moving (three frames unmoved): a released drag flings on, and a reading taken mid-fling is the
        // fling's, not the rest's -- the condition, not a number of seconds
        public static IEnumerator UntilStill(PoiCardSheetView sheet)
        {
            var scroll = sheet.Stack.Scroll;
            float last = float.NaN;
            int still = 0;
            for (int frame = 0; frame < 600 && still < 3; frame++)
            {
                yield return null;
                float now = scroll.scrollOffset.y;
                still = Mathf.Abs(now - last) < 0.01f ? still + 1 : 0;
                last = now;
            }
            Assert.AreEqual(3, still, "precondition: the stack comes to rest (offset " + scroll.scrollOffset.y.ToString("F1") + ")");
        }

        // Where a picture at the card's top can be read bare: under the top strip's foot (_3.3 S4a, LY2-38: the fade behind the floating
        // row over the hero's top) and, at Full, under the page's cut (DC-312: the head stands on paper, the cut's ramp ends under the strip),
        // or the element's own top when neither shows
        public static float UnderTheTopShade(VisualElement e)
        {
            float top = e.worldBound.yMin;
            foreach (string name in new[] { "poi-card-top-shade", "poi-card-chrome-band" })
            {
                var layer = e.panel.visualTree.Q(name);
                if (layer != null && layer.resolvedStyle.display == DisplayStyle.Flex && layer.resolvedStyle.opacity > 0f)
                    top = Mathf.Max(top, layer.worldBound.yMax);
            }
            return top;
        }

        // A real tap on an element of the card's stack, brought where a finger reaches first (IntoReach)
        public static IEnumerator TapInReach(PoiCardSheetView sheet, VisualElement e)
        {
            yield return IntoReach(sheet, e);
            yield return Tap(e.panel, e.worldBound.center);
        }

        // A real finger reads the card down until its hero has left the viewport (_3.3 P4.4a: the footer waits for the hero), then a small
        // move back up -- reading down hid the bottom area (Hide While Scrolling = down), a move up past ShowAfterTravel is the reader
        // looking for it -- with the hero still out of view. `dragStack` is the fixture's own real drag of the stack (dy: - = down the card)
        public static IEnumerator ReadPastTheHero(PoiCardSheetView sheet, System.Func<float, IEnumerator> dragStack)
        {
            var header = sheet.Stack.HeaderView;
            var scroll = sheet.Stack.Scroll;
            for (int i = 0; i < 10 && scroll.scrollOffset.y < header.HeroBottom() + 120f; i++) yield return dragStack(-120f);
            yield return dragStack(30f);
            Assert.IsFalse(HeroRule.InView(scroll.scrollOffset.y, header.HeroBottom()), "precondition: the hero scrolled away (offset "
                + scroll.scrollOffset.y + ", hero bottom " + header.HeroBottom() + ")");
        }

        // Wait until the sheet's height transition has finished (it animates for --ts-duration)
        // Since _3.3 P4.4b the sheet's ground between blocks is translucent glass: the live scene behind it (animated markers) shows through
        // and a render of the sheet never holds still. A measurement of the CARD puts a still backdrop behind it (where the camera feed
        // would be), once per card layer; it stays for the test's scene
        // ...and the card's own moving light (_3.3 P4.4c2: the glass lights and the rim light run on TsLight.Clock) stands at time 0
        public static void HoldTheWallStill(PoiCardSheetView sheet)
        {
            var light = sheet.Stack.Light;
            light.Clock = () => 0f;
            light.Tick();
            // - the guide's Live panels on the card (DC-150: each its own TsLight, the comet and the lights) stand at time 0 too
            sheet.Layer.panel?.visualTree.Query<TsPanel>().ForEach(p =>
            {
                if (p.Light == null) return;
                p.Light.Clock = () => 0f;
                p.Light.Tick();
            });
            // - the chosen place's guide (U-DC11) blinks at the screen's edge while the card is at Half: off for a still picture
            var world = Object.FindAnyObjectByType<WorldLayer>();
            if (world != null) { world.Chosen.HalfTop = () => null; world.Chosen.Clear(); }
            var root = sheet.Layer.parent;
            if (root == null || root.Q("test-still-backdrop") != null) return;
            var backdrop = new VisualElement { name = "test-still-backdrop", pickingMode = PickingMode.Ignore };
            backdrop.style.position = Position.Absolute;
            backdrop.style.left = 0; backdrop.style.top = 0; backdrop.style.right = 0; backdrop.style.bottom = 0;
            backdrop.style.backgroundColor = new Color(0.42f, 0.4f, 0.37f);
            root.Insert(0, backdrop);
        }

        // The language the old chip's one tap switched to: the wall's next language after the shown one (wrapping round)
        public static string NextLanguage(PoiCardSheetView sheet)
        {
            var choices = WallLanguageRule.Codes(sheet.Context?.Languages);
            Assert.GreaterOrEqual(choices.Count, 2, "precondition: the wall offers two languages to switch between");
            return choices[(choices.IndexOf(sheet.Context.Language) + 1) % choices.Count];
        }

        // Switch the card to its next language as the visitor's Settings page does (WP-113: the card has no settings of its own): the
        // profile keeps it and the open card shows again in it
        public static IEnumerator SwitchToNextLanguage(PoiCardSheetView sheet)
        {
            string next = NextLanguage(sheet);
            Assert.IsNotNull(AppProfile.Service, "precondition: the app's profile service");
            AppProfile.Service.Set(ProfileService.Lang, next, ProfileService.SettingsSource);
            yield return Settle();
            Assert.AreEqual(next, sheet.Context?.Language, "the profile's " + next + " switched the card");
        }

        // Wait until the card holds still, never longer than `cap` seconds (the fixed Settle time it replaced: never slower). Still = for four
        // frames in a row nothing of the card moved: the sheet's box, the stack's offset, every block slot's box and opacity, the chrome
        // slots, the bottom area, the Navigation Bar's slide, and no USS transition running on its panel (WatchTransitions). Clock-driven
        // loops that never end (the hero's pan, the card light, a section's drift) are not watched. At the cap it
        // goes on exactly as the fixed wait did and is counted (CapHits): failing there is a later decision, once the counts are known
        public static IEnumerator UntilSettled(PoiCardSheetView sheet, float cap = 0.45f)
        {
            WatchTransitions(sheet.Layer);
            float end = Time.realtimeSinceStartup + cap;
            string last = null;
            int still = 0;
            while (true)
            {
                yield return null;
                string now = MotionOf(sheet);
                still = now == last ? still + 1 : 0;
                last = now;
                if (still >= 3) yield break;
                if (Time.realtimeSinceStartup >= end)
                {
                    CountCapHit((TestContext.CurrentContext?.Test?.FullName ?? "?") + " (cap " + cap.ToString("F2") + " s): " + now);
                    yield break;
                }
            }
        }

        // What of the card can move, as one line (equal lines on consecutive frames = still)
        private static string MotionOf(PoiCardSheetView sheet)
        {
            var text = new System.Text.StringBuilder();
            void Box(VisualElement e)
            {
                if (e == null) return;
                var b = e.worldBound;
                text.Append(b.x.ToString("F1")).Append(',').Append(b.y.ToString("F1")).Append(',').Append(b.width.ToString("F1")).Append(',')
                    .Append(b.height.ToString("F1")).Append(',').Append(e.resolvedStyle.opacity.ToString("F2")).Append(';');
            }
            Box(sheet.Root);
            text.Append(sheet.Stack.Scroll.scrollOffset.y.ToString("F1")).Append('|');
            foreach (var slot in sheet.Stack.Scroll.contentContainer.Children()) Box(slot);
            Box(sheet.Slots.Top);
            Box(sheet.Slots.Bottom);
            Box(sheet.BottomArea);
            text.Append(sheet.ChromeBand.resolvedStyle.opacity.ToString("F2")).Append('|');
            if (sheet.Slots.Bar != null && sheet.Slots.Bar.Drawing.Sliding) text.Append("bar sliding ").Append(sheet.Slots.Bar.Drawing.Centre.ToString("F1")).Append('|');
            int running = RunningTransitions(sheet.Layer.panel);
            if (running > 0) text.Append(running).Append(" transitions|");
            return text.ToString();
        }

        // The USS transitions running on each watched panel: added on TransitionRunEvent, dropped on its end or cancel, or when the element
        // left the panel. Watched from the root, trickling down, so every element of the panel is heard
        private static readonly System.Collections.Generic.Dictionary<IPanel, System.Collections.Generic.HashSet<(VisualElement, string)>> Running = new();

        // Hear every USS transition of `onPanel`'s panel from now on (once per panel)
        public static void WatchTransitions(VisualElement onPanel)
        {
            var panel = onPanel?.panel;
            if (panel == null || Running.ContainsKey(panel)) return;
            foreach (var gone in Running.Keys.Where(p => p.visualTree == null || p.visualTree.panel == null).ToList()) Running.Remove(gone);
            var set = new System.Collections.Generic.HashSet<(VisualElement, string)>();
            Running[panel] = set;
            panel.visualTree.RegisterCallback<TransitionRunEvent>(e =>
            {
                foreach (var name in e.stylePropertyNames) set.Add(((VisualElement)e.target, name.ToString()));
            }, TrickleDown.TrickleDown);
            EventCallback<TransitionEndEvent> ended = e =>
            {
                foreach (var name in e.stylePropertyNames) set.Remove(((VisualElement)e.target, name.ToString()));
            };
            panel.visualTree.RegisterCallback(ended, TrickleDown.TrickleDown);
            panel.visualTree.RegisterCallback<TransitionCancelEvent>(e =>
            {
                foreach (var name in e.stylePropertyNames) set.Remove(((VisualElement)e.target, name.ToString()));
            }, TrickleDown.TrickleDown);
        }

        private static int RunningTransitions(IPanel panel)
        {
            if (panel == null || !Running.TryGetValue(panel, out var set)) return 0;
            set.RemoveWhere(t => t.Item1.panel != panel);
            return set.Count;
        }

        // The waits that reached their cap, and the shared walls reloaded for a leftover, in this run (FixedFrameForTheRun logs them)
        private static readonly System.Collections.Generic.List<string> CapHits = new();
        private static readonly System.Collections.Generic.List<string> Reloads = new();

        public static void CountCapHit(string where) => CapHits.Add(where);
        public static void CountReload(string why) => Reloads.Add(why);

        // One line each for the run's capped waits and reloads (then forgotten: the next run counts its own)
        public static void LogTheRunsWaits()
        {
            Debug.Log("[Waits] UntilSettled hit its cap " + CapHits.Count + " times" + (CapHits.Count > 0 ? ": " + string.Join(" || ", CapHits) : ""));
            if (Reloads.Count > 0) Debug.Log("[Waits] shared walls reloaded " + Reloads.Count + " times: " + string.Join(" || ", Reloads));
            CapHits.Clear();
            Reloads.Clear();
        }

        // A fixed real-time wait: a timer a test means (a tap window falling due, nothing happening for a while), or a site not yet on UntilSettled
        public static IEnumerator Settle(float seconds = 0.45f)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (Time.realtimeSinceStartup < end) yield return null;
            yield return EffectsDone();
        }

        // Until the effects kit plays nothing (a page zooming out of its preview, a sheet back into its strip), at most `cap` s more
        public static IEnumerator EffectsDone(float cap = 1f)
        {
            // - a page shown this frame starts its open once it is laid out (UiEffects.OpenFromOriginWhenLaidOut)
            yield return null;
            yield return null;
            float end = Time.realtimeSinceStartup + cap;
            while (UiEffects.Driver.Playing > 0 && Time.realtimeSinceStartup < end) yield return null;
        }

        // WCAG contrast of a text colour (alpha blended over its background) against that background
        public static float Contrast(Color text, Color background)
        {
            var blended = Color.Lerp(background, new Color(text.r, text.g, text.b, 1f), text.a);
            return UIAccessibility.ContrastRatio(blended, background);
        }

        // Pins the Editor's actual Game view resolution while it lives -- for the whole run, through FixedFrameForTheRun and
        // LivingRoomFixedFrameForTheRun (_3.1 [13-fix]): the shared PanelSettings
        // scales by "Scale With Screen Size" / "Match Width Or Height" (0.5), which blends BOTH axes from the real Game
        // view's own pixel size -- so an Editor whose Game view shrank or changed shape (a previous session's own screen
        // captures did this) silently reflows text wrapping and grid row breaks. That is a real layout bug this once
        // caused (Gallery_/QuickFacts_/Swatches_ failing on absolute grid positions), not environment noise. A
        // RenderTexture-backed panel would decouple layout from the Game view too, but PixelAt reads pixels via
        // ScreenCapture (the real Game view framebuffer), so redirecting the panel's render target breaks every
        // colour-reading test instead -- the fix must pin the real window, not move rendering off it. Unity exposes no
        // public API for this: GameViewSizes/GameViewSizeGroupType/GameViewSize/GameView are all internal to
        // UnityEditor.dll, so every step below goes through reflection. Dispose to restore the Editor's own selection.
        public sealed class FixedGameViewSize : System.IDisposable
        {
#if UNITY_EDITOR
            // One custom Game view size per frame, named by its size (a label shared by two sizes would select the wrong one)
            private static string SizeLabel(int width, int height) => "TileStories_TestFrame_" + width + "x" + height;

            // One pinned window: its own previous size index, restored on Dispose (_3.1 10A.2c.4 -- the old single-window
            // version left a second open Game view at whatever size the developer had it, which broke pixel tests just as
            // surely as no pin at all: SetUp now pins every one that exists when the run starts).
            private sealed class PinnedWindow
            {
                public UnityEditor.EditorWindow Window;
                public System.Reflection.PropertyInfo SelectedSizeIndexProperty;
                public int PreviousIndex;
            }

            private readonly System.Collections.Generic.List<PinnedWindow> _pinned = new();

            public FixedGameViewSize(int width = 390, int height = 844)
            {
                var gameViewSizesType = System.Type.GetType("UnityEditor.GameViewSizes,UnityEditor");
                var singletonType = typeof(UnityEditor.ScriptableSingleton<>).MakeGenericType(gameViewSizesType);
                object gameViewSizes = singletonType.GetProperty("instance").GetValue(null, null);
                object currentGroupType = gameViewSizesType.GetProperty("currentGroupType").GetValue(gameViewSizes, null);
                object group = gameViewSizesType.GetMethod("GetGroup").Invoke(gameViewSizes, new[] { currentGroupType });
                var groupType = group.GetType();

                var gameViews = Resources.FindObjectsOfTypeAll(typeof(UnityEditor.EditorWindow))
                    .Where(w => w.GetType().Name == "GameView")
                    .Cast<UnityEditor.EditorWindow>()
                    .ToList();
                Assert.IsNotEmpty(gameViews, "an open Game view (docked or floating) to pin its resolution");

                string label = SizeLabel(width, height);
                int existing = FindSize(group, label);
                if (existing < 0)
                {
                    var sizeType = System.Type.GetType("UnityEditor.GameViewSize,UnityEditor");
                    object fixedResolution = System.Type.GetType("UnityEditor.GameViewSizeType,UnityEditor")
                        .GetField("FixedResolution").GetValue(null);
                    var ctor = sizeType.GetConstructor(new[] { fixedResolution.GetType(), typeof(int), typeof(int), typeof(string) });
                    object size = ctor.Invoke(new object[] { fixedResolution, width, height, label });
                    groupType.GetMethod("AddCustomSize").Invoke(group, new[] { size });
                    existing = FindSize(group, label);
                }
                Assert.GreaterOrEqual(existing, 0, "the fixed test size was added to the current Game view size group");

                foreach (var gameView in gameViews)
                {
                    try
                    {
                        var property = gameView.GetType().GetProperty("selectedSizeIndex",
                            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
                        int previous = (int)property.GetValue(gameView, null);
                        property.SetValue(gameView, existing, null);
                        gameView.Repaint();
                        _pinned.Add(new PinnedWindow { Window = gameView, SelectedSizeIndexProperty = property, PreviousIndex = previous });
                        TestRunRecorder.Write(TestRunRecorder.GameViewSize, "pinned " + label + " (index " + previous + " -> " + existing + ")");
                    }
                    catch (System.Exception e)
                    {
                        Assert.Fail($"FixedFrameForTheRun could not pin Game view '{gameView.titleContent.text}' to {width}x{height}: {e.Message}");
                    }
                }
            }

            private static int FindSize(object group, string label)
            {
                var displayTexts = (string[])group.GetType().GetMethod("GetDisplayTexts").Invoke(group, null);
                for (int i = 0; i < displayTexts.Length; i++)
                {
                    string text = displayTexts[i];
                    int paren = text.IndexOf(" (");
                    if (paren >= 0) text = text.Substring(0, paren);
                    if (text == label) return i;
                }
                return -1;
            }

            public void Dispose()
            {
                foreach (var pinned in _pinned)
                {
                    if (pinned.Window == null) continue; // a window closed mid-run: nothing left to restore
                    pinned.SelectedSizeIndexProperty.SetValue(pinned.Window, pinned.PreviousIndex, null);
                    pinned.Window.Repaint();
                    TestRunRecorder.Write(TestRunRecorder.GameViewSize, "restored index " + pinned.PreviousIndex);
                }
                _pinned.Clear();
            }
#else
            public FixedGameViewSize(int width = 390, int height = 844) { }
            public void Dispose() { }
#endif
        }
    }
}
