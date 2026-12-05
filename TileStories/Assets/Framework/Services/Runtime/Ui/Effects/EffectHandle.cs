using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // One playing effect on one element and slot: its time, pose and callbacks.
    // An element has one handle per slot; the slots of one element compose (EffectPose.Then). A newer play in the same slot cancels
    // this one where it stands and drops its callbacks: only its cleanup (Finish) runs. Version counts the plays this pooled handle
    // has carried, so a caller's old reference can tell it was reused.
    //
    // The channels of one element that play at once: its presence (enter, exit, page, turn), a press, an attention cue
    public enum EffectSlot
    {
        Motion,
        Press,
        Attention,
    }

    public sealed class EffectHandle
    {
        public VisualElement Element { get; private set; }
        public EffectSlot Slot { get; private set; }
        public int Version { get; private set; }
        public bool Playing { get; private set; }
        // The pose it wrote last
        public EffectPose Current { get; internal set; } = EffectPose.Rest;
        public double DurationS { get; private set; }
        public double DelayS { get; private set; }

        internal double Start;
        internal Func<double, EffectPose> Pose;
        internal Action<double> Extra;
        internal Action Finish;
        internal Action Done;
        internal Vector2 Pivot;
        internal IVisualElementScheduledItem Ticker;

        // Fill a pooled handle for a new play
        internal void Begin(VisualElement el, EffectSlot slot, double start, double durationS, double delayS, Func<double, EffectPose> pose,
            Action<double> extra, Action finish, Action done, Vector2 pivot)
        {
            Element = el;
            Slot = slot;
            Start = start;
            DurationS = Math.Max(0, durationS);
            DelayS = Math.Max(0, delayS);
            Pose = pose;
            Extra = extra;
            Finish = finish;
            Done = done;
            Pivot = pivot;
            Version++;
            Playing = true;
        }

        // Its time share (0..1) at clock `now`
        public double ProgressAt(double now) => DurationS <= 0 ? 1 : Math.Max(0, Math.Min(1, (now - Start - DelayS) / DurationS));

        // Stopped: no more ticks; the callbacks let go
        internal void Stop()
        {
            Playing = false;
            Ticker?.Pause();
            Ticker = null;
            Pose = null;
            Extra = null;
            Finish = null;
            Done = null;
        }
    }
}
