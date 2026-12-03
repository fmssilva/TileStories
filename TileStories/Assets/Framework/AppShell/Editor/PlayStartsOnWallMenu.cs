using UnityEditor;
using TileStories.AppShell;

namespace TileStories.Editor
{
    // The Dev menu tick that makes the Editor's Play Mode skip Start.
    // TileStories > Dev > Play starts on the wall: the Editor's Play Mode skips Start (the launch preset Wall).
    // Unticked (the default) Play Mode opens as the app does: Start, then the wall. Ticked, or during a test run (every run begins
    // on the wall: an entry fixture sets the real launch itself), Play Mode opens straight on the wall and writes no launch memory.
    [InitializeOnLoad]
    internal static class PlayStartsOnWallMenu
    {
        private const string MenuPath = "TileStories/Dev/Play starts on the wall";
        private const string PrefKey = "TileStories.Dev.PlayStartsOnWall";

        static PlayStartsOnWallMenu()
        {
            EditorApplication.playModeStateChanged -= OnPlayMode;
            EditorApplication.playModeStateChanged += OnPlayMode;
        }

        internal static bool Ticked
        {
            get => EditorPrefs.GetBool(PrefKey, false);
            set => EditorPrefs.SetBool(PrefKey, value);
        }

        [MenuItem(MenuPath)]
        private static void Toggle() => Ticked = !Ticked;

        [MenuItem(MenuPath, true)]
        private static bool Show()
        {
            Menu.SetChecked(MenuPath, Ticked);
            return true;
        }

        // Entering Play Mode: the preset for this session
        private static void OnPlayMode(PlayModeStateChange change)
        {
            if (change != PlayModeStateChange.ExitingEditMode) return;
            AppLaunch.Preset = Ticked || EditorAutomation.TestRunArmed ? LaunchPreset.Wall : LaunchPreset.Real;
        }
    }
}
