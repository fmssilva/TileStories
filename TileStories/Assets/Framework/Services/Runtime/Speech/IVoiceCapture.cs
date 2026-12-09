// The microphone's port for a recorded message: begin, pause, resume, end; its level now.
using System;
using UnityEngine;

namespace TileStories.Services
{
    // The one seam between the Voice recorder (TsVoiceRecorder) and a sound source. The recorder decides when (VoiceRecorderRule); the
    // capture only takes sound. A real microphone capture joins with Ask (M15: it adds the phone's microphone permission); until then
    // PatternVoiceCapture stands in: no sound, its level a voice-like pattern.
    public interface IVoiceCapture
    {
        void Begin();
        void Pause();
        void Resume();
        // Ends the take: the sound when kept (null when dropped or when the capture records none)
        AudioClip End(bool keep);
        // The sound's level now, 0..1
        float Level { get; }
    }

    // One recorded message as the recorder hands it on: its length, its levels as drawn (for a wave), its sound (null without a microphone)
    public sealed class VoiceTake
    {
        public VoiceTake(float seconds, float[] levels, AudioClip clip)
        {
            Seconds = seconds;
            Levels = levels ?? Array.Empty<float>();
            Clip = clip;
        }

        public float Seconds { get; }
        public float[] Levels { get; }
        public AudioClip Clip { get; }
    }

    // The stand-in capture: no sound; while taking, its level is the given pattern at the clock's time (the recorder passes the voice
    // wave's own), still at 0 while paused or ended
    public sealed class PatternVoiceCapture : IVoiceCapture
    {
        private readonly Func<float, float> _pattern;
        private readonly Func<float> _clock;
        private bool _taking;

        public PatternVoiceCapture(Func<float, float> pattern, Func<float> clock)
        {
            _pattern = pattern;
            _clock = clock;
        }

        public void Begin() => _taking = true;
        public void Pause() => _taking = false;
        public void Resume() => _taking = true;

        public AudioClip End(bool keep)
        {
            _taking = false;
            return null;
        }

        public float Level => _taking ? Mathf.Clamp01(_pattern(_clock())) : 0f;
    }
}
