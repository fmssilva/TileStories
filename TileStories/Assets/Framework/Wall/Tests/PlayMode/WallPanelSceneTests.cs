// The world container on the real LivingRoom scene, flat wall.
// The world container on the REAL LivingRoom scene, on the flat wall (the no-AR stage; plan WC W2, proofs 1-5 and 7-9): a wall panel beside a place holds a content drawn at 390 px (a card stub, an On tap stub: App tab elements), its one line from the marker's centre
// to its centre behind it, its size from the visitor's distance, its turn up to the cap, inside the band, on the free side, moved,
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Services;
using TileStories.Data;
using TileStories.Wall;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace TileStories.Tests
{
    [Category("Wall")]
    public class WallPanelSceneTests : SearchSceneFixture
    {
        private readonly List<WallPanelView> _panels = new();
        private Touchscreen _screen;
        private BackgroundSafeInput _input;
        private double _eventBase;

        [SetUp]
        public void AddFinger()
        {
            _input = new BackgroundSafeInput();
            _screen = BackgroundSafeInput.AddEnabled<Touchscreen>();
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            foreach (var p in _panels) if (p != null) Object.Destroy(p.gameObject);
            _panels.Clear();
            if (Session != null) WallArSessionHost.Of(Session).ShowFlat(false);
            if (Session != null) WorldLayer.Of(Session).Use(null);
            if (_screen != null && _screen.added) InputSystem.RemoveDevice(_screen);
            _input?.Dispose();
            yield return null;
        }

        private IEnumerator Panel(Vector2 design, string role = "card")
        {
            TileStories.Data.AppScreensSettings screens = null;
            var read = Session.Documents.Read(TileStories.AppShell.AppShellRegistrations.Screens, r => screens = r);
            while (read.MoveNext()) yield return read.Current;
            WallArSessionHost.Of(Session).ShowFlat(true, TileStories.AppShell.AppLaunchHost.Picture(Session, screens));
            yield return null;
            var cam = Camera.main;
            var mid = new Vector2(cam.pixelWidth / 2f, cam.pixelHeight / 2f);
            var anchor = Session.SpawnedMarkers.Where(m => m != null && m.gameObject.activeInHierarchy)
                .OrderBy(m => Vector2.Distance(cam.WorldToScreenPoint(m.transform.position), mid)).First();
            var content = role == "card" ? WallPanelDemo.Card(Session, anchor.PoiId) : Stub(design, role);
            var view = WorldLayer.Of(Session).Place(anchor.PoiId)?.Open(PanelAsk.Bare(content))?.Panel;
            Assert.IsNotNull(view, "the panel was made beside " + anchor.PoiId);
            _panels.Add(view);
            for (int i = 0; i < 4; i++) yield return null;
            for (float t = 0f; view.Line != null && view.Line.Drawn < 1f && t < 3f; t += Time.unscaledDeltaTime) yield return null;
            yield return null;
        }

        private void KeepsItsCmOnTheWall()
        {
            var cell = new WorldCell { size_open_cm = 0 };
            View.Cell = () => cell;
        }

        private static UiDocumentContent Stub(Vector2 design, string role)
        {
            var p = new TsPanel("glass");
            p.style.paddingLeft = p.style.paddingRight = p.style.paddingTop = p.style.paddingBottom = 24;
            p.Add(new TsText(role == "card" ? "The blue fountain" : "On tap", "title"));
            p.Add(new TsText(role == "card" ? "Tiles from 1755, rebuilt after the earthquake. The panel holds any content at 390 px and scales it as one."
                : "A place's float", "body"));
            return new UiDocumentContent(p, design);
        }

        private WallPanelView View => _panels[_panels.Count - 1];
        private MarkerView AnchorOf(WallPanelView v) => Session.SpawnedMarkers.First(m => m != null && m.PoiId == v.AnchorId);

        private static IEnumerator Frames(int n = 3)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private static IEnumerator Print(string name)
        {
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(TestEvidence.PathFor("Wall", "WallPanel_" + name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }

        private float DrawnWidthPt(WallPanelView v)
        {
            var r = v.GetComponentInChildren<Renderer>();
            Assert.IsNotNull(r, "the World Space document draws through a renderer");
            var cam = Camera.main;
            var b = r.bounds;
            float px = Mathf.Abs(cam.WorldToScreenPoint(new Vector3(b.max.x, b.center.y, b.center.z)).x - cam.WorldToScreenPoint(new Vector3(b.min.x, b.center.y, b.center.z)).x);
            return (float)(px * ScreenFrame.Of(cam).PtPerPx);
        }

        [UnityTest]
        public IEnumerator TheLine_RunsFromTheMarkersCentreToThePanelsCentre_Behind_AndTheSizeFollowsTheDistance()
        {
            yield return Panel(new Vector2(390, 560));
            KeepsItsCmOnTheWall();
            var v = View;
            var anchor = AnchorOf(v);
            var f = ScreenFrame.Of(Camera.main);
            Assert.IsTrue(v.Line.Shown, "the line shows");
            Assert.Less(Vector3.Distance(v.Line.From, anchor.transform.position), 1e-4f, "from the marker's centre");
            var endPt = f.ToPt(Camera.main.WorldToScreenPoint(v.Line.To));
            var a = new Vector2((float)v.AnchorSeen.X, (float)v.AnchorSeen.Y);
            var c = new Vector2((float)(v.Box.X + v.Box.W / 2), (float)(v.Box.Y + v.Box.H / 2));
            Assert.Less(Vector2.Angle(c - a, endPt - a), 0.5f, "toward the panel's centre, as seen (WP-59, a straight line)");
            bool onEdge = Mathf.Abs(endPt.x - (float)v.Box.X) < 1 || Mathf.Abs(endPt.x - (float)(v.Box.X + v.Box.W)) < 1 || Mathf.Abs(endPt.y - (float)v.Box.Y) < 1 || Mathf.Abs(endPt.y - (float)(v.Box.Y + v.Box.H)) < 1;
            bool within = endPt.x >= v.Box.X - 1 && endPt.x <= v.Box.X + v.Box.W + 1 && endPt.y >= v.Box.Y - 1 && endPt.y <= v.Box.Y + v.Box.H + 1;
            Assert.IsTrue(onEdge && within, "seen only up to the panel's edge (the run behind it never shows through glass): " + endPt + " box " + v.Box);
            var marker = anchor.GetComponentInChildren<Renderer>();
            foreach (var lr in v.Line.GetComponentsInChildren<LineRenderer>())
            {
                Assert.Less(lr.sortingOrder, v.Document.sortingOrder, "under the panel");
                if (marker != null) Assert.Less(lr.sortingOrder, marker.sortingOrder, "under the marker");
            }
            var n = Session.MarkerSpawnRoot.forward;
            Assert.AreEqual(-WorldDepth.PanelCm / 100f, Vector3.Dot(v.transform.position - anchor.transform.position, n), 1e-3f, "the panel stands off the wall, nearer the camera");
            yield return Print("wc_line_card");

            foreach (var zoom in new[] { 1f, 4f, 6f })
            {
                UnityEngine.Object.FindFirstObjectByType<TileStories.Wall.FlatWallView>()?.ZoomTo(zoom);
                yield return Frames(4);
                double want = System.Math.Max(0.2, System.Math.Min(0.6, WorldSizeRule.Frac(60, v.DistanceM)));
                Assert.AreEqual(want, v.PanelPt / f.W, 0.005, "zoom " + zoom + " (" + v.DistanceM.ToString("F2") + " m)");
                Assert.AreEqual(v.Box.W, DrawnWidthPt(v), 2.0, "drawn as wide as its box at zoom " + zoom);
                ClearOfTheScreensRows(v, "zoom " + zoom);
                double reach = ScreenScale.ReachPx(v.Class.LineCm, f.W / (ScreenFrameWidthM() * 100));
                var e = WorldSpotRule.Near(v.Box, new SpotPoint(v.AnchorSeen.X, v.AnchorSeen.Y));
                double len = System.Math.Sqrt((e.X - v.AnchorSeen.X) * (e.X - v.AnchorSeen.X) + (e.Y - v.AnchorSeen.Y) * (e.Y - v.AnchorSeen.Y));
                if (zoom == 4f || zoom == 6f) Assert.IsTrue(v.InReach, "near enough: a free side within 60 cm at zoom " + zoom);
                if (v.InReach) Assert.LessOrEqual(len, reach + WorldSpotRule.DistanceStep, "the line at most 60 cm at zoom " + zoom);
                Debug.Log("[WallPanel] line " + len.ToString("F0") + " pt, 60 cm = " + reach.ToString("F0") + " pt, in reach " + v.InReach);
                Debug.Log("[WallPanel] zoom " + zoom + ": " + v.DistanceM.ToString("F2") + " m -> " + (v.PanelPt / f.W * 100).ToString("F1") + " % of the width");
                yield return Print("wc_size_" + Mathf.RoundToInt((float)(v.PanelPt / f.W * 100)) + "pct");
            }
        }

        private void ClearOfTheScreensRows(WallPanelView v, string when)
        {
            var layer = WorldLayer.Of(Session);
            foreach (var role in new[] { WorldRow.Top, WorldRow.Bar, WorldRow.Side })
                foreach (var r in layer.Rows(role))
                    Assert.IsFalse(WorldSpotRule.Hit(v.Box, new SpotBox(r.L, r.T, r.W, r.H), 0), when + ": clear of the " + role + " row " + r.L.ToString("F0") + "," + r.T.ToString("F0") + " " + r.W.ToString("F0") + "x" + r.H.ToString("F0") + " box " + v.Box
                        + " (" + v.Guide?.Stage + " " + v.Guide?.Side + ", " + v.Tier + " k " + v.FitK.ToString("F2") + ", anchor " + v.AnchorSeen.X.ToString("F0") + "," + v.AnchorSeen.Y.ToString("F0") + ")");
        }

        private float ScreenFrameWidthM()
        {
            var cam = Camera.main;
            return 2f * cam.orthographicSize * cam.aspect;
        }

        [UnityTest]
        public IEnumerator TheTurn_FollowsTheCamera_UpToTheClassCap()
        {
            yield return Panel(new Vector2(390, 560));
            var v = View;
            var cam = Camera.main.transform;
            var pivot = AnchorOf(v).transform.position;
            var up = Session.MarkerSpawnRoot.up;
            var (pos, rot) = (cam.position, cam.rotation);
            foreach (var (yaw, cap, turn) in new[] { (0f, 30.0, 0.0), (20f, 30.0, 20.0), (45f, 30.0, 30.0), (-60f, 30.0, -30.0), (45f, 0.0, 0.0), (45f, 90.0, 45.0) })
            {
                var own = new WorldCell { turn_cap = (float)cap };
                v.Cell = () => own;
                cam.SetPositionAndRotation(pos, rot);
                cam.RotateAround(pivot, up, yaw);
                yield return Frames(2);
                Assert.AreEqual(yaw, v.Yaw, 0.5, "the camera's turn read from the wall");
                Assert.AreEqual(turn, v.Turn, 0.5, "yaw " + yaw + ", cap " + cap);
                Assert.AreEqual(System.Math.Abs(turn), Vector3.Angle(v.transform.forward, Session.MarkerSpawnRoot.forward), 0.5, "the panel turned by its turn");
                Assert.AreEqual(System.Math.Abs(yaw - turn), Vector3.Angle(Vector3.ProjectOnPlane(v.transform.forward, up), Vector3.ProjectOnPlane(cam.forward, up)), 0.5,
                    "toward the camera: what is left is seen");
                if (yaw == 45f && cap == 30.0) yield return Print("wc_turn_45");
            }
            cam.SetPositionAndRotation(pos, rot);
        }

        [UnityTest]
        public IEnumerator TheWallsGeneralRules_ReachThePanelNextFrame_UnderItsClientsCell()
        {
            yield return Panel(new Vector2(390, 560));
            var v = View;
            var layer = WorldLayer.Of(Session);
            var cam = Camera.main.transform;
            var (pos, rot) = (cam.position, cam.rotation);
            cam.RotateAround(AnchorOf(v).transform.position, Session.MarkerSpawnRoot.up, 45f);
            yield return Frames(2);
            Assert.AreEqual(30, v.Turn, 0.5, "no world.json: the code's 30");
            layer.Use(new WorldDocument { turn_cap = 10 });
            yield return Frames(2);
            Assert.AreEqual(10, v.Turn, 0.5, "the wall's default cap");
            var own = new WorldCell { turn_cap = 20 };
            v.Cell = () => own;
            yield return Frames(2);
            Assert.AreEqual(20, v.Turn, 0.5, "the client's own over the wall's rule");
            cam.SetPositionAndRotation(pos, rot);

            var f = ScreenFrame.Of(Camera.main);
            var plain = layer.Band(f);
            layer.Use(new WorldDocument { band_margin = 40 });
            var wide = layer.Band(f);
            Assert.AreEqual(24, wide.X0 - plain.X0, 0.5, "the band's margin from world.json (16 -> 40)");
            Assert.AreEqual(24, plain.X1 - wide.X1, 0.5);

            var app = new AppWorldDocument { band_margin = 28 };
            app.classes.panel.size_cm = 90;
            layer.Use(new WorldDocument(), app);
            Assert.AreEqual(12, layer.Band(f).X0 - plain.X0, 0.5, "the App tab's margin (16 -> 28)");
            v.Cell = null;
            yield return Frames(2);
            Assert.AreEqual(90, v.Class.Cm, "the App tab's class row reaches the panel the next frame");
            var wallOver = new WorldDocument { band_margin = 40 };
            wallOver.classes.panel.size_cm = 70;
            layer.Use(wallOver, app);
            yield return Frames(2);
            Assert.AreEqual((70.0, 24.0), (v.Class.Cm.Value, layer.Band(f).X0 - plain.X0), "the wall's override over the App tab's");
            layer.Use(null, null);
        }

        [UnityTest]
        public IEnumerator TheTurn_SeenThroughAPhonesCamera_At0And45Degrees()
        {
            yield return Panel(WallPanelDemo.CardSize);
            var v = View;
            var cam = Camera.main;
            var pivot = AnchorOf(v).transform.position;
            var wall = Session.MarkerSpawnRoot;
            var (pos, rot, ortho, fov) = (cam.transform.position, cam.transform.rotation, cam.orthographic, cam.fieldOfView);
            float d = Mathf.Abs(Vector3.Dot(pivot - pos, wall.forward));
            cam.fieldOfView = 2f * Mathf.Atan(cam.orthographicSize / Mathf.Max(0.05f, d)) * Mathf.Rad2Deg;
            cam.orthographic = false;
            var shots = new List<Texture2D>();
            try
            {
                foreach (float yaw in new[] { 0f, 45f })
                {
                    cam.transform.SetPositionAndRotation(pos, rot);
                    cam.transform.RotateAround(pivot, wall.up, yaw);
                    yield return Frames(3);
                    Assert.AreEqual(yaw, v.Yaw, 0.5, "the phone's turn read from the wall");
                    Assert.AreEqual(System.Math.Min(30, yaw), v.Turn, 0.5, "turned up to the cap");
                    yield return new WaitForEndOfFrame();
                    shots.Add(ScreenCapture.CaptureScreenshotAsTexture());
                }
                int w = shots[0].width, h = shots[0].height, gap = 8;
                var both = new Texture2D(w * 2 + gap, h, TextureFormat.RGBA32, false);
                var fill = new Color32[(w * 2 + gap) * h];
                for (int i = 0; i < fill.Length; i++) fill[i] = new Color32(255, 255, 255, 255);
                both.SetPixels32(fill);
                both.SetPixels32(0, 0, w, h, shots[0].GetPixels32());
                both.SetPixels32(w + gap, 0, w, h, shots[1].GetPixels32());
                both.Apply();
                File.WriteAllBytes(TestEvidence.PathFor("Wall", "WallPanel_wc_turn_0_45.png"), both.EncodeToPNG());
                Object.Destroy(both);
            }
            finally
            {
                foreach (var t in shots) Object.Destroy(t);
                cam.orthographic = ortho;
                cam.fieldOfView = fov;
                cam.transform.SetPositionAndRotation(pos, rot);
            }
        }

        [UnityTest]
        public IEnumerator TheBand_HoldsThePanel_OnTheFreeSide_KeptWhileItFits()
        {
            yield return Panel(new Vector2(390, 560));
            KeepsItsCmOnTheWall();
            var v = View;
            var layer = WorldLayer.Of(Session);
            var f = ScreenFrame.Of(Camera.main);
            yield return Frames(3);
            Assert.AreEqual(1, layer.Rows(WorldRow.Top).Count, "the search row registered itself");
            Assert.AreEqual(1, layer.Rows(WorldRow.Bar).Count, "the bar registered itself");
            var band = layer.Band(f);
            Assert.GreaterOrEqual(v.Box.Y, band.Y0 - 0.5, "under the top row");
            Assert.LessOrEqual(v.Box.Y + v.Box.H, band.Y1 + 0.5, "above the bar");
            Assert.GreaterOrEqual(v.Box.X, band.X0 - 0.5);
            Assert.LessOrEqual(v.Box.X + v.Box.W, band.X1 + 0.5);
            var side = v.State.Side;
            Assert.IsFalse(string.IsNullOrEmpty(side), "a free side was found");
            foreach (var m in Session.SpawnedMarkers.Where(m => m != null && m.gameObject.activeInHierarchy && m.PoiId != v.AnchorId))
            {
                var s = f.ToPt(Camera.main.WorldToScreenPoint(m.transform.position));
                var box = new SpotBox(s.x - WallPanelView.TouchTargetPt / 2, s.y - WallPanelView.TouchTargetPt / 2, WallPanelView.TouchTargetPt, WallPanelView.TouchTargetPt);
                Assert.IsFalse(WorldSpotRule.Hit(v.Box, box, 0), "clear of " + m.PoiId);
            }
            yield return Print("wc_band_free_side");
            WallArSessionHost.Of(Session).FlatView.Pan(new Vector2(6, 4));
            yield return Frames(3);
            Assert.AreEqual(side, v.State.Side, "the side kept while it fits");

            using (new CardTestInput.FixedGameViewSize(844, 390))
            {
                yield return Frames(6);
                var fl = ScreenFrame.Of(Camera.main);
                var bl = layer.Band(fl);
                Assert.Greater(fl.W, fl.H, "precondition: landscape");
                UnityEngine.Object.FindFirstObjectByType<TileStories.Wall.FlatWallView>()?.ZoomTo(6f);
                yield return Frames(4);
                Assert.IsTrue(v.Capped, "precondition: the panel's own size is taller than the landscape band");
                Assert.AreEqual(bl.Y1 - bl.Y0, v.Box.H, 0.5, "as tall as the band");
                Assert.AreEqual(v.Box.H * WallPanelDemo.CardSize.x / WallPanelDemo.CardSize.y, v.Box.W, 0.5, "the same shape: one scale");
                Assert.LessOrEqual(v.Box.Y + v.Box.H, bl.Y1 + 0.5, "inside the landscape band");
                Assert.GreaterOrEqual(v.Box.Y, bl.Y0 - 0.5);
                Assert.AreEqual(v.Box.W, DrawnWidthPt(v), 2.0, "drawn as its box");
                Debug.Log("[WallPanel] landscape: box " + v.Box.H.ToString("F0") + " pt tall, band " + (bl.Y1 - bl.Y0).ToString("F0") + " pt");
                yield return Print("wc_landscape");
            }
        }

        private void Queue(int id, TouchPhase phase, Vector2 px, double t) =>
            InputSystem.QueueStateEvent(_screen, new TouchState { touchId = id, phase = phase, position = px, pressure = 1f }, _eventBase + t);

        [UnityTest]
        public IEnumerator TwoFingers_MoveAndPinchIt_ADoubleTapSendsItHome_TheCameraAndTheWallStayPut()
        {
            yield return Panel(new Vector2(390, 560));
            var v = View;
            var told = new List<bool>();
            v.MovedChanged += told.Add;
            var cam = Camera.main;
            var f = ScreenFrame.Of(cam);
            var flat = WallArSessionHost.Of(Session).FlatView;
            var (zoom, centre) = (flat.Zoom, flat.Centre);
            var box = v.Box;
            var mid = f.ToPx(new Vector2((float)(box.X + box.W / 2), (float)(box.Y + box.H / 2)));
            float k = (float)(1 / f.PtPerPx);
            Vector2 a = mid + new Vector2(-30, 0) * k, b = mid + new Vector2(30, 0) * k;
            _eventBase = InputState.currentTime;
            Queue(1, TouchPhase.Began, a, 0);
            yield return null;
            Queue(2, TouchPhase.Began, b, 0.02);
            yield return null;
            var shift = new Vector2(40, -20) * k;
            for (int i = 1; i <= 5; i++)
            {
                float q = i / 5f;
                Queue(1, TouchPhase.Moved, a + new Vector2(-30, 0) * k * q + shift * q, 0.04 + i * 0.02);
                yield return null;
                Queue(2, TouchPhase.Moved, b + new Vector2(30, 0) * k * q + shift * q, 0.05 + i * 0.02);
                yield return null;
            }
            Queue(1, TouchPhase.Ended, a + new Vector2(-30, 0) * k + shift, 0.2);
            yield return null;
            Queue(2, TouchPhase.Ended, b + new Vector2(30, 0) * k + shift, 0.21);
            yield return Frames(2);
            double body = v.Content.Body.width * v.Scale, most = 0.9 * System.Math.Min(f.W, f.H);
            Assert.AreEqual(System.Math.Min(2, most / body), v.State.Zoom, 0.05, "the fingers twice as far apart: twice its size, at most 90 % of the short side");
            Assert.Greater(v.State.Zoom, 1.2, "it grew");
            Assert.AreEqual(40, v.State.Dx, 1.5, "moved with the fingers' middle (pt)");
            Assert.AreEqual(20, v.State.Dy, 1.5);
            Assert.IsTrue(v.State.Moved);
            CollectionAssert.AreEqual(new[] { true }, told, "moved told once");
            bool overAnchor = v.AnchorSeen.X > v.Box.X && v.AnchorSeen.X < v.Box.X + v.Box.W && v.AnchorSeen.Y > v.Box.Y && v.AnchorSeen.Y < v.Box.Y + v.Box.H;
            Assert.AreEqual(!overAnchor, v.Line.Shown, "the line shows unless the panel was moved over its anchor");
            Assert.AreEqual(zoom, flat.Zoom, 1e-6, "the wall's zoom left alone");
            Assert.AreEqual(centre, flat.Centre, "the wall's pan left alone");
            yield return Print("wc_moved");

            box = v.Box;
            var at = f.ToPx(new Vector2((float)(box.X + box.W / 2), (float)(box.Y + box.H / 2)));
            Queue(1, TouchPhase.Began, at, 0.6);
            yield return null;
            Queue(1, TouchPhase.Ended, at, 0.65);
            yield return null;
            Queue(1, TouchPhase.Began, at, 0.8);
            yield return null;
            Queue(1, TouchPhase.Ended, at, 0.85);
            yield return Frames(2);
            Assert.IsFalse(v.State.Moved, "home again");
            CollectionAssert.AreEqual(new[] { true, false }, told, "and told");
            Assert.AreEqual(centre, flat.Centre, "a tap on the panel never pans the wall");
            yield return Print("wc_home");
        }

        [UnityTest]
        public IEnumerator AnOpenControlOverItsMiddle_HidesIt_TheAnchorStays_ClosedItShowsAgain()
        {
            yield return Panel(new Vector2(390, 560));
            var v = View;
            var anchor = AnchorOf(v);
            var box = v.Box;
            var sheet = new ScreenRect(box.X + box.W / 2 - 60, box.Y + box.H / 2 - 40, 120, 80);
            var remove = WorldLayer.Of(Session).Add(WorldRow.Control, () => sheet);
            yield return Frames(2);
            Assert.IsTrue(v.Hidden, "hidden under the control");
            Assert.AreEqual(Visibility.Hidden, v.Document.rootVisualElement.resolvedStyle.visibility);
            Assert.IsFalse(v.Line.Shown, "its line with it");
            Assert.IsTrue(anchor.gameObject.activeInHierarchy, "the anchor never hides");
            Assert.IsFalse(ScreenUIHit.IsClaimed(MiddlePx(v)), "a hidden panel claims no touch");
            yield return Print("wc_hidden_under_control");
            remove();
            yield return Frames(2);
            Assert.IsFalse(v.Hidden, "closed: it shows again");
            Assert.IsTrue(v.Line.Shown);
            Assert.IsTrue(ScreenUIHit.IsClaimed(MiddlePx(v)), "shown: its box is its own");
        }

        private static Vector2 MiddlePx(WallPanelView v) =>
            ScreenFrame.Of(Camera.main).ToPx(new Vector2((float)(v.Box.X + v.Box.W / 2), (float)(v.Box.Y + v.Box.H / 2)));

        [UnityTest]
        public IEnumerator AnyContent_TheSameContainer_ItsBodyAtTheClassSize_InEveryLook()
        {
            yield return Panel(new Vector2(300, 180), "ontap");
            var v = View;
            Assert.AreEqual(v.PanelPt, v.Box.W, 0.5, "the class's size is the content's body (the whole stub): the panel's width");
            Assert.AreEqual(v.PanelPt * 180 / 300, v.Box.H, 0.5, "one scale: its own proportions");
            yield return Print("wc_line_ontap");
            v.Hold(WallPanelDemo.Card(Session, v.AnchorId));
            var big = new WorldCell { size_cm = 90 };
            v.Cell = () => big;
            UnityEngine.Object.FindFirstObjectByType<TileStories.Wall.FlatWallView>()?.ZoomTo(4f);
            yield return Frames(4);
            Assert.AreEqual(v.PanelPt, v.Box.W, 0.5, "the card in the same container: the panel's width");
            foreach (var (style, mode) in new[] { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") })
            {
                ThemeController.SetTheme(style);
                ThemeController.SetMode(mode);
                yield return Frames(3);
                yield return Print("wc_look_" + style + "_" + mode);
            }
            using (new CardTestInput.FixedGameViewSize(844, 390))
            {
                foreach (var (style, mode) in new[] { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") })
                {
                    ThemeController.SetTheme(style);
                    ThemeController.SetMode(mode);
                    yield return Frames(6);
                    yield return Print("wc_look_" + style + "_" + mode + "_landscape");
                }
            }
        }

        private IEnumerator Off(Vector3 home, Vector3 dir, float halfM, float offM)
        {
            Camera.main.transform.position = home + dir * (halfM + offM);
            yield return Frames(3);
        }

        [UnityTest]
        public IEnumerator OffTheScreen_ItSlidesToTheEdge_SqueezesFrom2m_BurstsAt4m_IntoTheSmallPanel()
        {
            yield return Panel(WallPanelDemo.CardSize);
            var v = View;
            var (photo, name) = WallPanelDemo.Guide(Session, v.AnchorId);
            Assert.IsFalse(string.IsNullOrEmpty(name), "the demo place has a name");
            Assert.IsNotNull(photo, "and a photo");
            v.HoldGuide(photo, name);
            var cam = Camera.main;
            var home = cam.transform.position;
            var layer = WorldLayer.Of(Session);
            float halfW = ScreenFrameWidthM() / 2f, halfH = cam.orthographicSize;
            var a = cam.WorldToViewportPoint(AnchorOf(v).transform.position);
            float ax = (a.x - 0.5f) * 2f * halfW, ay = (a.y - 0.5f) * 2f * halfH;
            var right = cam.transform.right;
            var up = cam.transform.up;
            try
            {
                Assert.AreEqual(EdgeStage.InView, v.Guide.Stage, "on the screen: in view");
                Assert.IsNotNull(v.Indicator, "the edge indicator sits on the screen's root");

                yield return Off(home + right * ax, right, halfW, 1f);
                var f = ScreenFrame.Of(cam);
                var band = layer.Band(f);
                Assert.AreEqual(EdgeStage.Edge, v.Guide.Stage, "1 m off: " + v.Guide.OffM.ToString("F2") + " m");
                Assert.AreEqual(1, v.Guide.OffM, 0.05, "the distance read on the wall");
                Assert.AreEqual(EdgeSide.Left, v.Guide.Side);
                double Pressed() => System.Math.Max(band.X0, layer.FreeArea(f).L + EdgeIndicatorView.Reach(v.Indicator.RunHalf) + EdgeIndicatorView.RoomGap);
                double pressed = Pressed();
                Assert.AreEqual(pressed, v.Box.X, 1, "pressed against the edge the line leaves by, the chevron's room kept");
                Assert.AreEqual(1, v.SquashX, 1e-9, "not squeezed yet");
                Assert.Greater(v.Indicator.ChevronAlpha, 0f, "a soft chevron already (AT-27)");
                Assert.AreEqual(0f, v.Indicator.GlowAlpha, "no glow before 2 m");
                Assert.IsTrue(v.Line.Shown, "pulled by its line");

                yield return Off(home + right * ax, right, halfW, 3f);
                Assert.AreEqual(EdgeStage.Squeeze, v.Guide.Stage, "3 m off");
                Assert.AreEqual(0.85, v.SquashX, 0.02, "squeezed with the distance (AT-34)");
                Assert.AreEqual(1, v.SquashY, 1e-9, "only across its edge");
                pressed = Pressed();
                Assert.AreEqual(pressed, v.Box.X, 1, "still pressed against it, the chevron's reach kept outside it");
                Assert.AreEqual(v.PanelPt * v.SquashX, v.Box.W, 1, "the box as squeezed");
                Assert.Greater(v.Indicator.GlowAlpha, 0f, "the edge glow lit");
                Assert.Greater(v.Indicator.ChevronAt.x - v.Indicator.RunHalf, 0f, "the chevron run (H1, 2 chevrons) whole on the screen");
                float keep = Mathf.Max(Mathf.Max(v.Indicator.ChevronSize / 2f, v.Indicator.ChevronSize * KitTheme.Number("--ts-edge-plate-share")), v.Indicator.RunHalf) + KitTheme.Number("--ts-edge-chevron-inset");
                float left = v.Indicator.Area?.x ?? 0f;
                Assert.LessOrEqual(v.Indicator.ChevronAt.x - left, keep + 1f, "held at the free area's left edge by its plate or its run, no further in (the run may lie over the panel's edge: R12 note)");
                Assert.AreEqual((float)v.Guide.Y, v.Indicator.ChevronAt.y, 1f, "at the line's point, never the panel's middle (AT-42)");
                Assert.IsFalse(v.Indicator.Small);
                foreach (var (style, mode) in new[] { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") })
                {
                    ThemeController.SetTheme(style);
                    ThemeController.SetMode(mode);
                    yield return Frames(3);
                    yield return Print("wc_guide_squeeze_" + style + "_" + mode);
                }

                v.HoldGuide(null, name);
                yield return Off(home + right * ax, right, halfW, 5f);
                Assert.AreEqual(EdgeStage.Burst, v.Guide.Stage, "5 m off");
                Assert.AreEqual(Visibility.Hidden, v.Document.rootVisualElement.style.visibility.value, "the full panel gives way");
                Assert.IsFalse(v.Line.Shown, "no line to the small panel");
                Assert.IsTrue(v.Indicator.Small, "the small panel");
                yield return Frames(2);
                var small = v.Indicator.SmallPanel.worldBound;
                Assert.AreEqual(v.Indicator.Arrow.worldBound.xMax, small.x, 12f, "no photo: the name pill joined to its path disc (U4B), not the retired fixed gap");
                Assert.LessOrEqual(small.width, EdgeIndicatorView.SmallW * 1.5f, "no photo: the name pill, the kit chip's size (U4B M9 2)");
                v.HoldGuide(photo, name);
                yield return Frames(2);
                Assert.AreEqual(name, v.Indicator.SmallPanel.Q<TsText>("edge-name").Words, "the place's name");
                Assert.AreSame(photo, v.Indicator.SmallPanel.Q<Image>("edge-photo").image, "its photo");
                Assert.AreEqual(1f, v.Indicator.GlowAlpha, 1e-4f, "lit and fixed (AT-41)");
                foreach (var (style, mode) in new[] { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") })
                {
                    ThemeController.SetTheme(style);
                    ThemeController.SetMode(mode);
                    yield return Frames(3);
                    Assert.AreEqual(1f, v.Indicator.ChevronGold.a, 1e-3f, style + " " + mode + ": the run's gold, opaque");
                    Assert.AreNotEqual(v.Indicator.ChevronGold, v.Indicator.Plate, style + " " + mode + ": its ink under-line, no plate (U-KIT-HELPERS-1 H1)");
                    yield return Print("wc_guide_burst_" + style + "_" + mode);
                }
                var clip = v.Indicator.PhotoClip;
                Assert.AreEqual(Overflow.Hidden, clip.style.overflow.value, "the photo's round clip");
                Assert.AreEqual(EdgeIndicatorView.SmallPhoto / 2, clip.resolvedStyle.borderTopLeftRadius, 0.5f);
                var longest = Session.Config.pois.Select(p => WallPanelDemo.Guide(Session, p.id).Name).Where(x => !string.IsNullOrEmpty(x)).OrderByDescending(x => x.Length).First();
                v.HoldGuide(photo, longest);
                yield return Frames(3);
                var pill = v.Indicator.SmallPanel.worldBound;
                var words = v.Indicator.SmallPanel.Q<TsText>("edge-name").worldBound;
                Assert.LessOrEqual(words.yMax, pill.yMax + 0.5f, "\"" + longest + "\": inside the pill");
                Assert.GreaterOrEqual(words.yMin, pill.yMin - 0.5f);
                Assert.LessOrEqual(words.xMax, pill.xMax + 0.5f);
                Assert.GreaterOrEqual(pill.height, EdgeIndicatorView.SmallH - 0.5f, "at least the pill's height");
                yield return Print("wc_guide_burst_longest_name");
                v.HoldGuide(photo, name);

                yield return Off(home + up * ay, -up, halfH, 3f);
                Assert.AreEqual(EdgeSide.Top, v.Guide.Side, "the place above: the top edge");
                Assert.AreEqual(EdgeStage.Squeeze, v.Guide.Stage);
                Assert.AreEqual(1, v.SquashX, 1e-9);
                Assert.Less(v.SquashY, 1, "squeezed against the top");
                yield return Off(home + right * ax, -right, halfW, 3f);
                Assert.AreEqual(EdgeSide.Right, v.Guide.Side, "the place to the right: the right edge");

                cam.transform.position = home;
                yield return Frames(3);
                Assert.AreEqual(EdgeStage.InView, v.Guide.Stage);
                Assert.AreEqual(EdgeSide.None, v.Indicator.Side, "nothing at the edges");
                Assert.AreEqual(Visibility.Visible, v.Document.rootVisualElement.style.visibility.value, "the panel back");
            }
            finally
            {
                cam.transform.position = home;
                ThemeController.SetTheme("premium");
                ThemeController.SetMode("light");
            }
        }

        [UnityTest]
        public IEnumerator TheContentAdapter_TheLineEndsOnItsBody_AGrowingContentKeepsItsSide()
        {
            yield return Panel(new Vector2(300, 180), "ontap");
            KeepsItsCmOnTheWall();
            var v = View;
            var stub = (UiDocumentContent)v.Content;
            stub.SetBody(new Rect(0, 0, 150, 180));
            yield return Frames(3);
            var f = ScreenFrame.Of(Camera.main);
            var body = WallPanelView.BodySeen(v.Box, v.DesignSize, stub.Body);
            Assert.IsTrue(v.Line.Shown, "the line shows");
            var endPt = f.ToPt(Camera.main.WorldToScreenPoint(v.Line.To));
            var a = new Vector2((float)v.AnchorSeen.X, (float)v.AnchorSeen.Y);
            var c = new Vector2((float)(body.X + body.W / 2), (float)(body.Y + body.H / 2));
            Assert.Less(Vector2.Angle(c - a, endPt - a), 0.5f, "toward the body's centre, not the box's");
            bool within = endPt.x >= body.X - 1 && endPt.x <= body.X + body.W + 1 && endPt.y >= body.Y - 1 && endPt.y <= body.Y + body.H + 1;
            Assert.IsTrue(within, "it ends on the body: " + endPt + " body " + body.X + "," + body.Y + " " + body.W + "x" + body.H);
            var side = v.State.Side;
            double w0 = v.Box.W;
            stub.Resize(new Vector2(300, 260), stub.Body);
            yield return Frames(3);
            Assert.AreEqual(new Vector2(300, 260), v.Document.worldSpaceSize, "the document follows the content's size");
            Assert.AreEqual(w0, v.Box.W, 0.5, "the same width: one scale");
            Assert.AreEqual(v.Box.W * 260 / 300, v.Box.H, 0.5, "taller by the content's own growth");
            Assert.AreEqual(side, v.State.Side, "on the same side (D4)");
        }

        [UnityTest]
        public IEnumerator OnePanelPerPlace_TheSamePlaceSwapsItsContent_AnotherPlaceClosesIt()
        {
            yield return Panel(WallPanelDemo.CardSize);
            var v = View;
            string first = v.AnchorId;
            var stub = Stub(new Vector2(300, 180), "ontap");
            var again = WorldLayer.Of(Session).Place(v.AnchorId)?.Open(PanelAsk.Bare(stub))?.Panel;
            Assert.AreSame(v, again, "the same container");
            Assert.AreSame(stub, v.Content, "the new content in it");
            Assert.AreEqual(1, WorldLayer.Of(Session).Panels.Count);
            var other = Session.SpawnedMarkers.First(m => m != null && m.gameObject.activeInHierarchy && m.PoiId != v.AnchorId);
            var next = WorldLayer.Of(Session).Place(other.PoiId)?.Open(PanelAsk.Bare(Stub(new Vector2(300, 180), "card")))?.Panel;
            _panels.Add(next);
            yield return Frames(2);
            Assert.IsTrue(v == null, "the first place's panel closed");
            Assert.AreEqual(1, WorldLayer.Of(Session).Panels.Count, "one open panel (WP-48)");
            Assert.AreEqual(other.PoiId, WorldLayer.Of(Session).Panels[0].AnchorId);
            Assert.AreSame(next, WorldLayer.Of(Session).Place(other.PoiId).Panel, "D8 lives in the place's group: it holds the one panel");
            Assert.IsNull(WorldLayer.Of(Session).Place(first).Panel, "the other place's group holds none");
        }

        [UnityTest]
        public IEnumerator TheBudget_AnEleventhFloat_SendsTheOldestNonHeroBack_ASecondSnapTheSnappedOne_ThePanelsStay()
        {
            yield return Panel(WallPanelDemo.CardSize);
            var layer = WorldLayer.Of(Session);
            var back = new List<string>();
            var gone = new List<System.Action>();
            for (int i = 1; i <= ArrangeShares.AtMostCap + 1; i++)
            {
                string name = "float " + i;
                gone.Add(layer.Admit(WorldVerb.Float, () => back.Add(name)));
            }
            CollectionAssert.AreEqual(new[] { "float 2" }, back, "an 11th float (the cap, U-WC2-8f2) sends the oldest that is not the first back (WorldKeepRule: the first laid is the hero)");
            gone.Add(layer.Admit(WorldVerb.Snap, () => back.Add("snap 1")));
            gone.Add(layer.Admit(WorldVerb.Snap, () => back.Add("snap 2")));
            CollectionAssert.AreEqual(new[] { "float 2", "snap 1" }, back, "a 2nd snap sends the snapped one back");
            Assert.AreEqual(ArrangeShares.AtMostCap + 1, layer.Laid.Count, "10 floats and 1 snap on the wall");
            yield return Frames(2);
            Assert.IsTrue(View != null && View.Shown, "the place's panel is no laid piece: it stays");
            foreach (var g in gone) g();
            Assert.AreEqual(0, layer.Laid.Count, "each piece leaves the count when it goes");
        }
    }
}
