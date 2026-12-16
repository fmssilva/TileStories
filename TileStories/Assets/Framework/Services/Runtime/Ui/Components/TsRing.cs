using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The focus ring, painted outside its part by the look's gap and width.
    // The focus ring (the Lab's box-shadow 0 0 0 gap ground, 0 0 0 gap+width accent): a rounded line drawn OUTSIDE its part, the
    // part's own corner radius grown by the gap, in its colour. USS has no negative token offsets, so it is painted: Components.uss
    // gives it the colour; the gap and width are the look's --ts-focus-gap / --ts-focus-width (read through ThemeController). Shown
    // only on a focused part (:focus) or one marked focused (a gallery state).
    public class TsRing : VisualElement
    {
        public TsRing()
        {
            AddToClassList(TsParts.RingClass);
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Draw;
            // the ring holds no custom property of its own, so no CustomStyleResolvedEvent reaches it: it reads the look as it draws
            RegisterCallback<AttachToPanelEvent>(_ => MarkDirtyRepaint());
        }

        private void Draw(MeshGenerationContext mgc)
        {
            var r = contentRect;
            if (r.width <= 0f || parent == null || !ThemeController.TryResolverFor(this, out var theme)) return;
            // the look's gap and width (C2-3, U-CL K9b: no fallback of its own; a look without them draws no ring and logs it once)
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
