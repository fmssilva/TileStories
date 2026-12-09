// The Avatar button's rules, pure: its states, the badge each shows, its sizes, its ring and its voice.
using UnityEngine;

namespace TileStories.Services
{
    // What the guide is doing, as the Avatar button shows it (DC-64): offering to start (Cta), talking, paused, listening, thinking
    public enum AvatarState
    {
        Cta,
        Talk,
        Pause,
        Listen,
        Think,
    }

    // The App tab's Avatar button (1.2.4; DC-57, DC-64, DC-76, DC-83; the dc3 board s01_board_av): the badge says what a tap does (start or
    // resume, pause, stop listening or thinking), never the state; S 44 · M 52 · L 64, never under the 44 pt target; the ring shows the
    // tour's time while it talks or is paused, a short arc while it thinks; the voice widens the ring (3 -> 6 pt) and grows the face
    // (at most 6 %); Reduce motion keeps both still. The CTA gold light shows in every state (DC-75).
    public static class AvatarBadgeRule
    {
        public const string S = "s", M = "m", L = "l";
        public static readonly string[] Sizes = { S, M, L };
        public const float TargetFloor = 44f;
        public const float RingRest = 3f, RingVoice = 3f, FaceVoice = 0.06f;
        // The badge's share of the button, its least size, and the think arc's share of the ring
        public const float BadgeShare = 0.44f, BadgeMin = 20f, ThinkArc = 0.22f;

        public static float Px(string size) => size == S ? 44f : size == L ? 64f : 52f;

        public static float Target(string size) => Mathf.Max(Px(size), TargetFloor);

        public static float Badge(string size) => Mathf.Max(Px(size) * BadgeShare, BadgeMin);

        // The badge's icon (a UiIcons key): what a tap does
        public static string Icon(AvatarState state) =>
            state == AvatarState.Talk ? "pause" : state == AvatarState.Listen || state == AvatarState.Think ? "stop" : "play";

        // The words a screen reader says and the tooltip shows (an interface word key)
        public static string Word(AvatarState state) =>
            state == AvatarState.Talk ? "gcap_pause" : state == AvatarState.Pause ? "gcap_resume"
            : state == AvatarState.Listen || state == AvatarState.Think ? "guide_ask_stop" : "guide_start";

        // Listening wears the accent badge (the visitor's turn); every other state the CTA gold
        public static bool BadgeOnAccent(AvatarState state) => state == AvatarState.Listen;

        // The tour's time ring: while it talks or is paused
        public static bool ShowsProgress(AvatarState state) => state == AvatarState.Talk || state == AvatarState.Pause;

        // The voice's level (0..1) as heard now: only while talking, never under Reduce motion
        public static float Voice(AvatarState state, float level, bool reduceMotion) =>
            state != AvatarState.Talk || reduceMotion ? 0f : Mathf.Clamp01(level);

        public static float RingWidth(float voice) => RingRest + RingVoice * Mathf.Clamp01(voice);

        public static float FaceScale(float voice) => 1f + FaceVoice * Mathf.Clamp01(voice);
    }
}
