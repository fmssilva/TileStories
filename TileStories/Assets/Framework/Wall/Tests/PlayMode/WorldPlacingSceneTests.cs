// Placing a piece on the real wall, by a real drag.
// The LivingRoom flat wall, phone portrait: a piece laid on the place by group.Lay (WorldStatesDemo.Lay, the same call the Editor's ▶ makes), carried by a real finger (the Input System touchscreen).
// The drop ends with the piece's first corner outside its spot at ~40 % overlap, so a «first corner inside» rule fails it. U-WC2-8a: drag out and soft re-snap, the bar's fold. U-WC2-8b: the true angle on the free area (WorldStatesDemo.Toward). The flat wall: no visitor position, no person chevron nor pill (U-WC2-8c); a real bar tap under the screen documents. Prints: states, off screen, angles, re-snap in the 4 looks, Azu beside a bottom block.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Wall")]
    public class WorldPlacingSceneTests : SearchSceneFixture
    {
        private const string Place = "painting";
        private static readonly (string theme, string mode)[] Looks = { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") };
        private readonly List<GameObject> _hidden = new();

        private IHaptics _haptics;

        [UnitySetUp]
        public IEnumerator KeepHaptics()
        {
            _haptics = UiCueService.Haptics;
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            if (_haptics != null) UiCueService.Haptics = _haptics;
            if (Session != null)
            {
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

        private static IEnumerator Frames(int n)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private IEnumerator Stage(Vector2 at)
        {
            yield return WorldSceneStage.Flat(Session, Place, at, _hidden);
        }

        private static Vector2 Px(Vector2 pt)
        {
            var f = ScreenFrame.Of(Camera.main);
            return f.ToPx(pt);
        }

        private static Rect SpotRect(WorldPiece p)
        {
            var cam = Camera.main;
            var f = ScreenFrame.Of(cam);
            var q = p.Spot.Select(c => (Vector2)f.ToPt(cam.WorldToScreenPoint(c))).ToArray();
            return Rect.MinMaxRect(q.Min(v => v.x), q.Min(v => v.y), q.Max(v => v.x), q.Max(v => v.y));
        }

        private IEnumerator Shot(string name, float settleS = 0.5f)
        {
            yield return new WaitForSecondsRealtime(settleS);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(TestEvidence.PathFor("Wall", name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }

        [UnityTest]
        public IEnumerator ARealDrag_OntoItsSpot_Snaps_CornersCueHapticCelebrate_FirstCornerOutside()
        {
            yield return Stage(new Vector2(0.5f, 0.35f));
            var layer = WorldLayer.Of(Session);
            var group = layer.Place(Place);
            var piece = WorldStatesDemo.Lay(Session, group, Place, true);
            Assert.IsNotNull(piece, "laid through group.Lay");
            yield return Frames(6);
            Assert.AreEqual(PlaceState.Placing, group.State, "laying a piece with a spot: the place is placing");
            Assert.IsTrue(layer.Inert, "placing holds the wall inert");
            Assert.AreEqual(PlacingStep.Target, piece.Step, "no flight (the visitor carries it): it waits with its target");
            Assert.IsTrue(piece.Showing.Outline, "the dashed target outline on the spot");
            Assert.AreEqual(TsShowFrame.TargetLook, piece.View.Frame.Look);
            Assert.IsNotNull(piece.View.Frame.Target, "the outline is drawn");

            var spot = SpotRect(piece);
            var near = new Vector2(spot.center.x, spot.yMax + spot.height * 1.1f);
            yield return WorldSceneStage.Drag(Px(piece.SeenRect.center), Px(near));
            yield return Frames(4);
            Assert.IsFalse(piece.IsSnapped, "dropped beside its spot (no overlap): not snapped");
            Assert.Less(piece.Overlap, 0.05);
            Assert.AreEqual(PlaceState.Placing, group.State);

            spot = SpotRect(piece);
            var drop = new Vector2(spot.center.x - spot.width * 0.6f, spot.center.y);
            var from = piece.SeenRect.center;
            var camAt = Camera.main.transform.position;
            yield return WorldSceneStage.Drag(Px(from), Px(drop), 12);
            yield return Frames(2);
            Assert.IsTrue(piece.IsSnapped, "let go at ~40 % over its spot: snapped (overlap seen " + piece.Overlap.ToString("0.00") + "; spot " + spot + " now " + SpotRect(piece)
                + "; piece from " + from + " to " + drop + ", seen " + piece.SeenRect + "; camera moved " + (Camera.main.transform.position - camAt).magnitude.ToString("0.000") + ")");
            Assert.AreEqual(1, piece.Snaps, "one Snapped event");
            Assert.AreEqual(UiCueRule.Snapped, UiCueService.Last.Cue, "the snapped cue (its sound and its haptic)");
            Assert.AreNotEqual(HapticKind.None, UiCueService.Last.Haptic, "with a vibration");
            Assert.AreEqual(TsShowFrame.ShowLook, piece.View.Frame.Look, "the show corners on the snapped piece");
            Assert.IsNotNull(piece.View.Frame.Target);
            Assert.IsNotNull(piece.View.Party?.Celebration, "the celebration plays over the spot");
            Assert.AreEqual(PlaceState.Rest, group.State, "arrived: the place leaves Placing");
            Assert.IsFalse(layer.Inert, "and the wall takes taps again");
        }

        [UnityTest]
        public IEnumerator WhileCarried_TheRibbonArrowShows_AndTheWallIsInert()
        {
            yield return Stage(new Vector2(0.5f, 0.35f));
            var layer = WorldLayer.Of(Session);
            var piece = WorldStatesDemo.Lay(Session, layer.Place(Place), Place, true);
            yield return Frames(6);
            var spot = SpotRect(piece);
            var start = piece.SeenRect.center;
            var shown = new List<bool>();
            IEnumerator Watch()
            {
                for (int i = 0; i < 40; i++)
                {
                    if (piece.Carried) shown.Add(piece.Showing.Arrow && piece.View.Arrow.Path.Count > 1 && piece.View.Arrow.Ribbon);
                    if (piece.Carried && shown.Count == 12) ScreenCapture.CaptureScreenshot(TestEvidence.PathFor("Wall", "WorldPlacing_carried.png"));
                    yield return null;
                }
            }
            var watcher = Watch();
            var drag = WorldSceneStage.Drag(Px(start), Px(new Vector2(spot.center.x, spot.yMax + spot.height)), 14);
            while (drag.MoveNext() | watcher.MoveNext()) yield return drag.Current;
            Assert.IsNotEmpty(shown, "the finger carried the piece (" + layer.Gestures.Trace + "; from " + start + ")");
            Assert.IsTrue(shown.All(s => s), "carried: the gold ribbon from the piece to its spot");
            yield return Frames(3);
            Assert.IsFalse(piece.Showing.Arrow, "let go: the arrow goes");
            Assert.IsTrue(layer.Inert, "still placing: inert");
        }

        [UnityTest]
        public IEnumerator SpotOffScreen_ThePieceRestsAtTheNearestSide_WithThePhoneChevronGluedToIt()
        {
            yield return Stage(new Vector2(1.6f, 0.4f));
            var layer = WorldLayer.Of(Session);
            var piece = WorldStatesDemo.Lay(Session, layer.Place(Place), Place, false);
            yield return Frames(8);
            Assert.AreEqual(PlacingStep.Guide, piece.Step, "its spot is off the screen");
            Assert.AreNotEqual(EdgeSide.None, piece.RestSide, "rests at the side nearest its spot");
            var f = ScreenFrame.Of(Camera.main);
            var r = piece.SeenRect;
            float gap = piece.RestSide switch
            {
                EdgeSide.Left => r.xMin,
                EdgeSide.Right => (float)f.W - r.xMax,
                EdgeSide.Top => r.yMin,
                _ => (float)f.H - r.yMax,
            };
            Assert.Less(gap, 80f + (float)WorldLayer.Gap + EdgeIndicatorView.AngleReach, "pressed to that side, the chevron's room kept (" + piece.RestSide + ", gap " + gap + " pt)");
            var edge = piece.View.Edge;
            Assert.AreEqual(piece.RestSide, edge.Side, "the chevron on that side");
            Assert.AreEqual(PlacingAidsView.PhoneIcon, edge.Icon, "with the phone icon");
            Assert.AreEqual(DisplayStyle.Flex, edge.IconDisc.style.display.value, "the phone disc shows");
            Assert.Greater(edge.GlowAlpha, 0f, "the edge glow");
            Assert.IsTrue(edge.Angle, "the phone chevron at the true angle (U-WC2-8b)");
            Assert.Less(OffLine(edge.IconAt, edge.ChevronAt, edge.Deg), 1f, "the phone disc and the chevron on one line (one block)");
            Assert.Less(Vector2.Distance(edge.IconAt, r.center), Mathf.Max(r.width, r.height), "glued to the piece");
            Assert.IsFalse(piece.Showing.Outline, "no outline while its spot is off screen");
        }

        private static float OffLine(Vector2 p, Vector2 from, float deg)
        {
            var d = EdgeIndicatorView.Direction(deg);
            var v = p - from;
            return Mathf.Abs(v.x * d.y - v.y * d.x);
        }

        private static Rect Box(Vector2 c, float d) => new(c.x - d / 2f, c.y - d / 2f, d, d);

        private static bool Meets(Rect a, ScreenRect b) => a.xMin < b.Right && a.xMax > b.L && a.yMin < b.Bottom && a.yMax > b.T;

        private static readonly float[] Angles = { 0f, 45f, 90f, 135f, 180f, 225f, 270f, 315f };

        private void CheckAngle(WorldPiece piece, string what)
        {
            var layer = WorldLayer.Of(Session);
            Assert.AreEqual(PlacingStep.Guide, piece.Step, what + ": its spot off the free area");
            Assert.IsTrue(piece.Bearing.Off, what);
            var area = piece.Area;
            var spot = SpotRect(piece).center;
            float want = Mathf.Repeat(Mathf.Atan2(spot.y - area.center.y, spot.x - area.center.x) * Mathf.Rad2Deg, 360f);
            Assert.Less(Mathf.Abs(Mathf.DeltaAngle(want, (float)piece.Bearing.Deg)), 1f, what + ": the true angle from the free area's centre (" + want + " vs " + piece.Bearing.Deg + ")");
            var edge = piece.View.Edge;
            Assert.AreEqual((float)piece.Bearing.Deg, edge.Deg, 0.01f, what + ": the chevron turned to it");
            Assert.AreEqual(edge.ChevronAt, edge.GlowCentre, what + ": the ellipse centred on the chevron");
            Assert.Greater(edge.GlowAlpha, 0f, what + ": the glow lit");
            Assert.Less(OffLine(edge.IconAt, edge.ChevronAt, edge.Deg), 1f, what + ": the phone disc behind the chevron on the same line (one block)");
            float d = edge.ChevronSize * 1.4f;
            var chevron = Box(edge.ChevronAt, d);
            Assert.IsTrue(chevron.xMin >= area.xMin - 0.5f && chevron.xMax <= area.xMax + 0.5f && chevron.yMin >= area.yMin - 0.5f && chevron.yMax <= area.yMax + 0.5f,
                what + ": the chevron inside the free area " + area + ", at " + chevron);
            foreach (var role in new[] { WorldRow.Top, WorldRow.Bar, WorldRow.Dock, WorldRow.Side })
                foreach (var r in layer.Rows(role))
                {
                    Assert.IsFalse(Meets(chevron, r), what + ": the chevron never under the " + role + " row");
                    Assert.IsFalse(Meets(Box(edge.IconAt, d), r), what + ": the phone disc never under the " + role + " row");
                }
            var disc = Box(edge.IconAt, d);
            Assert.IsTrue(Within(disc, area), what + ": the phone disc inside the free area " + area + ", at " + disc);
            var seen = piece.SeenRect;
            Assert.IsFalse(chevron.Overlaps(new Rect(seen.x + 2f, seen.y + 2f, seen.width - 4f, seen.height - 4f)), what + ": the chevron beside the piece, never on it: " + chevron + " / " + seen);
            if (layer.Azu.Seen && layer.Azu.Box.W > 0)
            {
                var azu = new ScreenRect(layer.Azu.Box.X, layer.Azu.Box.Y, layer.Azu.Box.W, layer.Azu.Box.H);
                Assert.IsFalse(Meets(chevron, azu), what + ": never under Azu");
                Assert.IsFalse(Meets(disc, azu), what + ": the phone disc never under Azu");
            }
            Assert.AreNotEqual(Overflow.Hidden, edge.GlowLayer.style.overflow.value, what + ": the edge light never clipped (§20f)");
            Assert.AreEqual(piece.View.Host.layout.size, edge.GlowBox.size, what + ": the light's layer is the whole world layer, not the free area");
            Assert.AreSame(WorldLayer.Of(Session).WorldRoot(), piece.View.Host.parent, what + ": its host the world's document, under every screen document");
            if (piece.View.BarBox is Rect bar)
            {
                Assert.IsFalse(chevron.Overlaps(bar), what + ": the chevron never over its own piece's bar " + bar);
                Assert.IsFalse(disc.Overlaps(bar), what + ": the phone disc never over its own piece's bar " + bar);
            }
        }

        private static bool Within(Rect r, Rect area) =>
            r.xMin >= area.xMin - 0.5f && r.xMax <= area.xMax + 0.5f && r.yMin >= area.yMin - 0.5f && r.yMax <= area.yMax + 0.5f;

        [UnityTest]
        public IEnumerator OffAtEveryAngle_TheChevronAtTheTrueAngle_OneBlock_OnTheFreeArea_DockAndSearchOpen()
        {
            yield return Stage(new Vector2(0.5f, 0.4f));
            var layer = WorldLayer.Of(Session);
            Assert.Greater(layer.Rows(WorldRow.Top).Count, 0, "precondition: the search row registered");
            var sides = new HashSet<(EdgeSide, EdgeSide)>();
            foreach (float deg in Angles)
            {
                var laid = WorldStatesDemo.Toward(Session, deg, dock: true);
                Assert.IsNotNull(laid, "the demo lays it");
                yield return Frames(10);
                Assert.Greater(layer.Rows(WorldRow.Dock).Count, 0, "the dock open");
                CheckAngle(laid[0], "toward " + deg);
                Assert.Less(layer.Rows(WorldRow.Dock)[0].T, layer.Rows(WorldRow.Bar).Count > 0 ? layer.Rows(WorldRow.Bar)[0].T + 1 : 99999, "the dock above the nav bar");
                Assert.LessOrEqual(laid[0].Area.yMax, (float)layer.Rows(WorldRow.Dock)[0].T, "the free area ends above the dock");
                sides.Add((laid[0].Bearing.Side, laid[0].Bearing.Corner));
            }
            Assert.GreaterOrEqual(sides.Count, 4, "the angles land on different edges and corners: " + string.Join(", ", sides));
        }

        [UnityTest]
        public IEnumerator FlatWall_PanFar_TheChevronAtTheTrueAngle()
        {
            yield return Stage(new Vector2(1.6f, 0.4f));
            var piece = WorldStatesDemo.Lay(Session, WorldLayer.Of(Session).Place(Place), Place, false);
            yield return Frames(8);
            CheckAngle(piece, "the flat wall panned far");
        }

        [UnityTest]
        public IEnumerator TheFlatWall_NoVisitorPosition_NoFigure_NoPill()
        {
            yield return Stage(new Vector2(0.5f, 0.4f));
            var layer = WorldLayer.Of(Session);
            var laid = WorldStatesDemo.Toward(Session, 180f, dock: true, walk: StandingHint.Left);
            Assert.IsNotNull(laid, "the demo lays it");
            var piece = laid[0];
            yield return new WaitForSecondsRealtime(1.5f);
            Assert.IsTrue(Camera.main.orthographic, "precondition: the flat wall");
            CheckAngle(piece, "toward 180, a visitor stood off to the left");
            Assert.AreEqual(StandingHint.Ok, layer.Standing.Hint, "the flat wall has no visitor position (§19): no hint");
            Assert.IsFalse(piece.View.Figure.Drawn, "no visitor figure: one phone chevron only");
            Assert.AreEqual(StandingHint.Ok, layer.Standing.Pill, "no «Move this way» pill");
            var notices = TileStories.AppShell.AppNoticesHost.Current;
            Assert.IsTrue(notices == null || notices.Standing.Notice == null, "no standing pill");
        }

        [UnityTest]
        public IEnumerator TowardTheBottom_BesideAzu_TheChevronAtTheTrueAngle_ClearOfAzu()
        {
            yield return Stage(new Vector2(0.5f, 0.4f));
            var layer = WorldLayer.Of(Session);
            var laid = WorldStatesDemo.Toward(Session, 90f);
            yield return Frames(10);
            Assert.IsTrue(layer.Azu.Seen && layer.Azu.Box.W > 0, "precondition: Azu on the screen");
            CheckAngle(laid[0], "toward 90 beside Azu");
        }

        [UnityTest, Explicit("print walk")]
        public IEnumerator Prints_AzuBesideABottomBlock()
        {
            yield return Stage(new Vector2(0.5f, 0.4f));
            WorldStatesDemo.Toward(Session, 90f);
            yield return Frames(10);
            Assert.IsTrue(WorldLayer.Of(Session).Azu.Seen, "precondition: Azu on the screen");
            yield return Shot("azu_bottom_90_premium_light", 0.6f);
        }

        [UnityTest]
        public IEnumerator TwoPieces_OnTheirOwnEdges_NeverOverEachOther()
        {
            yield return Stage(new Vector2(0.5f, 0.4f));
            var laid = WorldStatesDemo.Toward(Session, 0f, two: true);
            Assert.AreEqual(2, laid.Count, "precondition: two gallery pieces");
            yield return Frames(12);
            var guided = laid.Where(p => p != null && p.Step == PlacingStep.Guide).ToList();
            Assert.Greater(guided.Count, 0, "at least one off the free area");
            var a = laid[0].SeenRect;
            var b = laid[1].SeenRect;
            Assert.IsFalse(a.Overlaps(b), "the two pieces never over each other: " + a + " / " + b);
            foreach (var p in guided)
            {
                CheckAngle(p, p.Item.Id);
                var other = p == laid[0] ? b : a;
                Assert.IsFalse(Box(p.View.Edge.ChevronAt, p.View.Edge.ChevronSize * 1.4f).Overlaps(other), p.Item.Id + ": its chevron never over the other piece");
            }
        }

        [UnityTest]
        public IEnumerator PointersOff_NoChevronNoGlow()
        {
            yield return Stage(new Vector2(0.5f, 0.4f));
            AppSettings.Service.Set(WallRegistrations.Pointers, false);
            try
            {
                var laid = WorldStatesDemo.Toward(Session, 0f);
                yield return Frames(8);
                var edge = laid[0].View.Edge;
                Assert.AreEqual(EdgeSide.None, edge.Side, "wall.pointers off: no chevron");
                Assert.AreEqual(0f, edge.ChevronAlpha);
                Assert.AreEqual(0f, edge.GlowAlpha, "and no glow");
                AppSettings.Service.Set(WallRegistrations.Pointers, true);
                yield return Frames(4);
                Assert.AreNotEqual(EdgeSide.None, edge.Side, "on again: the chevron back");
            }
            finally
            {
                AppSettings.Service.Set(WallRegistrations.Pointers, "");
            }
        }

        [UnityTest, Explicit("print walk")]
        public IEnumerator Prints_Angles_FourLooks()
        {
            foreach (var (theme, mode) in Looks)
            {
                ThemeController.SetTheme(theme);
                ThemeController.SetMode(mode);
                yield return Stage(new Vector2(0.5f, 0.4f));
                foreach (float deg in Angles)
                {
                    WorldStatesDemo.Toward(Session, deg, dock: deg >= 180f);
                    yield return Shot("angle_" + (int)deg + "_" + theme + "_" + mode, 0.6f);
                }
                WorldStatesDemo.Reset(Session);
            }
        }

        private IEnumerator LaySnapped(List<object> into)
        {
            yield return Stage(new Vector2(0.5f, 0.35f));
            var haptics = new NullHaptics();
            UiCueService.Haptics = haptics;
            var piece = WorldStatesDemo.Lay(Session, WorldLayer.Of(Session).Place(Place), Place, false);
            float t = Time.realtimeSinceStartup;
            while (!piece.IsSnapped && Time.realtimeSinceStartup - t < 3f) yield return null;
            yield return Frames(4);
            Assert.IsTrue(piece.IsSnapped, "precondition: the visit flight snapped it");
            Assert.AreEqual(1, piece.Snaps);
            Assert.AreEqual(1, piece.View.Celebrations);
            Assert.AreEqual(1, haptics.Played.Count, "one cue's haptic; last " + UiCueService.Last.Cue + "/" + UiCueService.Last.Haptic + "/" + UiCueService.Last.Level
                + " vib " + UiCueService.VibrationOn + " sink " + (UiCueService.Haptics == haptics) + " set " + JsonUtility.ToJson(UiCueService.Settings));
            into.Add(piece);
            into.Add(haptics);
        }

        [UnityTest]
        public IEnumerator ASnappedPiece_DraggedOut_Lifts_AndSnapsAgain_Soft()
        {
            var got = new List<object>();
            yield return LaySnapped(got);
            var piece = (WorldPiece)got[0];
            var haptics = (NullHaptics)got[1];
            var group = WorldLayer.Of(Session).Place(Place);
            Assert.AreEqual(SnapParty.Full, piece.Party, "the first snap: the full celebration");
            var home = SpotRect(piece);
            var away = new Vector2(home.center.x, home.yMin - home.height * 1.1f);
            var from = piece.SeenRect.center;
            var camAt = Camera.main.transform.position;
            yield return WorldSceneStage.Drag(Px(from), Px(away));
            yield return Frames(4);
            Assert.IsFalse(piece.IsSnapped, "a press moved past the slop lifts a snapped piece");
            Assert.Less(piece.Overlap, 0.05, "dropped away from its spot (from " + from + " to " + away + ", seen " + piece.SeenRect + ", spot " + SpotRect(piece) + ", camera moved " + (Camera.main.transform.position - camAt).magnitude.ToString("0.000") + ", snap at " + piece.Aids.SnapOverlap + ")");
            Assert.AreEqual(PlaceState.Placing, group.State, "lifted: the place is placing again");
            Assert.IsFalse(piece.BarOpen, "no bar while carried, none on the drop");

            yield return WorldSceneStage.Drag(Px(piece.SeenRect.center), Px(SpotRect(piece).center));
            yield return Frames(4);
            Assert.IsTrue(piece.IsSnapped, "carried back: snapped again");
            Assert.AreEqual(2, piece.Snaps);
            Assert.AreEqual(SnapParty.Soft, piece.Party, "a later snap: soft");
            Assert.AreEqual(1, piece.View.Celebrations, "no second full celebration");
            Assert.AreEqual(1, piece.View.SoftCelebrations, "one soft one");
            Assert.AreEqual(2, haptics.Played.Count, "the soft one's light haptic");
            Assert.AreEqual(HapticKind.Light, haptics.Played[1].Kind);
            Assert.IsTrue(piece.BarOpen, "the bar opens on the snap");
            Assert.AreEqual(PlaceState.Rest, group.State, "arrived again");
        }

        [UnityTest]
        public IEnumerator TheSoftSnap_RespectsVibrationOff()
        {
            bool vibration = UiCueService.VibrationOn;
            try
            {
                var got = new List<object>();
                yield return LaySnapped(got);
                var piece = (WorldPiece)got[0];
                var haptics = (NullHaptics)got[1];
                UiCueService.VibrationOn = false;
                var home = SpotRect(piece);
                yield return WorldSceneStage.Drag(Px(piece.SeenRect.center), Px(new Vector2(home.center.x, home.yMin - home.height * 1.1f)));
                yield return Frames(4);
                yield return WorldSceneStage.Drag(Px(piece.SeenRect.center), Px(SpotRect(piece).center));
                yield return Frames(4);
                Assert.AreEqual(SnapParty.Soft, piece.Party, "precondition: snapped again, soft");
                Assert.AreEqual(1, haptics.Played.Count, "vibration off: the soft snap plays no haptic");
            }
            finally { UiCueService.VibrationOn = vibration; }
        }

        [UnityTest]
        public IEnumerator ATapOnASnappedPiece_OpensItsBar_NeverLiftsIt()
        {
            var got = new List<object>();
            yield return LaySnapped(got);
            var piece = (WorldPiece)got[0];
            piece.FoldBar(false);
            yield return Frames(2);
            Assert.IsTrue(piece.Commands.Folded, "precondition: folded to its tab");
            var at = piece.Centre;
            yield return Finger(Px(piece.SeenRect.center));
            Assert.IsTrue(piece.BarOpen, "a tap on the piece opens its bar");
            Assert.IsFalse(piece.Commands.Folded);
            Assert.IsTrue(piece.IsSnapped, "a tap never lifts it");
            Assert.Less(Vector3.Distance(at, piece.Centre), 1e-4f, "it did not move");
            Assert.AreNotEqual(Place, OnTapHost.Of(Session).OpenPoiId, "the snapped piece owns the touch: the marker under it does not open");

            piece.FoldBar(false);
            yield return Frames(3);
            var tab = piece.Commands.Tab;
            Assert.AreEqual(DisplayStyle.Flex, tab.resolvedStyle.display, "the folded tab shows");
            Assert.LessOrEqual(Mathf.Abs(tab.worldBound.center.x - piece.SeenRect.center.x), 2f, "centred under the piece");
            Assert.GreaterOrEqual(tab.worldBound.yMin, piece.SeenRect.yMax - 1f, "at its base");
            yield return Finger(Px(tab.worldBound.center));
            Assert.IsTrue(piece.BarOpen, "a tap on the tab reopens the bar");
        }

        [UnityTest]
        public IEnumerator ARealTapOnThePiecesBar_Works_WithTheCardAndSearchDocumentsAbove()
        {
            var got = new List<object>();
            yield return LaySnapped(got);
            var piece = (WorldPiece)got[0];
            piece.OpenBar();
            yield return Frames(4);
            var layer = WorldLayer.Of(Session);
            var aids = layer.GetComponentsInChildren<UIDocument>(true).FirstOrDefault(d => d.name == WorldLayer.WorldDocumentName);
            Assert.IsNotNull(aids, "the world's own document");
            Assert.AreSame(aids.rootVisualElement, piece.View.Host.parent, "the piece's aids live in it");
            var above = Object.FindObjectsByType<UIDocument>(FindObjectsSortMode.None)
                .Where(d => d != aids && d.rootVisualElement?.panel != null && d.panelSettings == aids.panelSettings && d.sortingOrder > aids.sortingOrder).ToList();
            Assert.GreaterOrEqual(above.Count, 2, "the card's and the search's documents above it: " + string.Join(", ", above.Select(d => d.name + ":" + d.sortingOrder)));
            Assert.IsFalse(Object.FindObjectsByType<UIDocument>(FindObjectsSortMode.None).Any(d => d != aids && d.panelSettings == aids.panelSettings && d.sortingOrder <= aids.sortingOrder), "every other screen document above it");
            Assert.AreEqual(layer.WorldRoot(), layer.WorldRoot(), "one root, every call");
            var button = piece.Commands.Item[0];
            int taps = 0;
            button.RegisterCallback<ClickEvent>(_ => taps++, TrickleDown.TrickleDown);
            var at = button.worldBound.center;
            var picked = button.panel.Pick(at);
            Assert.IsTrue(picked == button || button.Contains(picked), "nothing above picks where it is empty: " + picked?.name);
            yield return Finger(Px(at));
            yield return Frames(2);
            Assert.AreEqual(1, taps, "a real tap reaches the bar's button");
        }

        [UnityTest]
        public IEnumerator TheBar_FoldsAfterTheHold_ATouchRestarts_AScreenReaderKeepsItOpen_ReduceMotionFoldsAtOnce()
        {
            var reader = WorldPiece.ScreenReader;
            try
            {
                var got = new List<object>();
                yield return LaySnapped(got);
                var piece = (WorldPiece)got[0];
                float hold = KitTheme.Number(WorldPiece.HoldToken);
                Assert.AreEqual(4f, hold, 1e-4f, "the hold: 4 s");
                Assert.IsTrue(piece.BarOpen, "open on the snap");
                yield return new WaitForSecondsRealtime(hold * 0.6f);
                var button = piece.Commands.Item[0];
                yield return Finger(Px(button.worldBound.center));
                yield return new WaitForSecondsRealtime(hold * 0.6f);
                Assert.IsTrue(piece.BarOpen, "a touch on the bar restarts the hold");
                yield return new WaitForSecondsRealtime(hold * 0.5f + KitTheme.Number(TsCommandRows.FoldToken) + 0.2f);
                Assert.IsFalse(piece.BarOpen, "folds after the hold");
                Assert.IsTrue(piece.Commands.Folded, "to its tab");
                Assert.AreEqual(DisplayStyle.None, piece.Commands.ItemFloor.resolvedStyle.display, "the buttons go");

                WorldPiece.ScreenReader = () => true;
                piece.OpenBar();
                yield return new WaitForSecondsRealtime(hold + 0.3f);
                Assert.IsTrue(piece.BarOpen, "a screen reader on: the bar stays open");
                WorldPiece.ScreenReader = () => false;
                yield return Frames(2);
                Assert.IsTrue(!piece.BarOpen && piece.Commands.Folding, "reader off: it folds, through the motion gate");

                piece.OpenBar();
                piece.View.Host.AddToClassList(UiMotion.ReducedClass);
                piece.FoldBar();
                Assert.IsTrue(piece.Commands.Folded && !piece.Commands.Folding, "Reduce motion: folded at once");
                piece.View.Host.RemoveFromClassList(UiMotion.ReducedClass);
            }
            finally { WorldPiece.ScreenReader = reader; }
        }

        [UnityTest]
        public IEnumerator OneBarOpenAtATime()
        {
            yield return Stage(new Vector2(0.5f, 0.35f));
            var group = WorldLayer.Of(Session).Place(Place);
            WorldPiece Float(string id)
            {
                var p = group.Lay(new WorldItem { Id = id, Picture = WallPanelDemo.Guide(Session, Place).Photo }, PlacingAids.Visit(), WorldStatesDemo.DockRect());
                WorldStatesDemo.Commands(p);
                return p;
            }
            var a = Float("float-a");
            float t = Time.realtimeSinceStartup;
            while (!a.BarOpen && Time.realtimeSinceStartup - t < 3f) yield return null;
            Assert.IsTrue(a.BarOpen, "a Float piece's bar opens on landing");
            var b = Float("float-b");
            t = Time.realtimeSinceStartup;
            while (!b.BarOpen && Time.realtimeSinceStartup - t < 3f) yield return null;
            Assert.IsTrue(b.BarOpen, "the second lands open");
            Assert.IsFalse(a.BarOpen, "one bar open at a time: the first folds");
            a.OpenBar();
            Assert.IsFalse(b.BarOpen, "and back");
        }

        [UnityTest]
        public IEnumerator ASnappedPiece_LostThenFound_StaysSnapped_NoSecondCelebration()
        {
            var got = new List<object>();
            yield return LaySnapped(got);
            var piece = (WorldPiece)got[0];
            var haptics = (NullHaptics)got[1];
            var group = WorldLayer.Of(Session).Place(Place);
            group.Enter(PlaceState.Lost);
            yield return Frames(4);
            Assert.IsTrue(piece.Floating, "lost: the piece floats");
            group.Enter(PlaceState.Rest);
            yield return Frames(6);
            Assert.IsFalse(piece.Floating, "found again");
            Assert.IsTrue(piece.IsSnapped, "restored to its spot as snapped");
            Assert.AreEqual(1, piece.Snaps, "no second snap");
            Assert.AreEqual(1, piece.View.Celebrations, "no second celebration");
            Assert.AreEqual(1, haptics.Played.Count, "no second cue");
        }

        [UnityTest]
        public IEnumerator SpotOnScreen_TheVisitFlightSnaps()
        {
            yield return Stage(new Vector2(0.5f, 0.35f));
            var piece = WorldStatesDemo.Lay(Session, WorldLayer.Of(Session).Place(Place), Place, false);
            float t = Time.realtimeSinceStartup;
            while (!piece.IsSnapped && Time.realtimeSinceStartup - t < 3f) yield return null;
            Assert.IsTrue(piece.IsSnapped, "the visit flies it straight to its spot and snaps (no arrow)");
        }

        [UnityTest, Explicit("print walk")]
        public IEnumerator Prints_OffScreen_FourLooks_OneAndASecond()
        {
            int n = 0;
            foreach (var (theme, mode) in Looks)
            {
                ThemeController.SetTheme(theme);
                ThemeController.SetMode(mode);
                yield return Stage(new Vector2(1.6f, 0.4f));
                WorldStatesDemo.Lay(Session, WorldLayer.Of(Session).Place(Place), Place, false);
                yield return Shot("WorldPlacing_off_" + (++n) + "_" + theme + "_" + mode);
                WorldStatesDemo.Reset(Session);
            }
            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
            yield return TwoOffScreen(true);
        }

        [UnityTest]
        public IEnumerator TwoOffScreen_TheSecondSendsTheFirstBack_AndRestsOnTheSameEdge()
        {
            yield return TwoOffScreen(false);
        }

        private IEnumerator TwoOffScreen(bool print)
        {
            yield return Stage(new Vector2(1.6f, 0.4f));
            var layer = WorldLayer.Of(Session);
            var a = WorldStatesDemo.Lay(Session, layer.Place(Place), Place, false, new Rect(40, 140, 120, 80));
            yield return Frames(10);
            Assert.AreNotEqual(EdgeSide.None, a.RestSide, "a guided");
            var sideA = a.RestSide;
            Assert.Less(Vector2.Distance(a.View.Edge.IconAt, a.SeenRect.center), Mathf.Max(a.SeenRect.width, a.SeenRect.height), "a's phone on a");
            if (print) yield return Shot("WorldPlacing_off_two_a");
            var b = WorldStatesDemo.Lay(Session, layer.Place(Place), Place, false, new Rect(230, 520, 120, 80));
            yield return Frames(2);
            Assert.IsTrue(a == null || a.Returning, "one Snap at once (MD-196): the second sends the first back");
            for (int i = 0; i < 120 && a != null; i++) yield return null;
            Assert.IsTrue(a == null, "the first flew back");
            yield return Frames(4);
            Assert.AreNotEqual(EdgeSide.None, b.RestSide, "b guided");
            Assert.AreEqual(sideA, b.RestSide, "the same spot, the same edge: the rest comes from the free area's centre, never from the dock a piece left (U-WC2-8b)");
            Assert.Less(Vector2.Distance(b.View.Edge.IconAt, b.SeenRect.center), Mathf.Max(b.SeenRect.width, b.SeenRect.height), "b's phone on b");
            if (print) yield return Shot("WorldPlacing_off_two_b");
        }

        [UnityTest, Explicit("print walk")]
        public IEnumerator Prints_ReSnap_FourLooks()
        {
            foreach (var (theme, mode) in Looks)
            {
                ThemeController.SetTheme(theme);
                ThemeController.SetMode(mode);
                string Name(int n, string what) => "resnap_" + n + "_" + what + "_" + theme + "_" + mode;
                yield return Stage(new Vector2(0.5f, 0.4f));
                var piece = WorldStatesDemo.Lay(Session, WorldLayer.Of(Session).Place(Place), Place, false);
                float t = Time.realtimeSinceStartup;
                while (!piece.IsSnapped && Time.realtimeSinceStartup - t < 3f) yield return null;
                Assert.IsTrue(piece.IsSnapped, "precondition: snapped");
                yield return Shot(Name(1, "snap"), 0.3f);
                yield return Shot(Name(2, "bar"), 1.4f);
                piece.FoldBar();
                yield return Shot(Name(3, "folded"));
                yield return Finger(Px(piece.Commands.Tab.worldBound.center));
                Assert.IsTrue(piece.BarOpen, "the tab reopens the bar");
                yield return Shot(Name(4, "reopened"), 0.2f);
                var home = SpotRect(piece);
                int seen = 0;
                IEnumerator Watch()
                {
                    for (int i = 0; i < 40; i++)
                    {
                        if (piece.Carried && ++seen == 14) ScreenCapture.CaptureScreenshot(TestEvidence.PathFor("Wall", Name(5, "carry") + ".png"));
                        yield return null;
                    }
                }
                var watcher = Watch();
                var drag = WorldSceneStage.Drag(Px(piece.SeenRect.center), Px(new Vector2(home.center.x + home.width * 0.3f, home.yMin - home.height * 0.9f)), 14);
                while (drag.MoveNext() | watcher.MoveNext()) yield return drag.Current;
                Assert.Greater(seen, 14, "the drag out carried it");
                yield return WorldSceneStage.Drag(Px(piece.SeenRect.center), Px(SpotRect(piece).center));
                Assert.AreEqual(SnapParty.Soft, piece.Party, "snapped again: soft");
                yield return Shot(Name(6, "soft"), 0.05f);
                WorldStatesDemo.Reset(Session);
            }
        }

        [UnityTest, Explicit("print walk")]
        public IEnumerator Prints_TheSevenStates_FourLooks()
        {
            foreach (var (theme, mode) in Looks)
            {
                ThemeController.SetTheme(theme);
                ThemeController.SetMode(mode);
                yield return Stage(new Vector2(0.5f, 0.3f));
                int n = 0;
                foreach (var state in PlaceGroupRule.States)
                {
                    var group = WorldStatesDemo.Show(Session, state, Place);
                    Assert.AreEqual(state, group.State);
                    yield return Shot("WorldStates_" + theme + "_" + mode + "_" + (++n) + "_" + state, 1.6f);
                }
                WorldStatesDemo.Reset(Session);
            }
        }
    }
}
