// One mascot's source for each pose of the contract: its model's clip, its still picture, or its fallback.
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;

namespace TileStories.Guide
{
    // What a mascot's 3D model holds (read from its file: the Editor's glb reader, or the loaded model at run time)
    public sealed class MascotModel
    {
        public readonly IReadOnlyList<string> Clips, Bones;

        public MascotModel(IEnumerable<string> clips, IEnumerable<string> bones = null)
        {
            Clips = (clips ?? Enumerable.Empty<string>()).ToList();
            Bones = (bones ?? Enumerable.Empty<string>()).ToList();
        }

        // The head and body bones the look pose turns (the model's own names, else Mixamo's)
        public bool HasLookBones => MascotContract.HeadBones.Any(Bones.Contains) && MascotContract.BodyBones.Any(Bones.Contains);
    }

    // A pose as the app plays it: the pose asked, the pose played (itself or its fallback; "" = a skipped gesture), its clip ("" none)
    // and its still picture's USS class ("" none)
    public readonly struct PoseSource
    {
        public readonly string Asked, Pose, Clip, Picture;

        public PoseSource(string asked, string pose, string clip, string picture)
        {
            Asked = asked;
            Pose = pose;
            Clip = clip;
            Picture = picture;
        }

        public bool Fallback => Pose != Asked;
        public bool Skipped => Pose == "";
    }

    // DC-198 for one mascot: each pose's clip (the data's `clip`, "" = the model's clip of the pose's own name or alias, "none" = no clip)
    // and still picture (the data's `picture`, "" = the mascot's still of the pose's own name, "none" = no picture); what it has; what it
    // plays for a pose. The same rule for 3D and 2D: a 2D mascot is one with no model.
    public sealed class MascotSources
    {
        public readonly Mascot Mascot;
        public readonly MascotModel Model;
        private readonly MascotPoses _entry;

        public MascotSources(Mascot mascot, MascotPoses entry = null, MascotModel model = null)
        {
            Mascot = mascot;
            _entry = entry;
            Model = model;
        }

        private MascotPoseSource Line(string pose) => _entry?.poses?.FirstOrDefault(p => p != null && p.pose == pose);

        // The model's clip for a pose ("" none): the data's name, else the pose's own name, else an alias (the Lab's "sit")
        public string ClipOf(string pose)
        {
            var line = Line(pose);
            if (Model == null || line?.clip == MascotPoseSource.None) return "";
            if (!string.IsNullOrEmpty(line?.clip)) return Model.Clips.Contains(line.clip) ? line.clip : "";
            if (Model.Clips.Contains(pose)) return pose;
            return MascotContract.Find(pose)?.Aliases.FirstOrDefault(Model.Clips.Contains) ?? "";
        }

        // Whether the clip comes from the data (an author's pick) rather than the same-name rule
        public bool ClipPicked(string pose) => !string.IsNullOrEmpty(Line(pose)?.clip);

        // The still picture's name for a pose ("" none): the data's, else the pose's own, when the mascot has that still
        public string PictureOf(string pose)
        {
            var line = Line(pose);
            if (Mascot == null || line?.picture == MascotPoseSource.None) return "";
            string name = string.IsNullOrEmpty(line?.picture) ? pose : line.picture;
            return Mascot.Stills.Contains(name) ? name : "";
        }

        // The look pose's bones on the model
        public bool LookBones(string pose) => Model != null && Model.HasLookBones && MascotContract.Find(pose)?.Bones == true
            && Line(pose)?.clip != MascotPoseSource.None;

        // A pose the mascot has: a clip, the look's bones, or a still picture
        public bool Has(string pose) => ClipOf(pose) != "" || LookBones(pose) || PictureOf(pose) != "";

        // Every pose it has (3D: clips and bones; 2D and the still: pictures)
        public HashSet<string> Poses() => new HashSet<string>(MascotContract.Poses.Select(p => p.Name).Where(Has));
        public HashSet<string> Moving() => new HashSet<string>(MascotContract.Poses.Select(p => p.Name).Where(p => ClipOf(p) != "" || LookBones(p)));
        public HashSet<string> Stills() => new HashSet<string>(MascotContract.Poses.Select(p => p.Name).Where(p => PictureOf(p) != ""));

        // What plays for a pose as a still picture: the pose's still, else its fallback's (idle's at the end: the face picture)
        public PoseSource Still(string pose)
        {
            string played = MascotContract.Resolve(Stills(), pose);
            string picture = played == "" ? "" : PictureOf(played);
            return new PoseSource(pose, played, "", picture != "" ? MascotProfile.StillClass(Mascot, picture) : "");
        }

        // What plays for a pose on the model: its clip (or the look's bones), else its fallback's
        public PoseSource Moved(string pose)
        {
            string played = MascotContract.Resolve(Moving(), pose);
            return new PoseSource(pose, played, played == "" ? "" : ClipOf(played), "");
        }
    }
}
