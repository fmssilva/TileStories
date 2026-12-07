using System;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.LookKit;

namespace TileStories.Services
{
    // The Top bar: a button at each end, the title in it or under it.
    // The Top bar (the Lab's components/surfaces.js "topBar"): back or close at its start, close or settings at its end (S 36 in the
    // 48 pt target), the page's title large under the bar in the display face (Title: Large) or compact and centred in it. Its surface:
    // a fade into the page (the --ts-top-fade colour down to clear: LookKit's FadePainter), the glass band, or nothing over a picture
    // (only its buttons, the hero's dark discs).
    [UxmlElement]
    public partial class TsTopBar : VisualElement
    {
        public const string Block = "ts-topbar";
        public static readonly string[] Surfaces = { "fade", "glass", "over-media" };
        private static readonly CustomStyleProperty<Color> FadeColour = new("--ts-topbar-fade");

        private readonly VisualElement _bar = new() { name = "bar" };
        private readonly Label _mid = new() { name = "mid", pickingMode = PickingMode.Ignore };
        private readonly TsText _large = new("", "display") { name = "large", pickingMode = PickingMode.Ignore };
        private readonly VisualElement _fade = new() { name = "fade", pickingMode = PickingMode.Ignore };
        private readonly FadePainter _painter = new(new FadeOptions(null));
        private string _surface = "fade";
        private bool _compact;

        public TsTopBar() : this("") { }

        // `lead` back / close / none; `trail` close / settings / none
        public TsTopBar(string title, string lead = "back", string trail = "close", bool compact = false, string surface = "fade")
        {
            AddToClassList(Block);
            Add(TsParts.Frame());
            _fade.AddToClassList(Block + "__fade");
            _fade.AddManipulator(_painter);
            Add(_fade);
            _bar.AddToClassList(Block + "__bar");
            _bar.Add(End(lead, "lead"));
            _mid.AddToClassList(Block + "__mid");
            _bar.Add(_mid);
            _bar.Add(End(trail, "trail"));
            Add(_bar);
            _large.AddToClassList(Block + "__title");
            Add(_large);
            Surface = surface;
            Compact = compact;
            Title = title;
            RegisterCallback<CustomStyleResolvedEvent>(e =>
            {
                _fadeColour = e.customStyle.TryGetValue(FadeColour, out var c) ? c : default;
                Paint();
            });
            RegisterCallback<GeometryChangedEvent>(_ => Paint());
        }

        private Color _fadeColour;

        // The fade: the page's top colour at the top, clear at the bar's foot (its height, drawn again on every resize)
        private void Paint() => _painter.Options = FadeOptions.Ramp(_fadeColour, 0f, Mathf.Max(1f, layout.height));

        private string _title = "";
        [UxmlAttribute] public string Title { get => _title; set { _title = value ?? ""; Show(); } }

        // The title in the bar, centred, whatever the look's option (a band naming the open point)
        [UxmlAttribute] public bool Compact { get => _compact; set { _compact = value; EnableInClassList(Block + "--compact", value); Show(); } }
        [UxmlAttribute] public string Surface { get => _surface; set { _surface = Array.IndexOf(Surfaces, value) >= 0 ? value : "fade"; TsParts.Modifier(this, Block, Surfaces, _surface); Show(); } }

        private VisualElement End(string kind, string slot)
        {
            if (kind == "none" || string.IsNullOrEmpty(kind))
            {
                var gap = new VisualElement { name = slot, pickingMode = PickingMode.Ignore };
                gap.AddToClassList(Block + "__gap");
                return gap;
            }
            return new TsIconButton(kind == "settings" ? "sliders" : kind, "glass", "s") { name = slot };
        }

        // Large: the title under the bar; compact: in it; over a picture: neither
        private void Show()
        {
            bool over = _surface == "over-media";
            _mid.text = !over && _compact ? _title : "";
            _large.Words = _title;
            _large.EnableInClassList(Block + "__title--none", over || _compact);
            foreach (var b in _bar.Query<TsIconButton>().ToList()) b.OverMedia = over;
        }
    }
}
