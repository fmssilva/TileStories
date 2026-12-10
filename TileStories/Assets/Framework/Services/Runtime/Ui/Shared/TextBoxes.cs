// The boxes the words in view take on the screen, measured from each text's own layout (never estimated).
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // Every text drawn under `root` and inside `clip` (panel space), each as the box its words fill: the element's content box cut to the
    // text's measured size (its widest line, its lines' height) at its alignment. A thing that must never cover words (Azu on the card,
    // DC-194; the demo hand's approach) keeps off these boxes.
    public static class TextBoxes
    {
        public static List<Rect> Seen(VisualElement root, Rect clip)
        {
            var list = new List<Rect>();
            if (root?.panel == null) return list;
            root.Query<TextElement>().ForEach(t =>
            {
                if (string.IsNullOrWhiteSpace(t.text) || t.resolvedStyle.display == DisplayStyle.None || t.resolvedStyle.visibility == Visibility.Hidden
                    || t.resolvedStyle.opacity <= 0.01f) return;
                if (!Drawn(t, root)) return;
                var box = Of(t);
                if (box.width <= 0f || float.IsNaN(box.x) || !box.Overlaps(clip)) return;
                list.Add(box);
            });
            return list;
        }

        // Drawn: no parent up to `root` hidden or faded out
        private static bool Drawn(VisualElement e, VisualElement root)
        {
            for (var a = e.parent; a != null && a != root; a = a.parent)
                if (a.resolvedStyle.display == DisplayStyle.None || a.resolvedStyle.visibility == Visibility.Hidden || a.resolvedStyle.opacity <= 0.01f) return false;
            return true;
        }

        // One text's words box (panel space)
        public static Rect Of(TextElement t)
        {
            var content = t.contentRect;
            if (float.IsNaN(content.width) || content.width <= 0f) return Rect.zero;
            var size = t.MeasureTextSize(t.text, content.width, VisualElement.MeasureMode.AtMost, 0f, VisualElement.MeasureMode.Undefined);
            float w = Mathf.Min(size.x, content.width), h = Mathf.Min(size.y, Mathf.Max(content.height, size.y));
            float x = content.x, y = content.y;
            switch (t.resolvedStyle.unityTextAlign)
            {
                case TextAnchor.UpperCenter: case TextAnchor.MiddleCenter: case TextAnchor.LowerCenter: x += (content.width - w) * 0.5f; break;
                case TextAnchor.UpperRight: case TextAnchor.MiddleRight: case TextAnchor.LowerRight: x += content.width - w; break;
            }
            switch (t.resolvedStyle.unityTextAlign)
            {
                case TextAnchor.MiddleLeft: case TextAnchor.MiddleCenter: case TextAnchor.MiddleRight: y += (content.height - h) * 0.5f; break;
                case TextAnchor.LowerLeft: case TextAnchor.LowerCenter: case TextAnchor.LowerRight: y += content.height - h; break;
            }
            var a = t.LocalToWorld(new Vector2(x, y));
            var b = t.LocalToWorld(new Vector2(x + w, y + h));
            return Rect.MinMaxRect(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y));
        }
    }
}
