// Who stays in the world: the keep ladder and the study's flows.
// WorldKeepRule (U-WC2-SELECT-STUDY §2-§3): one case per ladder step, each with its planted twin (the same pieces without that step's fact) that turns the answer round; F1-F5 as tables (room for 3 floating),
// F1's step 4 and the hand-moved last resort through WorldArrangeRule (Rank, FixedRank), untagged = today's oldest-goes. Pure.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class WorldKeepRuleTests
    {
        private static KeepFacts F(int order, int imp = 0, bool pinned = false, bool active = false, bool moved = false, int? touched = null) =>
            new(order, imp, pinned, active, moved, touched);

        private static bool KeptOver(List<KeepFacts> pieces, int x, int y, bool anchored = false)
        {
            var rank = WorldKeepRule.Rank(pieces, anchored);
            return rank.IndexOf(x) > rank.IndexOf(y);
        }

        private static readonly (string step, List<KeepFacts> pieces, int x, int y, List<KeepFacts> planted, bool plantedAnchored)[] Ladder =
        {
            ("pinned over active", new() { F(0), F(1, 10, pinned: true), F(2, active: true) }, 1, 2, new() { F(0), F(1, 10), F(2, active: true) }, false),
            ("active over the hero", new() { F(0), F(1, 10, active: true) }, 1, 0, new() { F(0), F(1, 10) }, false),
            ("the hero over hand-moved, importance never demotes it", new() { F(0, 10), F(1, 1, moved: true) }, 0, 1, new() { F(0, 10), F(1, 1, moved: true) }, true),
            ("hand-moved over the rest", new() { F(0), F(1, 10, moved: true), F(2, 1) }, 1, 2, new() { F(0), F(1, 10), F(2, 1) }, false),
            ("importance group 1-3 over 4-6", new() { F(0), F(1, 2), F(2, 5) }, 1, 2, new() { F(0), F(1, 5), F(2, 5) }, false),
            ("importance group 4-6 over 7-10", new() { F(0), F(1, 6), F(2, 7) }, 1, 2, new() { F(0), F(1, 7), F(2, 7) }, false),
            ("a touch renews the age", new() { F(0), F(1, touched: 9), F(2) }, 1, 2, new() { F(0), F(1), F(2) }, false),
            ("the same age: the higher Order stays", new() { F(0), F(2, touched: 5), F(1, touched: 5) }, 1, 2, new() { F(0), F(1, touched: 5), F(2, touched: 5) }, false),
        };

        [Test]
        public void TheLadder_EachStepKeepsItsPiece_AndItsPlantedTwinTurnsTheAnswerRound()
        {
            foreach (var (step, pieces, x, y, planted, plantedAnchored) in Ladder)
            {
                Assert.IsTrue(KeptOver(pieces, x, y), step + ": kept longer");
                Assert.IsFalse(KeptOver(planted, x, y, plantedAnchored), step + ": planted (without its fact) goes red");
            }
        }

        [Test]
        public void TheHero_IsThePinned_ElseTheFirstLaid_NeverAMovedOne_AndAnchoredThereIsNone()
        {
            Assert.AreEqual(0, WorldKeepRule.Hero(new List<KeepFacts> { F(3), F(5, 1) }), "the first laid");
            Assert.AreEqual(1, WorldKeepRule.Hero(new List<KeepFacts> { F(3), F(5, 10, pinned: true) }), "the pinned one");
            Assert.AreEqual(1, WorldKeepRule.Hero(new List<KeepFacts> { F(3, moved: true), F(5) }), "never a moved one");
            var v = WorldKeepRule.Values(new List<KeepFacts> { F(0), F(1) }, anchored: true);
            Assert.IsFalse(v.Contains(-1), "anchored: the snapped anchor is the hero, no member is");
            Assert.AreEqual(-1, WorldKeepRule.Values(new List<KeepFacts> { F(0), F(1) })[0], "the hero's value is the lowest (ArrangeInput.Hero)");
        }

        [Test]
        public void Groups_FollowDepth_NoneIsOne()
        {
            CollectionAssert.AreEqual(new[] { 0, 0, 0, 0, 1, 1, 1, 2, 2, 2, 2 }, Enumerable.Range(0, 11).Select(WorldKeepRule.Group).ToArray(), "1-3 › 4-6 › 7-10; none (0) = 1");
            Assert.AreEqual(ShownRule.Threshold("quick"), 3, "the groups are Depth's levels");
        }

        private sealed class World
        {
            public readonly List<(string id, KeepFacts f)> Floats = new();
            public readonly int Room;
            private int _order;

            public World(int room) => Room = room;

            public List<string> Arrive(string id, int imp = 0, bool pinned = false)
            {
                var gone = new List<string>();
                var existing = Floats.FindIndex(p => p.id == id);
                if (existing >= 0)
                {
                    var e = Floats[existing].f;
                    Floats[existing] = (id, new KeepFacts(e.Order, e.Importance, pinned || e.Pinned, false, e.Moved, ++_order));
                }
                else Floats.Add((id, new KeepFacts(++_order, imp, pinned)));
                int active = existing >= 0 ? existing : Floats.Count - 1;
                while (Floats.Count(p => !p.f.Moved) > Room)
                {
                    var free = Floats.Select((p, i) => (p, i)).Where(t => !t.p.f.Moved).ToList();
                    var facts = free.Select(t => new KeepFacts(t.p.f.Order, t.p.f.Importance, t.p.f.Pinned, t.i == active, false, t.p.f.Touched)).ToList();
                    int k = free[WorldKeepRule.Rank(facts)[0]].i;
                    gone.Add(Floats[k].id);
                    Floats.RemoveAt(k);
                    if (k < active) active--;
                }
                return gone;
            }

            public void Move(string id)
            {
                int i = Floats.FindIndex(p => p.id == id);
                var e = Floats[i].f;
                Floats[i] = (id, new KeepFacts(e.Order, e.Importance, e.Pinned, false, true, e.Touched));
            }

            public void Remove(string id) => Floats.RemoveAll(p => p.id == id);

            public string[] Seen => Floats.Select(p => p.id).ToArray();
        }

        private static readonly (string id, int imp)[] About = { ("B1", 1), ("B2", 2), ("B3", 5), ("B4", 6), ("B5", 3), ("B6", 0) };

        [Test]
        public void F1_About_FloatingOnly_TheLowerGroupGoesFirst_ThenTheOldest_AndUntaggedIsToday()
        {
            var w = new World(3);
            var back = About.Select(b => w.Arrive(b.id, b.imp)).ToList();
            CollectionAssert.AreEqual(new[] { "", "", "", "B3", "B4", "B2" }, back.Select(g => string.Join(",", g)).ToArray(), "steps 1-6: who goes back");
            CollectionAssert.AreEquivalent(new[] { "B1", "B5", "B6" }, w.Seen, "after step 6");
            w.Remove("B5");
            CollectionAssert.IsEmpty(w.Arrive("B4", 6), "step 8: B4's slot crosses again, room");
            CollectionAssert.AreEquivalent(new[] { "B1", "B6", "B4" }, w.Seen, "B3 never comes back by itself");

            var today = new World(3);
            var old = About.Select(b => today.Arrive(b.id)).ToList();
            CollectionAssert.AreEqual(new[] { "", "", "", "B2", "B3", "B4" }, old.Select(g => string.Join(",", g)).ToArray(), "untagged: the oldest non-hero goes, as today");
        }

        [Test]
        public void F2_ItemPage_TheItemStays_AndThePieceTheGuideShows()
        {
            var w = new World(3);
            w.Arrive("P", pinned: true);
            w.Arrive("L1");
            w.Arrive("L2");
            CollectionAssert.AreEqual(new[] { "L1" }, w.Arrive("L3"), "step 3: L1 goes (oldest); P pinned");
            CollectionAssert.AreEqual(new[] { "L2" }, w.Arrive("L1", pinned: true), "step 4: the Guide shows L1, L2 goes");
            CollectionAssert.AreEquivalent(new[] { "P", "L3", "L1" }, w.Seen);
        }

        [Test]
        public void F3_ASnappedItem_PinnedNotCounted_OneSnappedBesides_ThenImportance()
        {
            var snaps = new List<WorldVerb> { WorldVerb.Snap };
            var facts = new List<KeepFacts> { F(1, pinned: true) };
            CollectionAssert.IsEmpty(WorldBudgetRule.Over(snaps, WorldVerb.Snap, facts), "step 3: B7 snaps beside the pinned P");
            snaps.Add(WorldVerb.Snap);
            facts.Add(F(5, 2));
            CollectionAssert.AreEqual(new[] { 1 }, WorldBudgetRule.Over(snaps, WorldVerb.Snap, facts), "step 4: B8 sends B7 back, never P");
            var w = new World(3);
            w.Arrive("B1", 1);
            w.Arrive("B2", 2);
            w.Arrive("B3", 5);
            CollectionAssert.AreEqual(new[] { "B3" }, w.Arrive("B4", 6), "step 5: B3 (imp 5) goes");
        }

        [Test]
        public void F4_AHandMovedPiece_Stays_TheOthersGoFirst()
        {
            var w = new World(3);
            w.Arrive("B1", 1);
            w.Arrive("B2", 2);
            w.Arrive("B3", 5);
            w.Move("B2");
            CollectionAssert.IsEmpty(w.Arrive("B4", 6), "step 2: B2 is Fixed, nobody goes");
            CollectionAssert.AreEqual(new[] { "B3" }, w.Arrive("B5", 3), "step 3: B3 (group 4-6)");
            CollectionAssert.AreEqual(new[] { "B4" }, w.Arrive("B6", 0), "step 3: then B4");
            CollectionAssert.AreEqual(new[] { "B5" }, w.Arrive("B7", 2), "step 4: B5, the oldest of group 1-3");
            CollectionAssert.AreEquivalent(new[] { "B1", "B2", "B6", "B7" }, w.Seen, "B2 (moved) stays");
        }

        [Test]
        public void F5_DepthQuick_OnlyOneToThreePrint_SoTheWorldHoldsOnlyThem()
        {
            var w = new World(3);
            foreach (var (id, imp) in About.Where(b => ShownRule.Importance(new ShownTags { imp = b.imp }) <= ShownRule.Threshold("quick"))) w.Arrive(id, imp);
            CollectionAssert.AreEquivalent(new[] { "B1", "B5", "B6" }, w.Seen, "Quick: B1, B2, B5, B6 print; B2 goes (oldest of 1-3)");
            Assert.IsTrue(w.Seen.All(id => ShownRule.Importance(new ShownTags { imp = About.First(b => b.id == id).imp }) <= 3), "no 4-10 piece");
        }

        private static ArrangeInput Gallery(int n, int atMost) => new()
        {
            Area = new ScreenRect(24, 80, 772, 746),
            Pieces = Enumerable.Range(0, n).Select(i => new ArrangePiece("B" + (i + 1), 40 * 0.205 * 51, 40 * 0.205 * 51 * 0.75)).ToList(),
            PtPerCm = 51,
            Gap = 8,
            Shares = new ArrangeShares(ArrangeShares.OverlapDefault, ArrangeShares.MaxDefault, ArrangeShares.LayerCmDefault, atMost: atMost),
        };

        [Test]
        public void F1Step4_ThroughTheArrangement_B3GoesBack_TheHeroAndTheNewcomerStay()
        {
            var input = Gallery(4, 3);
            input.Rank = WorldKeepRule.Values(new List<KeepFacts> { F(1, 1), F(2, 2), F(3, 5), F(4, 6, active: true) });
            var a = WorldArrangeRule.Of(input);
            CollectionAssert.AreEqual(new[] { 2 }, a.Back, "B3 goes back (group 4-6, older than the newcomer)");
            Assert.AreEqual(0, a.Slots[0].Value.Tier, "B1 the hero");
            var today = Gallery(4, 3);
            CollectionAssert.AreEqual(new[] { 1 }, WorldArrangeRule.Of(today).Back, "no rank: the oldest non-hero, as today");
        }

        private static ArrangeInput Cornered(bool ranked, double rank = 0)
        {
            var input = new ArrangeInput
            {
                Area = new ScreenRect(0, 0, 400, 400),
                Pieces = new List<ArrangePiece> { new("hero", 200, 150), new("new", 200, 150) },
                Fixed = new List<ScreenRect> { new(0, 0, 400, 330) },
                PtPerCm = 10,
                Gap = 8,
                Shares = new ArrangeShares(0, 0, ArrangeShares.LayerCmDefault),
            };
            if (ranked) input.FixedRank = new List<double> { rank };
            return input;
        }

        [Test]
        public void F4Step4_TheHandMoved_GoBackOnlyAsTheLastResort_NeverAPinnedOne()
        {
            var seam = WorldArrangeRule.Of(Cornered(false));
            Assert.IsTrue(seam.Back.Contains(1) && seam.FixedBack.Count == 0, "precondition: no room for the newcomer beside the moved piece, and no FixedRank = today (moved never go)");
            var last = WorldArrangeRule.Of(Cornered(true));
            CollectionAssert.AreEqual(new[] { 0 }, last.FixedBack, "the moved piece goes back so the newcomer gets in");
            Assert.IsFalse(last.Back.Contains(1), "the newcomer is in");
            CollectionAssert.IsEmpty(WorldArrangeRule.Of(Cornered(true, double.PositiveInfinity)).FixedBack, "a pinned moved piece never goes");
        }

        [Test]
        public void Merge_OneEntry_IsItsMostKeptFacts()
        {
            var m = WorldKeepRule.Merge(new[] { F(4, 7, touched: 9), F(2, 3, pinned: true) });
            Assert.AreEqual((2, 3, true, 9), (m.Order, m.Importance, m.Pinned, m.Touched));
        }
    }
}
