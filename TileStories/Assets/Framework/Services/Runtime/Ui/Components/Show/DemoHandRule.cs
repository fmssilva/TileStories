using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Services
{
    // The App tab's «Demo hand» (1.2.4, DC-164, DC-179, DC-218; the Lab's guide/demo-hand.js + guide/tour-scroll.js): its numbers and its
    // geometry, pure. The hand is the guidance finger drawn small (30 x 39 pt, its tip at 10.5, 3), white at most 72 % with a dark edge;
    // it glides in from 88 pt away on a slight arc (a quadratic Bezier, the control the midpoint pushed 14 pt sideways, ease-out cubic,
    // 0.62 s) with a 90 ms trail, presses (0.12 s, scale 0.86), the press leaves a grey ring (44 pt, from 0.35, fading in 0.36 s), the
    // real tap 0.14 s after the press, then a 0.06 s wait and the lift (0.26 s, 12 pt back the way it came, fading). It comes from the side
    // that covers no words being read: below right first (a right thumb), then the other angles in order, the least overlap with the
    // words' boxes + 40 a pt past the screen's 4 pt margin + 0.5 per angle's place; turned towards its target by 0.6 of the raw angle,
    // at most 45 degrees. A scroll the app makes for it takes clamp(450 + 0.75 x distance, 500, 1200) ms; a pill (46 x 26) bobs 4 pt
    // every 0.5 s while it moves (never a target). Clients: the guide's show (GuideShowDirector), tours, «Show me», the Lay it on the
    // wall game's hints.
    public static class DemoHandRule
    {
        public const float Width = 30f, Height = 39f, TipX = 10.5f, TipY = 3f;
        public const float From = 88f, Bend = 14f;
        public static float MaxOpacity => KitTheme.Number("--ts-demo-hand-opacity");
        public static float PressScale => KitTheme.Number("--ts-demo-hand-press-scale");
        public static float LiftPx => KitTheme.Number("--ts-demo-hand-lift");
        public static float GlideS => KitTheme.Number("--ts-duration-demo-hand-glide");
        public static float PressS => KitTheme.Number("--ts-duration-demo-hand-press");
        public static float UpS => KitTheme.Number("--ts-duration-demo-hand-up");
        public static float WaitS => KitTheme.Number("--ts-duration-demo-hand-wait");
        public static float LiftS => KitTheme.Number("--ts-duration-demo-hand-lift");
        public static float TrailS => KitTheme.Number("--ts-duration-demo-hand-trail");
        public static float RippleSize => KitTheme.Number("--ts-demo-hand-ripple");
        public static float RippleFrom => KitTheme.Number("--ts-demo-hand-ripple-from");
        public static float RippleS => KitTheme.Number("--ts-duration-demo-hand-ripple");
        // Between two steps; the hand Off: the wait before the step alone
        public static float BetweenS => KitTheme.Number("--ts-duration-demo-hand-between");
        public static float HandOffS => KitTheme.Number("--ts-duration-demo-hand-off");
        public static float PillWidth => KitTheme.Number("--ts-demo-hand-pill-w");
        public static float PillHeight => KitTheme.Number("--ts-demo-hand-pill-h");
        public static float PillBob => KitTheme.Number("--ts-demo-hand-pill-bob");
        public static float PillBobS => KitTheme.Number("--ts-duration-demo-hand-pill-bob");
        // The pill's height in the view that scrolls: low moving down, high moving up (clear of the bar and the guide's Mini)
        public static float PillLow => KitTheme.Number("--ts-demo-hand-pill-low");
        public static float PillHigh => KitTheme.Number("--ts-demo-hand-pill-high");
        public static float ScrollMinMs => KitTheme.Number("--ts-demo-hand-scroll-min-ms");
        public static float ScrollMaxMs => KitTheme.Number("--ts-demo-hand-scroll-max-ms");
        public static float ScrollBaseMs => KitTheme.Number("--ts-demo-hand-scroll-base-ms");
        public static float ScrollMsPerPt => KitTheme.Number("--ts-demo-hand-scroll-ms-per-pt");
        public const float EdgeMargin = 4f, EdgeCost = 40f, OrderCost = 0.5f, TurnShare = 0.6f, MaxTurn = 45f;
        // The drag form (MD-156, the Best of's 3D and 360 tiles): a 40 pt ring drags for 3 s, then fades in the lift's time (MD-685: 0.55, measured on m10_b_motion)
        public static float RingSize => KitTheme.Number("--ts-demo-hand-ring");
        public static float DragS => KitTheme.Number("--ts-duration-demo-hand-drag");
        public static float RingOpacity => KitTheme.Number("--ts-demo-hand-ring-opacity");
        public static float VeilShare => KitTheme.Number("--ts-demo-hand-veil-share");
        public static float TrailShare => KitTheme.Number("--ts-demo-hand-trail-share");
        public static float RippleEdgeShare => KitTheme.Number("--ts-demo-hand-ripple-edge-share");
        public static float EdgeShare => KitTheme.Number("--ts-demo-hand-edge-share");
        public const string RingToken = "--ts-demo-ring", VeilToken = "--ts-demo-veil", TrailToken = "--ts-demo-trail", RippleEdgeToken = "--ts-demo-ripple-edge", EdgeToken = "--ts-demo-edge";

        // The start angles tried, in order (degrees, 0 = right, 90 = below): below right first
        public static readonly IReadOnlyList<float> Angles = new[] { 55f, 125f, 25f, 155f, 90f, -35f, -145f, 0f, 180f, -90f };

        // One tap's time in all: glide, press, the tap's wait, the pause, the lift
        public static float TapS => GlideS + PressS + UpS + WaitS + LiftS;

        // Where the glide starts for the tip at `tip`: the start, its angle (one of Angles) and the hand's turn (degrees)
        public readonly struct Start
        {
            public readonly Vector2 From;
            public readonly float Angle, Turn, Cost;
            public Start(Vector2 from, float angle, float turn, float cost) { From = from; Angle = angle; Turn = turn; Cost = cost; }
        }

        // The start that covers the fewest words (`words`: the boxes of the words being read) and stays on `screen`
        public static Start Approach(Vector2 tip, Rect screen, IReadOnlyList<Rect> words = null)
        {
            Start best = default;
            bool any = false;
            for (int k = 0; k < Angles.Count; k++)
            {
                float a = Angles[k] * Mathf.Deg2Rad;
                var from = new Vector2(tip.x + Mathf.Cos(a) * From, tip.y + Mathf.Sin(a) * From);
                float turn = Turn(from, tip);
                float cost = 0f;
                foreach (float u in new[] { 0f, 0.5f, 1f })
                {
                    var box = Box(Vector2.Lerp(from, tip, u), turn);
                    if (words != null)
                        foreach (var w in words) cost += Overlap(box, w);
                    cost += (Mathf.Max(0f, screen.xMin + EdgeMargin - box.xMin) + Mathf.Max(0f, box.xMax - (screen.xMax - EdgeMargin))
                        + Mathf.Max(0f, screen.yMin + EdgeMargin - box.yMin) + Mathf.Max(0f, box.yMax - (screen.yMax - EdgeMargin))) * EdgeCost;
                }
                cost += k * OrderCost;
                if (!any || cost < best.Cost) best = new Start(from, Angles[k], turn, cost);
                any = true;
            }
            return best;
        }

        // The hand's turn when it travels from `from` to `tip`: pointing along the way, 0.6 of it, within +-45 degrees
        public static float Turn(Vector2 from, Vector2 tip)
        {
            float raw = Mathf.Atan2(tip.y - from.y, tip.x - from.x) * Mathf.Rad2Deg + 90f;
            if (raw > 180f) raw -= 360f;
            return Mathf.Clamp(raw * TurnShare, -MaxTurn, MaxTurn);
        }

        // The hand's box with its tip at `tip`, turned `turn` degrees about the tip
        public static Rect Box(Vector2 tip, float turn)
        {
            float a = turn * Mathf.Deg2Rad, c = Mathf.Cos(a), s = Mathf.Sin(a);
            float minX = float.MaxValue, minY = float.MaxValue, maxX = float.MinValue, maxY = float.MinValue;
            foreach (var k in new[] { new Vector2(-TipX, -TipY), new Vector2(Width - TipX, -TipY), new Vector2(Width - TipX, Height - TipY), new Vector2(-TipX, Height - TipY) })
            {
                float x = tip.x + k.x * c - k.y * s, y = tip.y + k.x * s + k.y * c;
                minX = Mathf.Min(minX, x); maxX = Mathf.Max(maxX, x); minY = Mathf.Min(minY, y); maxY = Mathf.Max(maxY, y);
            }
            return Rect.MinMaxRect(minX, minY, maxX, maxY);
        }

        public static float Overlap(Rect a, Rect b) =>
            Mathf.Max(0f, Mathf.Min(a.xMax, b.xMax) - Mathf.Max(a.xMin, b.xMin)) * Mathf.Max(0f, Mathf.Min(a.yMax, b.yMax) - Mathf.Max(a.yMin, b.yMin));

        // The arc's control point: the midpoint pushed Bend sideways
        public static Vector2 Control(Vector2 from, Vector2 tip)
        {
            var mid = (from + tip) / 2f;
            float d = Mathf.Max(1e-3f, Vector2.Distance(from, tip));
            var normal = new Vector2(-(tip.y - from.y) / d, (tip.x - from.x) / d);
            return mid + normal * Bend;
        }

        // The tip at time share u (0-1) of the glide: eased out (cubic) along the arc
        public static Vector2 Glide(Vector2 from, Vector2 tip, float u)
        {
            float e = OutCubic(Mathf.Clamp01(u)), k = 1f - e;
            var c = Control(from, tip);
            return k * k * from + 2f * k * e * c + e * e * tip;
        }

        // The hand's opacity at share u of the glide: up to MaxOpacity in its first 20 %
        public static float GlideOpacity(float u) => Mathf.Min(MaxOpacity, Mathf.Clamp01(u) * 3.6f);

        // The press: the hand's scale at share u
        public static float PressScaleAt(float u) => 1f - (1f - PressScale) * Mathf.Clamp01(u);

        // The ring the press leaves at share u of its time: its scale (0.35 -> 1) and opacity (1 -> 0, held to 45 %)
        public static float RippleScale(float u) => Mathf.Lerp(RippleFrom, 1f, OutCubic(Mathf.Clamp01(u)));
        public static float RippleOpacity(float u) => u < 0.45f ? Mathf.Lerp(1f, 0.85f, u / 0.45f) : Mathf.Lerp(0.85f, 0f, (u - 0.45f) / 0.55f);

        // The lift at share u: LiftPx back the way it came, fading
        public static Vector2 Lift(Vector2 from, Vector2 tip, float u)
        {
            var dir = from - tip;
            dir = dir.sqrMagnitude > 1e-6f ? dir.normalized : new Vector2(0.6f, 0.8f);
            return tip + dir * LiftPx * Mathf.Clamp01(u);
        }

        public static float LiftOpacity(float u) => MaxOpacity * (1f - Mathf.Clamp01(u));

        // The drag form at share u of DragS (past 1: the fade): the ring eased in-out from `from` to `to`, whole while it drags, then
        // fading out in LiftS (the lift's curve, from full); at rest on `to`
        public static (Vector2 Position, float Opacity) Drag(Vector2 from, Vector2 to, float u)
        {
            var at = Vector2.Lerp(from, to, InOutCubic(u));
            if (u <= 1f) return (at, 1f);
            return (at, LiftOpacity((u - 1f) * DragS / LiftS) / MaxOpacity);
        }

        // A scroll the app makes for the hand, by its distance (pt): seconds
        public static float ScrollSeconds(float distance) =>
            Mathf.Clamp(ScrollBaseMs + Mathf.Abs(distance) * ScrollMsPerPt, ScrollMinMs, ScrollMaxMs) / 1000f;

        // The scroll's ease (cubic in-out)
        public static float InOutCubic(float u)
        {
            u = Mathf.Clamp01(u);
            return u < 0.5f ? 4f * u * u * u : 1f - Mathf.Pow(-2f * u + 2f, 3f) / 2f;
        }

        // The pill's bob at time t (s): 0 -> PillBob -> 0 every PillBobS
        public static float PillOffset(float t) => PillBob * (0.5f - 0.5f * Mathf.Cos(2f * Mathf.PI * t / PillBobS));

        public static float OutCubic(float u) => 1f - Mathf.Pow(1f - Mathf.Clamp01(u), 3f);
    }
}
