// The Flourish (U-KIT-SEP 5a): curls, a long line, diamonds, drawn in.
// Two diamonds round a centre symbol, drawn in by a progress. Pure geometry in a 400 x 40 design box (the developer's dividers.jpg reference); the painter stretches the lines and keeps the curls' shape.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.LookKit
{
    public static class FlourishRule
    {
        public const float BoxHeight = 40f;
        public const float Mid = 20f;
        public const float LineStart = 34f;
        public const float CentreGap = 24f;
        public const float DotAt = 10f;
        public const float DotRadius = 1.8f;
        public const float DiamondNear = 6f, DiamondFar = 18f, DiamondHalf = 6f;
        public const float DiamondAlpha = 0.6f;
        public const int CurveSteps = 10;

        private static readonly Vector2[][] LeftCurls =
        {
            new[] { new Vector2(34, 20), new Vector2(22, 20), new Vector2(14, 14), new Vector2(18, 8), new Vector2(22, 3), new Vector2(30, 6), new Vector2(28, 11), new Vector2(26, 15), new Vector2(20, 13), new Vector2(22, 10) },
            new[] { new Vector2(34, 20), new Vector2(24, 22), new Vector2(20, 29), new Vector2(26, 32), new Vector2(31, 34), new Vector2(34, 28), new Vector2(30, 27) },
        };

        public static IEnumerable<List<Vector2>> Curls(float width, float scale, bool right)
        {
            foreach (var c in LeftCurls)
            {
                var points = new List<Vector2> { c[0] };
                for (int i = 1; i + 2 < c.Length; i += 3)
                    for (int s = 1; s <= CurveSteps; s++)
                        points.Add(Cubic(c[i - 1], c[i], c[i + 1], c[i + 2], s / (float)CurveSteps));
                for (int i = 0; i < points.Count; i++)
                {
                    var p = points[i] * scale;
                    points[i] = right ? new Vector2(width - p.x, p.y) : p;
                }
                yield return points;
            }
        }

        public static Vector2 Cubic(Vector2 a, Vector2 b, Vector2 c, Vector2 d, float t)
        {
            float u = 1f - t;
            return u * u * u * a + 3f * u * u * t * b + 3f * u * t * t * c + t * t * t * d;
        }

        public static List<Vector2> Part(List<Vector2> points, float share)
        {
            share = Mathf.Clamp01(share);
            if (share >= 1f || points.Count < 2) return points;
            float total = 0f;
            for (int i = 1; i < points.Count; i++) total += Vector2.Distance(points[i - 1], points[i]);
            float want = total * share, run = 0f;
            var cut = new List<Vector2> { points[0] };
            for (int i = 1; i < points.Count; i++)
            {
                float step = Vector2.Distance(points[i - 1], points[i]);
                if (run + step >= want)
                {
                    cut.Add(Vector2.Lerp(points[i - 1], points[i], step > 0f ? (want - run) / step : 1f));
                    return cut;
                }
                run += step;
                cut.Add(points[i]);
            }
            return cut;
        }

        public static Vector2 Wobble(Vector2 p, float amount, int seed) =>
            amount <= 0f ? p : p + new Vector2(0f, amount * Mathf.Sin(p.x * 0.21f + seed) * Mathf.Cos(p.x * 0.07f + seed * 0.5f));
    }

    public sealed class FlourishOptions
    {
        public Color Colour = Color.blue;
        public float Stroke = 1.6f;
        public float Progress = 1f;
        public float Wobble;
        public int Seed = 3;
    }

    public sealed class FlourishPainter : Manipulator
    {
        private FlourishOptions _options;

        public FlourishPainter(FlourishOptions options) => _options = options ?? new FlourishOptions();

        public FlourishOptions Options
        {
            get => _options;
            set { _options = value ?? new FlourishOptions(); Repaint(); }
        }

        public void Repaint() => target?.MarkDirtyRepaint();

        protected override void RegisterCallbacksOnTarget()
        {
            target.generateVisualContent += Draw;
            target.MarkDirtyRepaint();
        }

        protected override void UnregisterCallbacksFromTarget() => target.generateVisualContent -= Draw;

        private void Draw(MeshGenerationContext mgc)
        {
            var o = _options;
            var box = target.contentRect;
            if (box.width <= 0f || box.height <= 0f || o.Progress <= 0.001f) return;
            float k = box.height / FlourishRule.BoxHeight, w = box.width, mid = FlourishRule.Mid * k, centre = w / 2f;
            float p = Mathf.Clamp01(o.Progress);
            var painter = mgc.painter2D;
            painter.lineWidth = o.Stroke;
            painter.lineCap = LineCap.Round;
            painter.lineJoin = LineJoin.Round;
            painter.strokeColor = o.Colour;
            var lines = new[]
            {
                new List<Vector2> { new(FlourishRule.LineStart * k, mid), new(centre - FlourishRule.CentreGap * k, mid) },
                new List<Vector2> { new(w - FlourishRule.LineStart * k, mid), new(centre + FlourishRule.CentreGap * k, mid) },
            };
            foreach (var line in lines) Stroke(painter, Dense(line), p, o);
            foreach (bool right in new[] { false, true })
                foreach (var curl in FlourishRule.Curls(w, k, right)) Stroke(painter, curl, p, o);
            var dot = o.Colour;
            dot.a *= p;
            painter.fillColor = dot;
            foreach (float x in new[] { FlourishRule.DotAt * k, w - FlourishRule.DotAt * k })
            {
                painter.BeginPath();
                painter.Arc(new Vector2(x, mid), FlourishRule.DotRadius * k, 0f, 360f);
                painter.Fill();
            }
            var diamond = o.Colour;
            diamond.a *= p * FlourishRule.DiamondAlpha;
            painter.fillColor = diamond;
            foreach (float side in new[] { -1f, 1f })
            {
                float near = centre + side * FlourishRule.DiamondNear * k, far = centre + side * FlourishRule.DiamondFar * k, tip = (near + far) / 2f;
                painter.BeginPath();
                painter.MoveTo(new Vector2(far, mid));
                painter.LineTo(new Vector2(tip, mid - FlourishRule.DiamondHalf * k));
                painter.LineTo(new Vector2(near, mid));
                painter.LineTo(new Vector2(tip, mid + FlourishRule.DiamondHalf * k));
                painter.ClosePath();
                painter.Fill();
            }
        }

        private static List<Vector2> Dense(List<Vector2> line)
        {
            var points = new List<Vector2>();
            int steps = Mathf.Max(2, Mathf.CeilToInt(Vector2.Distance(line[0], line[1]) / 6f));
            for (int i = 0; i <= steps; i++) points.Add(Vector2.Lerp(line[0], line[1], i / (float)steps));
            return points;
        }

        private static void Stroke(Painter2D painter, List<Vector2> points, float progress, FlourishOptions o)
        {
            var part = FlourishRule.Part(points, progress);
            if (part.Count < 2) return;
            painter.BeginPath();
            painter.MoveTo(FlourishRule.Wobble(part[0], o.Wobble, o.Seed));
            for (int i = 1; i < part.Count; i++) painter.LineTo(FlourishRule.Wobble(part[i], o.Wobble, o.Seed));
            painter.Stroke();
        }
    }
}
