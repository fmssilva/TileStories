// The focus ring, painted outside its part by the look's gap and width.
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public class TsRing : VisualElement
    {
        public TsRing()
        {
            AddToClassList(TsParts.RingClass);
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Draw;
            RegisterCallback<AttachToPanelEvent>(_ => MarkDirtyRepaint());
        }

        private void Draw(MeshGenerationContext mgc)
        {
            var r = contentRect;
            if (r.width <= 0f || parent == null || !ThemeController.TryResolverFor(this, out var theme)) return;
            if (!theme.TryPixels("--ts-focus-gap", out float gap)) { theme.Missing("--ts-focus-gap"); return; }
            if (!theme.TryPixels("--ts-focus-width", out float width)) { theme.Missing("--ts-focus-width"); return; }
            if (width <= 0f) return;
            float grow = gap + width / 2f;
            float radius = Mathf.Min(parent.resolvedStyle.borderTopLeftRadius + grow, (r.height + 2f * grow) / 2f);
            var box = new Rect(r.x - grow, r.y - grow, r.width + 2f * grow, r.height + 2f * grow);
            var p = mgc.painter2D;
            p.lineWidth = width;
            p.strokeColor = resolvedStyle.color;
            p.BeginPath();
            p.MoveTo(new Vector2(box.xMin + radius, box.yMin));
            p.ArcTo(new Vector2(box.xMax, box.yMin), new Vector2(box.xMax, box.yMax), radius);
            p.ArcTo(new Vector2(box.xMax, box.yMax), new Vector2(box.xMin, box.yMax), radius);
            p.ArcTo(new Vector2(box.xMin, box.yMax), new Vector2(box.xMin, box.yMin), radius);
            p.ArcTo(new Vector2(box.xMin, box.yMin), new Vector2(box.xMax, box.yMin), radius);
            p.ClosePath();
            p.Stroke();
        }
    }
}
