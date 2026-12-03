using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    // The shared enter and exit presets and how each plays now (M2 step 0 #5; decision 4; UiMotion.Enter / Exit read it). It never
    // decides what "reduced" means: MotionRule.Of(the preset's kind) does, and the look's own gate (EffectGateRule) may only ask for
    // something quieter.
    //   - Play (Follow, and Calm: an entrance is not a loop, so it plays) -> the preset: its move, its duration and easing tokens, a
    //     row's stagger;
    //   - Fade (Reduced, Under Reduce Motion = Fades) -> opacity only, --ts-duration-fade, linear, no stagger, nothing travels;
    //   - Cut (Reduced, Cuts) -> at its end state at once;
    //   - Still / Off (the look's still form) -> shown at once, no transition.
    // Values are read from the resolved theme by token name, so the knobs, the text step and Reduced's sets reach them. Pure.
    public static class EnterExitPresetRule
    {
        public const string FadeDuration = "--ts-duration-fade";
        // A row's stagger stops growing at its sixth item (the Lab's min(--i, 6))
        public const int StaggerCap = 6;

        // The nine presets, the Lab's MOTION_PRESETS (services/motion.js, round L1b: final). Premium never overshoots: its emphasis,
        // wobble and landing curves are ease-out-circ; Calm's are ease-out-cubic; Playful keeps out-back (Pop, Grow) and the bounce (Drop).
        public static readonly IReadOnlyList<EnterExitPreset> Presets = new[]
        {
            new EnterExitPreset("rise", "Rise", false, PresetMove.Rise, "--ts-space-3", 1, "--ts-duration-slow", "--ts-ease"),
            new EnterExitPreset("pop", "Pop", false, PresetMove.Scale, "", 0.92, "--ts-duration-pop", "--ts-ease-emphasis", "--ts-stagger"),
            new EnterExitPreset("fade", "Fade", false, PresetMove.None, "", 1, "--ts-duration", "--ts-ease"),
            new EnterExitPreset("grow", "Grow from its anchor", false, PresetMove.Scale, "", 0.6, "--ts-duration-slow", "--ts-ease-emphasis", atAnchor: true),
            new EnterExitPreset("reveal", "Reveal", false, PresetMove.Reveal, "", 1, "--ts-duration-reveal", "--ts-ease-emphasis-out"),
            new EnterExitPreset("drop", "Drop in", false, PresetMove.Drop, "--ts-space-6", 1, "--ts-duration-slower", "--ts-ease-land"),
            new EnterExitPreset("slide", "Slide from its edge", false, PresetMove.Slide, "--ts-space-3", 1, "--ts-duration", "--ts-ease"),
            new EnterExitPreset("side", "Alternate sides", false, PresetMove.Side, "--ts-space-6", 1, "--ts-duration-slow", "--ts-ease-emphasis-out", tiltToken: "--ts-tilt"),
            new EnterExitPreset("exit_fade", "Exit fade", true, PresetMove.None, "", 1, "--ts-duration-exit", "--ts-ease-exit"),
        };

        // The surfaces that had no entrance or exit and take a preset (M2 step 0 #5): toast, dialog, panel, bubble, notice
        public static readonly IReadOnlyDictionary<string, (string enter, string exit)> Surfaces = new Dictionary<string, (string, string)>
        {
            ["toast"] = ("rise", "exit_fade"),
            ["dialog"] = ("pop", "exit_fade"),
            ["panel"] = ("fade", "exit_fade"),
            ["bubble"] = ("pop", "exit_fade"),
            ["notice"] = ("rise", "exit_fade"),
            // - the entry layer's pages (the consent, the privacy sheet, the first pages): their parts rise in, the page fades out
            ["entry_page"] = ("rise", "exit_fade"),
        };

        public static EnterExitPreset Find(string key) => Presets.FirstOrDefault(p => p.Key == key);

        // The Lab's key for the exit Fade ("exit": services/motion.js MOTION_PRESETS); the kit's is exit_fade
        public const string LabExitKey = "exit";

        // A preset by the Lab's key: "exit" is the kit's exit_fade, every other key is the same in both
        public static EnterExitPreset FindLab(string labKey) => Find(labKey == LabExitKey ? "exit_fade" : labKey);

        // The plan under the resolved motion (the preset's kind through MotionRule); a look's floor (its gate's form) may only quieten it
        public static EnterExitPlan Plan(EnterExitPreset preset, MotionResolved motion, ReducedTransition reduced, Func<string, string> token,
            int index = 0, EffectForm? floor = null)
        {
            if (preset == null) throw new ArgumentNullException(nameof(preset));
            var how = MotionRule.Of(preset.MotionKind, motion, reduced);
            if (floor == EffectForm.Still) how = MotionForm.Still;
            else if (floor == EffectForm.Reduced && how == MotionForm.Play) how = reduced == ReducedTransition.Cut ? MotionForm.Cut : MotionForm.Fade;
            return Plan(preset, how, token, index);
        }

        // The plan for a form MotionRule (or a look's gate) gave
        public static EnterExitPlan Plan(EnterExitPreset preset, MotionForm how, Func<string, string> token, int index = 0)
        {
            if (preset == null) throw new ArgumentNullException(nameof(preset));
            token = token ?? (n => "");
            var p = new EnterExitPlan
            {
                Form = FormOf(how),
                FromOpacity = preset.Exit ? 1 : 0,
                ToOpacity = preset.Exit ? 0 : 1,
                StartClass = preset.StartClass,
                EndClass = preset.EndClass,
            };
            switch (p.Form)
            {
                case PresetForm.Play:
                    p.DurationS = Seconds(token(preset.DurationToken));
                    p.Ease = token(preset.EaseToken) ?? "";
                    p.DelayS = preset.StaggerToken != "" ? Seconds(token(preset.StaggerToken)) * Math.Min(StaggerCap, Math.Max(0, index)) : 0;
                    double distance = preset.DistanceToken != "" ? ThemeTableRule.Leading(token(preset.DistanceToken)) : 0;
                    switch (preset.Move)
                    {
                        case PresetMove.Rise: p.FromTranslateY = distance; break;
                        case PresetMove.Drop: p.FromTranslateY = -distance; break;
                        case PresetMove.Slide: p.FromTranslateY = -distance; break;
                        case PresetMove.Scale: p.FromScale = preset.FromScale; p.AtAnchor = preset.AtAnchor; break;
                        case PresetMove.Reveal: p.Reveal = true; break;
                        case PresetMove.Side:
                            // every other one from the right, tilted the way it comes
                            double sign = index % 2 == 1 ? 1 : -1;
                            p.FromTranslateX = sign * distance;
                            p.FromRotateDeg = sign * (preset.TiltToken != "" ? ThemeTableRule.Leading(token(preset.TiltToken)) : 0);
                            if (sign > 0)
                            {
                                p.StartClass = preset.StartClassRight;
                                p.EndClass = p.StartClass + "--in";
                            }
                            break;
                    }
                    break;
                case PresetForm.Fade:
                    p.DurationS = Seconds(token(FadeDuration));
                    p.Ease = "linear";
                    break;
                default:
                    p.DurationS = 0;
                    p.Ease = "";
                    if (p.Form == PresetForm.Still) p.FromOpacity = p.ToOpacity;
                    break;
            }
            return p;
        }

        // A form of MotionRule (or a gate) as a preset's form: Hold (a cue's) dissolves like Fade; Off is Still
        public static PresetForm FormOf(MotionForm how)
        {
            switch (how)
            {
                case MotionForm.Play: return PresetForm.Play;
                case MotionForm.Fade:
                case MotionForm.Hold: return PresetForm.Fade;
                case MotionForm.Cut: return PresetForm.Cut;
                default: return PresetForm.Still;
            }
        }

        // A duration token's value in seconds ("0.22s", "120ms"; "" = 0)
        public static double Seconds(string value)
        {
            double n = ThemeTableRule.Leading(value);
            return (value ?? "").Trim().EndsWith("ms") ? n / 1000 : n;
        }
    }
}
