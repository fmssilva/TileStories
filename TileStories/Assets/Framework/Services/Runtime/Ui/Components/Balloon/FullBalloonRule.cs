// The Full balloon's geometry, pure (AT-23/26/33; the OT2-OT5 boards' O.turn, O.knot, O.along, O.ribbon), in its parent's px (y down):
using System;
using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Services
{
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

        public static float Turn(Vector2 centre, Vector2 toward, float cap = CapDeg)
        {
            float dx = toward.x - centre.x, dy = toward.y - centre.y;
            if (Mathf.Abs(dx) < 1e-4f && Mathf.Abs(dy) < 1e-4f) return 0f;
            float a = Mathf.Atan2(-dx, dy) * Mathf.Rad2Deg;
            return Mathf.Clamp(a, -cap, cap);
        }

        public static Vector2 Knot(Vector2 centre, float height, float deg)
        {
            float a = deg * Mathf.Deg2Rad, hh = height / 2f;
            return new Vector2(centre.x - Mathf.Sin(a) * hh, centre.y + Mathf.Cos(a) * hh);
        }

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

        public const int SwaySteps = 24;
        public const float SwayBow = 0.07f;
        public const float PlaceWaves = 3f;
        public const float PinWaves = 1f;

        public static List<Vector2> Sway(Vector2 from, Vector2 to, float waves, float bow = SwayBow)
        {
            var pts = new List<Vector2>(SwaySteps + 1);
            var d = to - from;
            float len = d.magnitude;
            if (len < 1e-3f) { pts.Add(from); pts.Add(to); return pts; }
            var side = new Vector2(-d.y, d.x) / len;
            for (int i = 0; i <= SwaySteps; i++)
            {
                float t = i / (float)SwaySteps;
                pts.Add(from + d * t + side * (Mathf.Sin(t * waves * Mathf.PI) * bow * len));
            }
            pts[0] = from;
            pts[SwaySteps] = to;
            return pts;
        }

        public static Color PinFace(Color hue, string words)
        {
            var w = (words ?? "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (w.Length != 3 || w[0] != "hsv" || !float.TryParse(w[1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float sat)
                || !float.TryParse(w[2], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float val)) return hue;
            Color.RGBToHSV(hue, out float h, out _, out _);
            return Color.HSVToRGB(h, Mathf.Clamp01(sat), Mathf.Clamp01(val));
        }

        public static float TapeTilt(float turnDeg) => turnDeg * TapeTiltShare;

        public static float TapeWidth(float wordsWidth) => Mathf.Max(TapeMinW, wordsWidth + TapePad);

        public static List<Vector2> Band(float w, int perHalf = 8)
        {
            float x0 = -w / 2, x1 = w / 2, y0 = -TapeH / 2, y1 = TapeH / 2;
            var o = new List<Vector2>();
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
