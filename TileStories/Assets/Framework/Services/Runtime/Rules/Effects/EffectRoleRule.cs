using System;

namespace TileStories.Services
{
    // Which preset a role plays: the part's own pick, else its style's default.
    // The Lab's V7e choice: a part's option is "From the style" (null, "" or "style") or a preset of the library; a pick from another
    // shelf (a press preset for an enter role, a sound for a haptic) is an error, never a silent default. What a motion preset does
    // under Reduce Motion and Calm is MotionRule's (FormOf): this rule only picks. Pure.
    public static class EffectRoleRule
    {
        // The part's option that takes the style's default
        public const string FromTheStyle = "style";

        // The preset `role` plays in `style`, the part's `pick` first
        public static EffectPick Resolve(EffectLibrary library, string style, string role, string pick = null)
        {
            if (library == null) throw new ArgumentNullException(nameof(library));
            var channel = EffectRoles.ChannelOf(role);
            bool own = !string.IsNullOrEmpty(pick) && pick != FromTheStyle;
            string key = own ? pick : DefaultOf(library, style, role);
            var p = new EffectPick { Role = role, Channel = channel, Key = key, FromStyle = !own };
            switch (channel)
            {
                case EffectChannel.Sound:
                    p.Sound = library.FindSound(key) ?? throw Missing("sound", key, role);
                    break;
                case EffectChannel.Haptic:
                    p.Haptic = library.FindHaptic(key) ?? throw Missing("haptic", key, role);
                    break;
                default:
                    p.Motion = library.FindMotion(key) ?? throw Missing("motion", key, role);
                    var family = EffectRoles.FamilyOf(role);
                    if (p.Motion.Family != family)
                        throw new ArgumentException("effects: \"" + key + "\" is a " + p.Motion.Family + " preset; role " + role + " takes " + family + " presets");
                    break;
            }
            return p;
        }

        // The style's default preset key for a role; a style or role the library lacks is an error
        public static string DefaultOf(EffectLibrary library, string style, string role)
        {
            if (!library.Defaults.TryGetValue(style ?? "", out var roles))
                throw new ArgumentException("effects: no style \"" + style + "\" in the library's defaults");
            if (!roles.TryGetValue(role, out string key))
                throw new ArgumentException("effects: style \"" + style + "\" has no default for role " + role);
            return key;
        }

        // What a motion preset does now: its motion kind through MotionRule (the one home of Reduce Motion and Calm); a loop is an
        // ambient loop, so Calm stops it
        public static MotionForm FormOf(MotionPreset preset, MotionResolved motion, ReducedTransition reduced)
        {
            if (preset == null) throw new ArgumentNullException(nameof(preset));
            return MotionRule.Of(preset.Loop ? "ambient loop" : preset.MotionKind, motion, reduced);
        }

        private static ArgumentException Missing(string shelf, string key, string role) =>
            new ArgumentException("effects: no " + shelf + " preset \"" + key + "\" for role " + role + " (EffectLibrary)");
    }

    // A role resolved: its channel, the preset key and the preset itself (one of the three set), and whether it is the style's default
    public sealed class EffectPick
    {
        public string Role = "";
        public EffectChannel Channel;
        public string Key = "";
        public bool FromStyle;
        public MotionPreset Motion;
        public SoundPreset Sound;
        public HapticPreset Haptic;
    }
}
