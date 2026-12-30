// The Panel: a container wearing the one glass (its default kind, U-KIT-ONE-LOOK 29 Dec: every panel = the item text panel's glass); lit, headed or tilted.
using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsPanel : VisualElement
    {
        public const string Block = "ts-panel";
        public static readonly string[] Kinds = TsSurface.Kinds;
        public static readonly string[] Sizes = { "s", "m", "l" };

        private string _kind = "glass", _size = "m";

        public TsPanel() : this("glass") { }

        public TsPanel(string kind)
        {
            AddToClassList(Block);
            TsParts.AddFrameAndRing(this);
            TsParts.Volume(this);
            Kind = kind;
        }

        [UxmlAttribute] public string Kind { get => _kind; set { _kind = Array.IndexOf(Kinds, value) >= 0 ? value : "glass"; TsParts.Modifier(this, Block, Kinds, _kind); Wear(); } }

        [UxmlAttribute] public string Size { get => _size; set { _size = Array.IndexOf(Sizes, value) >= 0 ? value : "m"; TsParts.Option(this, Block, "size", Sizes, _size); Wear(); } }

        // Its role: a panel floating over the page's content (the guide panel over the card, the camera page's card): it carries the kit's
        // chrome role (TsSurface.ChromeClass, his pick c: the glass one step stronger over content; over the world the glass stays as it is).
        [UxmlAttribute] public bool Floating { get => ClassListContains(TsSurface.ChromeClass); set => EnableInClassList(TsSurface.ChromeClass, value); }

        // Where it floats: over the camera or the world (not over content), its glass stays the plain one glass, no chrome step (decision c).
        [UxmlAttribute] public bool OverWorld { get => ClassListContains(TsSurface.OverWorldClass); set => EnableInClassList(TsSurface.OverWorldClass, value); }

        [UxmlAttribute] public bool Tilted { get => ClassListContains(Block + "--tilted"); set => EnableInClassList(Block + "--tilted", value); }

        // Its roles (THE look rule; a page names the role, the kit owns the face):
        // Tone = a reading panel's tone (a callout; none = the one glass): neutral = the well, inverse = the ink plate, accent or a family = the solid face.
        public string Tone { get => _tone; set { _tone = value ?? ""; Kind = KindOfTone(_tone); } }
        private string _tone = "";
        public static string KindOfTone(string tone) => string.IsNullOrEmpty(tone) ? "glass" : tone == TsTones.Neutral ? "well" : tone == TsTones.Inverse ? "ink" : "solid";

        // Postcard = the fact at once on the theme's paper card: the frame material (paper edge + tape, TsMaterial) and the tilt
        // (decided U-CL-CARD-3); off = the plain panel again.
        public bool Postcard
        {
            get => TsMaterial.Worn(this) == "frame";
            set
            {
                if (value == Postcard) return;
                TsMaterial.Wear(this, value ? "frame" : "");
                Tilted = value;
                Wear();
            }
        }

        private string _pick;
        private bool _hooked;

        public string Pick
        {
            get => _pick;
            set
            {
                _pick = string.IsNullOrEmpty(value) ? null : value;
                if (_pick != null && !_hooked) { _hooked = true; ButtonStates.Hook(this, Wear); }
                Wear();
            }
        }

        private void Wear()
        {
            if (_pick != null) TsSurface.Wear(this, ComponentPicks.Of(this, _pick), _size == "m" ? "m" : "l");
            else TsSurface.Wear(this, _kind, _size == "m" ? "m" : "l");
        }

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

        public void SetMood(GuideMood mood, float level = 0f, float? showAt = null)
        {
            if (LiveLayer == null) return;
            LiveLayer.Mood = mood;
            LiveLayer.Level = level;
            LiveLayer.ShowAt = showAt;
        }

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
