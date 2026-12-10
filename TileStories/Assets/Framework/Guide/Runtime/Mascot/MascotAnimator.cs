// A 3D mascot's animation: the app's one base controller with a state per contract pose, and one override controller per mascot.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TileStories.Guide
{
    // DC-198 in Unity: the base controller (Mascot.controller, written by Tools > TileStories > Mascot > Write the base controller from
    // MascotContract) has one state per pose, named as the pose, each playing an empty placeholder clip (pose_<name>). A mascot is an
    // AnimatorOverrideController over it: each placeholder takes the mascot's clip for that pose (MascotSources: the data's pick or the
    // same name), else its fallback's (MascotContract.Resolve). A Humanoid model fills the poses it lacks from the app's pose library
    // before any fallback. The look pose turns the head and body bones over idle's clip. A skipped gesture keeps its empty placeholder
    // and StateFor says "": a placeholder is never played as a pose. Used only when a mascot has a model (none in Unity yet: the stills).
    public sealed class MascotAnimation
    {
        public readonly AnimatorOverrideController Controller;
        // Each pose's pose played (itself or its fallback; "" = skipped)
        public readonly IReadOnlyDictionary<string, string> Played;

        public MascotAnimation(AnimatorOverrideController controller, IReadOnlyDictionary<string, string> played)
        {
            Controller = controller;
            Played = played;
        }

        // The state to play for a pose ("" = none: the gesture is skipped)
        public string StateFor(string pose) => Played.TryGetValue(pose, out var p) && p != "" ? pose : "";
    }

    public static class MascotAnimator
    {
        public const string PlaceholderPrefix = "pose_";

        public static string Placeholder(string pose) => PlaceholderPrefix + pose;

        // The override controller of one mascot: `clips` are its model's clips; `human` = its avatar is Humanoid (Avatar.isHuman), then
        // `library` (the app's pose clips, by pose name) fills the poses its sources lack
        public static MascotAnimation Build(RuntimeAnimatorController baseController, MascotSources sources, IReadOnlyList<AnimationClip> clips,
            bool human = false, IReadOnlyList<AnimationClip> library = null)
        {
            var controller = new AnimatorOverrideController(baseController) { name = (sources?.Mascot?.Id ?? "mascot") + " poses" };
            var byName = (clips ?? new AnimationClip[0]).Where(c => c != null).GroupBy(c => c.name).ToDictionary(g => g.Key, g => g.First());
            var lib = human ? (library ?? new AnimationClip[0]).Where(c => c != null).GroupBy(c => c.name).ToDictionary(g => g.Key, g => g.First())
                : new Dictionary<string, AnimationClip>();
            var has = sources?.Moving() ?? new HashSet<string>();
            foreach (var pose in MascotContract.Poses)
                if (!has.Contains(pose.Name) && lib.ContainsKey(pose.Name)) has.Add(pose.Name);

            // - the clip a played pose takes: the model's (its source), else the library's; the look's bones ride on idle's clip
            AnimationClip ClipFor(string played)
            {
                string own = sources?.ClipOf(played) ?? "";
                if (own != "" && byName.TryGetValue(own, out var c)) return c;
                if (lib.TryGetValue(played, out var l)) return l;
                return played != MascotContract.Idle ? ClipFor(MascotContract.Idle) : null;
            }

            var played = new Dictionary<string, string>();
            var overrides = new List<KeyValuePair<AnimationClip, AnimationClip>>(controller.overridesCount);
            controller.GetOverrides(overrides);
            for (int i = 0; i < overrides.Count; i++)
            {
                string pose = overrides[i].Key.name.StartsWith(PlaceholderPrefix) ? overrides[i].Key.name.Substring(PlaceholderPrefix.Length) : "";
                if (MascotContract.Find(pose) == null) continue;
                string p = MascotContract.Resolve(has, pose);
                var clip = p == "" ? null : ClipFor(p);
                played[pose] = clip == null ? "" : p;
                overrides[i] = new KeyValuePair<AnimationClip, AnimationClip>(overrides[i].Key, clip);
            }
            controller.ApplyOverrides(overrides);
            return new MascotAnimation(controller, played);
        }
    }
}
