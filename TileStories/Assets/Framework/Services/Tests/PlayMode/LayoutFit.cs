// LayoutFit: the auto-fit walk over a drawn page tree.
// U-CL-PROP-MEDIA (21 Dec): a word wider than its box is clipped (unless an ellipsis or an end fade is asked); a one-word control with no side room is tight; words out of the
// drawn box round them spill; two in-flow controls side by side overlap; OutOf: a part past the drawn box it sits in. Each finding names the element, its words, its rects.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Tests
{
    public static class LayoutFit
    {
        private const float Slack = 1f;

        public static List<string> NoClipNoOverlap(VisualElement root)
        {
            var found = new List<string>();
            Walk(root, found);
            return found;
        }

        public static List<string> OutOf(VisualElement part, VisualElement box)
        {
            var found = new List<string>();
            if (part == null || box == null || !Shown(part)) return found;
            Rect p = part.worldBound, b = box.worldBound;
            if (p.xMin < b.xMin - Slack || p.xMax > b.xMax + Slack || p.yMin < b.yMin - Slack || p.yMax > b.yMax + Slack)
                found.Add("out: " + Name(part) + " " + p + " past " + Name(box) + " " + b);
            return found;
        }

        private static bool Shown(VisualElement e)
        {
            var s = e.resolvedStyle;
            return s.display == DisplayStyle.Flex && s.visibility == Visibility.Visible && s.opacity > 0.01f
                && e.worldBound.width > 0.5f && e.worldBound.height > 0.5f;
        }

        private static void Walk(VisualElement e, List<string> found)
        {
            if (!Shown(e)) return;
            if (e is TextElement text && Clipped(text, out float need)) found.Add("clip: " + Name(e) + " «" + text.text + "» needs " + need.ToString("0") + " in " + text.contentRect.width.ToString("0"));
            if ((e is TsPressable || e is Button) && Tight(e, out string tight)) found.Add("tight: " + Name(e) + " " + tight);
            if (e is TextElement spill && !string.IsNullOrWhiteSpace(spill.text) && Spills(spill, out var box)) found.Add("spill: " + Name(e) + " «" + spill.text + "» " + spill.worldBound + " out of " + Name(box) + " " + box.worldBound);
            var kids = e.hierarchy.Children().Where(k => Shown(k) && k.resolvedStyle.position == Position.Relative && Control(k)).ToList();
            for (int i = 0; i < kids.Count; i++)
                for (int j = i + 1; j < kids.Count; j++)
                {
                    var a = kids[i].worldBound;
                    var b = kids[j].worldBound;
                    float w = Mathf.Min(a.xMax, b.xMax) - Mathf.Max(a.xMin, b.xMin), h = Mathf.Min(a.yMax, b.yMax) - Mathf.Max(a.yMin, b.yMin);
                    if (w > Slack && h > Slack) found.Add("overlap: " + Name(kids[i]) + " " + a + " / " + Name(kids[j]) + " " + b);
                }
            foreach (var k in e.hierarchy.Children()) Walk(k, found);
        }

        private static bool Control(VisualElement e) => e is TsPressable || e is Button || e is TextElement;

        private static bool Clipped(TextElement t, out float need)
        {
            need = 0f;
            var s = t.resolvedStyle;
            if (string.IsNullOrWhiteSpace(t.text) || s.textOverflow == TextOverflow.Ellipsis || Faded(t.text)) return false;
            var parts = s.whiteSpace == WhiteSpace.NoWrap ? new[] { t.text } : t.text.Split(' ', '\n');
            foreach (string part in parts.Where(p => p.Trim() != ""))
                need = Mathf.Max(need, t.MeasureTextSize(part, 0f, VisualElement.MeasureMode.Undefined, 0f, VisualElement.MeasureMode.Undefined).x);
            return need > t.contentRect.width + Slack;
        }

        private static bool Faded(string markup)
        {
            var alphas = TsField.AlphasOf(markup);
            return alphas.Length > 0 && alphas[alphas.Length - 1] < 0.5f;
        }

        private static bool Tight(VisualElement control, out string why)
        {
            why = "";
            if (!Boxed(control)) return false;
            var words = control.Query<TextElement>().Where(t => t != control && !string.IsNullOrWhiteSpace(t.text) && !t.text.Trim().Contains(" ")
                && Shown(t) && t.resolvedStyle.textOverflow != TextOverflow.Ellipsis).First();
            if (words == null) return false;
            float gap = ThemeController.TryResolverFor(control, out var theme) && theme.TryPixels("--ts-space-1", out float px) ? px : 4f;
            float need = words.MeasureTextSize(words.text, 0f, VisualElement.MeasureMode.Undefined, 0f, VisualElement.MeasureMode.Undefined).x;
            float room = control.worldBound.width;
            why = "«" + words.text + "» needs " + need.ToString("0") + " + 2×" + gap.ToString("0") + " in " + room.ToString("0");
            return room < need + 2f * gap - Slack;
        }

        private static bool Boxed(VisualElement control)
        {
            return !(control is TsIconButton) && Drawn(control);
        }

        private static bool Spills(TextElement words, out VisualElement box)
        {
            box = null;
            for (VisualElement e = words; e != null; e = e.parent)
            {
                if (e.resolvedStyle.position == Position.Absolute) return false;
                if (e != words && (e is ScrollView || e.ClassListContains(ScrollView.viewportUssClassName)) && !Drawn(e)) return false;
                if (e != words && Drawn(e)) { box = e; break; }
            }
            if (box == null) return false;
            Rect w = words.worldBound, b = box.worldBound;
            return w.yMax > b.yMax + Slack || w.yMin < b.yMin - Slack || w.xMin < b.xMin - Slack || w.xMax > b.xMax + Slack;
        }

        private static bool Drawn(VisualElement e)
        {
            var s = e.resolvedStyle;
            return e.ClassListContains(TsSurface.Level) || s.backgroundColor.a > 0.01f || s.borderLeftWidth > 0f;
        }

        private static string Name(VisualElement e) => (e.name ?? "") + "[" + string.Join(" ", e.GetClasses().Take(3)) + "]";
    }
}
