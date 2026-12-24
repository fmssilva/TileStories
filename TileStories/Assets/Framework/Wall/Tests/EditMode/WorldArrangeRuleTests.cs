// The arrangement: 4 formats, overlap growth, anchor, roles, data.
// WorldArrangeRule on the free areas of a phone and a tablet, portrait and landscape (points): 2 columns, 3 in a row, 2×2, 3+1; 10 % → up to 50 % → the oldest back; a snapped anchor (4 formats) covered ≤ 10 % of its area, never its bar; depth steps; no area = all back; roles (moved = obstacle, returning = none); app/world.json › arrange read with defaults. Pure.
// The free areas are the camera's band between the bars and the open sheet; a piece's natural size is the same 40 cm piece seen from the same distance.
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
        private const double Bar = 56, Gap = 8, Floor = 96;

        private static readonly (string name, ScreenRect area, ArrangeBox piece, int cols)[] Formats =
        {
            ("phone portrait", new ScreenRect(16, 120, 358, 520), new ArrangeBox(185, 124, Bar), 2),
            ("phone landscape", new ScreenRect(60, 70, 724, 240), new ArrangeBox(185, 124, Bar), 3),
            ("tablet portrait", new ScreenRect(24, 120, 772, 760), new ArrangeBox(330, 220, Bar), 2),
            ("tablet landscape", new ScreenRect(24, 100, 1132, 560), new ArrangeBox(330, 220, Bar), 3),
        };

        private static Arrangement Of(ScreenRect area, int n, ArrangeBox piece, ScreenRect? anchor = null, List<ScreenRect> obstacles = null, ArrangeShares? shares = null) =>
            WorldArrangeRule.Of(area, Enumerable.Repeat(piece, n).ToList(), anchor, obstacles, new ScreenPoint(area.L + area.W / 2, area.T), shares ?? ArrangeShares.Default, Floor, Gap);

        private static void Inside(Arrangement a, ScreenRect area, string what)
        {
            foreach (var s in a.Slots.Where(s => s.HasValue).Select(s => s.Value.Rect))
            {
                Assert.GreaterOrEqual(s.L, area.L - 1e-6, what + ": inside the free area (left)");
                Assert.LessOrEqual(s.Right, area.Right + 1e-6, what + ": inside (right)");
                Assert.GreaterOrEqual(s.T, area.T - 1e-6, what + ": inside (top)");
                Assert.LessOrEqual(s.Bottom + Bar, area.Bottom + 1e-6, what + ": its bar inside too");
            }
        }

        private static void NoBarCovered(Arrangement a, string what)
        {
            var slots = a.Slots.Where(s => s.HasValue).Select(s => s.Value.Rect).ToList();
            foreach (var x in slots)
            {
                var bar = new ScreenRect(x.L, x.Bottom, x.W, Bar);
                foreach (var y in slots)
                    if (!y.Equals(x)) Assert.IsFalse(WorldArrangeRule.Meets(y, bar, -1e-6), what + ": no piece over a bar's strip");
            }
        }

        [Test]
        public void FourFormats_OneToFourFloating_TheGridGivesTheTallestPiece_TenPercentOverlap_NewestOnTop()
        {
            foreach (var (name, area, piece, cols) in Formats)
                for (int n = 1; n <= 4; n++)
                {
                    var a = Of(area, n, piece);
                    string what = name + " × " + n;
                    CollectionAssert.IsEmpty(a.Back, what + ": room for all");
                    Assert.AreEqual(0.1, a.Overlap, 1e-9, what + ": 10 % while there is room");
                    Assert.GreaterOrEqual(a.Columns, Mathf.Min(n, cols), what + ": as many columns as fit");
                    Inside(a, area, what);
                    NoBarCovered(a, what);
                    for (int i = 1; i < n; i++)
                    {
                        var older = a.Slots[i - 1].Value.Rect;
                        var newer = a.Slots[i].Value.Rect;
                        Assert.Greater(a.Slots[i].Value.DepthCm, a.Slots[i - 1].Value.DepthCm, what + ": each newer one 10 cm nearer");
                        Assert.AreEqual(10, a.Slots[i].Value.DepthCm - a.Slots[i - 1].Value.DepthCm, 1e-9, what);
                        if (i % a.Columns == 0) continue;
                        Assert.AreEqual(older.T, newer.T, 1e-6, what + ": one row");
                        Assert.Greater(newer.L, older.L, what + ": the newer to the right, over the older");
                        Assert.AreEqual(0.1, Share(older, newer), 1e-6, what + ": covers 10 % of the one before's area");
                    }
                    Assert.AreEqual(1, a.Slots[0].Value.Scale, 1e-6, what + ": at its own size while there is room");
                    Assert.IsTrue(a.Solved, what);
                }
        }

        private static double Share(ScreenRect under, ScreenRect over)
        {
            double w = System.Math.Max(0, System.Math.Min(under.Right, over.Right) - System.Math.Max(under.L, over.L));
            double h = System.Math.Max(0, System.Math.Min(under.Bottom, over.Bottom) - System.Math.Max(under.T, over.T));
            return under.W * under.H > 0 ? w * h / (under.W * under.H) : 0;
        }

        private static void Partition(Arrangement a, int n, string what)
        {
            for (int i = 0; i < n; i++)
                Assert.AreNotEqual(a.Slots[i].HasValue, a.Back.Contains(i), what + ": piece " + i + " has a slot or goes back, never neither");
            for (int i = 0; i < a.Back.Count; i++) Assert.AreEqual(i, a.Back[i], what + ": the oldest go back first");
        }

        [Test]
        public void TheFormats_PhonePortraitTwoColumns_LandscapeThreeInARow_Tablet2x2And3Plus1()
        {
            Assert.AreEqual((2, 2), Grid(Formats[0], 3), "phone portrait: 2 + 1");
            Assert.AreEqual((3, 1), Grid(Formats[1], 3), "phone landscape: 3 in a row");
            Assert.AreEqual((2, 2), Grid(Formats[2], 4), "tablet portrait: 2 × 2");
            Assert.AreEqual((3, 2), Grid(Formats[3], 4), "tablet landscape: 3 + 1");
            var a = Of(Formats[0].area, 3, Formats[0].piece);
            var top = a.Slots[0].Value.Rect;
            var under = a.Slots[2].Value.Rect;
            Assert.GreaterOrEqual(under.T, top.Bottom + Bar, "the second row below the first row's bars");
            Assert.AreEqual(Formats[0].area.L + Formats[0].area.W / 2, under.L + under.W / 2, 1e-6, "a short last row centred");
        }

        private static (int, int) Grid((string name, ScreenRect area, ArrangeBox piece, int cols) f, int n)
        {
            var a = Of(f.area, n, f.piece);
            return (a.Columns, a.Rows);
        }

        [Test]
        public void NoRoom_TheOverlapGrowsByTens_UpToFifty_ThenTheOldestGoesBack()
        {
            var piece = new ArrangeBox(185, 124, Bar);
            var tight = new ScreenRect(16, 120, 358, 200);
            var a = Of(tight, 3, piece);
            CollectionAssert.IsEmpty(a.Back, "three still fit");
            Assert.AreEqual(0.3, a.Overlap, 1e-9, "the overlap grew in 10 % steps until the pieces kept two touch targets");
            Assert.GreaterOrEqual(a.Slots[0].Value.Rect.H, Floor - 1e-6, "never under the floor");
            Assert.AreEqual(0.3, Share(a.Slots[0].Value.Rect, a.Slots[1].Value.Rect), 1e-6);
            Inside(a, tight, "tight");

            var tighter = new ScreenRect(16, 120, 250, 200);
            var b = Of(tighter, 3, piece);
            CollectionAssert.AreEqual(new[] { 0 }, b.Back, "not even at 50 %: the oldest goes back");
            Partition(b, 3, "tighter");
            Assert.IsNull(b.Slots[0], "the oldest has no slot");
            Assert.IsTrue(b.Slots[1].HasValue && b.Slots[2].HasValue, "the other two arranged");
            Assert.LessOrEqual(b.Overlap, 0.5 + 1e-9, "never over Overlap at most");
            Assert.GreaterOrEqual(b.Slots[1].Value.Rect.H, Floor - 1e-6);

            var one = Of(new ScreenRect(0, 0, 60, 60), 1, piece);
            CollectionAssert.IsEmpty(one.Back, "a single piece never goes back: it rests as large as it can");
            Assert.IsTrue(one.Slots[0].HasValue);

            var capped = Of(tighter, 3, piece, shares: new ArrangeShares(0.1, 0.2, 10));
            Assert.LessOrEqual(capped.Overlap, 0.2 + 1e-9, "Overlap at most from the data");
            Assert.IsNotEmpty(capped.Back);
        }

        [Test]
        public void ASnappedAnchor_StaysPut_TheFloatsGoRoundIt_CoveringAtMostTenPercentOfItsSides()
        {
            var portrait = Formats[0].area;
            var anchor = new ScreenRect(80, 130, 230, 155);
            var a = Round(portrait, 2, Formats[0].piece, anchor);
            Check(a, anchor, "portrait, room below");
            Assert.GreaterOrEqual(a.Slots[0].Value.Rect.T, anchor.Bottom + Bar, "below its bar");
            Assert.AreEqual(10, a.Slots[0].Value.DepthCm, 1e-9, "the first float 10 cm in front of the anchor");
            Assert.AreEqual(20, a.Slots[1].Value.DepthCm, 1e-9);

            var landscape = Formats[1].area;
            var mid = new ScreenRect(300, 80, 200, 130);
            var b = Round(landscape, 2, Formats[1].piece, mid);
            Check(b, mid, "landscape, a side room");
            Assert.IsTrue(b.Slots.All(s => s.Value.Rect.L >= mid.L + mid.W / 2 || s.Value.Rect.Right <= mid.L + mid.W / 2), "beside it, on one side");
        }

        private static ScreenRect BarOf(ScreenRect pic) => new(pic.L, pic.Bottom, pic.W, Bar);

        private static Arrangement Round(ScreenRect area, int n, ArrangeBox piece, ScreenRect pic) => Of(area, n, piece, pic, new List<ScreenRect> { BarOf(pic) });

        private static void Check(Arrangement a, ScreenRect pic, string what)
        {
            foreach (var s in a.Slots.Where(s => s.HasValue).Select(s => s.Value.Rect))
            {
                Assert.LessOrEqual(Share(pic, s), 0.1 + 1e-6, what + ": covers at most 10 % of the anchor's area: " + s.L + "," + s.T + "," + s.W + "," + s.H);
                Assert.IsFalse(WorldArrangeRule.Meets(s, BarOf(pic), -1e-6), what + ": never over its bar");
            }
        }

        [Test]
        public void FourFormats_ASnappedAnchor_OneToThreeFloats_AtMostTenPercentOfIt_NeverItsBar_InFrontOfIt()
        {
            foreach (var (name, area, piece, _) in Formats)
            {
                var pic = new ScreenRect(area.L + area.W / 2 - piece.W / 2, area.T + 10, piece.W, piece.H);
                for (int n = 1; n <= 3; n++)
                {
                    string what = name + " anchor + " + n;
                    var a = Round(area, n, piece, pic);
                    Assert.IsTrue(a.Solved, what);
                    Partition(a, n, what);
                    Assert.IsTrue(a.Slots[n - 1].HasValue, what + ": the newest always stays");
                    Check(a, pic, what);
                    Inside(a, area, what);
                    NoBarCovered(a, what);
                    int first = a.Back.Count;
                    for (int i = first; i < n; i++) Assert.AreEqual((i - first + 1) * 10, a.Slots[i].Value.DepthCm, 1e-9, what + ": 10 cm steps in front of the anchor");
                }
            }
        }

        [Test]
        public void NoArea_EveryPieceGoesBack_NotSolved_NeverASilentEmptySlot()
        {
            var a = Of(new ScreenRect(0, 0, 0, 300), 2, Formats[0].piece);
            Assert.IsFalse(a.Solved, "no free area: not solved, the layer tries again");
            CollectionAssert.AreEqual(new[] { 0, 1 }, a.Back);
            var b = Of(new ScreenRect(0, 0, 300, 40), 2, Formats[0].piece);
            Assert.IsTrue(b.Solved);
            Partition(b, 2, "no height under the bars");
            CollectionAssert.AreEqual(new[] { 0, 1 }, b.Back, "not even one fits over its bar strip: all back");
        }

        [Test]
        public void Roles_AMovedPieceIsAnObstacle_AReturningOneIsNot_ASnappedOneAnchors_AFloatIsArranged()
        {
            Assert.AreEqual(ArrangeRole.Member, WorldArrangeRule.RoleOf(false, false, false, false), "an untouched float");
            Assert.AreEqual(ArrangeRole.Obstacle, WorldArrangeRule.RoleOf(false, true, false, false), "a float the visitor moved");
            Assert.AreEqual(ArrangeRole.Obstacle, WorldArrangeRule.RoleOf(false, true, true, true), "a snapped piece the visitor moved");
            Assert.AreEqual(ArrangeRole.None, WorldArrangeRule.RoleOf(true, false, false, false), "a returning piece: nothing");
            Assert.AreEqual(ArrangeRole.None, WorldArrangeRule.RoleOf(true, true, true, true), "returning wins over moved");
            Assert.AreEqual(ArrangeRole.Anchor, WorldArrangeRule.RoleOf(false, false, true, true), "a snapped piece");
            Assert.AreEqual(ArrangeRole.Obstacle, WorldArrangeRule.RoleOf(false, false, true, false), "on its way to its spot, or resting away");
        }

        [Test]
        public void Obstacles_TheGuideAndTheSideRows_AreKeptClear()
        {
            var area = Formats[0].area;
            var guide = new ScreenRect(16, 120, 90, 90);
            var a = Of(area, 2, Formats[0].piece, obstacles: new List<ScreenRect> { guide });
            foreach (var s in a.Slots) Assert.IsFalse(WorldArrangeRule.Meets(s.Value.Rect, guide), "clear of the Guide: " + s.Value.Rect.L + "," + s.Value.Rect.T);
            Inside(a, area, "with the Guide");
            var near = WorldArrangeRule.Of(area, new List<ArrangeBox> { Formats[0].piece }, null, null, new ScreenPoint(60, 300), ArrangeShares.Default, Floor, Gap);
            Assert.AreEqual(area.L, near.Slots[0].Value.Rect.L, 1e-6, "near its place, held inside the area");
            Assert.IsTrue(WorldArrangeRule.Meets(new ScreenRect(0, 0, 10, 10), new ScreenRect(12, 0, 10, 10), 4), "Meets by a gap");
            Assert.IsFalse(WorldArrangeRule.Meets(new ScreenRect(0, 0, 10, 10), new ScreenRect(12, 0, 10, 10), 1));
        }

        [Test]
        public void TheData_ArrangeReadWithDefaults_TheWallWins_ABadPairFallsBack_OldFilesLoad()
        {
            var d = WorldClassResolver.ArrangeOf(null);
            Assert.AreEqual((0.1, 0.5, 10.0), (d.Overlap, d.Max, d.StepCm), "the framework's");
            var app = new AppWorldDocument();
            app.arrange.overlap = 0.2f;
            app.arrange.step_cm = 5f;
            var wall = new WorldDocument();
            wall.arrange.step_cm = 15f;
            var r = WorldClassResolver.ArrangeOf(wall, app);
            Assert.AreEqual(0.2, r.Overlap, 1e-6, "the App tab's");
            Assert.AreEqual(0.5, r.Max, 1e-6, "empty: the framework's");
            Assert.AreEqual(15, r.StepCm, 1e-6, "the wall's wins");
            wall.arrange.overlap_max = 0.1f;
            Assert.AreEqual(ArrangeShares.Default.Max, WorldClassResolver.ArrangeOf(wall, app).Max, 1e-6, "at most under Overlap: the framework's triple");
            var old = JsonUtility.FromJson<AppWorldDocument>("{\"format\":\"app.world\",\"version\":1,\"placing\":{\"snap_overlap\":0.3}}");
            Assert.IsNotNull(old.arrange, "an old file without arrange loads");
            Assert.IsTrue(old.arrange.IsEmpty);
            Assert.AreEqual(0.1, WorldClassResolver.ArrangeOf(null, old).Overlap, 1e-6);
            var round = JsonUtility.FromJson<AppWorldDocument>(JsonUtility.ToJson(app));
            Assert.AreEqual(0.2f, round.arrange.overlap, 1e-6, "arrange round-trips");
            Assert.IsFalse(app.IsEmpty);
        }
    }
}
