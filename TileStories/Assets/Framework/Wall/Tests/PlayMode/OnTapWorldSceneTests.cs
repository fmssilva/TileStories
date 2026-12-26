// On tap asked of the world container, on the real LivingRoom scene.
// U-CL-WALL-WORLD: one call (Place(id).Open), D8, ‹ first, the lift (raised capped at 12 cm, layered parts), the edge guide and wall.pointers, Away (clear of the laid piece and the Azu), Lost frozen with no
// question, the inert wall, Reduce motion; carried: a tap on the See through piece closes its ruler, its spot off screen shows the chevron; the prints in 4 looks.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Wall")]
    public class OnTapWorldSceneTests : SearchSceneFixture
    {
        private const string Place = "painting";
        private static readonly (string theme, string mode)[] Looks = { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") };
        private readonly List<GameObject> _hidden = new();
        private readonly List<GameObject> _made = new();
        private readonly List<Renderer> _off = new();
        private OnTapSettings _settingsBefore;
        private (WorldDocument world, AppWorldDocument app) _worldBefore;
        private (MotionLevel level, bool cut) _motionWas;
        private bool _pointersWas;

        private OnTapHost Host => OnTapHost.Of(Session);
        private WorldLayer Layer => WorldLayer.Of(Session);
        private PlaceWorldGroup Group => Layer.Place(Place);
        private WallArSessionHost Ar => WallArSessionHost.Of(Session);
        private MockLocalizationProvider Mock => Session.GetComponent<MockLocalizationProvider>();
        private MarkerView Marker(string id = Place) => Session.SpawnedMarkers.First(m => m != null && m.PoiId == id);
        private static string Folder => Directory.CreateDirectory(Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-CL-WALL", "prints"))).FullName;

        [UnitySetUp]
        public IEnumerator Keep()
        {
            _settingsBefore = Host.Settings;
            _worldBefore = (Layer.World, Layer.App);
            _motionWas = (ThemeController.Motion, ThemeController.ReduceCut);
            _pointersWas = AppSettings.Service.Bool(WallRegistrations.Pointers);
            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            Host.Close(false);
            Host.Use(_settingsBefore);
            Layer.Use(_worldBefore.world, _worldBefore.app);
            ThemeController.SetMotion(_motionWas.level, _motionWas.cut);
            AppSettings.Service.Set(WallRegistrations.Pointers, _pointersWas);
            if (MediaService.Of(Session).IsOpen) MediaService.Of(Session).Close();
            MediaSettings.PlaceChoice = PagePlaceRule.Default;
            if (Ar.DeviceStandIn == DeviceTracking.None)
            {
                Ar.DeviceStandIn = null;
                Mock.Device = DeviceTracking.Tracking;
                Mock.LockEveryS = 0.5f;
                Mock.Lock();
                for (int i = 0; i < 300 && Ar.State != ArSessionState.Tracking; i++) yield return null;
            }
            WorldStatesDemo.Reset(Session);
            Layer.OffWall.Forget();
            Ar.ShowFlat(false);
            foreach (var g in _hidden) if (g != null) g.SetActive(true);
            _hidden.Clear();
            foreach (var g in _made) if (g != null) Object.Destroy(g);
            _made.Clear();
            foreach (var r in _off) if (r != null) r.enabled = true;
            _off.Clear();
            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
            yield return Frames(3);
        }

        private static IEnumerator Frames(int n = 3)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private static IEnumerator Until(System.Func<bool> done, float seconds = 5f)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (!done() && Time.realtimeSinceStartup < end) yield return null;
        }

        private static IEnumerator Print(string name)
        {
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(Path.Combine(Folder, name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }

        private IEnumerator Flat(Vector2? at = null) => WorldSceneStage.Flat(Session, Place, at ?? new Vector2(0.5f, 0.62f), _hidden);

        private IEnumerator TapMarker(string id = Place)
        {
            Vector2 px = Camera.main.WorldToScreenPoint(Marker(id).transform.position);
            yield return Finger(px);
            yield return Frames(4);
        }

        private void Lift(string pick) => Pick(OnTapComposeRule.Lift, pick);

        private void Pick(string part, string pick)
        {
            var s = JsonUtility.FromJson<OnTapSettings>(JsonUtility.ToJson(Host.Settings));
            s.compose.RemoveAll(c => c.part == part);
            foreach (var (theme, mode) in Looks)
                s.compose.Add(new TapComposeCells { part = part, cells = { new ScopeCell("theme:" + theme + "|mode:" + mode, pick) } });
            Host.Use(s);
        }

        private void PanelCm(float cm)
        {
            var w = new WorldDocument();
            w.classes.panel.lift_cm = cm;
            Layer.Use(w, _worldBefore.app);
        }

        private static string Chain(VisualElement e)
        {
            var parts = new List<string>();
            for (; e != null; e = e.parent) parts.Add(e.name + ":" + e.GetType().Name + "/" + e.pickingMode);
            return string.Join(" < ", parts);
        }

        private void ClearOfLaid(string when)
        {
            var laid = Layer.Places.SelectMany(g => g.Pieces).FirstOrDefault(p => p != null && p.Laid.HasValue);
            if (laid == null) return;
            var r = laid.Laid.Value;
            var box = Host.Panel.Box;
            bool covers = box.X < r.xMax && box.X + box.W > r.xMin && box.Y < r.yMax && box.Y + box.H > r.yMin;
            Assert.IsFalse(covers, when + ": pressed at the edge, the panel slides clear of the laid piece: " + r + " vs " + box.X + "," + box.Y + " " + box.W + "x" + box.H);
        }

        private void AzuClear(string when)
        {
            if (Layer.AzuSpot is not SpotBox a) return;
            if (Host.Panel != null && Host.Panel.Shown) Assert.IsFalse(WorldSpotRule.Hit(a, Host.Panel.Box, 0), when + ": the Azu never covers the panel (his spot is taken)");
            foreach (var r in Layer.Rows(WorldRow.Side))
                Assert.IsFalse(WorldSpotRule.Hit(a, new SpotBox(r.L, r.T, r.W, r.H), 0), when + ": the Azu off the side piece at " + r.L + "," + r.T + " " + r.W + "x" + r.H + " (Azu " + a.X + "," + a.Y + " " + a.W + "x" + a.H + ")");
        }

        private void ChevronBeside(WallPanelView v, string when)
        {
            if (v.Guide == null || v.Guide.Stage != EdgeStage.Edge && v.Guide.Stage != EdgeStage.Squeeze || v.Indicator == null) return;
            var ind = v.Indicator;
            float half = Mathf.Max(Mathf.Max(ind.ChevronSize / 2f, EdgeIndicatorView.PlateR), ind.RunHalf);
            var box = v.Box;
            switch (v.Guide.Side)
            {
                case EdgeSide.Left: Assert.LessOrEqual(ind.ChevronAt.x + half, box.X + 0.5, when + ": the chevron outside the panel"); break;
                case EdgeSide.Right: Assert.GreaterOrEqual(ind.ChevronAt.x - half, box.X + box.W - 0.5, when + ": the chevron outside the panel"); break;
            }
            if (v.Guide.Side == EdgeSide.Left || v.Guide.Side == EdgeSide.Right)
                Assert.That(ind.ChevronAt.y, Is.InRange((float)box.Y, (float)(box.Y + box.H)), when + ": the chevron beside the panel, following it");
        }

        private string Neighbour() => OnTapWorldDemo.Neighbour(Session, Place);

        private string Openable()
        {
            var at = Marker().transform.position;
            foreach (var m in Session.SpawnedMarkers.Where(m => m != null && m.PoiId != Place && m.gameObject.activeInHierarchy).OrderBy(m => Vector3.Distance(m.transform.position, at)))
                if (Host.Open(m.PoiId)) return m.PoiId;
            return null;
        }

        [UnityTest]
        public IEnumerator OneCall_AMarkerTap_OpensThePanelThroughThePlace_OnTapState_MarkerSelected_D8_AnotherPlaceClosesIt()
        {
            yield return Flat();
            yield return TapMarker();
            Assert.AreEqual(Place, Host.OpenPoiId, "the marker's tap opened On tap");
            Assert.IsNotNull(Host.Opened, "one call: the place's panel");
            Assert.AreSame(Host.Opened, Group.Asked, "asked of the place's group");
            Assert.AreSame(Host.View.Content, Group.Panel.Content, "the group's panel holds On tap's content");
            Assert.AreEqual(PlaceState.OnTap, Group.State, "the place in On tap");
            Assert.IsTrue(Marker().Selected, "its marker Selected (by the container)");
            Assert.AreEqual(1, Layer.Panels.Count(p => p != null), "one panel on the wall");
            yield return new WaitForSecondsRealtime(0.9f);
            Assert.AreEqual(1f, Host.View.Root.resolvedStyle.opacity, 0.01f, "entered");

            AzuClear("open");
            Host.Close();
            string other = Openable();
            Assert.IsNotNull(other, "a second place opens while the first still leaves");
            yield return new WaitForSecondsRealtime(1f);
            Assert.AreEqual(other, Host.OpenPoiId);
            Assert.IsNull(Group.Asked, "the first place's panel gone (D8)");
            Assert.AreEqual(PlaceState.Rest, Group.State, "the first place back at rest");
            Assert.IsFalse(Marker().Selected, "its marker back to its own look");
            Assert.AreEqual(1, Layer.Panels.Count(p => p != null), "still one panel");
            Assert.AreEqual(PlaceState.OnTap, Layer.Place(other).State, "the second place in On tap");

            Layer.Place(other).Open(WorldClasses.Panel, null, WallPanelDemo.Card(Session, other));
            yield return Frames(3);
            Assert.IsNull(Host.Opened, "another content on the same place takes its panel (D8): On tap closes");
            Assert.IsNull(Host.OpenPoiId);
        }

        [UnityTest]
        public IEnumerator Back_ClosesOnTapFirst_ThenThePieces()
        {
            yield return Flat();
            string other = Neighbour();
            var piece = WorldStatesDemo.Lay(Session, Layer.Place(other), other, false);
            yield return Until(() => piece.IsSnapped);
            Assert.IsTrue(Host.Open(Place));
            yield return Frames(4);
            Assert.IsTrue(WorldStage.Current.ReturnLaid(), "‹ is taken");
            Assert.IsFalse(Group.Asked?.IsOpen ?? false, "‹ closes On tap first");
            yield return new WaitForSecondsRealtime(1f);
            Assert.IsNull(Host.OpenPoiId, "On tap closed");
            Assert.IsTrue(piece != null && Layer.Place(other).Pieces.Contains(piece), "the laid piece stays");
            Assert.IsTrue(WorldStage.Current.ReturnLaid(), "‹ again is taken");
            yield return new WaitForSecondsRealtime(1.5f);
            Assert.IsFalse(Layer.Place(other).Pieces.Any(p => p != null && !p.Returning), "then the pieces fly back");
        }

        [UnityTest]
        public IEnumerator Back_ClosesAnOpenOnTap_WhateverThePlacesState_Lost_AndInsideWithAPinnedPiece()
        {
            Assert.IsTrue(Host.Open(Place));
            yield return new WaitForSecondsRealtime(0.9f);
            Mock.LockEveryS = 0f;
            Ar.DeviceStandIn = DeviceTracking.None;
            yield return Until(() => Ar.State == ArSessionState.Lost);
            yield return Until(() => Group.State == PlaceState.Lost, 4f);
            Assert.AreEqual(PlaceState.Lost, Group.State, "precondition: Lost");
            Assert.IsTrue(WorldStage.Current.ReturnLaid(), "‹ is taken while lost");
            Assert.IsFalse(Host.Opened?.IsOpen ?? false, "‹ closes the frozen On tap");
            Ar.DeviceStandIn = null;
            Mock.Device = DeviceTracking.Tracking;
            Mock.LockEveryS = 0.5f;
            Mock.Lock();
            yield return Until(() => Ar.State == ArSessionState.Tracking);
            yield return Until(() => Group.State != PlaceState.Lost, OffWallFlow.SettleS + 3f);
            WorldStatesDemo.Reset(Session);
            yield return Frames(4);

            yield return Flat();
            var piece = WorldStatesDemo.Lay(Session, Group, Place, false, pinned: true);
            yield return Until(() => piece.IsSnapped);
            Group.Enter(PlaceState.Inside);
            Assert.IsTrue(Host.Open(Place));
            yield return Frames(4);
            Assert.AreNotEqual(PlaceState.OnTap, Group.State, "precondition: the place keeps its state (" + Group.State + ")");
            Assert.IsTrue(Host.Opened.IsOpen);
            Assert.IsTrue(WorldStage.Current.ReturnLaid(), "‹ is taken");
            Assert.IsFalse(Host.Opened?.IsOpen ?? false, "‹ closes On tap first, whatever the place's state");
            Assert.IsTrue(Group.Pieces.Contains(piece), "the pinned piece stays");
        }

        [UnityTest]
        public IEnumerator TheLift_Raised10cm_CappedAt12_Layered_TheWordsPlane_FlatOnTheWall_BesideALaidPieceOverIt()
        {
            yield return Flat();
            string other = Neighbour();
            var piece = WorldStatesDemo.Lay(Session, Layer.Place(other), other, false);
            yield return Until(() => piece.IsSnapped);
            foreach (var (pick, cm, want) in new[] { ("lifted", 10f, 10f), ("lifted", 30f, 12f), ("layered", 30f, 12f * 0.65f), ("flat", 30f, 0f) })
            {
                Host.Close(false);
                Lift(pick);
                PanelCm(cm);
                Assert.IsTrue(Host.Open(Place), pick);
                yield return Frames(4);
                Assert.AreEqual(want, Host.Panel.Lift, 1e-3f, pick + " at " + cm + " cm");
                if (pick == "layered")
                {
                    var ask = ((WorldPanel)Host.Opened).Ask;
                    Assert.AreEqual(PanelLift.Layered, ask.Lift);
                    float dx = (float)PanelLiftRule.ShiftPx(PanelLift.Layered, cm, OnTapDecl.LiftMaxCm, ask.LiftBase, ask.PartShares[1], Host.Panel.DesignPxPerCm, Host.Panel.Seen, ask.PartMaxPx);
                    var row = Host.View.Balloon ? Host.View.Ties.FirstOrDefault() : Host.View.Root.Q("place-float-row");
                    if (row != null) Assert.AreEqual(dx, row.resolvedStyle.translate.x, 0.5f, "the buttons slid by the rule at the angle seen (" + Host.Panel.Seen.ToString("F1") + "°)");
                }
            }
            Host.Close(false);
            Lift("lifted");
            PanelCm(10f);
            Assert.IsTrue(Host.Open(Place));
            yield return new WaitForSecondsRealtime(0.9f);
            int panelOrder = Host.Panel.GetComponentsInChildren<Renderer>().Min(r => r.sortingOrder);
            int pieceOrder = piece.GetComponentsInChildren<Renderer>().Max(r => r.sortingOrder);
            Assert.Greater(panelOrder, pieceOrder, "the panel in the Wall panel row, over the laid piece");
            yield return Print("ontap_beside_flat_premium_light");
        }

        [UnityTest]
        public IEnumerator TheEdgeGuide_Squeezes_ThenTheSmallPanel_WallPointersOff_NoChevronNoGlow()
        {
            yield return Flat();
            Assert.IsTrue(Host.Open(Place));
            yield return new WaitForSecondsRealtime(0.9f);
            var cam = Camera.main;
            var home = cam.transform.position;
            float halfW = cam.orthographicSize * cam.aspect;
            var v = Host.Panel;
            var a = cam.WorldToViewportPoint(Marker().transform.position);
            float ax = (a.x - 0.5f) * 2f * halfW;
            IEnumerator Off(float m)
            {
                cam.transform.position = home + cam.transform.right * (ax + halfW + m);
                yield return Frames(4);
            }
            try
            {
                yield return Off(3f);
                Assert.AreEqual(EdgeStage.Squeeze, v.Guide.Stage, "3 m off: squeezed");
                Assert.Less(v.SquashX, 1.0, "squeezed across its edge");
                Assert.Greater(v.Indicator.ChevronAlpha, 0f, "the chevron");
                Assert.Greater(v.Indicator.GlowAlpha, 0f, "the glow");
                ChevronBeside(v, "3 m off");
                AzuClear("3 m off");
                AppSettings.Service.Set(WallRegistrations.Pointers, false);
                yield return Frames(4);
                Assert.AreEqual(0f, v.Indicator.ChevronAlpha, 1e-4f, "wall.pointers off: no chevron");
                Assert.AreEqual(0f, v.Indicator.GlowAlpha, 1e-4f, "and no glow");
                Assert.AreEqual(0.85, v.SquashX, 0.05, "the panel still squeezed (a panel, not a pointer)");
                AppSettings.Service.Set(WallRegistrations.Pointers, true);
                yield return Off(5f);
                Assert.AreEqual(EdgeStage.Burst, v.Guide.Stage, "5 m off: the small panel");
                Assert.IsTrue(v.Indicator.Small);
                Assert.IsTrue(Host.Opened.IsOpen, "On tap stays open, guided");
            }
            finally { cam.transform.position = home; }
        }

        [UnityTest]
        public IEnumerator Away_TheMarkersStay_ThePanelGuided_Lost_FrozenOnTheGlass_NoQuestion_FoundBack()
        {
            Assert.IsTrue(Host.Open(Place));
            yield return new WaitForSecondsRealtime(0.9f);
            Assert.IsTrue(WorldStatesDemo.Away(Session, true, Neighbour()), "precondition: the wall turned away");
            yield return Frames(6);
            Assert.IsTrue(Host.Opened.IsOpen, "away: On tap stays");
            Assert.AreNotEqual(EdgeStage.InView, Host.Panel.Guide?.Stage ?? EdgeStage.InView, "the panel guided toward its place");
            Assert.IsTrue(Session.SpawnedMarkers.Where(m => m != null).All(m => m.gameObject.activeSelf), "the markers stay");
            ChevronBeside(Host.Panel, "away");
            AzuClear("away");
            ClearOfLaid("away");
            WorldStatesDemo.Away(Session, false);
            WorldStatesDemo.Reset(Session);
            yield return Frames(4);

            Assert.IsTrue(Host.Open(Place));
            yield return new WaitForSecondsRealtime(0.9f);
            Mock.LockEveryS = 0f;
            Ar.DeviceStandIn = DeviceTracking.None;
            yield return Until(() => Ar.State == ArSessionState.Lost);
            Assert.AreEqual(ArSessionState.Lost, Ar.State, "the simulated loss");
            yield return Until(() => Group.State == PlaceState.Lost, 4f);
            Assert.AreEqual(PlaceState.Lost, Group.State, "the place: Lost");
            Assert.IsTrue(Host.Panel.Frozen, "the panel frozen on the glass");
            Assert.AreEqual("", Layer.OffWall.Asking, "only On tap open: no question (Q2)");
            Ar.DeviceStandIn = null;
            Mock.Device = DeviceTracking.Tracking;
            Mock.LockEveryS = 0.5f;
            Mock.Lock();
            yield return Until(() => Ar.State == ArSessionState.Tracking);
            yield return Until(() => Group.State != PlaceState.Lost, OffWallFlow.SettleS + 3f);
            yield return Frames(4);
            Assert.AreEqual(PlaceState.OnTap, Group.State, "found: back in On tap");
            Assert.IsFalse(Host.Panel.Frozen, "back on the wall");
        }

        [UnityTest]
        public IEnumerator AnInertWall_AMarkerTapOpensNothing()
        {
            yield return Flat();
            using (Layer.Hold())
            {
                yield return TapMarker();
                Assert.IsNull(Host.OpenPoiId, "inert: nothing opens");
                Assert.AreEqual(PlaceState.Rest, Group.State);
            }
            yield return TapMarker();
            Assert.AreEqual(Place, Host.OpenPoiId, "live again: it opens");
        }

        [UnityTest]
        public IEnumerator ReduceMotion_ThePanelWholeTheFirstFrame_TheLineDrawn_NoRestWave_ClosedAtOnce()
        {
            yield return Flat();
            ThemeController.SetMotion(MotionLevel.Reduced, true);
            yield return Frames(2);
            Assert.IsTrue(Host.Open(Place));
            yield return Frames(2);
            Assert.AreEqual(1f, Host.View.Root.resolvedStyle.opacity, 0.01f, "seen the first frame");
            Assert.AreNotEqual(Visibility.Hidden, Host.View.Root.resolvedStyle.visibility, "not waiting for the line");
            Assert.AreEqual(1f, Host.Panel.Line.Drawn, 1e-3f, "the line whole");
            yield return new WaitForSecondsRealtime(1.5f);
            Assert.AreEqual(Vector2.zero, Host.Panel.IdlePt, "no rest wave");
            Assert.AreEqual(0f, Host.Panel.IdleDeg, 1e-4f);
            var opened = Host.Opened;
            Host.Close();
            Assert.IsFalse(opened.IsOpen, "closed at once");
            Assert.IsNull(Group.Asked);
        }

        [UnityTest]
        public IEnumerator TheRestWave_WhileOpen_PausedWhileTouched()
        {
            yield return Flat();
            Lift("lifted");
            Pick(OnTapComposeRule.Idle, "bob");
            Assert.IsTrue(Host.Open(Place));
            yield return new WaitForSecondsRealtime(2.5f);
            var ask = ((WorldPanel)Host.Opened).Ask;
            Assert.IsTrue(ask.Idle.Loops, "bob: a rest wave");
            float moved = 0f;
            for (int i = 0; i < 30; i++) { moved = Mathf.Max(moved, Mathf.Abs(Host.Panel.IdlePt.y)); yield return null; }
            Assert.Greater(moved, 0f, "the rest wave runs");
            var p = Host.Panel;
            Vector2 at = Camera.main.WorldToScreenPoint(p.GetComponentInChildren<Renderer>().bounds.center);
            float held = 0f;
            IEnumerator WhileHeld()
            {
                yield return Frames(6);
                Assert.IsTrue(p.Touched, "a finger holds the panel");
                held = p.IdlePt.y;
                yield return Frames(20);
                Assert.AreEqual(held, p.IdlePt.y, 1e-4f, "the wave paused while touched");
            }
            yield return WorldSceneStage.Hold(at, WhileHeld());
        }

        [UnityTest]
        public IEnumerator Carried_SeeThrough_ATapOnItsPieceClosesTheRuler_ItsSpotOffScreen_TheChevron()
        {
            MediaSettings.PlaceChoice = PagePlace.World;
            var media = MediaService.Of(Session);
            var record = new MediaRecord
            {
                id = "m_snap", kind = MediaRecordKinds.Picture, file = "images/paco_hotspots.jpg", name = "m_snap",
                world = new MediaWorld { verb = MediaWorldVerbs.Fit, w = WorldMediaRule.SpotPrefix + Place },
            };
            var own = media.Records.ToList();
            media.UseRecords(own.Concat(new[] { record }).ToList());
            try
            {
                media.Open(new MediaSet(MediaSet.PlacePrefix + Place, new List<MediaRecord> { record }), "m_snap", new MediaOrigin("poi:" + Place));
                yield return Frames(6);
                var item = MediaPageMount.Current?.Page?.Item;
                Assert.IsNotNull(item, "the item page in the world");
                var piece = Layer.PieceOf("m_snap");
                yield return Until(() => piece != null && piece.IsSnapped);
                item.ToggleSeeThrough();
                yield return Frames(30);
                Assert.AreEqual(1, Layer.Sights.Count, "See through on its spot");
                Assert.AreEqual(ItemSeeThroughRule.Mode.Slider, item.State.SeeThrough.Mode, "the ruler open");
                var sight = Layer.Sights[0];
                var cam = Camera.main;
                var free = Layer.FreeArea(ScreenFrame.Of(cam));
                var f = ScreenFrame.Of(cam);
                var world = WorldLayers.Root(Layer, WorldLayerId.WorldScreen);
                bool Free(VisualElement picked) => picked == null || world != null && (picked == world || world.Contains(picked));
                Vector2? hit = null;
                for (int gy = 1; gy < 20 && hit == null; gy++)
                    for (int gx = 1; gx < 20 && hit == null; gx++)
                    {
                        var pt = new Vector2((float)(free.L + free.W * gx / 20.0), (float)(free.T + free.H * gy / 20.0));
                        if (sight.Holds(cam, pt) && Free(ScreenUIHit.Picked(f.ToPx(pt)))) hit = f.ToPx(pt);
                    }
                Assert.IsNotNull(hit, "precondition: the piece seen in the free area, no screen part over it; corners px " + string.Join(" ", sight.Corners.Select(c => (Vector2)cam.WorldToScreenPoint(c))) + "; free pt " + free.L + "," + free.T + " " + free.W + "x" + free.H + "; block " + item.ItemBlock.worldBound + "; screen " + Screen.width + "x" + Screen.height + "; picked at the middle " + Chain(ScreenUIHit.Picked(sight.Corners.Aggregate(Vector2.zero, (v, c) => v + (Vector2)cam.WorldToScreenPoint(c)) / 4f)));
                int taps = 0;
                sight.Tapped += () => taps++;
                yield return Finger(hit.Value);
                Assert.AreEqual(1, taps, "a tap on the piece seen there at " + hit.Value + " (gestures: " + Layer.Gestures.Trace + ")");
                Assert.AreEqual(ItemSeeThroughRule.Mode.Button, item.State.SeeThrough.Mode, "closes the ruler");
                Assert.IsTrue(item.State.SeeThrough.Selected, "See through stays on (the key selected)");

                Assert.IsTrue(WorldStatesDemo.TurnAway(Session, true), "precondition: the spot turned off screen");
                yield return Frames(8);
                Assert.IsNotNull(sight.Guide, "its edge guide");
                Assert.IsNotNull(sight.Indicator, "a chevron toward its spot");
                Assert.Greater(sight.Indicator.ChevronAlpha, 0f, "shown");
                AppSettings.Service.Set(WallRegistrations.Pointers, false);
                yield return Frames(4);
                Assert.IsTrue(sight.Indicator == null || sight.Indicator.ChevronAlpha == 0f, "wall.pointers off: none");
                WorldStatesDemo.TurnAway(Session, false);
            }
            finally { media.UseRecords(own); }
        }

        [UnityTest, Explicit("the print walk")]
        public IEnumerator Print_Open_Burst_Edge_Beside_Away_InTheFourLooks()
        {
            Lift("lifted");
            string other = Neighbour();
            foreach (var (theme, mode) in Looks)
            {
                ThemeController.SetTheme(theme);
                ThemeController.SetMode(mode);
                yield return Flat();
                Host.Close(false);
                Assert.IsTrue(Host.Open(Place), theme + " " + mode);
                yield return new WaitForSecondsRealtime(1.2f);
                yield return Print("ontap_open_" + theme + "_" + mode);
                var cam = Camera.main;
                var home = cam.transform.position;
                float halfW = cam.orthographicSize * cam.aspect;
                float ax = (cam.WorldToViewportPoint(Marker().transform.position).x - 0.5f) * 2f * halfW;
                cam.transform.position = home + cam.transform.right * (ax + halfW + 4f);
                yield return Frames(6);
                Debug.Log("[OnTapWorld] burst print " + theme + " " + mode + ": " + Host.Panel.Guide?.Stage);
                yield return Print("ontap_burst_" + theme + "_" + mode);
                cam.transform.position = home;
                yield return Frames(4);

                yield return Flat(new Vector2(1.45f, 0.55f));
                yield return Frames(6);
                Debug.Log("[OnTapWorld] edge print " + theme + " " + mode + ": " + Host.Panel.Guide?.Stage + " " + Host.Panel.Guide?.Side + " " + (Host.Panel.Guide?.OffM ?? 0).ToString("F2") + " m");
                yield return Print("ontap_edge_" + theme + "_" + mode);
                yield return Flat();
                yield return Frames(4);

                var piece = WorldStatesDemo.Lay(Session, Layer.Place(other), other, false);
                yield return Until(() => piece.IsSnapped);
                yield return new WaitForSecondsRealtime(0.5f);
                yield return Print("ontap_beside_" + theme + "_" + mode);
                Host.Close(false);
                WorldStatesDemo.Reset(Session);
                Ar.ShowFlat(false);
                yield return Frames(4);

                yield return WorldSceneStage.Calm(Session, _made, _off);
                Assert.IsTrue(Host.Open(Place));
                yield return new WaitForSecondsRealtime(1f);
                WorldStatesDemo.Away(Session, true, other);
                yield return new WaitForSecondsRealtime(0.8f);
                AzuClear("away " + theme + " " + mode);
                ChevronBeside(Host.Panel, "away " + theme + " " + mode);
                yield return Print("ontap_away_" + theme + "_" + mode);
                WorldStatesDemo.Reset(Session);
                Host.Close(false);
                foreach (var g in _made) if (g != null) Object.Destroy(g);
                _made.Clear();
                foreach (var r in _off) if (r != null) r.enabled = true;
                _off.Clear();
                yield return Frames(4);
            }
        }
    }
}
