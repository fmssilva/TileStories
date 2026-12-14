using System;
using System.Collections.Generic;

namespace TileStories.Services
{
    // The 15 effect roles each style gives a default (App > 1.2.9).
    // Ten motion roles (enter content, panel, list; exit; press; attention; page open and close; carousel turn; parallax; the
    // celebration, MD-144/624: CelebrateEffect plays it), three
    // sounds (tap, open, success), two haptics (press, success). A part picks a preset per role or takes its style's. The domain cues
    // (collect, wrong, page) are not roles: they stay the domain's (CueRegistry, later).
    public static class EffectRoles
    {
        public const string EnterContent = "enter_content";
        public const string EnterPanel = "enter_panel";
        public const string EnterList = "enter_list";
        public const string Exit = "exit";
        public const string Press = "press";
        public const string Attention = "attention";
        public const string Page = "page";
        public const string CarouselTurn = "carousel_turn";
        public const string Parallax = "parallax";
        public const string Celebrate = "celebrate";
        public const string TapSound = "tap_sound";
        public const string OpenSound = "open_sound";
        public const string SuccessSound = "success_sound";
        public const string PressHaptic = "press_haptic";
        public const string SuccessHaptic = "success_haptic";

        // Every role, in the 1.2.9 table's order
        public static readonly IReadOnlyList<string> All = new[]
        {
            EnterContent, EnterPanel, EnterList, Exit, Press, Attention, Page, CarouselTurn, Parallax, Celebrate,
            TapSound, OpenSound, SuccessSound, PressHaptic, SuccessHaptic,
        };

        // Each role as people say it (App > 1.2.9's lines)
        public static string NameOf(string role)
        {
            switch (role)
            {
                case EnterContent: return "Content enters";
                case EnterPanel: return "A panel enters";
                case EnterList: return "A list enters";
                case Exit: return "Something leaves";
                case Press: return "A press";
                case Attention: return "Attention";
                case Page: return "A page opens";
                case CarouselTurn: return "A carousel turns";
                case Parallax: return "Parallax";
                case Celebrate: return "Celebration";
                case TapSound: return "Tap sound";
                case OpenSound: return "Open sound";
                case SuccessSound: return "Success sound";
                case PressHaptic: return "Press haptic";
                case SuccessHaptic: return "Success haptic";
                default: Check(role); return role;
            }
        }

        // The motion roles, in order (the gallery's rows)
        public static readonly IReadOnlyList<string> Motion = new[] { EnterContent, EnterPanel, EnterList, Exit, Press, Attention, Page, CarouselTurn, Parallax, Celebrate };

        // What a role plays through
        public static EffectChannel ChannelOf(string role)
        {
            switch (role)
            {
                case TapSound:
                case OpenSound:
                case SuccessSound: return EffectChannel.Sound;
                case PressHaptic:
                case SuccessHaptic: return EffectChannel.Haptic;
                default: Check(role); return EffectChannel.Motion;
            }
        }

        // The library shelf a motion role picks from
        public static MotionFamily FamilyOf(string role)
        {
            switch (role)
            {
                case EnterContent:
                case EnterPanel:
                case EnterList: return MotionFamily.Enter;
                case Exit: return MotionFamily.Exit;
                case Press: return MotionFamily.Press;
                case Attention: return MotionFamily.Attention;
                case Page: return MotionFamily.Page;
                case CarouselTurn: return MotionFamily.Carousel;
                case Parallax: return MotionFamily.Parallax;
                case Celebrate: return MotionFamily.Celebrate;
                default: throw new ArgumentException("effects: \"" + role + "\" is no motion role (EffectRoles.Motion)");
            }
        }

        // The sound and haptic roles a UI cue plays through (null: the cue's own, App > 1.5): a tap is the press's; an open plays the
        // open sound with the press's haptic; a find is a success
        public static (string Sound, string Haptic) CueRoles(string cue)
        {
            switch (cue)
            {
                case UiCueRule.Tap: return (TapSound, PressHaptic);
                case UiCueRule.Open: return (OpenSound, PressHaptic);
                case UiCueRule.Found: return (SuccessSound, SuccessHaptic);
                default: return (null, null);
            }
        }

        private static void Check(string role)
        {
            foreach (string r in All)
                if (r == role) return;
            throw new ArgumentException("effects: no role \"" + role + "\" (EffectRoles.All)");
        }
    }
}
