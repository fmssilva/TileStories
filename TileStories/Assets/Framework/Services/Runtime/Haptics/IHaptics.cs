using System.Collections.Generic;

namespace TileStories.Services
{
    // The haptic patterns a cue can play (the Lab's HAPS): a selection tick, three impacts, success, reward (success twice), a
    // warning, the mascot's double knock, a rumble
    public enum HapticKind
    {
        None,
        Selection,
        Light,
        Medium,
        Heavy,
        Success,
        Reward,
        Warning,
        Double,
        Rumble,
    }

    // The phone's vibration motor, the one seam between the app and a haptics plugin.
    // The device build plugs Nice Vibrations in (AppShell's NiceVibrationsHaptics); the Editor and every test keep NullHaptics, which
    // only remembers what it was asked to play. level scales the pattern (the author's strength: 0.6, 1, 1.5).
    public interface IHaptics
    {
        // Whether this device can vibrate at all (the Editor's null port: false)
        bool Supported { get; }

        // Play one pattern now at a strength
        void Play(HapticKind kind, float level);
    }

    // The haptics port that plays nothing: the Editor's and the tests'. It keeps what it was asked, so a test can assert the cue's haptic
    public sealed class NullHaptics : IHaptics
    {
        public readonly List<(HapticKind Kind, float Level)> Played = new List<(HapticKind, float)>();

        public bool Supported => false;

        public void Play(HapticKind kind, float level) => Played.Add((kind, level));
    }
}
