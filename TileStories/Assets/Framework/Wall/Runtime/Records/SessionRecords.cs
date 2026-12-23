// AR session records: its states, inputs and the look-away status
namespace TileStories.Wall
{
    public enum ArSessionState
    {
        Localising,
        Tracking,
        Limited,
        Lost,
        Relocalising,
        Background,
    }

    public enum DeviceTracking
    {
        None,
        Limited,
        Tracking,
    }

    public enum TrackingHint
    {
        None,
        FindTheWall,
        MoveSlowly,
        PointAtTheWall,
    }

    public sealed class ArSessionInput
    {
        public double Dt;
        public bool Foreground = true;
        public DeviceTracking Device = DeviceTracking.Tracking;
        public bool Localised;
    }

    public sealed class ArSessionStatus
    {
        public ArSessionState State = ArSessionState.Localising;
        public double StateS;
        public double GoneS;
        public bool HadWall;
    }

    public sealed class ArSessionStep
    {
        public ArSessionStatus Next;

        public bool ContentShown;

        public bool WallSteady;

        public bool WalkedOff;

        public double? ResumedAfterS;

        public TrackingHint Hint;
    }

    public sealed class ArSessionRules
    {
        public double LostHintS = 1;

        public double WalkOffS = 120;
    }

    public enum LookState
    {
        InView,
        Edging,
        Away,
        Lowered,
        Lost,
    }

    public sealed class LookAwayStatus
    {
        public LookState State = LookState.InView;
        public double OffS;
        public double LowS;
    }

    public sealed class LookAwayInput
    {
        public double Dt;
        public bool Dead = true;
        public bool Leash = true;
        public bool OnScreen = true;
        public bool Tracking = true;
        public double TiltDeg;
        public bool Rest;
    }

    public sealed class LookAwayConfig
    {
        public double GraceS = 1;
        public double TiltDeg = 45;
    }
}
