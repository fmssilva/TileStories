using UnityEngine;

namespace TileStories.DevTools
{
    // Starts the development build's device tools once per process, after the first scene loads: the frame-time read-out and,
    // through it, the developer settings. A device only: the Editor's Play Mode and the test runs stay clean (TileStories.DevTools
    // compiles only into the Editor and development builds, so a release build never has it).
    public static class DeviceDevBoot
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void StartOnDevice()
        {
            if (Application.isEditor) return;
            var host = new GameObject("DevDeviceTools");
            Object.DontDestroyOnLoad(host);
            host.AddComponent<FrameTimeReadout>();
        }
    }
}
