// A 3D mascot's override controller over the app's base controller: clips mapped to poses by name, fallbacks, the Humanoid library.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using TileStories.Guide;

namespace TileStories.Editor.Tests
{
    // DC-198 in Unity (MascotAnimator, MascotControllerBuilder): the base controller has one state per contract pose; a mascot with 3
    // generated clips (idle, talk, point) gets them on their poses by name, look and walk on idle's clip (their fallbacks), a gesture
    // stays an empty placeholder that is never played; a Humanoid fills walk from the library; the shipped Mascot.controller is the
    // contract's.
    [Category("Guide")]
    public class MascotAnimatorTests
    {
        private readonly List<Object> _made = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (var o in _made) Object.DestroyImmediate(o);
            _made.Clear();
        }

        private AnimationClip Clip(string name)
        {
            var c = new AnimationClip { name = name };
            _made.Add(c);
            return c;
        }

        private static Dictionary<string, AnimationClip> Overrides(AnimatorOverrideController c)
        {
            var list = new List<KeyValuePair<AnimationClip, AnimationClip>>(c.overridesCount);
            c.GetOverrides(list);
            return list.ToDictionary(p => p.Key.name.Substring(MascotAnimator.PlaceholderPrefix.Length), p => p.Value);
        }

        [Test]
        public void ThreeClips_MapByName_TheRestFallBack_AGestureIsNeverPlayed()
        {
            var controller = MascotControllerBuilder.Build();
            _made.Add(controller);
            var clips = new[] { Clip("idle"), Clip("talk"), Clip("point") };
            var mascot = new Mascot("m", "The test mascot", "m.glb");
            var sources = new MascotSources(mascot, null, new MascotModel(clips.Select(c => c.name)));
            var anim = MascotAnimator.Build(controller, sources, clips);
            _made.Add(anim.Controller);
            var o = Overrides(anim.Controller);

            Assert.AreEqual(MascotContract.Poses.Count, o.Count, "one placeholder per pose");
            Assert.AreSame(clips[0], o["idle"]);
            Assert.AreSame(clips[1], o["talk"]);
            Assert.AreSame(clips[2], o["point"]);
            Assert.AreSame(clips[0], o["walk"], "walk falls back to idle");
            Assert.AreSame(clips[0], o["look"], "look: no bones, idle");
            Assert.IsNull(o["wave"], "a gesture keeps its empty placeholder");
            Assert.AreEqual("", anim.StateFor("wave"), "and is never played");
            Assert.AreEqual("walk", anim.StateFor("walk"), "walk's state plays idle's clip");
            Assert.AreEqual("idle", anim.Played["walk"]);
        }

        [Test]
        public void AHumanoid_FillsWhatItLacks_FromTheLibrary_NotAnyOther()
        {
            var controller = MascotControllerBuilder.Build();
            _made.Add(controller);
            var clips = new[] { Clip("idle") };
            var library = new[] { Clip("walk"), Clip("wave") };
            var sources = new MascotSources(new Mascot("m", "M", "m.glb"), null, new MascotModel(new[] { "idle" }));
            var human = MascotAnimator.Build(controller, sources, clips, true, library);
            var other = MascotAnimator.Build(controller, sources, clips, false, library);
            _made.Add(human.Controller);
            _made.Add(other.Controller);
            Assert.AreSame(library[0], Overrides(human.Controller)["walk"]);
            Assert.AreSame(library[1], Overrides(human.Controller)["wave"]);
            Assert.AreSame(clips[0], Overrides(other.Controller)["walk"], "not Humanoid: the fallback");
            Assert.IsNull(Overrides(other.Controller)["wave"]);
        }

        [Test]
        public void TheShippedBaseController_IsTheContracts()
        {
            var shipped = AssetDatabase.LoadAssetAtPath<AnimatorController>(MascotControllerBuilder.Path);
            Assert.IsNotNull(shipped, MascotControllerBuilder.Path + ": write it with Tools > TileStories > Mascot > Write the base controller");
            CollectionAssert.AreEqual(MascotContract.Poses.Select(p => p.Name), MascotControllerBuilder.States(shipped));
            Assert.AreEqual("idle", shipped.layers[0].stateMachine.defaultState.name);
            foreach (var s in shipped.layers[0].stateMachine.states)
                Assert.AreEqual(MascotAnimator.Placeholder(s.state.name), s.state.motion?.name, s.state.name + ": its own placeholder");
        }
    }
}
