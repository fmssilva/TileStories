// The celebration's particles: a seeded burst, each piece at t (MD-144).
// confetti_pop: 34 confetti, gravity, spin, up to 1.2 s; gold_seal: 10 slow sparks that float (a tenth of the gravity), up to 1.0 s, and the seal's stroke over 1 s.
// Points and seconds, y down (a throw upward has a negative vy); alpha full for 60 % of a life, then fading; the skin maps colourIndex onto the role colours.
using System;
using System.Collections.Generic;

namespace TileStories.Services
{
    public static class ConfettiRule
    {
        public const string ConfettiPop = "confetti_pop", GoldSeal = "gold_seal";
        public const int ConfettiCount = 34, SparkCount = 10, RoleColours = 5;
        public const float ConfettiLife = 1.2f, SparkLife = 1.0f, ConfettiSpeed = 320f, SparkSpeed = ConfettiSpeed / 4f, SealSeconds = 1f;
        public const float SparkGravity = 0.1f;
        public const float Gravity = 900f;

        public readonly struct Piece
        {
            public readonly float X0, Y0, Vx, Vy, Spin, Life, GravityScale;
            public readonly int ColourIndex;

            public Piece(float x0, float y0, float vx, float vy, float spin, float life, int colourIndex, float gravityScale)
            {
                X0 = x0;
                Y0 = y0;
                Vx = vx;
                Vy = vy;
                Spin = spin;
                Life = life;
                ColourIndex = colourIndex;
                GravityScale = gravityScale;
            }
        }

        public static float Duration(string look) => look == ConfettiPop ? ConfettiLife : look == GoldSeal ? SparkLife : 0f;

        public static int Pieces(string look, bool reduceMotion) =>
            reduceMotion ? 0 : look == ConfettiPop ? ConfettiCount : look == GoldSeal ? SparkCount : 0;

        public static IReadOnlyList<Piece> Burst(string look, int seed, int count = -1)
        {
            var list = new List<Piece>();
            bool pop = look == ConfettiPop;
            if (!pop && look != GoldSeal) return list;
            var rnd = new Random(seed);
            int n = count >= 0 ? count : pop ? ConfettiCount : SparkCount;
            float top = pop ? ConfettiSpeed : SparkSpeed, maxLife = pop ? ConfettiLife : SparkLife;
            for (int i = 0; i < n; i++)
            {
                double angle = pop ? Math.PI * (0.15 + 0.7 * rnd.NextDouble()) : Math.PI * 2 * (i + rnd.NextDouble() * 0.5) / n;
                float speed = top * (0.45f + 0.55f * (float)rnd.NextDouble());
                float vx = (float)Math.Cos(angle) * speed, vy = pop ? -(float)Math.Sin(angle) * speed : (float)Math.Sin(angle) * speed;
                float spin = pop ? (float)(rnd.NextDouble() * 720 - 360) : 0f;
                float life = maxLife * (0.6f + 0.4f * (float)rnd.NextDouble());
                list.Add(new Piece(0f, 0f, vx, vy, spin, life, i % RoleColours, pop ? 1f : SparkGravity));
            }
            return list;
        }

        public static (float X, float Y, float Angle, float Alpha) At(Piece p, float t, float gravity)
        {
            if (t < 0f || t >= p.Life) return (p.X0 + p.Vx * Math.Max(0f, t), p.Y0, p.Spin * Math.Max(0f, t), 0f);
            float g = gravity * p.GravityScale;
            float fade = t <= p.Life * 0.6f ? 1f : 1f - (t - p.Life * 0.6f) / (p.Life * 0.4f);
            return (p.X0 + p.Vx * t, p.Y0 + p.Vy * t + 0.5f * g * t * t, p.Spin * t, Math.Max(0f, Math.Min(1f, fade)));
        }

        public static float SealStroke(float t) =>
            t <= 0f ? 0f : t >= SealSeconds ? 1f : (float)EffectCurveRule.Ease("out-cubic", t / SealSeconds);
    }
}
