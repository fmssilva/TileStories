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
    // Real pointer input for scene tests: pointer events sent to the panel.
    // The panel picks the element under the point as a finger's events would; a drag is spread over frames so the sheet measures a real speed.
    // Also the card's settle waits, contrast reads and the pinned Game view size.
    public static class CardTestInput
    {
        public static Vector2 ScreenPointOf(VisualElement e)
        {
            var panelSize = e.panel.visualTree.layout.size;
            var c = e.worldBound.center;
            return new Vector2(c.x * Screen.width / panelSize.x, Screen.height - c.y * Screen.height / panelSize.y);
        }

        private const float SlowDragFrameSeconds = 0.1f;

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

        public static IEnumerator CtrlWheel(IPanel panel, Vector2 at, float notches, int frames = 1)
        {
            for (int i = 0; i < frames; i++)
            {
                var e = new Event { type = EventType.ScrollWheel, mousePosition = at, delta = new Vector2(0f, notches / frames), modifiers = EventModifiers.Control };
                using (var evt = WheelEvent.GetPooled(e)) panel.visualTree.SendEvent(evt);
                yield return null;
            }
        }

        public static IEnumerator Tap(IPanel panel, Vector2 position)
        {
            Send(panel, EventType.MouseDown, position);
            yield return null;
            Send(panel, EventType.MouseUp, position);
            yield return null;
        }

        public static IEnumerator Hold(IPanel panel, Vector2 position, float seconds, System.Func<bool> until = null)
        {
            Send(panel, EventType.MouseDown, position);
            yield return new WaitForSeconds(seconds);
            for (float end = Time.realtimeSinceStartup + 3f; until != null && !until() && Time.realtimeSinceStartup < end;) yield return null;
            Send(panel, EventType.MouseUp, position);
            yield return null;
        }

        public static IEnumerator TapInView(ScrollView scroll, VisualElement target)
        {
            scroll.ScrollTo(target);
            yield return Settle(0.15f);
            Rect visible = scroll.contentViewport.worldBound;
            Assert.IsTrue(visible.Contains(target.worldBound.center),
                "precondition: " + target.name + " is inside the visible part of the card: " + target.worldBound + " in " + visible);
            yield return Tap(target.panel, target.worldBound.center);
        }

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

        public static Color FaceGround(VisualElement element)
        {
            var volume = element.hierarchy.Children().OfType<TsVolume>().FirstOrDefault();
            return volume != null && volume.FaceColour.a > 0f ? volume.Composite : EffectiveBackground(element);
        }

        public static Color EffectiveBackground(VisualElement element)
        {
            var chain = new System.Collections.Generic.List<Color>();
            for (var e = element; e != null; e = e.parent)
            {
                var volume = e.hierarchy.Children().OfType<TsVolume>().FirstOrDefault();
                var c = volume != null && volume.FaceColour.a > 0f && volume.resolvedStyle.display != DisplayStyle.None ? volume.Composite : e.resolvedStyle.backgroundColor;
                chain.Add(c);
                if (c.a >= 0.999f) break;
            }
            Color result = Color.black;
            for (int i = chain.Count - 1; i >= 0; i--)
                result = Color.Lerp(result, new Color(chain[i].r, chain[i].g, chain[i].b, 1f), chain[i].a);
            return result;
        }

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

        public static string BackgroundPictureName(VisualElement element)
        {
            var bg = element.resolvedStyle.backgroundImage;
            return bg.sprite != null ? bg.sprite.name : bg.texture != null ? bg.texture.name : null;
        }

        public static string RingPicture(TsRingMark ring) =>
            "Ring" + string.Concat(System.Array.ConvertAll(ring.Line.Split('_'), w => char.ToUpperInvariant(w[0]) + w.Substring(1)));

        public static string TokenFiles() =>
            System.IO.File.ReadAllText(FrameworkPaths.CardTokensUss) + "\n" +
            System.IO.File.ReadAllText(FrameworkPaths.ThemeDefaultUss);

        public static float TokenPx(string token)
        {
            var match = System.Text.RegularExpressions.Regex.Match(TokenFiles(), token + @":\s*([0-9.]+)(px)?\s*;");
            Assert.IsTrue(match.Success, token + " is defined in CardTokens.uss or the theme");
            float value = float.Parse(match.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
            Assert.Greater(value, 0f, token);
            return value;
        }

        public static bool IsShown(VisualElement element, VisualElement root)
        {
            for (var e = element; e != null; e = e.parent)
            {
                if (e.resolvedStyle.display == DisplayStyle.None) return false;
                if (e == root) return true;
            }
            return false;
        }

        public static bool IsSeen(VisualElement element, VisualElement root) =>
            IsShown(element, root) && element.resolvedStyle.visibility == Visibility.Visible;

        public static VisualElement ChapterStart(VisualElement slot)
        {
            var sheet = slot.parent;
            if (sheet == null || !sheet.ClassListContains(SectionSheets.SheetClass)) return slot;
            var first = sheet.Children().FirstOrDefault(c => c.ClassListContains("card-block-slot") && c.resolvedStyle.display == DisplayStyle.Flex);
            return first == slot ? sheet : slot;
        }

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
            float inset = LandingInsetOf(scroll);
            var tops = slots.Select(s => s == null || !IsShown(s, scroll.contentContainer) ? float.PositiveInfinity
                : ChapterStart(s).worldBound.yMin - viewport.yMin + offset - inset).ToList();
            return NavScrollRule.CurrentSection(tops, offset, scroll.contentContainer.layout.height, scroll.contentViewport.layout.height);
        }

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

        public static void MouseDown(IPanel panel, Vector2 position) => Send(panel, EventType.MouseDown, position);
        public static void MouseUp(IPanel panel, Vector2 position) => Send(panel, EventType.MouseUp, position);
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

        public static IEnumerator PastTheHero(PoiCardSheetView sheet)
        {
            var header = sheet.Stack.HeaderView;
            float bottom = header != null ? header.HeroBottom() : float.NaN;
            var scroll = sheet.Stack.Scroll;
            float past = float.IsNaN(bottom) ? 0f : bottom;
            scroll.scrollOffset = new Vector2(0f, past + 40f);
            for (int frame = 0; frame < 20; frame++) yield return null;
            scroll.scrollOffset = new Vector2(0f, past + 10f);
            for (int frame = 0; frame < 20; frame++) yield return null;
            yield return Settle(0.3f);
        }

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
                var floating = sheet.Slots.Bottom;
                if (floating.ClassListContains(NavSlots.BottomBarClass) && floating.resolvedStyle.display == DisplayStyle.Flex)
                    bottom = Mathf.Min(bottom, floating.worldBound.yMin);
            }
            return Rect.MinMaxRect(view.xMin, top, view.xMax, Mathf.Max(top, bottom));
        }

        public static Rect VisibleStack(PoiCardSheetView sheet)
        {
            var reach = ReachableStack(sheet);
            var head = sheet.Head;
            float foot = sheet.HeadFoot();
            if (head.resolvedStyle.display == DisplayStyle.None || head.resolvedStyle.opacity < 0.01f || float.IsNaN(foot)) return reach;
            float top = Mathf.Max(reach.yMin, sheet.Root.worldBound.yMin + foot);
            return Rect.MinMaxRect(reach.xMin, top, reach.xMax, Mathf.Max(top, reach.yMax));
        }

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

        public static void HoldSectionsStill(PoiCardSheetView sheet)
        {
            double at = Time.realtimeSinceStartupAsDouble;
            foreach (var section in sheet.Stack.Sheets.All)
                section.Open.Clock = () => at;
        }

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

        public static float UnderTheTopShade(VisualElement e)
        {
            float top = e.worldBound.yMin;
            var band = e.panel.visualTree.Q<TsTopBar>(CardFlowHeader.Block)?.TopBand;
            if (band == null || band.resolvedStyle.display != DisplayStyle.Flex || band.resolvedStyle.opacity <= 0f) return top;
            return Mathf.Max(top, band.worldBound.yMax);
        }

        public static IEnumerator TapInReach(PoiCardSheetView sheet, VisualElement e)
        {
            yield return IntoReach(sheet, e);
            yield return Tap(e.panel, e.worldBound.center);
        }

        public static IEnumerator ReadPastTheHero(PoiCardSheetView sheet, System.Func<float, IEnumerator> dragStack)
        {
            var header = sheet.Stack.HeaderView;
            var scroll = sheet.Stack.Scroll;
            for (int i = 0; i < 10 && scroll.scrollOffset.y < header.HeroBottom() + 120f; i++) yield return dragStack(-120f);
            yield return dragStack(30f);
            Assert.IsFalse(HeroRule.InView(scroll.scrollOffset.y, header.HeroBottom()), "precondition: the hero scrolled away (offset "
                + scroll.scrollOffset.y + ", hero bottom " + header.HeroBottom() + ", stop " + sheet.Stop + ", the finger starts on " + PickedAt(sheet) + ", content " + scroll.contentContainer.layout.height + ", view " + scroll.contentViewport.layout.height + ")");
        }

        private static string PickedAt(PoiCardSheetView sheet)
        {
            var at = ReachableStack(sheet);
            var parts = new System.Collections.Generic.List<string>();
            for (var e = sheet.Stack.Scroll.panel.Pick(new Vector2(at.center.x, at.yMax - Mathf.Min(20f, at.height * 0.5f))); e != null && parts.Count < 6; e = e.parent)
                parts.Add(e.name.Length > 0 ? e.name : e.GetClasses().FirstOrDefault());
            return string.Join(" < ", parts) + " (reach " + at + ")";
        }

        public static void HoldTheWallStill(PoiCardSheetView sheet)
        {
            var light = sheet.Stack.Light;
            light.Clock = () => 0f;
            light.Tick();
            sheet.Layer.panel?.visualTree.Query<TsPanel>().ForEach(p =>
            {
                if (p.Light == null) return;
                p.Light.Clock = () => 0f;
                p.Light.Tick();
            });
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

        public static string NextLanguage(PoiCardSheetView sheet)
        {
            var choices = WallLanguageRule.Codes(sheet.Context?.Languages);
            Assert.GreaterOrEqual(choices.Count, 2, "precondition: the wall offers two languages to switch between");
            return choices[(choices.IndexOf(sheet.Context.Language) + 1) % choices.Count];
        }

        public static IEnumerator SwitchToNextLanguage(PoiCardSheetView sheet)
        {
            string next = NextLanguage(sheet);
            Assert.IsNotNull(AppProfile.Service, "precondition: the app's profile service");
            AppProfile.Service.Set(ProfileService.Lang, next, ProfileService.SettingsSource);
            yield return Settle();
            Assert.AreEqual(next, sheet.Context?.Language, "the profile's " + next + " switched the card");
        }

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
            text.Append(sheet.Head.resolvedStyle.opacity.ToString("F2")).Append('|');
            if (sheet.Slots.Bar != null && sheet.Slots.Bar.Drawing.Sliding) text.Append("bar sliding ").Append(sheet.Slots.Bar.Drawing.Centre.ToString("F1")).Append('|');
            int running = RunningTransitions(sheet.Layer.panel);
            if (running > 0) text.Append(running).Append(" transitions|");
            return text.ToString();
        }

        private static readonly System.Collections.Generic.Dictionary<IPanel, System.Collections.Generic.HashSet<(VisualElement, string)>> Running = new();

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

        private static readonly System.Collections.Generic.List<string> CapHits = new();
        private static readonly System.Collections.Generic.List<string> Reloads = new();

        public static void CountCapHit(string where) => CapHits.Add(where);
        public static void CountReload(string why) => Reloads.Add(why);

        public static void LogTheRunsWaits()
        {
            Debug.Log("[Waits] UntilSettled hit its cap " + CapHits.Count + " times" + (CapHits.Count > 0 ? ": " + string.Join(" || ", CapHits) : ""));
            if (Reloads.Count > 0) Debug.Log("[Waits] shared walls reloaded " + Reloads.Count + " times: " + string.Join(" || ", Reloads));
            CapHits.Clear();
            Reloads.Clear();
        }

        public static IEnumerator Settle(float seconds = 0.45f)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (Time.realtimeSinceStartup < end) yield return null;
            yield return EffectsDone();
        }

        public static IEnumerator EffectsDone(float cap = 1f)
        {
            yield return null;
            yield return null;
            float end = Time.realtimeSinceStartup + cap;
            while (UiEffects.Driver.Playing > 0 && Time.realtimeSinceStartup < end) yield return null;
        }

        public static float Contrast(Color text, Color background)
        {
            var blended = Color.Lerp(background, new Color(text.r, text.g, text.b, 1f), text.a);
            return UIAccessibility.ContrastRatio(blended, background);
        }

        public sealed class FixedGameViewSize : System.IDisposable
        {
#if UNITY_EDITOR
            private static string SizeLabel(int width, int height) => "TileStories_TestFrame_" + width + "x" + height;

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
                    if (pinned.Window == null) continue;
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
