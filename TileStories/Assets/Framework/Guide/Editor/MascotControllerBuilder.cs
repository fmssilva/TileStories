using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.Editor
{
    // Writes the mascots' one base controller (Guide/Runtime/Mascot/Mascot.controller; MascotAnimator) from MascotContract: one state
    // per pose, named as the pose, each playing its own empty placeholder clip (pose_<name>, kept inside the controller); idle the
    // default. Generated: a new pose in the contract = run Tools > TileStories > Mascot > Write the base controller again
    // (MascotAnimatorTests checks the file against the contract).
    public static class MascotControllerBuilder
    {
        public const string Path = FrameworkPaths.GuideRoot + "/Runtime/Mascot/Mascot.controller";

        [MenuItem("Tools/TileStories/Mascot/Write the base controller")]
        public static void Write()
        {
            AssetDatabase.DeleteAsset(Path);
            var controller = AnimatorController.CreateAnimatorControllerAtPath(Path);
            Fill(controller, clip => AssetDatabase.AddObjectToAsset(clip, controller));
            AssetDatabase.SaveAssets();
            TsLog.Info("[Mascot] base controller written: " + Path + " (" + MascotContract.Poses.Count + " poses)");
        }

        // A base controller in memory (a test's)
        public static AnimatorController Build()
        {
            var controller = new AnimatorController { name = "Mascot" };
            controller.AddLayer("Base Layer");
            Fill(controller, null);
            return controller;
        }

        private static void Fill(AnimatorController controller, System.Action<AnimationClip> keep)
        {
            var machine = controller.layers[0].stateMachine;
            foreach (var pose in MascotContract.Poses)
            {
                var clip = new AnimationClip { name = MascotAnimator.Placeholder(pose.Name) };
                keep?.Invoke(clip);
                var state = machine.AddState(pose.Name);
                state.motion = clip;
                if (pose.Required) machine.defaultState = state;
            }
        }

        // The state names of a controller's first layer, in order
        public static string[] States(AnimatorController controller) =>
            controller.layers[0].stateMachine.states.Select(s => s.state.name).ToArray();
    }
}
