using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    // What one UI cue plays now: its sound and its haptic, each gated.
    // What one UI cue plays now: its sound and its haptic, each gated by its own switches (the Lab's phone/feedback.js feedback).
    // A sound plays when the app's Sounds is on, the visitor's Sounds is on, the cue is on and its volume is above 0; a haptic when the
    // app's Haptics is on, the visitor's Vibration is on, the cue is on and its pattern is not None. The two never gate each other
    // (Soft oops has no haptic; a visitor may keep vibration with sound off). Reduce Motion keeps them. Pure.
    public static class UiCueRule
    {
        public const string Tap = "tap";
        public const string Open = "open";
        public const string Found = "found";
        public const string Reward = "collect";
        public const string SoftOops = "wrong";
        public const string PageTurn = "page";
        public const string Snapped = "snapped";
        public const string SnapHint = "snap_hint";
        public const string NoSound = "none";

        // The design system's cues, in the Editor's order (the Lab's six, then the two a piece placed on the wall plays: MD-124)
        public static readonly IReadOnlyList<string> Ids = new[] { Tap, Open, Found, Reward, SoftOops, PageTurn, Snapped, SnapHint };

        // Each cue's name and what plays it (the Editor's row title and its Played by line)
        public static readonly IReadOnlyDictionary<string, (string Name, string PlayedBy)> About = new Dictionary<string, (string, string)>
        {
            [Tap] = ("Tap", "every button and icon button of the phone"),
            [Open] = ("Open", "On tap opening on a place, a sheet, the card"),
            [Found] = ("Found", "a pin or a find on the wall"),
            [Reward] = ("Reward", "a stamp or a sticker earned"),
            [SoftOops] = ("Soft oops", "a wrong answer: a soft \"hmm\", never a buzzer"),
            [PageTurn] = ("Page turn", "an entry page, a card page"),
            [Snapped] = ("Snapped", "a piece snaps into its place on the wall"),
            [SnapHint] = ("Snap hint", "the guide's hint while placing a piece"),
        };

        // The haptic kinds by their stored name, in the Editor's order, with their names (the Lab's HAPS)
        public static readonly IReadOnlyList<(string Key, string Name)> HapticNames = new[]
        {
            ("none", "None"), ("selection", "Selection tick"), ("light", "Light"), ("medium", "Medium"), ("heavy", "Heavy"),
            ("success", "Success"), ("reward", "Reward (success twice)"), ("warning", "Warning"), ("double", "Double knock"), ("rumble", "Rumble"),
        };

        // The strengths by their stored name and their scale (the Lab's buzz: soft x0.6, strong x1.5)
        public static readonly IReadOnlyList<(string Key, string Name, float Level)> Strengths = new[]
        {
            ("soft", "Soft", 0.6f), ("medium", "Medium", 1f), ("strong", "Strong", 1.5f),
        };

        // Each pattern in ms, on and off in turn (the Lab's HAPMS): the Editor's line and a plugin's custom pattern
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

        // A stored haptic name as its kind; an unknown name plays nothing
        public static HapticKind KindOf(string hap) =>
            Enum.TryParse(hap ?? "", true, out HapticKind k) && Enum.IsDefined(typeof(HapticKind), k) ? k : HapticKind.None;

        // A stored strength's scale; an unknown one is Medium's
        public static float LevelOf(string strength)
        {
            foreach (var s in Strengths)
                if (s.Key == strength) return s.Level;
            return 1f;
        }

        // A pattern at a strength, each step rounded to a whole ms ("none" for None)
        public static int[] PatternMs(HapticKind kind, float level) =>
            PatternsMs.TryGetValue(kind, out var p) ? p.Select(x => (int)Math.Round(x * level)).ToArray() : Array.Empty<int>();

        // A pattern as the Editor writes it: "14 . 60 . 22 ms", or "none"
        public static string PatternLine(HapticKind kind, float level)
        {
            var p = PatternMs(kind, level);
            return p.Length == 0 ? "none" : string.Join(" . ", p) + " ms";
        }

        // The cue's entry: the settings' own, else the framework's default of that id (a design.json saved before a cue existed still plays it,
        // MD-384; nothing is written until the author edits it); null for an id that has neither
        public static UiCue Find(UiCueSettings settings, string id) =>
            settings?.cues?.FirstOrDefault(c => c.id == id) ?? (settings == null ? null : UiCue.Defaults().FirstOrDefault(c => c.id == id));

        // Whether the settings hold the cue's own entry (false: it reads the default)
        public static bool IsOwn(UiCueSettings settings, string id) => settings?.cues != null && settings.cues.Any(c => c.id == id);

        // What the cue plays now under the app's and the visitor's switches
        public static UiCuePlay Decide(UiCueSettings settings, string id, bool visitorSounds, bool visitorVibration)
        {
            var cue = Find(settings, id);
            if (cue == null || !cue.on) return new UiCuePlay(id, "", 0f, HapticKind.None, 0f);
            bool sound = settings.sound && visitorSounds && cue.vol > 0f && !string.IsNullOrEmpty(cue.snd) && cue.snd != NoSound;
            var kind = settings.haptics && visitorVibration ? KindOf(cue.hap) : HapticKind.None;
            return new UiCuePlay(id, sound ? cue.snd : "", sound ? Clamp01(settings.volume) * Clamp01(cue.vol) : 0f, kind,
                kind == HapticKind.None ? 0f : LevelOf(settings.haptics_strength));
        }

        // The same, the sound and haptic from the style's effect roles (UiEffects.Feedback): roleSound = the role's clip ("" or null:
        // the cue's own), roleHaptic = the role's kind (null: the cue's own); the cue's switches, volume and strength still decide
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

    // One cue resolved: the sound to play (its id; "" = none) at a volume, and the haptic at a level (None = none)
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
