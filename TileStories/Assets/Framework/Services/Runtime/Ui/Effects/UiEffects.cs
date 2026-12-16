using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The one call a screen makes to play an effect by role.
    // The role resolves to a preset (EffectRoleRule: the part's own pick, else the style the element sits under), MotionRule decides its
    // form (Reduce Motion, Calm, Cuts: ThemeController's), the theme the element sits under gives its tokens (UiMotion.TokenReader), and
    // the Driver plays it. A play that interrupts another in the Motion slot starts from where that one stood (no jump), and only the
    // newer one's done fires. The style's picks are the theme's (ThemeStyle.effects, App > 1.2.9) over the Framework's defaults. Press
    // = the press role's motion + the tap cue through the style's sound and haptic roles (Feedback); UiMotion and every screen play
    // through here. The Celebrate family plays CelebrateEffect (MD-624).
    public static class UiEffects
    {
        // The player (tests inject one on their own clock) and the library (the Framework's until a wall's lands)
        public static UiEffectDriver Driver { get; set; } = new UiEffectDriver();
        // The library with the theme's per-style picks, built on first use; null = rebuild from the theme (after an App tab edit)
        public static EffectLibrary Library { get => _library ??= FromTheme(ThemeController.Load(ThemeController.DefaultThemeKey)); set => _library = value; }
        private static EffectLibrary _library;

        // The library of the theme `el` sits under: the app's (Library) for the default theme, else that theme's own picks (C2-14)
        public static EffectLibrary LibraryFor(VisualElement el)
        {
            var theme = el != null ? ThemeController.AssetFor(el) : null;
            if (theme == null || theme.Key == ThemeController.DefaultThemeKey) return Library;
            if (!ByTheme.TryGetValue(theme.Key, out var library)) ByTheme[theme.Key] = library = FromTheme(theme);
            return library;
        }

        private static readonly Dictionary<string, EffectLibrary> ByTheme = new();

        // The Framework's library with `theme`'s per-style effect picks over its defaults
        public static EffectLibrary FromTheme(ThemeAsset theme) => theme == null
            ? EffectLibraryDefaults.Shared
            : EffectLibraryDefaults.WithStyles(EffectLibraryDefaults.Shared,
                theme.Styles.SelectMany(st => (st.effects ?? new List<ThemeEffectRole>()).Select(e => (st.key, e.role, e.preset))));

        // How many frames a page just shown may take to get its rectangle before it simply shows
        private const int LayoutTries = 10;

        // Play motion `role` on `el` (pick = the part's own preset; index = its place in a row; pivot = where it scales and turns)
        public static EffectHandle Play(VisualElement el, string role, string pick = null, int index = 0, Vector2? pivot = null, Action done = null,
            EffectForm? floor = null)
        {
            if (el == null) throw new ArgumentNullException(nameof(el));
            var preset = Resolve(el, role, pick).Motion;
            if (preset.Family == MotionFamily.Celebrate) return CelebrateEffect.Play(el, preset.Key, Floor(FormOf(el, preset), floor), done);
            if (preset.Keyframes.Count == 0)
                throw new ArgumentException("effects: " + preset.Name + " is played by its own call (OpenFromOrigin, Turn, Parallax), not Play");
            var form = Floor(FormOf(el, preset), floor);
            var token = UiMotion.TokenReader(el);
            double duration = DurationOf(preset.DurationToken, form, token);
            double delay = form == MotionForm.Play && preset.StaggerToken != ""
                ? EnterExitPresetRule.Seconds(token(preset.StaggerToken)) * Math.Min(EnterExitPresetRule.StaggerCap, Math.Max(0, index))
                : 0;
            string ease = EaseOf(preset.EaseToken, token);
            double distance = preset.DistanceToken != "" ? ThemeTableRule.Leading(token(preset.DistanceToken)) : 0;
            double tilt = preset.TiltToken != "" ? ThemeTableRule.Leading(token(preset.TiltToken)) : 1;
            var slot = SlotOf(preset.Family);
            var size = el.layout;
            Func<double, EffectPose> pose = t => EffectCurveRule.Sample(preset, form, t, ease, distance,
                float.IsNaN(size.width) ? 0 : size.width, float.IsNaN(size.height) ? 0 : size.height, tilt, index);
            // - an interrupted presence play: the new one starts where the old one stood
            var was = Driver.HandleOf(el, slot);
            if (was != null && slot == EffectSlot.Motion)
            {
                var from = was.Current;
                var to = pose;
                pose = t => Mix(from, to(t), t);
            }
            return Driver.Play(el, slot, duration, delay, pose, done: done, pivot: pivot ?? (preset.AtAnchor ? new Vector2(0.5f, 1f) : (Vector2?)null));
        }

        public static EffectHandle Leave(VisualElement el, string role, string pick = null, Vector2? pivot = null, Action done = null)
        {
            if (el == null) throw new ArgumentNullException(nameof(el));
            var preset = Resolve(el, role, pick).Motion;
            if (preset.Keyframes.Count == 0)
                throw new ArgumentException("effects: " + preset.Name + " is played by its own call (OpenFromOrigin, Turn, Parallax), not Leave");
            var form = FormOf(el, preset);
            var token = UiMotion.TokenReader(el);
            double duration = DurationOf(preset.DurationToken, form, token);
            string ease = EaseOf(preset.EaseToken, token);
            double distance = preset.DistanceToken != "" ? ThemeTableRule.Leading(token(preset.DistanceToken)) : 0;
            double tilt = preset.TiltToken != "" ? ThemeTableRule.Leading(token(preset.TiltToken)) : 1;
            var size = el.layout;
            float w = float.IsNaN(size.width) ? 0 : size.width, h = float.IsNaN(size.height) ? 0 : size.height;
            return Driver.Play(el, SlotOf(preset.Family), duration, 0, t => EffectCurveRule.Sample(preset, form, 1 - t, ease, distance, w, h, tilt, 0),
                done: done, pivot: pivot ?? (preset.AtAnchor ? new Vector2(0.5f, 1f) : (Vector2?)null));
        }

        // An entrance (the content role unless one is named); pivot = its anchor for a preset that grows from it
        public static EffectHandle Enter(VisualElement el, string role = EffectRoles.EnterContent, string pick = null, int index = 0,
            Vector2? pivot = null, Action done = null) => Play(el, role, pick, index, pivot, done);

        // An exit, then the element leaves its parent (done replaces the removal)
        public static EffectHandle Exit(VisualElement el, string pick = null, Action done = null, EffectForm? floor = null, Vector2? pivot = null) =>
            Play(el, EffectRoles.Exit, pick, pivot: pivot, done: done ?? (() => { Driver.Forget(el); el.RemoveFromHierarchy(); }), floor: floor);

        // A press on `el` (a button, its disc): the style's press motion, then the tap cue through its sound and haptic roles
        // (sound = false: the motion only, when the owner plays its own cue)
        public static EffectHandle Press(VisualElement el, bool sound = true)
        {
            var h = Play(el, EffectRoles.Press);
            if (sound) Feedback(el, UiCueRule.Tap);
            return h;
        }

        // An attention cue on `el` (Shine, Wiggle); Reduce Motion holds it still
        public static EffectHandle Attention(VisualElement el, string pick = null, Action done = null) => Play(el, EffectRoles.Attention, pick, done: done);

        // Open `page` out of `origin` (both laid out; page = the full screen it ends on), clipped by one absolute clip box
        public static EffectHandle OpenFromOrigin(VisualElement page, VisualElement origin, string pick = null, Action done = null) =>
            Zoom(page, origin, true, true, pick, done);

        // Open `page` out of `origin` once the page is laid out (a page just shown or added: its rectangle is known after its first
        // layout); hidden until then. No origin on a panel: the panel-enter role instead
        public static void OpenFromOriginWhenLaidOut(VisualElement page, VisualElement origin, string pick = null, Action done = null)
        {
            if (page == null) throw new ArgumentNullException(nameof(page));
            if (origin == null || origin.panel == null)
            {
                Play(page, EffectRoles.EnterPanel, done: done);
                return;
            }
            page.visible = false;
            bool started = false;
            EventCallback<GeometryChangedEvent> laid = null;
            bool LaidOut() => page.panel != null && page.worldBound.width > 0 && !float.IsNaN(page.worldBound.width);
            void Start(bool open)
            {
                if (started) return;
                started = true;
                page.UnregisterCallback(laid);
                page.visible = true;
                if (open && origin.panel != null) OpenFromOrigin(page, origin, pick, done);
                else done?.Invoke();
            }
            // - a page whose rectangle did not change (shown again in place) sends no geometry event: each next frame checks, a few times
            void Check(int tries)
            {
                if (started) return;
                if (LaidOut()) Start(true);
                else if (tries < LayoutTries) page.schedule.Execute(() => Check(tries + 1)).ExecuteLater(1);
                else Start(false);
            }
            laid = _ => { if (LaidOut()) Start(true); };
            page.RegisterCallback(laid);
            page.schedule.Execute(() => Check(0)).ExecuteLater(1);
        }

        // Close `page` back into `target` (seen = it is on the screen; else the page shrinks a little and fades)
        public static EffectHandle CloseToOrigin(VisualElement page, VisualElement target, bool seen = true, string pick = null, Action done = null) =>
            Zoom(page, target, false, seen, pick, done);

        // Turn a carousel: `leaving` goes, `coming` arrives (dir +1 next, -1 back); done once both are at their end
        public static EffectHandle Turn(VisualElement leaving, VisualElement coming, int dir = 1, string pick = null, Action done = null)
        {
            var preset = Resolve(coming, EffectRoles.CarouselTurn, pick).Motion;
            var form = FormOf(coming, preset);
            var token = UiMotion.TokenReader(coming);
            double duration = DurationOf(preset.DurationToken, form, token);
            string ease = EaseOf(preset.EaseToken, token);
            float width = coming.parent != null && !float.IsNaN(coming.parent.layout.width) ? coming.parent.layout.width : coming.layout.width;
            Driver.Play(leaving, EffectSlot.Motion, duration, 0, t => CarouselTurnRule.At(preset.Key, form, t, ease, width, dir).leaving);
            return Driver.Play(coming, EffectSlot.Motion, duration, 0, t => CarouselTurnRule.At(preset.Key, form, t, ease, width, dir).coming, done: done);
        }

        // Move `picture` with `scroll` by its Parallax preset (room = how far it overhangs its frame); returns the unbind
        public static Action Parallax(VisualElement picture, ScrollView scroll, float room, string pick = null)
        {
            var preset = Resolve(picture, EffectRoles.Parallax, pick).Motion;
            void Apply(float offset)
            {
                var form = FormOf(picture, preset);
                picture.style.translate = new Translate(0f, (float)ParallaxRule.Offset(offset, preset.Factor, room, form));
            }
            Action<float> changed = Apply;
            scroll.verticalScroller.valueChanged += changed;
            Apply(scroll.scrollOffset.y);
            return () =>
            {
                scroll.verticalScroller.valueChanged -= changed;
                picture.style.translate = StyleKeyword.Null;
            };
        }

        // A UI cue's sound and haptic now (UiCueRule's ids: tap, open, found, collect, wrong, page)
        public static UiCuePlay Feedback(string cue) => Feedback(null, cue);

        // The same through the style `el` sits under: tap, open and found play its sound and haptic roles (EffectRoles.CueRoles); the
        // domain cues (collect, wrong, page) their own
        public static UiCuePlay Feedback(VisualElement el, string cue)
        {
            var (soundRole, hapticRole) = EffectRoles.CueRoles(cue);
            if (soundRole == null) return UiCueService.Play(cue);
            string style = el != null ? StyleOf(el) : (ThemeController.StyleShown != "" ? ThemeController.StyleShown : EffectLibraryDefaults.Glass);
            var sound = EffectRoleRule.Resolve(LibraryFor(el), style, soundRole).Sound;
            var haptic = EffectRoleRule.Resolve(LibraryFor(el), style, hapticRole).Haptic;
            return UiCueService.Play(cue, sound.Clip, haptic.Kind);
        }

        // The role's preset for the style `el` sits under
        public static EffectPick Resolve(VisualElement el, string role, string pick = null) =>
            EffectRoleRule.Resolve(LibraryFor(el), StyleOf(el), role, pick);

        // The style `el` sits under (its nearest ts-style-* class), else the app's
        public static string StyleOf(VisualElement el)
        {
            string style = ThemeController.StyleOf(el);
            if (style != "") return style;
            return ThemeController.StyleShown != "" ? ThemeController.StyleShown : EffectLibraryDefaults.Glass;
        }

        // What a preset does now under the app's motion (Reduce Motion, Calm, Cuts)
        public static MotionForm FormOf(VisualElement el, MotionPreset preset) =>
            EffectRoleRule.FormOf(preset, UiMotion.MotionNow(), ThemeController.ReduceCut ? ReducedTransition.Cut : ReducedTransition.Fade);

        // A look's floor (its gate's form) may only quieten a form: Still holds it, Reduced turns a play into the reduced transition
        public static MotionForm Floor(MotionForm form, EffectForm? floor)
        {
            if (floor == EffectForm.Still) return MotionForm.Still;
            if (floor == EffectForm.Reduced && form == MotionForm.Play) return ThemeController.ReduceCut ? MotionForm.Cut : MotionForm.Fade;
            return form;
        }

        // Back to a fresh domain (StaticState.ResetAll)
        public static void ResetStaticState()
        {
            Driver = new UiEffectDriver();
            _library = null;
            ByTheme.Clear();
        }

        private static EffectHandle Zoom(VisualElement page, VisualElement anchor, bool opening, bool seen, string pick, Action done)
        {
            if (page == null) throw new ArgumentNullException(nameof(page));
            var preset = Resolve(page, EffectRoles.Page, pick).Motion;
            var form = FormOf(page, preset);
            var token = UiMotion.TokenReader(page);
            var full = RectOf(page.worldBound);
            // - a page still in an earlier open's or close's box: that play stops, the page back in its place, its full rect the box's
            if (page.parent?.userData is ClipBox earlier)
            {
                full = earlier.Full;
                Driver.Cancel(earlier.Root, EffectSlot.Motion);
            }
            var at = anchor != null ? RectOf(anchor.worldBound) : new EffectRect(0, 0, 0, 0);
            double radius = anchor != null ? anchor.resolvedStyle.borderTopLeftRadius : 0;
            var plan = opening
                ? OriginZoomRule.Open(at, full, radius, form, preset.Factor)
                : OriginZoomRule.Close(at, seen && anchor != null, full, radius, form);
            double duration = DurationOf(plan.DurationToken, MotionForm.Play, token);
            var box = ClipBox.Around(page, Driver, full);
            return Driver.Play(box.Root, EffectSlot.Motion, duration, 0,
                t =>
                {
                    var z = OriginZoomRule.At(plan, t);
                    return new EffectPose(z.Opacity, z.X, z.Y, z.Scale, z.Scale, 0);
                },
                extra: t => box.Clip(OriginZoomRule.At(plan, t), plan.Full),
                finish: box.Release, done: done, pivot: Vector2.zero);
        }

        private static EffectRect RectOf(Rect r) => new EffectRect(r.x, r.y, r.width, r.height);

        private static EffectSlot SlotOf(MotionFamily f) =>
            f == MotionFamily.Press ? EffectSlot.Press : f == MotionFamily.Attention ? EffectSlot.Attention : EffectSlot.Motion;

        // A duration token's seconds in a form: Play its own, Fade and Hold the fade's, Cut / Still / Off none
        private static double DurationOf(string durationToken, MotionForm form, Func<string, string> token)
        {
            switch (form)
            {
                case MotionForm.Play: return durationToken != "" ? EnterExitPresetRule.Seconds(token(durationToken)) : 0;
                case MotionForm.Fade:
                case MotionForm.Hold: return EnterExitPresetRule.Seconds(token(EnterExitPresetRule.FadeDuration));
                default: return 0;
            }
        }

        // An ease token's curve name; a plain curve name ("out-cubic") is itself
        private static string EaseOf(string easeToken, Func<string, string> token) =>
            easeToken.StartsWith("--") ? token(easeToken) : easeToken;

        private static EffectPose Mix(EffectPose a, EffectPose b, double u) => new EffectPose(
            EffectCurveRule.Lerp(a.Opacity, b.Opacity, u), EffectCurveRule.Lerp(a.X, b.X, u), EffectCurveRule.Lerp(a.Y, b.Y, u),
            EffectCurveRule.Lerp(a.ScaleX, b.ScaleX, u), EffectCurveRule.Lerp(a.ScaleY, b.ScaleY, u), EffectCurveRule.Lerp(a.RotateDeg, b.RotateDeg, u));

        // The open's one absolute clip box: wraps the page while it plays (the page keeps its full size inside, the box's height and
        // corners clip it), then hands the page back to its place
        private sealed class ClipBox
        {
            public const string ClassName = "ts-fx-clip";
            public VisualElement Root;
            // the page's full rectangle on the panel when the box was made
            public EffectRect Full;
            private VisualElement _page;
            private VisualElement _parent;
            private int _index;
            private UiEffectDriver _driver;
            // the page's own inline size before the box fixed it
            private StyleLength _width;
            private StyleLength _height;

            public static ClipBox Around(VisualElement page, UiEffectDriver driver, EffectRect full)
            {
                var b = new ClipBox { _page = page, _parent = page.parent, Root = new VisualElement(), _driver = driver, Full = full };
                b.Root.userData = b;
                b.Root.AddToClassList(ClassName);
                b.Root.pickingMode = PickingMode.Ignore;
                // - placed on the page's full rectangle, in its parent's padding box (an absolute child's frame)
                var origin = b._parent != null
                    ? new Vector2(b._parent.worldBound.x + b._parent.resolvedStyle.borderLeftWidth, b._parent.worldBound.y + b._parent.resolvedStyle.borderTopWidth)
                    : Vector2.zero;
                var r = new Rect((float)full.L - origin.x, (float)full.T - origin.y, (float)full.W, (float)full.H);
                b.Root.style.position = Position.Absolute;
                b.Root.style.left = r.x;
                b.Root.style.top = r.y;
                b.Root.style.width = r.width;
                b.Root.style.height = r.height;
                b.Root.style.overflow = Overflow.Hidden;
                if (b._parent != null)
                {
                    // - the hierarchy's own index (a parent with a content container, a sheet's surface, holds the page outside it)
                    b._index = b._parent.hierarchy.IndexOf(page);
                    b._parent.hierarchy.Insert(b._index, b.Root);
                }
                b._width = page.style.width;
                b._height = page.style.height;
                page.style.width = r.width;
                page.style.height = r.height;
                b.Root.Add(page);
                return b;
            }

            // The box's height and corners at a pose (local px, before its scale)
            public void Clip(OriginZoomPose z, EffectRect full)
            {
                Root.style.height = (float)Math.Max(0, full.H - z.ClipBottom);
                var radius = new StyleLength((float)z.Radius);
                Root.style.borderTopLeftRadius = radius;
                Root.style.borderTopRightRadius = radius;
                Root.style.borderBottomLeftRadius = radius;
                Root.style.borderBottomRightRadius = radius;
            }

            // The page back in its place with its own size, the box gone
            public void Release()
            {
                _page.style.width = _width;
                _page.style.height = _height;
                if (_parent != null) _parent.hierarchy.Insert(Math.Min(_index, _parent.hierarchy.childCount), _page);
                Root.RemoveFromHierarchy();
                _driver.Forget(Root);
            }
        }
    }
}
