namespace TileStories.Services
{
    // The domains a detail (per-item / per-frame) log line can belong to. One bit each, so several can be on at once.
    // Add a domain here when a new area needs its own detail logs; this enum is the one list of them.
    [System.Flags]
    public enum LogDomain
    {
        None = 0,
        Wall = 1 << 0,      // WallSession bootstrap: config load, spawn, per-POI placement
        Markers = 1 << 1,   // uGUI world-space markers: symbol, badge, outline, label, effects, orientation
        Lod = 1 << 2,       // LOD, clustering, displacement
        Search = 1 << 3,    // search, filters, selection
        Card = 1 << 4,      // UI Toolkit POI Detail Card and its blocks, media owners
        Tracking = 1 << 5,  // localisation, AR zoom
    }

    // The detail logs' switch, per domain (TileStories > Detail Logs menu in the Editor, remembered per machine; the device's dev
    // panel › Logs). All domains are OFF by default -- test runs and device builds log only TsLog's one-line summaries, warnings
    // and errors, which are never gated here (_20-code-quality 2.1). The lines themselves are TsLog's (one tag).
    public static class DevLog
    {
        // The domains whose detail lines are written; set by the Editor menu or the dev panel, None everywhere else
        public static LogDomain Enabled = LogDomain.None;

        // Whether a domain's detail lines are on (lets a caller skip building an expensive message)
        public static bool IsOn(LogDomain domain) => (Enabled & domain) != 0;

        // One detail line when its domain is on (TsLog.Detail: tagged, no stack trace)
        public static void Detail(LogDomain domain, string message) => TsLog.Detail(domain, message);
    }
}
