using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Panel: a glass, solid or ink surface holding a block of content; lit (CTA) and with a top row of buttons; stage = the see-through plate over the wall (AT-123).
    // The Panel (the Lab's components/surfaces.js "panel"): a surface that holds a block of content -- glass (the dense tint: no blur in
    // UI Toolkit), solid or ink (the inverse plate) -- nested flat or raised. Premium: rounded on its radius; Playful: its hand-drawn
    // frame (panel-up, Surfaces.uss). Content goes into the panel itself. The App tab's states (DC-55): CTA = lit by the gold light
    // round its box (TsHalo, the owner declares it: OverlayDef.Cta). Its top row (DC-56, DC-69): 48 pt targets at 0 from the top and
    // --ts-space-2 from the sides, the same in every panel; the content starts under it.
    [UxmlElement]
    public partial class TsPanel : VisualElement
    {
        public const string Block = "ts-panel";
        public static readonly string[] Kinds = { "glass", "solid", "ink", "raised", "stage" };

        private string _kind = "solid";

        public TsPanel() : this("solid") { }

        public TsPanel(string kind)
        {
            AddToClassList(Block);
            TsParts.AddFrameAndRing(this);
            TsParts.Volume(this);
            Kind = kind;
        }

        [UxmlAttribute] public string Kind { get => _kind; set { _kind = Array.IndexOf(Kinds, value) >= 0 ? value : "solid"; TsParts.Modifier(this, Block, Kinds, _kind); } }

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
                if (value) LiveLayer = (_light ??= new TsLight(this)).Live(this);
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

        // The row of buttons at the panel's top (made on first use): its children are 48 pt targets, the first at the left, the last at the right
        public VisualElement TopRow
        {
            get
            {
                if (_topRow != null) return _topRow;
                _topRow = new VisualElement { name = "top-row" };
                _topRow.AddToClassList(Block + "__top-row");
                Add(_topRow);
                AddToClassList(Block + "--top-row");
                return _topRow;
            }
        }
        private VisualElement _topRow;
        public bool HasTopRow => _topRow != null;

        private void FitHalo(GeometryChangedEvent e)
        {
            if (_halo != null) _halo.Radius = resolvedStyle.borderTopLeftRadius;
        }
    }
}
