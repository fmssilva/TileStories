using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // Plays the shared enter and exit presets by key: a façade over the effects kit (UiEffects, E4), one engine for every screen.
    // An enter is the content-enter role with the preset as its pick, an exit the exit role's; the kit's driver writes the poses
    // (opacity, translate, scale, rotate) on its own clock, Reduce Motion, Calm and Cuts are MotionRule's, the tokens the theme's the
    // element sits under. A newer play on the same element starts where the older stood and only its done fires (a quick
    // close-then-reopen keeps the element). PlanFor stays the preset rule's plan (the timings a caller reads).
    public static class UiMotion
    {
        // Play the enter preset `key` on `el` (index = its place in a staggered row); pivot (0..1) for a growth or a tilt; floor = the
        // look's own gate (EffectForm), which may only quieten it
        public static EnterExitPlan Enter(VisualElement el, string key, int index = 0, Vector2? pivot = null, EffectForm? floor = null,
            Action done = null)
        {
            var preset = Preset(key, false);
            var plan = PlanFor(el, preset, index, floor);
            UiEffects.Play(el, EffectRoles.EnterContent, preset.Key, index, pivot, done, floor);
            return plan;
        }

        // Play the exit preset `key` (exit_fade, or the Lab's "exit") on `el`, then remove it from its parent; done replaces the removal
        public static EnterExitPlan Exit(VisualElement el, string key = "exit_fade", Vector2? pivot = null, EffectForm? floor = null,
            Action done = null)
        {
            var preset = Preset(key, true);
            var plan = PlanFor(el, preset, 0, floor);
            UiEffects.Exit(el, preset.Key, done ?? (() => { UiEffects.Driver.Forget(el); el.RemoveFromHierarchy(); }), floor, pivot);
            return plan;
        }

        // The plan a preset gets on an element now (its theme, the app's motion): its timings and form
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
    }
}
