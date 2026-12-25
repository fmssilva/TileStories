// Visitor position's records: the hint, a safe spot, a frame's facts, memory.
// StandingRule reads them (U-WC2-5, _world-container.md §14); StandingFlow keeps the memory. Metres in the wall's frame:
// Along to the visitor's right facing the wall, Back out from the wall; TooFar: the gallery's floor raised a piece (WorldArrangeRule).
namespace TileStories.Wall
{
    public enum StandingHint { Ok, TooClose, StepBack, ComeCloser, Left, Right }

    public readonly struct StandSpot
    {
        public readonly double Along, Back, From, To;

        public StandSpot(double along, double back, double from = double.NegativeInfinity, double to = double.PositiveInfinity) =>
            (Along, Back, From, To) = (along, back, from, to);

        public bool Reaches(double along) => along >= From && along <= To;
    }

    public sealed class StandingInput
    {
        public double Dt;
        public bool Tracking = true;
        public double Along;
        public double Back;
        public StandSpot Best;
        public double TooCloseM = 1;
        public bool TooFar;
    }

    public sealed class StandingStatus
    {
        public StandingHint Hint = StandingHint.Ok;
        public StandingHint Pending = StandingHint.Ok;
        public double PendingS;
        public double Now;
        public StandingHint Pill = StandingHint.Ok;
        public double PillUntil;
        public double[] PillAt = { -1, -1, -1, -1, -1, -1 };
    }
}
