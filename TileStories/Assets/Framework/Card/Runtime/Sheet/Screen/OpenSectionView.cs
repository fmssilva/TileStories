// One OPEN section's own parts: divider, start, tinted ground, eyebrow.
// The divider is the kit's TsDivider in the section's form and tint (U-KIT-SEP-1); the Start, Fade and Wave are the Look Kit's;
// this view resolves the theme's colours by name and places them. Plain C#, owned by its SectionSheets.Sheet.
using System.Collections.Generic;
using TileStories.LookKit;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class OpenSectionView
    {
        public const string RootClass = "card-open-section";
        public const string EdgeClass = RootClass + "__edge";
        public const string GroundClass = RootClass + "__ground";
        public const string DividerClass = RootClass + "__divider";
        public const string StartClass = RootClass + "__start";
        public const string EyebrowClass = RootClass + "__eyebrow";
        public const string RuleClass = RootClass + "__rule";
        public const string NameClass = RootClass + "__name";
        public const string GapClass = RootClass + "__gap";
        public const string SheetToken = "--ts-sheet-open";

        public VisualElement Ground { get; }
        public VisualElement Edge { get; }
        public TsDivider Divider { get; }
        public VisualElement Gap { get; }
        public VisualElement StartTiles { get; }
        public VisualElement StartTilesRow { get; }
        public VisualElement StartWave { get; }
        public VisualElement Eyebrow { get; }
        public VisualElement Rule { get; }
        public TsText Name { get; }

        public SectionStyleRule.Style Style { get; private set; }
        public int Position { get; private set; }
        public float Progress { get; private set; }
        public bool Revealed => Progress >= 1f;
        public bool Drifting => Divider.Drifting;
        public float DriftOffset => Divider.DriftOffset;
        public Color TintColour { get; private set; }
        public Color TextColour { get; private set; }
        public TileRowOptions StartTileOptions => _startTiles.Options;
        public WaveOptions WaveOptions => _wave.Options;
        public FadeOptions GroundOptions => _ground.Options;

        public System.Func<double> Clock
        {
            get => Divider.Clock;
            set => Divider.Clock = value;
        }

        private readonly VisualElement _host;
        private readonly FadePainter _ground = new(new FadeOptions(null));
        private readonly TileRowPainter _startTiles = new(new TileRowOptions());
        private readonly WavePainter _wave = new(new WaveOptions());
        private readonly RevealOptions _revealOptions = new();
        private string _tintToken;
        private string _textToken;
        private Texture2D _image;
        private bool _revealStill;
        private float _groundTop;
        private string _groupToken;
        private readonly List<VisualElement> _labels = new();

        public OpenSectionView(VisualElement host)
        {
            _host = host;
            Ground = Part("card-open-section-ground", GroundClass);
            Ground.AddManipulator(_ground);
            Edge = Part("card-open-section-edge", EdgeClass);
            Divider = new TsDivider { name = "card-open-section-divider", Paper = SheetToken };
            Divider.AddToClassList(DividerClass);
            Gap = Part("card-open-section-gap", GapClass);
            StartTiles = Part("card-open-section-tiles", StartClass + "-tiles");
            StartTilesRow = Part("card-open-section-tiles-row", StartClass + "-tiles-row");
            StartTilesRow.AddManipulator(_startTiles);
            StartTiles.Add(StartTilesRow);
            StartWave = Part("card-open-section-wave", StartClass + "-wave");
            StartWave.AddManipulator(_wave);
            Edge.Add(Divider);
            Edge.Add(Gap);
            Edge.Add(StartTiles);
            Edge.Add(StartWave);
            Eyebrow = Part("card-open-section-eyebrow", EyebrowClass);
            Rule = Part("card-open-section-rule", RuleClass);
            Name = new TsText("", "eyebrow") { name = "card-open-section-name", pickingMode = PickingMode.Ignore };
            Name.AddToClassList(NameClass);
            Eyebrow.Add(Rule);
            Eyebrow.Add(Name);
            Edge.RegisterCallback<GeometryChangedEvent>(_ => PlaceGround());
            Edge.RegisterCallback<AttachToPanelEvent>(_ => { ThemeController.ModeChanged -= Paint; ThemeController.ModeChanged += Paint; Paint(); });
            Edge.RegisterCallback<DetachFromPanelEvent>(_ => ThemeController.ModeChanged -= Paint);
        }

        private static VisualElement Part(string name, string cls)
        {
            var e = new VisualElement { name = name, pickingMode = PickingMode.Ignore };
            e.AddToClassList(cls);
            return e;
        }

        public void Show(SectionSheetRule.Run run, SectionStyleRule.Style style, int position, string groupColourToken, string name, Texture2D image,
            bool words)
        {
            Style = style;
            Position = position;
            _image = image;
            _revealStill = !UiMotion.Plays(_host, MotionRule.Entrance);
            _tintToken = SectionStyleRule.TintToken(style.Colour, groupColourToken);
            _groupToken = string.IsNullOrEmpty(groupColourToken) ? SectionStyleRule.AccentToken : groupColourToken;
            _textToken = SectionStyleRule.TextOf(string.IsNullOrEmpty(groupColourToken) ? SectionStyleRule.AccentToken : groupColourToken);
            Name.Words = name ?? "";
            Name.style.display = words && Name.Words.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;

            string divider = style.Divider;
            bool shown = divider != CardOptions.SectionDividerNone;
            Divider.style.display = shown ? DisplayStyle.Flex : DisplayStyle.None;
            Divider.Form = shown ? divider : TsDivider.Track;
            Divider.Pattern = style.DividerPattern;
            Divider.Picture = divider == TsDivider.Tiles ? image : null;
            Divider.Motion = style.Motion == CardOptions.SectionMotionStill ? TsDivider.Still
                : style.Motion == CardOptions.SectionMotionDrift ? TsDivider.Drift : TsDivider.Auto;
            bool drawnStart = style.Start == CardOptions.SectionStartTiles || style.Start == CardOptions.SectionStartWave;
            Gap.style.display = drawnStart && Divider.style.display == DisplayStyle.Flex ? DisplayStyle.Flex : DisplayStyle.None;
            StartTiles.style.display = style.Start == CardOptions.SectionStartTiles ? DisplayStyle.Flex : DisplayStyle.None;
            StartWave.style.display = style.Start == CardOptions.SectionStartWave ? DisplayStyle.Flex : DisplayStyle.None;

            Progress = Reveals ? 0f : 1f;
            Paint();
        }

        public void Scrolled(float progress)
        {
            float shown = Reveals ? RevealRule.Held(Progress, progress, Style.Once) : 1f;
            if (Mathf.Approximately(shown, Progress)) return;
            Progress = shown;
            ApplyReveal();
        }

        private bool Reveals => (Style.Motion == CardOptions.SectionMotionReveal || Style.Motion == CardOptions.SectionMotionDrift) && !_revealStill;

        public void Finish()
        {
            Progress = 1f;
            ApplyReveal();
        }

        public void Stop() => Divider.Stop();

        public void InkLabels(IEnumerable<VisualElement> labels)
        {
            _labels.Clear();
            _labels.AddRange(labels);
            if (_tintToken != null) InkLabels();
        }

        private void InkLabels()
        {
            foreach (var label in _labels) label.style.color = TextColour;
        }

        private void Paint()
        {
            if (_tintToken == null) return;
            Color sheet = Colour(SheetToken, default);
            sheet.a = 1f;
            Color tint = Colour(_tintToken, default);
            tint.a = 1f;
            TintColour = tint;
            TextColour = Colour(_textToken, Colour("--ts-ink", default));

            var stops = new List<FadeStop>();
            foreach (var (offset, amount) in SectionStyleRule.Stops(Style, Position, _groundTop))
                stops.Add(new FadeStop(offset, SectionStyleRule.Tint(sheet, tint, amount)));
            _ground.Options = new FadeOptions(stops);
            _wave.Options = new WaveOptions { Colour = SectionStyleRule.Tint(sheet, tint, Style.Intensity), Rise = _wave.Options.Rise };
            var startTiles = new TileRowOptions { Colour = tint, Paper = sheet, Size = TileRule.Unit, Joint = 1f };
            _startTiles.Options = startTiles;
            Divider.Ink = _tintToken;
            Rule.style.backgroundColor = Colour(_groupToken, tint);
            Name.style.color = TextColour;
            InkLabels();
            ApplyReveal();
        }

        private void PlaceGround()
        {
            float top = Edge.resolvedStyle.display == DisplayStyle.None || float.IsNaN(Edge.layout.height) ? 0f : Edge.layout.height;
            if (Mathf.Approximately(top, _groundTop)) return;
            _groundTop = top;
            PaintGround();
        }

        private void PaintGround()
        {
            if (_tintToken == null) return;
            Color sheet = Colour(SheetToken, default);
            sheet.a = 1f;
            var stops = new List<FadeStop>();
            foreach (var (offset, amount) in SectionStyleRule.Stops(Style, Position, _groundTop))
                stops.Add(new FadeStop(offset, SectionStyleRule.Tint(sheet, TintColour, amount)));
            _ground.Options = new FadeOptions(stops);
        }

        private void ApplyReveal()
        {
            float p = Progress;
            _startTiles.Options.ScaleOf = i => p >= 1f ? 1f : RevealRule.Turn(i, CountOf(StartTilesRow, _startTiles.Options), p, _revealOptions);
            _startTiles.Options.AlphaOf = i => p >= 1f ? 1f : RevealRule.Alpha(i, CountOf(StartTilesRow, _startTiles.Options), p, _revealOptions);
            _startTiles.Repaint();
            _wave.Options.Rise = Mathf.Lerp(0.15f, 1f, Mathf.Clamp01(RevealRule.Turn(0, 1, p, _revealOptions)));
            _wave.Repaint();
            if (Divider.style.display == DisplayStyle.Flex) Divider.Progress = p;
        }

        private static int CountOf(VisualElement row, TileRowOptions o)
        {
            float width = row.contentRect.width;
            return float.IsNaN(width) ? 0 : TileRule.CountFor(width, o.Size, o.Joint);
        }

        public TileRowOptions TileOptionsFor(string groupColourToken)
        {
            Color sheet = Colour(SheetToken, default);
            sheet.a = 1f;
            Color tint = Colour(SectionStyleRule.TintToken(Style.Colour, groupColourToken), default);
            tint.a = 1f;
            return new TileRowOptions { Colour = tint, Paper = sheet, Size = TileRule.Unit, Joint = 1f };
        }

        private Color Colour(string token, Color fallback) => CardTokenColours.TryResolve(_host, token, out Color c) ? c : fallback;
    }
}
