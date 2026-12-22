using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The motion rule: the Lab's reduce, level, kinds and easing (test10r).
    [Category("Services")]
    public class ServicesMotionRuleTests
    {
        private static readonly MotionResolved Follow = new MotionResolved(false, false, MotionReason.None);
        private static readonly MotionResolved Calm = new MotionResolved(false, true, MotionReason.Wall);
        private static readonly MotionResolved Reduced = new MotionResolved(true, false, MotionReason.Wall);

        [Test]
        public void Rule_TheTwelveCases()
        {
            foreach (MotionLevel level in Enum.GetValues(typeof(MotionLevel)))
            foreach (MotionPick pick in Enum.GetValues(typeof(MotionPick)))
            foreach (bool phone in new[] { false, true })
            {
                var r = MotionRule.For(pick, level, phone);
                bool want = level == MotionLevel.Reduced || pick == MotionPick.Reduced || (pick == MotionPick.Phone && phone);
                bool calm = level == MotionLevel.Calm || pick == MotionPick.Calm;
                var why = level == MotionLevel.Reduced ? MotionReason.Wall : pick == MotionPick.Reduced ? MotionReason.Visitor
                    : pick == MotionPick.Phone && phone ? MotionReason.Phone : level == MotionLevel.Calm ? MotionReason.Wall
                    : pick == MotionPick.Calm ? MotionReason.Visitor : MotionReason.None;
                Assert.AreEqual(want, r.Reduce, level + " " + pick + " " + phone);
                Assert.AreEqual(calm, r.Calm, level + " " + pick + " " + phone);
                Assert.AreEqual(why, r.Why, level + " " + pick + " " + phone);
            }
        }

        [Test]
        public void Rule_ThePhoneTheVisitorAndTheWall()
        {
            Assert.AreEqual(MotionReason.Phone, MotionRule.For(MotionPick.Phone, MotionLevel.Follow, true).Why);
            Assert.IsFalse(MotionRule.For(MotionPick.Phone, MotionLevel.Follow, false).Reduce);
            Assert.AreEqual(MotionReason.Visitor, MotionRule.For(MotionPick.Reduced, MotionLevel.Follow, false).Why);
            Assert.AreEqual(MotionReason.Wall, MotionRule.For(MotionPick.Reduced, MotionLevel.Reduced, true).Why);
            var calm = MotionRule.For(MotionPick.Phone, MotionLevel.Calm, false);
            Assert.IsTrue(!calm.Reduce && calm.Calm && calm.Why == MotionReason.Wall, "Calm alone is not reduced");
            Assert.AreEqual(MotionLevel.Reduced, MotionRule.LevelOf(MotionRule.For(MotionPick.Phone, MotionLevel.Calm, true)), "reduced over calm");
        }

        private static Dictionary<string, MotionForm[]> Table() => MotionRule.Kinds.ToDictionary(k => k.Name, k => new[]
        {
            MotionRule.Of(k.Name, Follow, ReducedTransition.Fade), MotionRule.Of(k.Name, Calm, ReducedTransition.Fade),
            MotionRule.Of(k.Name, Reduced, ReducedTransition.Fade), MotionRule.Of(k.Name, Reduced, ReducedTransition.Cut),
        });

        [Test]
        public void Kinds_FollowPlaysEverything_CalmStopsOnlyTheLoopsVideoAndSpin()
        {
            var t = Table();
            Assert.AreEqual(16, t.Count);
            Assert.IsTrue(t.Values.All(v => v[0] == MotionForm.Play));
            Assert.AreEqual("3D auto-spin,ambient loop,video", string.Join(",", t.Where(p => p.Value[1] != MotionForm.Play).Select(p => p.Key).OrderBy(k => k, StringComparer.Ordinal)));
        }

        [Test]
        public void Kinds_Reduced_FadesOrCuts_TheRestByItsTable()
        {
            var t = Table();
            var moving = new[] { "transition", "entrance", "travel", "feedback" };
            Assert.IsTrue(moving.All(k => t[k][2] == MotionForm.Fade), "Under Reduce Motion = Fades");
            Assert.IsTrue(moving.All(k => t[k][3] == MotionForm.Cut), "Cuts");
            Assert.IsTrue(t.Keys.Except(moving).All(k => t[k][3] == t[k][2]), "nothing else changes with the option");
            Assert.AreEqual(MotionForm.Cut, t["scroll to"][2]);
            Assert.AreEqual(MotionForm.Cut, t["follow the voice"][2]);
            Assert.IsTrue(new[] { "ambient loop", "scroll effect", "follow the finger", "hand", "3D auto-spin" }.All(k => t[k][2] == MotionForm.Off));
            Assert.AreEqual(MotionForm.Still, t["mascot"][2]);
            Assert.AreEqual(MotionForm.Hold, t["cue"][2]);
            Assert.AreEqual(MotionForm.Play, t["progress"][2]);
            Assert.AreEqual(MotionForm.Still, t["video"][2]);
        }

        [Test]
        public void Kinds_TheGateOnlyEverPicksAQuieterForm()
        {
            int Loud(MotionForm f) => f == MotionForm.Play ? 3 : f == MotionForm.Fade ? 2 : f == MotionForm.Off ? 0 : 1;
            foreach (var p in Table())
            {
                Assert.GreaterOrEqual(Loud(p.Value[0]), Loud(p.Value[1]), p.Key);
                if (p.Value[1] != MotionForm.Play) Assert.GreaterOrEqual(Loud(p.Value[1]), Loud(p.Value[2]), p.Key);
            }
        }

        [Test]
        public void Kinds_TheEffectResolversSixExist_AndAnUnknownKindIsAnError()
        {
            var names = MotionRule.Kinds.Select(k => k.Name).ToList();
            foreach (var k in new[] { "ambient loop", "travel", "cue", "video", "3D auto-spin", "scroll effect" })
                Assert.Contains(k, names);
            var e = Assert.Throws<ArgumentException>(() => MotionRule.Of("sparkle", Follow, ReducedTransition.Fade));
            StringAssert.Contains("no motion kind \"sparkle\"", e.Message);
        }

        [Test]
        public void Parse_TheStoredOptions()
        {
            Assert.AreEqual(MotionLevel.Calm, MotionRule.ParseLevel("calm"));
            Assert.AreEqual(MotionLevel.Reduced, MotionRule.ParseLevel("reduced"));
            Assert.AreEqual(MotionLevel.Follow, MotionRule.ParseLevel(""));
            Assert.AreEqual(MotionPick.Reduced, MotionRule.ParsePick("reduced"));
            Assert.AreEqual(MotionPick.Phone, MotionRule.ParsePick("phone"));
        }

        [Test]
        public void Ease_UnitysNames_OvershootAndSpringBothOutBack()
        {
            Assert.AreEqual("out-back", MotionRule.EaseName("overshoot"));
            Assert.AreEqual("out-back", MotionRule.EaseName("spring"));
            Assert.AreEqual("in-out-cubic", MotionRule.EaseName("inout"));
            Assert.AreEqual("out-cubic", MotionRule.EaseName("out"));
            Assert.AreEqual("linear", MotionRule.EaseName("linear"));
            Assert.AreEqual("in-out-cubic", MotionRule.EaseName("in-out-cubic"));
            Assert.AreEqual("out-cubic", MotionRule.EaseName(""));
            Assert.AreEqual("out-cubic", MotionRule.EaseName("wobble"));
        }
    }
}
