// The glass blur's plan: halvings that bring a blur token's sigma to a few texels, the sigma left there, and the passes it costs.
using UnityEngine;

namespace TileStories.Services
{
    public readonly struct GlassBlurPlan
    {
        public readonly int Halvings;
        public readonly float Sigma;

        public GlassBlurPlan(int halvings, float sigma) { Halvings = halvings; Sigma = sigma; }

        public int Passes => Halvings + 2;
    }

    public static class GlassBlurRule
    {
        public const float TexelSigma = 3f;
        public const int MostHalvings = 6;

        public static GlassBlurPlan Plan(float sigmaPoints, float pixelsPerPoint)
        {
            float sigma = Mathf.Max(0f, sigmaPoints * pixelsPerPoint);
            int halvings = sigma <= TexelSigma ? 0 : Mathf.Min(MostHalvings, Mathf.CeilToInt(Mathf.Log(sigma / TexelSigma, 2f)));
            return new GlassBlurPlan(halvings, sigma / (1 << halvings));
        }
    }
}
