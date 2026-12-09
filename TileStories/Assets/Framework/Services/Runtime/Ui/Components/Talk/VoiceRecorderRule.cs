// The Voice recorder's rules, pure: modes, tap and hold gestures, time, words and cues.
using UnityEngine;

namespace TileStories.Services
{
    // Where the recorder is (DC-78, DC-84): a finger on the mic (Pressed), held (Holding), held and slid left past the cancel line
    // (HoldCancel) or up past the lock line (HoldLocked); the tap mode recording or paused, its take played back (Previewing)
    public enum RecorderMode
    {
        Idle,
        Pressed,
        Holding,
        HoldCancel,
        HoldLocked,
        Recording,
        Paused,
        Previewing,
    }

    // How the last take ended
    public enum RecorderOutcome
    {
        None,
        Sent,
        Cancelled,
    }

    // One moment of the recorder: its mode, when the running stretch began, the seconds banked before it, the press's time, the outcome
    // and the cue this step plays ("" for none)
    public readonly struct RecorderStep
    {
        public readonly RecorderMode Mode;
        public readonly float StartedAt, Banked, PressAt;
        public readonly RecorderOutcome Outcome;
        public readonly string Cue;

        public RecorderStep(RecorderMode mode, float startedAt, float banked, float pressAt, RecorderOutcome outcome = RecorderOutcome.None, string cue = "")
        {
            Mode = mode;
            StartedAt = startedAt;
            Banked = banked;
            PressAt = pressAt;
            Outcome = outcome;
            Cue = cue ?? "";
        }

        public static RecorderStep Idle => new RecorderStep(RecorderMode.Idle, 0f, 0f, 0f);
    }

    // The App tab's Voice recorder (1.2.4; DC-78, DC-84, DC-92): a touch on the mic starts the take at once. Lifted before HoldS it is
    // a tap: the tap mode records on (pause, delete, send). Held, it is the hold mode: lifting sends, sliding left past the cancel line
    // arms the cancel (lifting deletes; sliding back disarms), sliding up past the lock line locks it (lifting then leaves the tap mode
    // recording). Paused time is never counted. Start, cancel and send each play a cue (sound and haptic).
    public static class VoiceRecorderRule
    {
        // A press held this long is a hold, not a tap
        public const float HoldS = 0.25f;
        public const string StartCue = UiCueRule.Open, CancelCue = UiCueRule.SoftOops, SendCue = UiCueRule.PageTurn;

        public static bool IsHold(RecorderMode m) => m == RecorderMode.Holding || m == RecorderMode.HoldCancel || m == RecorderMode.HoldLocked;
        public static bool IsTapMode(RecorderMode m) => m == RecorderMode.Recording || m == RecorderMode.Paused || m == RecorderMode.Previewing;
        // The mic takes sound now
        public static bool IsRecording(RecorderMode m) => m == RecorderMode.Pressed || IsHold(m) || m == RecorderMode.Recording;
        public static bool Shown(RecorderMode m) => m != RecorderMode.Idle;

        public static RecorderStep Down(RecorderStep s, float t) =>
            s.Mode == RecorderMode.Idle ? new RecorderStep(RecorderMode.Pressed, t, 0f, t, RecorderOutcome.None, StartCue) : Same(s);

        // The press turns into a hold once held HoldS
        public static RecorderStep Tick(RecorderStep s, float t) =>
            s.Mode == RecorderMode.Pressed && t - s.PressAt >= HoldS ? With(s, RecorderMode.Holding) : Same(s);

        // The finger moved (dx, dy) from where it touched, in points (up and left are negative); a lock holds once reached
        public static RecorderStep Move(RecorderStep s, float dx, float dy, float cancelPx, float lockPx)
        {
            if (s.Mode != RecorderMode.Pressed && s.Mode != RecorderMode.Holding && s.Mode != RecorderMode.HoldCancel) return Same(s);
            if (dy <= -lockPx && dy <= dx) return With(s, RecorderMode.HoldLocked);
            if (dx <= -cancelPx) return With(s, RecorderMode.HoldCancel);
            if (s.Mode == RecorderMode.HoldCancel) return With(s, RecorderMode.Holding);
            return Same(s);
        }

        public static RecorderStep Up(RecorderStep s, float t)
        {
            switch (s.Mode)
            {
                case RecorderMode.Pressed: return t - s.PressAt < HoldS ? With(s, RecorderMode.Recording) : Send(s, t);
                case RecorderMode.Holding: return Send(s, t);
                case RecorderMode.HoldCancel: return Cancel(s, t);
                case RecorderMode.HoldLocked: return With(s, RecorderMode.Recording);
                default: return Same(s);
            }
        }

        public static RecorderStep Pause(RecorderStep s, float t) =>
            s.Mode == RecorderMode.Recording ? new RecorderStep(RecorderMode.Paused, t, s.Banked + (t - s.StartedAt), s.PressAt) : Same(s);

        public static RecorderStep Resume(RecorderStep s, float t) =>
            s.Mode == RecorderMode.Paused || s.Mode == RecorderMode.Previewing ? new RecorderStep(RecorderMode.Recording, t, s.Banked, s.PressAt) : Same(s);

        // Paused: play the take back, or stop playing it
        public static RecorderStep Play(RecorderStep s) =>
            s.Mode == RecorderMode.Paused ? With(s, RecorderMode.Previewing) : s.Mode == RecorderMode.Previewing ? With(s, RecorderMode.Paused) : Same(s);

        public static RecorderStep Delete(RecorderStep s, float t) => IsTapMode(s.Mode) ? Cancel(s, t) : Same(s);

        public static RecorderStep Send(RecorderStep s, float t) =>
            Shown(s.Mode) ? new RecorderStep(RecorderMode.Idle, t, Elapsed(s, t), s.PressAt, RecorderOutcome.Sent, SendCue) : Same(s);

        private static RecorderStep Cancel(RecorderStep s, float t) =>
            new RecorderStep(RecorderMode.Idle, t, Elapsed(s, t), s.PressAt, RecorderOutcome.Cancelled, CancelCue);

        // The seconds recorded by `t`: the banked stretches plus the running one (a sent or cancelled take keeps its total in Banked)
        public static float Elapsed(RecorderStep s, float t) => s.Banked + (IsRecording(s.Mode) ? Mathf.Max(0f, t - s.StartedAt) : 0f);

        // "0:07": minutes and two-digit seconds
        public static string Clock(float seconds)
        {
            int all = Mathf.Max(0, Mathf.FloorToInt(seconds));
            return all / 60 + ":" + (all % 60).ToString("00");
        }

        // What the recorder draws: "hold" (the pill under the finger), "tap" (the recording plate), "paused" (the playback plate), "" none
        public static string Plate(RecorderMode m) =>
            m == RecorderMode.Pressed || IsHold(m) ? "hold" : m == RecorderMode.Recording ? "tap" : m == RecorderMode.Paused || m == RecorderMode.Previewing ? "paused" : "";

        // The veil's title and its line (interface word keys; "" for none)
        public static string Title(RecorderMode m) => !Shown(m) ? "" : m == RecorderMode.Paused || m == RecorderMode.Previewing ? "vrec_paused" : "vrec_listening";
        public static string Hint(RecorderMode m) => m == RecorderMode.Holding || m == RecorderMode.Pressed ? "vrec_let_go_send" : "";

        // The hold pill's words: slide to cancel, let go to cancel (the one red line), locked
        public static string PillWord(RecorderMode m) =>
            m == RecorderMode.HoldCancel ? "vrec_let_go_cancel" : m == RecorderMode.HoldLocked ? "vrec_locked" : IsHold(m) || m == RecorderMode.Pressed ? "vrec_slide_cancel" : "";

        private static RecorderStep With(RecorderStep s, RecorderMode m) => new RecorderStep(m, s.StartedAt, s.Banked, s.PressAt);
        private static RecorderStep Same(RecorderStep s) => new RecorderStep(s.Mode, s.StartedAt, s.Banked, s.PressAt, s.Outcome);
    }
}
