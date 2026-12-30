// The Icon button: the kit's disc in a 48 pt target.
// Its face wears the pick of its state (disabled, light, normal, coloured, chosen, CTA, CTA + chosen) or of the line a chevron opens from (269/277); glass and solid are the normal disc, main the chosen one, plain no face; the special faces (seal, round, balloon) stay theirs.
// Checked swaps a pair (IconPair): Action to the NEXT action (play → pause), State to the CURRENT state (Sound → mute = muted), Toggle goes bold; Animate keeps Function = glyph, so Icon and pairs still work.
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsIconButton : TsPressable
    {
        public const string Block = "ts-ibtn";
        public const string NoIconLabelsClass = Block + "-host--no-icon-labels", NamedLabelsClass = Block + "-host--named-labels";
        public static readonly string[] Kinds = { "glass", "solid", "main", "plain" };
        public static readonly string[] Sizes = { "s", "m", "l" };
        public static readonly string[] Contexts = { "chrome", "field", "head" };
        public const string InHead = "head";
        public static readonly string[] Faces = { "balloon" };

        private readonly VisualElement _disc = new() { name = "disc", pickingMode = PickingMode.Ignore };
        private TsIcon _icon = new();
        private readonly TsStatusDot _dot = new() { name = "dot", Corner = true };
        private TsText _label;
        private string _labelRole = "small";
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
            RegisterCallback<GeometryChangedEvent>(_ => { FitHit(); FitLabel(); });
            RegisterCallback<AttachToPanelEvent>(_ => { Unhook(); ThemeController.IconLabelsChanged += ShowWords; AppWords.Changed += ShowWords; ShowWords(); TakeHostContext(); });
            RegisterCallback<DetachFromPanelEvent>(_ => Unhook());
        }

        private void Unhook()
        {
            ThemeController.IconLabelsChanged -= ShowWords;
            AppWords.Changed -= ShowWords;
        }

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

        [UxmlAttribute] public string Icon { get => _icon.Function; set { bool lit = ButtonStateRule.LitByDefault(_icon.Function); _icon.Function = value; _icon.Filled = _kind == "main" && TsIcons.IsPlayback(value); if (ButtonStateRule.LitByDefault(value) != lit) Cta = !lit; ShowState(); ShowWords(); } }
        [UxmlAttribute] public string Kind { get => _kind; set { _kind = Array.IndexOf(Kinds, value) >= 0 ? value : "glass"; TsParts.Modifier(this, Block, Kinds, _kind); _icon.Filled = _kind == "main" && TsIcons.IsPlayback(_icon.Function); ShowState(); } }
        [UxmlAttribute] public string Size { get => _size; set { _size = Array.IndexOf(Sizes, value) >= 0 ? value : "m"; TsParts.Modifier(this, Block, Sizes, _size); } }
        // Its roles (THE look rule: a client names the role, the kit owns its size): Minor = a control of a part's frame (close, minimise, a
        // head's or a field's tool, a row's key: the chrome disc); Lead = the lead act of a player or panel (play, again, record: the large disc).
        public bool Minor { get => _size == "s"; set { if (value) Size = "s"; else if (Minor) Size = "m"; } }
        public bool Lead { get => _size == "l"; set { if (value) Size = "l"; else if (Lead) Size = "m"; } }
        // Its rank among the acts (THE look rule, U-KIT-LAYERS W3, as TsButton.Act): main = the chosen disc, secondary = the glass disc
        // (the default), quiet = no face. Clients pass the rank, never a kind; the kit default maps each rank to its kind here.
        public const string MainAct = "main", SecondaryAct = "secondary", QuietAct = "quiet";
        public static readonly string[] Acts = { MainAct, SecondaryAct, QuietAct };
        public static string KindOf(string act) => act == MainAct ? "main" : act == QuietAct ? "plain" : "glass";
        [UxmlAttribute] public string Act { get => _kind == "main" ? MainAct : _kind == "plain" ? QuietAct : SecondaryAct; set => Kind = KindOf(value); }
        [UxmlAttribute] public string Context
        {
            get => ClassListContains(Block + "--in-field") ? "field" : ClassListContains(Block + "--in-" + InHead) ? InHead : "chrome";
            set { EnableInClassList(Block + "--in-field", value == "field"); EnableInClassList(Block + "--in-" + InHead, value == InHead); if (_headPick != null) ShowState(); }
        }
        // A tool inside a text field takes the field's context from its host (the field sets no look on its tools).
        private void TakeHostContext()
        {
            if (Context == "chrome" && GetFirstAncestorOfType<TsField>() != null) Context = "field";
        }
        public string HeadPick { get => _headPick; set { _headPick = value; ShowState(); } }
        private string _headPick;
        public string Face { get => _face; set { _face = Array.IndexOf(Faces, value) >= 0 ? value : ""; TsParts.Option(this, Block, "face", Faces, _face); ShowState(); } }
        private string _face = "";
        [UxmlAttribute] public bool OverMedia { get => ClassListContains(Block + "--over-media"); set => EnableInClassList(Block + "--over-media", value); }

        [UxmlAttribute]
        public string Label
        {
            get => _words;
            set
            {
                _words = value ?? "";
                tooltip = _words;
                ShowWords();
            }
        }
        private string _words = "";

        [UxmlAttribute]
        public bool Named { get => _named; set { _named = value; ShowWords(); } }
        private bool _named;

        public string LabelShown => _label?.Words ?? "";

        private void ShowWords()
        {
            string words = (_named || InHost(NamedLabelsClass)) && _words.Length > 0 ? _words : InHost(NoIconLabelsClass) || ChevronMark(_icon.Function) ? "" : ThemeController.IconLabel(_icon.Function);
            if (words.Length == 0) { _label?.RemoveFromHierarchy(); _label = null; return; }
            if (_label == null) { _label = new TsText("", _labelRole) { UnityBox = true, pickingMode = PickingMode.Ignore }; _label.AddToClassList(Block + "__label"); Add(_label); ShowLabel(); }
            _label.Words = words;
            FitLabel();
        }

        public bool LabelFits => _label != null && _label.style.visibility != Visibility.Hidden;

        private void FitLabel()
        {
            if (_label == null || _named || InHost(NamedLabelsClass) || parent == null || float.IsNaN(layout.width)) return;
            float centre = layout.center.x, left = 0f, right = parent.layout.width;
            foreach (var other in parent.Children())
            {
                if (other == this || other.resolvedStyle.display == DisplayStyle.None || float.IsNaN(other.layout.width)) continue;
                if (Mathf.Abs(other.layout.center.y - layout.center.y) > layout.height / 2f) continue;
                float mid = (other.layout.center.x + centre) / 2f;
                if (other.layout.center.x < centre) left = Mathf.Max(left, mid); else right = Mathf.Min(right, mid);
            }
            float room = 2f * Mathf.Min(centre - left, right - centre);
            float words = _label.MeasureTextSize(_label.text, 0f, MeasureMode.Undefined, 0f, MeasureMode.Undefined).x;
            bool below = layout.y + _label.layout.yMax <= parent.layout.height + 0.5f;
            _label.style.visibility = words <= room && below ? Visibility.Visible : Visibility.Hidden;
        }

        private static bool ChevronMark(string function) => function is TsIcons.Up or TsIcons.Down or TsIcons.Minimise or TsIcons.Forward;

        private bool InHost(string hostClass)
        {
            for (var e = parent; e != null; e = e.parent) if (e.ClassListContains(hostClass)) return true;
            return false;
        }

        public void Reword() => ShowWords();

        public string LabelRole { get => _labelRole; set { _labelRole = value; ShowLabel(); } }

        private void ShowLabel()
        {
            if (_label == null) return;
            _label.Role = _labelRole;
            _label.Weight = "bold";
        }

        public TsIcon Glyph => _icon;
        public VisualElement DiscFace => _disc;
        public TsAnimatedIcon Animated => _icon as TsAnimatedIcon;

        public void Animate(string glyph)
        {
            var moving = new TsAnimatedIcon(glyph) { Bold = _icon.Bold, Filled = _icon.Filled };
            _disc.Insert(_disc.IndexOf(_icon), moving);
            _icon.RemoveFromHierarchy();
            _icon = moving;
            ShowState();
        }
        public string Status { get => _dot.Status; set { _status = value ?? ""; ShowState(); } }
        public TsStatusDot Dot => _dot;

        private string _status = "";

        public bool Selected { get => ClassListContains(Block + "--selected"); set { EnableInClassList(Block + "--selected", value); ShowState(); } }
        // OnPart (kit only): the disc sits on another kit part's face (a chevron's, a sub-row's kinds) and takes the light step of the ladder;
        // the host part sets it, no page does. Light reads the step shown.
        internal bool OnPart { get => _light; set { _light = value; ShowState(); } }
        public bool Light => _light;
        public string Group { get => _group; set { _group = value ?? ""; ShowState(); } }
        public ButtonStateRule.ChevronLine? Line { get => _line; set { _line = value; ShowState(); } }
        private bool _light;
        private string _group = "";
        private ButtonStateRule.ChevronLine? _line;

        public string GroupShown => _group != "" ? _group : ButtonStates.HuesOn(this) ? ButtonStateRule.GroupOf(Role) : "";
        private bool OwnFace => _face == "" && !Hosted && _kind != "plain";
        private bool Bare => _face == "" && !Hosted && _kind == "plain";
        public bool Fixed { get => ClassListContains(Block + "--fixed"); set => EnableInClassList(Block + "--fixed", value); }
        public bool FaceHeld { get => _faceHeld; set { _faceHeld = value; ShowState(); } }
        private bool _faceHeld;
        public bool Hosted { get => ClassListContains(Block + "--hosted"); set => EnableInClassList(Block + "--hosted", value); }
        public string HaloShape { get => _haloShape; set { _haloShape = value; ShowState(); } }
        private string _haloShape = TsHalo.Disc;
        protected override void ShowState()
        {
            bool check = Checked;
            var shown = _kind == "main" ? ButtonStateRule.Of(Lit, true) : Shown;
            if (FaceHeld) ButtonStates.Mark(this, Block, shown);
            else if (OwnFace)
            {
                ButtonStates.Mark(this, Block, shown);
                ButtonStates.WearDisc(this, _disc, shown, _light, GroupShown, _line, Selected || check, Context == InHead ? _headPick : null);
                if (Role == ButtonStateRule.Saved) TsSurface.Ink(this, TsSurface.SavedInk);
            }
            else if (Bare)
            {
                ButtonStates.Mark(this, Block, shown);
                TsSurface.Bare(_disc);
                TsSurface.Ink(this, GroupShown == "" ? null : GroupShown);
            }
            else ButtonStates.Show(this, Block, _disc, Shown, Role, _haloShape, _icon);
            var pair = TsIcons.Of(_icon.Function)?.Pair ?? IconPair.None;
            bool swaps = pair is IconPair.Action or IconPair.State;
            _icon.On = check && swaps;
            _icon.Bold = ButtonStateRule.Bold(Shown, check && !swaps);
            _icon.Face = IconColourRule.FaceOf(Shown);
            EnableInClassList(Block + "--checked", check);
            _dot.Status = check ? "chosen" : _status;
            ShowLabel();
        }
    }
}
