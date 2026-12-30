// Tests for WallLifeLookRule and WallLifeTriggerRule.
// Wall Life's looks as data, read into M2's effect rules (the gate, the budget). The kind's knobs, M2 decision 11's unreachable Calm values, when and how long a use plays (wall-life.js lifeTrigger, lifeShowcase, lifeRunLen).
// U-LIFE-KIT-1: the seed names roles and sets no look on a kit part; a wall's look never overrides a look knob (the Library drops it).
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class WallLifeLookRuleTests
    {
        private static readonly MotionResolved Follow = new MotionResolved(false, false, MotionReason.None);
        private static readonly MotionResolved Calm = new MotionResolved(false, true, MotionReason.Wall);

        private static List<EffectDefinition> M3Looks()
        {
            var looks = LabWallFixture.Looks();
            foreach (var l in looks) WallLifeLookRule.DropUnreachableCalm(l);
            return looks;
        }

        [Test]
        public void Facts_AreM2s_TheKnobsAFlatMap_EachFormDeclared()
        {
            var night = WallLifeLookRule.Facts(LabWallFixture.Looks().Single(l => l.id == "wl_night"));
            Assert.AreEqual(("Night repaint", "wall life", "transition", "heavy", "view"), (night.Name, night.Kind, night.Motion, night.Cost, night.Cue));
            Assert.AreEqual("2.4", night.Knobs["wipe_s"]);
            Assert.AreEqual(EffectFormKind.Same, night.Calm.Kind);
            Assert.AreEqual(("wipe_s", "0"), (night.Reduced.Changes.Single().Key, night.Reduced.Changes.Single().Value));
            Assert.AreEqual(EffectFormKind.Missing, WallLifeLookRule.FormOf(new LookForm()).Kind, "an undeclared form is missing: the build check names it");
            Assert.AreEqual(EffectFormKind.Same, WallLifeLookRule.FormOf(new LookForm { kind = LookForms.Changes }).Kind, "changes with no change are the knobs as they are");
            var u = WallLifeLookRule.UseFacts(LabWallFixture.WallUses().Single(x => x.id == "ow4"), true);
            Assert.AreEqual(("ow4", "wl_carriage", "view", "the quay at the left", true), (u.Id, u.Look, u.Cue, u.Placement, u.WhenFitsHome));
        }

        [Test]
        public void Problems_TheLabsLooks_TheSixUnreachableCalmValues_AndEveryLookKnobOnAKitPart_Named()
        {
            var looks = LabWallFixture.Looks();
            var problems = WallLifeLookRule.Problems(looks);
            var calm = problems.Where(p => p.EndsWith("its Calm form is still")).ToList();
            Assert.AreEqual(6, calm.Count, string.Join("; ", problems));
            Assert.Contains("Ships at the quay: its Calm values never play (Calm stills every loop): its Calm form is still", calm);
            Assert.Contains("Night repaint: Wipe (s) is a look: the Wall life kit's tokens own it (App > 1.2.7 Wall life kit)", problems);
            int lookKnobs = looks.Sum(l => l.knobs.Count(k => WallLifeLookRule.IsLook(l.knobs.FirstOrDefault(x => x.key == "part")?.value, k.key) && l.kind == WallLifeLookRule.Kind));
            Assert.Greater(lookKnobs, 10, "precondition: the Lab's looks set their own look");
            Assert.AreEqual(lookKnobs, problems.Count(p => p.Contains(" is a look: ")), string.Join("; ", problems));
            Assert.AreEqual(calm.Count + lookKnobs, problems.Count, "nothing else");
            Assert.IsFalse(problems.Any(p => p.StartsWith("Ships at the quay: ") && p.Contains(" is a look")), "an agent's size and speed are content, not the kit's look");
        }

        [Test]
        public void TheSeed_NamesItsRoles_AndSetsNoLookOnAKitPart()
        {
            foreach (var l in WallLifeLooks.Seed)
            {
                string part = l.knobs.Single(k => k.key == "part").value;
                Assert.IsFalse(l.knobs.Any(k => WallLifeLookRule.IsLook(part, k.key)), l.id + ": the kit's tokens own its look");
            }
            string Roles(string id) => WallLifeLooks.Seed.Single(l => l.id == id).knobs.Single(k => k.key == "roles").value;
            Assert.AreEqual(("river,tree,sky", "river,sky", "window,lamp", "tree,sail"), (Roles("wl_colour"), Roles("wl_flow_river"), Roles("wl_lanterns"), Roles("wl_curtain")));
            Assert.AreEqual(KnobType.Word, WallLifeLookRule.KnobOf("roles").Type);
            Assert.IsEmpty(WallLifeLookRule.Problems(WallLifeLooks.Seed.ToList()));
        }

        [Test]
        public void TheLibrary_AWallsLook_NeverOverridesALookKnob_ButKeepsItsContent()
        {
            var own = new List<EffectDefinition>
            {
                LabWallFixture.Look("wl_night", "Night repaint", "wall life", "transition", "heavy", "view", "same", "still", "x",
                    ("part", "repaint"), ("look", "night"), ("reveal", "grid"), ("wipe_s", 9), ("strength", 0.2), ("roles", "sky")),
                LabWallFixture.Look("wl_tram", "Tram passes", "wall life", "", "medium", "view", "still", "still", "x", ("part", "agent"), ("size_cm", 9)),
                LabWallFixture.Look("my_glow", "My glow", "wall life", "", "light", "time", "still", "still", "x", ("part", "glow"), ("color", "#FF0000"), ("roles", "lamp")),
            };
            var library = WallLifeLooks.Library(own);
            string Knob(string id, string key) => library.Single(l => l.id == id).knobs.FirstOrDefault(k => k.key == key)?.value;
            Assert.AreEqual(((string)null, (string)null, "grid", "sky"), (Knob("wl_night", "wipe_s"), Knob("wl_night", "strength"), Knob("wl_night", "reveal"), Knob("wl_night", "roles")),
                "the wall's repaint keeps its content, the kit keeps its look");
            Assert.AreEqual("9", Knob("wl_tram", "size_cm"), "an agent is not a kit part: its size is content");
            Assert.AreEqual(((string)null, "lamp"), (Knob("my_glow", "color"), Knob("my_glow", "roles")), "a wall's own kit look: no colour of its own");
            Assert.AreEqual("9", own[0].knobs.Single(k => k.key == "wipe_s").value, "the wall's record is not changed");
            Assert.AreEqual(WallLifeLooks.Seed.Count + 1, library.Count);
        }

        [Test]
        public void DropUnreachableCalm_TheSixBecomeStill_ATransitionKeepsItsCalm_ThenTheLibraryHasNoProblem()
        {
            var looks = LabWallFixture.Looks();
            var changed = looks.Where(WallLifeLookRule.DropUnreachableCalm).Select(l => l.id).ToArray();
            CollectionAssert.AreEquivalent(LabWallFixture.UnreachableCalm, changed, "M2 decision 11: the flows, the carriage, the ships, the walkers, the lanterns");
            Assert.IsTrue(looks.Where(l => changed.Contains(l.id)).All(l => l.calm.kind == LookForms.Still));
            Assert.IsEmpty(WallLifeLookRule.Problems(WallLifeLooks.Library(looks)), "through the library: the kit owns the look knobs");
            Assert.IsFalse(looks.Any(WallLifeLookRule.DropUnreachableCalm), "once");
            Assert.IsTrue(WallLifeLookRule.CalmReachable(WallLifeLookRule.Facts(looks.Single(l => l.id == "wl_night"))), "a repaint is a transition: it plays at Calm");
            Assert.IsFalse(WallLifeLookRule.CalmReachable(WallLifeLookRule.Facts(LabWallFixture.Looks().Single(l => l.id == "wl_ships"))));
            var mapLayer = LabWallFixture.Looks().Single(l => l.id == "ml_streets");
            Assert.IsTrue(WallLifeLookRule.CalmReachable(WallLifeLookRule.Facts(mapLayer)) && !WallLifeLookRule.DropUnreachableCalm(mapLayer), "a map layer's Calm plays: kept");
        }

        [Test]
        public void Problems_AKnobTheKindLacks_ANumberOutOfRange_NoTemplate_Named()
        {
            var bad = new List<EffectDefinition>
            {
                LabWallFixture.Look("a", "Fast tram", "wall life", "", "medium", "view", "still", "still", "x", ("part", "agent"), ("speed_cm_s", 70), ("wobble", 3)),
                LabWallFixture.Look("b", "", "wall life", "", "light", "view", "still", "still", "x", ("stay_s", "soon")),
                LabWallFixture.Look("c", "Spinner", "wall life", "", "light", "view", "still", "still", "x", ("part", "spin")),
                LabWallFixture.Look("d", "Not mine", "on tap", "", "light", "tap", "same", "same", "x", ("focus", "ring")),
            };
            CollectionAssert.AreEquivalent(new[]
            {
                "Fast tram: Speed (cm/s) 70 is outside 0.5 to 60", "Fast tram: the knob wobble is not a Wall Life knob",
                "b: no template", "b: Stays (s) is not a number", "Spinner: no such template \"spin\"",
            }, WallLifeLookRule.Problems(bad));
            Assert.AreEqual(KnobType.Switch, WallLifeLookRule.KnobOf("hide_on_card").Type);
            Assert.AreEqual("Every, from (s)", WallLifeLookRule.KnobOf("every_min_s").Word);
        }

        [Test]
        public void TheWallsAndThePalacesUses_WithinTheBudget25_ThroughM2sBudgetRule()
        {
            var looks = M3Looks().Select(WallLifeLookRule.Facts).ToList();
            var uses = LabWallFixture.WallUses().Concat(LabWallFixture.PalaceUses())
                .Select(u => WallLifeLookRule.UseFacts(u, !u.when.Any(t => t.axis == "day"))).ToList();
            var problems = EffectBudgetRule.Problems(looks, uses, 25);
            Assert.IsEmpty(problems, string.Join("; ", problems));
            Assert.AreEqual(16, EffectBudgetRule.Cost(uses, looks), "the wall's 7 (the lanterns and the streets alone), the palace's 3D 1, its ships 2, its living river 4, its layers 2; its moments alone");
            Assert.AreEqual("the wall's uses cost 16, over its budget of 15", EffectBudgetRule.Problems(looks, uses, 15).Single());
        }

        [Test]
        public void Trigger_FromTheTemplateAndTheCue()
        {
            Assert.AreEqual(LifeTrigger.Cue, WallLifeTriggerRule.Trigger("agent", "step"), "a tour step's moment");
            Assert.AreEqual(LifeTrigger.Cue, WallLifeTriggerRule.Trigger("repaint", "moment"));
            Assert.AreEqual(LifeTrigger.Cue, WallLifeTriggerRule.Trigger("flat", "line"));
            Assert.AreEqual(LifeTrigger.Focus, WallLifeTriggerRule.Trigger("hinged", "view"));
            Assert.AreEqual(LifeTrigger.Focus, WallLifeTriggerRule.Trigger("agent", "focus"));
            Assert.AreEqual(LifeTrigger.Reveal, WallLifeTriggerRule.Trigger("repaint", "view"));
            Assert.AreEqual("Loop,Loop,Loop", string.Join(",", new[] { "flat", "video", "flow" }.Select(p => WallLifeTriggerRule.Trigger(p, "view"))));
            Assert.AreEqual("Stand,Stand,Stand", string.Join(",", new[] { "layers", "sound", "glow" }.Select(p => WallLifeTriggerRule.Trigger(p, "time"))));
            Assert.AreEqual("Every,Every,Every", string.Join(",", new[] { "agent", "particles", "guest" }.Select(p => WallLifeTriggerRule.Trigger(p, "view"))));
        }

        [Test]
        public void RunS_PerTemplate_ParticlesCrossTheirSectionNotTheWall()
        {
            var k = new Dictionary<string, string> { { "speed_cm_s", "30" }, { "stay_s", "2.5" }, { "dur_s", "0.9" }, { "wipe_s", "2.4" } };
            Assert.AreEqual((360 + 60 / 3.8) / 30, WallLifeTriggerRule.RunS("particles", k, 0, 360), 1e-9, "the birds over zone 1's 3.6 m: 12.5 s, not 80 s over 23.9 m");
            Assert.AreEqual(100 / 30.0 + 0.6, WallLifeTriggerRule.RunS("agent", k, 100, 0), 1e-9);
            Assert.AreEqual(4, WallLifeTriggerRule.RunS("agent", k, 0, 0), "an agent with no path");
            Assert.AreEqual(3.9, WallLifeTriggerRule.RunS("guest", k, 0, 0), 1e-9);
            Assert.AreEqual(4, WallLifeTriggerRule.RunS("flat", k, 0, 0));
            Assert.AreEqual(3.8, WallLifeTriggerRule.RunS("hinged", k, 0, 0), 1e-9);
            Assert.AreEqual(6.4, WallLifeTriggerRule.RunS("repaint", k, 0, 0), 1e-9);
            Assert.AreEqual(2, WallLifeTriggerRule.RunS("video", k, 0, 0));
        }

        [Test]
        public void LifeUseOf_TheUseAsTheDirectorReadsIt_TheGatesStillUnderCalm()
        {
            var looks = M3Looks().Select(WallLifeLookRule.Facts).ToList();
            EffectLookFacts L(string id) => looks.Single(l => l.Id == id);
            LifeUse Of(EffectUse u, MotionResolved m) => WallLifeLookRule.LifeUseOf(u, L(u.look), EffectGateRule.Gate(L(u.look), m, ReducedTransition.Fade), "", 1, 0, 360);
            var birds = Of(LabWallFixture.WallUses()[0], Follow);
            Assert.AreEqual((LifeTrigger.Every, false, false, 6.0, 11.0), (birds.Trigger, birds.Showcase, birds.Still, birds.EveryMinS, birds.EveryMaxS));
            Assert.AreEqual((360 + 60 / 3.8) / 30, birds.RunS, 1e-9);
            Assert.IsTrue(Of(LabWallFixture.WallUses()[0], Calm).Still, "Calm stills the birds");
            var guest = Of(LabWallFixture.WallUses()[1], Follow);
            Assert.IsTrue(guest.HideOnCard);
            var ships = Of(LabWallFixture.PalaceUses()[1], Follow);
            Assert.AreEqual(LifeTrigger.Cue, ships.Trigger, "the palace's ships play at a tour step");
            Assert.AreEqual(LifeTrigger.Cue, Of(LabWallFixture.Use("w", "w", "wl_walkers", ""), Follow).Trigger, "a use with no cue takes its look's (In a moment)");
            var window = WallLifeLookRule.LifeUseOf(LabWallFixture.Use("w", "w", "wl_window", ""), L("wl_window"), EffectGateRule.Gate(L("wl_window"), Follow, ReducedTransition.Fade), "p", 0, 0, 0);
            Assert.AreEqual((LifeTrigger.Focus, true, 0.9, 0.0, true), (window.Trigger, window.Showcase, window.DurS, window.WipeS, window.CloseOnUnfocus), "its look's cue when the use has none");
            var night = WallLifeLookRule.LifeUseOf(LabWallFixture.Use("n", "n", "wl_night", "view"), L("wl_night"), EffectGateRule.Gate(L("wl_night"), Calm, ReducedTransition.Fade), "", 2, 0, 0);
            Assert.AreEqual((LifeTrigger.Reveal, true, false, 2.4, 2.0), (night.Trigger, night.Showcase, night.Still, night.WipeS, night.StartS), "a repaint still plays at Calm");
        }
    }
}
