// The real Panorama wall: draw order follows distance from the wall.
// On the printed dev wall (mock AR), WorldStatesDemo.Layers lays the place's own piece snapped and 2 floats, the newest pushed back to 3 cm: from the front and at 45°, every marker (5 cm) and cluster is under every float in front of it and under the skin, over the pushed-back one (U-WC2-DEPTH). The wall panel stands its own number off the wall (10 cm), whatever the marker's cell (U-WORLD-LAYERS-1).
// U-WORLD-FACES: the same wall bent into a U (three arms, two +90 turns) and a round wall (12 faces): every marker, the laid pieces on the side arms, the panel opened from a side arm and the reserved placeholders stand their own number off their own face, never off the root's one normal; Prints_UWall (Explicit) shows it from above and at 45°, then the wall's own flat faces as before → TestEvidence/Wall/faces_*.png. Prints (Explicit): head-on and 45° × 4 looks + the flat wall, with the move arrows open and the reserved rows' placeholders over what they read against, + the Opaque 3D placeholder half over an open panel → TestEvidence/Wall/depth_*.png, sheet TestEvidence/rounds/U-WORLD-LAYERS-1/layers.jpg; the walk ends with no piece, no tab, no flat camera, the look and the camera as found; the scene unloads after. The flat wall has no depth handle: nothing pushed back there. A new free piece takes the face its view meets, one let go past a corner lands on the face under the finger; clusters seen across the U stand and sort on their own face.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace TileStories.Tests
{
    [Category("Wall")]
    public class WorldStackSceneTests : PanoramaWorldFixture
    {
        private IEnumerable<(string what, int order, float cm)> Marks()
        {
            var root = _session.MarkerSpawnRoot;
            foreach (var m in _session.SpawnedMarkers)
                if (m != null && m.isActiveAndEnabled && m.TryGetComponent(out Canvas c))
                    yield return ("marker " + m.PoiId, c.sortingOrder, WorldDepth.Cm(m.UndisplacedWorldPosition, root.position, root.forward));
            foreach (var v in Object.FindObjectsByType<MarkerClusterView>(FindObjectsSortMode.None))
                if (v != null && v.isActiveAndEnabled && v.TryGetComponent(out Canvas c))
                    yield return ("cluster " + v.name, c.sortingOrder, WorldDepth.Cm(v.transform.position, root.position, root.forward));
        }

        [UnityTest]
        public IEnumerator DrawOrderFollowsDepth([Values(DemoView.Front, DemoView.Left45)] DemoView view)
        {
            yield return Layers(view);
            var cam = Camera.main;
            var root = _session.MarkerSpawnRoot;
            float angle = Vector3.Angle(cam.transform.forward, root.forward);
            if (view == DemoView.Front) Assert.Less(angle, 15f, "precondition: seen head-on");
            else Assert.That(angle, Is.InRange(30f, 60f), "precondition: seen at about 45°");

            var marks = Marks().ToList();
            Assert.Greater(marks.Count, 3, "precondition: the wall's markers");
            foreach (var (what, order, cm) in marks.Where(x => x.what.StartsWith("marker")))
            {
                Assert.AreEqual(WorldDepth.MarkerCm, cm, 0.05f, what + ": a wall-plane place stands MarkerCm in front of the wall");
                Assert.AreEqual(WorldStackRule.Order(WorldLayerId.Markers, cm, WorldStackRule.MarkRank), order, what + ": its canvas at its depth, one over its leader line");
            }
            var pieces = WorldStatesDemo.AtOncePieces;
            var skin = pieces.Single(p => p.IsSnapped);
            var back = WorldStatesDemo.PushedBack;
            Assert.IsTrue(skin.OnTheWall, "precondition: the place's own piece snapped");
            Assert.AreEqual(WorldDepth.LiftCm, skin.WallCm, 0.05f, "the snapped piece stays 1 cm off the wall: it matches its place from any angle");
            Assert.AreEqual(WorldStackRule.Body(true, 0), skin.Body.Renderer.sortingOrder, "it sorts as the wall's skin");
            Assert.AreEqual(WorldStatesDemo.PushedCm, back.WallCm, 0.3f, "the pushed-back float at 3 cm");
            foreach (var p in pieces)
            {
                int body = p.Body.Renderer.sortingOrder;
                foreach (var (what, order, cm) in marks)
                {
                    if (p == skin || p.WallCm > cm)
                        Assert.Greater(body - 1, order, "piece at " + p.WallCm.ToString("0.0") + " cm (its shadow too) over " + what + " at " + cm.ToString("0.0") + " cm, " + view);
                    else
                        Assert.Less(body, order, "piece at " + p.WallCm.ToString("0.0") + " cm under " + what + " at " + cm.ToString("0.0") + " cm, " + view);
                }
            }
            var floats = pieces.Where(p => p != skin && p != back).ToList();
            Assert.AreEqual(1, floats.Count);
            foreach (var f in floats)
            {
                Assert.GreaterOrEqual(f.WallCm, WorldDepth.FrontCm - 0.1f, "a float starts at FrontCm");
                Assert.Greater(f.Body.Renderer.sortingOrder, skin.Body.Renderer.sortingOrder, "every float over the skin");
            }
            Assert.Less(back.Body.Renderer.sortingOrder, skin.Body.Renderer.sortingOrder, "the pushed-back float under the skin too (3 cm < 5.5)");
        }

        [UnityTest]
        public IEnumerator Panel_StandsItsOwnNumberOffTheWall_TheMarkersCellDoesNotMoveIt()
        {
            string place = Place;
            Layer.Place(place).Open(WorldClasses.Panel, null, WallPanelDemo.Card(_session, place));
            WallPanelView panel = null;
            yield return Until(() => (panel = OpenPanel) != null);
            yield return Wait(0.5f);
            Assert.IsNotNull(panel, "precondition: the panel open");
            var marker = _session.SpawnedMarkers.First(m => m != null && m.PoiId == place);
            Assert.AreEqual(WorldDepth.MarkerCm, CmOf(marker.UndisplacedWorldPosition), 0.05f, "precondition: a wall-plane place, its marker 5 cm off");
            Assert.AreEqual(WorldDepth.PanelCm, CmOf(panel.transform.position), 0.3f, "10 means 10 cm from the wall, not from the marker");
            Assert.AreEqual(WorldStackRule.Order(WorldLayerId.WallPanel), panel.GetComponentInChildren<Renderer>().sortingOrder, "in the Wall panel row");
            float was = _session.MarkerCm;
            try
            {
                _session.UseMarkerCm(12f);
                yield return Wait(0.5f);
                marker = _session.SpawnedMarkers.First(m => m != null && m.PoiId == place);
                Assert.AreEqual(12f, CmOf(marker.UndisplacedWorldPosition), 0.05f, "precondition: the marker's cell moved the marker");
                Assert.AreEqual(WorldDepth.PanelCm, CmOf(panel.transform.position), 0.3f, "the marker's cell does not move the panel");
            }
            finally
            {
                _session.UseMarkerCm(was);
            }
        }

        private MarkerView OnFace(string faceId, int rank = 0)
        {
            var faces = _session.Config.plane.faces;
            var f = faces.Find(x => x.id == faceId);
            return _session.SpawnedMarkers.Where(m => m != null && m.isActiveAndEnabled)
                .Select(m => (m, x: (double)m.GetComponentInParent<POIAnchor>().Data.position.x * 100))
                .Where(t => WallFaceRule.FaceAt(faces, t.x) == f)
                .OrderBy(t => System.Math.Abs(t.x - (f.x0_cm + f.w_cm / 2))).Select(t => t.m).Skip(rank).FirstOrDefault();
        }

        private static void StandBefore(MarkerView m)
        {
            var face = m.Face;
            Camera.main.transform.SetPositionAndRotation(m.transform.position - face.forward * 1.6f, Quaternion.LookRotation(face.forward, face.up));
        }

        private static float Along(Transform face, Vector3 world) => WorldDepth.Cm(world, face.position, face.forward);

        private readonly List<WorldPiece> _shaped = new();

        private IEnumerator TheU()
        {
            _shaped.Clear();
            WorldStatesDemo.Shape(_session, WorldStatesDemo.WallShape.U);
            for (int i = 0; i < 5; i++) yield return null;
            foreach (var arm in new[] { "u_left", "u_right" })
            {
                var m = OnFace(arm);
                Assert.IsNotNull(m, "precondition: a place on " + arm);
                StandBefore(m);
                for (int i = 0; i < 3; i++) yield return null;
                var item = new WorldItem { Id = "faces-" + m.PoiId, Picture = WallPanelDemo.Guide(_session, m.PoiId).Photo, Entry = "faces walk" };
                item.World.w = WorldMediaRule.Address(m.PoiId);
                var piece = Layer.Place(m.PoiId).Lay(item, PlacingAids.Visit(WorldClassResolver.SnapOverlapOf(Layer.World, Layer.App), PlacingHold.Stay), WorldStatesDemo.DockRect());
                _shaped.Add(piece);
                yield return Until(() => piece != null && piece.IsSnapped && !piece.Flying && !piece.Settling);
                Assert.IsTrue(piece.IsSnapped, "precondition: the piece snapped on " + arm);
            }
            Assert.IsTrue(_shaped.All(p => p != null && p.Body.Renderer != null), "precondition: both pieces laid");
            var right = OnFace("u_right", 1);
            Assert.IsNotNull(right, "precondition: a second place on the right arm for the panel");
            Layer.Place(right.PoiId).Open(WorldClasses.Panel, null, WallPanelDemo.Card(_session, right.PoiId));
            yield return Until(() => OpenPanel != null);
            yield return Wait(0.6f);
            Assert.IsNotNull(OpenPanel, "precondition: the panel open from the right arm");
            Assert.IsTrue(_shaped.All(p => p != null && p.Body.Renderer != null), "precondition: the panel leaves the pieces laid");
            WorldStatesDemo.Reserve(_session, right.PoiId);
            for (int i = 0; i < 3; i++) yield return null;
        }

        [UnityTest]
        public IEnumerator UWall_EveryLayerStandsInFrontOfItsOwnFace()
        {
            yield return TheU();
            var root = _session.MarkerSpawnRoot;
            int side = 0;
            foreach (var m in _session.SpawnedMarkers.Where(m => m != null && m.isActiveAndEnabled))
            {
                Assert.AreEqual(WorldDepth.MarkerCm, Along(m.Face, m.UndisplacedWorldPosition), 0.05f, "marker " + m.PoiId + ": 5 cm along its own face's normal");
                if (m.Face == root) continue;
                side++;
                Assert.Greater(Mathf.Abs(Along(root, m.UndisplacedWorldPosition) - WorldDepth.MarkerCm), 1f, "marker " + m.PoiId + ": on a turned arm the root's normal is not its own");
            }
            Assert.Greater(side, 2, "precondition: places on the turned arms");
            foreach (var p in _shaped)
            {
                var m = _session.SpawnedMarkers.First(x => x != null && x.PoiId == p.Group.PoiId);
                Assert.AreSame(m.Face, p.Wall, "the piece stands on its place's face");
                Assert.AreEqual(p.WallCm, Along(p.Wall, p.Body.Renderer.transform.position), 0.1f, "piece at " + m.PoiId + ": its body WallCm along its own face");
                Assert.AreEqual(WorldDepth.LiftCm, p.WallCm, 0.05f, "a snapped piece 1 cm off its face");
            }
            var panel = OpenPanel;
            var anchor = _session.SpawnedMarkers.First(x => x != null && x.PoiId == panel.AnchorId);
            Assert.AreNotSame(root, anchor.Face, "precondition: the panel's place on a turned arm");
            Assert.AreEqual(WorldDepth.PanelCm, Along(anchor.Face, panel.transform.position), 0.3f, "the panel 10 cm along its arm's normal");
            Assert.Greater(Vector3.Dot(panel.transform.forward, anchor.Face.forward), 0.5f, "the panel turned with its arm");
            foreach (var r in WorldStatesDemo.Placeholders)
            {
                var (id, cm, _) = WorldStatesDemo.Reserved.First(x => r.name == "reserved " + x.Id);
                Assert.AreEqual(cm, Along(anchor.Face, r.transform.position), 0.05f, r.name + ": its number along the arm's normal");
            }
        }

        private Transform FaceFrame(string id)
        {
            var f = _session.Config.plane.faces.Find(x => x.id == id);
            return _session.Faces.At(f.x0_cm + f.w_cm / 2);
        }

        private (float arm, float back) UArms()
        {
            float w = (float)new WallUnits(_session.Config.plane).WidthCm / 100f, arm = w * (float)WorldStatesDemo.UArmShare;
            return (arm, w - 2 * arm);
        }

        private WorldPiece LayFree(string id)
        {
            var place = Place;
            var item = new WorldItem { Id = "faces-free-" + id, Picture = WallPanelDemo.Guide(_session, place).Photo, Entry = "faces walk" };
            var piece = Layer.Place(place).Lay(item, PlacingAids.Visit(WorldClassResolver.SnapOverlapOf(Layer.World, Layer.App), PlacingHold.Stay), WorldStatesDemo.DockRect());
            _shaped.Add(piece);
            return piece;
        }

        private static Vector2 Pt(Camera cam, Vector3 world) => ScreenFrame.Of(cam).ToPt(cam.WorldToScreenPoint(world));

        [UnityTest]
        public IEnumerator UWall_ANewFreePiece_TakesTheFaceItsViewMeets_NotTheNearest()
        {
            _shaped.Clear();
            WorldStatesDemo.Shape(_session, WorldStatesDemo.WallShape.U);
            for (int i = 0; i < 5; i++) yield return null;
            var root = _session.MarkerSpawnRoot;
            var (arm, back) = UArms();
            Camera.main.transform.SetPositionAndRotation(root.TransformPoint(new Vector3(arm / 2, -0.6f, -back + 1f)), root.rotation * Quaternion.LookRotation(Vector3.right, Vector3.up));
            for (int i = 0; i < 3; i++) yield return null;
            var piece = LayFree("view");
            yield return Until(() => piece != null && !piece.Flying && !piece.Settling);
            var backFace = FaceFrame("u_back");
            Assert.Greater(arm / 2, 2.5f, "precondition: the back wall over 2.5 m ahead, the right arm 1 m beside");
            Assert.AreSame(backFace, piece.Wall, "the face the view meets (the back), not the right arm 1 m away");
            Assert.AreEqual(piece.WallCm, Along(backFace, piece.Body.Renderer.transform.position), 0.5f, "it stands its WallCm off the back face");
            Assert.AreNotEqual(Vector3.zero, piece.Body.Renderer.transform.localPosition, "never left at the origin");
        }

        [UnityTest]
        public IEnumerator UWall_AFreePieceDraggedPastTheCorner_LandsOnTheBackFace()
        {
            _shaped.Clear();
            WorldStatesDemo.Shape(_session, WorldStatesDemo.WallShape.U);
            for (int i = 0; i < 5; i++) yield return null;
            var root = _session.MarkerSpawnRoot;
            var (arm, back) = UArms();
            var cam = Camera.main;
            cam.transform.SetPositionAndRotation(root.TransformPoint(new Vector3(arm - 2.2f, -0.6f, -2.2f)), root.rotation * Quaternion.LookRotation(new Vector3(0.6f, 0f, 1f), Vector3.up));
            for (int i = 0; i < 3; i++) yield return null;
            var piece = LayFree("drag");
            yield return Until(() => piece != null && !piece.Flying && !piece.Settling);
            var left = FaceFrame("u_left");
            Assert.AreSame(left, piece.Wall, "precondition: laid on the left arm (its view meets it)");
            var from = Pt(cam, piece.Body.Renderer.transform.position);
            var to = Pt(cam, root.TransformPoint(new Vector3(arm, -0.6f, -0.4f)));
            piece.Press(cam, from);
            for (int i = 1; i <= 12; i++)
            {
                piece.DragTo(cam, Vector2.Lerp(from, to, i / 12f));
                yield return null;
            }
            piece.Release();
            yield return Wait(0.6f);
            var backFace = FaceFrame("u_back");
            Assert.AreSame(backFace, piece.Wall, "let go over the back face: it is the piece's face now");
            Assert.AreEqual(piece.WallCm, Along(backFace, piece.Body.Renderer.transform.position), 0.5f, "on the back face at its WallCm, not on the left arm's plane past the corner");
        }

        [UnityTest]
        public IEnumerator UWall_ClustersOnTheBack_StandOnTheBack_SortByThatDistance()
        {
            WorldStatesDemo.Shape(_session, WorldStatesDemo.WallShape.U);
            var was = JsonUtility.ToJson(_session.LodSettings);
            var lod = JsonUtility.FromJson<LodSettings>(was);
            lod.density_response_mode = "cluster";
            lod.density_radius_px = 220f;
            lod.cluster_min_count = 2;
            _session.ApplyLodSettings(lod);
            try
            {
                var root = _session.MarkerSpawnRoot;
                var (arm, back) = UArms();
                Camera.main.transform.SetPositionAndRotation(root.TransformPoint(new Vector3(-2f, -0.6f, -back / 2)), root.rotation * Quaternion.LookRotation(Vector3.right, Vector3.up));
                yield return Wait(1.5f);
                var backFace = FaceFrame("u_back");
                var clusters = Object.FindObjectsByType<MarkerClusterView>(FindObjectsSortMode.None).Where(v => v != null && v.isActiveAndEnabled).ToList();
                Assert.Greater(clusters.Count, 0, "precondition: the back's markers cluster seen from across the U");
                foreach (var v in clusters)
                {
                    var face = _session.Faces.Near(v.transform.position);
                    float cm = Along(face, v.transform.position);
                    Assert.AreEqual(WorldDepth.MarkerCm, cm, 0.1f, v.name + ": a cluster stands 5 cm in front of one face, never inside the U across a corner");
                    if (v.TryGetComponent(out Canvas c)) Assert.AreEqual(WorldStackRule.Order(WorldLayerId.Markers, cm, WorldStackRule.MarkRank), c.sortingOrder, v.name + ": sorted by its distance from its own face (LOD)");
                }
                Assert.IsTrue(clusters.Any(v => _session.Faces.Near(v.transform.position) == backFace), "a cluster on the back face");
            }
            finally
            {
                _session.ApplyLodSettings(JsonUtility.FromJson<LodSettings>(was));
            }
        }

        [UnityTest]
        public IEnumerator Round12_EveryMarkerStandsInFrontOfItsOwnStretch()
        {
            WorldStatesDemo.Shape(_session, WorldStatesDemo.WallShape.Round12);
            for (int i = 0; i < 5; i++) yield return null;
            var faces = new HashSet<Transform>();
            foreach (var m in _session.SpawnedMarkers.Where(m => m != null && m.isActiveAndEnabled))
            {
                Assert.AreEqual(WorldDepth.MarkerCm, Along(m.Face, m.UndisplacedWorldPosition), 0.05f, "marker " + m.PoiId + ": 5 cm along its stretch's normal");
                faces.Add(m.Face);
            }
            Assert.Greater(faces.Count, 3, "precondition: places on several stretches");
        }

        [UnityTest, Explicit("print walk")]
        public IEnumerator Prints_UWall_FromAboveAnd45_AndTheRoundWall()
        {
            yield return TheU();
            var root = _session.MarkerSpawnRoot;
            float w = (float)new WallUnits(_session.Config.plane).WidthCm / 100f, arm = w * (float)WorldStatesDemo.UArmShare, back = w - 2 * arm;
            var mid = new Vector3(arm / 2, -0.6f, -back / 2);
            WorldStatesDemo.Unreserve();
            var dots = Dots();
            yield return ShotFrom("faces_u_above", root.TransformPoint(mid + Vector3.up * 20f), root.rotation * Quaternion.LookRotation(Vector3.down, Vector3.forward), back * 0.62f);
            foreach (var p in _shaped)
            {
                var at = root.InverseTransformPoint(p.Body.Renderer.transform.position);
                yield return ShotFrom("faces_u_above_" + p.Group.PoiId, root.TransformPoint(at + Vector3.up * 5f), root.rotation * Quaternion.LookRotation(Vector3.down, Vector3.forward), 0.45f);
            }
            yield return ShotFrom("faces_u_45", root.TransformPoint(new Vector3(-arm * 0.9f, 6f, -back / 2)), root.rotation * Quaternion.LookRotation(new Vector3(1f, -0.9f, 0f), Vector3.up), 0f, 70f);
            var right = OnFace("u_right", 1);
            var face = right.Face;
            yield return ShotFrom("faces_u_45_panel", right.transform.position - face.forward * 1.2f + face.right * 1.0f + face.up * 1.0f,
                Quaternion.LookRotation(right.transform.position - (right.transform.position - face.forward * 1.2f + face.right * 1.0f + face.up * 1.0f), face.up), 0f, 60f);
            foreach (var d in dots) Object.Destroy(d);
            yield return Reset();
            WorldStatesDemo.Shape(_session, WorldStatesDemo.WallShape.Round12);
            for (int i = 0; i < 5; i++) yield return null;
            dots = Dots();
            float radius = w / (2f * Mathf.PI);
            yield return ShotFrom("faces_round12_above", root.TransformPoint(new Vector3(w / 24f, 19f, -radius)), root.rotation * Quaternion.LookRotation(Vector3.down, Vector3.forward), radius * 1.3f);
            foreach (var d in dots) Object.Destroy(d);
            yield return Reset();
            Assert.AreEqual(WorldStatesDemo.WallShape.Own, WorldStatesDemo.Shaped, "the walk puts the wall's own faces back");
            yield return Layers(DemoView.Front);
            yield return Shot("faces_flat_front_premium_light");
            yield return Reset();
        }

        private List<GameObject> Dots()
        {
            var o = new List<GameObject>();
            void Dot(Vector3 at, Color c, float size, Transform face)
            {
                var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                Object.Destroy(go.GetComponent<Collider>());
                go.name = "faces print dot";
                go.transform.position = at;
                go.transform.localScale = Vector3.one * size;
                go.GetComponent<MeshRenderer>().sharedMaterial = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { color = c };
                o.Add(go);
                var stick = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Object.Destroy(stick.GetComponent<Collider>());
                stick.name = "faces print normal";
                stick.transform.SetPositionAndRotation(WorldDepth.OnWall(at, face.position, face.forward) - face.forward * 0.15f, face.rotation);
                stick.transform.localScale = new Vector3(size * 0.25f, size * 0.25f, 0.3f);
                stick.GetComponent<MeshRenderer>().sharedMaterial = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { color = Color.gray };
                o.Add(stick);
            }
            foreach (var f in _session.Config.plane.faces)
            {
                var frame = _session.Faces.At(f.x0_cm + f.w_cm / 2);
                var line = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Object.Destroy(line.GetComponent<Collider>());
                line.name = "faces print wall";
                line.transform.SetPositionAndRotation(frame.TransformPoint(new Vector3((f.x0_cm + f.w_cm / 2) / 100f, 0f, 0.01f)), frame.rotation);
                line.transform.localScale = new Vector3(f.w_cm / 100f - 0.04f, 0.03f, 0.02f);
                line.GetComponent<MeshRenderer>().sharedMaterial = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { color = Color.white };
                o.Add(line);
            }
            foreach (var m in _session.SpawnedMarkers.Where(m => m != null && m.isActiveAndEnabled)) Dot(m.UndisplacedWorldPosition, new Color(0.2f, 0.45f, 1f), 0.08f, m.Face);
            foreach (var p in _shaped) if (p != null) Dot(p.Body.Renderer.transform.position, new Color(1f, 0.55f, 0.1f), 0.1f, p.Wall);
            var panel = OpenPanel;
            if (panel != null) Dot(panel.transform.position, new Color(0.2f, 0.8f, 0.3f), 0.1f, _session.SpawnedMarkers.First(x => x != null && x.PoiId == panel.AnchorId).Face);
            return o;
        }

        private static IEnumerator ShotFrom(string name, Vector3 at, Quaternion look, float orthoSize, float fov = 60f)
        {
            yield return Wait(0.5f);
            var go = new GameObject("faces print camera");
            var cam = go.AddComponent<Camera>();
            cam.CopyFrom(Camera.main);
            cam.tag = "Untagged";
            cam.enabled = false;
            cam.transform.SetPositionAndRotation(at, look);
            cam.orthographic = orthoSize > 0f;
            if (cam.orthographic) cam.orthographicSize = orthoSize;
            else cam.fieldOfView = fov;
            cam.nearClipPlane = 0.01f;
            cam.farClipPlane = 200f;
            var rt = new RenderTexture(1600, 1200, 24, RenderTextureFormat.ARGB32);
            var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
            try
            {
                yield return new WaitForEndOfFrame();
                cam.targetTexture = rt;
                cam.Render();
                var before = RenderTexture.active;
                RenderTexture.active = rt;
                tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
                tex.Apply();
                RenderTexture.active = before;
                File.WriteAllBytes(TestEvidence.PathFor("Wall", name + ".png"), tex.EncodeToPNG());
            }
            finally
            {
                cam.targetTexture = null;
                Object.Destroy(rt);
                Object.Destroy(tex);
                Object.Destroy(go);
            }
        }

        [UnityTest, Explicit("print walk")]
        public IEnumerator Prints_Layers_HeadOnAnd45_FourLooks_AndTheFlatWall()
        {
            var placesBefore = Layer.Places.Count(g => g.Pieces.Any(p => p != null));
            foreach (var (theme, mode) in Looks)
            {
                ThemeController.SetTheme(theme);
                ThemeController.SetMode(mode);
                foreach (var view in WorldStatesDemo.LayerViews)
                {
                    yield return Layers(view, arrows: true);
                    yield return Shot("depth_" + (view == DemoView.Front ? "front" : "45") + "_" + theme + "_" + mode);
                    yield return Reset();
                }
            }
            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
            yield return WorldSceneStage.Flat(_session, Place, new Vector2(0.5f, 0.45f), _hidden);
            Assert.IsTrue(Camera.main.orthographic, "precondition: the flat wall");
            string place = Place;
            var flat = Object.FindFirstObjectByType<FlatWallView>();
            flat.ZoomTo(FlatWallRule.MaxZoom);
            yield return null;
            var marker = _session.SpawnedMarkers.First(m => m != null && m.PoiId == place);
            flat.Pan(new Vector2(Screen.width * 0.5f, Screen.height * 0.55f) - (Vector2)Camera.main.WorldToScreenPoint(marker.transform.position));
            for (int i = 0; i < 3; i++) yield return null;
            yield return Layers(DemoView.Front, arrows: true);
            yield return Shot("depth_flat_premium_light");
            yield return Reset();
            yield return OpaqueOverThePanel();
            yield return Shot("depth_opaque_panel_premium_light");
            yield return Reset();
            foreach (var g in _hidden) if (g != null) g.SetActive(true);
            _hidden.Clear();
            for (int i = 0; i < 3; i++) yield return null;
            Assert.AreEqual(0, placesBefore, "precondition: the walk started with no piece");
            Assert.IsFalse(Camera.main.orthographic, "the walk leaves no flat camera");
            Assert.IsFalse(Layer.Places.Any(g => g.Pieces.Any(p => p != null)), "the walk leaves no piece");
            Assert.AreEqual(0, Layer.Tucked.Count, "the walk leaves no tab");
            Assert.IsFalse(Layer.Inert, "the walk leaves the wall live");
            Assert.IsNull(WorldStatesDemo.PushedBack, "the walk leaves no demo state");
            Assert.AreEqual(0, WorldStatesDemo.AtOncePieces.Count, "nor its pieces");
            Assert.Less(Vector3.Distance(Camera.main.transform.position, _camera.position), 1e-3f, "the camera back where it stood");
            Assert.AreEqual("premium", ThemeController.Theme, "the look as found");
        }
    }
}
