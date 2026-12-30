// The beacon (H5): a place to go to; asked of Helpers.Show.
// A gold disc with an ink rim (Premium) or a gold star (Playful), and --ts-cmp-helper-ripples rings spreading from it each pulse;
// under the motion gate the rings stand still (Calm after one pulse, Reduced at once). At(null) hides it.
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public sealed class HelperBeacon : VisualElement
    {
        public const string Block = "ts-helper-beacon";
        public static float Disc => KitTheme.Number("--ts-cmp-helper-beacon");
        public static float Reach => KitTheme.Number("--ts-cmp-helper-ripple");
        public static int Ripples => Mathf.RoundToInt(KitTheme.Number("--ts-cmp-helper-ripples"));

        private readonly IVisualElementScheduledItem _tick;
        private double _since = double.NaN;

        public HelperBeacon()
        {
            name = "helper-beacon";
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            style.position = Position.Absolute;
            style.display = DisplayStyle.None;
            generateVisualContent += Paint;
            _tick = schedule.Execute(MarkDirtyRepaint).Every(UiMotion.PaintMs);
            _tick.Pause();
        }

        public Vector2? Centre { get; private set; }
        public double? Pinned { get; set; }
        public HelperPace Pace { get; private set; }
        public bool Star { get; private set; }
        public Color Gold { get; private set; }
        public Color Ink { get; private set; }

        public void At(Vector2? centre)
        {
            Centre = centre;
            style.display = centre.HasValue ? DisplayStyle.Flex : DisplayStyle.None;
            if (!centre.HasValue)
            {
                _since = double.NaN;
                _tick.Pause();
                return;
            }
            float size = Disc + 2f * Reach;
            style.width = style.height = size;
            style.left = centre.Value.x - size / 2f;
            style.top = centre.Value.y - size / 2f;
            if (double.IsNaN(_since)) _since = Time.unscaledTimeAsDouble;
            _tick.Resume();
            MarkDirtyRepaint();
        }

        public double Phase(int ring)
        {
            var k = Helpers.Timing;
            double age = Pinned ?? Time.unscaledTimeAsDouble - (double.IsNaN(_since) ? Time.unscaledTimeAsDouble : _since);
            Pace = HelperLookRule.PaceOf(UiMotion.Of(this, MotionRule.Cue), UiMotion.LevelAt(this).Calm);
            int n = Mathf.Max(1, Ripples);
            if (!HelperLookRule.Moving(Pace, age, k)) return (ring + 1.0) / (n + 1.0);
            double p = k.Pulse > 0 ? age / k.Pulse + (double)ring / n : 0;
            return p - System.Math.Floor(p);
        }

        private void Paint(MeshGenerationContext mgc)
        {
            if (!Centre.HasValue || !ThemeController.TryResolverFor(this, out var theme)) return;
            Gold = theme.TryColour("--ts-wall-mark", out var g) ? g : Gold;
            Ink = theme.TryColour("--ts-line-ink", out var ink) ? ink : Gold;
            Star = !theme.TryNumber(GlassRule.Opacity, out _);
            float line = theme.TryPixels(TsIcon.StrokeToken, out float w) ? w : KitTheme.Number(TsIcon.StrokeToken);
            var c = contentRect.center;
            float r = Disc / 2f;
            var p = mgc.painter2D;
            int n = Mathf.Max(1, Ripples);
            for (int i = 0; i < n; i++)
            {
                float phase = (float)Phase(i);
                var ring = Gold;
                ring.a *= 1f - phase;
                p.strokeColor = ring;
                p.lineWidth = line;
                p.BeginPath();
                p.Arc(c, r + Reach * phase, 0f, 360f);
                p.Stroke();
            }
            if (!HelperLookRule.Moving(Pace, Pinned ?? Time.unscaledTimeAsDouble - _since, Helpers.Timing)) _tick.Pause();
            p.fillColor = Gold;
            p.strokeColor = Ink;
            p.lineWidth = line;
            p.BeginPath();
            if (Star)
            {
                const int points = 5;
                for (int j = 0; j <= points * 2; j++)
                {
                    float a = Mathf.PI * j / points - Mathf.PI / 2f, radius = j % 2 == 0 ? r + line : r / 2f;
                    var pt = c + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius;
                    if (j == 0) p.MoveTo(pt); else p.LineTo(pt);
                }
                p.ClosePath();
            }
            else p.Arc(c, r, 0f, 360f);
            p.Fill();
            p.Stroke();
        }
    }
}
