using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Button: main, tonal, glass, outline (hairline or bold), text, soft, positive or CTA.
    // The Button (the Lab's components/buttons.js "button"): main, tonal, glass, outline, text, soft or positive (a yes that agrees: the consent's Yes); S 40 / M 48 / L 56; full width;
    // over a picture; an action's role colour (story, guide, save, media, play; saved: a saved place's red, OT-131). Premium draws a pill on its tokens; Playful the lip
    // under the face (Buttons.uss, its press sinking into the lip in --ts-duration-press). Its words never cut: a full-width one wraps.
    [UxmlElement]
    public partial class TsButton : TsPressable
    {
        public const string Block = "ts-btn";
        public static readonly string[] Kinds = { "main", "tonal", "glass", "outline", "outline-bold", "text", "soft", "positive", "cta" };
        public static readonly string[] Sizes = { "s", "m", "l" };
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
                _words.Role = _size == "s" ? "caption" : _size == "l" ? "open" : "label";
                _words.Weight = "bold";
            }
        }

        // Selected (AT-25) = the strong face; the CTA kind is always lit (DC-72)
        public bool Selected { get => Strong; set => Strong = value; }
        protected override bool Lit => base.Lit || _kind == "cta";
        private TsIcon _check;

        // The icon before the words (a UiIcons key), "" for none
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
                // - once placed it stays before the words (a second insert at the words' index would move it after them)
                if (_icon.parent != this) Insert(IndexOf(_words), _icon);
                ShowCheck();
            }
        }

        [UxmlAttribute] public bool Full { get => ClassListContains(Block + "--full"); set => EnableInClassList(Block + "--full", value); }
        [UxmlAttribute] public bool OverMedia { get => ClassListContains(Block + "--over-media"); set => EnableInClassList(Block + "--over-media", value); }

        protected override void ShowState()
        {
            bool check = Checked;
            ButtonStates.Show(this, Block, this, Shown, Role, TsHalo.Pill, _words, _icon);
            EnableInClassList(Block + "--checked", check);
            ShowCheck();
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
