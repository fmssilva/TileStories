// The Panel bar (1.2.6, MD-482): a page's top or bottom bar surface.
// Under the row a client hands it; holding a TsTopBar it carries (the bar paints its one band), else the one glass: Top in TopBarRule's flat-then-fall
// held to the row's middle, Bottom a fade up from it; every surface option shows the same glass (U-KIT-ONE-LOOK). The glass and the Top band are drawn
// by its volume, seen at the token (SurfaceRule.OneGlass, TsVolume.TopBand); only the Bottom fade is painted by the fade layer.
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

        private readonly VisualElement _fade = new() { name = "fade", pickingMode = PickingMode.Ignore };
        private readonly FadePainter _painter = new(new FadeOptions(null));
        private string _surface = Gradient;
        private string _side = Top;
        private Color _glass;
        private VisualElement _row;
        private float _pictureReach = float.NaN, _foot = float.NaN;

        public TsPanelBar() : this(null, Gradient, Top) { }

        // A client's bar: its row and its side (where it sits); the surface is the kit's default (THE look rule).
        public TsPanelBar(VisualElement row, string side) : this(row, Gradient, side) { }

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
            RegisterCallback<CustomStyleResolvedEvent>(_ =>
            {
                ReadTheme();
                Show();
                Paint();
            });
            RegisterCallback<GeometryChangedEvent>(_ => { Show(); Paint(); });
        }

        private void ReadTheme()
        {
            if (!ThemeController.TryResolverFor(this, out var theme)) return;
            _glass = theme.TryColour(SurfaceRule.GlassTint, out var tint) && theme.TryNumber(SurfaceRule.GlassA, out float a) ? ThemeColour.WithAlpha(tint, a) : default;
        }

        public string Shown => _surface != Auto ? _surface : TopBarRule.OverPicture(_pictureReach, layout.height) ? OverMedia : Page;

        public float PictureReach { get => _pictureReach; set { _pictureReach = value; Show(); } }

        public FadeOptions Fade => _painter.Options;

        public event Action ShownChanged;

        public float Foot { get => _foot; set { if (_foot.Equals(value)) return; _foot = value; Paint(); } }

        private void Paint()
        {
            float h = Mathf.Max(1f, float.IsNaN(_foot) ? layout.height : Mathf.Max(layout.height, _foot));
            if (_side == Top)
            {
                float hold = _row != null && _row.parent == this ? _row.layout.center.y : 0f;
                if (Volume() is { } volume) volume.TopHold = hold;
                _painter.Options = new FadeOptions(TopBarRule.Bar(_glass, _glass.a, hold, h));
                return;
            }
            _painter.Options = new FadeOptions(new System.Collections.Generic.List<FadeStop> { new(0f, ThemeColour.WithAlpha(_glass, 0f)), new(h, _glass) });
        }

        public bool Carries
        {
            get => ClassListContains(Block + "--carries");
            set { EnableInClassList(Block + "--carries", value); _fade.style.display = value ? DisplayStyle.None : StyleKeyword.Null; TsSurface.Off(this, value); }
        }

        [UxmlAttribute] public string Surface { get => _surface; set { _surface = Array.IndexOf(Surfaces, value) >= 0 ? value : Gradient; Show(); } }
        [UxmlAttribute] public string Side { get => _side; set { _side = Array.IndexOf(Sides, value) >= 0 ? value : Top; TsParts.Modifier(this, Block, Sides, _side); Show(); Paint(); } }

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
            if (Volume() is not { } volume) return;
            bool whole = shown is Glass or Opaque or Floating, band = !whole && _side == Top;
            if (!Equals(volume.Surface, whole ? SurfaceRule.OneGlass : (SurfaceLook?)null)) volume.Surface = whole ? SurfaceRule.OneGlass : null;
            if (volume.TopBand != band) volume.TopBand = band;
        }

        private TsVolume Volume() => hierarchy.Children().OfType<TsVolume>().FirstOrDefault();
    }
}
