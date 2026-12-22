// The glass glints child (AT-236/238): GlintRule's lights, before the hand line.
// Every value a --ts-glint-* token (0 or clear = off); on a level surface the volume's LinePick says which light it wears (light line, disc arc,
// state halo, Playful's CTA ticks at a corner, never on a disc: U-KIT-FIX-C); it draws the volume's outline on top, above the CTA's lights.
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
        private Color _line, _state;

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
                _line = Colour(theme, LineRule.GlintLine);
                spec.Line = _line.a > 0f ? 1f : 0f;
                spec.LineInset = Number(theme, LineRule.GlintInset);
                spec.LineY = Pixels(theme, LineRule.GlintY);
                spec.LineWidth = Pixels(theme, LineRule.GlintWidth);
                spec.Fade = theme.TryStops(LineRule.GlintFade, out var fade) && fade.stops != null ? fade.stops.ToArray() : null;
                spec.ArcWidth = Pixels(theme, LineRule.ArcWidth);
                spec.ArcX = Number(theme, LineRule.ArcX);
                spec.ArcY = Number(theme, LineRule.ArcY);
                spec.ArcW = Number(theme, LineRule.ArcW);
                spec.ArcH = Number(theme, LineRule.ArcH);
                spec.ArcTurn = Number(theme, LineRule.ArcTurn);
                spec.ArcAlpha = Number(theme, LineRule.ArcAlpha);
                _state = StateHue(theme);
                spec.StateLine = Pixels(theme, LineRule.StateLine);
                spec.StateInset = Number(theme, LineRule.StateInset);
                spec.StateGlow = Pixels(theme, LineRule.StateGlow);
                spec.StatePool = Pixels(theme, LineRule.StatePool);
                spec.StatePoolDrop = Pixels(theme, LineRule.StatePoolDrop);
                spec.StatePoolInset = Number(theme, LineRule.StatePoolInset);
                spec.StatePoolAlpha = Number(theme, LineRule.StatePoolAlpha);
                spec.Points = Number(theme, "--ts-glint-points");
                spec.Streak = Number(theme, "--ts-glint-streak");
                spec.Star = Number(theme, "--ts-glint-star");
                spec.HaloSize = Number(theme, "--ts-glint-halo-size");
                spec.Buttons = Number(theme, "--ts-glint-buttons") > 0f;
                spec.LowOnTop = Number(theme, "--ts-glint-low-top") > 0f;
                spec.Glint = Colour(theme, "--ts-line-glint");
                spec.Halo = Colour(theme, "--ts-glint-halo");
                spec.Stroke = Colour(theme, "--ts-glint-stroke");
            }
            _spec = spec;
            MarkDirtyRepaint();
        }

        private Color StateHue(ThemeResolver theme)
        {
            for (var e = parent; e != null; e = e.parent)
                if (e.ClassListContains(TsSurface.Level))
                {
                    foreach (string h in new[] { TsSurface.OkHue, TsSurface.InfoHue, TsSurface.WarnHue })
                        if (e.ClassListContains(TsSurface.HuePrefix + h) && theme.TryColour("--ts-system-" + h, out var c)) return c;
                    break;
                }
            return Colour(theme, LineRule.HaloState);
        }

        private static float Number(ThemeResolver theme, string token) => theme.TryNumber(token, out float v) ? v : 0f;

        private static float Pixels(ThemeResolver theme, string token) => theme.TryPixels(token, out float v) ? v : Number(theme, token);

        private static Color Colour(ThemeResolver theme, string token) => theme.TryColour(token, out var c) ? c : Color.clear;

        public GlintForm Form()
        {
            var host = parent;
            if (host == null) return GlintForm.None;
            TsVolume volume = null;
            foreach (var child in host.hierarchy.Children())
                if (child is TsVolume v) volume = v;
            if (volume == null || volume.resolvedStyle.display == DisplayStyle.None) return GlintForm.None;
            if (volume.Lines != null) return volume.Pick?.Glint ?? GlintForm.None;
            float w = host.layout.width, h = host.layout.height, r = host.resolvedStyle.borderTopLeftRadius;
            bool round = Mathf.Abs(w - h) < 1f && r >= h / 2f - 1f;
            switch (volume.Kind)
            {
                case "glass": case "world": case "solid": case "nested": case "live": return round ? GlintForm.Disc : GlintForm.Panel;
                case "control": case "raised": return round ? GlintForm.Disc : GlintForm.Button;
                default: return GlintForm.None;
            }
        }

        private TsVolume Volume()
        {
            if (parent == null) return null;
            foreach (var child in parent.hierarchy.Children())
                if (child is TsVolume v) return v;
            return null;
        }

        public GlintShape Shape()
        {
            var host = parent;
            if (host == null) return new GlintShape();
            var shape = GlintRule.Place(Form(), host.layout.width, host.layout.height, host.resolvedStyle.borderTopLeftRadius, _spec);
            var volume = Volume();
            if (volume?.Lines != null)
            {
                shape.Blobs.Clear();
                shape.Strokes.Clear();
                if (volume.Pick is { Halo: HaloKind.State }) shape.State = GlintRule.State(host.layout.width, host.layout.height, _spec);
            }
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
            if (Volume() is { Outline: { } outline } volume) Outline(mgc, volume, outline);
            if (shape.State is { } state) State(mgc, state, origin);
            foreach (var line in shape.Lines) Line(mgc, line, origin, _line, null, Volume());
            foreach (var arc in shape.Arcs) Arc(mgc, arc, origin);
            if (Volume()?.Pick is { Halo: HaloKind.Cta } && ThemeController.IsPlayful(this) && !Round(host)) Ticks(mgc, origin + new Vector2(host.layout.width, 0f));
            if (_spec.Halo.a > 0f && _spec.HaloSize > 0f)
                foreach (var blob in shape.Blobs) Blob(mgc, blob, origin, _spec.Halo, _spec.HaloSize);
            foreach (var blob in shape.Blobs) Blob(mgc, blob, origin, _spec.Glint, 0f);
            foreach (var stroke in shape.Strokes) Stroke(mgc, stroke, origin);
        }

        private static void Line(MeshGenerationContext mgc, GlintLine line, Vector2 o, Color colour, Color? middle = null, TsVolume bent = null)
        {
            var xs = new System.Collections.Generic.List<float>();
            if (line.Fade != null) foreach (var stop in line.Fade) xs.Add(Mathf.Clamp01(stop.x));
            if (xs.Count == 0) { xs.Add(0f); xs.Add(1f); }
            float span = line.X1 - line.X0;
            bool hand = bent?.HandShape() != null;
            if ((bent is { Bent: true } || hand) && span > 0f)
            {
                for (float x = 0f; x < 1f; x += bent.EdgeStep / span) if (!xs.Contains(x)) xs.Add(x);
                xs.Sort();
            }
            if (middle != null && !xs.Contains(0.5f)) { xs.Add(0.5f); xs.Sort(); }
            float y0 = o.y + Mathf.Max(0f, line.Y), y1 = y0 + Mathf.Max(0.5f, line.Width);
            var verts = new Vertex[xs.Count * 2];
            var idx = new ushort[(xs.Count - 1) * 6];
            for (int i = 0; i < xs.Count; i++)
            {
                float x = o.x + Mathf.Lerp(line.X0, line.X1, xs[i]);
                var c = middle is { } m ? Color.Lerp(colour, m, 1f - Mathf.Abs(xs[i] - 0.5f) * 4f) : colour;
                c.a *= line.Alpha * GlintRule.StopAt(line.Fade, xs[i]);
                float drop = bent != null ? bent.EdgeAt(x - o.x) : 0f;
                var moved = hand ? bent.ShiftAt(x, y0) : Vector2.zero;
                verts[i * 2] = new Vertex { position = new Vector3(x + moved.x, y0 + drop + moved.y, Vertex.nearZ), tint = c };
                verts[i * 2 + 1] = new Vertex { position = new Vector3(x + moved.x, y1 + drop + moved.y, Vertex.nearZ), tint = c };
            }
            for (int i = 0; i < xs.Count - 1; i++)
            {
                int v = i * 2, k = i * 6;
                idx[k] = (ushort)v; idx[k + 1] = (ushort)(v + 2); idx[k + 2] = (ushort)(v + 3);
                idx[k + 3] = (ushort)v; idx[k + 4] = (ushort)(v + 3); idx[k + 5] = (ushort)(v + 1);
            }
            var mesh = mgc.Allocate(verts.Length, idx.Length);
            mesh.SetAllVertices(verts);
            mesh.SetAllIndices(idx);
        }

        private void Arc(MeshGenerationContext mgc, GlintArc arc, Vector2 o)
        {
            var p = mgc.painter2D;
            var box = arc.Box;
            Vector2 centre = o + box.center, radius = new(box.width / 2f, box.height / 2f);
            float turn = arc.Turn * Mathf.Deg2Rad, cos = Mathf.Cos(turn), sin = Mathf.Sin(turn);
            Vector2 Turned(Vector2 v) { v -= centre; return centre + new Vector2(v.x * cos - v.y * sin, v.x * sin + v.y * cos); }
            var path = new System.Collections.Generic.List<(Vector2 at, float alpha)>();
            for (int i = 0; i <= ArcSteps; i++)
            {
                float a = Mathf.PI + Mathf.PI / 2f * i / ArcSteps;
                var at = new Vector2(box.xMin + radius.x + Mathf.Cos(a) * radius.x, box.yMin + radius.y + Mathf.Sin(a) * radius.y) + o;
                path.Add((Turned(at), (float)i / ArcSteps));
            }
            path.Add((Turned(o + new Vector2(box.xMax, box.yMin)), 1f));
            p.lineWidth = arc.Width;
            p.lineCap = LineCap.Butt;
            for (int i = 1; i < path.Count; i++)
            {
                var c = _line;
                c.a *= arc.Alpha * path[i].alpha;
                p.strokeColor = c;
                p.BeginPath();
                p.MoveTo(path[i - 1].at);
                p.LineTo(path[i].at);
                p.Stroke();
            }
        }

        private void State(MeshGenerationContext mgc, GlintState state, Vector2 o)
        {
            Blob(mgc, state.Pool, o, _state, 0f);
            var l = state.Line;
            var bar = new RRect(o.x + l.X0, o.y + l.Y, l.X1 - l.X0, l.Width, l.Width / 2f, l.Width / 2f, l.Width / 2f, l.Width / 2f);
            if (state.Glow > 0f)
            {
                var glow = VolumeRule.Bands(new ShadowLayer { Blur = state.Glow, Spread = l.Width, Colour = _state }, bar);
                Emit(mgc, glow);
            }
            var stateLine = l;
            stateLine.Fade = StateFade;
            Line(mgc, stateLine, o, _state, _line);
        }

        private static void Outline(MeshGenerationContext mgc, TsVolume volume, ShadowLayer outline)
        {
            bool linear = QualitySettings.activeColorSpace == ColorSpace.Linear;
            var drawn = linear && volume.Composite.a > 0f ? VolumeRule.OverGround(outline, volume.Composite) : outline;
            Emit(mgc, volume.Follow(VolumeRule.Bands(drawn, volume.Face())));
        }

        private static bool Round(VisualElement host) => Mathf.Abs(host.layout.width - host.layout.height) < 1f;

        private void Ticks(MeshGenerationContext mgc, Vector2 corner)
        {
            if (!ThemeController.TryResolverFor(this, out var theme) || !theme.TryColour(TickColour, out var gold) || !theme.TryPixels(TickWidth, out float width)) return;
            var p = mgc.painter2D;
            p.strokeColor = gold;
            p.lineWidth = width;
            p.lineCap = LineCap.Round;
            for (int i = 0; i < TsHalo.RayFrom.Length; i++)
            {
                p.BeginPath();
                p.MoveTo(corner + TsHalo.RayFrom[i]);
                p.LineTo(corner + TsHalo.RayTo[i]);
                p.Stroke();
            }
        }

        private const string TickColour = "--ts-wall-mark", TickWidth = "--ts-halo-spark-width";

        private static readonly Vector2[] StateFade = { new(0f, 0f), new(0.25f, 1f), new(0.5f, 1f), new(0.75f, 1f), new(1f, 0f) };
        private const int ArcSteps = 10;

        private static void Emit(MeshGenerationContext mgc, System.Collections.Generic.List<VolumeQuad> quads)
        {
            if (quads.Count == 0) return;
            if (quads.Count > TsVolume.MaxQuads)
            {
                for (int i = 0; i < quads.Count; i += TsVolume.MaxQuads) Emit(mgc, quads.GetRange(i, Mathf.Min(TsVolume.MaxQuads, quads.Count - i)));
                return;
            }
            var mesh = mgc.Allocate(quads.Count * 4, quads.Count * 6);
            var verts = new Vertex[quads.Count * 4];
            var idx = new ushort[quads.Count * 6];
            for (int i = 0; i < quads.Count; i++)
            {
                var q = quads[i];
                int v = i * 4, k = i * 6;
                verts[v] = new Vertex { position = new Vector3(q.X0, q.Y0 + q.D0, Vertex.nearZ), tint = q.Top };
                verts[v + 1] = new Vertex { position = new Vector3(q.X1, q.Y0 + q.D1, Vertex.nearZ), tint = q.Top };
                verts[v + 2] = new Vertex { position = new Vector3(q.X1b, q.Y1 + q.D2, Vertex.nearZ), tint = q.Bottom };
                verts[v + 3] = new Vertex { position = new Vector3(q.X0b, q.Y1 + q.D3, Vertex.nearZ), tint = q.Bottom };
                idx[k] = (ushort)v; idx[k + 1] = (ushort)(v + 1); idx[k + 2] = (ushort)(v + 2);
                idx[k + 3] = (ushort)v; idx[k + 4] = (ushort)(v + 2); idx[k + 5] = (ushort)(v + 3);
            }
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
