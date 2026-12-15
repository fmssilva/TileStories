using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Button: main, tonal, glass, outline (hairline or bold), text, soft, positive or CTA.
    // The Button (the Lab's components/buttons.js "button"): main, tonal, glass, outline, text, soft or positive (a yes that agrees: the consent's Yes); S 40 / M 48 / L 56; full width;
    // over a picture; an action's role colour (story, guide, save, media, play; saved: a saved place's red, OT-131). Premium draws a pill on its tokens; Playful the lip
    // under the face (Buttons.uss, its press sinking into the lip in --ts-duration-press). Its words never cut: a full-width one wraps.
    [UxmlElement]
    public partial class TsButton : Button
    {
        public const string Block = "ts-btn";
        public static readonly string[] Kinds = { "main", "tonal", "glass", "outline", "outline-bold", "text", "soft", "positive", "cta" };
        public static readonly string[] Sizes = { "s", "m", "l" };
        public static readonly string[] Roles = { "story", "guide", "save", "media", "play", "saved" };

        private readonly TsText _words = new("", "label") { UnityBox = true, name = "words", pickingMode = PickingMode.Ignore };
        private TsIcon _icon;
        private string _kind = "main", _size = "m", _role = "", _iconKey = "";

        public TsButton() : this("", "main") { }

        public TsButton(string words, string kind = "main", string size = "m", Action clicked = null) : base(clicked)
        {
            // - Unity's own button look (its hover, press and disabled grounds) would outrank the kit's one-class rules
            RemoveFromClassList(ussClassName);
            AddToClassList(Block);
            TsParts.AddFrameAndRing(this);
            TsParts.Volume(this);
            _words.AddToClassList(Block + "__words");
            Add(_words);
            Words = words;
            Kind = kind;
            Size = size;
            // - the kit's press: the style's press role on the finger's touch (seen), the Tap cue through its sound and haptic roles on
            //   the click (heard, felt)
            RegisterCallback<PointerDownEvent>(_ => { if (enabledInHierarchy) UiEffects.Play(this, EffectRoles.Press); }, TrickleDown.TrickleDown);
            clicked += () => UiEffects.Feedback(this, UiCueRule.Tap);
            // - a role's strong face is computed from the look it sits under
            ButtonStates.Hook(this, ShowState);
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

        // The action's role colour (the theme's --ts-role-<role>), "" for none
        [UxmlAttribute]
        public string Role
        {
            get => _role;
            set
            {
                _role = Array.IndexOf(Roles, value) >= 0 ? value : "";
                foreach (string r in Roles) RemoveFromClassList(Block + "--role-" + r);
                EnableInClassList(Block + "--role", _role != "");
                if (_role != "") AddToClassList(Block + "--role-" + _role);
                ShowState();
            }
        }

        // The App tab's states (AT-25): CTA = lit gold, a touch bigger (the CTA kind is always lit, DC-72); Selected = painted strong
        public bool Cta { get => _cta; set { _cta = value; ShowState(); } }
        public bool Selected { get => _selected; set { _selected = value; ShowState(); } }
        public ButtonStateRule.State State => ButtonStateRule.Of(_cta || _kind == "cta", _selected);
        private bool _cta, _selected;

        [UxmlAttribute] public string Form { get => _form; set { _form = value == ButtonStateRule.FormChecked ? value : ButtonStateRule.FormStrong; ShowState(); } }
        public bool Checked => _form == ButtonStateRule.FormChecked && _selected;
        private string _form = ButtonStateRule.FormStrong;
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

        // A gallery's still states: drawn pressed or focused without a finger or a keyboard
        public bool ShowPressed { get => ClassListContains(TsParts.PressedClass); set => EnableInClassList(TsParts.PressedClass, value); }
        public bool ShowFocus { get => ClassListContains(TsParts.FocusClass); set => EnableInClassList(TsParts.FocusClass, value); }

        private void ShowState()
        {
            bool check = Checked;
            ButtonStates.Show(this, Block, this, check ? ButtonStateRule.Of(_cta || _kind == "cta", false) : State, _role, TsHalo.Pill, _words, _icon);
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
