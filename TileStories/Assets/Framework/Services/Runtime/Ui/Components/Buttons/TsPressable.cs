// The kit's tap base: still, pressed, lit and strong states.
using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public class TsPressable : Button
    {
        private readonly string _block;
        private bool _cta, _strong;
        private string _form = ButtonStateRule.FormStrong, _role = "";

        public TsPressable(string block, Action clicked = null) : base(clicked)
        {
            _block = block;
            clickable = TsTap.Still(clicked);
            RemoveFromClassList(ussClassName);
            AddToClassList(block);
        }

        public TsTap Answer { get; private set; }

        public void Presses(VisualElement face, string cue = UiCueRule.Tap) => Answer = TsTap.Hook(this, null, face, TsTap.Looks.Style, cue);

        protected void HookState() => ButtonStates.Hook(this, ShowState);

        public bool ShowPressed { get => ClassListContains(TsParts.PressedClass); set => EnableInClassList(TsParts.PressedClass, value); }
        public bool ShowFocus { get => ClassListContains(TsParts.FocusClass); set => EnableInClassList(TsParts.FocusClass, value); }

        public virtual UnityEngine.Rect TouchBound => worldBound;

        public string Role
        {
            get => _role;
            set
            {
                _role = Array.IndexOf(ButtonStateRule.Roles, value) >= 0 ? value : "";
                foreach (string r in ButtonStateRule.Roles) RemoveFromClassList(_block + "--role-" + r);
                EnableInClassList(_block + "--role", _role != "");
                if (_role != "") AddToClassList(_block + "--role-" + _role);
                ShowState();
            }
        }

        public static readonly string[] Tones = { "danger", "system" };
        public string Tone { get => _tone; set { _tone = Array.IndexOf(Tones, value) >= 0 ? value : ""; TsParts.Option(this, _block, "tone", Tones, _tone); ShowState(); } }
        private string _tone = "";

        public bool Cta { get => _cta; set { _cta = value; ShowState(); } }
        public bool Strong { get => _strong; set { _strong = value; ShowState(); } }
        public string Form { get => _form; set { _form = value == ButtonStateRule.FormChecked ? value : ButtonStateRule.FormStrong; ShowState(); } }
        // role, not look: an on/off key; the kit draws its on state in the checked form
        public bool Toggle { get => _form == ButtonStateRule.FormChecked; set => Form = value ? ButtonStateRule.FormChecked : ButtonStateRule.FormStrong; }
        public bool Checked => _form == ButtonStateRule.FormChecked && _strong;
        public ButtonStateRule.State State => ButtonStateRule.Of(Lit, _strong);

        protected virtual bool Lit => _cta;
        protected ButtonStateRule.State Shown => Checked ? ButtonStateRule.Of(Lit, false) : State;

        protected virtual void ShowState() { }
    }
}
