// The Wash (Level 1): a part's ground tinted in its family's colour, deepest at its top, with a start drawn there.
// The client passes a start (WashRule.Starts), a family, a tone, an amount and a depth; the kit mixes over the paper (WashRule), inks
// the client's words and mark in the family's text colour, and turns the start in with Progress (the wave rises, the tiles turn).
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.LookKit;

namespace TileStories.Services
{
    public sealed class TsWash
    {
        public const string Block = "ts-wash";
        public const string GroundClass = Block + "__ground", TilesClass = Block + "__tiles", TilesRowClass = Block + "__tiles-row", WaveClass = Block + "__wave";
        public const string FamilyTone = "family";
        public static readonly string[] Tones = { FamilyTone, TsTones.Accent, TsTones.Neutral };
        public const string Paper = "--ts-sheet-open", AccentToken = "--ts-accent", NeutralToken = "--ts-section-neutral", InkToken = "--ts-ink";

        public VisualElement Ground { get; }
        public VisualElement Tiles { get; }
        public VisualElement TilesRow { get; }
        public VisualElement Wave { get; }

        public string Start { get; private set; } = WashRule.Plain;
        public string Family { get; private set; }
        public string Tone { get; private set; } = FamilyTone;
        public float Amount { get; private set; }
        public float Depth { get; private set; } = 120f;
        public bool Band { get; private set; }
        public float Progress { get; private set; } = 1f;
        public Color TintColour { get; private set; }
        public Color TextColour { get; private set; }
        public TileRowOptions TileOptions => _tiles.Options;
        public WaveOptions WaveOptions => _wave.Options;
        public FadeOptions GroundOptions => _ground.Options;
        public string TintToken => TintTokenOf(Tone, Family);
        public string MarkToken => FamilyToken(Family) ?? AccentToken;

        private readonly VisualElement _host;
        private readonly FadePainter _ground = new(new FadeOptions(null));
        private readonly TileRowPainter _tiles = new(new TileRowOptions());
        private readonly WavePainter _wave = new(new WaveOptions());
        private readonly RevealOptions _reveal = new();
        private readonly List<VisualElement> _labels = new();
        private readonly List<VisualElement> _marks = new();
        private float _top;
        private bool _shown;

        public TsWash(VisualElement host)
        {
            _host = host;
            Ground = Part("ts-wash-ground", GroundClass);
            Ground.AddManipulator(_ground);
            Tiles = Part("ts-wash-tiles", TilesClass);
            TilesRow = Part("ts-wash-tiles-row", TilesRowClass);
            TilesRow.AddManipulator(_tiles);
            Tiles.Add(TilesRow);
            Wave = Part("ts-wash-wave", WaveClass);
            Wave.AddManipulator(_wave);
            Ground.RegisterCallback<AttachToPanelEvent>(_ => { ThemeController.ModeChanged -= Paint; ThemeController.ModeChanged += Paint; Paint(); });
            Ground.RegisterCallback<DetachFromPanelEvent>(_ => ThemeController.ModeChanged -= Paint);
        }

        // The wash's tile strip alone (a page's band of tiles, PoiCardSheetView): holder and row on the wash's classes, the row painted
        // by the given painter; a page never builds it from the wash's inner classes.
        public static VisualElement TileStrip(string name, IManipulator painter)
        {
            var strip = new VisualElement { name = name, pickingMode = PickingMode.Ignore };
            strip.AddToClassList(TilesClass);
            var row = new VisualElement { pickingMode = PickingMode.Ignore };
            row.AddToClassList(TilesRowClass);
            if (painter != null) row.AddManipulator(painter);
            strip.Add(row);
            return strip;
        }

        public static string FamilyToken(string family) => string.IsNullOrEmpty(family) ? null : "--ts-family-" + family;

        public static string TintTokenOf(string tone, string family) =>
            tone == TsTones.Accent ? AccentToken : tone == TsTones.Neutral ? NeutralToken : FamilyToken(family) ?? AccentToken;

        public static string TextTokenOf(string family) => (FamilyToken(family) ?? AccentToken) + "-text";

        public static TileRowOptions TilesOf(VisualElement under, string tone, string family)
        {
            Color paper = Resolve(under, Paper, default);
            Color tint = Resolve(under, TintTokenOf(tone, family), default);
            paper.a = tint.a = 1f;
            return new TileRowOptions { Colour = tint, Paper = paper, Size = TileRule.Unit, Joint = 1f };
        }

        public void Show(string start, string family, string tone, float amount, float depth, bool band = false)
        {
            Start = System.Array.IndexOf(WashRule.Starts, start) >= 0 ? start : WashRule.Plain;
            Family = family;
            Tone = System.Array.IndexOf(Tones, tone) >= 0 ? tone : FamilyTone;
            Amount = amount;
            Depth = depth;
            Band = band;
            _shown = true;
            Tiles.style.display = Start == WashRule.Tiles ? DisplayStyle.Flex : DisplayStyle.None;
            Wave.style.display = Start == WashRule.Wave ? DisplayStyle.Flex : DisplayStyle.None;
            Paint();
        }

        public void Turn(float progress)
        {
            Progress = Mathf.Clamp01(progress);
            ApplyTurn();
        }

        public void GroundFrom(float top)
        {
            if (Mathf.Approximately(top, _top)) return;
            _top = top;
            PaintGround();
        }

        public void Ink(IEnumerable<VisualElement> labels)
        {
            _labels.Clear();
            _labels.AddRange(labels);
            if (_shown) InkAll();
        }

        public void Mark(VisualElement mark)
        {
            if (!_marks.Contains(mark)) _marks.Add(mark);
            if (_shown) InkAll();
        }

        private static VisualElement Part(string name, string cls)
        {
            var e = new VisualElement { name = name, pickingMode = PickingMode.Ignore };
            e.AddToClassList(cls);
            return e;
        }

        private void Paint()
        {
            if (!_shown) return;
            Color paper = Resolve(_host, Paper, default);
            paper.a = 1f;
            Color tint = Resolve(_host, TintToken, default);
            tint.a = 1f;
            TintColour = tint;
            TextColour = Resolve(_host, TextTokenOf(Family), Resolve(_host, InkToken, default));
            PaintGround();
            _wave.Options = new WaveOptions { Colour = WashRule.Tint(paper, tint, Amount), Rise = _wave.Options.Rise };
            _tiles.Options = new TileRowOptions { Colour = tint, Paper = paper, Size = TileRule.Unit, Joint = 1f };
            InkAll();
            ApplyTurn();
        }

        private void PaintGround()
        {
            if (!_shown) return;
            Color paper = Resolve(_host, Paper, default);
            paper.a = 1f;
            var stops = new List<FadeStop>();
            foreach (var (offset, amount) in WashRule.Stops(Start, Amount, Depth, Band, _top))
                stops.Add(new FadeStop(offset, WashRule.Tint(paper, TintColour, amount)));
            _ground.Options = new FadeOptions(stops);
        }

        private void InkAll()
        {
            foreach (var label in _labels) label.style.color = TextColour;
            Color mark = Resolve(_host, MarkToken, TintColour);
            foreach (var m in _marks) m.style.backgroundColor = mark;
        }

        private void ApplyTurn()
        {
            float p = Progress;
            var o = _tiles.Options;
            o.ScaleOf = i => p >= 1f ? 1f : RevealRule.Turn(i, CountOf(o), p, _reveal);
            o.AlphaOf = i => p >= 1f ? 1f : RevealRule.Alpha(i, CountOf(o), p, _reveal);
            _tiles.Repaint();
            _wave.Options.Rise = Mathf.Lerp(0.15f, 1f, Mathf.Clamp01(RevealRule.Turn(0, 1, p, _reveal)));
            _wave.Repaint();
        }

        private int CountOf(TileRowOptions o)
        {
            float width = TilesRow.contentRect.width;
            return float.IsNaN(width) ? 0 : TileRule.CountFor(width, o.Size, o.Joint);
        }

        private static Color Resolve(VisualElement from, string token, Color fallback) =>
            !string.IsNullOrEmpty(token) && ThemeController.TryResolverFor(from, out var theme) && theme.TryColour(token, out Color c) ? c : fallback;
    }
}
