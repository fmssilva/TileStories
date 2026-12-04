// Tests for EffectBudgetRule: the build check and the budget
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // test11v [build] (tools/effects_check.js on the tree, a look without Calm, a wall over its budget) and test13z's ambient cost (the
    // Lab's core/effects.js effectProblems, effectCost, effectAlone)
    [Category("Services")]
    public class ServicesEffectBudgetTests
    {
        [Test]
        public void Build_TheLabsLooksAndTheWallsUses_NoProblem_WithinTheBudget()
        {
            var problems = EffectBudgetRule.Problems(LabEffectFixture.Looks(), LabEffectFixture.WallUses(), 25);
            Assert.IsEmpty(problems, string.Join("; ", problems));
        }

        [Test]
        public void Build_ALookWithoutItsCalmForm_ItsStill_ItsCostOrItsCue_FailsNamed()
        {
            var looks = LabEffectFixture.Looks();
            var rise = looks.First(l => l.Id == "rise");
            rise.Calm = EffectFormDecl.Missing;
            Assert.AreEqual("Rise (entrance): no Calm form", EffectBudgetRule.Problems(looks, null, null).Single());
            rise.Calm = EffectFormDecl.Same;
            var bad = LabEffectFixture.Look("rise", "", "entrance", "huge", "never", EffectFormDecl.Same, EffectFormDecl.Missing, "");
            looks.Add(bad);
            Assert.AreEqual("rise (entrance): its id rise is taken|rise (entrance): no Reduced form|rise (entrance): no still|rise (entrance): no cost class|rise (entrance): no cue",
                string.Join("|", EffectBudgetRule.Problems(looks, null, null)), "a look with no name is named by its id");
            Assert.AreEqual("X (sparkles): no such kind",
                EffectBudgetRule.Problems(new List<EffectLookFacts> { LabEffectFixture.Look("x", "X", "sparkles", "light", "view", EffectFormDecl.Same, EffectFormDecl.Same, "x") }, null, null).Single());
        }

        [Test]
        public void Build_AWallOverItsBudget_Fails_AUseWithNoLookFails()
        {
            var looks = LabEffectFixture.Looks();
            Assert.AreEqual("the wall's uses cost 7, over its budget of 2", EffectBudgetRule.Problems(looks, LabEffectFixture.WallUses(), 2).Single());
            Assert.IsEmpty(EffectBudgetRule.Problems(looks, LabEffectFixture.WallUses(), 7), "at its budget is within it");
            var uses = LabEffectFixture.WallUses();
            uses.Add(LabEffectFixture.Use("ow9", "wl_gone", "view"));
            Assert.AreEqual("a use picks wl_gone, which no look has", EffectBudgetRule.Problems(looks, uses, null).Single());
        }

        [Test]
        public void Cost_AMomentsUse_AMapLayerOnItsButton_AndATimeUseOutOfItsWhen_CountAlone()
        {
            var looks = LabEffectFixture.Looks();
            Assert.AreEqual(7, EffectBudgetRule.Cost(LabEffectFixture.WallUses(), looks), "birds 2, the guest 1, the sky 2, the carriage 2; the lanterns and today's streets alone");
            var lanterns = LabEffectFixture.WallUses();
            lanterns.Single(u => u.Id == "ow_lanterns").WhenFitsHome = true;
            Assert.AreEqual(8, EffectBudgetRule.Cost(lanterns, looks), "the lanterns at home count in the resting budget");
            Assert.AreEqual(0, EffectBudgetRule.Cost(new List<EffectUseFacts> { LabEffectFixture.Use("m", "wl_walkers", "moment") }, looks), "a moment's use counts with its moment");
            Assert.AreEqual(2, EffectBudgetRule.Cost(new List<EffectUseFacts> { LabEffectFixture.Use("w", "wl_walkers", "view") }, looks));
            Assert.AreEqual(1, EffectBudgetRule.Cost(new List<EffectUseFacts> { LabEffectFixture.Use("s", "ml_streets", "view") }, looks), "a map layer counts unless cued Button");
            Assert.AreEqual(4, EffectBudgetRule.Cost(new List<EffectUseFacts> { LabEffectFixture.Use("t", "wl_night", "time", whenFitsHome: true), LabEffectFixture.Use("t2", "wl_night", "time", whenFitsHome: false) }, looks),
                "a Time and date use out of its When counts alone; at home it counts (heavy 4)");
            Assert.IsTrue(EffectBudgetRule.Alone(LabEffectFixture.Use("s", "ml_streets", "button"), looks.First(l => l.Id == "ml_streets")));
            Assert.IsFalse(EffectBudgetRule.Alone(LabEffectFixture.Use("b", "wl_birds", "button"), looks.First(l => l.Id == "wl_birds")), "only a map layer's button");
        }
    }
}
