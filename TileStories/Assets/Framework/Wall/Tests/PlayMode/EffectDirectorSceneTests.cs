// The effect director on the real wall: loops capped, the lost wall waits, heavy load calms
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    // EffectDirector on the real LivingRoomScene (M3h), attached by the session, stepping each real frame. LivingRoom has no Wall Life
    // data: the test hands it a test wall's record, one use per part the Lab draws (the seed's looks):
    //   - at most the policy's loops play in view at once, and some do;
    //   - lose the wall (the mock): every use waits ("the wall is out of view"); found again, they play;
    //   - the dev panel's heavy load (a planted 50 ms frame): after 2 s the loops drop to Calm (still), the guard's step reaches the tier.
    [Category("Wall")]
    public class EffectDirectorSceneTests : SearchSceneFixture
    {
        private EffectDirector Director => EffectDirector.Of(Session);
        private MockLocalizationProvider Mock => Session.GetComponent<MockLocalizationProvider>();

        private static WallLifeDocument TestWall() => new WallLifeDocument
        {
            uses = new[] { "wl_birds", "wl_tram", "wl_guest", "wl_curtain", "wl_flow_sky", "wl_flow_river", "wl_night", "wl_lanterns" }
                .Select(l => new EffectUse { id = "u_" + l, name = l, look = l, placement = new EffectPlacement { box = new List<float> { 0, 0, 60, 10 } } })
                .ToList(),
        };

        [UnityTearDown]
        public IEnumerator Back()
        {
            var d = Director;
            d.PlantedFrameMs = null;
            d.Use(new WallLifeDocument());
            Mock.Device = DeviceTracking.Tracking;
            Mock.LockEveryS = 0.5f;
            Mock.Lock();
            yield return Until(() => WallArSessionHost.Of(Session).ContentShown);
        }

        private static IEnumerator Until(System.Func<bool> done, float seconds = 4f)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (!done() && Time.realtimeSinceStartup < end) yield return null;
        }

        [UnityTest]
        public IEnumerator TheTestWall_AtMostThePolicysLoops_TheLostWallWaits_HeavyLoadCalms()
        {
            var d = Director;
            Assert.AreSame(d, Session.GetComponent<EffectDirector>(), "the session attaches its director");
            d.Use(TestWall());
            Assert.AreEqual(8, d.Player.Uses.Count, "precondition: the test wall's uses");
            int cap = DeviceTierRule.LoopsCap(AppDevice.State, d.Policy.loops, d.Policy.tiers);
            Assert.GreaterOrEqual(cap, 1, "precondition: a loop allowed");

            int most = 0, frames = 0;
            float end = Time.realtimeSinceStartup + 3f;
            while (Time.realtimeSinceStartup < end)
            {
                yield return null;
                most = Mathf.Max(most, WallLifeDirector.Playing(d.Player.States.Where(s => !s.Still)));
                frames++;
            }
            Assert.Greater(frames, 10, "precondition: frames stepped");
            Assert.Greater(most, 0, "some loop plays on the wall");
            Assert.LessOrEqual(most, cap, "never more loops in view than the policy and the tier allow");

            Mock.LockEveryS = 0f;
            Mock.LoseTracking();
            yield return Until(() => !WallArSessionHost.Of(Session).ContentShown, 3f);
            yield return null;
            Assert.IsTrue(d.Player.States.All(s => s.Paused == "the wall is out of view"), "the wall hidden: every use waits");
            Mock.Device = DeviceTracking.Tracking;
            Mock.LockEveryS = 0.5f;
            Mock.Lock();
            yield return Until(() => WallArSessionHost.Of(Session).ContentShown);
            yield return null;
            Assert.IsTrue(d.Player.States.All(s => s.Paused != "the wall is out of view"), "found again: they play");

            d.PlantedFrameMs = 50;
            yield return Until(() => d.Player.Guard.Steps > 0, 3.5f);
            Assert.AreEqual(1, d.Player.Guard.Steps, "2 s over 33 ms: one step");
            Assert.AreEqual(1, AppDevice.GuardSteps, "the guard's step reaches the tier");
            yield return null;
            Assert.IsTrue(d.Player.States.Where(s => s.Id == "u_wl_curtain" || s.Id == "u_wl_flow_sky").All(s => s.Still), "Calm stills the loops");
        }
    }
}
