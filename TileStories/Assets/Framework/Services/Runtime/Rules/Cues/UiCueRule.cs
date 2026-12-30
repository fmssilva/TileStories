// What one UI cue plays now: its sound and haptic, each gated.
// The cue ids in the Editor's order (Ids, About), the haptic names and strengths, a cue's pattern; Decide gates the author's cue by the visitor's sound and vibration.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    public static class UiCueRule
    {
        public const string Tap = "tap";
        public const string Select = "select";
        public const string Open = "open";
        public const string Found = "found";
        public const string Reward = "collect";
        public const string SoftOops = "wrong";
        public const string PageTurn = "page";
        public const string Snapped = "snapped";
        public const string SnapHint = "snap_hint";
        public const string WallFound = "wall_found";
        public const string Quake = "quake";
        public const string NoSound = "none";
        public const int SliderSteps = 10;

        public static int SliderStep(float value) => (int)Math.Floor(Math.Max(0f, Math.Min(1f, value)) * SliderSteps + 1e-4f);

        public static readonly IReadOnlyList<string> Ids = new[] { Tap, Select, Open, Found, Reward, SoftOops, PageTurn, Snapped, SnapHint, WallFound, Quake };

        public static readonly IReadOnlyDictionary<string, (string Name, string PlayedBy)> About = new Dictionary<string, (string, string)>
        {
            [Tap] = ("Tap", "every button and icon button of the phone"),
            [Select] = ("Selection tick", "a switch, a segmented control, a choice, a slider step"),
            [Open] = ("Open", "On tap opening on a place, a sheet, the card"),
            [Found] = ("Found", "a pin or a find on the wall"),
            [Reward] = ("Reward", "a stamp or a sticker earned"),
            [SoftOops] = ("Soft oops", "a wrong answer: a soft \"hmm\", never a buzzer"),
            [PageTurn] = ("Page turn", "an entry page, a card page"),
            [Snapped] = ("Snapped", "a piece snaps into its place on the wall"),
            [SnapHint] = ("Snap hint", "the guide's hint while placing a piece"),
            [WallFound] = ("Wall found", "the wall found again after a real loss"),
            [Quake] = ("Quake", "Wall Life's earthquake on the wall: a low rumble"),
        };

        public static readonly IReadOnlyList<(string Key, string Name)> HapticNames = new[]
        {
            ("none", "None"), ("selection", "Selection tick"), ("light", "Light"), ("medium", "Medium"), ("heavy", "Heavy"),
            ("success", "Success"), ("reward", "Reward (success twice)"), ("warning", "Warning"), ("double", "Double knock"), ("rumble", "Rumble"),
        };

        public static readonly IReadOnlyList<(string Key, string Name, float Level)> Strengths = new[]
        {
            ("soft", "Soft", 0.6f), ("medium", "Medium", 1f), ("strong", "Strong", 1.5f),
        };

        private static readonly IReadOnlyDictionary<HapticKind, int[]> PatternsMs = new Dictionary<HapticKind, int[]>
        {
            [HapticKind.Selection] = new[] { 8 },
            [HapticKind.Light] = new[] { 12 },
            [HapticKind.Medium] = new[] { 22 },
            [HapticKind.Heavy] = new[] { 40 },
            [HapticKind.Success] = new[] { 14, 60, 22 },
            [HapticKind.Reward] = new[] { 14, 60, 22, 90, 14, 60, 22 },
            [HapticKind.Warning] = new[] { 30, 50, 30 },
            [HapticKind.Double] = new[] { 14, 90, 14 },
            [HapticKind.Rumble] = new[] { 36, 40, 24 },
        };

        public static HapticKind KindOf(string hap) =>
            Enum.TryParse(hap ?? "", true, out HapticKind k) && Enum.IsDefined(typeof(HapticKind), k) ? k : HapticKind.None;

        public static float LevelOf(string strength)
        {
            foreach (var s in Strengths)
                if (s.Key == strength) return s.Level;
            return 1f;
        }

        public static int[] PatternMs(HapticKind kind, float level) =>
            PatternsMs.TryGetValue(kind, out var p) ? p.Select(x => (int)Math.Round(x * level)).ToArray() : Array.Empty<int>();

        public static string PatternLine(HapticKind kind, float level)
        {
            var p = PatternMs(kind, level);
            return p.Length == 0 ? "none" : string.Join(" . ", p) + " ms";
        }

        public static UiCue Find(UiCueSettings settings, string id) =>
            settings?.cues?.FirstOrDefault(c => c.id == id) ?? (settings == null ? null : UiCue.Defaults().FirstOrDefault(c => c.id == id));

        public static bool IsOwn(UiCueSettings settings, string id) => settings?.cues != null && settings.cues.Any(c => c.id == id);

        public static UiCuePlay Decide(UiCueSettings settings, string id, bool visitorSounds, bool visitorVibration)
        {
            var cue = Find(settings, id);
            if (cue == null || !cue.on) return new UiCuePlay(id, "", 0f, HapticKind.None, 0f);
            bool sound = settings.sound && visitorSounds && cue.vol > 0f && !string.IsNullOrEmpty(cue.snd) && cue.snd != NoSound;
            var kind = settings.haptics && visitorVibration ? KindOf(cue.hap) : HapticKind.None;
            return new UiCuePlay(id, sound ? cue.snd : "", sound ? Clamp01(settings.volume) * Clamp01(cue.vol) : 0f, kind,
                kind == HapticKind.None ? 0f : LevelOf(settings.haptics_strength));
        }

        public static UiCuePlay Decide(UiCueSettings settings, string id, bool visitorSounds, bool visitorVibration, string roleSound,
            HapticKind? roleHaptic)
        {
            var play = Decide(settings, id, visitorSounds, visitorVibration);
            string sound = play.Sound != "" && !string.IsNullOrEmpty(roleSound) ? roleSound : play.Sound;
            var haptic = play.Haptic != HapticKind.None && roleHaptic.HasValue ? roleHaptic.Value : play.Haptic;
            return new UiCuePlay(play.Cue, sound, play.Volume, haptic, haptic == HapticKind.None ? 0f : play.Level);
        }

        private static float Clamp01(float v) => v < 0f ? 0f : v > 1f ? 1f : v;
    }

    public readonly struct UiCuePlay
    {
        public readonly string Cue;
        public readonly string Sound;
        public readonly float Volume;
        public readonly HapticKind Haptic;
        public readonly float Level;

        public UiCuePlay(string cue, string sound, float volume, HapticKind haptic, float level)
        {
            Cue = cue;
            Sound = sound;
            Volume = volume;
            Haptic = haptic;
            Level = level;
        }

        public bool Silent => Sound == "" && Haptic == HapticKind.None;
    }
}
