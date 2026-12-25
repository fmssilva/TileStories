// The wall view's records: states, frame facts, memory, answer, the plan.
// WallViewRule reads them (U-WC2-3, U-WC2-8d, U-WC2-8e; _world-container.md §19 R7-R8); OffWallFlow and WallPlanFlow keep the memory.
namespace TileStories.Wall
{
    public enum WallView { OnWall, Lost, Settling }

    public sealed class WallViewInput
    {
        public double Dt;
        public ArSessionState Session = ArSessionState.Tracking;
        public LookState Look = LookState.InView;
        public string Place = "";
        public bool Asked;
        public bool GuideSpeaking;
        public double FadeAfterS = WallViewRule.FadeAfterS;
        public double AskAfterS = WallViewRule.AskAfterS;
        public double FoundForS = WallViewRule.FoundForS;
        public double SettleS = WallViewRule.SettleS;
    }

    public sealed class WallViewStatus
    {
        public WallView View = WallView.OnWall;
        public double LostS;
        public double SettledS;
        public string Asking = "";
        public bool Faded;
        public double FoundS = -1;
    }

    public sealed class WallViewStep
    {
        public WallViewStatus Next;
        public bool Faded;
        public bool Found;
        public bool FoundShown;
        public string Ask = "";
        public string Closed = "";
    }

    public enum WallPlanMode { Auto, Always, Off }

    public sealed class WallPlanInput
    {
        public double Dt;
        public ArSessionState Session = ArSessionState.Tracking;
        public bool Lowered;
        public bool Flat;
        public bool WallInArea = true;
        public WallPlanMode Mode = WallPlanMode.Auto;
        public double PlanAfterS = WallViewRule.PlanAfterS;
    }

    public sealed class WallPlanStatus
    {
        public double AwayS;
        public bool Shown;
    }
}
