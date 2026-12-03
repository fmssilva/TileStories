// AR session records: its states, inputs and the look-away status
namespace TileStories.Wall
{
    // The AR session's states (_6.0 section 8 "the AR session as a state machine: localising, tracking, limited, lost, relocalising,
    // background, resume"; redteam.md's AR lifecycle row). Resume is not a state: it is the step out of Background (ArSessionStep
    // .ResumedAfterS)
    public enum ArSessionState
    {
        Localising,
        Tracking,
        Limited,
        Lost,
        Relocalising,
        Background,
    }

    // The device's own tracking (AR Foundation's ARSession.notTrackingReason / XR TrackingState: None, Limited, Tracking)
    public enum DeviceTracking
    {
        None,
        Limited,
        Tracking,
    }

    // The tracking hint the main AR screen shows (Editor row app.screens.main-ar-screen.hint-when-the-wall-is-out-of-view; its words
    // are the screen's)
    public enum TrackingHint
    {
        None,
        FindTheWall,
        MoveSlowly,
        PointAtTheWall,
    }

    // One frame's facts the session host passes (a MonoBehaviour over ARSession, the tracker and OnApplicationPause): the real time
    // since the last step (unscaled; the step out of the background carries the whole gap), whether the app is in front, the
    // device's tracking, and whether the wall was localised this frame (the tracker's success: Immersal's)
    public sealed class ArSessionInput
    {
        public double Dt;
        public bool Foreground = true;
        public DeviceTracking Device = DeviceTracking.Tracking;
        public bool Localised;
    }

    // The session's memory between steps: its state, how long it has been in it, how long the wall has been gone (lost,
    // relocalising or in the background), and whether the wall was ever found this visit
    public sealed class ArSessionStatus
    {
        public ArSessionState State = ArSessionState.Localising;
        public double StateS;
        public double GoneS;
        public bool HadWall;
    }

    // One step's answer: the next status and what the app does with it
    public sealed class ArSessionStep
    {
        public ArSessionStatus Next;

        // The wall's content is drawn (markers, Wall Life, a tour's balloon): never before the wall is found; a lost wall's content
        // fades after LostFadeS
        public bool ContentShown;

        // The wall is where the app thinks it is: a step that needs the wall may play (LookAwayRule's tracking input); while lost or
        // relocalising, such a step waits at its sentence's end
        public bool WallSteady;

        // True on the one step the wall has been gone WalkOffS: a running route or tour stops with its resume point (walk-off)
        public bool WalkedOff;

        // On the step out of the background: how long the app was away (s), for WallTime's PauseHome and the route's walk-off;
        // null otherwise
        public double? ResumedAfterS;

        public TrackingHint Hint;
    }

    // The session's timers (Lab-decided values as defaults)
    public sealed class ArSessionRules
    {
        // A lost wall's content fades after 1 s (_4.3 F1, "Lost": "content fades after 1 s (Apple)")
        public double LostFadeS = 1;

        // Lost or in the background this long is a walk-off (_4.5.1 section 4.3; the Lab's ROUTE_FLEX.walkoff_s 120)
        public double WalkOffS = 120;
    }

    // The tour's look at its place (the Lab's LOOK_STATES)
    public enum LookState
    {
        InView,
        Edging,
        Away,
        Lowered,
        Lost,
    }

    // The look's memory between frames (the Lab's {state, off, low})
    public sealed class LookAwayStatus
    {
        public LookState State = LookState.InView;
        public double OffS;
        public double LowS;
    }

    // One frame's facts (the Lab's inp {dt, dead, leash, onScreen, tracking, tilt, rest}): the place in the dead zone, the look within
    // the leash, the place on the screen, the wall steady (ArSessionStep.WallSteady), the phone's tilt under the horizon (degrees),
    // the Rest button held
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

    // App policy's Comfort (Editor row app.policy.comfort: Grace before Away 1 s, Tilt for Lowered 45 degrees)
    public sealed class LookAwayConfig
    {
        public double GraceS = 1;
        public double TiltDeg = 45;
    }
}
