// The motion gate every part asks, and the enter and exit presets.
using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public static class UiMotion
    {
        public static EnterExitPlan Enter(VisualElement el, string key, int index = 0, Vector2? pivot = null, EffectForm? floor = null,
            Action done = null)
        {
            var preset = Preset(key, false);
            var plan = PlanFor(el, preset, index, floor);
            UiEffects.Play(el, EffectRoles.EnterContent, preset.Key, index, pivot, done, floor);
            return plan;
        }

        public static EnterExitPlan Exit(VisualElement el, string key = "exit_fade", Vector2? pivot = null, EffectForm? floor = null,
            Action done = null)
        {
            var preset = Preset(key, true);
            var plan = PlanFor(el, preset, 0, floor);
            UiEffects.Exit(el, preset.Key, done ?? (() => { UiEffects.Driver.Forget(el); el.RemoveFromHierarchy(); }), floor, pivot);
            return plan;
        }

        public const string ReducedClass = "ts-motion-reduced", CalmClass = "ts-motion-calm";

        // The kit's two frame clocks (U-KIT-LAYERS-2): FrameMs for a part that follows or slides with the finger or its anchor,
        // PaintMs for a part that only repaints a loop (a ring turning, a beacon, a wave). Every kit ticker uses one of them.
        public const long FrameMs = 16, PaintMs = 33;

        public static void Follow(VisualElement el, Action again)
        {
            el.RegisterCallback<AttachToPanelEvent>(_ => { ThemeController.MotionChanged -= again; ThemeController.MotionChanged += again; });
            el.RegisterCallback<DetachFromPanelEvent>(_ => ThemeController.MotionChanged -= again);
            if (el.panel == null) return;
            ThemeController.MotionChanged -= again;
            ThemeController.MotionChanged += again;
        }

        public static MotionForm Of(VisualElement el, string kind) => MotionRule.Of(kind, LevelAt(el), UnderReduce);

        public static bool Plays(VisualElement el, string kind) => Of(el, kind) == MotionForm.Play;

        public static ReducedTransition UnderReduce => ThemeController.ReduceCut ? ReducedTransition.Cut : ReducedTransition.Fade;

        public static MotionResolved LevelAt(VisualElement el)
        {
            for (var e = el; e != null; e = e.parent)
            {
                if (e.ClassListContains(ReducedClass)) return new MotionResolved(true, false, MotionReason.Wall);
                if (e.ClassListContains(CalmClass)) return new MotionResolved(false, true, MotionReason.Wall);
                if (e.ClassListContains(ThemeController.AppClass)) break;
            }
            return MotionNow();
        }

        public static EnterExitPlan PlanFor(VisualElement el, EnterExitPreset preset, int index = 0, EffectForm? floor = null) =>
            EnterExitPresetRule.Plan(preset, LevelAt(el), UnderReduce, TokenReader(el), index, floor);

        public static MotionResolved MotionNow()
        {
            switch (ThemeController.Motion)
            {
                case MotionLevel.Reduced: return new MotionResolved(true, false, MotionReason.Wall);
                case MotionLevel.Calm: return new MotionResolved(false, true, MotionReason.Wall);
                default: return new MotionResolved(false, false, MotionReason.None);
            }
        }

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
