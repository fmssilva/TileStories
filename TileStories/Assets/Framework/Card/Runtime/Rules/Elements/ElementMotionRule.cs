// How a composed row moves, pure.
// Every answer is a transform or opacity number, never a layout property (the AR camera runs beside).
using System.Collections.Generic;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    public static class ElementMotionRule
    {
        public enum Reduced
        {
            Still,
        }

        // The row motion's numbers are the theme's (U-KIT-LAYERS W3b): each one written once, in its token.
        public static float EnterLine => KitTheme.Number("--ts-cmp-element-enter-line");
        public static float RevealRise => KitTheme.Number("--ts-cmp-element-rise");
        public static float SlideDistance => KitTheme.Number("--ts-cmp-element-slide");
        public static float RevealDuration => KitTheme.Number("--ts-duration-slow");
        public static float Stagger => KitTheme.Number("--ts-duration-element-stagger");
        public static int MaxStaggerSteps => Mathf.RoundToInt(KitTheme.Number("--ts-cmp-element-stagger-steps"));
        public static float ParallaxFactor => KitTheme.Number("--ts-cmp-element-parallax");
        public static float ZoomMax => KitTheme.Number("--ts-cmp-element-zoom-max");
        public static float ZoomPeriod => KitTheme.Number("--ts-duration-element-zoom");
        public static float PanShare => KitTheme.Number("--ts-cmp-element-pan-share");
        public const float PanPeriod = HeroMotionRule.PanPeriod;
        public static float StrongFactor => KitTheme.Number("--ts-cmp-element-strong");

        public static string EffectOf(ElementRow row, ElementKindDefinition element)
        {
            if (element == null) return ElementOptions.MotionNone;
            string effect = row.Motion;
            return effect != ElementOptions.MotionAuto && element.OffersMotion(effect) ? effect : element.AutoMotion;
        }

        public static Reduced ReducedOf(string effect) => Reduced.Still;

        public static bool Enters(string effect) => effect == ElementOptions.MotionReveal || effect == ElementOptions.MotionSlideIn;
        public static bool MovesPicture(string effect) =>
            effect == ElementOptions.MotionParallax || effect == ElementOptions.MotionSlowZoom || effect == ElementOptions.MotionPan;
        public static bool MovesByItself(string effect) => effect == ElementOptions.MotionSlowZoom || effect == ElementOptions.MotionPan;

        public static string KindOf(string effect) =>
            Enters(effect) ? MotionRule.Entrance : effect == ElementOptions.MotionParallax ? MotionRule.ScrollEffect : MovesByItself(effect) ? MotionRule.AmbientLoop : "";

        public static float StrengthOf(string strength) => strength == ElementOptions.StrengthStrong ? StrongFactor : 1f;

        public static bool Entered(float top, float bottom, float viewport)
        {
            if (float.IsNaN(top) || float.IsNaN(bottom) || float.IsNaN(viewport) || viewport <= 0f) return false;
            return top < viewport * EnterLine && bottom > 0f;
        }

        public static float StaggerDelay(int order) => Mathf.Clamp(order, 0, MaxStaggerSteps) * Stagger;

        public static float RevealProgress(float elapsed)
        {
            if (float.IsNaN(elapsed) || elapsed <= 0f) return 0f;
            float t = Mathf.Clamp01(elapsed / RevealDuration);
            float u = 1f - t;
            return 1f - u * u * u;
        }

        public static (float Opacity, Vector2 Offset) EnterPose(string effect, string strength, float progress)
        {
            if (!Enters(effect)) return (1f, Vector2.zero);
            float p = Mathf.Clamp01(progress);
            float far = (1f - p) * StrengthOf(strength);
            return effect == ElementOptions.MotionSlideIn
                ? (p, new Vector2(-SlideDistance * far, 0f))
                : (p, new Vector2(0f, RevealRise * far));
        }

        public static float ParallaxOffset(float rowCentre, float viewCentre, string strength, float room)
        {
            if (float.IsNaN(rowCentre) || float.IsNaN(viewCentre)) return 0f;
            float limit = float.IsNaN(room) ? 0f : Mathf.Max(0f, room);
            return Mathf.Clamp(-(rowCentre - viewCentre) * ParallaxFactor * StrengthOf(strength), -limit, limit);
        }

        public static float Phase(float time, float period)
        {
            if (float.IsNaN(time) || float.IsInfinity(time) || period <= 0f) return 0f;
            float t = Mathf.Repeat(time, period) / period;
            float there = t < 0.5f ? t * 2f : 2f - t * 2f;
            return there * there * (3f - 2f * there);
        }

        public static float ZoomScale(float time, string strength) =>
            1f + (ZoomMax - 1f) * StrengthOf(strength) * Phase(time, ZoomPeriod);

        public static float PanOffset(float time, string strength, float room)
        {
            float limit = float.IsNaN(room) ? 0f : Mathf.Max(0f, room);
            float travel = Mathf.Min(limit, limit * PanShare * StrengthOf(strength));
            return Mathf.Lerp(travel, -travel, Phase(time, PanPeriod));
        }

        public static int Mover(IReadOnlyList<(bool MovesByItself, float Visible, float Distance)> rows)
        {
            int best = -1;
            float nearest = float.MaxValue;
            for (int i = 0; i < rows.Count; i++)
            {
                var row = rows[i];
                if (!row.MovesByItself || !(row.Visible > 0f) || float.IsNaN(row.Distance)) continue;
                float d = Mathf.Abs(row.Distance);
                if (d < nearest)
                {
                    nearest = d;
                    best = i;
                }
            }
            return best;
        }
    }
}
