namespace TileStories.Wall
{
    // What the visitor sees of the AR session (the Lab's src/world/ar-states.js, rounds L3f and L3g; Unity M3c). ArSessionRule says what
    // the wall's session is (six states); ArStateRule turns it, with the camera's permission, a phone without AR and the pose, into one
    // of twelve notices: the words under the search, the scan frame and what the markers do.
    public enum ArNotice
    {
        None,
        // the first lock is looked for (Localising): the corners breathe, no marker, words after 3 s
        Finding,
        // the first lock, and every lock after Finding, Lost or Relocalising: visual only, 700 ms
        Found,
        // tracking, the wall off the screen (LookAwayRule Away)
        Away,
        // Limited, the device's reason
        Dark,
        Fast,
        Far,
        // Standing spots' own pill (A step back, safety): no AR words over it
        Close,
        // Lost, no reason known
        NoWall,
        // Relocalising: after a pause or a Lost
        Reloc,
        // no AR on this phone: the flat wall and one quiet mark
        Flat,
        // the camera stopped mid-visit: the flat wall, the words and Turn on
        CamOff,
        // the camera not on yet (Continue without camera, or refused): the flat wall and one quiet mark with Turn on the camera
        NoCam,
    }

    // What the device reports (the Lab's LAB.ar.dev; Unity: ArStateRule.DeviceOf over ArSessionStep, ARSession.notTrackingReason and the camera)
    public enum ArDevice
    {
        Tracking,
        Finding,
        Dark,
        Fast,
        Far,
        NoWall,
        Reloc,
        CamOff,
    }

    // ARSession.notTrackingReason, as far as the notices tell them apart
    public enum LimitedReason
    {
        None,
        InsufficientLight,
        ExcessiveMotion,
        InsufficientFeatures,
    }

    // When a notice's words show (the Lab's AR_STATES.words)
    public enum ArWords
    {
        None,
        // after a delay (ArDelay)
        After,
        // at once
        Now,
        // one quiet mark, not words
        Mark,
        // another rule's pill (Standing spots)
        Owner,
    }

    // The delay of an "After" notice (the Lab's AR_RULES key)
    public enum ArDelay
    {
        None,
        FindWordsS,
        LostFadeS,
        AgainWordsS,
    }

    // The visual layer under the chrome (the Lab's AR_STATES.visual)
    public enum ArVisual
    {
        None,
        // the scan frame's four corners breathe (Finding, Relocalising)
        Scan,
        // the corners open out to the wall and fade (Found)
        Lock,
        // the wall's one photo, frontal (FlatWallView)
        Flat,
    }

    // What the wall's content (markers, regions, Wall Life) does (the Lab's arContent)
    public enum ArContent
    {
        Shown,
        Ghost,
        Hidden,
    }

    public enum ArTone
    {
        Info,
        Warn,
    }

    // What a hint is: nothing, words (a title, a line and maybe an action) or one quiet mark
    public enum ArHintKind
    {
        None,
        Words,
        Mark,
    }

    // One notice, as data (the Lab's AR_STATES row, plus the kit's Trigger and Exit in words)
    public sealed class ArStateDef
    {
        public ArNotice Notice;
        public string Key, Name;
        public ArWords Words;
        public ArDelay After;
        public ArVisual Visual;
        // the Lab's text of what the markers do ("hidden", "shown", "ghosted", "fade in", "off the screen", "hidden after 1 s")
        public string Markers;
        // the notice's icon and the word keys of its title, its line and its action ("" = none)
        public string Icon, Title, Line, Action;
        public ArTone Tone;
        // what Unity reads for it (the Lab's text)
        public string Unity;
        // how the session reaches it and what ends it (the Editor's and the dev log's words)
        public string Trigger, Exit;
    }

    // The session's memory the notices need (the Lab's LAB.ar {dev, t0, lockAt}): the device's state, since when (s), and the last lock (s)
    public sealed class ArStateMemory
    {
        public ArDevice Dev = ArDevice.Tracking;
        public double SinceS;
        public double LockAtS = -1e9;
    }

    // What arNow reads besides the memory
    public sealed class ArStateInput
    {
        // the wall screen shows the camera (the Lab's cameraOn: false on Explore without the camera, or a phone without AR when App says Explore)
        public bool CameraScreen = true;
        // the camera's permission is granted (false: asked, refused, or Continue without camera)
        public bool CamAllowed = true;
        // the phone has no AR (ARSession Unsupported)
        public bool NoAr;
        // Standing spots' A step back is showing
        public bool Close;
        // the wall is off the screen (LookAwayRule Away)
        public bool WallAway;
    }

    // The words (or mark) a notice shows now
    public sealed class ArHint
    {
        public ArNotice Notice;
        public ArHintKind Kind;
        public string Icon, Title, Line, Action;
        public ArTone Tone;
        // words dock wide, a mark does not
        public bool Wide;
    }

    // Where the AR session may start
    public enum ArStartTrigger
    {
        // the camera's own Allow (gdCamAnswer true)
        Allow,
        // back from the phone's Settings with the camera allowed (gdCamBack)
        SettingsBack,
        // Continue without camera (gdCamLater)
        ContinueWithout,
        // refused, Continue with the photo (gdCamOffGo)
        RefusedContinue,
        // the camera's panel again, before its answer (gdCamAgain, gdCamAsk, gdCamRetry)
        PanelAgain,
        // the camera's Turn on (the camera off mid-visit): relocalising, not a start
        TurnOn,
    }

    // The session's timers and the flat wall's floor (the Lab's AR_RULES)
    public sealed class ArStateRules
    {
        // the words of Finding wait this long
        public double FindWordsS = 3;
        // Lost: the markers stay, then fade; its words come then (the session's own LostFadeS)
        public double LostFadeS = 1;
        // Relocalising's words wait this long
        public double AgainWordsS = 4;
        // Wall found plays this long
        public double LockMs = 700;
        // the flat wall zooms out to the whole wall, never under this share of the screen's height
        public double FlatMin = 0.45;
        // the stand-in for the lock when no device is there (Editor and dev wall): Finding lasts this long
        public double StartMs = 1800;
    }

    // The wall's welcome waits for the session (the Lab's wlReady)
    public sealed class WelcomeFacts
    {
        // the wall is the one with a welcome (the Lab: the Lisbon wall)
        public bool WelcomeWall = true;
        public bool MainScreen = true;
        public bool StopClosed = true;
        // the first pages (the choices, Azu's welcome, the camera's panel) are open
        public bool FirstPagesOpen;
        // the wall screen shows the camera
        public bool CameraScreen = true;
        public bool WallAway;
        public bool TourPlaying;
        public bool RouteRunning;
        // the route layer is free of a held route
        public bool RouteFree = true;
        // a route's offer is on screen
        public bool OfferShown;
        public ArNotice Notice;
    }
}
