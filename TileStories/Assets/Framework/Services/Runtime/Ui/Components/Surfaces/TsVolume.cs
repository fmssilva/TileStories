// The volume child: VolumeRule's layers for a surface.
// An old kind's --ts-surf-<kind>-volume/-drop or a level-1 surface's relief, shadow, glass face, gradient, sunk layers, outline, ring
// and halos (Unity's linear blend); follows the brush's HandShape (KIT-FIX); a top band: TopBarRule's curve over its whole height.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsVolume : VisualElement
    {
        public const string Block = "ts-volume";
        public const string Chosen = "chosen";

        private static readonly CustomStyleProperty<string> KindProperty = new("--vol");
        private static readonly CustomStyleProperty<Color> FaceProperty = new("--surf-face");
        private static readonly Color Untinted = ThemeColour.Untinted;

        private string _kind = "";
        private List<ShadowLayer> _inset = new(), _outer = new();
        private string _key;
        private SurfaceLook? _surface;
        private LineSource? _lines;
        private TsGlassSource _source;
        private Color _face = ThemeColour.None;
        private float _gradient, _reach;
        private bool _top;
        private Color _topColour = ThemeColour.None;
        private float _topMask;
        private List<Vector2> _topStops = new();

        public bool TopBand
        {
            get => _top;
            set { _top = value; _key = null; Refresh(); }
        }

        public string TopCurve
        {
            get => _topCurve;
            set { if (_topCurve == value) return; _topCurve = value; MarkDirtyRepaint(); }
        }
        private string _topCurve = TopBarRule.Default;

        public bool TopOverMedia
        {
            get => _topOverMedia;
            set { if (_topOverMedia == value) return; _topOverMedia = value; _key = null; Refresh(); }
        }
        private bool _topOverMedia;

        public bool TopGlass
        {
            get => _topGlass;
            set { if (_topGlass == value) return; _topGlass = value; _key = null; Refresh(); }
        }
        private bool _topGlass;

        public SurfaceLook? Surface
        {
            get => _surface;
            set { _surface = value; _key = null; Refresh(); }
        }

        public LineSource? Lines
        {
            get => _lines;
            set { _lines = value; Refresh(); }
        }

        public LinePick? Pick { get; private set; }

        public ShadowLayer? Outline { get; private set; }

        public Color FaceColour => _face;

        public Color Composite { get; private set; }

        public bool PaintsGlass => _surface is { Glass: true } && _source != null && _source.BlurredFor(SurfaceRule.GlassBlur) != null;

        public int BuildCount { get; private set; }
        public int LayerCount => _inset.Count + _outer.Count;
        public string Kind => _kind;

        public TsVolume()
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Draw;
            RegisterCallback<CustomStyleResolvedEvent>(e => { e.customStyle.TryGetValue(KindProperty, out string k); _kind = (k ?? "").Trim().Trim('"'); Refresh(); Glint()?.MarkDirtyRepaint(); });
            RegisterCallback<AttachToPanelEvent>(_ =>
            {
                parent?.RegisterCallback<GeometryChangedEvent>(Moved);
                parent?.RegisterCallback<CustomStyleResolvedEvent>(FaceResolved);
                GiveGlint();
                Watch(TsGlassSource.Under(this));
                ThemeController.ModeChanged -= Recolour;
                ThemeController.ModeChanged += Recolour;
                TsGlassSource.AppChanged -= Rewatch;
                TsGlassSource.AppChanged += Rewatch;
                Refresh();
            });
            RegisterCallback<DetachFromPanelEvent>(_ =>
            {
                parent?.UnregisterCallback<GeometryChangedEvent>(Moved);
                parent?.UnregisterCallback<CustomStyleResolvedEvent>(FaceResolved);
                Watch(null);
                ThemeController.ModeChanged -= Recolour;
                TsGlassSource.AppChanged -= Rewatch;
            });
        }

        private void Rewatch()
        {
            Watch(TsGlassSource.Under(this));
            MarkDirtyRepaint();
        }

        private void Recolour()
        {
            if (_top) schedule.Execute(() => { _key = null; Refresh(); });
        }

        private void Moved(GeometryChangedEvent e)
        {
            if (_lines != null) Refresh();
            MarkDirtyRepaint();
        }

        private bool Square() => parent != null && Mathf.Abs(parent.layout.width - parent.layout.height) < 1f;

        private void FaceResolved(CustomStyleResolvedEvent e)
        {
            _face = e.customStyle.TryGetValue(FaceProperty, out var c) ? c : ThemeColour.None;
            Refresh();
            MarkDirtyRepaint();
        }

        private void Watch(TsGlassSource source)
        {
            if (_source != null) _source.Blurred -= MarkDirtyRepaint;
            _source = source;
            if (_source != null) _source.Blurred += MarkDirtyRepaint;
        }

        public TsGlint Glint()
        {
            if (parent == null) return null;
            foreach (var child in parent.hierarchy.Children())
                if (child is TsGlint g) return g;
            return null;
        }

        private void GiveGlint()
        {
            if (parent == null) return;
            var glint = Glint();
            if (glint == null)
            {
                glint = new TsGlint { name = "glint" };
                parent.hierarchy.Add(glint);
            }
            VisualElement behind = this;
            foreach (var child in parent.hierarchy.Children())
                if (child is TsRoughFrame) behind = child;
            if (glint.parent == behind.parent && glint != behind) glint.PlaceInFront(behind);
        }

        private void Refresh()
        {
            var inset = new List<ShadowLayer>();
            var outer = new List<ShadowLayer>();
            _gradient = _reach = _topMask = 0f;
            _topColour = ThemeColour.None;
            _topStops = new List<Vector2>();
            if (ThemeController.TryResolverFor(this, out var theme))
            {
                var tokens = _surface is { } s ? new[] { s.Relief, s.Shadow } : _kind != "" ? new[] { "--ts-surf-" + _kind + "-volume", "--ts-surf-" + _kind + "-drop" } : new string[0];
                foreach (string token in tokens)
                    foreach (var l in Layers(theme, token)) (l.Inset ? inset : outer).Add(l);
                if (_surface is { } look) Paint(theme, look, inset, outer);
                Pick = _lines is { } src && _surface != null ? LineRule.Of(ThemeController.IsPlayful(this), src.Depth, src.Tone, src.Step, src.Round && Square(), src.Mark) : null;
                Outline = null;
                if (Pick is { } pick)
                {
                    if (pick.Ring == LineRing.Path) { inset.Clear(); outer.Clear(); }
                    Outline = Line(theme, pick, outer);
                }
                HandOn(Pick);
                if (_top) Top(theme);
            }
            string key = Pick + "#" + (Outline is { } o ? Key(o) : "") + "#" + string.Join("|", inset.ConvertAll(Key)) + "#" + string.Join("|", outer.ConvertAll(Key)) + "#" + _face + _gradient + _reach + "#" + _top + _topOverMedia + _topGlass + _topColour + _topMask + string.Join(",", _topStops);
            if (key == _key) return;
            _key = key;
            _inset = inset;
            _outer = outer;
            BuildCount++;
            MarkDirtyRepaint();
        }

        private void Paint(ThemeResolver theme, SurfaceLook look, List<ShadowLayer> inset, List<ShadowLayer> outer)
        {
            if (look.Gradient && theme.TryNumber(SurfaceRule.Gradient, out _gradient)) theme.TryNumber(SurfaceRule.GradientReach, out _reach);
            if (!look.Sunk) return;
            if (theme.TryPixels(SurfaceRule.SunkShadowY, out float y) && theme.TryPixels(SurfaceRule.SunkShadowBlur, out float blur)
                && theme.TryPixels(SurfaceRule.SunkShadowSpread, out float spread) && theme.TryColour(SurfaceRule.SunkShadow, out var shade))
                inset.Add(new ShadowLayer { Inset = true, Y = y, Blur = blur, Spread = spread, Colour = shade });
            if (theme.TryPixels(SurfaceRule.SunkEdgeWidth, out float edge) && theme.TryColour(SurfaceRule.SunkEdge, out var edgeColour))
                inset.Add(new ShadowLayer { Inset = true, Y = edge, Colour = edgeColour });
            if (theme.TryPixels(SurfaceRule.SunkRingWidth, out float ring) && theme.TryColour(SurfaceRule.SunkRing, out var ringColour))
                inset.Add(new ShadowLayer { Inset = true, Spread = ring, Colour = ringColour });
            if (theme.TryPixels(SurfaceRule.SunkLipWidth, out float lip) && theme.TryColour(SurfaceRule.SunkLip, out var lipColour))
                inset.Add(new ShadowLayer { Inset = true, Y = -lip, Colour = lipColour });
            if (theme.TryPixels(SurfaceRule.SunkLipOutWidth, out float lipOut) && theme.TryColour(SurfaceRule.SunkLipOut, out var lipOutColour))
                outer.Add(new ShadowLayer { Y = lipOut, Colour = lipOutColour });
        }

        private static ShadowLayer? Line(ThemeResolver theme, LinePick pick, List<ShadowLayer> outer)
        {
            ShadowLayer? drawn = null;
            string outline = LineRule.OutlineToken(pick.Outline);
            if (outline != "" && theme.TryPixels(LineRule.WidthToken(pick.Outline), out float width) && theme.TryColour(outline + LineRule.Top, out var top)
                && theme.TryColour(outline + LineRule.Bottom, out var bottom))
            {
                bool mid = theme.TryColour(outline + LineRule.Mid, out var midColour) & theme.TryNumber(outline + LineRule.MidAt, out float midAt);
                drawn = new ShadowLayer { Inset = true, Spread = width, Graded = true, Colour = top, Mid = mid ? midColour : default, MidAt = mid ? midAt : 0f, Bottom = bottom };
            }
            if (pick.Ring == LineRing.Path && theme.TryPixels(LineRule.PathWidth, out float path) && theme.TryColour(LineRule.PathInk, out var ink))
                drawn = new ShadowLayer { Inset = true, Spread = path, Colour = ink };
            if (pick.Ring != LineRing.None && theme.TryColour(LineRule.Accent, out var accent))
            {
                if (pick.Ring == LineRing.Chosen && theme.TryPixels(LineRule.ChosenWidth, out float ring))
                    outer.Insert(0, new ShadowLayer { Spread = ring, Colour = accent });
                else if (pick.Ring == LineRing.Point && theme.TryPixels(LineRule.ChosenGap, out float gap) && theme.TryColour(SurfaceRule.N3Face, out var n3))
                {
                    outer.Insert(0, new ShadowLayer { Spread = gap * 2f, Colour = accent });
                    outer.Insert(0, new ShadowLayer { Spread = gap, Colour = n3 });
                }
            }
            string halo = pick.Halo switch { HaloKind.Cta => LineRule.HaloCta, HaloKind.Point => LineRule.HaloPoint, _ => "" };
            if (halo != "") outer.InsertRange(0, Layers(theme, halo));
            return drawn;
        }

        private void HandOn(LinePick? pick)
        {
            if (parent == null || _lines == null) return;
            foreach (var child in parent.hierarchy.Children())
                if (child is TsRoughFrame frame) frame.Brush = pick?.Hand ?? HandWeight.None;
        }

        private void Top(ThemeResolver theme)
        {
            theme.TryColour(_topOverMedia ? SurfaceRule.TopOverMedia : _topGlass ? SurfaceRule.N1Face : SurfaceRule.PageTop, out _topColour);
            theme.TryNumber(SurfaceRule.TopBlurMask, out _topMask);
            if (theme.TryStops(SurfaceRule.TopFade, out var stops) && stops.stops != null) _topStops = stops.stops;
        }

        private float Mask(float t) => t <= _topMask ? 1f : Mathf.Clamp01(1f - (t - _topMask) / Mathf.Max(0.001f, 1f - _topMask));

        private float Stop(float t)
        {
            if (_topStops.Count == 0) return 0f;
            if (t <= _topStops[0].x) return _topStops[0].y;
            for (int i = 1; i < _topStops.Count; i++)
                if (t <= _topStops[i].x)
                    return Mathf.Lerp(_topStops[i - 1].y, _topStops[i].y, (t - _topStops[i - 1].x) / Mathf.Max(0.001f, _topStops[i].x - _topStops[i - 1].x));
            return _topStops[_topStops.Count - 1].y;
        }

        private void DrawTop(MeshGenerationContext mgc, RRect face)
        {
            float Share(float y) => TopBarRule.Share(face.H <= 0f ? 0f : (y - face.Y) / face.H, _topCurve);
            var blurred = _source?.BlurredFor(SurfaceRule.GlassBlur);
            if (blurred != null) Emit(mgc, VolumeRule.Fill(face, y => White(Mask(Share(y)))), blurred);
            Emit(mgc, VolumeRule.Fill(face, y => ThemeColour.WithAlpha(_topColour, Stop(Share(y)))), null);
        }

        private static string Key(ShadowLayer l) => $"{l.X},{l.Y},{l.Blur},{l.Spread},{l.Colour},{l.Graded},{l.Mid},{l.MidAt},{l.Bottom}";

        private static List<ShadowLayer> Layers(ThemeResolver theme, string token) =>
            theme.TryShadow(token, out var shadow) ? ThemeShadowText.Layers(shadow) : new List<ShadowLayer>();

        public RRect Face()
        {
            var host = parent;
            if (host == null) return default;
            var b = host.resolvedStyle;
            float x = -b.borderLeftWidth, y = -b.borderTopWidth, w = host.layout.width, h = host.layout.height;
            return new RRect(x, y, w, h, b.borderTopLeftRadius, b.borderTopRightRadius, b.borderBottomRightRadius, b.borderBottomLeftRadius);
        }

        private Color? Ground()
        {
            for (var e = parent?.parent; e != null; e = e.parent)
                foreach (var child in e.hierarchy.Children())
                    if (child is TsVolume v && v._surface != null && v.Composite.a > 0f) return v.Composite;
            return null;
        }

        private Color Under()
        {
            if (_surface != null && _source?.GroundAt(worldBound) is { } wall) return wall;
            for (var e = parent?.parent; e != null; e = e.parent)
                if (e.resolvedStyle.backgroundColor.a > 0.5f) return e.resolvedStyle.backgroundColor;
            return parent.resolvedStyle.backgroundColor;
        }

        private static Color White(float alpha)
        {
            var white = Untinted;
            white.a = alpha;
            return white;
        }

        private void Draw(MeshGenerationContext mgc)
        {
            var face = Face();
            if (face.W < 1f || face.H < 1f) return;
            Color under = Under(), own = parent.resolvedStyle.backgroundColor, faceGround = Color.Lerp(under, own, own.a);
            bool linear = QualitySettings.activeColorSpace == ColorSpace.Linear;
            var ground = Ground() ?? ThemeColour.Opaque(faceGround);
            var outer = new List<VolumeQuad>();
            for (int i = _outer.Count - 1; i >= 0; i--)
            {
                var bands = _surface != null && linear ? VolumeRule.Bands(_outer[i], face, ground) : VolumeRule.Bands(linear ? VolumeRule.OverGround(_outer[i], under) : _outer[i], face);
                outer.AddRange(Follow(bands, _outer[i].Blur <= 0f));
            }
            Emit(mgc, outer, null, false);
            if (_top) DrawTop(mgc, face);
            if (_surface is { Glass: true } && _source != null)
            {
                if (PaintsGlass) Emit(mgc, VolumeRule.Fill(face, _ => Untinted), _source.FacedFor(SurfaceRule.GlassBlur, _surface.Value.Lit ? ThemeColour.None : _face));
                else if (!_surface.Value.Lit && _face.a > 0f) Emit(mgc, VolumeRule.Fill(face, _ => _face), null);
                faceGround = Composite = Color.Lerp(ThemeColour.Opaque(under), ThemeColour.Opaque(_face), _face.a);
            }
            else if (_surface != null && _face.a > 0f && Pick is not { Ring: LineRing.Path })
            {
                var seen = VolumeRule.Seen(_face, ground);
                Emit(mgc, VolumeRule.Fill(face, _ => seen), null);
                faceGround = Composite = Color.Lerp(ground, ThemeColour.Opaque(_face), _face.a);
            }
            if (_gradient > 0f && _reach > 0f && Pick is not { Ring: LineRing.Path })
            {
                var lit = ThemeColour.Opaque(faceGround);
                Emit(mgc, VolumeRule.Fill(face, y => VolumeRule.Seen(White(_gradient * Mathf.Clamp01(1f - (y - face.Y) / (_reach * face.H))), lit)), null);
            }
            var inset = new List<VolumeQuad>();
            for (int i = _inset.Count - 1; i >= 0; i--) inset.AddRange(VolumeRule.Bands(linear ? VolumeRule.OverGround(_inset[i], faceGround) : _inset[i], face));
            Emit(mgc, inset, null);
        }

        public void Bend(float[] edge, float step)
        {
            _edge = edge != null && System.Array.Exists(edge, e => Mathf.Abs(e) > 1e-3f) ? edge : null;
            _edgeStep = step;
            if (parent != null) foreach (var g in parent.hierarchy.Children().OfType<TsGlint>()) g.MarkDirtyRepaint();
            MarkDirtyRepaint();
        }

        public bool Bent => _edge != null;

        public float EdgeStep => _edgeStep;

        public float EdgeAt(float x)
        {
            if (_edge == null) return 0f;
            float i = Mathf.Clamp(x / _edgeStep, 0f, _edge.Length - 1);
            int a = Mathf.FloorToInt(i), b = Mathf.Min(a + 1, _edge.Length - 1);
            return Mathf.Lerp(_edge[a], _edge[b], i - a);
        }

        public List<VolumeQuad> Follow(List<VolumeQuad> quads) => Follow(quads, true);

        private List<VolumeQuad> Follow(List<VolumeQuad> quads, bool drawn)
        {
            var face = Face();
            if (_edge != null) quads = VolumeRule.Bend(quads, face, _edge, _edgeStep);
            return drawn && HandShape() is { } hand ? VolumeRule.Warp(quads, face, (x, y) => hand.Shift(x - face.X, y - face.Y), (float)hand.Depth, (float)hand.Inside + VolumeRule.WarpPiece) : quads;
        }

        public HandShape HandShape()
        {
            if (parent == null) return null;
            foreach (var child in parent.hierarchy.Children())
                if (child is TsRoughFrame { Shape: { } shape }) return shape;
            return null;
        }

        public Vector2 ShiftAt(float x, float y)
        {
            var face = Face();
            return HandShape() is { } hand ? hand.Shift(x - face.X, y - face.Y) : Vector2.zero;
        }

        private float[] _edge;
        private float _edgeStep = 2f;

        private void Emit(MeshGenerationContext mgc, List<VolumeQuad> quads, Texture texture, bool follow = true)
        {
            if (follow) quads = Follow(quads);
            if (quads.Count == 0) return;
            if (quads.Count > MaxQuads)
            {
                for (int i = 0; i < quads.Count; i += MaxQuads) EmitPart(mgc, quads.GetRange(i, Mathf.Min(MaxQuads, quads.Count - i)), texture);
                return;
            }
            EmitPart(mgc, quads, texture);
        }

        internal const int MaxQuads = 16000;

        private void EmitPart(MeshGenerationContext mgc, List<VolumeQuad> quads, Texture texture)
        {
            var mesh = texture != null ? mgc.Allocate(quads.Count * 4, quads.Count * 6, texture) : mgc.Allocate(quads.Count * 4, quads.Count * 6);
            var verts = new Vertex[quads.Count * 4];
            var idx = new ushort[quads.Count * 6];
            var source = texture != null ? _source.worldBound : default;
            for (int i = 0; i < quads.Count; i++)
            {
                var q = quads[i];
                Color32 t = q.Top, bt = q.Bottom;
                int v = i * 4;
                verts[v] = Corner(q.X0, q.Y0 + q.D0, t, source);
                verts[v + 1] = Corner(q.X1, q.Y0 + q.D1, t, source);
                verts[v + 2] = Corner(q.X1b, q.Y1 + q.D2, bt, source);
                verts[v + 3] = Corner(q.X0b, q.Y1 + q.D3, bt, source);
                int k = i * 6;
                idx[k] = (ushort)v; idx[k + 1] = (ushort)(v + 1); idx[k + 2] = (ushort)(v + 2);
                idx[k + 3] = (ushort)v; idx[k + 4] = (ushort)(v + 2); idx[k + 5] = (ushort)(v + 3);
            }
            mesh.SetAllVertices(verts);
            mesh.SetAllIndices(idx);
        }

        private Vertex Corner(float x, float y, Color32 tint, Rect source)
        {
            var vertex = new Vertex { position = new Vector3(x, y, Vertex.nearZ), tint = tint };
            if (source.width <= 0f || source.height <= 0f) return vertex;
            var world = this.LocalToWorld(new Vector2(x, y));
            vertex.uv = new Vector2((world.x - source.xMin) / source.width, 1f - (world.y - source.yMin) / source.height);
            return vertex;
        }
    }
}
