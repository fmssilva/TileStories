using System;

namespace TileStories.Editor
{
    // Pure: Preflight's verdict on one snapshot of the Editor.
    // Refuse (and why), open the wall's scene first, or ready.
    // EditorAutomation.Preflight reads the snapshot and acts; the order of the checks is here, tested branch by branch.
    internal struct PreflightState
    {
        public string ActiveScenePath;      // "" = Untitled
        public bool ActiveSceneDirty;
        public int RigMarkers;              // the POI Editor rig's stand-in markers in the open scene
        public bool Compiling;
        public DateTime? TestRunStartedUtc; // the run hook's flag, null when no run is armed
        public DateTime NowUtc;
        public string WallScenePath;
        public bool WallSceneExists;
    }

    internal enum PreflightStep
    {
        Ready,
        OpenWallScene,
        Refuse,
    }

    internal static class PreflightRule
    {
        // Past this the run hook's flag is a leftover of an aborted run (FULL's cap is 60 min)
        public static readonly TimeSpan StaleTestRun = TimeSpan.FromMinutes(90);

        // Is the test-run flag a leftover? (Unity has no "is a run active" call, so the flag's age decides)
        public static bool IsStaleTestRun(PreflightState s) =>
            s.TestRunStartedUtc.HasValue && s.NowUtc - s.TestRunStartedUtc.Value > StaleTestRun;

        // Decide the next step; reason says why on a refusal
        public static PreflightStep Next(PreflightState s, out string reason)
        {
            reason = null;
            // - a run in progress first: the stronger reason, and a compile during a run is the run's business
            if (s.TestRunStartedUtc.HasValue && !IsStaleTestRun(s))
                return Refuse("a test run is active (since " + s.TestRunStartedUtc.Value.ToLocalTime().ToString("HH:mm") + ")", out reason);
            if (s.Compiling)
                return Refuse("a compile is running", out reason);

            bool untitled = string.IsNullOrEmpty(s.ActiveScenePath);
            bool testLeftover = !untitled && IsInitTestScene(s.ActiveScenePath);
            if (untitled && s.ActiveSceneDirty)
                return Refuse("the active scene is Untitled with unsaved changes: save it or discard them first", out reason);
            if (untitled || testLeftover)
            {
                if (!s.WallSceneExists)
                    return Refuse("the wall's scene " + s.WallScenePath + " is missing", out reason);
                return PreflightStep.OpenWallScene;
            }
            if (s.ActiveSceneDirty)
                return Refuse("the scene " + s.ActiveScenePath + " has unsaved changes: save or discard them first", out reason);
            if (s.RigMarkers > 0)
                return Refuse("the POI Editor rig holds " + s.RigMarkers + " stand-in marker(s): save and clear the rig first", out reason);
            return PreflightStep.Ready;
        }

        // A Test Framework scene left by an aborted run (Assets/InitTestScene<ticks>.unity)
        public static bool IsInitTestScene(string path) =>
            path.Replace('\\', '/').StartsWith("Assets/InitTestScene", StringComparison.Ordinal) && path.EndsWith(".unity", StringComparison.Ordinal);

        private static PreflightStep Refuse(string why, out string reason)
        {
            reason = why;
            return PreflightStep.Refuse;
        }
    }
}
