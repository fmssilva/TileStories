// The Sub-row's one top line (SubRowEdgeRule): straight between the corners, in the level-2 light line's fade, clear at both ends
// (AT-126, AT-277; KIT-U4A: the arcs round the corners are gone); the close chevron sits on it.
using System.Linq;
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
            var edge = SubRowEdgeRule.Of(layout.width, corner, line, 0f, fade);
            if (!edge.Drawn || !theme.TryStops(LineRule.GlintFade, out var stops) || stops.stops == null) return;
            var at = stops.stops.Select(v => Mathf.Clamp01(v.x)).Distinct().OrderBy(x => x).ToList();
            if (at.Count < 2) return;
            var verts = new Vertex[at.Count * 2];
            var idx = new ushort[(at.Count - 1) * 6];
            var shape = stops.stops.ToArray();
            for (int i = 0; i < at.Count; i++)
            {
                float x = Mathf.Lerp(edge.X0, edge.X1, at[i]);
                var c = ink;
                c.a *= GlintRule.StopAt(shape, at[i]);
                verts[i * 2] = new Vertex { position = new Vector3(x, edge.Y - line * 0.5f, Vertex.nearZ), tint = c };
                verts[i * 2 + 1] = new Vertex { position = new Vector3(x, edge.Y + line * 0.5f, Vertex.nearZ), tint = c };
            }
            for (int i = 0; i < at.Count - 1; i++)
            {
                int v = i * 2, k = i * 6;
                idx[k] = (ushort)v; idx[k + 1] = (ushort)(v + 2); idx[k + 2] = (ushort)(v + 3);
                idx[k + 3] = (ushort)v; idx[k + 4] = (ushort)(v + 3); idx[k + 5] = (ushort)(v + 1);
            }
            var mesh = mgc.Allocate(verts.Length, idx.Length);
            mesh.SetAllVertices(verts);
            mesh.SetAllIndices(idx);
            Shown = edge;
            Drawn = edge.X1 - edge.X0;
        }
    }
}
