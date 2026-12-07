using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // Playful's hand-drawn part: HandShapeRule's drawing of the --hand* spec its USS sets (the Lab's frames.js contract), painted past its box.
    [UxmlElement]
    public partial class TsRoughFrame : VisualElement
    {
        public const string Block = "ts-rough-frame";
        public static readonly string[] Sides = { "bottom", "top", "left", "right" };
        private const float TallPill = 72f;
        private const float TailHalfShare = 0.8f;

        private static readonly CustomStyleProperty<string> ShapeProperty = new("--hand");
        private static readonly CustomStyleProperty<Color> FaceProperty = new("--hand-face");
        private static readonly CustomStyleProperty<Color> InkProperty = new("--hand-ink");
        private static readonly CustomStyleProperty<Color> LipColProperty = new("--hand-lip-col");
        private static readonly CustomStyleProperty<Color> RingProperty = new("--hand-ring");
        private static readonly CustomStyleProperty<string> LipProperty = new("--hand-lip");
        private static readonly CustomStyleProperty<string> LipXProperty = new("--hand-lip-x");
        private static readonly CustomStyleProperty<string> RadiusProperty = new("--hand-r");
        private static readonly CustomStyleProperty<float> LineProperty = new("--hand-lw");
        private static readonly CustomStyleProperty<float> BreaksProperty = new("--hand-breaks");
        private static readonly CustomStyleProperty<string> VolumeProperty = new("--hand-volume");
        private static readonly CustomStyleProperty<string> ShineProperty = new("--hand-shine");
        private static readonly CustomStyleProperty<string> OpenProperty = new("--hand-open");
        private static readonly CustomStyleProperty<string> StitchProperty = new("--hand-stitch");
        private static readonly CustomStyleProperty<string> InkSwapProperty = new("--hand-ink-swap");

        private struct Contract
        {
            public string Shape, Lip, LipX, Radius, Volume, Shine, Open, Stitch, InkSwap;
            public Color Face, Ink, LipCol, Ring;
            public bool HasInk, HasLipCol;
            public float Line, Breaks;
            public bool HasBreaks;
        }

        private Contract _c;
        private int _seed = -1;
        private float _tailAt = -1f, _tail = 12f;
        private string _tailSide = "bottom";
        private string _key;
        private HandGeometry _geo;
        private double[] _edge;
        private float _edgeStep = 2f;
        private char _edgeSide = 't';
        private string _edgeKey = "";

        public int BuildCount { get; private set; }
        public HandSpec Spec { get; private set; }

        public TsRoughFrame()
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Draw;
            RegisterCallback<GeometryChangedEvent>(_ => Refresh());
            RegisterCallback<CustomStyleResolvedEvent>(e => { _c = Read(e.customStyle); Refresh(); });
        }

        [UxmlAttribute] public int Seed { get => _seed; set { _seed = value; Refresh(); } }
        // A face its part computes (a button's strong role tone, ButtonStateRule) over the USS --hand-face; null = the USS face
        public Color? FaceOverride { get => _faceOverride; set { if (_faceOverride == value) return; _faceOverride = value; Refresh(); } }
        private Color? _faceOverride;
        [UxmlAttribute] public float TailAt { get => _tailAt; set { _tailAt = value; Refresh(); } }
        [UxmlAttribute] public float Tail { get => _tail; set { _tail = Mathf.Max(0f, value); Refresh(); } }
        [UxmlAttribute] public string TailSide { get => _tailSide; set { _tailSide = Array.IndexOf(Sides, value) >= 0 ? value : "bottom"; Refresh(); } }

        public void SetEdge(float[] offsets, float step, char side)
        {
            var key = new System.Text.StringBuilder();
            bool any = false;
            if (offsets != null) foreach (float o in offsets) { any |= Mathf.Abs(o) > 0.05f; key.Append(Mathf.RoundToInt(o * 4f)).Append(','); }
            _edge = any ? System.Array.ConvertAll(offsets, o => (double)o) : null;
            _edgeStep = step;
            _edgeSide = side == 'b' ? 'b' : 't';
            _edgeKey = any ? step + ":" + key : "";
            Refresh();
        }

        public Rect BodyRect()
        {
            var r = contentRect;
            if (_tailAt < 0f) return r;
            float l = _tailSide == "left" ? _tail : 0f, t = _tailSide == "top" ? _tail : 0f;
            float rr = _tailSide == "right" ? _tail : 0f, b = _tailSide == "bottom" ? _tail : 0f;
            return new Rect(r.x + l, r.y + t, r.width - l - rr, r.height - t - b);
        }

        private static Contract Read(ICustomStyle s)
        {
            var c = new Contract();
            s.TryGetValue(ShapeProperty, out c.Shape);
            s.TryGetValue(FaceProperty, out c.Face);
            c.HasInk = s.TryGetValue(InkProperty, out c.Ink);
            c.HasLipCol = s.TryGetValue(LipColProperty, out c.LipCol);
            s.TryGetValue(RingProperty, out c.Ring);
            s.TryGetValue(LipProperty, out c.Lip);
            s.TryGetValue(LipXProperty, out c.LipX);
            s.TryGetValue(RadiusProperty, out c.Radius);
            if (!s.TryGetValue(LineProperty, out c.Line)) c.Line = 1f;
            c.HasBreaks = s.TryGetValue(BreaksProperty, out c.Breaks);
            s.TryGetValue(VolumeProperty, out c.Volume);
            s.TryGetValue(ShineProperty, out c.Shine);
            s.TryGetValue(OpenProperty, out c.Open);
            s.TryGetValue(StitchProperty, out c.Stitch);
            s.TryGetValue(InkSwapProperty, out c.InkSwap);
            return c;
        }

        private void Refresh()
        {
            var spec = BuildSpec(out var shift);
            string key = spec == null ? null : spec.Key() + shift;
            if (key == _key) return;
            _key = key;
            Spec = spec;
            _geo = spec == null ? null : HandShapeRule.Build(spec);
            if (_geo != null)
            {
                BuildCount++;
                foreach (var poly in _geo.Polys) for (int i = 0; i < poly.Points.Length; i++) poly.Points[i] += shift;
            }
            MarkDirtyRepaint();
        }

        private HandSpec BuildSpec(out Vector2 shift)
        {
            shift = Vector2.zero;
            string shape = Clean(_c.Shape);
            float w = layout.width, h = layout.height;
            if (shape == "" || shape == "none" || float.IsNaN(w) || w < 1f || h < 1f) return null;
            if (parent != null)
            {
                var b = parent.resolvedStyle;
                shift = new Vector2(-b.borderLeftWidth, -b.borderTopWidth);
                w += b.borderLeftWidth + b.borderRightWidth;
                h += b.borderTopWidth + b.borderBottomWidth;
            }
            if (!ThemeController.TryResolverFor(this, out var theme)) return null;
            var kind = shape switch { "pill" => HandShapeKind.Pill, "circle" => HandShapeKind.Circle, "balloon" => HandShapeKind.Balloon, "hill" => HandShapeKind.Hill, "brush" => HandShapeKind.Brush, _ => HandShapeKind.Box };
            float radius = Px(theme, _c.Radius);
            if (kind == HandShapeKind.Pill && h > TallPill) { kind = HandShapeKind.Box; radius = Px(theme, "--ts-radius-xl"); }
            var line = HandLine.For(ThemeController.Load(ThemeController.DefaultThemeKey));
            float wobble = Px(theme, "--ts-wobble");
            var spec = new HandSpec
            {
                Shape = kind, W = w, H = h, R = radius, Seed = _seed >= 0 ? _seed : AutoSeed(),
                Lw = Px(theme, "--ts-outline-width") * _c.Line, Lo = line.lo, Hi = line.hi, Breaks = _c.HasBreaks ? _c.Breaks : line.breaks,
                Amp = Mathf.Min(wobble, Mathf.Min(w, h) * 0.06f), Lip = Px(theme, _c.Lip), LipDx = Px(theme, _c.LipX),
                Face = _faceOverride ?? _c.Face, Ink = _c.HasInk ? _c.Ink : Colour(theme, "--ts-outline"),
                InkAlt = Clean(_c.InkSwap) == "off" ? System.Array.Empty<Color>() : new[] { Colour(theme, "--ts-outline"), Colour(theme, "--ts-shadow-hard"), Colour(theme, "--ts-ink"), Colour(theme, "--ts-sheet-open") },
                Ground = Colour(theme, "--ts-bg"),
                LipCol = _c.HasLipCol ? _c.LipCol : Colour(theme, "--ts-shadow-hard"),
                Shine = !line.volume || Clean(_c.Shine) == "none" ? default : Colour(theme, "--ts-shine"),
                Volume = line.volume && Clean(_c.Volume) == "on", Ring = _c.Ring, RingGap = Px(theme, "--ts-focus-gap") is var g && g > 0 ? g : 3,
                OpenBottom = Clean(_c.Open) == "b", Stitch = Clean(_c.Stitch) == "on", ShineCorner = Clean(_c.Shine) == "corner",
                Edge = _edge, EdgeStep = _edgeStep, EdgeSide = _edgeSide, EdgeKey = _edgeKey,
            };
            if (_tailAt >= 0f)
            {
                char side = _tailSide[0];
                float len = side == 't' || side == 'b' ? w : h;
                spec.Tail = new HandTail { Side = side, Pos = _tailAt * len, Depth = _tail, Half = _tail * TailHalfShare, Inside = true };
                spec.R = Mathf.Min((float)spec.R, Mathf.Max(0f, (len - 4.4f * _tail * TailHalfShare) / 2f));
            }
            return spec;
        }

        private int AutoSeed()
        {
            var part = parent;
            if (part == null) return 0;
            int at = part.parent?.IndexOf(part) ?? 0;
            foreach (string c in part.GetClasses()) return Math.Max(0, at) + c.Length % 7;
            return Math.Max(0, at);
        }

        private static string Clean(string v) => (v ?? "").Trim().Trim('"');

        private static float Px(ThemeResolver theme, string v)
        {
            v = Clean(v);
            if (v == "") return 0f;
            if (v.StartsWith("--")) return theme.TryPixels(v, out float px) ? px : theme.TryNumber(v, out float n) ? n : 0f;
            return float.TryParse(v.Replace("px", ""), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float f) ? f : 0f;
        }

        private static Color Colour(ThemeResolver theme, string token) => theme.TryColour(token, out var c) ? c : default;

        private void Draw(MeshGenerationContext mgc)
        {
            if (_geo == null) return;
            var p = mgc.painter2D;
            foreach (var poly in _geo.Polys)
            {
                if (poly.Points.Length < 2) continue;
                if (poly.Stroke > 0f) { Dashes(p, poly); continue; }
                p.fillColor = poly.Fill;
                p.BeginPath();
                p.MoveTo(poly.Points[0]);
                for (int i = 1; i < poly.Points.Length; i++) p.LineTo(poly.Points[i]);
                p.ClosePath();
                p.Fill();
            }
        }

        private static void Dashes(Painter2D p, HandPoly poly)
        {
            const float on = 5f, off = 4f;
            p.strokeColor = poly.Fill;
            p.lineWidth = poly.Stroke;
            float walked = 0f;
            var pts = poly.Points;
            p.BeginPath();
            for (int i = 0; i < pts.Length; i++)
            {
                Vector2 a = pts[i], b = pts[(i + 1) % pts.Length];
                float len = Vector2.Distance(a, b);
                for (float t = 0f; t < len;)
                {
                    float phase = walked % (on + off), step = Mathf.Min(len - t, phase < on ? on - phase : on + off - phase);
                    if (phase < on) { p.MoveTo(Vector2.Lerp(a, b, t / len)); p.LineTo(Vector2.Lerp(a, b, (t + step) / len)); }
                    t += step; walked += step;
                }
            }
            p.Stroke();
        }
    }

    public readonly struct HandLine
    {
        public readonly float lo, hi, breaks;
        public readonly bool volume;

        private HandLine(float lo, float hi, float breaks, bool volume) { this.lo = lo; this.hi = hi; this.breaks = breaks; this.volume = volume; }

        public static HandLine For(ThemeAsset theme)
        {
            ThemeMaterial balloon = null;
            if (theme != null) foreach (var m in theme.Materials) if (m.key == "balloon") balloon = m;
            string Opt(string k) { if (balloon != null) foreach (var o in balloon.options) if (o.key == k) return o.value; return ""; }
            string kind = Opt("outline");
            if (kind == "" || kind == "w") kind = "hand";
            float lo = 0.62f, hi = 1.32f, breaks = 1f;
            if (theme != null) foreach (var l in theme.HandLines) if (l.key == kind) { lo = l.lo; hi = l.hi; breaks = l.breaks; }
            if (kind == "hand")
            {
                lo = Num(Opt("lineLo"), lo); hi = Num(Opt("lineHi"), hi); breaks = Num(Opt("lineBreaks"), breaks);
            }
            return new HandLine(lo, hi, breaks, Opt("volume") != "off");
        }

        private static float Num(string v, float fallback) =>
            float.TryParse(v, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float f) ? f : fallback;
    }
}
