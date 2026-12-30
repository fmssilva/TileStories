// The Wall life kit's gate on the running wall.
// G13, acceptance row 10, through the visitor's motion setting as the stage sets it. Full plays; Calm holds the loops still and plays what was asked; Reduced: still only, no shake, no particles, the quake as 3 still frames and 1 pulse.
// Flashes at most 3 a second; sound off: the quake and the celebration play no sound; Reduced's 5 frames are the same pose.
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Wall")]
    public class WallLifeKitGateTests : WallLifeKitFixture
    {
        private static IEnumerator For(float s)
        {
            float end = Time.realtimeSinceStartup + s;
            while (Time.realtimeSinceStartup < end) yield return null;
        }

        [UnityTest]
        public IEnumerator Full_PlaysTheLoops_WithTheirParticles()
        {
            yield return Motion(ServicesSettings.MotionFull);
            var wind = PlayUse("kit_r3");
            yield return For(1f);
            Assert.AreEqual(LifeForm.Play, wind.Form);
            Assert.Greater(wind.T, 0.5, "the wind's clock runs");
            Assert.Greater(wind.Particles, 0, "its leaves fly");
            string a = Pose(wind);
            yield return For(0.3f);
            Assert.AreNotEqual(a, Pose(wind), "the trees move");
        }

        [UnityTest]
        public IEnumerator Calm_HoldsTheLoopsStill_PlaysWhatWasAsked()
        {
            yield return Motion(ServicesSettings.MotionCalm);
            var wind = PlayUse("kit_r3");
            yield return For(0.6f);
            Assert.AreEqual(LifeForm.Still, wind.Form, "a loop is still at Calm");
            Assert.AreEqual(0, wind.Particles, "no leaves");
            var colour = PlayUse("kit_r1_zone");
            yield return For(0.5f);
            Assert.AreEqual(LifeForm.Play, colour.Form, "a requested effect plays at Calm");
            Assert.Greater(colour.T, 0.2);
        }

        [UnityTest]
        public IEnumerator Reduced_StillOnly_NoShakeNoParticles_TheQuakeThreeFramesOnePulse()
        {
            UiCueService.VibrationOn = true;
            yield return Motion(ServicesSettings.MotionReduced);
            var quake = PlayUse("kit_r9_zone");
            Assert.AreEqual(LifeForm.Frames, quake.Form, "the quake: 3 still frames");
            Assert.IsFalse(LifeRecipeRule.Shakes(quake.Recipe, quake.Form), "no shake");
            var poses = new HashSet<string>();
            float end = Time.realtimeSinceStartup + (float)quake.Length + 0.3f;
            while (Time.realtimeSinceStartup < end)
            {
                poses.Add(string.Join(";", quake.Pieces.OfType<CrackPiece>().SelectMany(p => p.Renderers).Select(r =>
                {
                    var b = new MaterialPropertyBlock();
                    r.GetPropertyBlock(b);
                    return b.GetFloat(LifeMaterials.T).ToString("0.###") + "," + b.GetFloat(LifeMaterials.Shake).ToString("0.###");
                })));
                Assert.AreEqual(0, quake.Particles, "no particles at Reduced");
                yield return null;
            }
            Assert.LessOrEqual(poses.Count, LifeRecipeRule.QuakeFrames, "at most 3 poses: before, cracked, after");
            Assert.Greater(poses.Count, 1, "the frames change");
            Assert.AreEqual(LifeRecipeRule.ReducedPulses, quake.Pulses, "1 haptic pulse");
            foreach (string id in new[] { "kit_r3", "kit_r1_zone", "kit_r6_place", "kit_r11" })
            {
                var h = PlayUse(id);
                Assert.AreEqual(LifeForm.Still, h.Form, id + ": still at Reduced");
                yield return null;
                var five = new List<string>();
                for (int i = 0; i < 5; i++)
                {
                    five.Add(Pose(h));
                    Assert.AreEqual(0, h.Particles, id + ": no particles");
                    yield return For(0.1f);
                }
                Assert.AreEqual(1, five.Distinct().Count(), id + ": 5 frames, one pose");
            }
        }

        [UnityTest]
        public IEnumerator SoundOff_TheQuakeAndTheCelebration_PlayNoSound_TheWallsSoundOn_TheQuakeRumbles()
        {
            yield return Motion(ServicesSettings.MotionFull);
            UiCueService.Apply(new UiCueSettings { sound = true });
            UiCueService.SoundsOn = false;
            foreach (string id in new[] { "kit_r9_zone", "kit_r11" })
            {
                var h = PlayUse(id);
                yield return null;
                Assert.AreEqual(h.Cue, UiCueService.Last.Cue, id + ": its cue was asked");
                Assert.AreEqual("", UiCueService.Last.Sound, id + ": sound off, no sound");
                Assert.IsFalse(Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None).Any(s => s.isPlaying), id + ": no audio source plays");
                Demo.Stop();
                yield return For(0.1f);
            }
            UiCueService.SoundsOn = true;
            UiCueService.Apply(new UiCueSettings { sound = true });
            PlayUse("kit_r9_zone");
            yield return null;
            Assert.AreEqual((UiCueRule.Quake, "quake"), (UiCueService.Last.Cue, UiCueService.Last.Sound), "the quake's rumble (the Lab's quake_rumble)");
            Assert.IsNotNull(UiCueService.ClipOf("quake"), "its clip is in Resources");
        }

        [Test]
        public void Flashes_AtMostThreeASecond()
        {
            Assert.GreaterOrEqual(LifeRecipeRule.StepS(0.01), 1 / 3.0 - 1e-9, "a lamp step never faster than 3 a second");
            Assert.AreEqual(3, LifeRecipeRule.MaxFlashesPerSecond);
            Assert.IsEmpty(WallLifeFlashRule.Problems(WallLifeLooks.Seed.ToList()));
        }

        [UnityTest]
        public IEnumerator Close_GivesTheWallBack_FixtureMotionCameraAndPlaces()
        {
            var cam = Camera.main;
            var at = (cam.transform.position, cam.transform.rotation);
            string before = AppSettings.Service.Choice(ServicesSettings.MotionReduce);
            yield return Motion(ServicesSettings.MotionReduced);
            var h = PlayUse("kit_r6_place");
            yield return null;
            Assert.AreNotEqual(at.position, cam.transform.position, "precondition: the stage framed the place");
            Assert.AreEqual(PlaceState.WallAnimating, WorldLayer.Of(_session).StateOf("torre_de_belem"), "the wall animates: markers and labels away");
            Demo.Close();
            yield return null;
            Assert.IsTrue(h.Stopped, "the effect stops");
            Assert.IsEmpty(LifeShapes.Of(_session).Zones, "the fixture's shapes taken away");
            Assert.AreEqual(before, AppSettings.Service.Choice(ServicesSettings.MotionReduce), "the visitor's motion choice back");
            Assert.AreEqual((at.position, at.rotation), (cam.transform.position, cam.transform.rotation), "the camera where it stood");
            Assert.AreEqual(PlaceState.Rest, WorldLayer.Of(_session).StateOf("torre_de_belem"), "the places at rest");
        }
    }
}
