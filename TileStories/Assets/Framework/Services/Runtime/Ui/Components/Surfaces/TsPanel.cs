using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Panel: the container that wears a surface kind (TsSurface); lit (CTA), with its head.
    // Stage = the see-through plate over the wall (AT-123).
    // The Panel (the Lab's components/surfaces.js "panel"): a block of content on one of the App tab's surface kinds (TsSurface: glass,
    // solid, ink, raised, stage, card), nested flat inside another; Size s | m | l = its padding and its face's radius (the guide's
    // panels: l, the strip: s). Premium: rounded on its radius; Playful: its hand-drawn frame (Surfaces.uss). Content goes into the panel. The App tab's states (DC-55): CTA = lit by the gold light
    // round its box (TsHalo, the owner declares it: OverlayDef.Cta). Its head (DC-56, DC-69): the Top bar in a panel (TsTopBar.InPanel:
    // the lead, the heading, ✕ or ⌄ at the end), 48 pt high at 0 from the top and --ts-space-2 from the sides, the same in every panel;
    // the content starts under it.
    [UxmlElement]
    public partial class TsPanel : VisualElement
    {
        public const string Block = "ts-panel";
        public static readonly string[] Kinds = TsSurface.Kinds;
        public static readonly string[] Sizes = { "s", "m", "l" };

        private string _kind = "solid", _size = "m";

        public TsPanel() : this("solid") { }

        public TsPanel(string kind)
        {
            AddToClassList(Block);
            TsParts.AddFrameAndRing(this);
            TsParts.Volume(this);
            Kind = kind;
        }

        [UxmlAttribute] public string Kind { get => _kind; set { _kind = Array.IndexOf(Kinds, value) >= 0 ? value : "solid"; TsParts.Modifier(this, Block, Kinds, _kind); Wear(); } }

        // Its padding and its face's radius: m (the default), l (padding 3, radius xl) or s (padding 2 x 3, radius xl)
        [UxmlAttribute] public string Size { get => _size; set { _size = Array.IndexOf(Sizes, value) >= 0 ? value : "m"; TsParts.Option(this, Block, "size", Sizes, _size); Wear(); } }

        private void Wear() => TsSurface.Wear(this, _kind, _size == "m" ? "m" : "l");

        // A panel inside another: flat (no shadow, no frame of its own)
        [UxmlAttribute] public bool Nested { get => ClassListContains(Block + "--nested"); set => EnableInClassList(Block + "--nested", value); }

        // Lit: the CTA gold light round the panel's box (its own corners)
        [UxmlAttribute]
        public bool Cta
        {
            get => _halo != null;
            set
            {
                EnableInClassList(Block + "--cta", value);
                if (value && _halo == null)
                {
                    Insert(0, _halo = new TsHalo { Shape = TsHalo.Box });
                    RegisterCallback<GeometryChangedEvent>(FitHalo);
                }
                if (!value && _halo != null)
                {
                    UnregisterCallback<GeometryChangedEvent>(FitHalo);
                    _halo.RemoveFromHierarchy();
                    _halo = null;
                }
            }
        }
        private TsHalo _halo;
        public TsHalo Halo => _halo;

        // Live (DC-150): over the CTA, the guide's panels wear the App tab's living light (TsLight.Live: a gold comet on the rim, slow
        // lights behind the words, the glow with the voice); its owner declares it and hands the guide's mood, the voice level and the
        // shown thing's side. Off removes the layers.
        public bool Live
        {
            get => LiveLayer != null;
            set
            {
                if (value == Live) return;
                EnableInClassList(Block + "--live", value);
                if (value) LiveLayer = (_light ??= TsLight.Of(this)).Live(this);
                else { LiveLayer.Remove(); LiveLayer = null; }
            }
        }
        private TsLight _light;
        public TsLight.LiveLayer LiveLayer { get; private set; }
        public TsLight Light => _light;

        // What the guide does now, its voice 0..1 and the shown thing's side (share of the turn), read by the Live layer each tick
        public void SetMood(GuideMood mood, float level = 0f, float? showAt = null)
        {
            if (LiveLayer == null) return;
            LiveLayer.Mood = mood;
            LiveLayer.Level = level;
            LiveLayer.ShowAt = showAt;
        }

        // The panel's head (made on first use): the Top bar in a panel; its lead at the left, ✕ or ⌄ at the right (SetClose, SetMinimise)
        public TsTopBar Head
        {
            get
            {
                if (_head != null) return _head;
                _head = new TsTopBar(null, null, null) { name = "panel-head", Form = TsTopBar.InPanel };
                _head.AddToClassList(Block + "__head");
                Add(_head);
                AddToClassList(Block + "--head");
                return _head;
            }
        }
        private TsTopBar _head;
        public bool HasHead => _head != null;

        private void FitHalo(GeometryChangedEvent e)
        {
            if (_halo != null) _halo.Radius = resolvedStyle.borderTopLeftRadius;
        }
    }
}
