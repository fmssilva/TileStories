// The Button: main, tonal, glass, outline, text, soft, positive or CTA.
// Hug: as wide as its words at the start of a column, shrinking to the column (then the words wrap).
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsButton : TsPressable
    {
        public const string Block = "ts-btn";
        public static readonly string[] Kinds = { "main", "tonal", "glass", "outline", "outline-bold", "text", "positive", "cta" };
        public static readonly string[] Sizes = { "s", "m" };
        public static readonly string[] Roles = ButtonStateRule.Roles;

        private readonly TsText _words = new("", "label") { UnityBox = true, name = "words", pickingMode = PickingMode.Ignore };
        private TsIcon _icon;
        private string _kind = "main", _size = "m", _iconKey = "";

        public TsButton() : this("", "main") { }

        public TsButton(string words, string kind = "main", string size = "m", Action clicked = null) : base(Block, clicked)
        {
            TsParts.AddFrameAndRing(this);
            TsParts.Volume(this);
            _words.AddToClassList(Block + "__words");
            Add(_words);
            Words = words;
            Kind = kind;
            Size = size;
            Presses(this);
            HookState();
            TsParts.Pill(this);
            RegisterCallback<GeometryChangedEvent>(_ => Fit());
        }

        public const string TightClass = Block + "--tight", WrapClass = Block + "--wrap";

        private void Fit()
        {
            float box = Hug && parent != null ? parent.contentRect.width : layout.width;
            if (panel == null || float.IsNaN(box) || box <= 0f || _words.text.Length == 0) return;
            float side = KitTheme.Number("--ts-button-pad"), tight = KitTheme.Number("--ts-space-2");
            float icon = _icon != null && _icon.parent == this ? _icon.layout.width + _icon.resolvedStyle.marginRight : 0f;
            float need = _words.MeasureTextSize(_words.text, 0f, MeasureMode.Undefined, 0f, MeasureMode.Undefined).x + icon;
            bool narrow = need + 2f * side > box, wrap = need + 2f * tight > box;
            if (narrow != ClassListContains(TightClass)) EnableInClassList(TightClass, narrow);
            if (wrap != ClassListContains(WrapClass)) EnableInClassList(WrapClass, wrap);
        }

        private float Slop => float.IsNaN(layout.height) ? 0f : Mathf.Max(0f, (UIAccessibility.MinTapTarget - layout.height) / 2f);
        public float TouchHeight => layout.height + 2f * Slop;

        public override bool ContainsPoint(Vector2 localPoint) =>
            localPoint.x >= 0f && localPoint.x <= layout.width && localPoint.y >= -Slop && localPoint.y <= layout.height + Slop;

        [UxmlAttribute] public string Words { get => _words.Words; set => _words.Words = value ?? ""; }
        [UxmlAttribute] public string Kind { get => _kind; set { _kind = Pick(Kinds, value, "main"); TsParts.Modifier(this, Block, Kinds, _kind); ShowState(); } }
        [UxmlAttribute]
        // Its role (THE look rule): Minor = an act inside a row, a notice, a strip or an overlay (the short button); the kit owns its size.
        public bool Minor { get => _size == "s"; set { if (value) Size = "s"; else if (Minor) Size = "m"; } }

        // Its act (THE look rule, U-KIT-LAYERS W3; same names as TsIconButton.Act): main = the one main act, secondary = a second act
        // beside it (the one glass), quiet = a quiet act (dismiss, later, more). Clients pass the act, never a kind; KindOf is the one
        // place that maps an act to its kind.
        // cta = the screen's one call to action (a card's sticky action, a goal's Next): the decided CTA face, the glass lit gold (AT-217).
        // agree = a consent's Yes (the decided positive face, EN-22); answer = a plain answer to the screen's question (a consent's No,
        // the camera's Later / Open Settings: the decided bold outline, EN-22 / AT-109).
        public const string MainAct = "main", SecondaryAct = "secondary", QuietAct = "quiet", CtaAct = "cta", AgreeAct = "agree", AnswerAct = "answer";
        public static readonly string[] Acts = { MainAct, SecondaryAct, QuietAct, CtaAct, AgreeAct, AnswerAct };
        public static string KindOf(string act) => act == SecondaryAct ? "glass" : act == QuietAct ? "text" : act == CtaAct ? "cta"
            : act == AgreeAct ? "positive" : act == AnswerAct ? "outline-bold" : "main";
        [UxmlAttribute] public string Act
        {
            get => _kind == "glass" ? SecondaryAct : _kind == "text" ? QuietAct : _kind == "cta" ? CtaAct
                : _kind == "positive" ? AgreeAct : _kind == "outline-bold" ? AnswerAct : MainAct;
            set => Kind = KindOf(value);
        }

        public string Size
        {
            get => _size;
            set
            {
                _size = Pick(Sizes, value, "m");
                TsParts.Modifier(this, Block, Sizes, _size);
                _words.Role = _size == "s" ? "caption-label" : "label";
            }
        }

        protected override bool Lit => base.Lit || _kind == "cta";
        private TsIcon _check;

        [UxmlAttribute]
        public string Icon
        {
            get => _iconKey;
            set
            {
                _iconKey = value ?? "";
                if (_iconKey == "") { _icon?.RemoveFromHierarchy(); _icon = null; return; }
                if (_icon == null)
                {
                    _icon = new TsIcon();
                    _icon.AddToClassList(Block + "__icon");
                }
                _icon.Function = _iconKey;
                if (_icon.parent != this) Insert(IndexOf(_words), _icon);
                ShowCheck();
            }
        }

        [UxmlAttribute] public bool Full { get => ClassListContains(Block + "--full"); set => EnableInClassList(Block + "--full", value); }

        [UxmlAttribute] public bool Hug { get => ClassListContains(Block + "--hug"); set => EnableInClassList(Block + "--hug", value); }

        protected override void ShowState()
        {
            bool check = Checked;
            var state = Shown;
            bool system = ClassListContains(Block + "--tone-system");
            if (system)
            {
                if (TsSurface.Worn(this)) TsSurface.Bare(this);
                TsSurface.Ink(this, null);
            }
            if (system || !Worn(state, check))
                ButtonStates.Show(this, Block, this, state, Role, TsHalo.Pill, _words, _icon);
            EnableInClassList(Block + "--checked", check);
            if (_icon != null) { _icon.Bold = ButtonStateRule.Bold(state, check); _icon.Face = IconColourRule.FaceOf(state); }
            ShowCheck();
        }

        private string _ownPick;
        public string OwnPick { get => _ownPick; set { _ownPick = string.IsNullOrEmpty(value) ? null : value; ShowState(); } }

        private bool Worn(ButtonStateRule.State state, bool check)
        {
            ButtonStates.Mark(this, Block, state);
            if (ButtonStateRule.ButtonPick(_kind) == null)
            {
                TsSurface.Bare(this);
                TsSurface.Ink(this, TsSurface.AccentInk);
                return true;
            }
            var more = (ButtonStateRule.Lit(state) ? LineMark.Cta : LineMark.None) | (check ? LineMark.Chosen : LineMark.None);
            return ButtonStates.Wear(this, this, _ownPick ?? ButtonStateRule.ButtonPick(_kind), _kind == "positive" ? TsSurface.PositiveHue : null,
                _kind == "text" ? TsSurface.AccentInk : null, more, "round", ButtonStateRule.Strong(state));
        }

        private void ShowCheck()
        {
            bool check = Checked;
            if (check && _check == null)
            {
                _check = new TsIcon(TsIcons.Check) { name = "check", pickingMode = PickingMode.Ignore, Bold = true };
                _check.AddToClassList(Block + "__check");
            }
            if (_check != null)
            {
                if (_check.parent != this) Insert(IndexOf(_words), _check);
                _check.style.display = check ? DisplayStyle.Flex : DisplayStyle.None;
            }
            if (_icon != null) _icon.style.display = check ? DisplayStyle.None : DisplayStyle.Flex;
        }

        private static string Pick(string[] values, string value, string fallback) => Array.IndexOf(values, value) >= 0 ? value : fallback;
    }
}
