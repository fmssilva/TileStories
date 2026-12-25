// The gallery wall: 4 formats × 1..10 pieces, the limits, steadiness, data.
// WorldArrangeRule on the study's free areas (U-WC2-STUDY5: points, points per screen cm, screen cm per wall cm) with its 10 sample pieces and an all-40 cm mix: the counts the study measured, hero stays, 80/60 %, floor, layers, 30 % on a small piece, the ladder, the oldest non-hero back; Broken on every solve and on a planted case per limit;
// the steady walk (adds and removes with Was) moves pieces only at relief steps, its count written to the output; anchor, obstacles, no area, roles; app/world.json › arrange read with defaults. Pure.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class WorldArrangeRuleTests
    {
        private const double Gap = 8;

        private static readonly (string name, ScreenRect area, double ppc, double k, int[] counts)[] Formats =
        {
            ("phone portrait", new ScreenRect(16, 74, 358, 420), 61, 0.109, new[] { 1, 2, 3, 3, 3, 3, 3, 3, 3, 3 }),
            ("phone landscape", new ScreenRect(16, 60, 760, 268), 61, 0.177, new[] { 1, 2, 3, 3, 3, 4, 3, 4, 4, 3 }),
            ("tablet portrait", new ScreenRect(24, 80, 772, 746), 51, 0.205, new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }),
            ("tablet landscape", new ScreenRect(24, 76, 1132, 514), 51, 0.221, new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }),
        };

        private static readonly (double aspect, double cm)[] Study =
        {
            (720 / 405.0, 50), (720 / 539.0, 40), (675 / 900.0, 35), (896 / 579.0, 45), (720 / 414.0, 40),
            (845 / 573.0, 40), (720 / 540.0, 30), (520 / 264.0, 45), (720 / 539.0, 35), (675 / 900.0, 30),
        };

        private static readonly (double aspect, double cm)[] Forty = Enumerable.Repeat((4 / 3.0, 40.0), 10).ToArray();

        private static List<ArrangePiece> Pieces((double aspect, double cm)[] mix, int n, double ppc, double k, int from = 0) =>
            Enumerable.Range(from, n).Select(i => { var (a, cm) = mix[i % mix.Length]; double w = cm * k * ppc; return new ArrangePiece("p" + i, w, w / a); }).ToList();

        private static ArrangeInput In(ScreenRect area, List<ArrangePiece> pieces, double ppc, ScreenRect? anchor = null, List<ScreenRect> obstacles = null, Arrangement was = null) =>
            new() { Area = area, Pieces = pieces, PtPerCm = ppc, Gap = Gap, Anchor = anchor, Obstacles = obstacles ?? new List<ScreenRect>(), Was = was };

        private static Arrangement Solve(ArrangeInput i, string what)
        {
            var a = WorldArrangeRule.Of(i);
            CollectionAssert.IsEmpty(WorldArrangeRule.Broken(a, i), what + ": no limit broken");
            return a;
        }

        [Test]
        public void FourFormats_OneToTen_TheStudysCounts_HeroStays_TiersFloorLayers_NothingBroken()
        {
            foreach (var (name, area, ppc, k, counts) in Formats)
                for (int n = 1; n <= 10; n++)
                {
                    string what = name + " × " + n;
                    var pieces = Pieces(Study, n, ppc, k);
                    var a = Solve(In(area, pieces, ppc), what);
                    Assert.AreEqual(counts[n - 1], a.Placed, what + ": as many as the study measured (relief " + a.Relief + ", overlap " + a.Overlap + ")");
                    Assert.AreEqual(n - a.Placed, a.Back.Count, what + ": the rest back");
                    Assert.IsFalse(a.Back.Contains(0), what + ": the first piece is the hero, never sent back");
                    var hero = a.Slots[0].Value;
                    Assert.AreEqual(0, hero.Tier, what + ": the hero");
                    Assert.AreEqual(0, hero.DepthCm, 1e-9, what + ": the hero at the front layer (10 cm)");
                    if (a.Relief < ArrangeRelief.Hero)
                        foreach (var s in a.Slots.Where(s => s.HasValue).Select(s => s.Value).Skip(1))
                            Assert.Less(s.Rect.W * s.Rect.H, hero.Rect.W * hero.Rect.H + 1e-6, what + ": never a grid of equals: the hero is the largest");
                    var forty = Solve(In(area, Pieces(Forty, n, ppc, k), ppc), what + " (all 40 cm)");
                    Assert.LessOrEqual(forty.Placed, ArrangeShares.AtMostDefault, what + ": at most 10");
                    Assert.GreaterOrEqual(forty.Placed, 1, what + ": at least the hero");
                }
        }

        [Test]
        public void TheLadder_LessAir_MoreOverlap_Smaller_Deeper_ThenTheOldestNonHeroBack_NewcomerInItsSlot()
        {
            var (_, area, ppc, k, _) = Formats[0];
            var seen = new List<ArrangeRelief>();
            for (int n = 1; n <= 6; n++) seen.Add(Solve(In(area, Pieces(Study, n, ppc, k), ppc), "phone × " + n).Relief);
            Assert.AreEqual(ArrangeRelief.None, seen[0], "one piece: room");
            Assert.AreEqual(ArrangeRelief.Back, seen[5], "six on a phone: some go back");
            for (int i = 1; i < seen.Count; i++) Assert.GreaterOrEqual((int)seen[i], (int)seen[i - 1], "the ladder only climbs as pieces are added: " + string.Join(",", seen));
            var four = Solve(In(area, Pieces(Study, 4, ppc, k), ppc), "4");
            CollectionAssert.AreEqual(new[] { 1 }, four.Back, "the oldest non-hero goes back first");
            var shares = new ArrangeShares(0.1, 0.1, 5);
            var tight = WorldArrangeRule.Of(new ArrangeInput { Area = new ScreenRect(0, 0, 200, 120), Pieces = Pieces(Forty, 3, 61, 0.109), PtPerCm = 61, Gap = Gap, Shares = shares });
            Assert.LessOrEqual(tight.Overlap, 0.1 + 1e-9, "Overlap at most caps the ladder");
        }

        [Test]
        public void TheFloorWins_OverTheRealSize_TooFar_AndTheCeilingIsTheRealSize()
        {
            var area = Formats[2].area;
            var far = Pieces(Forty, 3, 51, 0.02);
            var a = Solve(In(area, far, 51), "far away");
            Assert.IsTrue(a.TooFar, "a real size under 3 cm: the floor wins, the pill asks to come closer");
            foreach (var s in a.Slots.Where(s => s.HasValue).Select(s => s.Value))
                Assert.GreaterOrEqual(System.Math.Max(s.Rect.W, s.Rect.H), 3 * 51 - 0.5, "3 cm on the long side");
            var near = Solve(In(area, Pieces(Forty, 2, 51, 0.2), 51), "near");
            Assert.IsFalse(near.TooFar);
            Assert.LessOrEqual(near.Slots[0].Value.Scale, 1 + 1e-9, "never above its real size");
            Assert.AreEqual(1, near.Slots[1].Value.Tier, "the second piece at the 80 % tier");
        }

        [Test]
        public void Layers_TheHeroAtTheFront_TheOthersOneAndTwoLayersBehindIt_Alternating()
        {
            var (_, area, ppc, k, _) = Formats[3];
            var a = Solve(In(area, Pieces(Study, 6, ppc, k), ppc), "tablet × 6");
            var depths = a.Slots.Select(s => s.Value.DepthCm).ToList();
            Assert.AreEqual(0, depths[0], 1e-9);
            CollectionAssert.AreEquivalent(new[] { 5.0, 10.0 }, depths.Skip(1).Distinct().ToList(), "15 and 20 cm off the wall: " + string.Join(",", depths));
        }

        [Test]
        public void TheSteadyWalk_AddingAndRemoving_MovesPiecesOnlyAtReliefSteps()
        {
            int addMoves = 0, steps = 0, removeMoves = 0;
            var log = new List<string>();
            foreach (var mix in new[] { Study, Forty })
                foreach (var (name, area, ppc, k, _) in Formats)
                {
                    Arrangement was = null;
                    var pieces = new List<ArrangePiece>();
                    for (int n = 1; n <= 10; n++)
                    {
                        pieces = pieces.Where(p => was == null || !was.Back.Contains(pieces.IndexOf(p))).ToList();
                        pieces.Add(Pieces(mix, 1, ppc, k, n - 1)[0]);
                        var a = Solve(In(area, pieces.ToList(), ppc, was: was), name + " add " + n);
                        if (n > 1 && mix == Study) { steps++; if (a.Moved > 0) addMoves++; }
                        if (a.Moved > 0) Assert.AreNotEqual(ArrangeRelief.None, a.Relief, name + " add " + n + ": a piece moved only at a relief step");
                        log.Add(name + " +" + n + " " + a.Relief + " moved " + a.Moved);
                        was = a;
                    }
                    pieces = pieces.Where(p => !was.Back.Contains(pieces.IndexOf(p))).ToList();
                    while (pieces.Count > 1)
                    {
                        pieces.RemoveAt(pieces.Count - 1);
                        var a = Solve(In(area, pieces.ToList(), ppc, was: was), name + " remove to " + pieces.Count);
                        removeMoves += a.Moved;
                        Assert.AreEqual(0, a.Moved, name + " removing the newest: the others stay");
                        was = a;
                    }
                }
            TestContext.WriteLine("steady walk (study mix): pieces moved in " + addMoves + " of " + steps + " add steps; removes moved " + removeMoves + "\n" + string.Join("\n", log));
            Assert.AreEqual(36, steps);
            Assert.LessOrEqual(addMoves, 13, "moves in at most 13 of the 36 add steps, each a relief step (the list-only rule: 15; the 2nd and 3rd piece shrink the hero on every format)");
        }

        [Test]
        public void ASnappedAnchor_StaysPut_IsCoverableLikeTheHero_UpToTheLaddersMax()
        {
            foreach (var (name, area, ppc, k, _) in Formats)
            {
                double w = 40 * k * ppc;
                double h = System.Math.Min(w * 0.75, area.H * 0.55);
                var anchor = new ScreenRect(area.L + area.W / 2 - h / 1.5, area.T + 8, h * 4 / 3, h);
                for (int n = 1; n <= 3; n++)
                {
                    var i = In(area, Pieces(Study, n, ppc, k, 1), ppc, anchor);
                    var a = Solve(i, name + " anchor + " + n);
                    Assert.IsTrue(a.Placed >= 1, name + ": at least one float beside it");
                    double covered = a.Slots.Where(s => s.HasValue).Sum(s => Over(anchor, s.Value.Rect));
                    Assert.LessOrEqual(covered, ArrangeShares.MaxDefault + 0.01, name + ": the anchor covered at most the ladder's max");
                    Assert.IsTrue(a.Slots.Where(s => s.HasValue).All(s => s.Value.Tier > 0), "the anchor is the hero; every float is a satellite");
                }
            }
        }

        private static double Over(ScreenRect a, ScreenRect by)
        {
            double w = System.Math.Min(a.Right, by.Right) - System.Math.Max(a.L, by.L), h = System.Math.Min(a.Bottom, by.Bottom) - System.Math.Max(a.T, by.T);
            return w > 0 && h > 0 ? w * h / (a.W * a.H) : 0;
        }

        [Test]
        public void APieceTheVisitorMoved_KeepsItsPlace_IsCoveredAtMostHalfTheShareASide_UpToTheMax()
        {
            var (_, area, ppc, k, _) = Formats[2];
            double w = 40 * k * ppc;
            var moved = new ScreenRect(area.L + 20, area.T + 20, w, w * 0.75);
            var i = In(area, Pieces(Study, 4, ppc, k), ppc);
            i.Fixed.Add(moved);
            var a = Solve(i, "tablet + a moved piece");
            Assert.Greater(a.Placed, 1, "the gallery is laid round it");
            double covered = a.Slots.Where(s => s.HasValue).Sum(s => Over(moved, s.Value.Rect));
            Assert.LessOrEqual(covered, ArrangeShares.MaxDefault + 0.01, "covered at most the ladder's max: " + covered);
            var free = Solve(In(area, Pieces(Study, 4, ppc, k), ppc, obstacles: new List<ScreenRect> { moved }), "as an obstacle");
            Assert.IsTrue(free.Slots.Where(s => s.HasValue).All(s => !WorldArrangeRule.Meets(s.Value.Rect, moved)), "an obstacle (the Guide) is never covered");
        }

        [Test]
        public void Rank_TheDefaultIsTheOrderLaid_AGivenRankPicksTheHeroAndWhoGoesBack()
        {
            var (_, area, ppc, k, _) = Formats[0];
            var pieces = Pieces(Study, 6, ppc, k);
            var plain = WorldArrangeRule.Of(In(area, pieces, ppc));
            var i = In(area, pieces, ppc);
            i.Rank = Enumerable.Range(0, 6).Select(x => (double)x).ToList();
            var same = WorldArrangeRule.Of(i);
            CollectionAssert.AreEqual(plain.Back, same.Back, "the default rank = the order laid: nothing changes");
            for (int x = 0; x < 6; x++) Assert.AreEqual(plain.Slots[x].HasValue, same.Slots[x].HasValue);
            i.Rank = new List<double> { 5, 0, 1, 2, 3, 4 };
            var ranked = Solve(i, "ranked");
            Assert.AreEqual(0, ranked.Slots[1].Value.Tier, "the lowest rank is the hero");
            Assert.IsFalse(ranked.Back.Contains(0), "the highest rank stays");
        }

        [Test]
        public void Broken_APlantedCasePerLimit_GoesRed()
        {
            var (_, area, ppc, k, _) = Formats[2];
            var i = In(area, Pieces(Study, 3, ppc, k), ppc, obstacles: new List<ScreenRect> { new(area.Right - 40, area.Bottom - 40, 30, 30) });
            var good = WorldArrangeRule.Of(i);
            CollectionAssert.IsEmpty(WorldArrangeRule.Broken(good, i), "precondition: the solve is clean");
            Arrangement Plant(System.Action<Arrangement> change)
            {
                var a = new Arrangement();
                a.Slots.AddRange(good.Slots);
                a.Ids.AddRange(good.Ids);
                a.Back.AddRange(good.Back);
                change(a);
                return a;
            }
            ArrangeSlot S(int n) => good.Slots[n].Value;
            ArrangeSlot With(ArrangeSlot s, ScreenRect r, double? depth = null, int? tier = null) => new(r, s.Scale, depth ?? s.DepthCm, tier ?? s.Tier);
            var cases = new (string limit, Arrangement a)[]
            {
                ("outside", Plant(a => a.Slots[1] = With(S(1), new ScreenRect(area.L - 50, S(1).Rect.T, S(1).Rect.W, S(1).Rect.H)))),
                ("obstacle", Plant(a => a.Slots[1] = With(S(1), new ScreenRect(area.Right - 60, area.Bottom - 60, S(1).Rect.W * 0.2, S(1).Rect.H * 0.2)))),
                ("floor", Plant(a => a.Slots[2] = With(S(2), new ScreenRect(S(2).Rect.L, S(2).Rect.T, 2 * ppc, 1.5 * ppc)))),
                ("ceiling", Plant(a => a.Slots[0] = With(S(0), new ScreenRect(area.L, area.T, i.Pieces[0].W * 1.3, i.Pieces[0].H * 1.3)))),
                ("tier", Plant(a => a.Slots[2] = With(S(2), new ScreenRect(S(2).Rect.L, S(2).Rect.T, i.Pieces[2].W * 0.95, i.Pieces[2].H * 0.95)))),
                ("layers", Plant(a => a.Slots[1] = With(S(1), S(1).Rect, depth: 7))),
                ("covered", Plant(a => a.Slots[1] = With(S(1), new ScreenRect(S(0).Rect.L + 2, S(0).Rect.T + 2, S(1).Rect.W, S(1).Rect.H)))),
                ("hero", Plant(a => { a.Slots[0] = null; a.Back.Add(0); })),
                ("cap", Plant(a => { })),
            };
            foreach (var (limit, a) in cases)
            {
                var input = limit == "cap" ? In(area, i.Pieces, ppc, obstacles: i.Obstacles) : i;
                if (limit == "cap") input.Shares = new ArrangeShares(0.1, 0.5, 5, 3, 2);
                CollectionAssert.Contains(WorldArrangeRule.Broken(a, input), limit, "a planted " + limit + " goes red");
            }
            var small = new ArrangeInput { Area = new ScreenRect(0, 0, 600, 600), PtPerCm = 50, Gap = Gap, Pieces = new List<ArrangePiece> { new("a", 300, 200), new("b", 160, 120), new("c", 160, 120) } };
            var sa = new Arrangement();
            sa.Ids.AddRange(new[] { "a", "b", "c" });
            sa.Slots.Add(new ArrangeSlot(new ScreenRect(0, 0, 300, 200), 1, 0, 0));
            sa.Slots.Add(new ArrangeSlot(new ScreenRect(320, 0, 160, 120), 1, 5, 1));
            sa.Slots.Add(new ArrangeSlot(new ScreenRect(320, 40, 96, 72), 0.6, 10, 2));
            CollectionAssert.Contains(WorldArrangeRule.Broken(sa, small), "small", "a 3 cm piece more than 30 % covered goes red");
        }

        [Test]
        public void NoArea_EveryPieceGoesBack_NotSolved_NeverASilentEmptySlot()
        {
            var (_, _, ppc, k, _) = Formats[0];
            var a = WorldArrangeRule.Of(In(new ScreenRect(0, 0, 0, 300), Pieces(Study, 2, ppc, k), ppc));
            Assert.IsFalse(a.Solved, "no free area: not solved, the layer tries again");
            CollectionAssert.AreEqual(new[] { 0, 1 }, a.Back);
            var b = WorldArrangeRule.Of(In(new ScreenRect(0, 0, 300, 40), Pieces(Study, 2, ppc, k), ppc));
            Assert.IsTrue(b.Solved);
            Assert.AreEqual(2, b.Slots.Count(s => s.HasValue) + b.Back.Count, "every piece has a slot or goes back");
        }

        [Test]
        public void Roles_AMovedPieceIsAnObstacle_AReturningOneIsNot_ASnappedOneAnchors_AFloatIsArranged()
        {
            Assert.AreEqual(ArrangeRole.Member, WorldArrangeRule.RoleOf(false, false, false, false), "an untouched float");
            Assert.AreEqual(ArrangeRole.Obstacle, WorldArrangeRule.RoleOf(false, true, false, false), "a float the visitor moved: not arranged (it keeps its place; WorldLayer hands it as Fixed)");
            Assert.AreEqual(ArrangeRole.Obstacle, WorldArrangeRule.RoleOf(false, true, true, true), "a snapped piece the visitor moved");
            Assert.AreEqual(ArrangeRole.None, WorldArrangeRule.RoleOf(true, false, false, false), "a returning piece: nothing");
            Assert.AreEqual(ArrangeRole.None, WorldArrangeRule.RoleOf(true, true, true, true), "returning wins over moved");
            Assert.AreEqual(ArrangeRole.Anchor, WorldArrangeRule.RoleOf(false, false, true, true), "a snapped piece");
            Assert.AreEqual(ArrangeRole.Obstacle, WorldArrangeRule.RoleOf(false, false, true, false), "on its way to its spot, or resting away");
        }

        [Test]
        public void Obstacles_TheGuideAndTheSideRows_AreKeptClear()
        {
            var (_, area, ppc, k, _) = Formats[2];
            var guide = new ScreenRect(area.L, area.T, 120, 120);
            var i = In(area, Pieces(Study, 3, ppc, k), ppc, obstacles: new List<ScreenRect> { guide });
            var a = Solve(i, "with the Guide");
            foreach (var s in a.Slots.Where(s => s.HasValue)) Assert.IsFalse(WorldArrangeRule.Meets(s.Value.Rect, guide), "clear of the Guide");
            Assert.IsTrue(WorldArrangeRule.Meets(new ScreenRect(0, 0, 10, 10), new ScreenRect(12, 0, 10, 10), 4), "Meets by a gap");
            Assert.IsFalse(WorldArrangeRule.Meets(new ScreenRect(0, 0, 10, 10), new ScreenRect(12, 0, 10, 10), 1));
        }

        [Test]
        public void Obstacles_LeavingNoRoom_SendEveryPieceBack_NeverOverTheGuideOrTheDock()
        {
            var (_, area, ppc, k, _) = Formats[0];
            var all = new ScreenRect(area.L - 4, area.T - 4, area.W + 8, area.H + 8);
            var a = Solve(In(area, Pieces(Study, 3, ppc, k), ppc, obstacles: new List<ScreenRect> { all }), "no room");
            Assert.AreEqual(0, a.Placed, "no room clear of the obstacles: none laid over them");
            Assert.AreEqual(3, a.Back.Count, "all back to the dock");
        }

        [Test]
        public void TheSteadyWalk_WithASnappedAnchor_AHandMovedPiece_AndTheGuide_EverySolvePassesBroken()
        {
            foreach (var (name, area, ppc, k, _) in Formats)
            {
                double w = 40 * k * ppc, h = System.Math.Min(w * 0.75, area.H * 0.4);
                var anchor = new ScreenRect(area.L + area.W / 2 - h * 2 / 3, area.T + 8, h * 4 / 3, h);
                var moved = new ScreenRect(area.Right - w * 0.5, area.Bottom - w * 0.4, w * 0.5, w * 0.375);
                var guide = new ScreenRect(area.L, area.Bottom - 60, 60, 60);
                foreach (bool anchored in new[] { true, false })
                {
                    Arrangement was = null;
                    var pieces = new List<ArrangePiece>();
                    for (int n = 1; n <= 6; n++)
                    {
                        pieces = pieces.Where(p => was == null || !was.Back.Contains(pieces.IndexOf(p))).ToList();
                        pieces.Add(Pieces(Study, 1, ppc, k, n - 1)[0]);
                        var i = In(area, pieces.ToList(), ppc, anchored ? anchor : null, new List<ScreenRect> { guide }, was);
                        i.Fixed.Add(moved);
                        string what = name + (anchored ? " anchor" : "") + " + moved + " + n;
                        var a = Solve(i, what);
                        if (a.Moved > 0) Assert.AreNotEqual(ArrangeRelief.None, a.Relief, what + ": moved only at a relief step");
                        foreach (var s in a.Slots.Where(s => s.HasValue))
                        {
                            Assert.IsFalse(WorldArrangeRule.Meets(s.Value.Rect, guide), what + ": clear of the Guide");
                            if (anchored) Assert.LessOrEqual(WorldArrangeRule.Share(s.Value.Rect, anchor), a.Overlap + 1e-6, what + ": the anchor covered by one limit, the arrangement's overlap");
                        }
                        was = a;
                    }
                }
            }
        }

        [Test]
        public void AnAnchorMidArea_NoRoomBelow_TheFloatGoesAbove()
        {
            var area = new ScreenRect(16, 68, 358, 489);
            var anchor = new ScreenRect(103.8, 264.8, 182.3, 110.7);
            var pieces = new List<ArrangePiece> { new("a", 228.6, 128.5), new("b", 183.1, 137.1), new("c", 161.3, 213.3) };
            var a = Solve(In(area, pieces, 160 / 2.54, anchor), "a portrait newcomer under a mid-area anchor");
            Assert.IsTrue(a.Slots[2].HasValue, "the newest stays");
            Assert.LessOrEqual(a.Slots[2].Value.Rect.Bottom, anchor.T + anchor.H / 2, "laid above the anchor, the room below too short");
        }

        [Test]
        public void TooFar_IsRecomputedWhenTheSlotsAreKept()
        {
            var (_, area, ppc, k, _) = Formats[0];
            var tiny = new List<ArrangePiece> { new("t0", 2 * k * ppc, 1.5 * k * ppc) };
            var a = Solve(In(area, tiny, ppc), "a 2 cm piece");
            Assert.IsTrue(a.TooFar, "raised to the floor: too far");
            var big = new List<ArrangePiece> { new("t0", 2 * k * ppc, 1.5 * k * ppc), Pieces(Study, 1, ppc, k)[0] };
            var kept = Solve(In(area, big, ppc, was: a), "kept + one");
            Assert.AreEqual(kept.Slots.Any(s => s.HasValue && s.Value.Scale > 1.02), kept.TooFar, "TooFar read from the kept slots, not copied");
        }

        [Test]
        public void TheData_ArrangeReadWithDefaults_TheWallWins_ABadSetFallsBack_OldFilesLoad()
        {
            var d = WorldClassResolver.ArrangeOf(null);
            Assert.AreEqual((0.1, 0.5, 5.0, 3.0, 10), (d.Overlap, d.Max, d.LayerCm, d.MinCm, d.AtMost), "the framework's");
            var app = new AppWorldDocument();
            app.arrange.overlap = 0.2f;
            app.arrange.step_cm = 4f;
            app.arrange.min_cm = 2.5f;
            var wall = new WorldDocument();
            wall.arrange.step_cm = 6f;
            wall.arrange.at_most = 6f;
            var r = WorldClassResolver.ArrangeOf(wall, app);
            Assert.AreEqual(0.2, r.Overlap, 1e-6, "the App tab's");
            Assert.AreEqual(0.5, r.Max, 1e-6, "empty: the framework's");
            Assert.AreEqual(6, r.LayerCm, 1e-6, "the wall's wins");
            Assert.AreEqual(2.5, r.MinCm, 1e-6);
            Assert.AreEqual(6, r.AtMost);
            wall.arrange.at_most = 40f;
            Assert.AreEqual(ArrangeShares.AtMostDefault, WorldClassResolver.ArrangeOf(wall, app).AtMost, "over the cap of 10: the framework's set");
            var old = JsonUtility.FromJson<AppWorldDocument>("{\"format\":\"app.world\",\"version\":1,\"placing\":{\"snap_overlap\":0.3}}");
            Assert.IsNotNull(old.arrange, "an old file without arrange loads");
            Assert.IsTrue(old.arrange.IsEmpty);
            var round = JsonUtility.FromJson<AppWorldDocument>(JsonUtility.ToJson(app));
            Assert.AreEqual(2.5f, round.arrange.min_cm, 1e-6, "arrange round-trips");
        }
    }
}
