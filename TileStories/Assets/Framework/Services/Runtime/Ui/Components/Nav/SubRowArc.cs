// The Sub-row's one top line (SubRowEdgeRule): straight between the corners on the rule edge, run to the tips, round the corners and
// fade along the arc on an arc edge (AT-126, A16, AT-219). Its ink is the line's own token (--ts-subrow-line, OT-127, AT-217).
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public sealed class SubRowArc : VisualElement
    {
        public const string ColourToken = "--ts-subrow-line", WidthToken = "--ts-subrow-row-edge", FadeToken = "--ts-subrow-arc-fade", SweepToken = "--ts-subrow-arc-sweep";

        private bool _straight = true;

        public SubRowArc()
        {
            AddToClassList(SubRowView.Block + "__arc");
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Paint;
            RegisterCallback<GeometryChangedEvent>(_ => MarkDirtyRepaint());
            RegisterCallback<CustomStyleResolvedEvent>(_ => MarkDirtyRepaint());
        }

        public bool Straight { get => _straight; set { if (_straight == value) return; _straight = value; MarkDirtyRepaint(); } }

        public float Drawn { get; private set; }
        public float Sweep { get; private set; }
        public SubRowEdgeRule.Edge Shown { get; private set; }

        private void Paint(MeshGenerationContext mgc)
        {
            Drawn = 0f;
            Sweep = 0f;
            var box = parent;
            if (box == null || !ThemeController.TryResolverFor(this, out var theme)) return;
            if (!theme.TryColour(ColourToken, out var ink)) { theme.Missing(ColourToken); return; }
            if (!theme.TryPixels(WidthToken, out float line)) { theme.Missing(WidthToken); return; }
            if (!theme.TryNumber(FadeToken, out float fade)) { theme.Missing(FadeToken); return; }
            if (!theme.TryNumber(SweepToken, out float sweep)) { theme.Missing(SweepToken); return; }
            if (float.IsNaN(layout.height) || layout.height < 1f) return;
            float corner = Mathf.Min(box.resolvedStyle.borderTopLeftRadius, layout.height / 2f);
            var edge = SubRowEdgeRule.Of(layout.width, corner, line, _straight ? 0f : sweep, fade);
            if (!edge.Drawn) return;
            var p = mgc.painter2D;
            p.lineWidth = line;
            p.lineCap = LineCap.Round;
            p.strokeColor = ink;
            p.BeginPath();
            p.MoveTo(new Vector2(edge.X0, edge.Y));
            p.LineTo(new Vector2(edge.X1, edge.Y));
            p.Stroke();
            for (int i = 0; i < edge.Right.Count; i++)
            {
                var c = ink;
                c.a *= edge.Right[i].Alpha;
                p.strokeColor = c;
                Corner(p, edge.RightCentre, edge.Radius, edge.Right[i].From, edge.Right[i].To);
                Corner(p, edge.LeftCentre, edge.Radius, edge.Left[i].From, edge.Left[i].To);
            }
            Shown = edge;
            Drawn = edge.X1 - edge.X0;
            Sweep = edge.Right.Count > 0 ? edge.Right[edge.Right.Count - 1].To + 90f : 0f;
        }

        private static void Corner(Painter2D p, Vector2 centre, float r, float from, float to)
        {
            p.BeginPath();
            p.Arc(centre, r, from, to);
            p.Stroke();
        }
    }
}
