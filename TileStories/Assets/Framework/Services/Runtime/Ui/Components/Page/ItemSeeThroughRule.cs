// The item page's See through key and its ruler, pure.
// A tap opens the ruler at the first value (the token --ts-cmp-see-through), again once on = 100 %; ✓, a tap on the piece or 4 s idle = the key, Selected.
// The value is how much of the wall shows through the piece; the state lives in the skeleton's ItemPageState, session only.
namespace TileStories.Services
{
    public static class ItemSeeThroughRule
    {
        public const string FirstToken = "--ts-cmp-see-through";
        public const float Again = 1f;
        public const float IdleS = 4f;
        public const float FirstDefault = 0.5f;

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

            public bool On => Mode == Mode.Slider || Selected;

            public override string ToString() => Mode + " " + Value + (Selected ? " selected" : "");
        }

        public static readonly State Off = new(Mode.Button, 0f, false);

        public static State Step(State s, Event e, float amount = 0f, float first = FirstDefault)
        {
            if (s.Mode == Mode.Button)
                return e == Event.Tap ? new State(Mode.Slider, s.Selected ? Again : first, s.Selected) : s;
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
