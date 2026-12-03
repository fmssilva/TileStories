using System;
using System.Collections.Generic;

namespace TileStories.Services
{
    // The author's motion level (the theme's motion knob, a design cell by Style x Mode; a wall may override it): Follow (the phone's
    // Reduce Motion decides), Calm (no loop the visitor did not start; the transitions stay), Reduced (nothing travels)
    public enum MotionLevel
    {
        Follow,
        Calm,
        Reduced,
    }

    // The visitor's pick (VisitorProfile.motion): the phone's setting, or Reduced
    public enum MotionPick
    {
        Phone,
        Reduced,
    }

    // The first reason motion is reduced (or Calm's: the wall)
    public enum MotionReason
    {
        None,
        Wall,
        Visitor,
        Phone,
    }

    // What a motion kind does: play, a 0.2 s dissolve, an instant cut, a still, a hold (a cue: still at full strength for its
    // reading time, then a fade), or nothing
    public enum MotionForm
    {
        Play,
        Fade,
        Cut,
        Still,
        Hold,
        Off,
    }

    // What Reduce Motion does to a transition (App > 1.2 Depth and motion > Under Reduce Motion): a 0.2 s fade, or a cut
    public enum ReducedTransition
    {
        Fade,
        Cut,
    }

    // The resolved motion, once per profile change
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

    // One motion kind: what it is, and what it does at Follow, Calm and Reduced ("reduced" = the author's Under Reduce Motion)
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

    // The one home of what Reduce Motion and Calm mean (the Lab's services/motion.js). No module decides by itself what "reduced"
    // means: it names its motion kind and asks Of(kind). Pure: every input is an argument. Unity: replaces the Card's
    // reduce_motion switch and BlockBindContext.ReduceMotion's source (PORT_MAP section 7); the family rules (ElementMotionRule,
    // HeroMotionRule, NavScrollRule, LocateFabRule, OpenRowMotionRule) map onto the kinds.
    public static class MotionRule
    {
        private const string Reduced = "reduced";

        // The 16 kinds (LANG_MOTION_MAP section 2.2's families; the effects resolver reads the same names). The visitor's gate only
        // ever picks a quieter form: no level is louder than the one before it.
        public static readonly IReadOnlyList<MotionKind> Kinds = new[]
        {
            new MotionKind("entrance", "a block or a page coming in", "play", "play", Reduced),
            new MotionKind("transition", "one view becoming another", "play", "play", Reduced),
            new MotionKind("travel", "a thing moving to a place (the sheet's stop, the Locate pin, the mascot's walk)", "play", "play", Reduced),
            new MotionKind("scroll to", "a scroll the app makes", "play", "play", "cut"),
            new MotionKind("scroll effect", "motion with the scroll (Parallax, Zoom with the scroll, Grow In)", "play", "play", "off"),
            new MotionKind("ambient loop", "a loop the visitor did not start", "play", "off", "off"),
            new MotionKind("video", "a video playing by itself (its poster instead)", "play", "still", "still"),
            new MotionKind("3D auto-spin", "a 3D model turning by itself (orbit by hand stays)", "play", "off", "off"),
            new MotionKind("follow the voice", "the read-along's glide (it steps word by word)", "play", "play", "cut"),
            new MotionKind("follow the finger", "a picture tilting under the finger", "play", "play", "off"),
            new MotionKind("hand", "the guide's hand showing a tap, a drag or a swipe", "play", "play", "off"),
            new MotionKind("cue", "the card's cues, the guide's focus ring, the seek ring: under Reduced a cue holds", "play", "play", "hold"),
            new MotionKind("feedback", "a flash that answers the visitor: a dissolve in place", "play", "play", Reduced),
            new MotionKind("progress", "a bar that tells time: kept, it is not decoration", "play", "play", "play"),
            new MotionKind("mascot", "the mascot's moods, lip shapes, entrance and reactions (a still pose)", "play", "play", "still"),
            new MotionKind("idle", "a small loop on what the visitor opened (On tap's Bob and Sway): Calm halves it, Reduced keeps it still", "play", "play", "still"),
        };

        // Reduced by the wall's level, the visitor's Reduced, or the phone when the visitor's pick is the phone's; Calm is the level
        // Calm; why names the first reason (Calm alone: the wall)
        public static MotionResolved For(MotionPick pick, MotionLevel level, bool phoneReduce)
        {
            var why = level == MotionLevel.Reduced ? MotionReason.Wall
                : pick == MotionPick.Reduced ? MotionReason.Visitor
                : pick == MotionPick.Phone && phoneReduce ? MotionReason.Phone
                : MotionReason.None;
            bool calm = level == MotionLevel.Calm;
            return new MotionResolved(why != MotionReason.None, calm, why != MotionReason.None ? why : calm ? MotionReason.Wall : MotionReason.None);
        }

        // The level a resolved motion shows: reduced over calm over follow (the root's motion class)
        public static MotionLevel LevelOf(MotionResolved m) => m.Reduce ? MotionLevel.Reduced : m.Calm ? MotionLevel.Calm : MotionLevel.Follow;

        // What a kind does under a resolved motion and the author's Under Reduce Motion; a kind the table lacks is an error, never a
        // silent "play"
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

        // The knob's stored option ("follow" | "calm" | "reduced"); anything else follows
        public static MotionLevel ParseLevel(string option) =>
            option == "calm" ? MotionLevel.Calm : option == Reduced ? MotionLevel.Reduced : MotionLevel.Follow;

        // The visitor's stored pick ("phone" | "reduced"); anything else is the phone's
        public static MotionPick ParsePick(string pick) => pick == Reduced ? MotionPick.Reduced : MotionPick.Phone;

        // An easing by its name -> Unity's EasingMode name: out-cubic, in-out-cubic, out-back, linear (and the plain in, in-out).
        // The motions catalogue's out, inout, overshoot and spring map onto them (UI Toolkit has no spring: overshoot and spring are
        // both out-back); an unknown name is out-cubic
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
