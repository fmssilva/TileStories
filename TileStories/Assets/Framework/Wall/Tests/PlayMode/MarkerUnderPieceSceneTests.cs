// The wall's marks under the pieces, by real taps on LivingRoom.
// Real taps on LivingRoom: a snapped piece takes the tap over its medallion (another place's marker taken nearer the wall than the piece: the room's own markers sort by their depth, U-WC2-DEPTH), the tab (never on its bar's edge) opens the place in flat and AR, the piece gone the marker is back; floating pieces stack by their distance from the wall, then Order, and take the taps of another place's marker and a real POI_Cluster under them; a room's marker under a piece draws under it, back at its depth once the piece is gone (U-MD11); a piece held by a real finger makes the wall inert; freed, a tucked marker gets back its displacement and hidden label.
// Prints (Explicit): snapped, 3 floating, Follow away × 4 looks in AR + the flat wall snapped → TestEvidence/Wall/marks_*.png, sheet TestEvidence/rounds/U-WC2-MARK/marks.jpg; the walk ends with no flat camera, no piece, no tab left.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Wall")]
    public class MarkerUnderPieceSceneTests : SearchSceneFixture
    {
        private const string Place = "painting";
        private static readonly (string theme, string mode)[] Looks = { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") };
        private readonly List<GameObject> _hidden = new();
        private readonly List<(Transform t, Vector3 at)> _moved = new();
        private Pose _camera;
        private float _fov;
        private LODController _lod;
        private bool _lodWas;

        [UnitySetUp]
        public IEnumerator KeepState()
        {
            _camera = new Pose(Camera.main.transform.position, Camera.main.transform.rotation);
            _fov = Camera.main.fieldOfView;
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            if (_lod != null) _lod.enabled = _lodWas;
            _lod = null;
            foreach (var (t, at) in _moved) if (t != null) t.position = at;
            _moved.Clear();
            if (Session != null)
            {
                WorldStatesDemo.TurnAway(Session, false);
                WorldStatesDemo.Reset(Session);
                OnTapHost.Of(Session).Close(false);
                WallArSessionHost.Of(Session).ShowFlat(false);
            }
            yield return null;
            if (Camera.main != null)
            {
                Camera.main.transform.SetPositionAndRotation(_camera.position, _camera.rotation);
                Camera.main.fieldOfView = _fov;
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

        private static IEnumerator Until(System.Func<bool> done, float s = 4f)
        {
            float t = Time.realtimeSinceStartup;
            while (!done() && Time.realtimeSinceStartup - t < s) yield return null;
        }

        private static IEnumerator Wait(float s)
        {
            float t = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup - t < s) yield return null;
        }

        private WorldLayer Layer => WorldLayer.Of(Session);
        private OnTapHost Tap => OnTapHost.Of(Session);
        private MarkerView Marker(string id = Place) => Session.SpawnedMarkers.First(m => m != null && m.PoiId == id);
        private static Vector2 Pt(Vector2 px) => ScreenFrame.Of(Camera.main).ToPt(px);
        private static Vector2 Seen(Vector3 world) => Camera.main.WorldToScreenPoint(world);
        private static Vector3 Home(MarkerView m) => m.SymbolCentreWorld + (m.UndisplacedWorldPosition - m.transform.position);

        private float Cm(MarkerView m) => WorldDepth.Cm(m.UndisplacedWorldPosition, Session.MarkerSpawnRoot.position, Session.MarkerSpawnRoot.forward);

        private static int MarkOrder(MarkerView m)
        {
            int o = int.MinValue;
            foreach (var c in m.GetComponentsInChildren<Canvas>(true)) o = Mathf.Max(o, c.sortingOrder);
            foreach (var r in m.GetComponentsInChildren<Renderer>(true)) o = Mathf.Max(o, r.sortingOrder);
            return o;
        }

        private IEnumerator Snapped(List<WorldPiece> into, bool flat, PlacingHold hold = PlacingHold.Stay)
        {
            if (flat) yield return WorldSceneStage.Flat(Session, Place, new Vector2(0.5f, 0.45f), _hidden);
            else WallArSessionHost.Of(Session).ShowFlat(false);
            yield return Frames(2);
            Assert.AreEqual(flat, Camera.main.orthographic, "precondition: " + (flat ? "the flat wall" : "the AR camera, no flat wall left over"));
            var piece = WorldStatesDemo.Hold(Session, hold, Place);
            Assert.IsNotNull(piece, "laid through the demo's Hold (group.Lay)");
            yield return Until(() => piece.IsSnapped && !piece.Settling && !piece.Flying);
            yield return Frames(6);
            Assert.IsTrue(piece.IsSnapped, "precondition: the visit flight snapped it");
            into.Add(piece);
        }

        private string Why(WorldPiece p)
        {
            var m = Marker();
            return " [medallion " + Seen(Home(m)) + " drawn at " + Seen(m.SymbolCentreWorld) + "; piece " + p.SeenRect + " quad " + (p.SeenQuad == null ? "-" : string.Join(" ", p.SeenQuad)) + "; tucked " + string.Join(",", Layer.Tucked) + "; ortho " + Camera.main.orthographic + "]";
        }

        private IEnumerator TapTheTab(WorldPiece piece, MarkerView m, Vector2 under)
        {
            Vector2 tab = Seen(m.SymbolCentreWorld);
            float r = Vector2.Distance(tab, Seen(m.SymbolCentreWorld + Camera.main.transform.right * (m.SymbolDiameterWorld / 2f)));
            Vector2 outside = tab + (tab - under).normalized * (r * 0.6f);
            Assert.IsFalse(piece.Holds(Pt(outside)), "precondition: the tab's visible half lies outside the piece" + Why(piece));
            yield return Finger(outside);
            yield return Frames(4);
            Assert.AreEqual(Place, Tap.OpenPoiId, "a real tap on the tab opens its place's On tap" + Why(piece));
            Tap.Close(false);
            SelectionEventBus.Clear();
            yield return Frames(2);
        }

        private static bool NotOnTheBar(WorldPiece p, Vector2 pt) => !(p.BarRect is Rect b) || !b.Contains(pt);

        [UnityTest]
        public IEnumerator ASnappedPiece_TakesTheTapOverItsMedallion_TheTabOpensThePlace_ThePieceGoneTheMarkerIsBack()
        {
            var laid = new List<WorldPiece>();
            yield return Snapped(laid, flat: true);
            yield return new WaitForEndOfFrame();
            var piece = laid[0];
            var m = Marker();
            Vector2 under = Seen(Home(m));
            Assert.IsTrue(piece.Holds(Pt(under)), "precondition: the piece covers its place's point" + Why(piece));
            Assert.IsTrue(Layer.Tucked.Contains(Place), "covered: the medallion is tucked" + Why(piece));
            Assert.IsFalse(m.LabelTextEnabled, "its name hidden while tucked");
            Vector2 tab = Seen(m.SymbolCentreWorld);
            Assert.Greater(Vector2.Distance(tab, under), 4f, "the medallion moved to the piece's edge" + Why(piece));
            var tp = Pt(tab);
            var sr = piece.SeenRect;
            float edge = Mathf.Min(Mathf.Min(Mathf.Abs(tp.x - sr.xMin), Mathf.Abs(tp.x - sr.xMax)), Mathf.Min(Mathf.Abs(tp.y - sr.yMin), Mathf.Abs(tp.y - sr.yMax)));
            Assert.Less(edge, 3f, "its centre on one of the piece's edges: half of it showing" + Why(piece));
            var barEdge = WorldStackRule.BarEdge(sr, piece.BarRect);
            Assert.AreNotEqual(TabEdge.None, barEdge, "precondition: the snapped piece shows its bar");
            Assert.Greater(Mathf.Abs(tp.y - (barEdge == TabEdge.Top ? sr.yMin : sr.yMax)), 3f, "never on the edge its bar sits on (" + barEdge + ")" + Why(piece));
            Assert.Less(MarkOrder(m), piece.Body.Renderer.sortingOrder, "the marker draws under the piece");

            yield return TapTheTab(piece, m, under);

            yield return Finger(under);
            yield return Frames(4);
            Assert.IsNull(Tap.OpenPoiId, "a tap where the medallion was opened no On tap" + Why(piece));
            Assert.IsNull(SelectionEventBus.CurrentPoiId, "and selected nothing");
            Assert.IsTrue(piece.BarOpen, "the piece took it: its bar opened");

            piece.Return();
            yield return Until(() => !Layer.Place(Place).Pieces.Any(p => p != null), 5f);
            yield return Frames(3);
            Assert.IsFalse(Layer.Place(Place).Pieces.Any(p => p != null), "precondition: the piece went back");
            Assert.IsFalse(Layer.Tucked.Contains(Place), "the piece gone: no tab");
            Assert.Less(Vector3.Distance(m.transform.position, m.UndisplacedWorldPosition), 1e-4f, "the medallion back on its point");
            Assert.IsTrue(m.LabelTextEnabled, "its name back");
            yield return Finger(Seen(m.SymbolCentreWorld));
            yield return Frames(4);
            Assert.AreEqual(Place, Tap.OpenPoiId, "the same marker is tappable again");
        }

        [UnityTest]
        public IEnumerator APieceOverAnotherPlace_TakesItsTap_ItIsNotTucked()
        {
            var laid = new List<WorldPiece>();
            yield return Snapped(laid, flat: true);
            var piece = laid[0];
            var r = piece.SeenRect;
            var inside = new Vector2(r.xMin + r.width * 0.75f, r.yMin + r.height * 0.3f);
            Vector2 px = ScreenFrame.Of(Camera.main).ToPx(inside);
            Assert.IsTrue(piece.Holds(inside), "precondition: a point well inside the piece");
            var other = Session.SpawnedMarkers.First(m => m != null && m.PoiId != Place && m.gameObject.activeInHierarchy && Cm(m) < WorldDepth.SkinCm);
            _moved.Add((other.transform, other.transform.position));
            var ray = Camera.main.ScreenPointToRay(px);
            var wall = new Plane(Session.MarkerSpawnRoot.forward, other.SymbolCentreWorld);
            Assert.IsTrue(wall.Raycast(ray, out float d), "precondition: the point on the wall");
            other.transform.position += ray.GetPoint(d) - other.SymbolCentreWorld;
            yield return Frames(4);
            Assert.IsTrue(piece.Holds(Pt(Seen(other.SymbolCentreWorld))), "precondition: the other place's medallion under the piece");
            Assert.IsFalse(Layer.Tucked.Contains(other.PoiId), "another place's marker is never tucked: it only goes under");
            Assert.Less(MarkOrder(other), piece.Body.Renderer.sortingOrder, "and draws under the piece");

            yield return Finger(Seen(other.SymbolCentreWorld));
            yield return Frames(4);
            Assert.IsNull(Tap.OpenPoiId, "a tap on the covered marker opened nothing" + Why(piece));
            Assert.AreNotEqual(other.PoiId, SelectionEventBus.CurrentPoiId, "nor selected it");
        }

        [UnityTest]
        public IEnumerator APieceOverARoomsPlace_DrawsOverItsMarkerWhileItCovers_ThePieceGoneTheMarkerKeepsItsDepth()
        {
            var laid = new List<WorldPiece>();
            yield return Snapped(laid, flat: true);
            var piece = laid[0];
            var r = piece.SeenRect;
            Vector2 px = ScreenFrame.Of(Camera.main).ToPx(new Vector2(r.xMin + r.width * 0.75f, r.yMin + r.height * 0.3f));
            var room = Session.SpawnedMarkers.FirstOrDefault(m => m != null && m.PoiId != Place && m.gameObject.activeInHierarchy && Cm(m) > WorldDepth.SkinCm + 1f && m.GetComponent<Canvas>() != null);
            Assert.IsNotNull(room, "precondition: a room's place, its marker off the wall nearer than the piece");
            var canvas = room.GetComponent<Canvas>();
            int own = WorldStackRule.Order(WorldLayerId.Markers, Cm(room), WorldStackRule.MarkRank);
            Assert.Greater(own, piece.Body.Renderer.sortingOrder, "precondition: by its depth alone it would draw over the piece");
            _moved.Add((room.transform, room.transform.position));
            var ray = Camera.main.ScreenPointToRay(px);
            var plane = new Plane(Session.MarkerSpawnRoot.forward, room.SymbolCentreWorld);
            Assert.IsTrue(plane.Raycast(ray, out float d), "precondition: the point at the marker's depth");
            room.transform.position += ray.GetPoint(d) - room.SymbolCentreWorld;
            yield return Frames(4);
            Assert.IsTrue(piece.Holds(Pt(Seen(room.SymbolCentreWorld))), "precondition: the room's medallion under the piece");
            Assert.IsFalse(Layer.Tucked.Contains(room.PoiId), "another place's marker is never tucked");
            Assert.Less(canvas.sortingOrder, piece.Body.Renderer.sortingOrder, "a piece over a medallion draws over it, whatever its depth (U-MD11)");

            WorldStatesDemo.Reset(Session);
            yield return Until(() => !Layer.Places.Any(g => g.Pieces.Any(p => p != null)), 5f);
            yield return Frames(4);
            Assert.AreEqual(own, canvas.sortingOrder, "the piece gone, the marker keeps its own depth");
        }

        [UnityTest]
        public IEnumerator InAR_LaidOverTheMarks_AwayItFloats_ItsMedallionFreed()
        {
            var laid = new List<WorldPiece>();
            yield return Snapped(laid, flat: false, PlacingHold.Follow);
            var piece = laid[0];
            var m = Marker();
            Assert.AreEqual(WorldStackRule.Body(true, 0), piece.Body.Renderer.sortingOrder, "snapped and untouched: the wall's skin");
            Assert.Less(MarkOrder(m), piece.Body.Renderer.sortingOrder, "its marker under it");
            Assert.IsTrue(Layer.Tucked.Contains(Place), "its medallion tucked in AR too" + Why(piece));
            yield return new WaitForEndOfFrame();
            yield return TapTheTab(piece, m, Seen(Home(m)));
            Assert.IsTrue(piece.IsSnapped && !piece.Away, "precondition: still laid after the tab's tap");

            Assert.IsTrue(WorldStatesDemo.TurnAway(Session, true), "precondition: the Mock turns the camera");
            yield return Until(() => piece.Away && !piece.Flying, 5f);
            yield return Frames(4);
            Assert.IsTrue(piece.Away, "precondition: Follow let it go");
            Assert.AreEqual(WorldStackRule.Piece(new StackPiece(piece.Order, false, false, piece.WallCm), 0), piece.Body.Renderer.sortingOrder, "away: by its distance from the wall");
            Assert.IsFalse(Layer.Tucked.Contains(Place), "its place no longer under it: the medallion freed" + Why(piece));
            Assert.Less(Vector3.Distance(m.transform.position, m.UndisplacedWorldPosition), 1e-4f, "back on its point");
        }

        [UnityTest]
        public IEnumerator FloatingPieces_StackByOrder_TakeTheTapsOfAnotherPlaceAndARealCluster_UnderThem()
        {
            WallArSessionHost.Of(Session).ShowFlat(false);
            yield return Frames(2);
            WorldStatesDemo.AtOnce(Session, WorldStatesDemo.AtOnceCases.First(c => c.Name == "3 floating"), Place);
            yield return Until(() => WorldStatesDemo.AtOncePieces.Count == 3 && WorldStatesDemo.AtOncePieces.All(p => p != null && !p.Flying && p.Slot.HasValue), 6f);
            yield return Frames(6);
            var pieces = WorldStatesDemo.AtOncePieces.OrderBy(p => p.Order).ToList();
            Assert.AreEqual(3, pieces.Count, "precondition: three floating pieces");
            for (int i = 0; i < pieces.Count; i++)
            {
                Assert.IsFalse(pieces[i].OnTheWall, "precondition: floating, not laid");
                Assert.AreEqual(WorldStackRule.Piece(new StackPiece(pieces[i].Order, false, false, pieces[i].WallCm), i), pieces[i].Body.Renderer.sortingOrder, "each piece stacks itself by its distance from the wall, then its Order (WorldPiece.Dress → StackOf), rank " + i);
                if (i > 0) Assert.Greater(pieces[i].Body.Renderer.sortingOrder, pieces[i - 1].Body.Renderer.sortingOrder, "the newer, nearer piece over the older");
            }
            var top = pieces[2];
            var r = top.SeenRect;
            Vector2 a = new(r.xMin + r.width * 0.3f, r.yMin + r.height * 0.35f), b = new(r.xMin + r.width * 0.7f, r.yMin + r.height * 0.6f);
            Assert.IsTrue(top.Holds(a) && top.Holds(b) && NotOnTheBar(top, a) && NotOnTheBar(top, b), "precondition: two points well inside the newest piece");

            var other = Session.SpawnedMarkers.FirstOrDefault(m => m != null && m.PoiId != Place && m.gameObject.activeInHierarchy && InView(m.SymbolCentreWorld) && Cm(m) < pieces[0].WallCm);
            Assert.IsNotNull(other, "precondition: another place's marker in front of the camera, nearer the wall than the pieces");
            _moved.Add((other.transform, other.transform.position));
            other.transform.position += OnTheWall(a, other.SymbolCentreWorld) - other.SymbolCentreWorld;
            yield return Frames(4);
            Assert.IsTrue(top.Holds(Pt(Seen(other.SymbolCentreWorld))), "precondition: the other place's medallion under the floating piece");
            Assert.IsFalse(Layer.Tucked.Contains(other.PoiId), "another place's marker only goes under");
            Assert.Less(MarkOrder(other), pieces[0].Body.ShadowBody.GetComponent<MeshRenderer>().sortingOrder, "and draws under every floating piece");
            yield return Finger(Seen(other.SymbolCentreWorld));
            yield return Frames(4);
            Assert.IsNull(Tap.OpenPoiId, "a real tap on the covered marker opened nothing");
            Assert.AreNotEqual(other.PoiId, SelectionEventBus.CurrentPoiId, "nor selected it");

            var lod = Object.FindFirstObjectByType<LODController>();
            Assert.IsNotNull(lod, "precondition: the wall's LOD, the clusters' owner");
            const BindingFlags Own = BindingFlags.NonPublic | BindingFlags.Instance;
            var prefab = (GameObject)typeof(LODController).GetField("_clusterPrefab", Own).GetValue(lod);
            Assert.IsNotNull(prefab, "precondition: the wall's cluster prefab (POI_Cluster)");
            Vector3 at = OnTheWall(b, other.SymbolCentreWorld);
            var go = Object.Instantiate(prefab, at, Quaternion.identity, Session.MarkerSpawnRoot);
            int clusters = 0;
            System.Action<IReadOnlyList<string>> count = _ => clusters++;
            SelectionEventBus.OnClusterSelected += count;
            try
            {
                var view = go.GetComponent<MarkerClusterView>();
                view.Initialize(new List<MarkerView> { other, Marker() }, Session.WallIconLibrary, (LodSettings)typeof(LODController).GetField("_settings", Own).GetValue(lod));
                view.PositionAt(at, Session.MarkerSpawnRoot);
                view.SetVisible(true);
                yield return Frames(3);
                Vector2 seen = Seen(view.transform.position);
                Assert.IsTrue(top.Holds(Pt(seen)), "precondition: the cluster under the floating piece");
                Assert.Less(MarkOrder(go), top.Body.Renderer.sortingOrder, "the cluster draws under the piece");
                yield return Finger(seen);
                yield return Frames(4);
                Assert.AreEqual(0, clusters, "a real tap on the cluster under the piece reports nothing (the piece claims it)");

                WorldStatesDemo.Reset(Session);
                yield return Until(() => !Layer.Places.Any(g => g.Pieces.Any(p => p != null)), 5f);
                yield return Frames(4);
                Assert.IsFalse(Layer.Inert, "precondition: the pieces gone, the wall live");
                foreach (var near in Session.SpawnedMarkers.Where(n => n != null && n != other && n.PoiId != Place && n.gameObject.activeInHierarchy && Cm(n) > Cm(other)
                             && Vector2.Distance(Seen(n.SymbolCentreWorld), Seen(view.transform.position)) < 80f).ToList())
                {
                    near.gameObject.SetActive(false);
                    _hidden.Add(near.gameObject);
                }
                yield return Finger(Seen(view.transform.position));
                yield return Frames(4);
                Assert.AreEqual(1, clusters, "the pieces gone, the same real tap reaches the cluster (the control; a room's marker nearer the camera there is set aside, it would draw and take the tap over the cluster) [open " + Tap.OpenPoiId + ", selected " + SelectionEventBus.CurrentPoiId + "]");
            }
            finally
            {
                SelectionEventBus.OnClusterSelected -= count;
                Object.Destroy(go);
            }
        }

        private static bool InView(Vector3 world)
        {
            var v = Camera.main.WorldToViewportPoint(world);
            return v.z > 0f && v.x > 0.05f && v.x < 0.95f && v.y > 0.05f && v.y < 0.95f;
        }

        private static Vector3 OnTheWall(Vector2 pt, Vector3 onPlane)
        {
            var cam = Camera.main;
            var ray = cam.ScreenPointToRay(ScreenFrame.Of(cam).ToPx(pt));
            Assert.IsTrue(new Plane(-cam.transform.forward, onPlane).Raycast(ray, out float d), "precondition: the point at the marker's depth " + pt + " " + onPlane + " cam " + cam.transform.position);
            return ray.GetPoint(d);
        }

        private static int MarkOrder(GameObject g)
        {
            int o = int.MinValue;
            foreach (var c in g.GetComponentsInChildren<Canvas>(true)) o = Mathf.Max(o, c.sortingOrder);
            foreach (var x in g.GetComponentsInChildren<Renderer>(true)) o = Mathf.Max(o, x.sortingOrder);
            return o;
        }

        [UnityTest]
        public IEnumerator APieceHeldByARealFinger_TheWallIsInert_ATapOnAMarkerDoesNothing_ReleasedItSelects()
        {
            var laid = new List<WorldPiece>();
            yield return Snapped(laid, flat: true);
            var piece = laid[0];
            var r = piece.SeenRect;
            Vector2 grip = new(r.xMin + r.width * 0.5f, r.yMin + r.height * 0.4f);
            Assert.IsTrue(piece.Holds(grip) && NotOnTheBar(piece, grip), "precondition: a grip well inside the piece");
            var frame = ScreenFrame.Of(Camera.main);
            var free = Session.SpawnedMarkers.FirstOrDefault(m => m != null && m.PoiId != Place && m.gameObject.activeInHierarchy && m.AlphaNow > 0.99f && InView(m.SymbolCentreWorld) && Clear(piece, Pt(Seen(m.SymbolCentreWorld))));
            Assert.IsNotNull(free, "precondition: another place's marker in the open");
            Vector2 tapAt = Seen(free.SymbolCentreWorld);

            using (var input = new BackgroundSafeInput())
            {
                var screen = BackgroundSafeInput.AddEnabled<Touchscreen>();
                try
                {
                    yield return Frames(2);
                    InputSystem.QueueStateEvent(screen, new TouchState { touchId = 61, phase = UnityEngine.InputSystem.TouchPhase.Began, position = frame.ToPx(grip), pressure = 1f });
                    yield return Frames(4);
                    Assert.IsTrue(piece.Held, "a real finger holds the piece");
                    Assert.IsTrue(Layer.Inert, "held: the wall is inert");
                    InputSystem.QueueStateEvent(screen, new TouchState { touchId = 62, phase = UnityEngine.InputSystem.TouchPhase.Began, position = tapAt, pressure = 1f });
                    yield return Frames(2);
                    InputSystem.QueueStateEvent(screen, new TouchState { touchId = 62, phase = UnityEngine.InputSystem.TouchPhase.Ended, position = tapAt, pressure = 1f });
                    yield return Frames(4);
                    Assert.IsNull(Tap.OpenPoiId, "a real tap on a marker while the piece is held opened nothing");
                    Assert.AreNotEqual(free.PoiId, SelectionEventBus.CurrentPoiId, "nor selected it");
                    InputSystem.QueueStateEvent(screen, new TouchState { touchId = 61, phase = UnityEngine.InputSystem.TouchPhase.Ended, position = frame.ToPx(grip), pressure = 1f });
                    yield return Frames(4);
                }
                finally
                {
                    if (screen != null && screen.added) InputSystem.RemoveDevice(screen);
                }
            }
            Assert.IsFalse(piece.Held, "let go");
            Assert.IsFalse(Layer.Inert, "let go: the wall is live");
            yield return Until(() => !piece.Controls.Shown && !piece.BarOpen, (float)piece.Limits.HideS + 2f);
            Tap.Close(false);
            SelectionEventBus.Clear();
            yield return Frames(2);
            yield return Finger(Seen(free.SymbolCentreWorld));
            yield return Frames(4);
            Assert.AreEqual(free.PoiId, SelectionEventBus.CurrentPoiId, "the same real tap now selects the marker (the control)");
        }

        private static bool Clear(WorldPiece p, Vector2 pt)
        {
            var f = ScreenFrame.Of(Camera.main);
            float w = (float)f.W, h = (float)f.H;
            var grown = new Rect(p.SeenRect.xMin - 40f, p.SeenRect.yMin - 40f, p.SeenRect.width + 80f, p.SeenRect.height + 80f);
            return pt.x > 40f && pt.x < w - 40f && pt.y > h * 0.15f && pt.y < h * 0.7f && !grown.Contains(pt) && NotOnTheBar(p, pt);
        }

        [UnityTest]
        public IEnumerator ATuckedMarker_Freed_GetsBackItsDisplacementAndItsHiddenLabel()
        {
            yield return WorldSceneStage.Flat(Session, Place, new Vector2(0.5f, 0.45f), _hidden);
            yield return Frames(2);
            _lod = Object.FindFirstObjectByType<LODController>();
            Assert.IsNotNull(_lod, "precondition: the wall's LOD");
            _lodWas = _lod.enabled;
            _lod.enabled = false;
            var m = Marker();
            var label = (Component)typeof(MarkerView).GetField("labelText", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(m);
            try
            {
                m.ApplyMarkerOffset(Camera.main, new Vector2(14f, -6f));
                m.SetLabelVisible(false);
                label.gameObject.SetActive(false);
                Vector3 displaced = m.transform.localPosition;
                Assert.Greater(Vector3.Distance(m.transform.position, m.UndisplacedWorldPosition), 1e-4f, "precondition: displaced (the resolver's offset)");

                var piece = WorldStatesDemo.Hold(Session, PlacingHold.Stay, Place);
                Assert.IsNotNull(piece, "laid through the demo's Hold");
                yield return Until(() => piece.IsSnapped && !piece.Settling && !piece.Flying);
                yield return Frames(6);
                yield return new WaitForEndOfFrame();
                Assert.IsTrue(Layer.Tucked.Contains(Place), "tucked" + Why(piece));
                Assert.Greater(Vector3.Distance(m.transform.localPosition, displaced), 1e-4f, "precondition: the tab moved it");

                piece.Return();
                yield return Until(() => !Layer.Place(Place).Pieces.Any(p => p != null), 5f);
                yield return Frames(3);
                Assert.IsFalse(Layer.Tucked.Contains(Place), "freed");
                Assert.Less(Vector3.Distance(m.transform.localPosition, displaced), 1e-4f, "freed: back where the resolver had put it, not on its bare point");
                Assert.Greater(Vector3.Distance(m.transform.position, m.UndisplacedWorldPosition), 1e-4f, "its displacement kept");
                Assert.IsFalse(m.LabelTextEnabled, "the label the resolver hid stays hidden");
                Assert.IsFalse(label.gameObject.activeSelf, "the label LOD hid stays hidden");
            }
            finally
            {
                label.gameObject.SetActive(true);
                m.SetLabelVisible(true);
                m.ClearMarkerOffset();
            }
        }

        private static IEnumerator Shot(string name, float settleS = 0.8f)
        {
            yield return Wait(settleS);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(TestEvidence.PathFor("Wall", name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }

        private IEnumerator Reset()
        {
            WorldStatesDemo.TurnAway(Session, false);
            WorldStatesDemo.Reset(Session);
            WallArSessionHost.Of(Session).ShowFlat(false);
            yield return Frames(3);
            Camera.main.transform.SetPositionAndRotation(_camera.position, _camera.rotation);
            Camera.main.fieldOfView = _fov;
            yield return Frames(2);
        }

        [UnityTest, Explicit("print walk")]
        public IEnumerator Prints_Snapped_ThreeFloating_FollowAway_FourLooks_AndTheFlatWall()
        {
            foreach (var (theme, mode) in Looks)
            {
                ThemeController.SetTheme(theme);
                ThemeController.SetMode(mode);
                var laid = new List<WorldPiece>();
                yield return Snapped(laid, flat: false);
                yield return Shot("marks_snapped_" + theme + "_" + mode);
                yield return Reset();

                WorldStatesDemo.AtOnce(Session, WorldStatesDemo.AtOnceCases.First(c => c.Name == "3 floating"), Place);
                yield return Until(() => WorldStatesDemo.AtOncePieces.Count == 3 && WorldStatesDemo.AtOncePieces.All(p => p != null && !p.Flying && p.Slot.HasValue), 6f);
                yield return Shot("marks_3floating_" + theme + "_" + mode, 1.2f);
                yield return Reset();

                laid.Clear();
                yield return Snapped(laid, flat: false, PlacingHold.Follow);
                WorldStatesDemo.TurnAway(Session, true);
                yield return Until(() => laid[0].Away && !laid[0].Flying, 5f);
                yield return Shot("marks_away_" + theme + "_" + mode);
                yield return Reset();
            }
            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
            var flat = new List<WorldPiece>();
            yield return Snapped(flat, flat: true);
            yield return Shot("marks_flat_snapped_premium_light");
            yield return Reset();
            foreach (var g in _hidden) if (g != null) g.SetActive(true);
            _hidden.Clear();
            yield return Frames(3);
            Assert.IsFalse(Camera.main.orthographic, "the walk leaves no flat camera");
            Assert.IsFalse(Layer.Places.Any(g => g.Pieces.Any(p => p != null)), "the walk leaves no piece");
            Assert.AreEqual(0, Layer.Tucked.Count, "the walk leaves no tab");
            Assert.IsFalse(Layer.Inert, "the walk leaves the wall live");
        }
    }
}
