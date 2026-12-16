// The Avatar button's rules, pure: its states, the badge each shows, its sizes, its ring and its voice.
using UnityEngine;

namespace TileStories.Services
{
    // What the guide is doing, as the Avatar button shows it (DC-64): offering to start (Cta), talking, paused, listening, thinking; or
    // nothing to offer (Normal, AT-91: the r13 board's plain face with the sparkles badge, no CTA light)
    public enum AvatarState
    {
        Cta,
        Talk,
        Pause,
        Listen,
        Think,
        Normal,
    }

    // The App tab's Avatar button (1.2.4; DC-57, DC-64, DC-76, DC-83; the dc3 board s01_board_av): the badge says what a tap does (start or
    // resume, pause, stop listening or thinking), never the state; S 44 · M 52 · L 64, never under the 44 pt target; the ring shows the
    // tour's time while it talks or is paused, a short arc while it thinks; the voice widens the ring (3 -> 6 pt) and grows the face
    // (at most 6 %); Reduce motion keeps both still. The CTA gold light shows in every state (DC-75).
    public static class AvatarBadgeRule
    {
        public const string S = "s", M = "m", L = "l";
        public static readonly string[] Sizes = { S, M, L };
        public const float TargetFloor = UIAccessibility.MinTapTarget;
        public static float RingRest => KitTheme.Number("--ts-avatar-badge-ring-rest");
        public static float RingVoice => KitTheme.Number("--ts-avatar-badge-ring-voice");
        public static float FaceVoice => KitTheme.Number("--ts-avatar-badge-face-voice");
        // The badge's share of the button, its least size, and the think arc's share of the ring
        public static float BadgeShare => KitTheme.Number("--ts-avatar-badge-share");
        public static float BadgeMin => KitTheme.Number("--ts-avatar-badge-min");
        public static float ThinkArc => KitTheme.Number("--ts-avatar-badge-think-arc");

        public static float Px(string size) => KitTheme.Number(size == S ? "--ts-avatar-s" : size == L ? "--ts-avatar-l" : "--ts-avatar-m");

        public static float Target(string size) => Mathf.Max(Px(size), TargetFloor);

        public static float Badge(string size) => Mathf.Max(Px(size) * BadgeShare, BadgeMin);

        // The badge's icon (a UiIcons key): what a tap does
        public static string Icon(AvatarState state) =>
            state == AvatarState.Normal ? OutIcon : state == AvatarState.Talk ? "pause" : state == AvatarState.Listen || state == AvatarState.Think ? "stop" : "play";

        // The words a screen reader says and the tooltip shows (an interface word key)
        public static string Word(AvatarState state) =>
            state == AvatarState.Normal ? "gb_label" : state == AvatarState.Talk ? "gcap_pause" : state == AvatarState.Pause ? "gcap_resume"
            : state == AvatarState.Listen || state == AvatarState.Think ? "guide_ask_stop" : "guide_start";

        // Listening wears the accent badge (the visitor's turn); every other state the CTA gold
        public static bool BadgeOnAccent(AvatarState state) => state == AvatarState.Listen;

        public static bool Lit(AvatarState state) => state != AvatarState.Normal;

        // The tour's time ring: while it talks or is paused
        public static bool ShowsProgress(AvatarState state) => state == AvatarState.Talk || state == AvatarState.Pause;

        // The empty slot «Out» (DC-190, DC-192): Azu is in another place, so this button shows no face -- the app's ✦ (the sparkles icon)
        // in ink at 45 %, a little under half the disc, in its place. It stays the same button: the badge still says what a tap does
        // (Icon, Word: ❚❚ / ▶, DC-193), the ring still runs the tour's time (ShowsProgress), the CTA light stays (DC-75)
        public const string OutIcon = "sparkles";
        public static float OutInk => KitTheme.Number("--ts-avatar-badge-out-ink");
        public static float OutStarShare => KitTheme.Number("--ts-avatar-badge-out-star-share");

        // Whether the face shows: never while the slot is out
        public static bool ShowsFace(bool slotOut) => !slotOut;

        // The ✦'s ink alpha on a disc: 45 %, raised in 5 % steps only where the disc needs it for a 3:1 graphic contrast (with a margin
        // for the thin, antialiased lobes at S: the light looks)
        public const float OutContrast = 3.4f;
        public static float OutInkAlpha(Color ink, Color disc)
        {
            disc.a = 1f;
            ink.a = 1f;
            for (float a = OutInk; a < 1f; a += 0.05f)
                if (UIAccessibility.ContrastRatio(Color.Lerp(disc, ink, a), disc) >= OutContrast) return a;
            return 1f;
        }

        // The ✦'s side in a disc of `size`
        public static float OutStar(string size) => Px(size) * OutStarShare;

        // The voice's level (0..1) as heard now: only while talking, never under Reduce motion
        public static float Voice(AvatarState state, float level, bool reduceMotion) =>
            state != AvatarState.Talk || reduceMotion ? 0f : Mathf.Clamp01(level);

        public static float RingWidth(float voice) => RingRest + RingVoice * Mathf.Clamp01(voice);

        public static float FaceScale(float voice) => 1f + FaceVoice * Mathf.Clamp01(voice);
    }
}
