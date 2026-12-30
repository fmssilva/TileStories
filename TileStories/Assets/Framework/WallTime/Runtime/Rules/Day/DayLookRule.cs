using System;
using TileStories.Data;

namespace TileStories.WallTime
{
    // A time-of-day look's grade as the per-pixel rule reads it (the effects library's look "time of day": its grade {blend, tint,
    // k} and its floor; Lab core/effects.js D.effects.looks tod_dawn / tod_dusk / tod_night, resolved by dayLookOf)
    public readonly struct DayLookGrade
    {
        // "multiply" or "screen"
        public readonly string Blend;

        // The tint, three channels 0-255
        public readonly double[] Tint;

        // The grade's strength at full (0..1)
        public readonly double Strength;

        // The painting's own darkest blue the grade never goes below (Night); null = no floor
        public readonly double[] Floor;

        public DayLookGrade(string blend, double[] tint, double strength, double[] floor)
        {
            Blend = blend;
            Tint = tint;
            Strength = strength;
            Floor = floor;
        }
    }

    // The Day axis at a position as two looks and a blend (Lab dayBlend's return {a, b, ka, kb, sa, sb}). The Lab returns the
    // looks resolved; here their ids, which the caller resolves through the effects library ("" = as painted)
    public readonly struct DayBlend
    {
        public readonly string LookA;
        public readonly string LookB;
        public readonly double StrengthA;
        public readonly double StrengthB;
        public readonly string StopA;
        public readonly string StopB;

        public DayBlend(string lookA, string lookB, double strengthA, double strengthB, string stopA, string stopB)
        {
            LookA = lookA;
            LookB = lookB;
            StrengthA = strengthA;
            StrengthB = strengthB;
            StopA = stopA;
            StopB = stopB;
        }
    }

    // A glide on the Day axis: its seconds, its light changes and their rate (Lab dayGlidePlan's return {dur_s, changes, hz})
    public readonly struct DayGlide
    {
        public readonly double DurationSeconds;
        public readonly int Changes;
        public readonly double Hz;

        public DayGlide(double durationSeconds, int changes, double hz)
        {
            DurationSeconds = durationSeconds;
            Changes = changes;
            Hz = hz;
        }
    }

    // The day's looks (L1; Unity PROPOSED DayLookRule, the pure rule of the "time of day" look family, _4.11 section 2.2 and
    // section 9 q9): the blend of two looks by the Day axis's position, one painting pixel under a look (the rule the wall copy's
    // shader follows: the grade, then the floor's max()), and a glide's pace (never 3 light changes a second). Lab origin:
    // src/world/time-plan.js DAY_RULES, dayBlend, dayPixel, dayGlidePlan.
    public static class DayLookRule
    {
        public const string BlendMultiply = "multiply";

        // A glide's seconds a stop, its shortest, Calm's factor; the light changes at most this often a second (Lab DAY_RULES)
        public const double GlideSecondsPerStop = 0.45;
        public const double GlideMinSeconds = TimeFixedRules.GlideMinSeconds; // the one value (TimeFixedRules)
        public const double GlideCalmFactor = 2;
        public const double MaxChangesPerSecond = 3;

        // The Day axis at v as two looks and a blend (Lab dayBlend)
        public static DayBlend Blend(TimeRule time, double v)
        {
            var axis = time.DayAxis;
            if (axis == null) return new DayBlend("", "", 0, 0, "", "");
            var t = TimeRule.At(axis, v);
            var sa = TimeRule.Stop(axis, t.A);
            var sb = TimeRule.Stop(axis, t.B);
            return new DayBlend(sa?.look ?? "", sb?.look ?? "", TimeMath.Round3(1 - t.K), t.K, t.A, t.B);
        }

        // One painting pixel (three channels 0-255) under a look at strength k (0..1): the grade (multiply or screen by the tint),
        // then the floor (a lighten with the floor colour at k: max(x, floor)); rounded and held to 0-255. No look or k <= 0: the
        // pixel unchanged (Lab dayPixel)
        public static double[] Pixel(double[] pixel, DayLookGrade? look, double k)
        {
            if (look == null || !(k > 0)) return (double[])pixel.Clone();
            var g = look.Value;
            double s = g.Strength * k;
            var output = new double[pixel.Length];
            for (int i = 0; i < pixel.Length; i++)
            {
                double c = pixel[i];
                double x = g.Blend == BlendMultiply ? c * (1 - s + s * g.Tint[i] / 255) : 255 - (255 - c) * (255 - g.Tint[i] * s) / 255;
                if (g.Floor != null) x += (Math.Max(x, g.Floor[i]) - x) * k;
                output[i] = TimeMath.RoundHalfUp(Math.Max(0, Math.Min(255, x)));
            }
            return output;
        }

        // A glide on the Day axis from one position to another: its seconds and its light changes (each stop passed is one).
        // Calm: twice as slow; Reduce Motion: a cut (one change, 0 s) (Lab dayGlidePlan)
        public static DayGlide GlidePlan(double from, double to, bool calm = false, bool reduce = false)
        {
            double n = Math.Abs(to - from);
            int changes = Math.Max(1, (int)Math.Ceiling(n - 0.001));
            if (n < 0.001) return new DayGlide(0, 0, 0);
            if (reduce) return new DayGlide(0, 1, 0);
            double d = Math.Max(GlideMinSeconds, n * GlideSecondsPerStop) * (calm ? GlideCalmFactor : 1);
            return new DayGlide(TimeMath.Round2(d), changes, TimeMath.Round2(changes / d));
        }
    }
}
