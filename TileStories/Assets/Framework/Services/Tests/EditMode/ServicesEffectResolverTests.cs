// Tests for EffectResolver: a played effect's values
using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // test11v [resolve]'s values (the Lab's core/effects.js effectResolve, effectKnobs, effectMerge's form changes; the intensity, the
    // fade's duration and the easing name)
    [Category("Services")]
    public class ServicesEffectResolverTests
    {
        private static ResolvedEffect Resolve(string look, MotionResolved m, ReducedTransition r = ReducedTransition.Fade, string intensity = "", string cue = "") =>
            EffectResolver.Resolve(LabEffectFixture.Looks(), new EffectUseFacts { Look = look, Intensity = intensity, Cue = cue, Placement = "the roofs" }, m, r, 200);

        private static string K(ResolvedEffect e, params string[] knobs) => string.Join(",", knobs.Select(k => e.Knobs[k]));

        [Test]
        public void Resolve_ACardUse_TheLooksValues_ReducedNoTravelAndTheFade_CutsZero()
        {
            var full = Resolve("rise", LabEffectFixture.Follow);
            Assert.AreEqual("18,420,Full", K(full, "dist", "dur") + "," + full.Form);
            var red = Resolve("rise", LabEffectFixture.Reduced);
            Assert.AreEqual("none,0,200,0", K(red, "from", "dist", "dur", "stagger"));
            Assert.AreEqual(EffectForm.Reduced, red.Form);
            Assert.AreEqual(MotionForm.Fade, red.How);
            var cut = Resolve("rise", LabEffectFixture.Reduced, ReducedTransition.Cut);
            Assert.AreEqual("0", cut.Knobs["dur"]);
            Assert.AreEqual(MotionForm.Cut, cut.How);
            Assert.AreEqual(EffectForm.Still, Resolve("self_zoom", LabEffectFixture.Calm).Form, "Calm stills a loop");
            var looks = LabEffectFixture.Looks();
            EffectResolver.Resolve(looks, new EffectUseFacts { Look = "rise" }, LabEffectFixture.Reduced, ReducedTransition.Fade, 200);
            Assert.AreEqual("below,fade", looks.First(l => l.Id == "rise").Knobs["from"] + "," + looks.First(l => l.Id == "rise").Reduced.Changes["dur"],
                "the look itself is never changed");
        }

        [Test]
        public void Resolve_TheIntensityScalesAWallUsesStrength_NeverACardUses()
        {
            var wall = Resolve("pt_medallion", LabEffectFixture.Follow, intensity: "strong");
            Assert.AreEqual("1.12", wall.Knobs["effect_strength"], "0.8 x Strong 1.4");
            Assert.AreEqual("strong", wall.Intensity);
            Assert.AreEqual("0.48", Resolve("pt_medallion", LabEffectFixture.Follow, intensity: "soft").Knobs["effect_strength"], "0.8 x Soft 0.6");
            Assert.AreEqual("44", wall.Knobs["size_pt"], "only the strength knobs");
            var card = Resolve("rise", LabEffectFixture.Follow, intensity: "strong");
            Assert.AreEqual("18", card.Knobs["dist"]);
            Assert.AreEqual("normal", card.Intensity, "a card use takes no intensity");
            var calmPoint = LabEffectFixture.Look("pt_calm", "Calm halo", "point", "light", "view", EffectFormDecl.Change(("effect_strength", "0.18")), EffectFormDecl.Still,
                "the marker at rest", ("effect", "halo"), ("effect_strength", "0.8"));
            var calm = EffectResolver.Resolve(new[] { calmPoint }, new EffectUseFacts { Look = "pt_calm", Intensity = "strong" }, LabEffectFixture.Calm, ReducedTransition.Fade, 200);
            Assert.AreEqual(EffectForm.Calm, calm.Form);
            Assert.AreEqual("0.25", calm.Knobs["effect_strength"], "Calm's own value (0.18), then the intensity: 0.252 rounds to 0.25");
            Assert.AreEqual(EffectForm.Still, Resolve("wl_flow_river", LabEffectFixture.Calm).Form,
                "a Wall Life loop is still at Calm (ambient loop): the Lab's Calm form of the river (flow 0.18) is never reached (PORT_MAP section 14)");
            Assert.AreEqual("normal", Resolve("pt_medallion", LabEffectFixture.Follow, intensity: "loud").Intensity, "an unknown intensity is Normal");
        }

        [Test]
        public void Resolve_AnEdgeKeepsItsValues_ARegionsNestedKnob_TheMapsRevealTime_NoLookNull()
        {
            var edge = Resolve("e_wave", LabEffectFixture.Reduced, ReducedTransition.Cut);
            Assert.AreEqual("30,Reduced", edge.Knobs["h"] + "," + edge.Form);
            var region = Resolve("rg_soft", LabEffectFixture.Calm);
            Assert.AreEqual("none,draw_on", K(region, "motion.idle.preset", "motion.intro.preset"), "Calm: no idle, the intro kept");
            var map = Resolve("ml_streets", LabEffectFixture.Reduced);
            Assert.AreEqual("fade,200", K(map, "reveal", "reveal_s"), "the map layer's duration knob is its reveal time");
            var mapCut = Resolve("ml_streets", LabEffectFixture.Reduced, ReducedTransition.Cut);
            Assert.AreEqual("0", mapCut.Knobs["reveal_s"]);
            Assert.IsNull(Resolve("zz", LabEffectFixture.Follow));
            Assert.IsNull(EffectResolver.Resolve(LabEffectFixture.Looks(), null, LabEffectFixture.Follow, ReducedTransition.Fade, 200));
        }

        [Test]
        public void Resolve_TheCueThePlacementAndTheEasingName()
        {
            var own = Resolve("rise", LabEffectFixture.Follow);
            Assert.AreEqual("view", own.Cue, "the look's cue");
            Assert.AreEqual("out-cubic", own.Ease, "the motions catalogue's out is Unity's out-cubic");
            Assert.AreEqual("the roofs", own.Placement);
            Assert.AreEqual(420, own.Number("dur"));
            Assert.AreEqual("step", Resolve("wl_birds", LabEffectFixture.Follow, cue: "step").Cue, "the use's own cue");
            Assert.AreEqual("", Resolve("wl_birds", LabEffectFixture.Follow).Ease, "a look with no easing");
        }
    }
}
