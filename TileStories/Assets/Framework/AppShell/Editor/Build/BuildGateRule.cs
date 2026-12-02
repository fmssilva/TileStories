using System.Collections.Generic;

namespace TileStories.Editor
{
    // Pure: the build and Play gates' one policy and the reasons a stopped build gives.
    // What a developer-only switch ON does, and the reason lines of a stopped build or Play.
    // The question itself goes through EditorDecision (attended: the dialog; unattended: its safe default, Cancel), so a gate
    // never clears the rig or ships editor content by itself.
    internal enum BuildGateStep
    {
        Pass,
        Warn,
        Ask,
    }

    internal static class BuildGateRule
    {
        // Unity's command line: build on with a warning while a developer-only switch is ON (batch only; an open Editor asks)
        public const string AllowDevSwitchesArgument = "-allowDevSwitches";

        // The dev-switch gate: nothing ON -> pass; the argument -> warn and pass; else ask (Cancel fails the build)
        public static BuildGateStep DevSwitches(int switchesOn, bool allowDevSwitches)
        {
            if (switchesOn <= 0) return BuildGateStep.Pass;
            return allowDevSwitches ? BuildGateStep.Warn : BuildGateStep.Ask;
        }

        // The failed build's reason when a developer-only switch is ON, naming each
        public static string DevSwitchFailure(IReadOnlyList<string> findings) =>
            "[DevFeatureBuildCheck] Build stopped: a developer-only switch is ON: " + string.Join(" | ", findings)
            + ". Switch it off, or build from the command line with " + AllowDevSwitchesArgument + ".";

        // The failed build's reason when the rig holds stand-in markers
        public static string StandInFailure(int markers) =>
            "[POIEditorRigBuildCheck] Build stopped: the scene holds " + markers + " POI Editor stand-in marker(s). "
            + "In the POI Editor press Save All to JSON, then Clear Rig, and build again.";

        // The error line when an unattended Play is stopped by the stand-ins
        public static string PlayStopped(int markers) =>
            "[POIEditorRigSafetyCheck] Play not entered: the scene holds " + markers + " POI Editor stand-in marker(s) and an unattended run "
            + "answers Cancel. Save and clear the rig first (EditorAutomation.Preflight() names it).";
    }
}
