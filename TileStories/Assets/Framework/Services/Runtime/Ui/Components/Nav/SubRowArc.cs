// The Sub-row's top line run to its tips, round the corners, fading along the arc.
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public sealed class SubRowArc : VisualElement
    {
        public const string ColourToken = "--ts-accent", WidthToken = "--ts-subrow-row-edge", FadeToken = "--ts-subrow-arc-fade";
        public const int Steps = 12;

        public SubRowArc()
        {
            AddToClassList(SubRowView.Block + "__arc");
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Paint;
            RegisterCallback<GeometryChangedEvent>(_ => MarkDirtyRepaint());
            RegisterCallback<CustomStyleResolvedEvent>(_ => MarkDirtyRepaint());
        }

        public float Drawn { get; private set; }

        private void Paint(MeshGenerationContext mgc)
        {
            Drawn = 0f;
            var box = parent;
            if (box == null || !ThemeController.TryResolverFor(this, out var theme) || !theme.TryColour(ColourToken, out var ink)) return;
            float w = layout.width, h = layout.height;
            if (float.IsNaN(w) || w < 1f || h < 1f) return;
            // the look's line and fade (U-CL K9b, C2-3: no fallback of its own; a look without them draws no arc and logs it once)
            if (!theme.TryPixels(WidthToken, out float line)) { theme.Missing(WidthToken); return; }
            if (!theme.TryNumber(FadeToken, out float fade)) { theme.Missing(FadeToken); return; }
            if (line <= 0f) return;
            fade = Mathf.Clamp01(fade);
            float r = Mathf.Min(box.resolvedStyle.borderTopLeftRadius, Mathf.Min(w, h) / 2f) - line / 2f;
            if (r <= 0f) return;
            float y = line / 2f, x0 = line / 2f + r, x1 = w - line / 2f - r;
            var p = mgc.painter2D;
            p.lineWidth = line;
            p.lineCap = LineCap.Round;
            p.strokeColor = ink;
            p.BeginPath();
            p.MoveTo(new Vector2(x0, y));
            p.LineTo(new Vector2(x1, y));
            p.Stroke();
            for (int i = 0; i < Steps; i++)
            {
                float a0 = 90f * i / Steps, a1 = 90f * (i + 1) / Steps;
                var c = ink;
                c.a *= Mathf.Lerp(1f, 1f - fade, (i + 0.5f) / Steps);
                p.strokeColor = c;
                Corner(p, new Vector2(x1, y + r), r, -90f + a0, -90f + a1);
                Corner(p, new Vector2(x0, y + r), r, -90f - a1, -90f - a0);
            }
            Drawn = x1 - x0;
        }

        private static void Corner(Painter2D p, Vector2 centre, float r, float from, float to)
        {
            p.BeginPath();
            p.Arc(centre, r, from, to);
            p.Stroke();
        }
    }
}
