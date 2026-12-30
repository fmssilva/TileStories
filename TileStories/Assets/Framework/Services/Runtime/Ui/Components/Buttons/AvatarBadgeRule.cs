// The Avatar button's rules: states, badges, sizes, ring and voice.
using UnityEngine;

namespace TileStories.Services
{
    public enum AvatarState
    {
        Cta,
        Talk,
        Pause,
        Listen,
        Think,
        Normal,
    }

    public static class AvatarBadgeRule
    {
        public const string S = "s", M = "m", L = "l";
        public static readonly string[] Sizes = { S, M, L };
        public const float TargetFloor = UIAccessibility.MinTapTarget;
        public static float RingRest => KitTheme.Number("--ts-avatar-badge-ring-rest");
        public static float RingVoice => KitTheme.Number("--ts-avatar-badge-ring-voice");
        public static float FaceVoice => KitTheme.Number("--ts-avatar-badge-face-voice");
        public static float BadgeShare => KitTheme.Number("--ts-avatar-badge-share");
        public static float BadgeMin => KitTheme.Number("--ts-avatar-badge-min");
        public static float ThinkArc => KitTheme.Number("--ts-avatar-badge-think-arc");

        public static float Px(string size) => KitTheme.Number(size == S ? "--ts-avatar-s" : size == L ? "--ts-avatar-l" : "--ts-avatar-m");

        public static float Target(string size) => Mathf.Max(Px(size), TargetFloor);

        public static float Badge(string size) => Mathf.Max(Px(size) * BadgeShare, BadgeMin);

        public static string Icon(AvatarState state) =>
            state == AvatarState.Normal ? OutIcon : state == AvatarState.Talk ? TsIcons.Pause : state == AvatarState.Listen || state == AvatarState.Think ? TsIcons.Stop : TsIcons.Play;

        public static string Word(AvatarState state) =>
            state == AvatarState.Normal ? "gb_label" : state == AvatarState.Talk ? "gcap_pause" : state == AvatarState.Pause ? "gcap_resume"
            : state == AvatarState.Listen || state == AvatarState.Think ? "guide_ask_stop" : "guide_start";

        public static bool BadgeOnAccent(AvatarState state) => state == AvatarState.Listen;

        public static bool Lit(AvatarState state) => state != AvatarState.Normal;

        public static bool ShowsProgress(AvatarState state) => state == AvatarState.Talk || state == AvatarState.Pause;

        public const string OutIcon = TsIcons.Sparkles;
        public static float OutInk => KitTheme.Number("--ts-avatar-badge-out-ink");
        public static float OutStarShare => KitTheme.Number("--ts-avatar-badge-out-star-share");

        public static bool ShowsFace(bool slotOut) => !slotOut;

        public static float OutContrast => KitTheme.Number("--ts-cmp-avatar-badge-contrast");
        public static float OutInkAlpha(Color ink, Color disc)
        {
            disc.a = 1f;
            ink.a = 1f;
            for (float a = OutInk; a < 1f; a += 0.05f)
                if (UIAccessibility.ContrastRatio(Color.Lerp(disc, ink, a), disc) >= OutContrast) return a;
            return 1f;
        }

        public static float OutStar(string size) => Px(size) * OutStarShare;

        public static float Voice(AvatarState state, float level, bool reduceMotion) =>
            state != AvatarState.Talk || reduceMotion ? 0f : Mathf.Clamp01(level);

        public static float RingWidth(float voice) => RingRest + RingVoice * Mathf.Clamp01(voice);

        public static float FaceScale(float voice) => 1f + FaceVoice * Mathf.Clamp01(voice);
    }
}
