// Live Play Mode places: add, move, delete and Undo in the POI Editor reach the running wall's one set of points
using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using TileStories.Card;
using TileStories.Data;
using TileStories.Find;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The real window over the shipped wall, the real wall scene in Play Mode: the window's own edit paths (its add, delete and Undo,
    // its one-step edits) push to the running wall, which keeps one set of points (the markers', the search's and the card's are the
    // config's own objects) and makes, moves and destroys markers with no orphan left.
    [Category("Card")]
    public class LivePlayModePlacesTests
    {
        private const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;
        private PoiEditorWindowHost _window;
        private WallSession _session;

        [TearDown]
        public void TearDown()
        {
            EditorDecision.Responder = null;
            _window?.Close();
            _window = null;
        }

        private static IEnumerator Frames(int count)
        {
            for (int i = 0; i < count; i++) yield return null;
        }

        // Play Mode on the wall scene with its markers spawned, and the window on the shipped wall
        private IEnumerator StartTheWall()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(TestPaths.WallScene, new LoadSceneParameters(LoadSceneMode.Single));
            // - a scene saved while the POI Editor's rig was populated holds its stand-in markers; the visitor's app never does
            var editorRig = GameObject.Find("POIEditorRig");
            if (editorRig != null) UnityEngine.Object.Destroy(editorRig);
            for (int i = 0; i < 900 && (_session == null || FindHost.Of(_session).SearchPois.Count == 0); i++)
            {
                _session = UnityEngine.Object.FindFirstObjectByType<WallSession>();
                yield return null;
            }
            Assert.IsNotNull(_session, "the wall scene runs a WallSession");
            Assert.Greater(_session.SpawnedMarkers.Count, 3, "the wall spawned its places' markers");
            yield return Frames(10);
            _window = new PoiEditorWindowHost(TestWall.Load(), "_showCardTexts");
            yield return _window.WaitForRepaint();
        }

        // One edit through the window's own one-step path (history + push)
        private IEnumerator Edit(Action change)
        {
            typeof(POIEditorToolWindow).GetMethod("ApplyPopupEdit", Instance).Invoke(_window.Editor, new object[] { change });
            yield return _window.WaitForRepaint();
            yield return Frames(5);
        }

        // Save the Game view (the running wall) as TestEvidence/Wall/<name>.png for the walk, once the LOD has settled (a reconcile
        // restores every marker, then the LOD decides again over its fades); asked for, then its file waited for. Only while the switch
        // TestEvidence/Wall/RENDERS exists: a render for the eye, no assert
        private static IEnumerator Shot(string name)
        {
            if (!TileStories.Tests.TestEvidence.IsOn("Wall", "RENDERS")) yield break;
            const float Settle = 1.5f;
            float until = Time.realtimeSinceStartup + Settle;
            while (Time.realtimeSinceStartup < until) yield return null;
            string path = TileStories.Tests.TestEvidence.PathFor("Wall", name + ".png");
            if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
            ScreenCapture.CaptureScreenshot(path);
            for (int i = 0; i < 60 && !System.IO.File.Exists(path); i++) yield return null;
            Assert.IsTrue(System.IO.File.Exists(path), name + ": the Game view capture was written");
        }

        // The scene's objects but the POI Editor's own rig (the window's add makes its stand-in there, an Editor object)
        private static int WallObjects()
        {
            var rig = GameObject.Find("POIEditorRig");
            return SceneLeakGuard.ObjectCount() - (rig != null ? rig.GetComponentsInChildren<Transform>(true).Length : 0);
        }

        // Every marker the Game view can show (the wall's and any POI Editor stand-in), once the LOD and displacement have settled:
        // place, opacity, size and spot, sorted; the halo animates on its own child, so it is not read
        // (settled: the list unchanged for StillSeconds, at most SettleSeconds, the fixed wait it replaces)
        private static IEnumerator Settle()
        {
            const float SettleSeconds = 1.5f, StillSeconds = 0.3f;
            float until = Time.realtimeSinceStartup + SettleSeconds, stillSince = Time.realtimeSinceStartup;
            string last = ShownMarkers();
            while (Time.realtimeSinceStartup < until && Time.realtimeSinceStartup - stillSince < StillSeconds)
            {
                yield return null;
                string now = ShownMarkers();
                if (now != last) { last = now; stillSince = Time.realtimeSinceStartup; }
            }
        }

        private static string ShownMarkers()
        {
            var lines = new System.Collections.Generic.List<string>();
            foreach (var m in UnityEngine.Object.FindObjectsByType<MarkerView>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
            {
                string id = m.GetComponentInParent<POIAnchor>()?.Data?.id ?? m.name;
                var group = m.GetComponent<CanvasGroup>();
                Vector3 at = m.transform.position;
                lines.Add($"{id} alpha={(group != null ? group.alpha : 1f):F1} scale={m.transform.lossyScale.x:F2} at=({at.x:F2},{at.y:F2},{at.z:F2})");
            }
            lines.Sort(StringComparer.Ordinal);
            return lines.Count + " markers\n" + string.Join("\n", lines);
        }

        private MarkerView MarkerOf(string id) =>
            _session.SpawnedMarkers.FirstOrDefault(m => m != null && m.GetComponentInParent<POIAnchor>()?.Data?.id == id);

        // Every marker, the search and the card read the wall's own points: no copy anywhere
        private void AssertOneSetOfPoints(string when)
        {
            var own = _session.Config.pois;
            foreach (var m in _session.SpawnedMarkers)
                Assert.IsTrue(own.Any(p => ReferenceEquals(p, m.GetComponentInParent<POIAnchor>().Data)), when + ": " + m.name + "'s point is the wall's own");
            foreach (var p in FindHost.Of(_session).SearchPois)
                Assert.IsTrue(own.Any(o => ReferenceEquals(o, p)), when + ": the search's " + p.id + " is the wall's own");
        }

        [UnityTest]
        public IEnumerator AMarkerAndASummaryPush_KeepOnePointSet_AndAnAddAndAMove_ReachTheWall_AndUndoTakesThemBack()
        {
            LogAssert.ignoreFailingMessages = true;
            yield return new EnterPlayMode(expectDomainReload: false);
            try
            {
                yield return StartTheWall();
                int objectsBefore = WallObjects();
                int markersBefore = _session.SpawnedMarkers.Count;
                yield return Shot("m3a_live_0_before");

                // 1. a marker-look push (the label text) and a summary push: the markers stay on the wall's own points, and the card opened
                //    afterwards shows the new name and summary with no reload (The Camera: no header block, its name and summary are the header)
                var config = _window.Config;
                var camera = config.pois.Single(p => p.id == "camera");
                yield return Edit(() => camera.name = PlaceText.Words("Live camera"));
                AssertOneSetOfPoints("after a marker push");
                yield return Edit(() => _window.Config.pois.Single(p => p.id == "camera").summary = PlaceText.Words("A summary typed while it runs"));
                AssertOneSetOfPoints("after a summary push");
                SelectionEventBus.Select("camera");
                yield return Frames(20);
                var card = UnityEngine.Object.FindFirstObjectByType<PoiCardHost>();
                var header = (HeaderBlockView)card.Sheet.Stack.BoundViews[0];
                Assert.AreEqual("Live camera", header.TitleText, "the pushed name is the card's title");
                Assert.AreEqual("A summary typed while it runs", header.SubtitleText, "the pushed summary is the card's subtitle, with no reload");
                SelectionEventBus.Clear();
                yield return Frames(10);

                // 2. the window's + after The Camera: a new place, its marker on the running wall where the rig put it
                int cameraIndex = _window.Config.pois.FindIndex(p => p.id == "camera");
                typeof(POIEditorToolWindow).GetMethod("AddNewPoiAfter", Instance).Invoke(_window.Editor, new object[] { cameraIndex });
                yield return _window.WaitForRepaint();
                yield return Frames(5);
                var added = _window.Config.pois[cameraIndex + 1];
                Assert.AreEqual(markersBefore + 1, _session.SpawnedMarkers.Count, "the add made one marker");
                var addedMarker = MarkerOf(added.id);
                Assert.IsNotNull(addedMarker, "the new place " + added.id + " has its marker");
                Assert.IsTrue(POIPositionResolver.TryResolvePosition(added, out Vector3 at, false));
                Assert.AreEqual(at, addedMarker.GetComponentInParent<POIAnchor>().transform.localPosition, "standing where the window put it");
                AssertOneSetOfPoints("after an add");
                yield return Shot("m3a_live_1_added");

                // 3. a move: the same marker moves, none is made
                var moved = new PositionData { x = added.position.x + 0.25f, y = added.position.y, z = added.position.z };
                yield return Edit(() => _window.Config.pois.Single(p => p.id == added.id).position = moved);
                Assert.AreEqual(markersBefore + 1, _session.SpawnedMarkers.Count, "a move makes no marker");
                Assert.AreSame(addedMarker, MarkerOf(added.id), "the same marker");
                Assert.AreEqual(moved.ToVector3(), addedMarker.GetComponentInParent<POIAnchor>().transform.localPosition, "it moved");
                yield return Shot("m3a_live_2_moved");

                // 4. Undo twice (the move, then the add): the marker goes back, then goes; nothing is left behind
                yield return _window.PressUndo();
                yield return Frames(5);
                Assert.AreEqual(at, addedMarker.GetComponentInParent<POIAnchor>().transform.localPosition, "Undo moved it back");
                yield return _window.PressUndo();
                yield return Frames(5);
                Assert.IsNull(MarkerOf(added.id), "Undo took the add back: its marker is gone");
                Assert.AreEqual(markersBefore, _session.SpawnedMarkers.Count);
                Assert.IsFalse(_session.Config.pois.Any(p => p.id == added.id), "and its point");
                AssertOneSetOfPoints("after the Undo");
                Assert.AreEqual(objectsBefore, WallObjects(), "no orphan object (before / after)");
                yield return Shot("m3a_live_3_add_undone");
            }
            finally
            {
                _window?.Close();
                _window = null;
            }
            yield return new ExitPlayMode();
        }

        [UnityTest]
        public IEnumerator ADelete_ReachesTheWall_AndUndoBringsThePlaceBack()
        {
            LogAssert.ignoreFailingMessages = true;
            yield return new EnterPlayMode(expectDomainReload: false);
            try
            {
                yield return StartTheWall();
                int objectsBefore = WallObjects();
                int markersBefore = _session.SpawnedMarkers.Count;
                var shown = MarkerOf("camera").GetComponentInParent<POIAnchor>().transform.localPosition;

                // 1. the window's delete, its question answered Delete: the marker and the point leave the running wall
                EditorDecision.Responder = request => DecisionAnswer.Confirm;
                int index = _window.Config.pois.FindIndex(p => p.id == "camera");
                typeof(POIEditorToolWindow).GetMethod("TryDeletePoiAt", Instance).Invoke(_window.Editor, new object[] { index, _window.Config.pois[index] });
                yield return _window.WaitForRepaint();
                yield return Frames(5);
                Assert.IsNull(MarkerOf("camera"), "the deleted place's marker is gone");
                Assert.AreEqual(markersBefore - 1, _session.SpawnedMarkers.Count);
                Assert.IsFalse(FindHost.Of(_session).SearchPois.Any(p => p.id == "camera"), "the search forgot it");
                Assert.Less(WallObjects(), objectsBefore, "its objects were destroyed");
                yield return Shot("m3a_live_4_deleted");

                // 2. Undo: the place is back, its marker where it stood, on the wall's own point
                yield return _window.PressUndo();
                yield return Frames(5);
                var back = MarkerOf("camera");
                Assert.IsNotNull(back, "Undo brought the marker back");
                Assert.AreEqual(markersBefore, _session.SpawnedMarkers.Count);
                Assert.AreEqual(shown, back.GetComponentInParent<POIAnchor>().transform.localPosition, "where it stood");
                AssertOneSetOfPoints("after the Undo");
                Assert.AreEqual(objectsBefore, WallObjects(), "no orphan object (before / after)");
                yield return Shot("m3a_live_5_delete_undone");
            }
            finally
            {
                _window?.Close();
                _window = null;
            }
            yield return new ExitPlayMode();
        }

        [UnityTest]
        public IEnumerator AnAddOrADelete_ThenItsUndo_LeavesTheSettledWallAsItWas()
        {
            LogAssert.ignoreFailingMessages = true;
            yield return new EnterPlayMode(expectDomainReload: false);
            try
            {
                yield return StartTheWall();
                yield return Settle();
                string before = ShownMarkers();

                // 1. the window's + after The Camera, then Undo: no stand-in set laid over the running wall, every marker as it was
                int cameraIndex = _window.Config.pois.FindIndex(p => p.id == "camera");
                typeof(POIEditorToolWindow).GetMethod("AddNewPoiAfter", Instance).Invoke(_window.Editor, new object[] { cameraIndex });
                yield return _window.WaitForRepaint();
                yield return Settle();
                yield return _window.PressUndo();
                yield return Settle();
                Assert.AreEqual(before, ShownMarkers(), "settled after an add and its Undo = settled before");

                // 2. the window's delete of The Camera, then Undo: the same
                EditorDecision.Responder = request => DecisionAnswer.Confirm;
                typeof(POIEditorToolWindow).GetMethod("TryDeletePoiAt", Instance).Invoke(_window.Editor, new object[] { cameraIndex, _window.Config.pois[cameraIndex] });
                yield return _window.WaitForRepaint();
                yield return Settle();
                yield return _window.PressUndo();
                yield return Settle();
                Assert.AreEqual(before, ShownMarkers(), "settled after a delete and its Undo = settled before");
            }
            finally
            {
                _window?.Close();
                _window = null;
            }
            yield return new ExitPlayMode();
        }

        [UnityTest]
        public IEnumerator ARigMarkerDraggedInPlay_MovesTheRunningMarker_InOneUndoStep_AndUndoTakesItBack()
        {
            LogAssert.ignoreFailingMessages = true;
            yield return new EnterPlayMode(expectDomainReload: false);
            try
            {
                yield return StartTheWall();

                // a stand-in to drag: the window's + after The Camera makes the new place's rig marker in Play
                int cameraIndex = _window.Config.pois.FindIndex(p => p.id == "camera");
                Vector3 cameraAt = MarkerOf("camera").GetComponentInParent<POIAnchor>().transform.localPosition;
                typeof(POIEditorToolWindow).GetMethod("AddNewPoiAfter", Instance).Invoke(_window.Editor, new object[] { cameraIndex });
                yield return _window.WaitForRepaint();
                yield return Frames(5);
                var added = _window.Config.pois[cameraIndex + 1];
                var standIn = GameObject.Find("POIEditorRig")?.transform.Find(added.id);
                Assert.IsNotNull(standIn, "the add made the new place's stand-in in the rig");
                var running = MarkerOf(added.id).GetComponentInParent<POIAnchor>().transform;
                Vector3 from = running.localPosition;
                Assert.Less(Vector3.Distance(from, standIn.localPosition), 0.001f, "stand-in and running marker start on the same spot");
                yield return Shot("m3a_drag_0_before");

                // the drag (what a Move handle does): the handle holds the mouse while the stand-in moves over several Scene-view
                // events, then lets go; the window sees each event, writes only once it ends
                UnityEditor.Selection.activeGameObject = standIn.gameObject;
                int stepsBefore = _window.Editor.UndoStepsLeft;
                Vector3 to = cameraAt + new Vector3(0.35f, 0.2f, 0f);
                GUIUtility.hotControl = 4242;
                for (int i = 1; i <= 5; i++)
                {
                    standIn.localPosition = Vector3.Lerp(from, to, i / 5f);
                    _window.Editor.HandleSelectedMarkerEdit(revealOnEdit: true, gizmoGesture: true);
                    yield return null;
                }
                Assert.AreEqual(stepsBefore, _window.Editor.UndoStepsLeft, "nothing is written while the handle holds the mouse");
                GUIUtility.hotControl = 0;
                _window.Editor.HandleSelectedMarkerEdit(revealOnEdit: true, gizmoGesture: false);
                yield return _window.WaitForRepaint();
                yield return Frames(5);
                Assert.AreEqual(stepsBefore + 1, _window.Editor.UndoStepsLeft, "the drag is one history step");
                Assert.Less(Vector3.Distance(to, _window.Config.pois.Single(p => p.id == added.id).position.ToVector3()), 0.001f, "the place took the dragged spot");
                Assert.Less(Vector3.Distance(to, running.localPosition), 0.001f, "the running wall's marker moved with it");
                yield return Shot("m3a_drag_1_dragged");

                // Undo: the place, the running marker and the stand-in go back; the window's next look writes nothing again
                yield return _window.PressUndo();
                yield return Frames(5);
                Assert.Less(Vector3.Distance(from, running.localPosition), 0.001f, "Undo moved the running marker back");
                Assert.Less(Vector3.Distance(from, standIn.localPosition), 0.001f, "and the stand-in");
                _window.Editor.HandleSelectedMarkerEdit(revealOnEdit: false, gizmoGesture: false);
                yield return _window.WaitForRepaint();
                Assert.AreEqual(stepsBefore, _window.Editor.UndoStepsLeft, "the undone drag is not written again");
                yield return Shot("m3a_drag_2_undone");
            }
            finally
            {
                GUIUtility.hotControl = 0;
                UnityEditor.Selection.activeGameObject = null;
                _window?.Close();
                _window = null;
            }
            yield return new ExitPlayMode();
        }
    }
}
