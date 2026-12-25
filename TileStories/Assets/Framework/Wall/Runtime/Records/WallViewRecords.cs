// The wall view's records: states, frame facts, memory, answer.
// WallViewRule reads them (U-WC2-3, U-WC2-8d; _world-container.md §19 R7); OffWallFlow keeps the memory.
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
}
