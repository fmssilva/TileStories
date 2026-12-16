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
    public partial class TsIconButton : Button
    {
        public const string Block = "ts-ibtn";
        public static readonly string[] Kinds = { "glass", "solid", "main", "plain" };
        public static readonly string[] Sizes = { "s", "m", "l" };
        public static readonly string[] Contexts = { "chrome", "field" };

        private readonly VisualElement _disc = new() { name = "disc", pickingMode = PickingMode.Ignore };
        private TsIcon _icon = new();
        private readonly TsStatusDot _dot = new() { name = "dot", Corner = true };
        private TsText _label;
        private string _labelRole = "small", _labelWeight = "bold";
        private string _kind = "glass", _size = "m";

        public TsIconButton() : this("") { }

        public TsIconButton(string icon, string kind = "glass", string size = "m", Action clicked = null) : base(clicked)
        {
            // - Unity's own button look (its hover, press and disabled grounds) would outrank the kit's one-class rules
            RemoveFromClassList(ussClassName);
            AddToClassList(Block);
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
            // - the kit's press: the style's press role on the finger's touch (seen), the Tap cue through its sound and haptic roles on
            //   the click (heard, felt)
            RegisterCallback<PointerDownEvent>(_ => { if (enabledInHierarchy) UiEffects.Play(_disc, EffectRoles.Press); }, TrickleDown.TrickleDown);
            clicked += () => UiEffects.Feedback(this, UiCueRule.Tap);
            // - a role's strong face is computed from the look it sits under
            ButtonStates.Hook(this, ShowState);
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
        [UxmlAttribute] public string Context { get => ClassListContains(Block + "--in-field") ? "field" : "chrome"; set => EnableInClassList(Block + "--in-field", value == "field"); }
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

        // The action's role colour (story, guide, save, media, play; TsButton.Roles), "" for none: the Normal face's tint when the look's
        // hues are on, the strong Selected tone
        [UxmlAttribute]
        public string Role
        {
            get => _role;
            set
            {
                _role = Array.IndexOf(TsButton.Roles, value) >= 0 ? value : "";
                foreach (string r in TsButton.Roles) RemoveFromClassList(Block + "--role-" + r);
                if (_role != "") AddToClassList(Block + "--role-" + _role);
                ShowState();
            }
        }

        // The App tab's states (AT-25): CTA = lit gold, a touch bigger; Strong = Selected, painted strong (its role's tone, else the accent).
        // Open (a panel it opened is up: the AR pop, a Sub-row) is the Selected state.
        public bool Cta { get => _cta; set { _cta = value; ShowState(); } }
        public bool Strong { get => _strong; set { _strong = value; ShowState(); } }
        public bool Open { get => _strong; set => Strong = value; }
        public ButtonStateRule.State State => ButtonStateRule.Of(_cta, _strong);
        private bool _cta, _strong;
        private string _role = "";

        [UxmlAttribute] public string Form { get => _form; set { _form = value == ButtonStateRule.FormChecked ? value : ButtonStateRule.FormStrong; ShowState(); } }
        public bool Checked => _form == ButtonStateRule.FormChecked && _strong;
        private string _form = ButtonStateRule.FormStrong, _status = "";

        // A field's tool that is on (the search box's Filters): the field's own look (Fields.uss), not the App tab's Selected
        public bool Selected { get => ClassListContains(Block + "--selected"); set => EnableInClassList(Block + "--selected", value); }
        // The lit gold's shape round the face: a disc, or the balloon's pear when the face wears it (a Full balloon, OT-112/116)
        public string HaloShape { get => _haloShape; set { _haloShape = value; ShowState(); } }
        private string _haloShape = TsHalo.Disc;
        private void ShowState()
        {
            bool check = Checked;
            ButtonStates.Show(this, Block, _disc, check ? ButtonStateRule.Of(_cta, false) : State, _role, _haloShape, _icon);
            EnableInClassList(Block + "--checked", check);
            _dot.Status = check ? "chosen" : _status;
            ShowLabel();
        }

        public bool ShowPressed { get => ClassListContains(TsParts.PressedClass); set => EnableInClassList(TsParts.PressedClass, value); }
        public bool ShowFocus { get => ClassListContains(TsParts.FocusClass); set => EnableInClassList(TsParts.FocusClass, value); }
    }
}
