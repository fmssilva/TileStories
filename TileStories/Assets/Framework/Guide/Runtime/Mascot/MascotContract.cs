// The mascot's contract: the fixed list of named poses the app asks of any mascot, which are required, and each one's fallback.
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Guide
{
    // How much the app needs a pose: only idle is required; a missing recommended pose is a 9.7 warning; an optional one only its row's
    public enum PoseNeed { Required, Recommended, Optional }

    // One pose of the contract (DC-198; dc3 DC6 §8 table). Its source is a clip of the model (3D) or a still picture (2D, and the 3D
    // mascot's Low tier and Calm); `Bones` poses (look) are made by turning the model's head and body bones, no clip.
    //   - Fallback: the pose played in its place ("" = none: the gesture is skipped); FallbackWords: what the visitor sees instead.
    //   - Once: played once, holding its last frame (the Lab's AZ3D_ONCE); StillT: the share of the clip its still picture stands at
    //     under Reduce Motion and Calm (the Lab's gestures.js still_t; default its first frame).
    //   - Aliases: other clip names that fill it by themselves (the Lab's models call sit_edge "sit").
    public sealed class MascotPose
    {
        public readonly string Name, Label, Usage, Fallback, FallbackWords;
        public readonly PoseNeed Need;
        public readonly bool Once, Bones;
        public readonly float StillT;
        public readonly IReadOnlyList<string> Aliases;

        public MascotPose(string name, string label, PoseNeed need, string usage, string fallback, string fallbackWords, bool once = false,
            float stillT = 0f, bool bones = false, params string[] aliases)
        {
            Name = name;
            Label = label;
            Need = need;
            Usage = usage;
            Fallback = fallback;
            FallbackWords = fallbackWords;
            Once = once;
            StillT = stillT;
            Bones = bones;
            Aliases = aliases;
        }

        public bool Required => Need == PoseNeed.Required;
    }

    // DC-198: the app's interface to any mascot. Swapping the mascot swaps its sources (clips or pictures), never this list or the app's
    // code. A missing pose uses its fallback and warns (its row in 7.1.1 › Poses, 9.7 Before a build); it never blocks. Pure.
    public static class MascotContract
    {
        public const string Idle = "idle", Talk = "talk", Look = "look", Point = "point", Walk = "walk", Hop = "hop", SitEdge = "sit_edge",
            SitOn = "sit_on", Listen = "listen", Think = "think", Wave = "wave", Celebrate = "celebrate", Shrug = "shrug", Whisper = "whisper",
            Knock = "knock";

        // The talk pose's mouths (morphs of a 3D model, three pictures in 2D); the look pose's bones (the model's own, else Mixamo's)
        public static readonly IReadOnlyList<string> Mouths = new[] { "Open", "Wide", "Round" };
        public static readonly IReadOnlyList<string> HeadBones = new[] { "head", "mixamorig:Head" }, BodyBones = new[] { "body", "mixamorig:Spine" };

        private const string Gesture = "a gesture (7.1.5)", Skipped = "the gesture is skipped";

        // The poses in the contract's order
        public static readonly IReadOnlyList<MascotPose> Poses = new[]
        {
            new MascotPose(Idle, "Idle", PoseNeed.Required, "everywhere", "", "its still picture stands in"),
            new MascotPose(Talk, "Talk", PoseNeed.Recommended, "speaking (with the mouths Open, Wide, Round)", Idle, "the face grows with the voice"),
            new MascotPose(Look, "Look", PoseNeed.Recommended, "looking at the thing shown", Idle, "it turns (mirrors) toward the thing", bones: true),
            new MascotPose(Point, "Point", PoseNeed.Recommended, "showing, on the wall, in 3D", Look, "it will look instead", once: true, stillT: 1f),
            new MascotPose(Walk, "Walk", PoseNeed.Recommended, "on the wall, in 3D", Idle, "it slides with the comet"),
            new MascotPose(Hop, "Hop", PoseNeed.Optional, "leaving and coming back to its button", Idle, "its still picture jumps in an arc"),
            new MascotPose(SitEdge, "Sit on an edge", PoseNeed.Optional, "peeking over a block", Idle, "it stands at the screen edge", aliases: "sit"),
            new MascotPose(SitOn, "Sit on a picture", PoseNeed.Optional, "sitting on a picture's top edge", Idle, "it stands at the screen edge"),
            new MascotPose(Listen, "Listen", PoseNeed.Optional, "the recorder", Idle, "idle, with the panel's live light"),
            new MascotPose(Think, "Think", PoseNeed.Optional, "while the answer comes", Idle, "idle, with the panel's live light"),
            new MascotPose(Wave, "Wave", PoseNeed.Optional, Gesture, "", Skipped),
            new MascotPose(Celebrate, "Celebrate", PoseNeed.Optional, Gesture, "", Skipped, once: true, stillT: 0.7f),
            new MascotPose(Shrug, "Shrug", PoseNeed.Optional, Gesture, "", Skipped, once: true, stillT: 0.5f),
            new MascotPose(Whisper, "Whisper", PoseNeed.Optional, Gesture, "", Skipped, stillT: 0.25f),
            new MascotPose(Knock, "Knock", PoseNeed.Optional, Gesture, "", Skipped, once: true, stillT: 0.42f),
        };

        public static MascotPose Find(string name) => Poses.FirstOrDefault(p => p.Name == name);

        // A mascot is usable when it has idle (a clip or its still picture)
        public static bool Accepts(ICollection<string> has) => has != null && has.Contains(Idle);

        // The pose played for `pose`: itself when the mascot has it, else down its fallbacks to the first it has; idle at the end (its
        // still stands in); "" when a gesture is skipped or the name is not a pose
        public static string Resolve(ICollection<string> has, string pose)
        {
            var p = Find(pose);
            for (int guard = 0; p != null && guard < Poses.Count; guard++)
            {
                if (p.Required || (has != null && has.Contains(p.Name))) return p.Name;
                if (p.Fallback == "") return "";
                p = Find(p.Fallback);
            }
            return p == null ? "" : Idle;
        }

        // The poses the mascot lacks, in the contract's order, with what the visitor sees instead (idle never: its still stands in)
        public static List<MascotPose> Missing(ICollection<string> has) =>
            Poses.Where(p => !p.Required && (has == null || !has.Contains(p.Name))).ToList();

        // A missing pose in words, its fallback named: "The explorer has no Point pose: it will look instead"
        public static string Warning(MascotPose pose, string mascot = "The mascot") => mascot + " has no " + pose.Label + " pose: " + pose.FallbackWords;
    }
}
