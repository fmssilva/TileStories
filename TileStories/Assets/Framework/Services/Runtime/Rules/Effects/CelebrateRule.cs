// The celebrations' forms and their time (study2 s5), pure.
// Snap: Rim (settle, glow, one light round the edge, a wave on the wall, sparks or stars, a small check), Seal, Burst, Off; a re-snap is the light run and the check.
// Goal: Stars (a panel, the stars popping 1-2-3 with sparks, slow rays), Medal (a gold disc spinning in, a short shower), Confetti; the phone budget per form.
using System;

namespace TileStories.Services
{
    public enum CelebrateKind { Snap, Resnap, Goal, Route }

    public static class CelebrateRule
    {
        public const string Rim = "rim", Seal = "seal", Burst = "burst", Off = "off", Stars = "stars", Medal = "medal", Confetti = "confetti";
        public static readonly string[] SnapForms = { Rim, Seal, Burst, Off };
        public static readonly string[] GoalForms = { Stars, Medal, Confetti };
        public const int MaxStars = 3, SparksPerStar = 6, RimSparks = 10, RimStars = 8, MedalSparks = 10, Rays = 12;
        public const int DrawCallBudget = 4, ParticleBudget = 40;
        public const float RimSeconds = 1.2f, ResnapSeconds = 1.0f, GoalSeconds = 2.0f, MedalSeconds = 2.4f;
        public const float SettleFrom = 1.03f, SettleS = 0.25f, GlowInS = 0.3f, RunS = 0.6f, RimRunAt = 0.1f, WaveAt = 0.3f, WaveS = 0.7f, WaveGrow = 0.6f, WaveAlpha = 0.8f;
        public const float SparksAt = 0.5f, CheckAt = 0.6f, ResnapCheckAt = 0.4f, PopS = 0.25f, PopOver = 1.15f, FadeS = 0.2f;
        public const float PanelInS = 0.25f, FirstStarAt = 0.35f, StarStep = 0.3f, RayDegPerS = 12f, SpinS = 0.8f, SpinTurns = 2f, MedalFrom = 0.6f;

        public static string SnapForm(string form) => Array.IndexOf(SnapForms, form) >= 0 ? form : Rim;

        public static string GoalForm(string form) => Array.IndexOf(GoalForms, form) >= 0 ? form : Stars;

        public static string FormOf(CelebrateKind kind, string snap, string goal) => kind switch
        {
            CelebrateKind.Snap => SnapForm(snap),
            CelebrateKind.Resnap => SnapForm(snap) == Off ? Off : Rim,
            CelebrateKind.Route => Medal,
            _ => GoalForm(goal),
        };

        public static bool Stays(CelebrateKind kind) => kind is CelebrateKind.Goal or CelebrateKind.Route;

        public static float Seconds(CelebrateKind kind, string form)
        {
            if (form == Off) return 0f;
            if (kind == CelebrateKind.Resnap) return ResnapSeconds;
            return form switch
            {
                Rim => RimSeconds,
                Seal => ConfettiRule.SparkLife,
                Burst => ConfettiRule.ConfettiLife,
                Stars => GoalSeconds,
                Medal => MedalSeconds,
                _ => GoalSeconds,
            };
        }

        public static int StarsOf(int stars) => Math.Max(0, Math.Min(MaxStars, stars));

        public static int Particles(CelebrateKind kind, string form, bool playful, int stars = MaxStars)
        {
            if (kind == CelebrateKind.Resnap || form == Off) return 0;
            return form switch
            {
                Rim => playful ? RimStars : RimSparks,
                Seal => ConfettiRule.SparkCount,
                Burst or Confetti => ConfettiRule.ConfettiCount,
                Stars => StarsOf(stars) * SparksPerStar,
                Medal => playful ? ConfettiRule.ConfettiCount : MedalSparks,
                _ => 0,
            };
        }

        public static float Settle(float t) => t <= 0f ? SettleFrom : t >= SettleS ? 1f : SettleFrom + (1f - SettleFrom) * Ease(t / SettleS);

        public static float Glow(float t, float seconds)
        {
            if (t <= 0f || t >= seconds) return 0f;
            if (t < GlowInS) return Ease(t / GlowInS);
            return 1f - Ease((t - GlowInS) / Math.Max(1e-4f, seconds - GlowInS));
        }

        public static float Run(float t, float at) => t < at || t > at + RunS ? -1f : Ease((t - at) / RunS);

        public static float RunAt(CelebrateKind kind) => kind == CelebrateKind.Resnap ? 0f : RimRunAt;

        public static (float Grow, float Alpha) Wave(float t)
        {
            if (t < WaveAt || t > WaveAt + WaveS) return (0f, 0f);
            float k = (t - WaveAt) / WaveS;
            return (WaveGrow * Ease(k), WaveAlpha * (1f - k));
        }

        public static float Pop(float t, float at)
        {
            if (t < at) return 0f;
            float u = (t - at) / PopS;
            if (u >= 1f) return 1f;
            return u < 0.6f ? PopOver * Ease(u / 0.6f) : PopOver + (1f - PopOver) * Ease((u - 0.6f) / 0.4f);
        }

        public static float CheckPop(CelebrateKind kind, float t) => Pop(t, kind == CelebrateKind.Resnap ? ResnapCheckAt : CheckAt);

        public static float StarAt(int i) => FirstStarAt + StarStep * i;

        public static float StarPop(int i, float t) => Pop(t, StarAt(i));

        public const int RunTrail = 8;
        public const float RunTail = 0.3f, PanelFrom = 0.9f;

        public static float PanelScale(float shown) => PanelFrom + (1f - PanelFrom) * shown;

        public static float PanelIn(float t) => t >= PanelInS ? 1f : Ease(Math.Max(0f, t) / PanelInS);

        public static float Fade(float t, float seconds) => t <= seconds - FadeS ? 1f : Math.Max(0f, (seconds - t) / FadeS);

        public static (float Turn, float Scale) Spin(float t)
        {
            if (t >= SpinS) return (1f, 1f);
            float u = Ease(Math.Max(0f, t) / SpinS);
            return ((float)Math.Cos(u * SpinTurns * 2.0 * Math.PI), MedalFrom + (1f - MedalFrom) * u);
        }

        public static float RayTurn(double seconds) => (float)(seconds * RayDegPerS % 360.0);

        private static float Ease(float u) => (float)EffectCurveRule.Ease("out-cubic", Math.Max(0f, Math.Min(1f, u)));
    }
}
