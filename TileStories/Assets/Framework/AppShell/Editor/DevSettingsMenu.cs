using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.DevTools;

namespace TileStories.Editor
{
    // TileStories > Dev > Developer settings (Play Mode): the device's developer settings in the Editor's Play Mode.
    // On a device the frame-time read-out starts by itself and a tap on it opens the settings; in the Editor nothing starts it, so
    // this mounts the same read-out on the scene's panel and opens the settings: the Study section can be seen and pressed
    // without the tablet. Play Mode only; nothing is added to the scene's file.
    internal static class DevSettingsMenu
    {
        private const string MenuPath = "TileStories/Dev/Developer settings (Play Mode)";
        private const string HostName = "DevDeviceTools";

        [MenuItem(MenuPath)]
        private static void Open() => OpenInPlayMode();

        [MenuItem(MenuPath, true)]
        private static bool CanOpen() => Application.isPlaying;

        // Mount the read-out on the scene's panel (once) and open its settings; null when the scene has no UI document
        internal static FrameTimeReadout OpenInPlayMode()
        {
            var readout = Object.FindAnyObjectByType<FrameTimeReadout>();
            if (readout == null)
            {
                var any = Object.FindAnyObjectByType<UIDocument>();
                if (any == null || any.panelSettings == null)
                {
                    Debug.LogWarning("[Dev] this scene has no UI document: the developer settings have no panel to show on");
                    return null;
                }
                readout = new GameObject(HostName).AddComponent<FrameTimeReadout>();
                readout.Mount(any.panelSettings);
            }
            if (readout.Settings != null && readout.Settings.style.display == DisplayStyle.None) readout.ToggleSettings();
            return readout;
        }
    }
}
