// The volume child: VolumeRule's layers for a surface.
// An old kind's --ts-surf-<kind>-volume/-drop or a level-1 surface's relief, shadow, glass face, gradient, sunk layers, outline, ring
// and halos (Unity's linear blend); follows the brush's HandShape (KIT-FIX); a top band: the one glass in TopBarRule's flat-then-fall.
// On the one glass the white top lights the glass's tint inside its opacity (VolumeRule.SheenInGlass), so the glass is seen at its token.
// Every glass face (any step or depth, the CTA frost, the inverse tint) is SurfaceRule.TryGlass's one glass, never the sheet's --surf-face; a kind
// surface keeps its kind's relief (--vol) under it. A lit part (CTA, live ground) shows its lights under a frost volume over the wall (OverWall).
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
        private static readonly CustomStyleProperty<float> FaceAlphaProperty = new("--surf-face-alpha");
        private static readonly Color Untinted = ThemeColour.Untinted;

        private string _kind = "";
        private List<ShadowLayer> _inset = new(), _outer = new();
        private string _key;
        private SurfaceLook? _surface;
        private LineSource? _lines;
        private TsGlassSource _source;
        private Color _face = ThemeColour.None, _cssFace = ThemeColour.None;
        private bool _glassFace, _solid;
        private float _gradient, _reach;
        private bool _top;
        private Color _topColour = ThemeColour.None;
        private float _topMask;
        private float _topMax, _topMaxOwn = float.NaN, _topHold;

        public bool TopBand
        {
            get => _top;
            set { _top = value; _key = null; Refresh(); }
        }

        public float TopMax
        {
            get => float.IsNaN(_topMaxOwn) ? _topMax : _topMaxOwn;
            set { if (_topMaxOwn.Equals(value)) return; _topMaxOwn = value; MarkDirtyRepaint(); }
        }

        public float TopMaxOwn => _topMaxOwn;

        public float TopHold
        {
            get => _topHold;
            set { if (Mathf.Abs(_topHold - value) < 0.01f) return; _topHold = value; MarkDirtyRepaint(); }
        }


        public bool TopGlass { get; set; }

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

        // The face as it was last painted (after VolumeRule.Seen): a part drawn beside this face (a bubble's tail) paints this colour, so both
        // show the same alpha; None when no face is painted. FacePainted fires when the painted face changed, after the draw (a reader that
        // repaints must not do it inside this generateVisualContent: UI Toolkit refuses render changes during the draw).
        public Color SeenFace { get; private set; } = ThemeColour.None;
        public event System.Action FacePainted;
        private Color _toldFace = ThemeColour.None;

        // A glass face inside another glass surface (an ancestor wearing a shown glass volume, the glass ground or a glass veil) paints its effect
        // only (raised shadow, relief, sheen; sunk shading; lines) over the parent's glass, never a second glass face (U-KIT-LAYERS W3, one glass seen).
        // The face of a bar or panel over content itself (its host carries the chrome role) is not «on» the glass under it: it paints its own
        // face, one chrome step up (decision c); the parts inside it stay on its glass.
        public bool OnGlass => _surface is { Glass: true } && !_solid && !_top && !OverWall && !OwnChrome && InsideGlass(parent);

        private bool OwnChrome => parent != null && parent.ClassListContains(TsSurface.ChromeClass) && Chrome;

        // TsSurface.Solid: the glass face as the opaque glass (--ts-surf-glass-solid), drawn whole wherever it sits.
        public bool Solid
        {
            get => _solid;
            set { if (_solid == value) return; _solid = value; _key = null; Refresh(); }
        }

        // Whether a surface sits inside another glass: an ancestor with the glass ground, a shown glass volume, a glass veil or a hand frame that
        // paints a face. The one test for both faces of a part (its volume here, its Playful hand frame in TsRoughFrame).
        public static bool InsideGlass(VisualElement surface)
        {
            if (surface == null) return false;
            VisualElement branch = surface;
            for (var e = surface.parent; e != null; branch = e, e = e.parent)
            {
                // a picture drawn under the part, inside that glass (a preview's photo; a screen's backdrop picture its ground does not cover, so
                // seen before the screen's own glass ground), is its ground: the part keeps its own face over it
                int at = e.hierarchy.IndexOf(branch);
                for (int i = 0; i < at; i++)
                    if (e.hierarchy[i] is TsBackdrop { BarePicture: { } bare } && Picture(bare) && bare.worldBound.Overlaps(surface.worldBound)) return false;
                if (e.ClassListContains(TsSurface.GlassGroundClass)) return true;
                for (int i = 0; i < at; i++)
                    if (Picture(e.hierarchy[i]) && e.hierarchy[i].worldBound.Overlaps(surface.worldBound)) return false;
                foreach (var child in e.hierarchy.Children())
                {
                    if (child == surface || child.resolvedStyle.display == DisplayStyle.None) continue;
                    if (child is TsVolume v && v._surface is { Glass: true } && !v._top) return true;
                    if (child is TsVeil && child.ClassListContains(TsSurface.GlassClass)) return true;
                    if (child is TsRoughFrame { PaintsFace: true }) return true;
                }
            }
            return false;
        }

        private static bool Picture(VisualElement e)
        {
            if (e is TsGlassSource || e.resolvedStyle.display == DisplayStyle.None || e.resolvedStyle.visibility == Visibility.Hidden) return false;
            var b = e.resolvedStyle.backgroundImage;
            return b.texture != null || b.renderTexture != null || b.sprite != null;
        }

        public bool PaintsGlass => !OverWall && !_solid && _surface is { Glass: true } && Ground() == null && _source?.GroundFor(SurfaceRule.GlassBlur) != null; // on the wall: the wall seen through the one glass; on another surface: stacked on it

        public bool OverWall { get; set; }

        private bool Lit => _surface is { Lit: true } || (parent != null && parent.hierarchy.Children().OfType<TsLiveGround>().Any());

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

        // also called by ThemeController.Remark for every volume under a marked root: a volume kept across a static reset (tests) lost its
        // ModeChanged handler and would keep the look before (U-KIT-LAYERS W4: the home gear in Premium dark kept the light face)
        internal void Recolour()
        {
            if (_top || _surface != null) schedule.Execute(() => { _key = null; Refresh(); });
        }

        private void Moved(GeometryChangedEvent e)
        {
            if (_lines != null) Refresh();
            MarkDirtyRepaint();
        }

        private bool Square() => parent != null && Mathf.Abs(parent.layout.width - parent.layout.height) < 1f;

        private void FaceResolved(CustomStyleResolvedEvent e)
        {
            _cssFace = e.customStyle.TryGetValue(FaceProperty, out var c) ? c : ThemeColour.None;
            if (e.customStyle.TryGetValue(FaceAlphaProperty, out float alpha)) _cssFace.a *= alpha;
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
            _topMax = 0f;
            _face = _cssFace;
            _glassFace = false;
            if (ThemeController.TryResolverFor(this, out var theme))
            {
                if (_surface is { } glass && SurfaceRule.TryGlass(theme, glass.Face, out var one)) { _face = one; _glassFace = true; if (Chrome) _face.a = SurfaceRule.ChromeAlpha(theme, _face.a); }
                if (_solid && _glassFace && theme.TryColour(SurfaceRule.GlassSolid, out var solid)) _face = solid;
                var tokens = _surface is { } s ? new[] { s.Relief, s.Shadow }.Where(t => t != "").ToArray() : _kind != "" ? new[] { "--ts-surf-" + _kind + "-volume", "--ts-surf-" + _kind + "-drop" } : new string[0];
                bool flush = InSunk;
                foreach (string token in tokens)
                    foreach (var l in Layers(theme, token))
                        if (l.Inset) inset.Add(l);
                        else if (!flush) outer.Add(l);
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
            string key = Pick + "#" + (Outline is { } o ? Key(o) : "") + "#" + string.Join("|", inset.ConvertAll(Key)) + "#" + string.Join("|", outer.ConvertAll(Key)) + "#" + _face + _gradient + _reach + "#" + _top + _topColour + _topMask + _topMax;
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
                else if (pick.Ring == LineRing.Point && theme.TryPixels(LineRule.ChosenGap, out float gap) && SurfaceRule.TryGlass(theme, SurfaceRule.GlassTint, out var n3))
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
            theme.TryColour(SurfaceRule.GlassTint, out _topColour);
            theme.TryNumber(SurfaceRule.TopBlurMask, out _topMask);
            if (!theme.TryNumber(SurfaceRule.GlassA, out _topMax)) _topMax = 0f;
            else if (Chrome) _topMax = SurfaceRule.ChromeAlpha(theme, _topMax);
        }

        // A bar or panel over content (TsSurface.ChromeClass on it or above it) and not over the camera or the world (TsSurface.OverWorldClass):
        // its glass takes the one chrome step (SurfaceRule.ChromeAlpha; his decision c, 30 Dec 01h).
        private bool Chrome
        {
            get
            {
                bool chrome = false;
                for (var e = parent; e != null; e = e.hierarchy.parent)
                {
                    if (e.ClassListContains(TsSurface.OverWorldClass)) return false;
                    if (chrome) continue;
                    if (e.ClassListContains(TsSurface.ChromeClass)) chrome = true;
                    else if (e != parent && TsSurface.DepthOf(e) != null) return false; // on another surface (a disc on the bar, a panel in the sheet): not over the content
                }
                return chrome;
            }
        }

        // A part inside a sunk bar or well (the nearest surface around it is sunk: command rows, period keys, a segmented well) sits flush:
        // its shadow never falls outside the bar onto the surface around it (his decision 30 Dec 00h); its relief and lines stay.
        private bool InSunk
        {
            get
            {
                for (var e = parent?.hierarchy.parent; e != null; e = e.hierarchy.parent)
                    if (TsSurface.DepthOf(e) is { } depth) return depth == SurfaceDepth.Sunk;
                return false;
            }
        }

        private float Mask(float t) => t <= _topMask ? 1f : Mathf.Clamp01(1f - (t - _topMask) / Mathf.Max(0.001f, 1f - _topMask));

        private void DrawTop(MeshGenerationContext mgc, RRect face, Color ground, bool linear)
        {
            float max = TopMax;
            var blurred = _source?.BlurredFor(SurfaceRule.GlassBlur);
            if (blurred != null) Emit(mgc, VolumeRule.Fill(face, y => White(Mask(TopBarRule.Fall(y - face.Y, _topHold, face.H)))), blurred);
            Emit(mgc, VolumeRule.Fill(face, y =>
            {
                var c = ThemeColour.WithAlpha(_topColour, TopBarRule.Alpha(max, y - face.Y, _topHold, face.H));
                return linear ? VolumeRule.Seen(c, ground) : c;
            }), null);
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
            if (OverWall) return null;
            for (var e = parent?.parent; e != null; e = e.parent)
                foreach (var child in e.hierarchy.Children())
                    if (child is TsVolume v && v._surface != null && v.Composite.a > 0f && Beneath(v)) return v.Composite;
            return null;
        }

        // a ground only while it is drawn under this part: a hidden or empty surface keeps its last composite (U-KIT-LAYERS W4: the media dock over a hidden card page)
        private bool Beneath(TsVolume v)
        {
            if (!(v.worldBound.width > 0f && v.worldBound.height > 0f) || !v.worldBound.Overlaps(worldBound)) return false;
            for (VisualElement e = v; e != null; e = e.parent)
                if (e.resolvedStyle.display == DisplayStyle.None || e.resolvedStyle.visibility == Visibility.Hidden) return false;
            return true;
        }

        private Color Under()
        {
            if ((_surface != null || _top) && _source?.GroundAt(worldBound) is { } wall) return wall; // the top band too sees the wall it fades over
            if ((_surface != null || _top) && _source is { HasWorld: false, GroundGuess: { } guess }) return guess; // no picture (AR): the wall's colour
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
            if (_top) DrawTop(mgc, face, ground, linear);
            if (OnGlass)
            {
                // inside a glass the part is its effect only (U-KIT-LAYERS W3): no second face, the parent's glass seen through it
                faceGround = Composite = ground;
                SeenFace = ThemeColour.None;
            }
            else if (_surface is { Glass: true } && _source != null)
            {
                bool lit = Lit;
                if (PaintsGlass) Emit(mgc, VolumeRule.Fill(face, _ => Untinted), _source.FacedFor(SurfaceRule.GlassBlur, lit ? ThemeColour.None : _face));
                else if (!lit && _face.a > 0f) Emit(mgc, VolumeRule.Fill(face, _ => linear ? VolumeRule.Seen(_face, ground) : _face), null);
                SeenFace = PaintsGlass || !linear ? _face : VolumeRule.Seen(_face, ground);
                faceGround = Composite = Color.Lerp(PaintsGlass ? ThemeColour.Opaque(under) : ground, ThemeColour.Opaque(_face), _face.a);
            }
            else if (_surface != null && _face.a > 0f && Pick is not { Ring: LineRing.Path })
            {
                var seen = _surface.Value.Wash ? _face : VolumeRule.Seen(_face, ground);
                SeenFace = seen;
                Emit(mgc, VolumeRule.Fill(face, _ => seen), null);
                faceGround = Composite = Color.Lerp(ground, ThemeColour.Opaque(_face), _face.a);
            }
            if (_gradient > 0f && _reach > 0f && Pick is not { Ring: LineRing.Path })
            {
                var lit = ThemeColour.Opaque(faceGround);
                bool glass = _glassFace && _face.a > 0f && !OnGlass;
                Emit(mgc, VolumeRule.Fill(face, y =>
                {
                    float top = _gradient * Mathf.Clamp01(1f - (y - face.Y) / (_reach * face.H));
                    return VolumeRule.Seen(White(glass ? VolumeRule.SheenInGlass(_face, lit, top) : top), lit);
                }), null);
            }
            var inset = new List<VolumeQuad>();
            for (int i = _inset.Count - 1; i >= 0; i--) inset.AddRange(VolumeRule.Bands(linear ? VolumeRule.OverGround(_inset[i], faceGround) : _inset[i], face));
            Emit(mgc, inset, null);
            if (FacePainted != null && SeenFace != _toldFace)
            {
                _toldFace = SeenFace;
                schedule.Execute(() => FacePainted?.Invoke());
            }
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
