using System;
using System.Collections.Generic;

namespace TileStories.Services
{
    // The celebration's maths: the pieces of a burst and where each is at time t (MD-144, 305, 386). Seeded, pure.
    // Looks: confetti_pop (Playful: 34 confetti, gravity, spin, up to 1.2 s) and gold_seal (Premium: 10 slow sparks that float, up to 1.0 s,
    // and the seal's stroke 0..1 over 1 s). Reduce Motion = no pieces. Points and seconds; the skin maps colourIndex onto the role colours.
    public static class ConfettiRule
    {
        public const string ConfettiPop = "confetti_pop", GoldSeal = "gold_seal";
        public const int ConfettiCount = 34, SparkCount = 10, RoleColours = 5;
        public const float ConfettiLife = 1.2f, SparkLife = 1.0f, ConfettiSpeed = 320f, SparkSpeed = ConfettiSpeed / 4f, SealSeconds = 1f;
        // A spark floats: a tenth of the gravity
        public const float SparkGravity = 0.1f;
        // The pull a confetto falls by (points per second squared)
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

        // How many pieces play: none under Reduce Motion
        public static int Pieces(string look, bool reduceMotion) =>
            reduceMotion ? 0 : look == ConfettiPop ? ConfettiCount : look == GoldSeal ? SparkCount : 0;

        // The burst from the piece's centre, the same for the same seed. y grows downwards (a UI panel's), so a throw upward has a negative vy
        public static IReadOnlyList<Piece> Burst(string look, int seed)
        {
            var list = new List<Piece>();
            bool pop = look == ConfettiPop;
            if (!pop && look != GoldSeal) return list;
            var rnd = new Random(seed);
            int n = pop ? ConfettiCount : SparkCount;
            float top = pop ? ConfettiSpeed : SparkSpeed, maxLife = pop ? ConfettiLife : SparkLife;
            for (int i = 0; i < n; i++)
            {
                // - a fan around straight up (pop) or all round (seal)
                double angle = pop ? Math.PI * (0.15 + 0.7 * rnd.NextDouble()) : Math.PI * 2 * (i + rnd.NextDouble() * 0.5) / n;
                float speed = top * (0.45f + 0.55f * (float)rnd.NextDouble());
                float vx = (float)Math.Cos(angle) * speed, vy = pop ? -(float)Math.Sin(angle) * speed : (float)Math.Sin(angle) * speed;
                float spin = pop ? (float)(rnd.NextDouble() * 720 - 360) : 0f;
                float life = maxLife * (0.6f + 0.4f * (float)rnd.NextDouble());
                list.Add(new Piece(0f, 0f, vx, vy, spin, life, i % RoleColours, pop ? 1f : SparkGravity));
            }
            return list;
        }

        // Where a piece is at t seconds: position, angle in degrees and alpha (full for the first 60 % of its life, then fading to 0; 0 past it).
        // gravity in points per second squared, scaled by the piece's own (a spark floats)
        public static (float X, float Y, float Angle, float Alpha) At(Piece p, float t, float gravity)
        {
            if (t < 0f || t >= p.Life) return (p.X0 + p.Vx * Math.Max(0f, t), p.Y0, p.Spin * Math.Max(0f, t), 0f);
            float g = gravity * p.GravityScale;
            float fade = t <= p.Life * 0.6f ? 1f : 1f - (t - p.Life * 0.6f) / (p.Life * 0.4f);
            return (p.X0 + p.Vx * t, p.Y0 + p.Vy * t + 0.5f * g * t * t, p.Spin * t, Math.Max(0f, Math.Min(1f, fade)));
        }

        // The seal's stroke drawn, 0..1 over a second, easing out
        public static float SealStroke(float t) =>
            t <= 0f ? 0f : t >= SealSeconds ? 1f : (float)EffectCurveRule.Ease("out-cubic", t / SealSeconds);
    }
}
