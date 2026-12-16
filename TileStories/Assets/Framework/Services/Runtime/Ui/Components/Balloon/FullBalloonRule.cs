using System;
using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Services
{
    // The Full balloon's geometry, pure (AT-23/26/33; the OT2-OT5 boards' O.turn, O.knot, O.along, O.ribbon), in its parent's px (y down):
    //   - the balloon turns so its foot meets its line: toward the line's other end, at most CapDeg either way;
    //   - its knot (the tie) at the foot of the turned balloon, half its height below its centre;
    //   - the tape tied round the line TapeAlong under the knot (measured along the line), tilted by a share of the balloon's turn;
    //   - the tape's band: its words' width plus 14, at least 34 wide, 17 high, a soft wave on its long edges, folded tails at both ends.
    public static class FullBalloonRule
    {
        public const float CapDeg = 45f;
        public static float TapeAlong => KitTheme.Number("--ts-balloon-tape-along");
        public static float TapeTiltShare => KitTheme.Number("--ts-balloon-tape-tilt-share");
        public static float TapeH => KitTheme.Number("--ts-balloon-tape-h");
        public static float TapeMinW => KitTheme.Number("--ts-balloon-tape-min-w");
        public static float TapePad => KitTheme.Number("--ts-balloon-tape-pad");
        public static float TapeTail => KitTheme.Number("--ts-balloon-tape-tail");
        public static float TapeWave => KitTheme.Number("--ts-balloon-tape-wave");
        public static float TapeWordsPx => KitTheme.Number("--ts-balloon-tape-words");

        // The turn (deg, clockwise) that brings the foot of a balloon centred at `centre` toward `toward`, at most `cap`
        public static float Turn(Vector2 centre, Vector2 toward, float cap = CapDeg)
        {
            float dx = toward.x - centre.x, dy = toward.y - centre.y;
            if (Mathf.Abs(dx) < 1e-4f && Mathf.Abs(dy) < 1e-4f) return 0f;
            float a = Mathf.Atan2(-dx, dy) * Mathf.Rad2Deg;
            return Mathf.Clamp(a, -cap, cap);
        }

        // The knot of a balloon `height` high centred at `centre`, turned `deg`
        public static Vector2 Knot(Vector2 centre, float height, float deg)
        {
            float a = deg * Mathf.Deg2Rad, hh = height / 2f;
            return new Vector2(centre.x - Mathf.Sin(a) * hh, centre.y + Mathf.Cos(a) * hh);
        }

        // The point `dist` along the line back from its last point (the knot); the line's first point when shorter
        public static Vector2 Along(IReadOnlyList<Vector2> pts, float dist)
        {
            if (pts == null || pts.Count == 0) return Vector2.zero;
            float acc = 0f;
            for (int i = pts.Count - 1; i > 0; i--)
            {
                float l = Vector2.Distance(pts[i], pts[i - 1]);
                if (acc + l >= dist && l > 1e-6f) return Vector2.Lerp(pts[i], pts[i - 1], (dist - acc) / l);
                acc += l;
            }
            return pts[0];
        }

        public static float TapeTilt(float turnDeg) => turnDeg * TapeTiltShare;

        public static float TapeWidth(float wordsWidth) => Mathf.Max(TapeMinW, wordsWidth + TapePad);

        // The band (centred on 0,0, `w` wide): a soft wave along its top and bottom edges (each a pair of quadratic curves)
        public static List<Vector2> Band(float w, int perHalf = 8)
        {
            float x0 = -w / 2, x1 = w / 2, y0 = -TapeH / 2, y1 = TapeH / 2;
            var o = new List<Vector2>();
            // - top, left to right: up a wave over the first half, the mirror over the second (SVG Q ... T)
            for (int i = 0; i <= perHalf * 2; i++)
            {
                float t = (float)i / (perHalf * 2), x = Mathf.Lerp(x0, x1, t);
                o.Add(new Vector2(x, y0 - TapeWave * Mathf.Sin(t * 2f * Mathf.PI) * 0.5f));
            }
            for (int i = 0; i <= perHalf * 2; i++)
            {
                float t = (float)i / (perHalf * 2), x = Mathf.Lerp(x1, x0, t);
                o.Add(new Vector2(x, y1 + TapeWave * Mathf.Sin(t * 2f * Mathf.PI) * 0.5f));
            }
            return o;
        }

        // A folded tail at one end of a band `w` wide (side -1 left, +1 right): a notched swallowtail tucked under the band
        public static Vector2[] Tail(float w, int side)
        {
            float x = side * w / 2, y0 = -TapeH / 2, y1 = TapeH / 2, t = TapeTail, s = side;
            return new[]
            {
                new Vector2(x - s * 2, y0 + 3), new Vector2(x + s * (t + 4), y0 + 4), new Vector2(x + s * (t - 1), (y0 + y1) / 2 + 2),
                new Vector2(x + s * (t + 4), y1 + 3), new Vector2(x - s * 2, y1 + 1),
            };
        }
    }
}
