// The fine mosaic (U-KIT-SEP 4c): two rows of round tesserae.
// On the Mosaic's weave, the ends fading out; slid by Offset (Drift).
// Pure numbers from the study (separators.html mosaic(rows 2, round)); the painter draws discs with Painter2D, nothing per frame but a repaint.
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.LookKit
{
    public static class DotRowRule
    {
        public const int Rows = 2;
        public const int Period = MosaicRule.Period;
        public const float Pitch = MosaicRule.Pitch;
        public const float Radius = 2.6f;
        public const float FadeShare = 0.18f;
        public const float Height = Rows * Pitch;

        public static float AlphaOf(int column, int row)
        {
            float half = (Rows - 1) / 2f;
            float middle = half + half * 0.97f * Mathf.Sin(2f * Mathf.PI * column / Period);
            float d = Mathf.Abs(row - middle);
            return d < 0.8f ? 0.92f : d < 1.7f ? 0.42f : 0.14f;
        }

        public static float EndFade(float share) =>
            share <= 0f || share >= 1f ? 0f : Mathf.Clamp01(Mathf.Min(share, 1f - share) / FadeShare);
    }

    public sealed class DotRowOptions
    {
        public Color Colour = Color.blue;
        public float Offset;
        public System.Func<int, float> AlphaOf;
    }

    public sealed class DotRowPainter : Manipulator
    {
        private DotRowOptions _options;

        public DotRowPainter(DotRowOptions options) => _options = options ?? new DotRowOptions();

        public DotRowOptions Options
        {
            get => _options;
            set { _options = value ?? new DotRowOptions(); Repaint(); }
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
            if (box.width <= 0f) return;
            float period = DotRowRule.Period * DotRowRule.Pitch;
            float shift = Mathf.Repeat(o.Offset, period);
            int count = Mathf.CeilToInt((box.width + shift) / DotRowRule.Pitch) + 1;
            float top = box.yMin + (box.height - DotRowRule.Height) / 2f;
            var painter = mgc.painter2D;
            for (int c = 0; c < count; c++)
            {
                float x = box.xMin - shift + c * DotRowRule.Pitch + DotRowRule.Pitch / 2f;
                float fade = DotRowRule.EndFade((x - box.xMin) / box.width);
                int shown = Mathf.FloorToInt((x - box.xMin) / DotRowRule.Pitch);
                float reveal = o.AlphaOf?.Invoke(Mathf.Max(0, shown)) ?? 1f;
                if (fade <= 0.001f || reveal <= 0.001f) continue;
                for (int r = 0; r < DotRowRule.Rows; r++)
                {
                    var colour = o.Colour;
                    colour.a *= DotRowRule.AlphaOf(c % DotRowRule.Period, r) * fade * reveal;
                    painter.fillColor = colour;
                    painter.BeginPath();
                    painter.Arc(new Vector2(x, top + r * DotRowRule.Pitch + DotRowRule.Pitch / 2f), DotRowRule.Radius, 0f, 360f);
                    painter.Fill();
                }
            }
        }
    }
}
