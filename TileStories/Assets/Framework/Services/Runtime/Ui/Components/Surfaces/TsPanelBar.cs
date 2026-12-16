using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.LookKit;

namespace TileStories.Services
{
    // The Panel bar: the surface of a page's top or bottom bar (gradient, opaque, glass, page, over a picture) holding its row.
    // The App tab's Panel bar (1.2.4, MD-482): its surface -- Gradient (the page's colour fading to clear: top 90 -> 0 %, bottom 0 -> 90 %,
    // LookKit's FadePainter), Opaque (the page's own colour), Glass (the chrome band), Page and Over a picture (TopBarRule) or Auto
    // (Over a picture while a picture reaches under it) -- under the row a client hands it: at the top the Top bar (TsTopBar, the one
    // head, U-CL D-3) or any head row (a search field), at the foot a base bar. A Top bar in its Compact or Large form takes the bar's
    // own inset (titled).
    [UxmlElement]
    public partial class TsPanelBar : VisualElement
    {
        public const string Block = "ts-panelbar";
        public const string Gradient = "gradient", Opaque = "opaque", Glass = "glass", OverMedia = "over-media", Page = "page", Auto = "auto";
        public const string Top = "top", Bottom = "bottom";
        // A head button in the bar's slot: the icon button's head context (its face is Buttons.uss', D-7)
        public const string SlotClass = TsIconButton.Block + "--in-" + TsIconButton.InHead;
        public static readonly string[] Surfaces = { Gradient, Opaque, Glass, OverMedia, Page, Auto };
        private static readonly string[] Shows = { Gradient, Opaque, Glass, OverMedia, Page };
        public static readonly string[] Sides = { Top, Bottom };
        private static readonly CustomStyleProperty<Color> FadeColour = new("--ts-panelbar-fade");
        private static readonly CustomStyleProperty<float> FadeFrom = new("--ts-panelbar-fade-from");

        private readonly VisualElement _fade = new() { name = "fade", pickingMode = PickingMode.Ignore };
        private readonly FadePainter _painter = new(new FadeOptions(null));
        private string _surface = Gradient;
        private string _side = Top;
        private Color _fadeColour;
        private float _fadeFrom = 1f;
        private Color _sheet, _dark;
        private float _alpha = 1f, _ramp, _under, _veil;
        private float _pictureReach = float.NaN, _statusBar;

        public TsPanelBar() : this(null, Gradient, Top) { }

        public TsPanelBar(VisualElement row, string surface, string side) : this(surface, side)
        {
            AddToClassList(Block + "--row");
            if (row == null) return;
            Add(row);
            EnableInClassList(Block + "--titled", row is TsTopBar bar && bar.Form != TsTopBar.Row);
        }

        private TsPanelBar(string surface, string side)
        {
            AddToClassList(Block);
            Add(TsParts.Frame());
            _fade.AddToClassList(Block + "__fade");
            _fade.AddManipulator(_painter);
            Add(_fade);
            Surface = surface;
            Side = side;
            RegisterCallback<CustomStyleResolvedEvent>(e =>
            {
                _fadeColour = e.customStyle.TryGetValue(FadeColour, out var c) ? c : default;
                _fadeFrom = e.customStyle.TryGetValue(FadeFrom, out float a) ? Mathf.Clamp01(a) : 1f;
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
            if (!theme.TryColour("--ts-topbar-over-media", out _dark)) _dark = default;
            if (!theme.TryNumber("--ts-topbar-alpha", out _alpha)) _alpha = 1f;
            if (!theme.TryPixels("--ts-topbar-fade", out _ramp)) _ramp = 0f;
            if (!theme.TryPixels("--ts-topbar-under", out _under)) _under = 0f;
            if (!theme.TryNumber("--ts-topbar-veil", out _veil)) _veil = 0f;
        }

        public string Shown => _surface != Auto ? _surface : TopBarRule.OverPicture(_pictureReach, layout.height) ? OverMedia : Page;

        public float PictureReach { get => _pictureReach; set { _pictureReach = value; Show(); } }

        public float StatusBar { get => _statusBar; set { _statusBar = Mathf.Max(0f, value); Paint(); } }

        // The gradient: the page's colour at the bar's outer edge (top bar: its top; bottom bar: its foot), clear at its inner edge
        private void Paint()
        {
            string shown = Shown;
            if (_side == Top && (shown == Page || shown == OverMedia))
            {
                float solid = TopBarRule.SolidTo(Mathf.Max(1f, layout.height), _under);
                float reach = shown == Page ? solid + _ramp : _statusBar;
                if (Mathf.Abs(_fade.resolvedStyle.height - reach) > 0.01f) _fade.style.height = reach;
                _painter.Options = new FadeOptions(shown == Page ? TopBarRule.Page(_sheet, _alpha, solid, _ramp) : TopBarRule.Veil(_dark, _veil, _statusBar));
                return;
            }
            _fade.style.height = StyleKeyword.Null;
            var from = _fadeColour;
            from.a *= _fadeFrom;
            float h = Mathf.Max(1f, layout.height);
            if (_side == Top) _painter.Options = new FadeOptions(TopBarRule.Gradient(from, h));
            else
            {
                var clear = from;
                clear.a = 0f;
                _painter.Options = new FadeOptions(new System.Collections.Generic.List<FadeStop> { new(0f, clear), new(h, from) });
            }
        }

        [UxmlAttribute] public string Surface { get => _surface; set { _surface = Array.IndexOf(Surfaces, value) >= 0 ? value : Gradient; Show(); } }
        [UxmlAttribute] public string Side { get => _side; set { _side = Array.IndexOf(Sides, value) >= 0 ? value : Top; TsParts.Modifier(this, Block, Sides, _side); Paint(); } }

        // Over a picture: the row's buttons take their dark discs
        private void Show()
        {
            string shown = Shown;
            if (!ClassListContains(Block + "--" + shown))
            {
                TsParts.Modifier(this, Block, Shows, shown);
                Paint();
            }
            foreach (var row in Children().OfType<TsTopBar>()) row.OverMedia = shown == OverMedia;
        }
    }
}
