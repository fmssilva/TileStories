using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The kit's one tap base: the still states, the press, the lit and strong states.
    // Unity's button look is off; the style's press and the App tab's lit and selected states are its.
    // Every kit part a finger taps derives from it or is one (U-CL K6, C1-19): TsButton, TsIconButton and TsChip derive; a part's own
    // tap (a segment, a choice, a Sub-row key or stop, a bar item, a thumb) is a TsPressable under the part's class. The state machine
    // (AT-25: CTA lit gold, Strong painted strong, the Checked form, a role's tone, AT-32) is ButtonStates', shown through ShowState.
    public class TsPressable : Button
    {
        private readonly string _block;
        private bool _cta, _strong;
        private string _form = ButtonStateRule.FormStrong, _role = "";

        public TsPressable(string block, Action clicked = null) : base(clicked)
        {
            _block = block;
            // - Unity's own button look (its hover, press and disabled grounds) would outrank the kit's one-class rules
            RemoveFromClassList(ussClassName);
            AddToClassList(block);
        }

        // The style's press role on the finger's touch (seen) on `face`, the Tap cue on the click (heard, felt)
        protected void Presses(VisualElement face)
        {
            RegisterCallback<PointerDownEvent>(_ => { if (enabledInHierarchy) UiEffects.Play(face, EffectRoles.Press); }, TrickleDown.TrickleDown);
            clicked += () => UiEffects.Feedback(this, UiCueRule.Tap);
        }

        // Paint the state again whenever the part joins a panel or the app's mode changes
        protected void HookState() => ButtonStates.Hook(this, ShowState);

        // A gallery's still states: drawn pressed or focused without a finger or a keyboard
        public bool ShowPressed { get => ClassListContains(TsParts.PressedClass); set => EnableInClassList(TsParts.PressedClass, value); }
        public bool ShowFocus { get => ClassListContains(TsParts.FocusClass); set => EnableInClassList(TsParts.FocusClass, value); }

        // Where a finger hits it, in panel space: its own box, or more where the part reaches past its drawing (TsChip's hit strip).
        // A finger-size check reads this, never the drawn box (U-CL K6f)
        public virtual UnityEngine.Rect TouchBound => worldBound;

        // The action's role colour (the theme's --ts-role-<role>; ButtonStateRule.Roles), "" for none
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

        // The words' or glyph's tone where the part stands (block--tone-<tone>; "" = its own ink): danger = a destructive tool (the
        // recorder's delete), system = on a system notice's plate (its text action in the plate's ink). The owner sheet paints it.
        public static readonly string[] Tones = { "danger", "system" };
        public string Tone { get => _tone; set { _tone = Array.IndexOf(Tones, value) >= 0 ? value : ""; TsParts.Option(this, _block, "tone", Tones, _tone); } }
        private string _tone = "";

        // The App tab's states (AT-25): CTA = lit gold, a touch bigger; Strong = painted strong (its role's tone, else the accent)
        public bool Cta { get => _cta; set { _cta = value; ShowState(); } }
        public bool Strong { get => _strong; set { _strong = value; ShowState(); } }
        public string Form { get => _form; set { _form = value == ButtonStateRule.FormChecked ? value : ButtonStateRule.FormStrong; ShowState(); } }
        public bool Checked => _form == ButtonStateRule.FormChecked && _strong;
        public ButtonStateRule.State State => ButtonStateRule.Of(Lit, _strong);

        // Lit gold now (a part whose kind is always lit says so)
        protected virtual bool Lit => _cta;
        // The state a checked part shows: its lit state, not the strong face
        protected ButtonStateRule.State Shown => Checked ? ButtonStateRule.Of(Lit, false) : State;

        protected virtual void ShowState() { }
    }
}
