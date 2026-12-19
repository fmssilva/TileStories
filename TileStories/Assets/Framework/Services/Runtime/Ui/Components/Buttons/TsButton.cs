// The Button: main, tonal, glass, outline (hairline or bold), text, soft, positive or CTA. Its face wears the kind's level-3 pick (KIT-U3).
using System;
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
        }

        [UxmlAttribute] public string Words { get => _words.Words; set => _words.Words = value ?? ""; }
        [UxmlAttribute] public string Kind { get => _kind; set { _kind = Pick(Kinds, value, "main"); TsParts.Modifier(this, Block, Kinds, _kind); ShowState(); } }
        [UxmlAttribute]
        public string Size
        {
            get => _size;
            set
            {
                _size = Pick(Sizes, value, "m");
                TsParts.Modifier(this, Block, Sizes, _size);
                _words.Role = _size == "s" ? "caption" : "label";
                _words.Weight = "bold";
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
                _icon.Key = _iconKey;
                if (_icon.parent != this) Insert(IndexOf(_words), _icon);
                ShowCheck();
            }
        }

        [UxmlAttribute] public bool Full { get => ClassListContains(Block + "--full"); set => EnableInClassList(Block + "--full", value); }

        protected override void ShowState()
        {
            bool check = Checked;
            var state = Shown;
            bool system = ClassListContains(Block + "--tone-system");
            if (system && TsSurface.Worn(this)) { TsSurface.Bare(this); TsSurface.Ink(this, null); }
            if (system || !Worn(state, check))
                ButtonStates.Show(this, Block, this, state, Role, TsHalo.Pill, _words, _icon);
            EnableInClassList(Block + "--checked", check);
            ShowCheck();
        }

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
            return ButtonStates.Wear(this, this, ButtonStateRule.ButtonPick(_kind), _kind == "positive" ? TsSurface.OkHue : null,
                _kind == "text" ? TsSurface.AccentInk : null, more, "round", ButtonStateRule.Strong(state));
        }

        private void ShowCheck()
        {
            bool check = Checked;
            if (check && _check == null)
            {
                _check = new TsIcon { name = "check", Key = "check", pickingMode = PickingMode.Ignore };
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
