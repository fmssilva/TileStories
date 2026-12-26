// The place float's pure geometry: tie S, cover crop, corner alpha.
// TieS: the bunch's tie from the knot to a balloon's foot (OT-58, the Lab's on-tap.js tieS); CoverScale: the picture's crop to fill a frame;
// CornerAlpha: the face's anti-aliased round corners. TsPlaceFloat reads them; OnTapCloseCheckTests pins them.
using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Services
{
    public static class PlaceFloatRule
    {
        public const int TieSteps = 40;
        public const float KnotPull = 0.12f, KnotRise = 40f, KnotRiseShare = 0.55f, FootPull = 0.38f, FootDrop = 34f, FootDropShare = 0.5f;

        public static List<Vector2> TieS(Vector2 k, Vector2 c, float foot)
        {
            float up = k.y - c.y;
            Vector2 p1 = new(k.x + (c.x - k.x) * KnotPull, k.y - Mathf.Max(KnotRise, up * KnotRiseShare)), p2 = new(c.x - (c.x - k.x) * FootPull, c.y + Mathf.Max(FootDrop, up * FootDropShare));
            var pts = new List<Vector2>(TieSteps + 1);
            Vector2 prev = k;
            for (int i = 0; i <= TieSteps; i++)
            {
                float u = i / (float)TieSteps, v = 1 - u;
                var q = v * v * v * k + 3 * v * v * u * p1 + 3 * v * u * u * p2 + u * u * u * c;
                if (i > 0 && Vector2.Distance(q, c) <= foot)
                {
                    float a = Vector2.Distance(prev, c) - foot, b = foot - Vector2.Distance(q, c);
                    pts.Add(Vector2.Lerp(prev, q, a / Mathf.Max(1e-4f, a + b)));
                    return pts;
                }
                pts.Add(q);
                prev = q;
            }
            return pts;
        }

        public static Vector2 CoverScale(float picAspect, float frameAspect) =>
            picAspect > frameAspect ? new Vector2(frameAspect / picAspect, 1f) : new Vector2(1f, picAspect / frameAspect);

        public static float CornerAlpha(float x, float y, float w, float h, float r)
        {
            float cx = Mathf.Clamp(x, r, w - r), cy = Mathf.Clamp(y, r, h - r);
            float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
            return Mathf.Clamp01(r - d + 0.5f);
        }

        public static double[] Rgba(Color c) => new double[] { Mathf.RoundToInt(c.r * 255), Mathf.RoundToInt(c.g * 255), Mathf.RoundToInt(c.b * 255), c.a };
    }
}
