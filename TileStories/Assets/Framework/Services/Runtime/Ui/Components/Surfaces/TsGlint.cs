// The glass glints child (AT-236/238): GlintRule's lines, streaks, stars and shine strokes for its host's volume kind, in front of
// Playful's hand line and behind the content; every value is a --ts-glint-* token of the look (0 or clear = off). TsVolume adds it.
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsGlint : VisualElement
    {
        public const string Block = "ts-glint";
        private const int Segments = 28;
        private const float StrokeWidth = 3f;

        private GlintSpec _spec;

        public GlintSpec Spec => _spec;

        public TsGlint()
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Draw;
            RegisterCallback<CustomStyleResolvedEvent>(_ => Refresh());
            RegisterCallback<AttachToPanelEvent>(_ => { parent?.RegisterCallback<GeometryChangedEvent>(Moved); Refresh(); });
            RegisterCallback<DetachFromPanelEvent>(_ => parent?.UnregisterCallback<GeometryChangedEvent>(Moved));
        }

        private void Moved(GeometryChangedEvent e) => MarkDirtyRepaint();

        public void Refresh()
        {
            var spec = new GlintSpec();
            if (ThemeController.TryResolverFor(this, out var theme))
            {
                spec.Line = Number(theme, "--ts-glint-line");
                spec.LineInset = Number(theme, "--ts-glint-line-inset");
                spec.LineY = Number(theme, "--ts-glint-line-y");
                spec.LineWidth = Number(theme, "--ts-glint-line-width");
                spec.Points = Number(theme, "--ts-glint-points");
                spec.Streak = Number(theme, "--ts-glint-streak");
                spec.Star = Number(theme, "--ts-glint-star");
                spec.HaloSize = Number(theme, "--ts-glint-halo-size");
                spec.Buttons = Number(theme, "--ts-glint-buttons") > 0f;
                spec.LowOnTop = Number(theme, "--ts-glint-low-top") > 0f;
                spec.Glint = Colour(theme, "--ts-glint");
                spec.Halo = Colour(theme, "--ts-glint-halo");
                spec.Stroke = Colour(theme, "--ts-glint-stroke");
            }
            _spec = spec;
            MarkDirtyRepaint();
        }

        private static float Number(ThemeResolver theme, string token) => theme.TryNumber(token, out float v) ? v : 0f;

        private static Color Colour(ThemeResolver theme, string token) => theme.TryColour(token, out var c) ? c : Color.clear;

        public GlintForm Form()
        {
            var host = parent;
            if (host == null) return GlintForm.None;
            TsVolume volume = null;
            foreach (var child in host.hierarchy.Children())
                if (child is TsVolume v) volume = v;
            if (volume == null || volume.resolvedStyle.display == DisplayStyle.None) return GlintForm.None;
            float w = host.layout.width, h = host.layout.height, r = host.resolvedStyle.borderTopLeftRadius;
            bool round = Mathf.Abs(w - h) < 1f && r >= h / 2f - 1f;
            switch (volume.Kind)
            {
                case "glass": case "world": case "solid": case "nested": case "live": return round ? GlintForm.Disc : GlintForm.Panel;
                case "control": case "raised": return round ? GlintForm.Disc : GlintForm.Button;
                default: return GlintForm.None;
            }
        }

        public GlintShape Shape()
        {
            var host = parent;
            if (host == null) return new GlintShape();
            var shape = GlintRule.Place(Form(), host.layout.width, host.layout.height, host.resolvedStyle.borderTopLeftRadius, _spec);
            // - the corner arc on plates, panels, bars and plain discs only, never on a nested part (chips, the ask bar) where it meets the
            //   first letter (V11 mock: !nested, G-A 8)
            foreach (var child in host.hierarchy.Children())
                if (child is TsVolume v && v.Kind == "nested") shape.Strokes.Clear();
            return shape;
        }

        private void Draw(MeshGenerationContext mgc)
        {
            var host = parent;
            if (host == null) return;
            var shape = Shape();
            var b = host.resolvedStyle;
            var origin = new Vector2(-b.borderLeftWidth, -b.borderTopWidth);
            foreach (var line in shape.Lines) Line(mgc, line, origin);
            if (_spec.Halo.a > 0f && _spec.HaloSize > 0f)
                foreach (var blob in shape.Blobs) Blob(mgc, blob, origin, _spec.Halo, _spec.HaloSize);
            foreach (var blob in shape.Blobs) Blob(mgc, blob, origin, _spec.Glint, 0f);
            foreach (var stroke in shape.Strokes) Stroke(mgc, stroke, origin);
        }

        // The lit line: faded in and out along its length; 1 pt = crisp, wider = a soft band round the line's middle (0 at its edges)
        private void Line(MeshGenerationContext mgc, GlintLine line, Vector2 o)
        {
            float[] at = { 0f, 0.3f, 0.7f, 1f };
            bool soft = line.Width > 1f;
            float mid = line.Y + 0.5f;
            float[] ys = soft ? new[] { mid - line.Width / 2f, mid, mid + line.Width / 2f } : new[] { line.Y, line.Y + 1f };
            int rows = ys.Length;
            var verts = new Vertex[4 * rows];
            var idx = new ushort[18 * (rows - 1)];
            for (int i = 0; i < 4; i++)
            {
                float x = o.x + Mathf.Lerp(line.X0, line.X1, at[i]);
                for (int r = 0; r < rows; r++)
                {
                    var c = _spec.Glint;
                    c.a *= i == 0 || i == 3 || soft && r != 1 ? 0f : line.Alpha;
                    verts[i * rows + r] = new Vertex { position = new Vector3(x, o.y + Mathf.Max(0f, ys[r]), Vertex.nearZ), tint = c };
                }
            }
            for (int s = 0; s < 3; s++)
                for (int r = 0; r < rows - 1; r++)
                {
                    int v = s * rows + r, k = (s * (rows - 1) + r) * 6;
                    idx[k] = (ushort)v; idx[k + 1] = (ushort)(v + rows); idx[k + 2] = (ushort)(v + rows + 1);
                    idx[k + 3] = (ushort)v; idx[k + 4] = (ushort)(v + rows + 1); idx[k + 5] = (ushort)(v + 1);
                }
            var mesh = mgc.Allocate(verts.Length, idx.Length);
            mesh.SetAllVertices(verts);
            mesh.SetAllIndices(idx);
        }

        private static void Blob(MeshGenerationContext mgc, GlintBlob blob, Vector2 o, Color colour, float grow)
        {
            var stops = blob.Stops;
            int rings = stops.Length / 2;
            var verts = new Vertex[1 + (rings - 1) * Segments];
            var idx = new System.Collections.Generic.List<ushort>();
            float rad = blob.Angle * Mathf.Deg2Rad, cos = Mathf.Cos(rad), sin = Mathf.Sin(rad);
            Vector2 centre = o + blob.Centre;
            verts[0] = new Vertex { position = new Vector3(centre.x, centre.y, Vertex.nearZ), tint = Tint(colour, GlintRule.AlphaAt(blob, 0f)) };
            for (int ring = 1; ring < rings; ring++)
            {
                float d = stops[ring * 2];
                var c = Tint(colour, GlintRule.AlphaAt(blob, d));
                for (int s = 0; s < Segments; s++)
                {
                    float a = s * Mathf.PI * 2f / Segments;
                    float x = Mathf.Cos(a) * (blob.Rx * d + grow), y = Mathf.Sin(a) * (blob.Ry * d + grow);
                    verts[1 + (ring - 1) * Segments + s] = new Vertex { position = new Vector3(centre.x + x * cos - y * sin, centre.y + x * sin + y * cos, Vertex.nearZ), tint = c };
                }
            }
            for (int s = 0; s < Segments; s++)
            {
                int n = (s + 1) % Segments;
                idx.Add(0); idx.Add((ushort)(1 + s)); idx.Add((ushort)(1 + n));
                for (int ring = 2; ring < rings; ring++)
                {
                    int inner = 1 + (ring - 2) * Segments, outer = 1 + (ring - 1) * Segments;
                    idx.Add((ushort)(inner + s)); idx.Add((ushort)(outer + s)); idx.Add((ushort)(outer + n));
                    idx.Add((ushort)(inner + s)); idx.Add((ushort)(outer + n)); idx.Add((ushort)(inner + n));
                }
            }
            var mesh = mgc.Allocate(verts.Length, idx.Count);
            mesh.SetAllVertices(verts);
            mesh.SetAllIndices(idx.ToArray());
        }

        private static Color Tint(Color c, float alpha) => new(c.r, c.g, c.b, c.a * alpha);

        private void Stroke(MeshGenerationContext mgc, GlintStroke s, Vector2 o)
        {
            var p = mgc.painter2D;
            Vector2 P(float x, float y) => o + s.At + new Vector2(x, y) * s.Scale;
            p.strokeColor = _spec.Stroke;
            p.lineWidth = StrokeWidth * s.Scale;
            p.lineCap = LineCap.Round;
            p.BeginPath();
            p.MoveTo(P(3f, 21f));
            p.BezierCurveTo(P(3f, 11f), P(8f, 4.5f), P(18f, 3.2f));
            p.Stroke();
            p.BeginPath();
            p.MoveTo(P(24f, 2.8f));
            p.LineTo(P(29f, 2.4f));
            p.Stroke();
        }
    }
}
