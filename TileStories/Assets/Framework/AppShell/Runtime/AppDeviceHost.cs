using UnityEngine;
using TileStories.Services;

namespace TileStories.AppShell
{
    // The phone's tier measured from real frame timings on the app's object.
    // The phone's tier measured on the boot's app object: the hint at start, then each frame's CPU work time from FrameTimingManager.
    // On the boot's app object (as AppNetworkHost): at start the hint (SystemInfo.systemMemorySize; the GPU class "" until a lookup
    // exists) begins AppDevice's warm-up; each frame captures the frame timings (Player Settings > Frame Timing Stats on) and hands the
    // CPU frame time (the frame's work, never the vsync interval: the app sets no targetFrameRate and Android's default 30 fps would read
    // every phone as Low). The Editor (its frames are its own) and a phone without timings give none: the warm-up keeps too few frames and the
    // hint decides.
    public sealed class AppDeviceHost : MonoBehaviour
    {
        private readonly FrameTiming[] _timings = new FrameTiming[1];

        private void Start()
        {
            // - the heat warning through Adaptive Performance (None without an active provider)
            AppDevice.Thermal = new AdaptivePerformanceThermal();
            AppDevice.Begin(new DeviceHint(SystemInfo.systemMemorySize, ""));
        }

        private void Update() => AppDevice.Frame(FrameMs(_timings), Time.unscaledDeltaTime);

        // This frame's CPU work time in ms (null: none; the Editor never hands one: its frames are the Editor's, not a phone's)
        public static double? FrameMs(FrameTiming[] buffer)
        {
            if (Application.isEditor) return null;
            FrameTimingManager.CaptureFrameTimings();
            return FrameTimingManager.GetLatestTimings(1, buffer) > 0 && buffer[0].cpuFrameTime > 0 ? buffer[0].cpuFrameTime : (double?)null;
        }
    }
}
