using System;
using System.Collections.Generic;

namespace TileStories.Services
{
    // The 14 effect roles each style gives a default (App > 1.2.9).
    // Nine motion roles (enter content, panel, list; exit; press; attention; page open and close; carousel turn; parallax), three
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
        public const string TapSound = "tap_sound";
        public const string OpenSound = "open_sound";
        public const string SuccessSound = "success_sound";
        public const string PressHaptic = "press_haptic";
        public const string SuccessHaptic = "success_haptic";

        // Every role, in the 1.2.9 table's order
        public static readonly IReadOnlyList<string> All = new[]
        {
            EnterContent, EnterPanel, EnterList, Exit, Press, Attention, Page, CarouselTurn, Parallax,
            TapSound, OpenSound, SuccessSound, PressHaptic, SuccessHaptic,
        };

        // The motion roles, in order (the gallery's rows)
        public static readonly IReadOnlyList<string> Motion = new[] { EnterContent, EnterPanel, EnterList, Exit, Press, Attention, Page, CarouselTurn, Parallax };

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
                default: throw new ArgumentException("effects: \"" + role + "\" is no motion role (EffectRoles.Motion)");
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
