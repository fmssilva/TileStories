// The Panel bar (1.2.6, MD-482): a page's top or bottom bar surface.
// Under the row a client hands it; holding a TsTopBar it carries (the bar paints its one band), else Top: TopBarRule's flat-then-fall held to the row's middle, Bottom: a fade.
using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.LookKit;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsPanelBar : VisualElement
    {
        public const string Block = "ts-panelbar";
        public const string Gradient = "gradient", Opaque = "opaque", Glass = "glass", OverMedia = "over-media", Page = "page", Auto = "auto";
        public const string Floating = "floating";
        public const string Top = "top", Bottom = "bottom";
        public const string SlotClass = TsIconButton.Block + "--in-" + TsIconButton.InHead;
        public static readonly string[] Surfaces = { Gradient, Opaque, Glass, OverMedia, Page, Auto, Floating };
        private static readonly string[] Shows = { Gradient, Opaque, Glass, OverMedia, Page, Floating };
        public static readonly string[] Sides = { Top, Bottom };
        private static readonly CustomStyleProperty<Color> FadeColour = new("--ts-panelbar-fade");
        private static readonly CustomStyleProperty<float> FadeFrom = new("--panelbar-fade-from");

        private readonly VisualElement _fade = new() { name = "fade", pickingMode = PickingMode.Ignore };
        private readonly FadePainter _painter = new(new FadeOptions(null));
        private string _surface = Gradient;
        private string _side = Top;
        private Color _fadeColour;
        private float _fadeFrom;
        private Color _sheet, _dark;
        private float _top;
        private VisualElement _row;
        private float _pictureReach = float.NaN, _foot = float.NaN;

        public TsPanelBar() : this(null, Gradient, Top) { }

        public TsPanelBar(VisualElement row, string surface, string side) : this(surface, side)
        {
            AddToClassList(Block + "--row");
            if (row == null) return;
            _row = row;
            Add(row);
            EnableInClassList(Block + "--titled", row is TsTopBar bar && bar.Form != TsTopBar.Row);
            if (row is TsTopBar && side == Top) Carries = true;
        }

        private TsPanelBar(string surface, string side)
        {
            AddToClassList(Block);
            TsParts.Volume(this);
            Add(TsParts.Frame());
            _fade.AddToClassList(Block + "__fade");
            _fade.AddManipulator(_painter);
            Add(_fade);
            Surface = surface;
            Side = side;
            RegisterCallback<CustomStyleResolvedEvent>(e =>
            {
                _fadeColour = e.customStyle.TryGetValue(FadeColour, out var c) ? c : default;
                if (e.customStyle.TryGetValue(FadeFrom, out float a)) _fadeFrom = Mathf.Clamp01(a);
                ReadTheme();
                Show();
                Paint();
            });
            RegisterCallback<GeometryChangedEvent>(_ => { Show(); Paint(); });
        }

        private void ReadTheme()
        {
            if (!ThemeController.TryResolverFor(this, out var theme)) return;
            if (!theme.TryColour("--ts-glass-sheet", out _sheet)) _sheet = default;
            if (!theme.TryColour(SurfaceRule.TopOverMedia, out _dark)) _dark = default;
            if (!theme.TryNumber(SurfaceRule.TopMax, out _top)) _top = 0f;
        }

        public string Shown => _surface != Auto ? _surface : TopBarRule.OverPicture(_pictureReach, layout.height) ? OverMedia : Page;

        public float PictureReach { get => _pictureReach; set { _pictureReach = value; Show(); } }

        public FadeOptions Fade => _painter.Options;

        public event Action ShownChanged;

        public float Foot { get => _foot; set { if (_foot.Equals(value)) return; _foot = value; Paint(); } }

        private void Paint()
        {
            string shown = Shown;
            float h = Mathf.Max(1f, float.IsNaN(_foot) ? layout.height : Mathf.Max(layout.height, _foot));
            if (_side == Top)
            {
                var ink = shown == Page ? _sheet : shown == OverMedia ? _dark : _fadeColour;
                float hold = _row != null && _row.parent == this ? _row.layout.center.y : 0f;
                _painter.Options = new FadeOptions(TopBarRule.Bar(ink, shown == Gradient ? _top * _fadeFrom : _top, hold, h));
                return;
            }
            var from = _fadeColour;
            from.a *= _fadeFrom;
            var clear = from;
            clear.a = 0f;
            _painter.Options = new FadeOptions(new System.Collections.Generic.List<FadeStop> { new(0f, clear), new(h, from) });
        }

        public bool Carries
        {
            get => ClassListContains(Block + "--carries");
            set { EnableInClassList(Block + "--carries", value); _fade.style.display = value ? DisplayStyle.None : StyleKeyword.Null; TsSurface.Off(this, value); }
        }

        [UxmlAttribute] public string Surface { get => _surface; set { _surface = Array.IndexOf(Surfaces, value) >= 0 ? value : Gradient; Show(); } }
        [UxmlAttribute] public string Side { get => _side; set { _side = Array.IndexOf(Sides, value) >= 0 ? value : Top; TsParts.Modifier(this, Block, Sides, _side); Paint(); } }

        private void Show()
        {
            string shown = Shown;
            if (!ClassListContains(Block + "--" + shown))
            {
                TsParts.Modifier(this, Block, Shows, shown);
                Paint();
                ShownChanged?.Invoke();
            }
            foreach (var row in Children().OfType<TsTopBar>()) row.OverMedia = shown == OverMedia;
        }
    }
}
