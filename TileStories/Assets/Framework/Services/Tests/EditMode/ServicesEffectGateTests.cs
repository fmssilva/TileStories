// Tests for EffectGateRule: the visitor gate's forms
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // test11v [resolve]'s gate (the Lab's core/effects.js effectGate, over services/motion.js's kind table)
    [Category("Services")]
    public class ServicesEffectGateTests
    {
        private static readonly MotionResolved[] Levels = { LabEffectFixture.Follow, LabEffectFixture.Calm, LabEffectFixture.Reduced };

        private static EffectLookFacts L(string id) => LabEffectFixture.Looks().First(l => l.Id == id);

        private static string G(string id, MotionResolved m, ReducedTransition r = ReducedTransition.Fade, EffectForm? floor = null)
        {
            var g = EffectGateRule.Gate(L(id), m, r, floor);
            return g.Form + "/" + g.How;
        }

        [Test]
        public void Gate_OnlyLowers_EveryLookLevelFadesOrCutsAndFloor()
        {
            int n = 0;
            var bad = new List<string>();
            foreach (var look in LabEffectFixture.Looks())
            foreach (ReducedTransition red in Enum.GetValues(typeof(ReducedTransition)))
            foreach (var floor in new EffectForm?[] { null, EffectForm.Full, EffectForm.Calm, EffectForm.Reduced, EffectForm.Still })
            {
                var prev = EffectForm.Full;
                foreach (var m in Levels)
                {
                    var g = EffectGateRule.Gate(look, m, red, floor);
                    n++;
                    if (g.Form < prev || (floor.HasValue && g.Form < floor.Value)) bad.Add(look.Id + " " + MotionRule.LevelOf(m) + " " + red + " " + floor + " " + g.Form);
                    if (g.Form > prev) prev = g.Form;
                }
            }
            Assert.Greater(n, 600);
            Assert.IsEmpty(bad, string.Join("; ", bad.Take(6)));
        }

        [Test]
        public void Gate_TheKindsCell_ALoopStillsAtCalm_AnEntranceFadesOrCutsAtReduced_AFeedbackPlaysAtCalm()
        {
            Assert.AreEqual("Full/Play", G("rise", LabEffectFixture.Follow));
            Assert.AreEqual("Calm/Play", G("rise", LabEffectFixture.Calm), "an entrance keeps playing at Calm, in its Calm form");
            Assert.AreEqual("Reduced/Fade", G("rise", LabEffectFixture.Reduced));
            Assert.AreEqual("Reduced/Cut", G("rise", LabEffectFixture.Reduced, ReducedTransition.Cut));
            Assert.AreEqual("Still/Off", G("self_zoom", LabEffectFixture.Calm), "Calm stills a loop the visitor did not start (Slow Zoom)");
            Assert.AreEqual("Still/Off", G("wl_birds", LabEffectFixture.Calm));
            Assert.AreEqual("Calm/Play", G("mk_found", LabEffectFixture.Calm), "the marker's found ring names its own kind, feedback: Calm keeps it");
            Assert.AreEqual("Reduced/Cut", G("mk_found", LabEffectFixture.Reduced, ReducedTransition.Cut));
            Assert.AreEqual("Calm/Play", G("wl_night", LabEffectFixture.Calm), "a repaint names transition: it plays at Calm, where its kind's loop would stop");
            Assert.AreEqual("Reduced/Play", G("e_wave", LabEffectFixture.Reduced), "an edge never moves: its Reduced form, as it is");
            Assert.AreEqual("Reduced/Play", G("tod_night", LabEffectFixture.Reduced), "a grade never moves");
            Assert.AreEqual("Calm/Play", G("tap_floating", LabEffectFixture.Calm));
        }

        [Test]
        public void Gate_AFloorMovesRightNeverLeft_AStillDeclarationIsTheStill()
        {
            Assert.AreEqual("Still/Still", G("rise", LabEffectFixture.Follow, floor: EffectForm.Still));
            Assert.AreEqual("Reduced/Cut", G("rise", LabEffectFixture.Follow, ReducedTransition.Cut, EffectForm.Reduced), "a floor at Reduced cuts under Cuts");
            Assert.AreEqual("Reduced/Fade", G("rise", LabEffectFixture.Follow, floor: EffectForm.Reduced));
            Assert.AreEqual("Calm/Play", G("rise", LabEffectFixture.Follow, floor: EffectForm.Calm));
            Assert.AreEqual("Reduced/Fade", G("rise", LabEffectFixture.Reduced, floor: EffectForm.Full), "a floor never makes it louder");
            var stillCalm = LabEffectFixture.Look("sc", "Still at Calm", "entrance", "light", "view", EffectFormDecl.Still, EffectFormDecl.Still, "at rest");
            var g = EffectGateRule.Gate(stillCalm, LabEffectFixture.Calm, ReducedTransition.Fade);
            Assert.AreEqual("Still/Play", g.Form + "/" + g.How, "an entrance plays at Calm, but this look declares its Calm form still");
            g = EffectGateRule.Gate(stillCalm, LabEffectFixture.Reduced, ReducedTransition.Fade);
            Assert.AreEqual("Still/Fade", g.Form + "/" + g.How);
            g = EffectGateRule.Gate(stillCalm, LabEffectFixture.Follow, ReducedTransition.Fade);
            Assert.AreEqual("Full/Play", g.Form + "/" + g.How, "Full declares nothing");
        }

        [Test]
        public void Gate_ALookOfAnUnknownKindIsAnError()
        {
            var look = LabEffectFixture.Look("x", "X", "sparkles", "light", "view", EffectFormDecl.Same, EffectFormDecl.Same, "x");
            Assert.Throws<ArgumentException>(() => EffectGateRule.Gate(look, LabEffectFixture.Follow, ReducedTransition.Fade));
            Assert.AreEqual(20, EffectKinds.All.Count);
            Assert.IsTrue(EffectKinds.All.Where(k => k.Motion != null).All(k => MotionRule.Kinds.Any(m => m.Name == k.Motion)), "every kind's motion is one of MotionRule's kinds");
        }
    }
}
