// The printer, the flight back and the resting band, real wall.
// WorldStatesDemo.Print (1.2.8 › Flight's ▶): a dock of kit parts, its text glided past its top edge prints a Snap and two Float pictures, arranged round it (WorldArrangeRule); the real gallery dock and the Guide stay clear.
// ‹ is the router's real Back; leaving is the dock page's close. Prints: the flight strip and a laid piece with its bar beside the dock, 4 looks (TestEvidence/rounds/U-WC2-4).
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Card;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Wall")]
    public class WorldPrintSceneTests : SearchSceneFixture
    {
        private const string Place = "painting";
        private static string Folder => Directory.CreateDirectory(Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-WC2-4"))).FullName;
        private static readonly (string theme, string mode)[] Looks = { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") };
        private readonly List<GameObject> _hidden = new();
        private MediaGalleryMount Mount => MediaGalleryMount.Current;

        [UnityTearDown]
        public IEnumerator Leave()
        {
            if (Session != null)
            {
                if (MediaService.Of(Session).IsOpen) MediaService.Of(Session).Close();
                MediaSettings.PlaceChoice = PagePlaceRule.Default;
                AppScreens.Router?.ClosePath();
                WorldStatesDemo.Reset(Session);
                OnTapHost.Of(Session).Close(false);
                WallArSessionHost.Of(Session).ShowFlat(false);
            }
            SelectionEventBus.Clear();
            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
            foreach (var g in _hidden) if (g != null) g.SetActive(true);
            _hidden.Clear();
            yield return null;
        }

        private static IEnumerator Until(System.Func<bool> done, float seconds = 4f)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (!done() && Time.realtimeSinceStartup < end) yield return null;
        }

        private static IEnumerator Frames(int n)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private IEnumerator Stage() => WorldSceneStage.Flat(Session, Place, new Vector2(0.5f, 0.62f), _hidden);

        private static Rect Pt(ScreenRect r) => new((float)r.L, (float)r.T, (float)r.W, (float)r.H);

        private static ScreenRect Sr(Rect r) => new(r.x, r.y, r.width, r.height);

        private static bool Meets(Rect a, Rect b) => a.xMin < b.xMax - 1f && a.xMax > b.xMin + 1f && a.yMin < b.yMax - 1f && a.yMax > b.yMin + 1f;

        private WorldStatesDemo.Printer Open()
        {
            var p = WorldStatesDemo.Print(Session, Place);
            Assert.IsNotNull(p, "the demo printer opens");
            return p;
        }

        private static IEnumerator PrintAll(WorldStatesDemo.Printer p)
        {
            yield return Frames(4);
            WorldStatesDemo.Scroll(p, 10000f);
            yield return Until(() => p.Slots.All(s => s.Printed && s.Piece != null && !s.Piece.Flying && (s.Piece.IsSnapped || s.Piece.Floating)));
            Assert.AreEqual(3, p.Slots.Count(s => s.Printed && s.Piece != null), "every slot glided past the dock's top edge printed");
            yield return Frames(4);
        }

        private Rect DockRect(WorldStatesDemo.Printer p) => Pt(ScreenFrame.RectOf(p.Dock).Value);

        [UnityTest]
        public IEnumerator ThePrinter_SnapAndFloat_ClearOfTheDockAndTheGuide_StayWhenTheDockCloses_ScrollBackReturns()
        {
            yield return Stage();
            var layer = WorldLayer.Of(Session);
            var p = Open();
            yield return Frames(4);
            var f = ScreenFrame.Of(Camera.main);
            var dock = DockRect(p);
            Assert.LessOrEqual(layer.Band(f).Y1, dock.yMin + 0.5f, "the dock is a row of the band: the band ends above it");
            Assert.IsTrue(p.Slots.All(s => !s.Printed), "precondition: the pictures in the text");

            WorldStatesDemo.Scroll(p, 10000f);
            bool trail = false, draws = false;
            for (int i = 0; i < 40 && p.Slots.Any(s => s.Piece == null || s.Piece.Flying); i++)
            {
                yield return null;
                foreach (var x in p.Slots.Select(s => s.Piece).Where(x => x != null && x.Flying))
                {
                    trail |= x.Flight.Trail;
                    draws |= x.View.Trail.Path.Count > 1;
                }
            }
            var flying = p.Slots.Select(s => s.Piece).Where(x => x != null).ToList();
            Assert.AreEqual(3, flying.Count, "three pictures left the dock's top edge");
            Assert.IsTrue(flying.All(x => x.Kind == FlyKind.Print), "the printer's flight");
            Assert.IsTrue(trail, "flying with a trail");
            Assert.IsTrue(draws, "the trail draws");
            yield return PrintAll(p);

            var snap = p.Slots[0].Piece;
            var floats = p.Slots.Skip(1).Select(s => s.Piece).ToList();
            Assert.IsTrue(snap.IsSnapped, "the place's own picture snaps at its spot");
            Assert.IsTrue(floats.All(x => x.Floating && x.Verb == WorldVerb.Float), "the others float");
            var azu = layer.Azu;
            foreach (var x in floats)
            {
                Assert.IsFalse(Meets(x.SeenRect, dock), "a Float rests clear of the dock: " + x.SeenRect + " dock " + dock);
                if (azu.Seen) Assert.IsFalse(Meets(x.SeenRect, new Rect((float)azu.Box.X, (float)azu.Box.Y, (float)azu.Box.W, (float)azu.Box.H)), "and of the Guide");
            }
            var arranged = layer.Arranged;
            Assert.IsNotNull(arranged, "the two Float are arranged (WorldLayer.Arrange)");
            Assert.IsTrue(floats[0].Slot.HasValue && floats[1].Slot.HasValue, "both Float have their slot");
            double share = WorldArrangeRule.Share(floats[0].Slot.Value.Rect, floats[1].Slot.Value.Rect);
            Assert.LessOrEqual(share, arranged.Overlap + 0.05, "the two Float slots overlap at most the arrangement's share (of the smaller's area, the gallery's measure): " + floats[0].SeenRect + " / " + floats[1].SeenRect);
            var all = p.Slots.Select(s => s.Piece).ToList();
            foreach (var x in all)
                foreach (var y in all)
                    if (x != y && y.BarRect.HasValue && y.BarOpen) Assert.IsFalse(Meets(x.SeenRect, y.BarRect.Value), "no open bar over another piece: " + string.Join(" | ", all.Select(z => z.Item.Id + " seen " + z.SeenRect + " rest " + z.RestRect + " bar " + z.BarRect + " snapped " + z.IsSnapped)));
            foreach (var x in floats)
            {
                var pic = snap.SeenRect;
                var cut = Rect.MinMaxRect(Mathf.Max(x.SeenRect.xMin, pic.xMin), Mathf.Max(x.SeenRect.yMin, pic.yMin), Mathf.Min(x.SeenRect.xMax, pic.xMax), Mathf.Min(x.SeenRect.yMax, pic.yMax));
                bool covers = cut.width > 1f && cut.height > 1f;
                Assert.IsFalse(covers && cut.width > pic.width * 0.12f && cut.height > pic.height * 0.12f, "a Float covers at most 10 % of the snapped piece's sides: " + x.SeenRect + " / " + pic);
            }
            foreach (var x in p.Slots.Select(s => s.Piece))
            {
                Assert.IsTrue(x.BarRect.HasValue, "each laid piece carries its bar");
                var bar = x.BarRect.Value;
                var area = layer.FreeArea(ScreenFrame.Of(Camera.main));
                bool held = Mathf.Abs(bar.xMin - (float)area.L) < 1.5f || Mathf.Abs(bar.xMax - (float)area.Right) < 1.5f;
                Assert.IsTrue(held || Mathf.Abs(x.SeenRect.center.x - bar.center.x) < 1.5f, "centred on its base, or held inside the free area at its edge: " + x.SeenRect + " bar " + bar);
                Assert.GreaterOrEqual(x.BarRect.Value.width, (float)CommandRowsWidthRule.Min(4, KitTheme.Number(WorldPiece.TouchToken), KitTheme.Number(WorldPiece.GapToken)) - 0.5f, "never below the finger minimum");
                Assert.AreEqual(TsCommandRows.World, x.Commands.Form);
            }

            var at = floats.Select(x => x.Centre).ToList();
            p.Dock.style.display = DisplayStyle.None;
            yield return Frames(20);
            Assert.IsTrue(floats.All(x => x != null && !x.Returning), "the dock closed: the Float stay");
            for (int i = 0; i < floats.Count; i++) Assert.Less(Vector3.Distance(at[i], floats[i].Centre), 1e-4f, "at their world spot");
            p.Dock.style.display = DisplayStyle.Flex;
            yield return Frames(4);

            WorldStatesDemo.Scroll(p, 0f);
            yield return Frames(2);
            Assert.IsTrue(p.Slots.All(s => !s.Printed), "scrolled back: every slot back in the text");
            yield return Until(() => snap == null && floats.All(x => x == null), 2f);
            Assert.IsTrue(snap == null && floats.All(x => x == null), "the pictures flew back into the dock");
        }

        [UnityTest]
        public IEnumerator Back_FliesEveryLaidPieceBack_StaysOnThePage_LeavingReturnsItsPieces_ReduceMotionInPlace()
        {
            yield return Stage();
            var p = Open();
            yield return PrintAll(p);
            var laid = p.Slots.Select(s => s.Piece).ToList();
            Assert.AreEqual("inner", AppScreens.Router.Back(), "‹: the laid pieces are the inner step");
            Assert.IsTrue(laid.All(x => x.Returning), "every laid piece flies back");
            yield return Until(() => laid.All(x => x == null), 2f);
            Assert.IsTrue(laid.All(x => x == null), "back in the dock");
            Assert.IsNotNull(p.Dock.panel, "‹ stays on the page");
            Assert.IsNull(WorldStatesDemo.Printing.Group.Pieces.FirstOrDefault(x => x != null), "nothing left on the wall");

            WorldStatesDemo.Scroll(p, 0f);
            yield return Frames(2);
            var motion = ThemeController.Motion;
            ThemeController.SetMotion(MotionLevel.Reduced, false);
            try
            {
                WorldStatesDemo.Scroll(p, 10000f);
                yield return Frames(2);
                var again = p.Slots.Select(s => s.Piece).Where(x => x != null).ToList();
                Assert.AreEqual(3, again.Count, "printed again");
                Assert.IsTrue(again.All(x => !x.Flying && x.View.Trail.Path.Count == 0), "Reduce motion: in place, no trail");
                p.Page.Close();
                yield return Frames(2);
                Assert.IsTrue(again.All(x => x == null), "leaving the page returns its pieces (at once with Reduce motion)");
            }
            finally { ThemeController.SetMotion(motion, false); }
        }

        [UnityTest]
        public IEnumerator BackThenForward_OnePiecePerSlot_AReturningPieceIsNeitherTouchedNorCountedOut()
        {
            yield return Stage();
            var p = Open();
            yield return PrintAll(p);
            var app = WorldLayer.Of(Session).App;
            float was = app.fly.print_ms;
            app.fly.print_ms = 2400f;
            try
            {
                var first = p.Slots.Select(s => s.Piece).ToList();
                WorldStatesDemo.Scroll(p, 0f);
                yield return Frames(2);
                Assert.IsTrue(first.All(x => x != null && x.Returning), "scrolled back: flying back");
                var f = ScreenFrame.Of(Camera.main);
                Assert.IsFalse(first.Any(x => ScreenUIHit.IsClaimed(f.ToPx(x.SeenRect.center))), "a returning piece claims no touch");
                WorldStatesDemo.Scroll(p, 10000f);
                int most = 0, floats = 0;
                float end = Time.realtimeSinceStartup + 10f;
                while (Time.realtimeSinceStartup < end && !p.Slots.All(s => s.Printed && s.Piece != null && !s.Piece.Returning && !s.Piece.Flying))
                {
                    yield return null;
                    var live = p.Group.Pieces.Where(x => x != null).ToList();
                    foreach (var s in p.Slots) most = Mathf.Max(most, live.Count(x => x.Item.Id == s.Item.Id));
                    floats = Mathf.Max(floats, live.Count(x => x.Verb == WorldVerb.Float));
                }
                Assert.AreEqual(1, most, "one piece per slot: the slot waits until its returning piece is gone");
                Assert.LessOrEqual(floats, 3, "never more than 3 Float, returning ones counted");
                Assert.IsTrue(p.Slots.All(s => s.Printed && s.Piece != null && !s.Piece.Returning), "then printed again");
            }
            finally { app.fly.print_ms = was; }
        }

        [UnityTest]
        public IEnumerator APieceWithNoDockRect_FliesBackToTheDockRow_NeverVanishesInPlace()
        {
            yield return Stage();
            var p = Open();
            yield return Frames(4);
            var layer = WorldLayer.Of(Session);
            var app = layer.App;
            float was = app.fly.switch_ms;
            app.fly.switch_ms = 2400f;
            try
            {
                var item = new WorldItem { Id = "no-origin", Picture = WallPanelDemo.Guide(Session, Place).Photo };
                item.World.verb = MediaWorldVerbs.Float;
                var piece = layer.Place(Place).Lay(item, PlacingAids.Visit());
                yield return Until(() => piece != null && !piece.Flying && piece.Floating && piece.SeenRect.width > 0, 6f);
                Assert.IsNull(piece.Origin, "precondition: laid with no dock rect");
                var dock = DockRect(p);
                var at = piece.SeenRect.center;
                piece.Return();
                yield return Frames(4);
                Assert.IsTrue(piece != null, "it flies back, it does not vanish in place");
                Assert.Less(Vector2.Distance(piece.SeenRect.center, dock.center), Vector2.Distance(at, dock.center) - 1f, "towards the dock row");
                yield return Until(() => piece == null, 6f);
                Assert.IsTrue(piece == null, "gone into the dock");
            }
            finally { app.fly.switch_ms = was; }
        }

        [UnityTest]
        public IEnumerator AnotherOwnersPrint_KeepsThePrintersSlots_StopPrintIsPerOwner()
        {
            yield return Stage();
            var p = Open();
            yield return Frames(2);
            var other = new PrintSlot { Item = new WorldItem { Id = "other", Owner = "test:other" }, Slot = () => null };
            p.Group.Print(new[] { other }, () => null, PlacingAids.Visit());
            Assert.AreEqual(p.Slots.Count + 1, p.Group.Printing.Count, "two owners print side by side");
            p.Group.StopPrint(WorldStatesDemo.PrintOwner);
            Assert.AreEqual(1, p.Group.Printing.Count, "stopping the printer keeps the other owner's slot");
            Assert.AreSame(other, p.Group.Printing[0]);
            p.Group.ReturnAll("test:other");
            Assert.AreEqual(0, p.Group.Printing.Count, "its own return stops it");
        }

        [UnityTest]
        public IEnumerator TheRealGalleryDock_KeepsTheRestingBandClear()
        {
            yield return SearchFixtureGalleryOnTheWall();
            var layer = WorldLayer.Of(Session);
            yield return Frames(6);
            var f = ScreenFrame.Of(Camera.main);
            var band = layer.Band(f);
            var dock = Pt(ScreenFrame.RectOf(Mount.Dock.Surface).Value);
            Assert.Greater(band.Y1 - band.Y0, 120, "the band keeps room above the dock: " + band.Y0 + ".." + band.Y1 + " dock " + dock);
            Assert.LessOrEqual(band.Y1, dock.yMin + 0.5f, "the band ends above the gallery's dock");
        }

        private IEnumerator SearchFixtureGalleryOnTheWall()
        {
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            SelectionEventBus.Clear();
            yield return CardTestInput.UntilSettled(Card.Sheet);
            SelectionEventBus.Select(Place);
            yield return CardTestInput.UntilSettled(Card.Sheet);
            Card.Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.UntilSettled(Card.Sheet);
            var bar = Card.Sheet.Slots.Bar;
            int index = bar.Entries.ToList().FindIndex(e => e.Item.Families != null && e.Item.Families.Count > 0 && e.Item.Families[0] == BuiltInFamilies.Media);
            Assert.GreaterOrEqual(index, 0, "precondition: the painting's bar has Media");
            for (int i = 0; i < 120 && bar.Drawing.Items[index + bar.Actions.Count].Button.worldBound.height <= 0f; i++) yield return null;
            var media = bar.Drawing.Items[index + bar.Actions.Count].Button;
            yield return CardTestInput.Tap(media.panel, media.worldBound.center);
            yield return CardTestInput.Settle(0.5f);
            yield return CardTestInput.UntilSettled(Card.Sheet, 0.6f);
            var where = Card.Sheet.Flow.Where;
            yield return CardTestInput.Tap(where.panel, where.worldBound.center);
            yield return CardTestInput.Settle(0.6f);
            Assert.AreEqual(PagePlace.World, Mount.Place, "precondition: the gallery on the wall");
        }

        [UnityTest, Explicit("print walk")]
        public IEnumerator Prints_TheFlightStrip_AndALaidPieceWithItsBar_FourLooks()
        {
            foreach (var (theme, mode) in Looks)
            {
                ThemeController.SetTheme(theme);
                ThemeController.SetMode(mode);
                yield return Stage();
                var p = Open();
                yield return Frames(6);
                yield return SlowFlight(p, theme + "_" + mode);
                WorldStatesDemo.Reset(Session);
                yield return Frames(4);
            }
        }

        private IEnumerator SlowFlight(WorldStatesDemo.Printer p, string look)
        {
            var app = WorldLayer.Of(Session).App;
            float was = app.fly.print_ms;
            app.fly.print_ms = 2400f;
            try
            {
                WorldStatesDemo.Scroll(p, ScreenFrame.RectOf(p.Text.Q("print-slot-0")).Value is var r ? (float)(r.T - ScreenFrame.RectOf(p.Text).Value.T + r.H) : 0f);
                yield return Until(() => p.Slots[0].Piece != null, 2f);
                var piece = p.Slots[0].Piece;
                yield return Until(() => piece.Flight.T > 0.08, 2f);
                yield return Shot("flight_1_out_" + look, 0f);
                yield return Until(() => piece.Flight.T > 0.5, 3f);
                yield return Shot("flight_2_fly_" + look, 0f);
                yield return Until(() => piece.IsSnapped, 4f);
                yield return Shot("flight_3_landed_" + look, 0.6f);
            }
            finally { app.fly.print_ms = was; }
            WorldStatesDemo.Scroll(p, 10000f);
            yield return PrintAll(p);
            yield return Shot("flight_4_laid_" + look, 0.6f);
        }

        private static IEnumerator Shot(string name, float settleS)
        {
            if (settleS > 0) yield return new WaitForSecondsRealtime(settleS);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(Path.Combine(Folder, name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }
    }
}
