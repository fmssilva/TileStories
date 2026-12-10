using System;
using System.Collections.Generic;

namespace TileStories.Services
{
    // The voice's level, 0..1 (DC-108), pure: the RMS of what the clip plays now (AudioSource.GetOutputData, a 256-sample window) →
    // a loudness above the noise floor (the Lab's mascot/mouth.js: (rms - 0.012) × 7, capped), × 1.4 like the Lab's voiceLevel, then
    // followed in time: up in ~40 ms (attack), down in ~160 ms (release), so the glow and the face breathe with the words without
    // flicker. Readers: IAudioOutput.Level (UnityAudioOutput), then the Avatar button and the Live panels' glow.
    public static class VoiceLevelRule
    {
        // The samples read per frame
        public const int Window = 256;
        // Below this RMS it is silence (the clip's own noise)
        public const float NoiseFloor = 0.012f;
        // The loudness slope over the floor (a spoken line's RMS ~0.05-0.2 fills most of the range)
        public const float Slope = 7f;
        // The Lab's gain on a recorded line's level
        public const float Gain = 1.4f;
        // Time constants: the level rises fast and falls slower
        public const float AttackS = 0.04f;
        public const float ReleaseS = 0.16f;

        // The RMS of `samples` (0 for none)
        public static float Rms(IReadOnlyList<float> samples)
        {
            if (samples == null || samples.Count == 0) return 0f;
            double sum = 0d;
            for (int i = 0; i < samples.Count; i++) sum += samples[i] * samples[i];
            return (float)Math.Sqrt(sum / samples.Count);
        }

        // The level an RMS asks for, 0..1
        public static float Target(float rms)
        {
            float loud = Clamp01((rms - NoiseFloor) * Slope);
            return Math.Min(1f, loud * Gain);
        }

        // The level `dt` seconds after `current`, following `target` (attack when rising, release when falling)
        public static float Follow(float current, float target, float dt)
        {
            if (dt <= 0f) return current;
            float tau = target > current ? AttackS : ReleaseS;
            float k = 1f - (float)Math.Exp(-dt / tau);
            return current + (target - current) * k;
        }

        private static float Clamp01(float v) => v < 0f ? 0f : v > 1f ? 1f : v;
    }
}
