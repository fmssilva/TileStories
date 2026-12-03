using System;
using System.Collections.Generic;

namespace TileStories.Services
{
    // The phone's tier for the whole app.
    // The phone's tier for the whole app: the hint at start, the warm-up's measure, the live step.
    // The phone's tier (DeviceTierRule), one scale the app's media, packs and effects read (AppDevice.Tier, never measured again by a
    // domain). Begin takes the phone's hint (its memory, its GPU class: "" until a lookup exists); each frame hands its work time (the
    // CPU frame time of FrameTimingManager, null when the phone gives none) and its seconds: the warm-up collects them for
    // DeviceTierPolicy.warmup_s, then AfterWarmup decides (the measure wins; too few frames, the hint stays), then Step follows High's
    // headroom (the frame guard's steps are M3's: 0 until then) and the thermal warning (Thermal: null until Adaptive Performance runs).
    // Plain C#: AppShell's AppDeviceHost feeds it from the boot's app object; a test feeds planted frames.
    public static class AppDevice
    {
        private static DeviceTierPolicy _policy = new DeviceTierPolicy();
        private static DeviceHint _hint;
        private static readonly List<double> _warmup = new List<double>();
        private static double _warmS;

        // The tier now (Mid before Begin)
        public static DeviceTierState State { get; private set; } = new DeviceTierState(DeviceTier.Mid, false);

        public static DeviceTier Tier => State.Tier;

        // The warm-up is still collecting frames
        public static bool Warming { get; private set; }

        // The warm-up's median frame time in ms (0: none measured)
        public static double WarmupMedianMs { get; private set; }

        // How many frames the warm-up kept
        public static int WarmupFrames { get; private set; }

        // The phone's hint (its memory in MB)
        public static DeviceHint Hint => _hint;

        // The thermal port (null: none, read as no warning)
        public static IThermalState Thermal;

        // One per change of the tier or of how it was found
        public static event Action Changed;

        // Start: the hint's tier while the warm-up runs (policy null: the kit's defaults, until M3's EffectPolicy holds the tiers)
        public static void Begin(DeviceHint hint, DeviceTierPolicy policy = null)
        {
            _policy = policy ?? new DeviceTierPolicy();
            _hint = hint;
            _warmup.Clear();
            _warmS = 0;
            WarmupMedianMs = 0;
            WarmupFrames = 0;
            Warming = true;
            Set(DeviceTierRule.Start(hint, _policy));
        }

        // One frame: its work time in ms (null: the phone gave none) and its unscaled seconds
        public static void Frame(double? frameMs, double dtS)
        {
            if (Warming)
            {
                if (frameMs.HasValue && frameMs.Value > 0) _warmup.Add(frameMs.Value);
                _warmS += dtS;
                if (_warmS >= _policy.warmup_s) EndWarmup();
                return;
            }
            if (frameMs.HasValue && frameMs.Value > 0)
                Set(DeviceTierRule.Step(State, frameMs.Value, dtS, DeviceTierRule.Warning(Thermal), 0, _policy));
        }

        // The warm-up ends now: the frames kept decide, or the hint stays
        public static void EndWarmup()
        {
            Warming = false;
            WarmupFrames = _warmup.Count;
            WarmupMedianMs = _warmup.Count > 0 ? DeviceTierRule.Median(_warmup) : 0;
            Set(DeviceTierRule.AfterWarmup(_hint, _warmup, _policy));
            _warmup.Clear();
        }

        private static void Set(DeviceTierState next)
        {
            bool told = next.Tier != State.Tier || next.Measured != State.Measured || next.LoopBonus != State.LoopBonus;
            State = next;
            if (told) Changed?.Invoke();
        }

        // Back to a fresh domain (StaticState.ResetAll)
        public static void ResetStaticState()
        {
            _policy = new DeviceTierPolicy();
            _hint = default;
            _warmup.Clear();
            _warmS = 0;
            State = new DeviceTierState(DeviceTier.Mid, false);
            Warming = false;
            WarmupMedianMs = 0;
            WarmupFrames = 0;
            Thermal = null;
            Changed = null;
        }
    }
}
