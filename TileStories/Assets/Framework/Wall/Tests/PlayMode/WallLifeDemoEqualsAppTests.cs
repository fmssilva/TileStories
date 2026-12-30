// The 1.2.7 demo plays what the app will.
// The same entry, content only, the same drawing. For every fixture use, the demo's ▶ and a plain call a client makes (the use on its place or zone, or the recipe on its target) give the same pieces,
// materials, seats, places, block values and particle caps; a token change reaches both at once; Close leaves the wall and motion.reduce as found.
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Wall")]
    public class WallLifeDemoEqualsAppTests : WallLifeKitFixture
    {
        private LifeHandle App(WallLifeKitDemo.Use u)
        {
            var target = Demo.TargetOf(u);
            return target.WallBound && target.Plate == null ? WallLife.Play(u.use, u.place, _session) : WallLife.Play(u.use.look, target, u.use.cue);
        }

        [UnityTest]
        public IEnumerator EveryFixtureUse_TheDemoAndAPlainCall_DrawTheSame()
        {
            Assert.AreEqual(17, Demo.Uses.Count, "precondition: every recipe but R8 on its targets");
            int compared = 0;
            foreach (var u in Demo.Uses)
            {
                var shown = PlayUse(u.use.id);
                Assert.IsNotNull(shown, u.use.id + ": the demo plays it");
                var demo = Signature(shown);
                Demo.Stop();
                yield return null;
                var app = App(u);
                Assert.IsNotNull(app, u.use.id + ": the plain call plays it");
                try
                {
                    CollectionAssert.AreEqual(demo, Signature(app), u.use.id + ": the same drawing");
                    Assert.Greater(app.Pieces.Count, 0, u.use.id + ": something is drawn");
                    compared++;
                }
                finally
                {
                    app.Stop();
                }
                yield return null;
            }
            Assert.AreEqual(17, compared);
        }

        [UnityTest]
        public IEnumerator ATokenChange_ReachesTheDemoAndASecondCopy_Together()
        {
            var theme = ThemeController.Load(ThemeController.DefaultThemeKey);
            const string token = LifeLook.Prefix + "light";
            var shown = PlayUse("kit_r4");
            var second = WallLife.Play(LifeRecipeRule.Lights, Demo.TargetOf(Demo.Uses[Demo.IndexOf("kit_r4")]));
            string before = WallLifeKitDemo.Shared(theme, token, null);
            try
            {
                Assert.IsNotNull(second, "precondition: a second copy plays beside the demo's");
                yield return null;
                Assert.AreEqual(shown.Look.Light, second.Look.Light, "one look");
                WallLifeKitDemo.Shared(theme, token, "#FF0000");
                for (int i = 0; i < 3; i++) yield return null;
                Assert.AreEqual(Color.red, shown.Look.Light, "the demo repaints with the new value");
                Assert.AreEqual(Color.red, second.Look.Light, "the second copy too, the same frame");
            }
            finally
            {
                WallLifeKitDemo.Shared(theme, token, before);
                second?.Stop();
            }
        }

        [UnityTest]
        public IEnumerator Close_LeavesTheWallAndTheVisitorsMotion_AsFound()
        {
            string motion = AppSettings.Service.Choice(ServicesSettings.MotionReduce);
            int children = _session.MarkerSpawnRoot.childCount;
            yield return Motion(ServicesSettings.MotionReduced);
            var shown = PlayUse("kit_r6_item");
            Assert.IsNotNull(shown);
            Assert.AreEqual(ServicesSettings.MotionReduced, Demo.MotionPicked, "the stage's motion");
            Demo.Close();
            yield return null;
            Assert.IsTrue(shown.Stopped, "the effect stops");
            Assert.AreEqual(motion, AppSettings.Service.Choice(ServicesSettings.MotionReduce), "the visitor's motion back");
            Assert.IsEmpty(LifeShapes.Of(_session).Zones, "the fixture's zones are gone");
            Assert.AreEqual(children, _session.MarkerSpawnRoot.childCount, "no host or piece left on the wall");
            Assert.IsEmpty(EffectDirector.Of(_session).Life.Handles.Where(h => !h.Stopped), "nothing left on the clock");
        }
    }
}
