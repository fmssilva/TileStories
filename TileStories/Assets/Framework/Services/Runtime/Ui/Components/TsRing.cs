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
        private float _gap = 2f, _width = 2f;

        public TsRing()
        {
            AddToClassList(TsParts.RingClass);
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Draw;
            RegisterCallback<CustomStyleResolvedEvent>(_ =>
            {
                if (ThemeController.TryResolverFor(this, out var theme))
                {
                    if (theme.TryPixels("--ts-focus-gap", out float g)) _gap = g;
                    if (theme.TryPixels("--ts-focus-width", out float w)) _width = w;
                }
                MarkDirtyRepaint();
            });
        }

        private void Draw(MeshGenerationContext mgc)
        {
            var r = contentRect;
            if (r.width <= 0f || parent == null) return;
            float grow = _gap + _width / 2f;
            float radius = Mathf.Min(parent.resolvedStyle.borderTopLeftRadius + grow, (r.height + 2f * grow) / 2f);
            var box = new Rect(r.x - grow, r.y - grow, r.width + 2f * grow, r.height + 2f * grow);
            var p = mgc.painter2D;
            p.lineWidth = _width;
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
