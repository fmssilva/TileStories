// Placing a piece on the real wall, by a real drag.
// The LivingRoom flat wall, phone portrait: a piece laid on the place by group.Lay (WorldStatesDemo.Lay, the same call the Editor's ▶ makes), carried by a real finger (the Input System touchscreen).
// The drop ends with the piece's first corner outside its spot at ~40 % overlap, so a «first corner inside» rule fails it. Prints: states and off screen in the 4 looks (TestEvidence/Wall).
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
            Assert.IsNotNull(CelebrateEffect.LayerOf(piece.View.Party), "the celebration plays over the spot");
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
            Assert.IsNotEmpty(shown, "the finger carried the piece");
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
            Assert.Less(gap, 80f, "pressed to that side (" + piece.RestSide + ", gap " + gap + " pt)");
            var edge = piece.View.Edge;
            Assert.AreEqual(piece.RestSide, edge.Side, "the chevron on that side");
            Assert.AreEqual(PlacingAidsView.PhoneIcon, edge.Icon, "with the phone icon");
            Assert.AreEqual(DisplayStyle.Flex, edge.IconDisc.style.display.value, "the phone disc shows");
            Assert.Greater(edge.GlowAlpha, 0f, "the edge glow");
            bool across = edge.Side == EdgeSide.Left || edge.Side == EdgeSide.Right;
            Assert.AreEqual(across ? r.center.y : r.center.x, across ? edge.ChevronAt.y : edge.ChevronAt.x, 1f, "glued to the piece's edge, not the screen's middle");
            Assert.IsFalse(piece.Showing.Outline, "no outline while its spot is off screen");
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
            Assert.AreEqual(1, haptics.Played.Count, "one cue's haptic");
            into.Add(piece);
            into.Add(haptics);
        }

        [UnityTest]
        public IEnumerator ASnappedPiece_ADragOnIt_StaysSnapped_OneCueOneCelebration()
        {
            var got = new List<object>();
            yield return LaySnapped(got);
            var piece = (WorldPiece)got[0];
            var haptics = (NullHaptics)got[1];
            var at = piece.Centre;
            yield return WorldSceneStage.Drag(Px(piece.SeenRect.center), Px(piece.SeenRect.center + new Vector2(60f, 90f)));
            yield return Frames(4);
            Assert.IsTrue(piece.IsSnapped, "snapped stays snapped");
            Assert.IsFalse(piece.Carried, "a snapped piece is not picked up");
            Assert.Less(Vector3.Distance(at, piece.Centre), 1e-4f, "it did not move");
            Assert.AreEqual(1, piece.Snaps, "no second snap");
            Assert.AreEqual(1, piece.View.Celebrations, "no second celebration");
            Assert.AreEqual(1, haptics.Played.Count, "no second cue");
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
        public IEnumerator AMarkerUnderASnappedPiece_StillOpensOnTap()
        {
            var got = new List<object>();
            yield return LaySnapped(got);
            var piece = (WorldPiece)got[0];
            var marker = Session.SpawnedMarkers.First(m => m != null && m.PoiId == Place);
            Vector2 px = Camera.main.WorldToScreenPoint(marker.transform.position);
            var f = ScreenFrame.Of(Camera.main);
            Assert.IsTrue(piece.SeenRect.Contains(f.ToPt(px)), "precondition: the marker sits under the snapped piece");
            Assert.IsFalse(WorldLayer.Of(Session).Inert, "precondition: arrived, the wall takes taps");
            yield return Finger(px);
            yield return Frames(6);
            Assert.AreEqual(Place, OnTapHost.Of(Session).OpenPoiId, "the snapped piece claims no touch: the marker's tap opens On tap");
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

        [UnityTest]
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
            yield return Stage(new Vector2(1.6f, 0.4f));
            var layer = WorldLayer.Of(Session);
            var a = WorldStatesDemo.Lay(Session, layer.Place(Place), Place, false, new Rect(40, 140, 120, 80));
            yield return Frames(10);
            Assert.AreNotEqual(EdgeSide.None, a.RestSide, "a guided");
            Vector2 chevronA = a.View.Edge.ChevronAt;
            Assert.Less(Vector2.Distance(a.View.Edge.IconAt, a.SeenRect.center), Mathf.Max(a.SeenRect.width, a.SeenRect.height), "a's phone on a");
            yield return Shot("WorldPlacing_off_two_a");
            var b = WorldStatesDemo.Lay(Session, layer.Place(Place), Place, false, new Rect(230, 520, 120, 80));
            yield return Frames(2);
            Assert.IsTrue(a == null || a.Returning, "one Snap at once (MD-196): the second sends the first back");
            for (int i = 0; i < 120 && a != null; i++) yield return null;
            Assert.IsTrue(a == null, "the first flew back");
            yield return Frames(4);
            Assert.AreNotEqual(EdgeSide.None, b.RestSide, "b guided");
            Assert.Greater(Vector2.Distance(chevronA, b.View.Edge.ChevronAt), 40f, "each chevron at its own piece: b's rests where b came from");
            Assert.Less(Vector2.Distance(b.View.Edge.IconAt, b.SeenRect.center), Mathf.Max(b.SeenRect.width, b.SeenRect.height), "b's phone on b");
            yield return Shot("WorldPlacing_off_two_b");
        }

        [UnityTest]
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
