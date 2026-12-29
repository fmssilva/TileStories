// One OPEN section's own parts: divider, start, tinted ground, eyebrow.
// The ground and its start are the kit's TsWash (the card passes its family, tone, amount and depth); the divider is a TsDivider
// (U-KIT-SEP-1); this view places them and turns them in as the section scrolls. Plain C#, owned by its SectionSheets.Sheet.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.LookKit;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class OpenSectionView
    {
        public const string RootClass = "card-open-section";
        public const string EdgeClass = RootClass + "__edge";
        public const string DividerClass = RootClass + "__divider";
        public const string EyebrowClass = RootClass + "__eyebrow";
        public const string RuleClass = RootClass + "__rule";
        public const string NameClass = RootClass + "__name";
        public const string GapClass = RootClass + "__gap";

        public TsWash Wash { get; }
        public VisualElement Ground => Wash.Ground;
        public VisualElement Edge { get; }
        public TsDivider Divider { get; }
        public VisualElement Gap { get; }
        public VisualElement StartTiles => Wash.Tiles;
        public VisualElement StartWave => Wash.Wave;
        public VisualElement Eyebrow { get; }
        public VisualElement Rule { get; }
        public TsText Name { get; }

        public SectionStyleRule.Style Style { get; private set; }
        public int Position { get; private set; }
        public float Progress { get; private set; }
        public bool Revealed => Progress >= 1f;
        public bool Drifting => Divider.Drifting;
        public float DriftOffset => Divider.DriftOffset;
        public Color TintColour => Wash.TintColour;
        public Color TextColour => Wash.TextColour;
        public TileRowOptions StartTileOptions => Wash.TileOptions;
        public WaveOptions WaveOptions => Wash.WaveOptions;
        public FadeOptions GroundOptions => Wash.GroundOptions;

        public System.Func<double> Clock
        {
            get => Divider.Clock;
            set => Divider.Clock = value;
        }

        private readonly VisualElement _host;
        private bool _revealStill;

        public OpenSectionView(VisualElement host)
        {
            _host = host;
            Wash = new TsWash(host);
            Edge = Part("card-open-section-edge", EdgeClass);
            Divider = new TsDivider { name = "card-open-section-divider", Paper = TsWash.Paper };
            Divider.AddToClassList(DividerClass);
            Gap = Part("card-open-section-gap", GapClass);
            Edge.Add(Divider);
            Edge.Add(Gap);
            Edge.Add(Wash.Tiles);
            Edge.Add(Wash.Wave);
            Eyebrow = Part("card-open-section-eyebrow", EyebrowClass);
            Rule = Part("card-open-section-rule", RuleClass);
            Name = new TsText("", "eyebrow") { name = "card-open-section-name", pickingMode = PickingMode.Ignore };
            Name.AddToClassList(NameClass);
            Eyebrow.Add(Rule);
            Eyebrow.Add(Name);
            Wash.Mark(Rule);
            Edge.RegisterCallback<GeometryChangedEvent>(_ => PlaceGround());
        }

        private static VisualElement Part(string name, string cls)
        {
            var e = new VisualElement { name = name, pickingMode = PickingMode.Ignore };
            e.AddToClassList(cls);
            return e;
        }

        public void Show(SectionStyleRule.Style style, int position, string family, string name, Texture2D image, bool words)
        {
            Style = style;
            Position = position;
            _revealStill = !UiMotion.Plays(_host, MotionRule.Entrance);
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
            Gap.style.display = WashRule.Drawn(style.Start) && shown ? DisplayStyle.Flex : DisplayStyle.None;

            Wash.Show(style.Start, family, ToneOf(style.Colour), style.Intensity, style.TintDepth, position % 2 == 1);
            Divider.Ink = Wash.TintToken;
            Progress = Reveals ? 0f : 1f;
            ApplyReveal();
        }

        public static string ToneOf(string colour) =>
            colour == CardOptions.SectionColourAccent ? TsTones.Accent : colour == CardOptions.SectionColourNeutral ? TsTones.Neutral : TsWash.FamilyTone;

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

        public void InkLabels(IEnumerable<VisualElement> labels) => Wash.Ink(new List<VisualElement>(labels) { Name });

        private void PlaceGround() =>
            Wash.GroundFrom(Edge.resolvedStyle.display == DisplayStyle.None || float.IsNaN(Edge.layout.height) ? 0f : Edge.layout.height);

        private void ApplyReveal()
        {
            Wash.Turn(Progress);
            if (Divider.style.display == DisplayStyle.Flex) Divider.Progress = Progress;
        }
    }
}
