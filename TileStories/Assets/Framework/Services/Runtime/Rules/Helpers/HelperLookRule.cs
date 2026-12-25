// The helpers' timing: light run, edge light breath, Calm and Reduced. Pure.
// Full: chevron i lights one step after i-1 and fades to rest; the run repeats each pulse. Calm: one run, then still. Reduced: still (rest toward
// the tip, the tip lit). The edge light breathes with the run. Premium eases out, Playful pops (scale): the only difference between the looks.
using System;

namespace TileStories.Services
{
    public enum HelperKind { Turn, Walk, Toward, Target, Highlight, CarryArrow, Trail, Beacon, Pointer, Move, Celebrate }

    public enum HelperPace { Run, Once, Still }

    public readonly struct HelperTiming
    {
        public readonly double Pulse, Step, Rest, Still, GlowLow, Pop;

        public HelperTiming(double pulse, double step, double rest, double still, double glowLow, double pop)
        {
            Pulse = pulse;
            Step = step;
            Rest = rest;
            Still = still;
            GlowLow = glowLow;
            Pop = pop;
        }
    }

    public static class HelperLookRule
    {
        public const int RunMin = 1, RunMax = 5, RunDefault = 2;
        public const string Ellipse = "ellipse", Rim = "rim";

        public static int Run(int n) => n <= 0 ? RunDefault : Math.Max(RunMin, Math.Min(RunMax, n));

        public static string EdgeLight(string form) => form == Rim ? Rim : Ellipse;

        public static HelperPace PaceOf(MotionForm cue, bool calm) => cue != MotionForm.Play ? HelperPace.Still : calm ? HelperPace.Once : HelperPace.Run;

        public static bool Moving(HelperPace pace, double t, HelperTiming k) => pace == HelperPace.Run || pace == HelperPace.Once && t < k.Pulse;

        public static double StillAlpha(int i, int n, HelperTiming k) => n <= 1 ? 1 : k.Still + (1 - k.Still) * i / (n - 1);

        public static double Chevron(int i, int n, double t, HelperPace pace, HelperTiming k)
        {
            if (!Moving(pace, t, k)) return StillAlpha(i, n, k);
            double local = Phase(t, k) - i * k.Step;
            if (local < 0) return k.Rest;
            if (local < k.Step) return k.Rest + (1 - k.Rest) * EaseOut(local / k.Step);
            double fade = Math.Min(1, (local - k.Step) / (3 * k.Step));
            return 1 - (1 - k.Rest) * fade;
        }

        public static double Scale(int i, int n, double t, HelperPace pace, HelperTiming k, bool playful)
        {
            if (!playful || !Moving(pace, t, k)) return 1;
            double local = Phase(t, k) - i * k.Step;
            if (local < 0 || local >= 2 * k.Step) return 1;
            return 1 + k.Pop * Math.Sin(Math.PI * local / (2 * k.Step));
        }

        public static double Envelope(int n, double t, HelperPace pace, HelperTiming k)
        {
            if (!Moving(pace, t, k)) return 1;
            double most = 0;
            for (int i = 0; i < n; i++) most = Math.Max(most, (Chevron(i, n, t, pace, k) - k.Rest) / Math.Max(1e-9, 1 - k.Rest));
            return most;
        }

        public static double Glow(int n, double t, HelperPace pace, HelperTiming k) =>
            !Moving(pace, t, k) ? 1 : k.GlowLow + (1 - k.GlowLow) * Envelope(n, t, pace, k);

        private static double Phase(double t, HelperTiming k) => k.Pulse > 0 ? ((t % k.Pulse) + k.Pulse) % k.Pulse : 0;

        private static double EaseOut(double x) => 1 - Math.Pow(1 - Math.Max(0, Math.Min(1, x)), 3);
    }
}
