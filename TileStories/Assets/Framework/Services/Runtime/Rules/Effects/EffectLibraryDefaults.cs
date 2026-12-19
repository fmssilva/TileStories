using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    // The Framework's Effects library: the nine shared presets plus V7e's presets and defaults.
    // The nine shared presets are the Lab's MOTION_PRESETS (services/motion.js, round L1b: final); EnterExitPresetRule reads them
    // from here. Every other preset, sound and haptic and both styles' defaults are the V7e mockup's (1.2.7 prints), marked
    public static class EffectLibraryDefaults
    {
        public const string Glass = "glass";
        public const string Balloons = "balloons";
        public const string CelebrateOff = "celebrate_off";

        public static readonly EffectLibrary Shared = Build();

        public static EffectLibrary Build() => new EffectLibrary(Motion(), Sound(), Haptic(), Defaults());

        public static EffectLibrary WithStyles(EffectLibrary library, IEnumerable<(string Style, string Role, string Preset)> picks)
        {
            var styles = new Dictionary<string, Dictionary<string, string>>();
            foreach (var kv in library.Defaults) styles[kv.Key] = new Dictionary<string, string>(kv.Value.ToDictionary(r => r.Key, r => r.Value));
            foreach (var (style, role, preset) in picks ?? Enumerable.Empty<(string, string, string)>())
            {
                if (string.IsNullOrEmpty(style) || string.IsNullOrEmpty(role) || string.IsNullOrEmpty(preset)) continue;
                if (!styles.TryGetValue(style, out var roles))
                    styles[style] = roles = new Dictionary<string, string>(styles.TryGetValue(Glass, out var g) ? g : new Dictionary<string, string>());
                roles[role] = preset;
            }
            var defaults = styles.ToDictionary(kv => kv.Key, kv => (IReadOnlyDictionary<string, string>)kv.Value);
            return new EffectLibrary(library.Motion, library.Sound, library.Haptic, defaults);
        }

        private const string Standard = "standard";
        private const string EnteringEase = "emphasized-decelerate";
        private const string LeavingEase = "emphasized-accelerate";
        private const string Springy = "spring(0.35)";

        private static MotionKeyframe K(double at, double opacity = 1, double x = 0, double y = 0, double scaleX = 1, double scaleY = double.NaN,
            double rotateDeg = 0) => new MotionKeyframe(at, opacity, x, y, scaleX, scaleY, rotateDeg);

        private static MotionKeyframe[] Ks(params MotionKeyframe[] k) => k;

        private static IReadOnlyList<MotionPreset> Motion()
        {
            const string entrance = "entrance";
            return new[]
            {
                new MotionPreset("rise", "Rise", MotionFamily.Enter, entrance, Ks(K(0, 0, y: 1), K(1)), "--ts-duration-slow", "--ts-ease",
                    distanceToken: "--ts-space-3", shape: new EnterExitShape(PresetMove.Rise)),
                new MotionPreset("pop", "Pop", MotionFamily.Enter, entrance, Ks(K(0, 0, scaleX: 0.92), K(1)), "--ts-duration-pop", "--ts-ease-emphasis",
                    staggerToken: "--ts-stagger", shape: new EnterExitShape(PresetMove.Scale, 0.92)),
                new MotionPreset("fade", "Fade", MotionFamily.Enter, entrance, Ks(K(0, 0), K(1)), "--ts-duration", "--ts-ease",
                    shape: new EnterExitShape(PresetMove.None)),
                new MotionPreset("grow", "Grow from its anchor", MotionFamily.Enter, entrance, Ks(K(0, 0, scaleX: 0.6), K(1)), "--ts-duration-slow",
                    "--ts-ease-emphasis", atAnchor: true, shape: new EnterExitShape(PresetMove.Scale, 0.6)),
                new MotionPreset("reveal", "Reveal", MotionFamily.Enter, entrance, Ks(K(0, 0, y: 1), K(1)), "--ts-duration-reveal",
                    "--ts-ease-emphasis-out", unit: MoveUnit.Element, shape: new EnterExitShape(PresetMove.Reveal)),
                new MotionPreset("drop", "Drop in", MotionFamily.Enter, entrance, Ks(K(0, 0, y: -1), K(1)), "--ts-duration-slower", "--ts-ease-land",
                    distanceToken: "--ts-space-6", shape: new EnterExitShape(PresetMove.Drop)),
                new MotionPreset("slide", "Slide from its edge", MotionFamily.Enter, entrance, Ks(K(0, 0, y: -1), K(1)), "--ts-duration", "--ts-ease",
                    distanceToken: "--ts-space-3", shape: new EnterExitShape(PresetMove.Slide)),
                new MotionPreset("side", "Alternate sides", MotionFamily.Enter, entrance, Ks(K(0, 0, x: -1, rotateDeg: -1), K(1)), "--ts-duration-slow",
                    "--ts-ease-emphasis-out", distanceToken: "--ts-space-6", tiltToken: "--ts-tilt", alternates: true,
                    shape: new EnterExitShape(PresetMove.Side)),
                new MotionPreset("exit_fade", "Exit fade", MotionFamily.Exit, entrance, Ks(K(0), K(1, 0)), "--ts-duration-exit", "--ts-ease-exit",
                    shape: new EnterExitShape(PresetMove.None)),

                new MotionPreset("bounce_in", "Bounce in", MotionFamily.Enter, entrance, Ks(K(0, 0, scaleX: 0.6), K(0.25, 1, scaleX: 0.7), K(1)),
                    "--ts-duration-reveal", Springy, provisional: true),
                new MotionPreset("bounce_anchor", "Bounce from its anchor", MotionFamily.Enter, entrance,
                    Ks(K(0, 0, scaleX: 0.6), K(0.25, 1, scaleX: 0.7), K(1)), "--ts-duration-reveal", Springy, atAnchor: true, provisional: true),
                new MotionPreset("shrink_away", "Shrink away", MotionFamily.Exit, entrance, Ks(K(0), K(1, 0, scaleX: 0.9)), "--ts-duration-exit",
                    LeavingEase, provisional: true),
                new MotionPreset("dim_shrink", "Dim and shrink", MotionFamily.Press, "feedback", Ks(K(0), K(0.3, 0.92, scaleX: 0.95), K(1)),
                    "--ts-duration-release", EnteringEase, provisional: true),
                new MotionPreset("lip_down", "Lip down", MotionFamily.Press, "feedback", Ks(K(0), K(0.3, y: 1), K(1)), "--ts-duration-release",
                    Standard, distanceToken: "--ts-lip-m", provisional: true),
                new MotionPreset("squash", "Squash", MotionFamily.Press, "feedback", Ks(K(0), K(0.3, scaleX: 1.04, scaleY: 0.94), K(1)),
                    "--ts-duration-release", Standard, provisional: true),
                new MotionPreset("shine", "Shine", MotionFamily.Attention, "cue", Ks(K(0), K(0.5, scaleX: 1.03), K(1)), "--ts-duration-pulse",
                    "--ts-ease-in-out", provisional: true),
                new MotionPreset("wiggle", "Wiggle", MotionFamily.Attention, "cue",
                    Ks(K(0), K(0.2, rotateDeg: 3), K(0.4, rotateDeg: -3), K(0.6, rotateDeg: 3), K(0.8, rotateDeg: -3), K(1)), "--ts-duration-slower",
                    "--ts-ease-in-out", provisional: true),
                new MotionPreset("zoom_preview", "Zoom from its preview", MotionFamily.Page, "transition", null, "--ts-duration-page-open", "--ts-ease"),
                new MotionPreset("pop_page", "Pop page", MotionFamily.Page, "transition", null, "--ts-duration-page-open", "--ts-ease", factor: 0.03,
                    provisional: true),
                new MotionPreset("swipe", "Swipe", MotionFamily.Carousel, "transition", null, "--ts-duration-slow", Standard, provisional: true),
                new MotionPreset("card_deck", "Card deck", MotionFamily.Carousel, "transition", null, "--ts-duration-slow", Standard,
                    provisional: true),
                new MotionPreset("cross_fade", "Cross-fade", MotionFamily.Carousel, "transition", null, "--ts-duration", Standard,
                    provisional: true),
                new MotionPreset("parallax", "Parallax 0.18", MotionFamily.Parallax, "scroll effect", null, "", "", factor: 0.18),
                new MotionPreset("parallax_soft", "Parallax soft 0.10", MotionFamily.Parallax, "scroll effect", null, "", "", factor: 0.10,
                    provisional: true),
                new MotionPreset(ConfettiRule.GoldSeal, "Gold seal", MotionFamily.Celebrate, "feedback", null, "", ""),
                new MotionPreset(ConfettiRule.ConfettiPop, "Confetti pop", MotionFamily.Celebrate, "feedback", null, "", ""),
                new MotionPreset(CelebrateOff, "Off", MotionFamily.Celebrate, "feedback", null, "", ""),
            };
        }

        private static IReadOnlyList<SoundPreset> Sound() => new[]
        {
            new SoundPreset("tick", "Tick", "tick"),
            new SoundPreset("pop", "Pop", "", provisional: true),
            new SoundPreset("open", "Open", "open"),
            new SoundPreset("boop", "Boop", "", provisional: true),
            new SoundPreset("page", "Page turn", "page"),
            new SoundPreset("found", "Found", "found"),
            new SoundPreset("reward_chime", "Reward chime", "reward"),
            new SoundPreset("hmm", "Hmm (soft oops)", "hmm"),
        };

        private static IReadOnlyList<HapticPreset> Haptic() => new[]
        {
            new HapticPreset("selection_tick", "Selection tick", HapticKind.Selection),
            new HapticPreset("light", "Light", HapticKind.Light),
            new HapticPreset("medium", "Medium", HapticKind.Medium),
            new HapticPreset("heavy", "Heavy", HapticKind.Heavy),
            new HapticPreset("success", "Success", HapticKind.Success),
            new HapticPreset("reward", "Reward", HapticKind.Reward),
            new HapticPreset("warning", "Warning", HapticKind.Warning),
            new HapticPreset("double_knock", "Double knock", HapticKind.Double),
            new HapticPreset("rumble", "Rumble", HapticKind.Rumble),
        };

        private static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> Defaults() =>
            new Dictionary<string, IReadOnlyDictionary<string, string>>
            {
                [Glass] = new Dictionary<string, string>
                {
                    [EffectRoles.EnterContent] = "rise", [EffectRoles.EnterPanel] = "grow", [EffectRoles.EnterList] = "rise",
                    [EffectRoles.Exit] = "exit_fade", [EffectRoles.Press] = "dim_shrink", [EffectRoles.Attention] = "shine",
                    [EffectRoles.Page] = "zoom_preview", [EffectRoles.CarouselTurn] = "swipe", [EffectRoles.Parallax] = "parallax",
                    [EffectRoles.Celebrate] = ConfettiRule.GoldSeal,
                    [EffectRoles.TapSound] = "tick", [EffectRoles.OpenSound] = "open", [EffectRoles.SuccessSound] = "found",
                    [EffectRoles.PressHaptic] = "selection_tick", [EffectRoles.SuccessHaptic] = "success",
                },
                [Balloons] = new Dictionary<string, string>
                {
                    [EffectRoles.EnterContent] = "bounce_in", [EffectRoles.EnterPanel] = "bounce_anchor", [EffectRoles.EnterList] = "side",
                    [EffectRoles.Exit] = "shrink_away", [EffectRoles.Press] = "lip_down", [EffectRoles.Attention] = "wiggle",
                    [EffectRoles.Page] = "pop_page", [EffectRoles.CarouselTurn] = "card_deck", [EffectRoles.Parallax] = "parallax_soft",
                    [EffectRoles.Celebrate] = ConfettiRule.ConfettiPop,
                    [EffectRoles.TapSound] = "pop", [EffectRoles.OpenSound] = "boop", [EffectRoles.SuccessSound] = "reward_chime",
                    [EffectRoles.PressHaptic] = "light", [EffectRoles.SuccessHaptic] = "reward",
                },
            };
    }
}
