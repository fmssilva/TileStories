using System;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Media
{
    // See through as a command and its ruler (md-23; MD-233, 529): the eye button, and in its place while it is open the App tab's Slider
    // with a check at its end («the row becomes a ruler», no new panel). SeeThroughRule decides every step: a tap opens the ruler at 50 %
    // (100 % once it is on), the check, a tap on the piece or 4 s without a touch close it. Plain C#: the row adds Root.
    public sealed class SeeThroughRuler
    {
        public const string Block = "md-seethrough";

        public VisualElement Root { get; }
        public TsIconButton Button { get; }
        public VisualElement Ruler { get; }
        public TsSlider Slider { get; }
        public TsIconButton Check { get; }
        public SeeThroughRule.State State { get; private set; }

        // The state moved: the page keeps it and lets the camera through
        public event Action<SeeThroughRule.State> Changed;

        private float _idle;

        public SeeThroughRuler(SeeThroughRule.State state)
        {
            Root = new VisualElement { name = "md-seethrough" };
            Root.AddToClassList(Block);
            Button = new TsIconButton("eye", "glass", "m", () => Step(SeeThroughRule.Event.Tap)) { name = "see-through", Label = AppWords.Get("md_see_through"), Form = ButtonStateRule.FormChecked };
            Button.AddToClassList(Block + "__button");
            Root.Add(Button);
            Ruler = new VisualElement { name = "ruler" };
            Ruler.AddToClassList(Block + "__ruler");
            Slider = new TsSlider(AppWords.Get("md_see_through"), state.Value) { name = "slider", ValueHidden = true };
            Slider.AddToClassList(Block + "__slider");
            Slider.Track.RegisterValueChangedCallback(e => Step(SeeThroughRule.Event.Drag, e.newValue));
            Ruler.Add(Slider);
            Check = new TsIconButton("check", "glass", "m", () => Step(SeeThroughRule.Event.Check)) { name = "check", tooltip = AppWords.Get("md_see_through_done") };
            Ruler.Add(Check);
            Root.Add(Ruler);
            State = state;
            Show();
        }

        // A tap on the piece (it closes an open ruler)
        public void PieceTapped() => Step(SeeThroughRule.Event.PieceTap);

        // Seconds passed with no touch on the ruler
        public void Tick(float seconds)
        {
            if (State.Mode != SeeThroughRule.Mode.Slider) { _idle = 0f; return; }
            _idle += seconds;
            Step(SeeThroughRule.Event.Idle, _idle);
        }

        private void Step(SeeThroughRule.Event e, float amount = 0f)
        {
            var next = SeeThroughRule.Step(State, e, amount);
            if (e != SeeThroughRule.Event.Idle) _idle = 0f;
            if (next.Equals(State)) return;
            State = next;
            Show();
            Changed?.Invoke(State);
        }

        private void Show()
        {
            bool open = State.Mode == SeeThroughRule.Mode.Slider;
            Button.style.display = open ? DisplayStyle.None : DisplayStyle.Flex;
            Button.Strong = State.Selected;
            Ruler.style.display = open ? DisplayStyle.Flex : DisplayStyle.None;
            Slider.Value = State.Value;
        }
    }
}
