using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // Plays the shared enter and exit presets on a UI Toolkit element (EnterExitPresetRule's plans).
    // The element starts at the plan's from-state (opacity, offset, tilt, scale) with no transition; once that state is resolved the
    // transition is set from the plan (duration, easing, stagger) and the end state applied, so USS interpolates on its own. Values come
    // from the theme the element sits under (ThemeController.TryResolverFor) and the motion from ThemeController (its level, Cuts), so the
    // knobs, Calm and Reduce Motion reach every surface. An enter hands the element back to its USS at its end (inline values cleared);
    // an exit removes it (or calls `done`). Cut and Still apply the end state at once. The pivot (0..1 of the element's box) is where a
    // scale grows from and where a tilt turns: a marker, a bubble's tail. A newer play on the same element drops the older one's timer
    // and callbacks (its play token): a quick close-then-reopen keeps the element.
    public static class UiMotion
    {
        // The classes a playing element carries (EnterExitPreset.StartClass / EndClass): hooks for a screen's own USS and for tests
        public const string PlayingClass = "ts-motion-playing";

        // A finished transition is waited for this much longer than its duration and delay before it is ended by the timer
        private const long EndGraceMs = 50;
        // The from-state is waited for at most this many scheduler ticks before the end state is applied anyway
        private const int ResolveTicks = 3;

        private static readonly List<StylePropertyName> Moving = new List<StylePropertyName>
        {
            new StylePropertyName("opacity"), new StylePropertyName("translate"), new StylePropertyName("scale"), new StylePropertyName("rotate"),
        };
        private static readonly List<StylePropertyName> FadingOnly = new List<StylePropertyName> { new StylePropertyName("opacity") };

        // Each element's latest play: an older play whose token is no longer here ends nothing and calls nothing
        private static PlayTokens _plays = new PlayTokens();

        // The latest play token per element, weakly held (a gone element takes its entry with it); one object, so the tests' statics
        // snapshot keeps it whole
        private sealed class PlayTokens
        {
            public readonly ConditionalWeakTable<VisualElement, object> Latest = new ConditionalWeakTable<VisualElement, object>();
        }

        // Play the enter preset `key` on `el` (index = its place in a staggered row); pivot (0..1) for a growth or a tilt; floor = the
        // look's own gate (EffectForm), which may only quieten it
        public static EnterExitPlan Enter(VisualElement el, string key, int index = 0, Vector2? pivot = null, EffectForm? floor = null,
            Action done = null) => Play(el, Preset(key, false), index, pivot, floor, done);

        // Play the exit preset `key` (exit_fade, or the Lab's "exit") on `el`, then remove it from its parent; done replaces the removal
        public static EnterExitPlan Exit(VisualElement el, string key = "exit_fade", Vector2? pivot = null, EffectForm? floor = null,
            Action done = null) => Play(el, Preset(key, true), 0, pivot, floor, done ?? (() => el.RemoveFromHierarchy()));

        // The plan a preset gets on an element now (its theme, the app's motion): what Enter and Exit play
        public static EnterExitPlan PlanFor(VisualElement el, EnterExitPreset preset, int index = 0, EffectForm? floor = null) =>
            EnterExitPresetRule.Plan(preset, MotionNow(), ThemeController.ReduceCut ? ReducedTransition.Cut : ReducedTransition.Fade,
                TokenReader(el), index, floor);

        // The app's motion as a resolved motion: the level ThemeController holds (MotionRule.For decided it upstream)
        public static MotionResolved MotionNow()
        {
            switch (ThemeController.Motion)
            {
                case MotionLevel.Reduced: return new MotionResolved(true, false, MotionReason.Wall);
                case MotionLevel.Calm: return new MotionResolved(false, true, MotionReason.Wall);
                default: return new MotionResolved(false, false, MotionReason.None);
            }
        }

        // A token's value as the preset rule reads it: a px length ("12px"), an easing (its EasingMode name), else a number (seconds for
        // a duration, degrees for a tilt); "" when the theme holds none
        public static Func<string, string> TokenReader(VisualElement el)
        {
            ThemeResolver resolver = null;
            if (el == null || !ThemeController.TryResolverFor(el, out resolver))
                resolver = ThemeController.Load(ThemeController.DefaultThemeKey)?.ResolverFor(ThemeController.CurrentMode);
            return name =>
            {
                if (resolver == null || string.IsNullOrEmpty(name)) return "";
                if (resolver.TryPixels(name, out float px)) return px.ToString("R", CultureInfo.InvariantCulture) + "px";
                if (resolver.TryEasing(name, out var easing)) return easing.ToString();
                if (resolver.TryNumber(name, out float n)) return n.ToString("R", CultureInfo.InvariantCulture);
                return "";
            };
        }

        // A plan's easing as Unity's EasingMode ("EaseOutCubic", "linear"); out-cubic when it names none
        public static EasingMode EasingOf(string ease) =>
            Enum.TryParse((ease ?? "").Replace("-", ""), true, out EasingMode mode) ? mode : EasingMode.EaseOutCubic;

        private static EnterExitPreset Preset(string key, bool exit)
        {
            var preset = EnterExitPresetRule.FindLab(key);
            if (preset == null || preset.Exit != exit)
                throw new ArgumentException("motion: \"" + key + "\" is no " + (exit ? "exit" : "enter") + " preset (EnterExitPresetRule.Presets)");
            return preset;
        }

        private static EnterExitPlan Play(VisualElement el, EnterExitPreset preset, int index, Vector2? pivot, EffectForm? floor, Action done)
        {
            if (el == null) throw new ArgumentNullException(nameof(el));
            var plan = PlanFor(el, preset, index, floor);
            var token = new object();
            _plays.Latest.Remove(el);
            _plays.Latest.Add(el, token);
            Clear(el);
            if (plan.Form == PresetForm.Cut || plan.Form == PresetForm.Still || plan.DurationS <= 0)
            {
                // - at its end at once: an enter shows, an exit goes
                End(el, plan, done, token);
                return plan;
            }
            el.AddToClassList(PlayingClass);
            el.AddToClassList(plan.StartClass);
            SetFrom(el, plan, pivot);
            if (el.panel != null) Begin(el, plan, done, 0, token);
            else
            {
                // - not shown yet: it starts once it is on a panel (its from-state is resolved there)
                EventCallback<AttachToPanelEvent> attach = null;
                attach = _ => { el.UnregisterCallback(attach); if (IsLatest(el, token)) Begin(el, plan, done, 0, token); };
                el.RegisterCallback(attach);
            }
            return plan;
        }

        // Wait for the from-state to be resolved, then set the transition and the end state, and end it when it is done
        private static void Begin(VisualElement el, EnterExitPlan plan, Action done, int tick, object token)
        {
            el.schedule.Execute(() =>
            {
                if (!IsLatest(el, token)) return;
                if (!Mathf.Approximately(el.resolvedStyle.opacity, (float)plan.FromOpacity) && tick + 1 < ResolveTicks)
                {
                    Begin(el, plan, done, tick + 1, token);
                    return;
                }
                el.style.transitionProperty = plan.Travels ? Moving : FadingOnly;
                var duration = new List<TimeValue> { new TimeValue((float)plan.DurationS, TimeUnit.Second) };
                var delay = new List<TimeValue> { new TimeValue((float)plan.DelayS, TimeUnit.Second) };
                var easing = new List<EasingFunction> { new EasingFunction(EasingOf(plan.Ease)) };
                el.style.transitionDuration = duration;
                el.style.transitionDelay = delay;
                el.style.transitionTimingFunction = easing;
                el.RemoveFromClassList(plan.StartClass);
                el.AddToClassList(plan.EndClass);
                SetTo(el, plan);
                bool ended = false;
                void Finish()
                {
                    if (ended) return;
                    ended = true;
                    End(el, plan, done, token);
                }
                EventCallback<TransitionEndEvent> onEnd = null;
                onEnd = e =>
                {
                    if (e.target != el || !e.stylePropertyNames.Contains(new StylePropertyName("opacity"))) return;
                    el.UnregisterCallback(onEnd);
                    Finish();
                };
                el.RegisterCallback(onEnd);
                // - a transition interrupted (the element hidden, its panel gone) never sends its end: the timer ends it
                long ms = (long)((plan.DurationS + plan.DelayS) * 1000) + EndGraceMs;
                el.schedule.Execute(() => { el.UnregisterCallback(onEnd); Finish(); }).ExecuteLater(ms);
            });
        }

        // The from-state, with no transition
        private static void SetFrom(VisualElement el, EnterExitPlan plan, Vector2? pivot)
        {
            el.style.transitionDuration = StyleKeyword.Null;
            el.style.transitionProperty = StyleKeyword.Null;
            el.style.opacity = (float)plan.FromOpacity;
            if (!plan.Travels) return;
            var p = pivot ?? new Vector2(0.5f, 0.5f);
            var origin = new TransformOrigin(Length.Percent(p.x * 100f), Length.Percent(p.y * 100f));
            el.style.transformOrigin = origin;
            // - Reveal: the picture rises through its frame from just below it (its parent clips it)
            var from = plan.Reveal
                ? new Translate(Length.Percent(0f), Length.Percent(100f))
                : new Translate((float)plan.FromTranslateX, (float)plan.FromTranslateY);
            el.style.translate = from;
            var scale = new Scale(new Vector2((float)plan.FromScale, (float)plan.FromScale));
            el.style.scale = scale;
            var rotate = new Rotate(new Angle((float)plan.FromRotateDeg, AngleUnit.Degree));
            el.style.rotate = rotate;
        }

        // The end state: full opacity at rest for an enter, transparent for an exit
        private static void SetTo(VisualElement el, EnterExitPlan plan)
        {
            el.style.opacity = (float)plan.ToOpacity;
            if (!plan.Travels) return;
            var none = new Translate(0f, 0f);
            el.style.translate = none;
            var one = new Scale(Vector2.one);
            el.style.scale = one;
            var level = new Rotate(new Angle(0f, AngleUnit.Degree));
            el.style.rotate = level;
        }

        // Done: an enter is handed back to its USS (shown), an exit stays transparent until `done` removes it; a play a newer one
        // replaced does nothing (the newer one owns the element now)
        private static void End(VisualElement el, EnterExitPlan plan, Action done, object token)
        {
            if (!IsLatest(el, token)) return;
            _plays.Latest.Remove(el);
            Clear(el);
            if (plan.ToOpacity <= 0) el.style.opacity = (float)plan.ToOpacity;
            done?.Invoke();
        }

        private static bool IsLatest(VisualElement el, object token) => _plays.Latest.TryGetValue(el, out var latest) && ReferenceEquals(latest, token);

        // Back to a fresh domain (StaticState.ResetAll)
        public static void ResetStaticState() => _plays = new PlayTokens();

        // No inline motion left: the element's own USS decides its look again
        private static void Clear(VisualElement el)
        {
            el.RemoveFromClassList(PlayingClass);
            foreach (var p in EnterExitPresetRule.Presets)
            {
                el.RemoveFromClassList(p.StartClass);
                el.RemoveFromClassList(p.StartClassRight);
                el.RemoveFromClassList(p.EndClass);
                el.RemoveFromClassList(p.StartClassRight + "--in");
            }
            el.style.transitionProperty = StyleKeyword.Null;
            el.style.transitionDuration = StyleKeyword.Null;
            el.style.transitionDelay = StyleKeyword.Null;
            el.style.transitionTimingFunction = StyleKeyword.Null;
            el.style.opacity = StyleKeyword.Null;
            el.style.translate = StyleKeyword.Null;
            el.style.scale = StyleKeyword.Null;
            el.style.rotate = StyleKeyword.Null;
            el.style.transformOrigin = StyleKeyword.Null;
        }
    }
}
