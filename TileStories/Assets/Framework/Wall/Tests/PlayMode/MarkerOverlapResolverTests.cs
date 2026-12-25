// The marker billboard, the world draw order, the tab under a piece.
// MarkerBillboard faces the camera with world-gravity up, written only in LateUpdate; the grouping and displacement math lives in DisplacementComputeTests and DisplacementLabelTests.
// U-WC2-MARK: a displaced marker's true point rides with its wall; WorldStackRule's order (marks by depth < the skin < floating by depth < held < panel < controls), the ranks by Order with the held one last, and Tuck (the place's medallion at its piece's nearest edge, half showing, never the bar's edge), on real renderers too.
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Wall")]
    public class MarkerOverlapResolverTests
    {
        private static MarkerView CreateTestMarker(string id, Vector3 position, Transform parent = null)
        {
            var go = new GameObject(id);
            if (parent != null) go.transform.SetParent(parent);
            go.transform.position = position;
            var anchor = go.AddComponent<POIAnchor>();
            var poiData = new POIData { id = id, name = PlaceText.Words(id), category = "test" };
            anchor.Initialise(poiData);
            var markerView = go.AddComponent<MarkerView>();
            markerView.Initialise(anchor, MarkerVisualSettings.Default());
            return markerView;
        }

        [UnityTest]
        public IEnumerator MarkerBillboard_CameraMoved_MarkerRotationMatchesCamera()
        {
            var camGO = new GameObject("TestCamera");
            camGO.tag = "MainCamera";
            var cam = camGO.AddComponent<Camera>();
            cam.transform.position = new Vector3(0, 1.5f, -2f);
            cam.transform.rotation = Quaternion.Euler(10f, 0f, 0f);
            var markerGO = new GameObject("TestMarker");
            markerGO.transform.position = new Vector3(0, 1.5f, 0);
            markerGO.transform.rotation = Quaternion.Euler(45f, 90f, 30f);
            markerGO.AddComponent<MarkerBillboard>();
            cam.transform.rotation = Quaternion.Euler(15f, 20f, 5f);
            yield return null;
            var expectedRotation = Quaternion.LookRotation(cam.transform.forward, Vector3.up);
            float angleDiff = Quaternion.Angle(markerGO.transform.rotation, expectedRotation);
            Assert.Less(angleDiff, 0.1f, $"Marker rotation should face the camera with world-gravity up as its default basis. Angle difference: {angleDiff:F3} degrees.");
            Object.Destroy(markerGO);
            Object.Destroy(camGO);
        }

        [Test]
        public void MarkerBillboard_HasNoUpdateMethod_OnlyLateUpdate()
        {
            var updateMethod = typeof(MarkerBillboard).GetMethod("Update", BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNull(updateMethod, "MarkerBillboard must not define Update() - rotation is written only in LateUpdate.");
        }

        [Test]
        public void TheStack_WallMarks_UnderTheSkin_UnderFloating_UnderThePanel_UnderTheControls_AtEveryRank()
        {
            Assert.Less(WorldStackRule.Wall, WorldStackRule.LineHalo, "the flat wall's photo under everything");
            Assert.Less(WorldStackRule.LineHalo, WorldStackRule.LineCore, "the line's halo under its core");
            Assert.Less(WorldStackRule.LineCore, WorldStackRule.Marks, "the lines under the marks (WP-59)");
            for (int r = 0; r < WorldStackRule.Ranks + 2; r++)
            {
                Assert.Greater(WorldStackRule.Shadow(true, r), WorldStackRule.Mark(WorldDepth.MarkerCm), "a laid piece's shadow over the marks at 5 cm, rank " + r);
                Assert.Less(WorldStackRule.Body(true, r), WorldStackRule.Shadow(false, 0), "every laid piece under every floating one, rank " + r);
                Assert.Less(WorldStackRule.Body(false, r), WorldStackRule.Panel, "every floating piece under the panel, rank " + r);
                Assert.Less(WorldStackRule.Piece(new StackPiece(0, false, true), r), WorldStackRule.Panel, "the held piece too, rank " + r);
                Assert.AreEqual(WorldStackRule.Body(true, r) - 1, WorldStackRule.Shadow(true, r), "a shadow just under its own body");
                if (r > 0 && r < WorldStackRule.Ranks)
                    Assert.Greater(WorldStackRule.Shadow(false, r), WorldStackRule.Body(false, r - 1), "a higher rank over the lower one's body, rank " + r);
            }
            Assert.Less(WorldStackRule.Panel, WorldStackRule.Controls, "the move arrows over the panel and the pieces");
        }

        [Test]
        public void TheRanks_ByOrder_TheHeldOneLast_EachBandApart()
        {
            var pieces = new List<StackPiece> { new(5, false, false), new(2, false, false), new(3, true, false), new(9, false, false), new(1, false, true) };
            Assert.AreEqual(0, WorldStackRule.Rank(pieces, 1), "the oldest floating first");
            Assert.AreEqual(1, WorldStackRule.Rank(pieces, 0));
            Assert.AreEqual(2, WorldStackRule.Rank(pieces, 3), "the newest floating over the older ones");
            Assert.AreEqual(3, WorldStackRule.Rank(pieces, 4), "the held one over every other floating piece, however old");
            Assert.AreEqual(0, WorldStackRule.Rank(pieces, 2), "a laid piece ranks only among the laid");
            var bodies = WorldStackRule.Bodies(pieces);
            Assert.Less(bodies[2], bodies[1], "the laid one (the skin) under the oldest floating");
            Assert.Greater(bodies[4], bodies[3], "the held one drawn last");
        }

        [Test]
        public void Tuck_APointInsideItsPiece_GoesToTheNearestEdge_HalfShowing_NeverTheBarEdge()
        {
            var screen = new Rect(0, 0, 390, 844);
            var box = new Rect(100, 300, 200, 120);
            const float r = 20f;
            Assert.AreEqual(new Vector2(-30f, 0f), WorldStackRule.Tuck(box, new Vector2(130, 360), r, screen, TabEdge.Bottom), "nearest the left edge: its centre on the edge, half showing");
            Assert.AreEqual(new Vector2(25f, 0f), WorldStackRule.Tuck(box, new Vector2(275, 360), r, screen, TabEdge.Bottom), "nearest the right edge");
            Assert.AreEqual(new Vector2(0f, 15f), WorldStackRule.Tuck(box, new Vector2(200, 405), r, screen, TabEdge.Bottom), "nearest the top edge");
            Assert.AreEqual(TabEdge.Left, WorldStackRule.Edge(box, new Vector2(130, 305), screen, TabEdge.Bottom), "nearest the bar's edge: the next one instead");
            Assert.AreEqual(TabEdge.Bottom, WorldStackRule.Edge(box, new Vector2(200, 305), screen, TabEdge.None), "with no bar the bottom edge serves");
            Assert.AreEqual(TabEdge.Right, WorldStackRule.Edge(new Rect(-50, 300, 200, 120), new Vector2(140, 360), screen, TabEdge.Bottom), "an edge off the screen is never the tab's");
            Assert.AreEqual(WorldStackRule.Peek, 0.5f, 1e-6f, "half the medallion peeks");
            Assert.AreEqual(TabEdge.Top, WorldStackRule.BarEdge(new Rect(100, 300, 200, 120), new Rect(110, 250, 180, 44)), "a bar above the piece (y down, pt): its top edge");
            Assert.AreEqual(TabEdge.Bottom, WorldStackRule.BarEdge(new Rect(100, 300, 200, 120), new Rect(110, 428, 180, 44)), "a bar below: its bottom edge");
            Assert.AreEqual(TabEdge.Bottom, WorldStackRule.BarEdge(new Rect(100, 300, 200, 120), new Rect(110, 370, 180, 44)), "a bar inside at the foot: its bottom edge");
            Assert.AreEqual(TabEdge.None, WorldStackRule.BarEdge(new Rect(100, 300, 200, 120), null), "no bar shown (flying, carried, no buttons): every edge serves");
            Assert.AreEqual(TabEdge.Right, WorldStackRule.Edge(box, new Vector2(275, 415), screen, TabEdge.Top), "nearest the top edge with the bar above: the next one instead");
            Assert.AreEqual(new Vector2(0f, 15f), WorldStackRule.Tuck(box, new Vector2(200, 405), r, screen, TabEdge.Bottom), "the bar below: the top edge serves");
            Assert.AreNotEqual(TabEdge.Top, WorldStackRule.Edge(box, new Vector2(200, 405), screen, TabEdge.Top), "the bar above: never the top edge");
        }

        [Test]
        public void ScreenPixelsToWorld_OnTheFlatWallsCamera_IsTheSameAtAnyDistance_NeverZero()
        {
            var go = new GameObject("ortho");
            try
            {
                var cam = go.AddComponent<Camera>();
                cam.orthographic = true;
                cam.orthographicSize = 2f;
                var px = new Vector2(30f, -12f);
                var want = px * (4f / cam.pixelHeight);
                foreach (float d in new[] { 3f, 0f, -1f })
                {
                    var got = MarkerLayout.ScreenPixelsToWorld(px, d, cam);
                    Assert.Less(Vector2.Distance(want, got), 1e-6f, "distance " + d + ": an orthographic camera's metres per pixel ignore the distance");
                }
                cam.orthographic = false;
                Assert.AreEqual(Vector2.zero, MarkerLayout.ScreenPixelsToWorld(px, 0f, cam), "a perspective camera at no distance: nothing");
            }
            finally
            {
                Object.Destroy(go);
            }
        }

        [Test]
        public void Covered_InsideEnters_ARadiusOutsideHolds_FartherLeaves()
        {
            var quad = new[] { new Vector2(100, 420), new Vector2(300, 420), new Vector2(300, 300), new Vector2(100, 300) };
            Assert.IsTrue(WorldStackRule.Covered(quad, new Vector2(200, 360), 20f, false), "inside: tucked");
            Assert.IsTrue(WorldStackRule.Covered(quad, new Vector2(110, 360), 20f, false), "inside, near the edge: tucked (a medallion larger than the piece still goes)");
            Assert.IsFalse(WorldStackRule.Covered(quad, new Vector2(90, 360), 20f, false), "just outside: not tucked");
            Assert.IsTrue(WorldStackRule.Covered(quad, new Vector2(90, 360), 20f, true), "just outside, still within a radius: it holds");
            Assert.IsFalse(WorldStackRule.Covered(quad, new Vector2(60, 360), 20f, true), "a radius outside: free");
            Assert.IsFalse(WorldStackRule.Covered(quad, new Vector2(500, 360), 20f, false), "outside: never");
            var twisted = new[] { new Vector2(200, 460), new Vector2(300, 360), new Vector2(200, 260), new Vector2(100, 360) };
            Assert.IsTrue(WorldStackRule.Covered(twisted, new Vector2(200, 360), 20f, false), "a twisted piece: by its own outline");
            Assert.IsFalse(WorldStackRule.Covered(twisted, new Vector2(115, 445), 20f, false), "a twisted piece's corner box is not the piece");
        }

        [Test]
        public void ATuckedMarker_MovesWithItsWall_AndComesBackToItsTruePoint()
        {
            var camGO = new GameObject("TestCamera");
            var cam = camGO.AddComponent<Camera>();
            cam.transform.position = new Vector3(0f, 0f, -2f);
            var wall = new GameObject("wall");
            try
            {
                var m = CreateTestMarker("tucked", new Vector3(0.2f, 0.1f, 0f), wall.transform);
                m.ApplyMarkerOffset(cam, new Vector2(40f, 0f));
                Assert.Greater(Vector3.Distance(m.transform.position, m.UndisplacedWorldPosition), 1e-3f, "precondition: moved off its point");
                wall.transform.position += new Vector3(1f, 0.5f, 0f);
                Assert.Less(Vector3.Distance(m.UndisplacedWorldPosition, new Vector3(1.2f, 0.6f, 0f)), 1e-4f, "its true point rides with the wall (AR relocalisation, the flat wall)");
                m.ApplyMarkerOffset(cam, new Vector2(40f, 0f));
                Assert.Greater(m.transform.position.x, 1.2f, "the offset is taken from the moved point");
                m.ClearMarkerOffset();
                Assert.Less(Vector3.Distance(m.transform.position, new Vector3(1.2f, 0.6f, 0f)), 1e-4f, "cleared: back on its true point, not where the wall was");
            }
            finally
            {
                Object.Destroy(wall);
                Object.Destroy(camGO);
            }
        }

#if UNITY_EDITOR
        [Test]
        public void ThePrefabs_DrawTheirMarks_AtTheMarksBand()
        {
            foreach (var path in new[] { "Assets/Framework/Wall/Runtime/Markers/World/POI_Marker.prefab", "Assets/Framework/Wall/Runtime/Markers/World/POI_Cluster.prefab" })
            {
                var prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(path);
                Assert.IsNotNull(prefab, path);
                foreach (var c in prefab.GetComponentsInChildren<Canvas>(true))
                {
                    Assert.AreEqual(WorldStackRule.Marks, c.sortingOrder, path + ": its canvas at the Marks band");
                    Assert.IsFalse(c.overrideSorting && c.transform != prefab.transform, path + ": no child canvas leaves the band");
                }
                foreach (var r in prefab.GetComponentsInChildren<Renderer>(true))
                    Assert.AreEqual(WorldStackRule.Marks, r.sortingOrder, path + ": " + r.name + " at the Marks band");
            }
        }

        [UnityTest]
        public IEnumerator RealRenderers_APrefabMarker_UnderAPieceBodyAsBuilt_UnderTheArrows()
        {
            var root = new GameObject("stack test");
            try
            {
                var prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Framework/Wall/Runtime/Markers/World/POI_Marker.prefab");
                Assert.IsNotNull(prefab, "precondition: the marker prefab");
                var marker = Object.Instantiate(prefab, root.transform);
                var body = new PictureQuadContent(root.transform, 0, null, Vector2.one);
                var gizmo = new PieceGizmoView(root.transform, 0, null);
                yield return null;
                int marks = int.MinValue;
                foreach (var c in marker.GetComponentsInChildren<Canvas>(true)) marks = Mathf.Max(marks, c.sortingOrder);
                foreach (var r in marker.GetComponentsInChildren<Renderer>(true)) marks = Mathf.Max(marks, r.sortingOrder);
                Assert.AreEqual(WorldStackRule.Marks, marks, "the prefab marker draws at the Marks band");
                Assert.AreEqual(WorldStackRule.Body(true, 0), body.Renderer.sortingOrder, "a piece's body as built, no Stack call: the wall's skin (WorldPiece.Dress restacks it by StackOf, proved in MarkerUnderPieceSceneTests)");
                Assert.Less(marks, body.ShadowBody.GetComponent<MeshRenderer>().sortingOrder, "the marker under the piece's shadow");
                bool found = false;
                foreach (var a in root.GetComponentsInChildren<MeshRenderer>(true))
                    if (a.gameObject.name == "Move arrows")
                    {
                        found = true;
                        Assert.AreEqual(WorldStackRule.Controls, a.sortingOrder, "the move arrows at the Controls band, over every piece");
                    }
                Assert.IsTrue(found, "precondition: the arrows' renderer");
                body.Dispose();
                gizmo.Dispose();
            }
            finally
            {
                Object.Destroy(root);
            }
        }
#endif
    }
}
