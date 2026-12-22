// What Reduce Motion and Calm mean: the 16 motion kinds.
using System;
using System.Collections.Generic;

namespace TileStories.Services
{
    public enum MotionLevel
    {
        Follow,
        Calm,
        Reduced,
    }

    public enum MotionPick
    {
        Phone,
        Reduced,
        Full,
        Calm,
    }

    public enum MotionReason
    {
        None,
        Wall,
        Visitor,
        Phone,
    }

    public enum MotionForm
    {
        Play,
        Fade,
        Cut,
        Still,
        Hold,
        Off,
    }

    public enum ReducedTransition
    {
        Fade,
        Cut,
    }

    public readonly struct MotionResolved
    {
        public readonly bool Reduce;
        public readonly bool Calm;
        public readonly MotionReason Why;

        public MotionResolved(bool reduce, bool calm, MotionReason why)
        {
            Reduce = reduce;
            Calm = calm;
            Why = why;
        }
    }

    public sealed class MotionKind
    {
        public readonly string Name;
        public readonly string Does;
        internal readonly string[] Level;

        public MotionKind(string name, string does, string follow, string calm, string reduced)
        {
            Name = name;
            Does = does;
            Level = new[] { follow, calm, reduced };
        }
    }

    public static class MotionRule
    {
        private const string Reduced = "reduced";
        public const string Entrance = "entrance", Transition = "transition", Travel = "travel", ScrollTo = "scroll to", ScrollEffect = "scroll effect", AmbientLoop = "ambient loop";
        public const string Video = "video", AutoSpin = "3D auto-spin", FollowVoice = "follow the voice", FollowFinger = "follow the finger", Hand = "hand";
        public const string Cue = "cue", Feedback = "feedback", Progress = "progress", Mascot = "mascot", Idle = "idle";

        public static readonly IReadOnlyList<MotionKind> Kinds = new[]
        {
            new MotionKind(Entrance, "a block or a page coming in", "play", "play", Reduced),
            new MotionKind(Transition, "one view becoming another", "play", "play", Reduced),
            new MotionKind(Travel, "a thing moving to a place (the sheet's stop, the mascot's walk)", "play", "play", Reduced),
            new MotionKind(ScrollTo, "a scroll the app makes", "play", "play", "cut"),
            new MotionKind(ScrollEffect, "motion with the scroll (Parallax, Zoom with the scroll, Grow In)", "play", "play", "off"),
            new MotionKind(AmbientLoop, "a loop the visitor did not start", "play", "off", "off"),
            new MotionKind(Video, "a video playing by itself (its poster instead)", "play", "still", "still"),
            new MotionKind(AutoSpin, "a 3D model turning by itself (orbit by hand stays)", "play", "off", "off"),
            new MotionKind(FollowVoice, "the read-along's glide (it steps word by word)", "play", "play", "cut"),
            new MotionKind(FollowFinger, "a picture tilting under the finger", "play", "play", "off"),
            new MotionKind(Hand, "the guide's hand showing a tap, a drag or a swipe", "play", "play", "off"),
            new MotionKind(Cue, "the card's cues, the guide's focus ring, the seek ring: under Reduced a cue holds", "play", "play", "hold"),
            new MotionKind(Feedback, "a flash that answers the visitor: a dissolve in place", "play", "play", Reduced),
            new MotionKind(Progress, "a bar that tells time: kept, it is not decoration", "play", "play", "play"),
            new MotionKind(Mascot, "the mascot's moods, lip shapes, entrance and reactions (a still pose)", "play", "play", "still"),
            new MotionKind(Idle, "a small loop on what the visitor opened (On tap's Bob and Sway): Calm halves it, Reduced keeps it still", "play", "play", "still"),
        };

        public static MotionResolved For(MotionPick pick, MotionLevel level, bool phoneReduce)
        {
            var why = level == MotionLevel.Reduced ? MotionReason.Wall
                : pick == MotionPick.Reduced ? MotionReason.Visitor
                : pick == MotionPick.Phone && phoneReduce ? MotionReason.Phone
                : MotionReason.None;
            bool calm = level == MotionLevel.Calm || pick == MotionPick.Calm;
            var calmWhy = level == MotionLevel.Calm ? MotionReason.Wall : MotionReason.Visitor;
            return new MotionResolved(why != MotionReason.None, calm, why != MotionReason.None ? why : calm ? calmWhy : MotionReason.None);
        }

        public static MotionLevel LevelOf(MotionResolved m) => m.Reduce ? MotionLevel.Reduced : m.Calm ? MotionLevel.Calm : MotionLevel.Follow;

        public static MotionForm Of(string kind, MotionResolved m, ReducedTransition reduced)
        {
            MotionKind k = null;
            foreach (var x in Kinds)
                if (x.Name == kind) k = x;
            if (k == null) throw new ArgumentException("motion: no motion kind \"" + kind + "\" (MotionRule.Kinds)");
            string v = k.Level[(int)LevelOf(m)];
            if (v == Reduced) return reduced == ReducedTransition.Cut ? MotionForm.Cut : MotionForm.Fade;
            return Form(v);
        }

        public static MotionLevel ParseLevel(string option) =>
            option == "calm" ? MotionLevel.Calm : option == Reduced ? MotionLevel.Reduced : MotionLevel.Follow;

        public static MotionPick ParsePick(string pick) =>
            pick == Reduced ? MotionPick.Reduced : pick == "calm" ? MotionPick.Calm : pick == "full" ? MotionPick.Full : MotionPick.Phone;

        public static string EaseName(string name)
        {
            switch (name)
            {
                case "out": return "out-cubic";
                case "inout": return "in-out-cubic";
                case "overshoot":
                case "spring": return "out-back";
                case "out-cubic":
                case "in-out-cubic":
                case "out-back":
                case "linear":
                case "in":
                case "in-out": return name;
                default: return "out-cubic";
            }
        }

        private static MotionForm Form(string v)
        {
            switch (v)
            {
                case "play": return MotionForm.Play;
                case "fade": return MotionForm.Fade;
                case "cut": return MotionForm.Cut;
                case "still": return MotionForm.Still;
                case "hold": return MotionForm.Hold;
                default: return MotionForm.Off;
            }
        }
    }
}
