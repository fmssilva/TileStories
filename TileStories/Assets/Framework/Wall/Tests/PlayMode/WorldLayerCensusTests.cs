// The census: each world drawer's own tag, order and distance.
// Every renderer and world-space canvas under the wall (marker root, session, world layer) carries its own WorldLayerTag, sorts at its seat's order (WorldLayerTag.Order) and stands at its seat's distance (±1 cm); inherit: only the UI graphics inside a seated canvas (the marker's halo, ripple, glyph, cluster slices); no distance for lines (leader and panel line span), the move arrows (drawn with their piece), the 3D helpers (they stand where they point), a shadow (toward the wall) and the flat wall's photo; a marker is measured where it really is (UndisplacedWorldPosition: a tab or displacement moves it on screen). A planted drawer of each kind is red.
// Screen side: the world's own document at ScreenStack.World under every other; the hosts moved to it (placing aids, the piece bar and controls, the chosen place's frame, a panel's chevron) sit only there. The room scene (LivingRoom) checks > 0 drawers and its documents at their ScreenStack rows.
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Services;
using TileStories.Wall;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace TileStories.Tests
{
    [Category("Wall")]
    public class WorldLayerCensusTests : PanoramaWorldFixture
    {
        private const string RoomPath = FrameworkPaths.Apps + "/LivingRoom/LivingRoomScene.unity";
        private const float DepthTolCm = 1f;
        private static readonly WorldLayerId[] NoDistance = { WorldLayerId.Lines, WorldLayerId.PieceControls, WorldLayerId.Helpers3D, WorldLayerId.WallPhoto };
        public static readonly string[] WorldHosts = { PlacingAidsView.HostName, PlacingAidsView.CommandsName, PieceControlsView.HostName, ChosenPlaceGuide.HostName };

        public static List<string> Strays(WallSession session, out int drawers, params Transform[] exempt)
        {
            var wall = session.MarkerSpawnRoot;
            var roots = new[] { wall, session.transform, WorldLayer.Of(session)?.transform }.Where(t => t != null).ToList();
            var skip = exempt.Where(t => t != null).ToList();
            bool Exempt(Component c) => !roots.Any(t => c.transform.IsChildOf(t)) || skip.Any(t => c.transform.IsChildOf(t)) || c.GetComponentInParent<Camera>() is Camera cam && cam.targetTexture != null;
            var o = new List<string>();
            int n = 0;
            void Check(Component c, int order, Vector3 at, bool spans)
            {
                if (Exempt(c)) return;
                n++;
                string what = c.GetType().Name + " " + Path(c.transform);
                if (!c.TryGetComponent(out WorldLayerTag tag))
                {
                    var parent = c.transform.parent != null ? c.transform.parent.GetComponentInParent<WorldLayerTag>(true) : null;
                    o.Add(what + ": no layer of its own" + (parent != null ? " (under " + parent.Layer + "; only a canvas's UI graphics inherit)" : ""));
                    return;
                }
                var seat = c is Canvas ? tag.OfCanvas : tag.OfRenderer;
                if (!seat.Set) { o.Add(what + ": tagged " + tag.Layer + ", never seated"); return; }
                if (WorldStackRule.Numbered(tag.Layer) && order != tag.Order(seat)) o.Add(what + ": order " + order + ", its seat in " + tag.Layer + " is " + tag.Order(seat));
                if (spans || seat.Under || NoDistance.Contains(tag.Layer) || WorldStackRule.Row(tag.Layer).By == LayerBy.Screen) return;
                float cm = WorldDepth.Cm(at, wall.position, wall.forward);
                if (Mathf.Abs(cm - seat.Cm) > DepthTolCm) o.Add(what + ": " + cm.ToString("0.0") + " cm off the wall, seated in " + tag.Layer + " for " + seat.Cm.ToString("0.0"));
            }
            foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
                if (r.enabled && r.gameObject.activeInHierarchy) Check(r, r.sortingOrder, r.bounds.center, r is LineRenderer || r is TrailRenderer);
            foreach (var c in Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None))
                if (c.isActiveAndEnabled && c.renderMode == RenderMode.WorldSpace && (c.isRootCanvas || c.overrideSorting)) Check(c, c.sortingOrder, c.TryGetComponent(out MarkerView m) ? m.UndisplacedWorldPosition : c.transform.position, false);
            drawers = n;
            return o;
        }

        private static string Path(Transform t) => t.parent == null ? t.name : Path(t.parent) + "/" + t.name;

        public static List<string> ScreenStrays(WorldLayer layer, params string[] present)
        {
            var o = new List<string>();
            var world = layer.WorldRoot();
            Assert.IsNotNull(world, "precondition: the world's screen document");
            var worldDoc = Object.FindObjectsByType<UIDocument>(FindObjectsSortMode.None).Single(d => d.name == WorldLayer.WorldDocumentName);
            if (worldDoc.sortingOrder != ScreenStack.World) o.Add("the world's screen document at " + worldDoc.sortingOrder + ", not ScreenStack.World");
            foreach (var d in Object.FindObjectsByType<UIDocument>(FindObjectsSortMode.None))
            {
                if (d == worldDoc || d.panelSettings == null || d.panelSettings.renderMode != PanelRenderMode.ScreenSpaceOverlay || d.panelSettings.targetTexture != null) continue;
                if (d.sortingOrder <= worldDoc.sortingOrder) o.Add(d.name + " at " + d.sortingOrder + ": not over the world's screen layer");
                foreach (var host in WorldHosts)
                    if (d.rootVisualElement?.Q(host) != null) o.Add(d.name + ": " + host + " drawn over the screen UI, not on the world's screen layer");
            }
            foreach (var host in present)
                if (world.Q(host) == null) o.Add(host + ": not on the world's screen layer");
            foreach (var v in Object.FindObjectsByType<WallPanelView>(FindObjectsSortMode.None))
                if (v != null && v.Indicator != null && !world.Contains(v.Indicator)) o.Add(v.name + ": its chevron off the world's screen layer");
            return o;
        }

        private GameObject Plant(string name, WorldLayerId? id, float cm, float atCm)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(go.GetComponent<Collider>());
            go.name = name;
            var wall = _session.MarkerSpawnRoot;
            go.transform.SetParent(wall, false);
            go.transform.position = WorldLayers.Place(wall, wall.position, atCm);
            if (id.HasValue) WorldLayers.Seat(go.GetComponent<Renderer>(), id.Value, cm);
            return go;
        }

        [UnityTest]
        public IEnumerator Panorama_EveryWorldDrawer_SitsInItsRow_HeadOnAndFlat()
        {
            yield return Layers(DemoView.Front, arrows: true);
            yield return OpaqueOverThePanel();
            for (int i = 0; i < 4; i++) yield return null;
            Assert.AreEqual(WorldStatesDemo.Reserved.Length, WorldStatesDemo.Placeholders.Count, "precondition: the reserved rows' placeholders");
            Assert.IsTrue(Object.FindObjectsByType<WorldLineView>(FindObjectsSortMode.None).Any(l => l.isActiveAndEnabled), "precondition: the panel's line");
            Assert.IsTrue(WorldStatesDemo.AtOncePieces.First(p => p.IsSnapped).GizmoOpen, "precondition: the move arrows");
            var strays = Strays(_session, out int drawers, _backdrop.Root);
            Assert.Greater(drawers, 10, "precondition: the demo's drawers checked");
            Assert.IsEmpty(strays, string.Join("\n", strays));
            var screen = ScreenStrays(Layer, PlacingAidsView.HostName, PieceControlsView.HostName);
            Assert.IsEmpty(screen, string.Join("\n", screen));
            var seen = Object.FindObjectsByType<WorldLayerTag>(FindObjectsSortMode.None).Select(t => t.Layer).Distinct().ToList();
            foreach (var want in new[] { WorldLayerId.Markers, WorldLayerId.LaidPiece, WorldLayerId.FloatingPieces, WorldLayerId.WallPanel, WorldLayerId.Lines, WorldLayerId.PieceControls,
                         WorldLayerId.Surface, WorldLayerId.Helpers3D, WorldLayerId.Opaque3D })
                CollectionAssert.Contains(seen, want, want + ": seated in the census");

            var planted = new[]
            {
                Plant("planted untagged", null, 0f, 2f),
                Plant("planted wrong order", WorldLayerId.WallPanel, 12f, 12f),
                Plant("planted wrong distance", WorldLayerId.WallPanel, 12f, 3f),
            };
            planted[1].GetComponent<Renderer>().sortingOrder = 5;
            var host = new VisualElement { name = PieceControlsView.HostName };
            var screenDoc = Object.FindObjectsByType<UIDocument>(FindObjectsSortMode.None).First(d => d.name != WorldLayer.WorldDocumentName && d.rootVisualElement != null
                && d.panelSettings != null && d.panelSettings.renderMode == PanelRenderMode.ScreenSpaceOverlay);
            screenDoc.rootVisualElement.Add(host);
            try
            {
                strays = Strays(_session, out _, _backdrop.Root);
                Assert.IsTrue(strays.Any(x => x.Contains("planted untagged") && x.Contains("no layer of its own")), "an untagged drawer: red\n" + string.Join("\n", strays));
                Assert.IsTrue(strays.Any(x => x.Contains("planted wrong order") && x.Contains("order 5")), "a drawer off its seat's order: red");
                Assert.IsTrue(strays.Any(x => x.Contains("planted wrong distance") && x.Contains("cm off the wall")), "a drawer off its seat's distance: red");
                Assert.IsTrue(ScreenStrays(Layer).Any(x => x.StartsWith(screenDoc.name) && x.Contains(PieceControlsView.HostName)), "a world host in a screen document: red");
            }
            finally
            {
                host.RemoveFromHierarchy();
                foreach (var g in planted) Object.Destroy(g);
            }
            yield return Reset();

            yield return WorldSceneStage.Flat(_session, Place, new Vector2(0.5f, 0.45f), _hidden);
            Assert.IsTrue(Camera.main.orthographic, "precondition: the flat wall");
            yield return Layers(DemoView.Front, arrows: true);
            strays = Strays(_session, out drawers, _backdrop.Root);
            Assert.Greater(drawers, 5, "precondition: the flat wall's drawers checked");
            Assert.IsEmpty(strays, "flat wall:\n" + string.Join("\n", strays));
            CollectionAssert.Contains(Object.FindObjectsByType<WorldLayerTag>(FindObjectsSortMode.None).Select(t => t.Layer).ToList(), WorldLayerId.WallPhoto, "the flat wall's photo seated");
            yield return Reset();
            foreach (var g in _hidden) if (g != null) g.SetActive(true);
            _hidden.Clear();
        }

        [Category("Wall")]
        public class Room
        {
            [UnityTest]
            public IEnumerator Room_EveryWorldDrawer_SitsInItsRow_TheScreenDocumentsAtTheirScreenStackRows()
            {
                LogAssert.ignoreFailingMessages = true;
    #if UNITY_EDITOR
                yield return EditorSceneManager.LoadSceneAsyncInPlayMode(RoomPath, new LoadSceneParameters(LoadSceneMode.Single));
    #endif
                WallSession room = null;
                for (int i = 0; i < 600 && (room == null || room.Config == null || room.SpawnedMarkers.Count == 0); i++)
                {
                    if (room == null) room = Object.FindFirstObjectByType<WallSession>();
                    yield return null;
                }
                Assert.IsNotNull(room?.Config, "the LivingRoom wall loaded");
                for (int i = 0; i < 60; i++) yield return null;
                try
                {
                    var strays = Strays(room, out int drawers);
                    Assert.Greater(drawers, 0, "precondition: the room's world drawers checked");
                    Assert.IsEmpty(strays, string.Join("\n", strays));
                    var screen = ScreenStrays(WorldLayer.Of(room));
                    Assert.IsEmpty(screen, string.Join("\n", screen));
                    string docs = string.Join(", ", Object.FindObjectsByType<UIDocument>(FindObjectsSortMode.None).Select(d => d.name + " " + d.sortingOrder));
                    foreach (var seat in Object.FindObjectsByType<ScreenSeat>(FindObjectsSortMode.None))
                        Assert.AreEqual(ScreenStack.Of(seat.Layer), seat.GetComponent<UIDocument>().sortingOrder, seat.name + ": its ScreenStack row");
                    Assert.GreaterOrEqual(Object.FindObjectsByType<ScreenSeat>(FindObjectsSortMode.None).Length, 4, "the scene's documents seated: " + docs);
                    var pages = Object.FindObjectsByType<UIDocument>(FindObjectsSortMode.None).Where(d => d.GetComponent("AppScreensHost") != null).ToList();
                    foreach (var p in pages) Assert.AreEqual(ScreenStack.Pages, p.sortingOrder, "the pages' document");
                }
                finally
                {
                    SelectionEventBus.ResetState();
                }
                var scene = SceneManager.GetSceneByPath(RoomPath);
                SceneManager.SetActiveScene(SceneManager.CreateScene("AfterWorldLayerCensusRoom"));
                if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
            }
        }
    }
}
