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
    // The world container on the REAL LivingRoom scene, on the flat wall (the no-AR stage; plan WC W2, proofs 1-5 and 7-9): a wall panel
    // beside a place holds a content drawn at 390 px (a card stub, an On tap stub: App tab elements), its one line from the marker's centre
    // to its centre behind it, its size from the visitor's distance, its turn up to the cap, inside the band, on the free side, moved,
    // pinched and sent home by real touches (the camera's zoom and the wall's pan leave them alone), hidden under an open control.
    // Prints: TestEvidence/Wall/WallPanel_*.png (the design review copies them as u_ot1/wc_*).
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
            // - the world layer stays: the screen's owners registered their rows on it once
            if (Session != null) WallArSessionHost.Of(Session).ShowFlat(false);
            if (Session != null) WorldLayer.Of(Session).Use(null);
            if (_screen != null && _screen.added) InputSystem.RemoveDevice(_screen);
            _input?.Dispose();
            yield return null;
        }

        // The flat wall and a panel beside the marker nearest the screen's middle
        private IEnumerator Panel(Vector2 design, string role = "card")
        {
            // - the flat wall as the app shows it: the wall's photo behind the markers (AppLaunchHost's, as a phone without AR)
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
            var view = WallPanelView.Make(Session, anchor.PoiId, WorldClasses.Panel, null, content, design);
            Assert.IsNotNull(view, "the panel was made beside " + anchor.PoiId);
            _panels.Add(view);
            for (int i = 0; i < 4; i++) yield return null;
        }

        // On tap's stand-in until On tap is the panel's content (W7): App tab elements, a glass panel with a title and words
        private static VisualElement Stub(Vector2 design, string role)
        {
            var p = new TsPanel("glass");
            p.style.paddingLeft = p.style.paddingRight = p.style.paddingTop = p.style.paddingBottom = 24;
            p.Add(new TsText(role == "card" ? "The blue fountain" : "On tap", "title"));
            p.Add(new TsText(role == "card" ? "Tiles from 1755, rebuilt after the earthquake. The panel holds any content at 390 px and scales it as one."
                : "A place's float", "body"));
            return p;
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

        // The drawn panel's width on the screen (pt): its renderer's bounds through the camera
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
            var v = View;
            var anchor = AnchorOf(v);
            var f = ScreenFrame.Of(Camera.main);
            // - 1: one line, the marker's centre to the panel's centre, the panel LiftCm off the wall (the line's end behind it)
            Assert.IsTrue(v.Line.Shown, "the line shows");
            Assert.Less(Vector3.Distance(v.Line.From, anchor.transform.position), 1e-4f, "from the marker's centre");
            var endPt = f.ToPt(Camera.main.WorldToScreenPoint(v.Line.To));
            var a = new Vector2((float)v.AnchorSeen.X, (float)v.AnchorSeen.Y);
            var c = new Vector2((float)(v.Box.X + v.Box.W / 2), (float)(v.Box.Y + v.Box.H / 2));
            Assert.Less(Vector2.Angle(c - a, endPt - a), 0.5f, "toward the panel's centre, as seen (WP-59, a straight line)");
            bool onEdge = Mathf.Abs(endPt.x - (float)v.Box.X) < 1 || Mathf.Abs(endPt.x - (float)(v.Box.X + v.Box.W)) < 1 || Mathf.Abs(endPt.y - (float)v.Box.Y) < 1 || Mathf.Abs(endPt.y - (float)(v.Box.Y + v.Box.H)) < 1;
            bool within = endPt.x >= v.Box.X - 1 && endPt.x <= v.Box.X + v.Box.W + 1 && endPt.y >= v.Box.Y - 1 && endPt.y <= v.Box.Y + v.Box.H + 1;
            Assert.IsTrue(onEdge && within, "seen only up to the panel's edge (the run behind it never shows through glass): " + endPt + " box " + v.Box);
            // - behind the marker and the panel: its renderers sort under both (seen only between them)
            var marker = anchor.GetComponentInChildren<Renderer>();
            foreach (var lr in v.Line.GetComponentsInChildren<LineRenderer>())
            {
                Assert.Less(lr.sortingOrder, v.Document.sortingOrder, "under the panel");
                if (marker != null) Assert.Less(lr.sortingOrder, marker.sortingOrder, "under the marker");
            }
            var n = Session.MarkerSpawnRoot.forward;
            Assert.AreEqual(-WallPanelView.LiftCm / 100f, Vector3.Dot(v.transform.position - anchor.transform.position, n), 1e-3f, "the panel stands off the wall, nearer the camera");
            yield return Print("wc_line_card");

            // - 2: the size: the class's 60 cm at the visitor's distance, 20-60 % of the width; drawn as the box says
            foreach (var zoom in new[] { 1f, 4f, 6f, 10f })
            {
                ARZoomState.SetZoom(zoom, 1f, 12f);
                yield return Frames(4);
                double want = System.Math.Max(0.2, System.Math.Min(0.6, WorldSizeRule.Frac(60, v.DistanceM)));
                Assert.AreEqual(want, v.PanelPt / f.W, 0.005, "zoom " + zoom + " (" + v.DistanceM.ToString("F2") + " m)");
                Assert.AreEqual(v.Box.W, DrawnWidthPt(v), 2.0, "drawn as wide as its box at zoom " + zoom);
                ClearOfTheScreensRows(v, "zoom " + zoom);
                // - the line at most the class's 60 cm when the place has room that near (far off, 60 cm is less than the look's gap)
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

        // The panel's box clear of the search row, the bar and the zoom buttons (each as its owner registered it)
        private void ClearOfTheScreensRows(WallPanelView v, string when)
        {
            var layer = WorldLayer.Of(Session);
            foreach (var role in new[] { WorldRow.Top, WorldRow.Bar, WorldRow.Side })
                foreach (var r in layer.Rows(role))
                    Assert.IsFalse(WorldSpotRule.Hit(v.Box, new SpotBox(r.L, r.T, r.W, r.H), 0), when + ": clear of the " + role + " row " + r.L.ToString("F0") + "," + r.T.ToString("F0") + " box " + v.Box);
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

        // world.json's rules (WorldLayer.Use: the read, the Editor's live push) reach the panel the next frame, under its client's cell (WP-60)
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

            // - the App tab's app/world.json (WP-67) under the wall's override: its margin when the wall sets none, its class row's size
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
            // - a phone's camera (perspective) where the flat wall's stands, seeing the same wall: the turn reads as depth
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
                // - side by side in one print: 0 deg | 45 deg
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
            var v = View;
            var layer = WorldLayer.Of(Session);
            var f = ScreenFrame.Of(Camera.main);
            // - the screen's own rows, each registered by its owner (Find's search row, AppShell's bar, Wall's zoom buttons)
            yield return Frames(3);
            Assert.AreEqual(1, layer.Rows(WorldRow.Top).Count, "the search row registered itself");
            Assert.AreEqual(1, layer.Rows(WorldRow.Bar).Count, "the bar registered itself");
            Assert.AreEqual(1, layer.Rows(WorldRow.Side).Count, "the zoom buttons registered themselves");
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
            // - a small pan: the side holds
            WallArSessionHost.Of(Session).FlatView.Pan(new Vector2(6, 4));
            yield return Frames(3);
            Assert.AreEqual(side, v.State.Side, "the side kept while it fits");

            // - phone landscape: the band is the wide screen's
            using (new CardTestInput.FixedGameViewSize(844, 390))
            {
                yield return Frames(6);
                var fl = ScreenFrame.Of(Camera.main);
                var bl = layer.Band(fl);
                Assert.Greater(fl.W, fl.H, "precondition: landscape");
                // - never taller than the band: the whole panel smaller, one scale, inside it (WP-63); nearer (zoom 6) so it would not fit
                ARZoomState.SetZoom(6f, 1f, 12f);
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
            var (zoom, centre) = (ARZoomState.ZoomFactor, flat.Centre);
            var box = v.Box;
            var mid = f.ToPx(new Vector2((float)(box.X + box.W / 2), (float)(box.Y + box.H / 2)));
            float k = (float)(1 / f.PtPerPx);
            Vector2 a = mid + new Vector2(-30, 0) * k, b = mid + new Vector2(30, 0) * k;
            _eventBase = InputState.currentTime;
            Queue(1, TouchPhase.Began, a, 0);
            yield return null;
            Queue(2, TouchPhase.Began, b, 0.02);
            yield return null;
            // - spread to twice the span and move the middle 40 pt right, 20 pt down (pt: y down; pixels: y up)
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
            Assert.AreEqual(2, v.State.Zoom, 0.05, "the fingers twice as far apart: twice its size");
            Assert.AreEqual(40, v.State.Dx, 1.5, "moved with the fingers' middle (pt)");
            Assert.AreEqual(20, v.State.Dy, 1.5);
            Assert.IsTrue(v.State.Moved);
            CollectionAssert.AreEqual(new[] { true }, told, "moved told once");
            bool overAnchor = v.AnchorSeen.X > v.Box.X && v.AnchorSeen.X < v.Box.X + v.Box.W && v.AnchorSeen.Y > v.Box.Y && v.AnchorSeen.Y < v.Box.Y + v.Box.H;
            Assert.AreEqual(!overAnchor, v.Line.Shown, "the line shows unless the panel was moved over its anchor");
            Assert.AreEqual(zoom, ARZoomState.ZoomFactor, 1e-6, "the camera's zoom left alone");
            Assert.AreEqual(centre, flat.Centre, "the wall's pan left alone");
            yield return Print("wc_moved");

            // - a double tap on it: back to its place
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
            // - a control high on the screen over the panel's middle (it does not bound the band: the panel stays and hides)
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

        // The panel's middle in camera pixels
        private static Vector2 MiddlePx(WallPanelView v) =>
            ScreenFrame.Of(Camera.main).ToPx(new Vector2((float)(v.Box.X + v.Box.W / 2), (float)(v.Box.Y + v.Box.H / 2)));

        [UnityTest]
        public IEnumerator AnyContent_TheSameContainer_ScaledByItsOwnWidth_InEveryLook()
        {
            yield return Panel(new Vector2(300, 180), "ontap");
            var v = View;
            Assert.AreEqual(v.PanelPt * 300 / 390, v.Box.W, 0.5, "the narrower float: proportionally smaller");
            Assert.AreEqual(v.PanelPt * 180 / 390, v.Box.H, 0.5);
            yield return Print("wc_line_ontap");
            v.Hold(WallPanelDemo.Card(Session, v.AnchorId), WallPanelDemo.CardSize);
            // - about 40 % of the width with the wall's photo still sharp (it is 1280 px across the whole wall): zoom 4 (1.8 m) and the
            //   panel's own size set to 90 cm, as its client's In the world may (the skin read at a size the visitor reads it)
            var big = new WorldCell { size_cm = 90 };
            v.Cell = () => big;
            ARZoomState.SetZoom(4f, 1f, 12f);
            yield return Frames(4);
            Assert.AreEqual(v.PanelPt, v.Box.W, 0.5, "the card in the same container: the panel's width");
            foreach (var (style, mode) in new[] { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") })
            {
                ThemeController.SetTheme(style);
                ThemeController.SetMode(mode);
                yield return Frames(3);
                yield return Print("wc_look_" + style + "_" + mode);
            }
            // - the same looks on a landscape phone (the panel as tall as the band)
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
    }
}
