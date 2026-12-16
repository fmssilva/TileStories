using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Icon button: a glass, solid or main disc in a 48 pt target; the on-the-wall glyph lights it (CTA) by default (AT-124).
    // The Icon button (the Lab's components/buttons.js "iconButton"): a disc in a 48 pt target, glass or solid, S 36 / M 44 / L 52, the
    // main action's accent disc, plain (the glyph with no disc ground), over a picture; an optional label under it; an animated glyph
    // (TsAnimatedIcon) in place of the still one. Buttons.uss draws it on the theme's tokens.
    [UxmlElement]
    public partial class TsIconButton : TsPressable
    {
        public const string Block = "ts-ibtn";
        public static readonly string[] Kinds = { "glass", "solid", "main", "plain" };
        public static readonly string[] Sizes = { "s", "m", "l" };
        // Where it stands: chrome (anywhere), in a field (the field's tool), in a head (a bar's slot: the Top bar's and the card's ‹ ✕ ⌄)
        public static readonly string[] Contexts = { "chrome", "field", "head" };
        public const string InHead = "head";
        // Its face when a kit part wears it (U-CL K6; "" = its kind's): tab = a Sub-row kind (the compact tab, icon over word), seal = a
        // kind on the scroll (the round seal disc), round = a kind in a panel's head (the chrome disc, the chosen ringed), balloon = the
        // disc wearing the Full balloon's pear (FullBalloonView). Buttons.uss paints each.
        public static readonly string[] Faces = { "tab", "seal", "round", "balloon" };

        private readonly VisualElement _disc = new() { name = "disc", pickingMode = PickingMode.Ignore };
        private TsIcon _icon = new();
        private readonly TsStatusDot _dot = new() { name = "dot", Corner = true };
        private TsText _label;
        private string _labelRole = "small", _labelWeight = "bold";
        private string _kind = "glass", _size = "m";

        public TsIconButton() : this("") { }

        public TsIconButton(string icon, string kind = "glass", string size = "m", Action clicked = null) : base(Block, clicked)
        {
            _disc.AddToClassList(Block + "__disc");
            _disc.Add(TsParts.Frame());
            _disc.Add(new TsRing());
            _disc.Add(_icon);
            _disc.Add(_dot);
            TsParts.Volume(_disc);
            Add(_disc);
            Icon = icon;
            Kind = kind;
            Size = size;
            Presses(_disc);
            HookState();
            _hit.AddToClassList(Block + "__hit");
            hierarchy.Add(_hit);
            RegisterCallback<GeometryChangedEvent>(_ => FitHit());
        }

        // The least finger target in this element's own px (44 pt by default, AT-54; 0 = its layout): a client drawn smaller than it is laid out (a world-space
        // float scaled under 1, On tap) asks for 44 pt / its scale; a clear hit strip round the drawing, unchanged (as TsChip's; a parent
        // that clips its children clips the strip)
        public float HitFloor { get => _hitFloor; set { _hitFloor = Mathf.Max(0f, value); FitHit(); } }
        public Vector2 Slop => _slop;
        private readonly VisualElement _hit = new() { name = "hit" };
        private float _hitFloor = TsChip.TouchFloor;
        private Vector2 _slop;

        private void FitHit()
        {
            float w = layout.width, h = layout.height;
            _slop = float.IsNaN(w) || float.IsNaN(h) ? Vector2.zero : new Vector2(Mathf.Max(0f, (_hitFloor - w) / 2f), Mathf.Max(0f, (_hitFloor - h) / 2f));
            _hit.style.left = -_slop.x;
            _hit.style.right = -_slop.x;
            _hit.style.top = -_slop.y;
            _hit.style.bottom = -_slop.y;
        }

        public override bool ContainsPoint(Vector2 localPoint) =>
            localPoint.x >= -_slop.x && localPoint.x <= layout.width + _slop.x && localPoint.y >= -_slop.y && localPoint.y <= layout.height + _slop.y;

        [UxmlAttribute] public string Icon { get => _icon.Key; set { bool lit = ButtonStateRule.LitByDefault(_icon.Key); _icon.Key = value; _icon.Filled = _kind == "main" && (value == "play" || value == "pause"); if (ButtonStateRule.LitByDefault(value) != lit) Cta = !lit; } }
        [UxmlAttribute] public string Kind { get => _kind; set { _kind = Array.IndexOf(Kinds, value) >= 0 ? value : "glass"; TsParts.Modifier(this, Block, Kinds, _kind); } }
        [UxmlAttribute] public string Size { get => _size; set { _size = Array.IndexOf(Sizes, value) >= 0 ? value : "m"; TsParts.Modifier(this, Block, Sizes, _size); } }
        [UxmlAttribute] public string Context
        {
            get => ClassListContains(Block + "--in-field") ? "field" : ClassListContains(Block + "--in-" + InHead) ? InHead : "chrome";
            set { EnableInClassList(Block + "--in-field", value == "field"); EnableInClassList(Block + "--in-" + InHead, value == InHead); }
        }
        public string Face { get => _face; set { _face = Array.IndexOf(Faces, value) >= 0 ? value : ""; TsParts.Option(this, Block, "face", Faces, _face); } }
        private string _face = "";
        [UxmlAttribute] public bool OverMedia { get => ClassListContains(Block + "--over-media"); set => EnableInClassList(Block + "--over-media", value); }

        // The words under the disc ("" for none)
        [UxmlAttribute]
        public string Label
        {
            get => _label?.Words ?? "";
            set
            {
                if (string.IsNullOrEmpty(value)) { _label?.RemoveFromHierarchy(); _label = null; return; }
                if (_label == null) { _label = new TsText("", _labelRole) { UnityBox = true, pickingMode = PickingMode.Ignore }; _label.AddToClassList(Block + "__label"); Add(_label); ShowLabel(); }
                _label.Words = value;
            }
        }

        // The words' role and their weight at rest (small, bold); a checked button's words are bold
        public string LabelRole { get => _labelRole; set { _labelRole = value; ShowLabel(); } }
        public string LabelWeight { get => _labelWeight; set { _labelWeight = value; ShowLabel(); } }

        private void ShowLabel()
        {
            if (_label == null) return;
            _label.Role = _labelRole;
            _label.Weight = Checked ? "bold" : _labelWeight;
        }

        // The glyph on the disc (a client that fills it: the recorder's pause and play)
        public TsIcon Glyph => _icon;
        public TsAnimatedIcon Animated => _icon as TsAnimatedIcon;

        public void Animate(string glyph)
        {
            var moving = new TsAnimatedIcon(glyph);
            _disc.Insert(_disc.IndexOf(_icon), moving);
            _icon.RemoveFromHierarchy();
            _icon = moving;
            ShowState();
        }
        public string Status { get => _dot.Status; set { _status = value ?? ""; ShowState(); } }
        public TsStatusDot Dot => _dot;

        // Open (a panel it opened is up: the AR pop, a Sub-row) is the Strong state
        public bool Open { get => Strong; set => Strong = value; }
        private string _status = "";

        // A field's tool that is on (the search box's Filters): the field's own look (Fields.uss), not the App tab's Selected
        public bool Selected { get => ClassListContains(Block + "--selected"); set => EnableInClassList(Block + "--selected", value); }
        // The lit gold's shape round the face: a disc, or the balloon's pear when the face wears it (a Full balloon, OT-112/116)
        public string HaloShape { get => _haloShape; set { _haloShape = value; ShowState(); } }
        private string _haloShape = TsHalo.Disc;
        protected override void ShowState()
        {
            bool check = Checked;
            ButtonStates.Show(this, Block, _disc, Shown, Role, _haloShape, _icon);
            EnableInClassList(Block + "--checked", check);
            _dot.Status = check ? "chosen" : _status;
            ShowLabel();
        }
    }
}
