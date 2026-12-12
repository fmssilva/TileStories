namespace TileStories.Media
{
    // See through (MD-233, 529), pure: the command turns into its own slider in place («the row becomes a ruler»), no new panel.
    //   - Button + Tap: the slider opens at 50 % the first time; once See through is on (Selected), a tap again = 100 %
    //   - Slider + ✓, a tap on the piece or 4 s without a touch: back to the button, Selected (the value stays)
    //   - Slider + Drag: the value, 0-1
    // The value is how much of the camera shows through the picture; the state lives on the item page (MediaItemState), session only.
    public static class SeeThroughRule
    {
        public const float First = 0.5f, Again = 1f, IdleS = 4f;

        public enum Mode { Button, Slider }
        public enum Event { Tap, Check, PieceTap, Idle, Drag }

        public readonly struct State
        {
            public readonly Mode Mode;
            public readonly float Value;
            public readonly bool Selected;

            public State(Mode mode, float value, bool selected)
            {
                Mode = mode;
                Value = value < 0f ? 0f : value > 1f ? 1f : value;
                Selected = selected;
            }

            public override string ToString() => Mode + " " + Value + (Selected ? " selected" : "");
        }

        // The state after `e`; `amount` = the seconds without a touch (Idle) or the dragged value (Drag)
        public static State Step(State s, Event e, float amount = 0f)
        {
            if (s.Mode == Mode.Button)
                return e == Event.Tap ? new State(Mode.Slider, s.Selected ? Again : First, s.Selected) : s;
            switch (e)
            {
                case Event.Check:
                case Event.PieceTap:
                    return new State(Mode.Button, s.Value, true);
                case Event.Idle:
                    return amount >= IdleS ? new State(Mode.Button, s.Value, true) : s;
                case Event.Drag:
                    return new State(Mode.Slider, amount, s.Selected);
                default:
                    return s;
            }
        }
    }
}
