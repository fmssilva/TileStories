// The Divider: the kit's one separator, five levels from plain to artistic.
// track (line) · light (hair + centre glow; Fine = the top-bar seam, A) · symbol (fading arms round a kit symbol) · tiles (tile row, mosaic, fine mosaic or a picture strip) ·
// flourish (curls + centre symbol, drawn in). Strong: a heavier track; a track with an Ink is painted in it. Motion only through UiMotion (U-KIT-SEP-1).
using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.LookKit;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsDivider : VisualElement
    {
        public const string Block = "ts-divider";
        public const string Track = "track", Light = "light", Symbol = "symbol", Tiles = "tiles", Flourish = "flourish";
        public static readonly string[] Forms = { Track, Light, Symbol, Tiles, Flourish };
        public static readonly string[] FormNames = { "Base line", "Light line", "Line with symbol", "Tile line", "Important line" };
        private static readonly Dictionary<string, string> OldNames = new() { ["rail"] = Track };

        public const string TileRow = "tile-row", Mosaic = "mosaic", MosaicFine = "mosaic-fine";
        public static readonly string[] Patterns = { TileRow, Mosaic, MosaicFine };
        public const string Fade = "fade", Solid = "solid";
        public static readonly string[] ArmsKinds = { Fade, Solid };
        public const string Auto = "auto", Still = "still", Reveal = "reveal", Drift = "drift", Draw = "draw";
        public static readonly string[] TilesMotions = { Still, Reveal, Drift };
        public static readonly string[] FlourishMotions = { Still, Draw };

        public const string LightInk = "--ts-line-light", LightGlow = "--ts-line-light-glow", LightWidth = "--ts-line-light-width",
            LightGlowWidth = "--ts-line-light-glow-width", LightFade = "--ts-line-light-fade";
        public const string FineInk = "--ts-line-light-fine", FineGlow = "--ts-line-light-fine-glow", FineGlowWidth = "--ts-line-light-fine-glow-width";
        public const string SymbolSize = "--ts-line-symbol-size", SymbolGap = "--ts-line-symbol-gap", ArmWidth = "--ts-line-symbol-arm-width",
            ArmAlpha = "--ts-line-symbol-arm-alpha";
        public const string TileSize = "--ts-line-tiles-size", TileJoint = "--ts-line-tiles-joint", StripHeight = "--ts-line-tiles-strip",
            RevealTime = "--ts-line-tiles-reveal-time", DriftSpeed = "--ts-line-tiles-drift-speed";
        public const string FlourishHeight = "--ts-line-flourish-height", FlourishStroke = "--ts-line-flourish-stroke", FlourishSymbol = "--ts-line-flourish-symbol",
            FlourishWobble = "--ts-line-flourish-wobble", DrawTime = "--ts-line-flourish-draw-time";
        public const string PickSymbol = ComponentPicks.Prefix + "divider-symbol", PickArms = ComponentPicks.Prefix + "divider-arms",
            PickPattern = ComponentPicks.Prefix + "divider-pattern", PickTilesMotion = ComponentPicks.Prefix + "divider-tiles-motion",
            PickFlourishMotion = ComponentPicks.Prefix + "divider-flourish-motion";
        public const string DefaultInk = "--ts-accent-text", DefaultPaper = "--ts-sheet-open", DefaultSymbol = "azulejo";

        public static readonly string[] LightTokens = { LightInk, LightGlow, LightWidth, LightGlowWidth, LightFade, FineInk, FineGlow, FineGlowWidth };
        public static readonly string[] Picks = { PickSymbol, PickArms, PickPattern, PickTilesMotion, PickFlourishMotion };
        public static readonly string[] Tokens = LightTokens.Concat(new[]
        {
            SymbolSize, SymbolGap, ArmWidth, ArmAlpha, TileSize, TileJoint, StripHeight, RevealTime, DriftSpeed,
            FlourishHeight, FlourishStroke, FlourishSymbol, FlourishWobble, DrawTime,
        }).Concat(Picks).ToArray();

        private static readonly string[] Ways = { "across", "down" };
        public const string IconClass = Block + "__symbol", FillClass = Block + "__fill", StrongClass = Block + "--strong", InkedClass = Block + "--inked";

        private string _form = Track, _motion = Auto, _ink = DefaultInk, _paper = DefaultPaper, _symbol, _pattern;
        private bool _fine, _fed, _played, _sized, _none, _inked;
        private float _shown = 1f;
        private Texture2D _picture;
        private TsIcon _icon;
        private VisualElement _tiles, _strip, _dots, _curls;
        private TileRowPainter _tilePainter;
        private DotRowPainter _dotPainter;
        private FlourishPainter _curlPainter;
        private readonly KitTicker _play, _drift;
        private readonly RevealOptions _reveal = new();

        public TsDivider() : this(Track) { }

        public TsDivider(string form, bool down = false)
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Paint;
            _play = new KitTicker(this, Played);
            _drift = new KitTicker(this, Drifted);
            RegisterCallback<GeometryChangedEvent>(_ => { Start(); MarkDirtyRepaint(); });
            RegisterCallback<CustomStyleResolvedEvent>(_ => Size());
            RegisterCallback<AttachToPanelEvent>(_ => { ThemeController.ModeChanged -= Size; ThemeController.ModeChanged += Size; Size(); });
            RegisterCallback<DetachFromPanelEvent>(_ => { ThemeController.ModeChanged -= Size; _drift.Stop(); });
            Form = form;
            Down = down;
        }

        public void Stop()
        {
            _play.Stop();
            _drift.Stop();
        }

        public static string Of(string name) =>
            name != null && Array.IndexOf(Forms, name) >= 0 ? name : name != null && OldNames.TryGetValue(name, out string now) ? now : Track;

        [UxmlAttribute] public string Form { get => _form; set { _form = Of(value); TsParts.Modifier(this, Block, Forms, _form); Build(); Size(); } }
        [UxmlAttribute] public bool Down { get => ClassListContains(Block + "--down"); set { TsParts.Modifier(this, Block, Ways, value ? "down" : "across"); Size(); } }
        [UxmlAttribute] public bool Fine { get => _fine; set { _fine = value; Size(); } }
        [UxmlAttribute] public bool Strong { get => ClassListContains(StrongClass); set => EnableInClassList(StrongClass, value); }
        public string Ink { get => _ink; set { _inked = !string.IsNullOrEmpty(value); _ink = _inked ? value : DefaultInk; EnableInClassList(InkedClass, _inked); Size(); } }
        // data, not look: the colour the author gave the section or element (its family token); the kit paints the line in it
        public string Colour { get => _inked ? _ink : null; set => Ink = value; }
        public string Paper { get => _paper; set { _paper = string.IsNullOrEmpty(value) ? DefaultPaper : value; Size(); } }
        public string SymbolName { get => _symbol; set { _symbol = string.IsNullOrEmpty(value) ? null : value; Size(); } }
        public string Pattern { get => _pattern; set { _pattern = Array.IndexOf(Patterns, value) >= 0 ? value : null; Size(); } }
        public Texture2D Picture { get => _picture; set { _picture = value; Size(); } }
        public string Motion { get => _motion; set { _motion = string.IsNullOrEmpty(value) ? Auto : value; _played = false; Size(); } }

        public float Progress
        {
            get => _shown;
            set
            {
                _fed = true;
                _play.Stop();
                _shown = Moves(MotionNow) ? Mathf.Clamp01(value) : 1f;
                if (_shown > 0f) StartDrift();
                Apply();
            }
        }

        public float Drawn { get; private set; }
        public Color Painted { get; private set; }
        public bool Drifting => _drift.Running;
        public bool Playing => _play.Running;
        public float DriftOffset { get; private set; }
        public TsIcon SymbolIcon => _icon;
        public Func<double> Clock { get => _play.Clock; set { _play.Clock = value; _drift.Clock = value; } }

        public string SymbolNow => _symbol ?? PickOr(PickSymbol, DefaultSymbol, s => TsIcons.IsSymbol(s));
        public string ArmsNow => PickOr(PickArms, Fade, s => Array.IndexOf(ArmsKinds, s) >= 0);
        public string PatternNow => _picture != null ? "picture" : _pattern ?? PickOr(PickPattern, TileRow, s => Array.IndexOf(Patterns, s) >= 0);

        public string MotionNow
        {
            get
            {
                if (_form == Tiles)
                {
                    string m = _motion == Auto ? PickOr(PickTilesMotion, Reveal, s => Array.IndexOf(TilesMotions, s) >= 0) : _motion;
                    if (m == Draw) m = Reveal;
                    if (Array.IndexOf(TilesMotions, m) < 0) m = Still;
                    return m == Drift && PatternNow == TileRow ? Reveal : m;
                }
                if (_form == Flourish)
                {
                    string m = _motion == Auto ? PickOr(PickFlourishMotion, Draw, s => Array.IndexOf(FlourishMotions, s) >= 0) : _motion;
                    return m == Still ? Still : Draw;
                }
                return Still;
            }
        }

        private bool Moves(string motion) =>
            motion == Draw ? UiMotion.Plays(this, MotionRule.Entrance)
            : motion == Reveal || motion == Drift ? UiMotion.Plays(this, MotionRule.ScrollEffect)
            : false;

        private string PickOr(string token, string fallback, Func<string, bool> known) =>
            ThemeController.TryResolverFor(this, out var theme) && theme.TryPick(token, out string pick) && known(pick?.Trim()) ? pick.Trim() : fallback;

        private void Build()
        {
            bool icon = _form == Symbol || _form == Flourish, tiles = _form == Tiles;
            if (icon && _icon == null)
            {
                _icon = new TsIcon(DefaultSymbol) { name = "symbol" };
                _icon.AddToClassList(IconClass);
                Add(_icon);
            }
            if (tiles && _tiles == null)
            {
                _tilePainter = new TileRowPainter(new TileRowOptions());
                _tiles = Fill("tiles");
                _tiles.AddManipulator(_tilePainter);
                _strip = Fill("strip");
                _dotPainter = new DotRowPainter(new DotRowOptions());
                _dots = Fill("dots");
                _dots.AddManipulator(_dotPainter);
            }
            if (_form == Flourish && _curls == null)
            {
                _curlPainter = new FlourishPainter(new FlourishOptions());
                _curls = Fill("curls");
                _curls.AddManipulator(_curlPainter);
                _curls.SendToBack();
            }
            if (_icon != null) _icon.style.display = icon ? DisplayStyle.Flex : DisplayStyle.None;
            foreach (var e in new[] { _tiles, _strip, _dots }) if (e != null && !tiles) e.style.display = DisplayStyle.None;
            if (_curls != null) _curls.style.display = _form == Flourish ? DisplayStyle.Flex : DisplayStyle.None;
            _played = false;
        }

        private VisualElement Fill(string name)
        {
            var e = new VisualElement { name = name, pickingMode = PickingMode.Ignore };
            e.AddToClassList(FillClass);
            Add(e);
            return e;
        }

        private void Size()
        {
            bool none = _form != Track && Down;
            if (none != _none)
            {
                style.width = none ? 0f : StyleKeyword.Null;
                _none = none;
            }
            float? height = none || _form == Track ? null : HeightNow();
            if (height != null)
            {
                if (!_sized || Mathf.Abs(style.height.value.value - height.Value) > 0.01f) style.height = height.Value;
                _sized = true;
            }
            else if (_sized)
            {
                style.height = StyleKeyword.Null;
                _sized = false;
            }
            Apply();
        }

        private float? HeightNow()
        {
            if (!ThemeController.TryResolverFor(this, out var theme)) return null;
            float px;
            switch (_form)
            {
                case Light: return theme.TryPixels(_fine ? FineGlowWidth : LightGlowWidth, out px) ? px : null;
                case Symbol: return theme.TryPixels(SymbolSize, out px) ? px : null;
                case Flourish: return theme.TryPixels(FlourishHeight, out px) ? px : null;
                case Tiles:
                    string pattern = PatternNow;
                    if (pattern == Mosaic) return MosaicRule.Height;
                    if (pattern == MosaicFine) return DotRowRule.Height;
                    return theme.TryPixels(pattern == TileRow ? TileSize : StripHeight, out px) ? px : null;
                default: return null;
            }
        }

        private void Start()
        {
            if (panel == null || float.IsNaN(contentRect.width) || contentRect.width < 1f) return;
            string motion = MotionNow;
            if (!_fed && !_played)
            {
                _played = true;
                if (motion != Still && Moves(motion) && ThemeController.TryResolverFor(this, out var theme) && theme.TryNumber(motion == Draw ? DrawTime : RevealTime, out float t) && t > 0f)
                {
                    _shown = 0f;
                    _play.Start();
                }
                else _shown = 1f;
                Apply();
            }
            if (!_fed || _shown > 0f) StartDrift();
        }

        private void StartDrift()
        {
            if (_form == Tiles && MotionNow == Drift && panel != null && !_drift.Running && UiMotion.Plays(this, MotionRule.AmbientLoop)) _drift.Start();
            else if (_drift.Running && (MotionNow != Drift || !UiMotion.Plays(this, MotionRule.AmbientLoop))) { _drift.Stop(); DriftOffset = 0f; Apply(); }
        }

        private void Played(float elapsed)
        {
            float t = ThemeController.TryResolverFor(this, out var theme) && theme.TryNumber(MotionNow == Draw ? DrawTime : RevealTime, out float s) ? s : 0f;
            _shown = t > 0f ? Mathf.Clamp01(elapsed / t) : 1f;
            if (_shown >= 1f) _play.Stop();
            Apply();
        }

        private void Drifted(float elapsed)
        {
            float speed = ThemeController.TryResolverFor(this, out var theme) && theme.TryNumber(DriftSpeed, out float v) ? v : 0f;
            DriftOffset = DriftRule.Offset(elapsed, Period(), new DriftOptions { Speed = speed });
            Apply();
        }

        private float Period()
        {
            string pattern = PatternNow;
            if (pattern == Mosaic) return MosaicRule.Width;
            if (pattern == MosaicFine) return DotRowRule.Period * DotRowRule.Pitch;
            if (pattern == TileRow) return _tilePainter?.Options.Pitch ?? TileRule.Unit;
            var o = StripNow(StripHeightNow());
            return o.RepeatWidth;
        }

        private float StripHeightNow() => ThemeController.TryResolverFor(this, out var theme) && theme.TryPixels(StripHeight, out float h) ? h : 0f;

        private StripOptions StripNow(float height) =>
            PatternNow == Mosaic ? new StripOptions { Texture = MosaicRule.Texture(), Height = MosaicRule.Height, TileWidth = MosaicRule.Width }
            : new StripOptions { Texture = _picture, Height = height };

        private void Apply()
        {
            MarkDirtyRepaint();
            if (!ThemeController.TryResolverFor(this, out var theme)) return;
            Color ink = theme.TryColour(_ink, out var c) ? c : default;
            float p = _shown;
            if (_icon != null && _icon.style.display != DisplayStyle.None)
            {
                float size = theme.TryPixels(_form == Flourish ? FlourishSymbol : SymbolSize, out float s) ? s : 0f;
                _icon.style.width = size;
                _icon.style.height = size;
                _icon.Function = SymbolNow;
                _icon.Ink = _ink;
                _icon.style.opacity = _form == Flourish ? p : 1f;
            }
            if (_form == Tiles) ApplyTiles(theme, ink, p);
            if (_form == Flourish && _curlPainter != null)
            {
                _curlPainter.Options = new FlourishOptions
                {
                    Colour = ink, Progress = p,
                    Stroke = theme.TryPixels(FlourishStroke, out float stroke) ? stroke : 0f,
                    Wobble = theme.TryNumber(FlourishWobble, out float wobble) ? wobble : 0f,
                };
                Drawn = contentRect.width;
            }
        }

        private void ApplyTiles(ThemeResolver theme, Color ink, float p)
        {
            string pattern = PatternNow;
            _tiles.style.display = pattern == TileRow ? DisplayStyle.Flex : DisplayStyle.None;
            _strip.style.display = pattern == Mosaic || pattern == "picture" ? DisplayStyle.Flex : DisplayStyle.None;
            _dots.style.display = pattern == MosaicFine ? DisplayStyle.Flex : DisplayStyle.None;
            if (pattern == TileRow)
            {
                Color paper = theme.TryColour(_paper, out var pc) ? pc : default;
                paper.a = 1f;
                var o = new TileRowOptions
                {
                    Colour = ink, Paper = paper, Offset = DriftOffset,
                    Size = theme.TryPixels(TileSize, out float size) ? size : 0f,
                    Joint = theme.TryPixels(TileJoint, out float joint) ? joint : 0f,
                };
                int count = TileRule.CountFor(Mathf.Max(0f, contentRect.width), o.Size, o.Joint);
                if (p < 1f)
                {
                    o.ScaleOf = i => RevealRule.Turn(i, count, p, _reveal);
                    o.AlphaOf = i => RevealRule.Alpha(i, count, p, _reveal);
                }
                _tilePainter.Options = o;
            }
            else if (pattern == MosaicFine)
            {
                int count = Mathf.CeilToInt(Mathf.Max(0f, contentRect.width) / DotRowRule.Pitch);
                _dotPainter.Options = new DotRowOptions { Colour = ink, Offset = DriftOffset, AlphaOf = p < 1f ? i => RevealRule.Alpha(i, count, p, _reveal) : null };
            }
            else
            {
                var o = StripNow(StripHeightNow());
                o.Offset = DriftOffset;
                o.Alpha = RevealRule.Alpha(0, 1, p, _reveal);
                Strip.Apply(_strip, o);
                _strip.style.unityBackgroundImageTintColor = pattern == Mosaic ? new StyleColor(ink) : StyleKeyword.Null;
            }
            Drawn = contentRect.width;
        }

        private void Paint(MeshGenerationContext mgc)
        {
            if (_form == Track) { PaintTrack(mgc); return; }
            if (_form == Tiles || Down) return;
            Drawn = 0f;
            if (!ThemeController.TryResolverFor(this, out var theme)) return;
            float w = contentRect.width, h = contentRect.height;
            if (float.IsNaN(w) || w < 1f || float.IsNaN(h)) return;
            if (!theme.TryStops(LightFade, out var fade) || fade.stops == null || fade.stops.Count < 2) { theme.Missing(LightFade); return; }
            var shape = fade.stops.ToArray();
            if (_form == Light || _form == Flourish)
            {
                bool fine = _fine && _form == Light;
                string inkToken = fine ? FineInk : LightInk, glowToken = fine ? FineGlow : LightGlow, haloToken = fine ? FineGlowWidth : LightGlowWidth;
                if (!theme.TryColour(inkToken, out var ink)) { theme.Missing(inkToken); return; }
                if (!theme.TryColour(glowToken, out var glow)) { theme.Missing(glowToken); return; }
                if (!theme.TryPixels(LightWidth, out float line)) { theme.Missing(LightWidth); return; }
                if (!theme.TryPixels(haloToken, out float halo)) { theme.Missing(haloToken); return; }
                if (_form == Flourish) { ink = default; halo = theme.TryPixels(LightGlowWidth, out float g) ? g : halo; glow.a *= _shown; }
                Band(mgc, shape, 0f, w, h / 2f, line, halo, ink, glow);
                Drawn = w;
                return;
            }
            if (!theme.TryColour(_ink, out var arm)) { theme.Missing(_ink); return; }
            if (!theme.TryPixels(ArmWidth, out float armWidth)) { theme.Missing(ArmWidth); return; }
            if (!theme.TryNumber(ArmAlpha, out float armAlpha)) { theme.Missing(ArmAlpha); return; }
            float size = theme.TryPixels(SymbolSize, out float s) ? s : 0f, gap = theme.TryPixels(SymbolGap, out float gp) ? gp : 0f;
            float inner = Mathf.Max(0f, (w - size) / 2f - gap);
            arm.a *= armAlpha;
            bool fades = ArmsNow == Fade;
            var left = fades ? new[] { new Vector2(0f, 0f), new Vector2(1f, 1f) } : new[] { new Vector2(0f, 1f), new Vector2(1f, 1f) };
            var right = fades ? new[] { new Vector2(0f, 1f), new Vector2(1f, 0f) } : left;
            Band(mgc, left, 0f, inner, h / 2f, armWidth, 0f, arm, default);
            Band(mgc, right, w - inner, inner, h / 2f, armWidth, 0f, arm, default);
            Drawn = w;
        }

        private void PaintTrack(MeshGenerationContext mgc)
        {
            float w = contentRect.width, h = contentRect.height;
            Drawn = float.IsNaN(w) ? 0f : Down ? h : w;
            Painted = default;
            if (!_inked || float.IsNaN(w) || float.IsNaN(h) || w < 1f || h < 1f || !ThemeController.TryResolverFor(this, out var theme) || !theme.TryColour(_ink, out var bar)) return;
            float r = Mathf.Min(w, h) / 2f;
            var a = Down ? new Vector2(w / 2f, r) : new Vector2(r, h / 2f);
            var b = Down ? new Vector2(w / 2f, h - r) : new Vector2(w - r, h / 2f);
            var p = mgc.painter2D;
            p.fillColor = bar;
            p.BeginPath();
            p.Arc(a, r, 0f, 360f);
            p.Fill();
            p.BeginPath();
            p.Arc(b, r, 0f, 360f);
            p.Fill();
            p.BeginPath();
            p.MoveTo(Down ? new Vector2(0f, a.y) : new Vector2(a.x, 0f));
            p.LineTo(Down ? new Vector2(w, a.y) : new Vector2(b.x, 0f));
            p.LineTo(Down ? new Vector2(w, b.y) : new Vector2(b.x, h));
            p.LineTo(Down ? new Vector2(0f, b.y) : new Vector2(a.x, h));
            p.ClosePath();
            p.Fill();
            Painted = bar;
        }

        private static void Band(MeshGenerationContext mgc, Vector2[] shape, float x0, float width, float mid, float line, float halo, Color ink, Color glow)
        {
            if (width < 1f) return;
            var at = shape.Select(v => Mathf.Clamp01(v.x)).Distinct().OrderBy(x => x).ToList();
            halo = Mathf.Max(halo, line) / 2f;
            var rows = new[] { (mid - halo, glow, 0f), (mid, glow, 1f), (mid + halo, glow, 0f), (mid - line / 2f, ink, 1f), (mid + line / 2f, ink, 1f) };
            int n = at.Count;
            var verts = new Vertex[n * rows.Length];
            for (int i = 0; i < n; i++)
            {
                float a = GlintRule.StopAt(shape, at[i]);
                for (int r = 0; r < rows.Length; r++)
                {
                    var c = rows[r].Item2;
                    c.a *= a * rows[r].Item3;
                    verts[r * n + i] = new Vertex { position = new Vector3(x0 + at[i] * width, rows[r].Item1, Vertex.nearZ), tint = c };
                }
            }
            var bands = new[] { (0, 1), (1, 2), (3, 4) };
            var idx = new ushort[bands.Length * (n - 1) * 6];
            int k = 0;
            foreach (var (top, bottom) in bands)
                for (int i = 0; i < n - 1; i++)
                {
                    int a0 = top * n + i, b0 = bottom * n + i;
                    idx[k++] = (ushort)a0; idx[k++] = (ushort)(a0 + 1); idx[k++] = (ushort)(b0 + 1);
                    idx[k++] = (ushort)a0; idx[k++] = (ushort)(b0 + 1); idx[k++] = (ushort)b0;
                }
            var mesh = mgc.Allocate(verts.Length, idx.Length);
            mesh.SetAllVertices(verts);
            mesh.SetAllIndices(idx);
        }
    }
}
