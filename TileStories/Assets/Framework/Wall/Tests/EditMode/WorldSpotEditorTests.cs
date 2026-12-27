// 5.1 its place on the real window: modes, drag, points, play.
// U-WC2-6: the place by name, the state line, the modes open the Scene part; a Scene drag (Gesture, released on MouseUp) = one Undo, each pair (item, then the wall's face) = one Undo, the 4th's error in cm, Back to the box; after an Undo the record is found again and the preview follows; Play, a reload or the window's close end it;
// a floating record's Place it writes only its size; the one ▶; Stand here at the real distance; Tab 9 by name; 3.1.3's show spot a real click, one Undo; the print walk (Panorama, dark skin, a Scene view grabbed with its handles) by name.
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class WorldSpotEditorTests
    {
        private const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;
        private const string InTheWorldRow = "library.all-media.in-the-world";
        private const string PlacesNode = "places.the-wall", StandingNode = "places.the-wall.standing", SpotsPart = "wall:spots", LeashPart = "wall:leash";
        private readonly List<(string id, string family, string label, string help, string value)> _drawn = new();
        private PoiEditorWindowHost _window;
        private GameObject _frame;
        private string _file;
        private readonly List<(WorldSpotScene.Mode mode, MediaRecord r)> _scene = new();

        private IEditorPartHost Host => (IEditorPartHost)typeof(POIEditorToolWindow).GetProperty("HostOfParts", Instance).GetValue(_window.Editor);
        private MediaRecord Made() => Host.Documents.Items(WallRegistrations.Media).Single(r => r.file == _file);
        private Texture Picture() => StandingRows.PictureOf(Made(), Host.Documents.Config);

        [SetUp]
        public void SetUp()
        {
            _drawn.Clear();
            _scene.Clear();
            EditorRowDrawers.DrawnProbe = (id, family, label, help, value) => _drawn.Add((id, family, label, help, value));
            _frame = new GameObject("WorldSpotEditorTests frame") { hideFlags = HideFlags.DontSave };
            WorldSpotScene.FrameForTest = () => _frame.transform;
        }

        [TearDown]
        public void TearDown()
        {
            WorldSpotScene.End();
            WorldSpotScene.FrameForTest = null;
            WorldSpotScene.HandlesForTest = null;
            WorldSpotScene.RayForTest = null;
            WorldSpotRows.PickForTest = null;
            WorldSpotRows.SceneForTest = null;
            EditorRowDrawers.DrawnProbe = null;
            EditorRowDrawers.PickForTest = null;
            StandingRows.PickForTest = null;
            StandingRows.StandHereForTest = null;
            PieceRows.LayForTest = null;
            POIEditorToolWindow.PopupPickForTest = null;
            WorldRows.PlayingForTest = null;
            foreach (var p in new[] { SpotsPart, LeashPart }) EditorPartContext.SetOpen(p, null, false);
            EditorPartContext.Forget(SpotsPart);
            EditorPartContext.Forget(MediaRecordRows.RecordsPart);
            foreach (var n in new[] { PlacesNode, StandingNode, "library.all-media" }) OutlineFolds.ForgetNode(n);
            if (_frame != null) Object.DestroyImmediate(_frame);
            _window?.Close();
            _window = null;
        }

        private IEnumerator OpenRecord(string place)
        {
            var config = TestWall.Load();
            var records = WallDataStore.LoadAuthoring(TestPaths.WallData, null).Documents.Items(WallRegistrations.Media);
            _file = MediaRecordRows.Listed(config, records).Select(x => x.Record).FirstOrDefault(r => r.id == "" && r.kind == MediaRecordKinds.Picture)?.file;
            Assert.IsNotNull(_file, "precondition: a card picture with no record yet");
            _window = new PoiEditorWindowHost(config, "_showPoiCardContent");
            OutlineFolds.SetNodeOpen("library.all-media", true);
            EditorPartContext.SetOpen(MediaRecordRows.RecordsPart, null, true);
            EditorPartContext.SetOpen(MediaRecordRows.RecordsPart, "file:" + _file, true);
            _window.SetWindowField("_selectedTab", "library");
            yield return Repaint();
            if (place == null) yield break;
            POIEditorToolWindow.PopupPickForTest = label => label == "Its place on the wall" ? WorldMediaRule.Address(place) : null;
            Send();
            POIEditorToolWindow.PopupPickForTest = null;
            yield return Repaint();
        }

        private IEnumerator Repaint()
        {
            yield return _window.WaitForRepaint();
            _drawn.Clear();
            _window.PaintNow();
        }

        private void Send()
        {
            var history = typeof(POIEditorToolWindow).GetField("_history", Instance).GetValue(_window.Editor);
            history.GetType().GetMethod("EndGesture").Invoke(history, null);
            _window.Send(new Event { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPick" });
        }

        private void Pick(string label)
        {
            WorldSpotRows.PickForTest = l => l == label ? "1" : null;
            Send();
            WorldSpotRows.PickForTest = null;
        }

        [UnityTest]
        public IEnumerator Library_51_ItsPlace_PlaceIt_OneDragOneUndo_Match3Points_FourthMeasures_BackToTheBox()
        {
            yield return OpenRecord("painting");
            Assert.AreEqual("w:painting", Made().world.w, "the place by name");
            double aspect = WorldSpotScene.AspectOf(Made(), Picture());
            Assert.AreEqual(WorldSpotRows.MarkerWords, WorldSpotRows.State(Made(), Host.Documents.Config, aspect), "a place with no outline: at its marker, no points");

            WorldSpotRows.SceneForTest = (m, r) => _scene.Add((m, r));
            Pick(WorldSpotRows.PlaceIt);
            Assert.AreEqual((WorldSpotScene.Mode.Place, Made()), _scene.Single(), "Place it opens the Scene part on this record");
            Pick(WorldSpotRows.MatchIt);
            Assert.AreEqual(WorldSpotScene.Mode.Match, _scene[1].mode, "Match 3 points too");
            WorldSpotRows.SceneForTest = null;

            WorldSpotScene.Begin(WorldSpotScene.Mode.Place, Made(), Host.Documents.Config, Picture());
            Assert.AreEqual(WorldSpotScene.Mode.Place, WorldSpotScene.Now);
            var start = WorldSpotScene.Pose;
            Assert.AreEqual(WorldItem.DefaultWidthM, start.Scale, 1e-4, "starts at its marker, its own size");
            int undo = _window.UndoStepsLeft;
            var to = new WorldMatch(start.Position + new Vector3(0.12f, -0.05f, 0f), Quaternion.AngleAxis(9f, Vector3.forward), 0.55f);
            for (int i = 1; i <= 5; i++)
                WorldSpotScene.Drag(new WorldMatch(Vector3.Lerp(start.Position, to.Position, i / 5f), Quaternion.Slerp(start.Rotation, to.Rotation, i / 5f), Mathf.Lerp(start.Scale, to.Scale, i / 5f)));
            Assert.AreEqual(undo, _window.UndoStepsLeft, "nothing written while the drag goes on");
            WorldSpotScene.Release();
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one drag = one Undo step");
            Assert.AreEqual(3, Made().world.match.Count, "its 3 points written from the corners");
            var solved = WorldMatchRule.Solve(Made().world.match, aspect).Value;
            Assert.Less(Vector3.Distance(to.Position, solved.Position), 1e-4f);
            Assert.AreEqual(9f, Quaternion.Angle(Quaternion.identity, solved.Rotation), 0.01f);
            Assert.AreEqual(0.55f, solved.Scale, 1e-4f);
            Assert.AreEqual(WorldSpotRows.PlacedWords, WorldSpotRows.State(Made(), Host.Documents.Config, aspect));

            WorldSpotScene.Begin(WorldSpotScene.Mode.Match, Made(), Host.Documents.Config, Picture());
            var truth = new WorldMatch(new Vector3(1f, -0.4f, 0f), Quaternion.AngleAxis(-4f, Vector3.forward), 0.3f);
            var items = new[] { new Vector3(0.1f, -0.1f, 0f), new Vector3(0.9f, -0.15f, 0f), new Vector3(0.2f, (float)(-aspect * 0.9), 0f), new Vector3(0.7f, (float)(-aspect * 0.6), 0f) };
            for (int i = 0; i < items.Length; i++)
            {
                undo = _window.UndoStepsLeft;
                WorldSpotScene.ClickItem(items[i]);
                Assert.AreEqual(undo, _window.UndoStepsLeft, "a click on the item alone writes nothing");
                var wall = truth.Apply(items[i]) + (i == 3 ? new Vector3(0f, 0.02f, 0f) : Vector3.zero);
                WorldSpotScene.ClickWall(wall);
                Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "each pair: one Undo step");
                Assert.AreEqual(i + 1, Made().world.match.Count, "a new set starts with the first pair");
                if (i == 1)
                    StringAssert.StartsWith(WorldSpotRows.MatchIt + ": 2 of 3", WorldSpotRows.State(Made(), Host.Documents.Config, aspect), "mid-way");
            }
            Assert.AreEqual(2.0, WorldMatchRule.ErrorCm(Made().world.match, aspect).Value, 1e-2, "the 4th point 2 cm off");
            StringAssert.EndsWith("· 4th point off by 2 cm", WorldSpotRows.State(Made(), Host.Documents.Config, aspect));
            Assert.Less(Vector3.Distance(truth.Position, WorldMatchRule.Solve(Made().world.match, aspect).Value.Position), 1e-4f, "solved from the first 3 only");
            WorldSpotScene.End();

            yield return Repaint();
            undo = _window.UndoStepsLeft;
            Pick(WorldSpotRows.BackToBox);
            Assert.AreEqual(0, Made().world.match.Count, "Back to the place's box clears the points");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");
        }

        [UnityTest]
        public IEnumerator Library_51_AFloatingRecord_PlaceIt_WritesOnlyItsSize()
        {
            yield return OpenRecord("painting");
            Made().world.verb = MediaWorldVerbs.Float;
            yield return Repaint();
            WorldSpotScene.Begin(WorldSpotScene.Mode.Place, Made(), Host.Documents.Config, Picture());
            var start = WorldSpotScene.Pose;
            int undo = _window.UndoStepsLeft;
            WorldSpotScene.Drag(new WorldMatch(start.Position + Vector3.right * 0.3f, Quaternion.identity, 0.62f));
            WorldSpotScene.Release();
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");
            Assert.AreEqual(62f, Made().world.width_cm, 1e-4, "its size in the world");
            Assert.AreEqual(0, Made().world.match?.Count ?? 0, "no position stored");
        }

        [UnityTest]
        public IEnumerator Library_51_InTheWorld_OnePlay_LaysTheRecord_StandHere_LooksAtTheSpot()
        {
            yield return OpenRecord("painting");
            var laid = new List<MediaRecord>();
            PieceRows.LayForTest = r => { laid.Add(r); return true; };
            yield return Repaint();
            Assert.AreEqual(WorldRows.PlayFirst, _drawn.First(d => d.id == InTheWorldRow && d.family == "press").value, "out of Play: Press Play first");
            Assert.IsFalse(_drawn.Any(d => (d.id == PieceRows.SizeRow || d.id == PieceRows.FrameRow) && d.family == "press"), "one ▶ for the element, none per row");
            WorldRows.PlayingForTest = () => true;
            yield return Repaint();
            EditorRowDrawers.PickForTest = (row, shown) => row.Id == InTheWorldRow ? shown : null;
            Send();
            EditorRowDrawers.PickForTest = null;
            Assert.AreSame(Made(), laid.Single(), "in Play the ▶ lays the record");

            var pose = new WorldMatch(new Vector3(0.8f, 1.1f, 0f), Quaternion.identity, 0.5f);
            double aspect = WorldSpotScene.AspectOf(Made(), Picture());
            Made().world.match = WorldMatchRule.PicturePairs(pose, aspect);
            Vector3? at = null;
            StandingRows.StandHereForTest = (e, a) => at = a;
            StandingRows.PickForTest = l => l == StandingRows.StandHere ? "1" : null;
            Send();
            StandingRows.PickForTest = null;
            var c = WorldMatchRule.Corners(pose, aspect);
            Assert.IsTrue(at.HasValue, "Stand here");
            var session = Object.FindFirstObjectByType<WallSession>();
            var want = (c[0] + c[2]) / 2f;
            if (session != null && session.MarkerSpawnRoot != null) want = session.MarkerSpawnRoot.TransformPoint(want);
            Assert.Less(Vector3.Distance(want, at.Value), 1e-3f, "it looks at the spot's centre, from its 3 points");
            StandingRows.StandHereForTest = null;
            var view = SceneView.lastActiveSceneView;
            Assert.IsNotNull(view, "precondition: a Scene view");
            var (pivot, rotation, size) = (view.pivot, view.rotation, view.size);
            try
            {
                Vector3? eye = null;
                StandingRows.StandHereForTest = (e, a) => eye = e;
                StandingRows.PickForTest = l => l == StandingRows.StandHere ? "1" : null;
                Send();
                StandingRows.StandHereForTest = null;
                Send();
                StandingRows.PickForTest = null;
                var camera = view.pivot - view.rotation * Vector3.forward * view.cameraDistance;
                Assert.Less(Vector3.Distance(eye.Value, camera), 0.01f, "the Scene camera stands at the real distance, on the standing spot");
            }
            finally { view.LookAt(pivot, rotation, size, false, true); }
        }

        [Test]
        public void Tab9_FitsWithNoPlace_AndOutsideTheSafeSpots_ByName()
        {
            var config = TestWall.Load();
            var docs = WallDataStore.LoadAuthoring(TestPaths.WallData, null).Documents;
            docs.Config = config;
            var media = docs.Items(WallRegistrations.Media);
            media.Add(new MediaRecord { id = "m_wsc_1", name = "Lost picture", file = "images/x.jpg", world = new MediaWorld { verb = MediaWorldVerbs.Fit } });
            var line = WorldSpotChecks.NoPlace(docs).Items.Single(l => l.StartsWith("Lost picture"));
            Assert.AreEqual("Lost picture: " + WorldSpotChecks.NoPlaceWords, line, "by name, never the id");

            Assert.IsEmpty(WorldSpotChecks.OutsideSpots(docs).Items, "no safe spots: nothing to warn");
            media.Add(new MediaRecord { id = "m_wsc_2", name = "Far picture", file = "images/y.jpg", world = new MediaWorld { verb = MediaWorldVerbs.Fit, w = "w:painting", stand_m = 9f } });
            config.standing ??= new WallStanding();
            config.standing.spots = new List<WallStandingSpot> { new() { id = "sp_1", name = new List<ScopeCell> { new("en", "By the bench") }, x_m = -40f, back_m = 2f, reach_from_m = -41f, reach_to_m = -39f } };
            var far = WorldSpotChecks.OutsideSpots(docs).Items.Single(l => l.StartsWith("Far picture"));
            Assert.AreEqual("Far picture: best seen from 9 m, outside every safe spot (nearest: 1. By the bench)", far);
        }

        [UnityTest]
        public IEnumerator Places_313_TheShowsSpot_OneUndo()
        {
            _window = new PoiEditorWindowHost(TestWall.Load(), "_showGlobalMarker");
            foreach (var p in new[] { SpotsPart, LeashPart }) EditorPartContext.SetOpen(p, null, true);
            foreach (var n in new[] { PlacesNode, StandingNode }) OutlineFolds.SetNodeOpen(n, true);
            _window.SetWindowField("_selectedTab", "places");
            yield return Repaint();
            Host.Documents.Config.standing ??= new WallStanding();
            yield return Repaint();
            Assert.IsFalse(Host.Documents.Config.standing.show_spot?.has_spot ?? false, "precondition: no show spot");
            int undo = _window.UndoStepsLeft;
            _window.Click(StandingRows.ShowSpotOn);
            Assert.IsTrue(Host.Documents.Config.standing.show_spot.has_spot, "a real click on the toggle: the show's spot on");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");
            yield return Repaint();
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "the next draw writes nothing more");
        }

        private Transform Wall => _frame.transform;

        private void Gesture(EventType type, Vector2 at = default) =>
            WorldSpotScene.Gesture(new Event { type = type, button = 0, mousePosition = at });

        private void DragTo(WorldMatch to, double aspect, int undo)
        {
            WorldSpotScene.HandlesForTest = (c, turn, scale) => new WorldSpotScene.HandleStep { Changed = false, Moved = c, Turned = turn, Scale = scale };
            Gesture(EventType.MouseDown);
            for (int i = 0; i < 3; i++)
            {
                WorldSpotScene.HandlesForTest = (c, turn, scale) => new WorldSpotScene.HandleStep
                    { Changed = true, Moved = Wall.TransformPoint(to.Apply(new Vector3(0.5f, (float)(-aspect / 2), 0f))), Turned = Wall.rotation * to.Rotation, Scale = to.Scale };
                Gesture(EventType.MouseDrag);
            }
            Assert.AreEqual(undo, _window.UndoStepsLeft, "nothing written before the mouse comes up");
            WorldSpotScene.HandlesForTest = (c, turn, scale) => new WorldSpotScene.HandleStep { Changed = false, Moved = c, Turned = turn, Scale = scale };
            Gesture(EventType.MouseUp);
            WorldSpotScene.HandlesForTest = null;
        }

        private void PreviewAt(WorldMatch pose, double aspect, string what)
        {
            var preview = WorldSpotScene.PreviewForTest;
            Assert.IsNotNull(preview, what + ": the preview");
            Assert.Less(Vector3.Distance(Wall.TransformPoint(pose.Apply(new Vector3(0.5f, (float)(-aspect / 2), 0f))), preview.transform.position), 1e-3f, what + ": the preview at its pose");
        }

        [UnityTest]
        public IEnumerator Library_51_PlaceIt_DragUndoDragAgain_OneStepEach_TheRecordFoundAgain_ThePreviewFollows()
        {
            yield return OpenRecord("painting");
            double aspect = WorldSpotScene.AspectOf(Made(), Picture());
            WorldSpotScene.Begin(WorldSpotScene.Mode.Place, Made(), Host.Documents.Config, Picture());
            var start = WorldSpotScene.Pose;
            int undo = _window.UndoStepsLeft;
            var a = new WorldMatch(start.Position + new Vector3(0.1f, 0.05f, 0f), Quaternion.AngleAxis(5f, Vector3.forward), 0.5f);
            DragTo(a, aspect, undo);
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "the Scene drag released on MouseUp: one Undo step");
            Assert.Less(Vector3.Distance(a.Position, WorldMatchRule.Solve(Made().world.match, aspect).Value.Position), 1e-4f, "its 3 points written");

            yield return _window.PressUndo();
            Assert.AreEqual(0, Made().world.match?.Count ?? 0, "Undo takes the points back (the records rebuilt from text)");
            WorldSpotScene.Sync();
            PreviewAt(start, aspect, "after the Undo");

            undo = _window.UndoStepsLeft;
            var b = new WorldMatch(start.Position + new Vector3(-0.2f, 0.02f, 0f), Quaternion.AngleAxis(-8f, Vector3.forward), 0.6f);
            DragTo(b, aspect, undo);
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "the next drag after the Undo: one new step");
            var solved = WorldMatchRule.Solve(Made().world.match, aspect);
            Assert.IsTrue(solved.HasValue, "written on the record the window holds now");
            Assert.Less(Vector3.Distance(b.Position, solved.Value.Position), 1e-4f);
            Assert.AreEqual(0.6f, solved.Value.Scale, 1e-4f);
            Assert.IsTrue(_window.Unsaved, "unsaved, so Save writes it");
            PreviewAt(b, aspect, "after the second drag");
        }

        [UnityTest]
        public IEnumerator Library_51_Match_ClicksOnTheItemAndTheWallFace_EachPairOneStep_UndoThenAPairAgain()
        {
            yield return OpenRecord("painting");
            double aspect = WorldSpotScene.AspectOf(Made(), Picture());
            WorldSpotScene.Begin(WorldSpotScene.Mode.Match, Made(), Host.Documents.Config, Picture());
            var pose = WorldSpotScene.Pose;
            WorldSpotScene.RayForTest = p => new Ray(Wall.TransformPoint(new Vector3(p.x, p.y, -2f)), Wall.forward);
            var marker = new GameObject("WorldSpotEditorTests collider", typeof(BoxCollider)) { hideFlags = HideFlags.DontSave };
            marker.transform.position = Wall.TransformPoint(new Vector3(-3f, 0f, -1f));
            try
            {
                void Pair(Vector3 item, Vector3 wall)
                {
                    Gesture(EventType.MouseDown, pose.Apply(item));
                    Assert.IsTrue(WorldSpotScene.ItemPicked, "the click on the item picks its point");
                    Gesture(EventType.MouseDown, wall);
                }
                int undo = _window.UndoStepsLeft;
                Gesture(EventType.MouseDown, new Vector2(-3f, 0f));
                Assert.IsFalse(WorldSpotScene.ItemPicked, "a click off the item picks nothing");
                Pair(new Vector3(0.2f, (float)(-aspect * 0.2), 0f), new Vector2(-3f, 0f));
                Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "a pair: one Undo step");
                var wall = WorldMatchRule.Wall(Made().world.match[0].wall);
                Assert.AreEqual(0f, wall.z, 1e-5f, "the wall point on the face's plane, never on a collider in front of it");
                Assert.AreEqual(-3f, wall.x, 1e-4f);
                Pair(new Vector3(0.8f, (float)(-aspect * 0.3), 0f), new Vector2(1.5f, -0.4f));
                Assert.AreEqual(2, Made().world.match.Count);
                yield return _window.PressUndo();
                Assert.AreEqual(1, Made().world.match.Count, "Undo takes the last pair back");
                WorldSpotScene.Sync();
                Assert.AreEqual(1, WorldSpotScene.PairsMade, "the Scene part counts what the record holds");
                undo = _window.UndoStepsLeft;
                Pair(new Vector3(0.7f, (float)(-aspect * 0.8), 0f), new Vector2(1.2f, -0.9f));
                Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "the next pair after the Undo: one new step");
                Assert.AreEqual(2, Made().world.match.Count, "added to the record the window holds now");
            }
            finally { Object.DestroyImmediate(marker); }
        }

        [UnityTest]
        public IEnumerator Scene_EndsOnPlay_OnAScriptReload_AndOnTheWindowsClose_ThePreviewGone()
        {
            yield return OpenRecord("painting");
            WorldSpotScene.Begin(WorldSpotScene.Mode.Place, Made(), Host.Documents.Config, Picture());
            var preview = WorldSpotScene.PreviewForTest;
            Assert.IsNotNull(preview, "precondition: the preview");
            WorldSpotScene.OnPlayMode(PlayModeStateChange.ExitingEditMode);
            Assert.AreEqual(WorldSpotScene.Mode.Off, WorldSpotScene.Now, "Play ends it");
            Assert.IsTrue(preview == null, "and its preview is gone");

            WorldSpotScene.Begin(WorldSpotScene.Mode.Match, Made(), Host.Documents.Config, Picture());
            preview = WorldSpotScene.PreviewForTest;
            var tracker = typeof(AssemblyReloadEvents).GetField("m_BeforeAssemblyReloadEvent", BindingFlags.NonPublic | BindingFlags.Static)?.GetValue(null);
            Assert.IsNotNull(tracker, "UnityEditor.AssemblyReloadEvents has no m_BeforeAssemblyReloadEvent in this Unity version: find where it keeps its listeners");
            var listeners = tracker.GetType().GetMethod("GetEnumerator").Invoke(tracker, null);
            var next = listeners.GetType().GetMethod("MoveNext");
            var current = listeners.GetType().GetProperty("Current");
            System.Delegate reload = null;
            while ((bool)next.Invoke(listeners, null))
                if (current.GetValue(listeners) is System.Delegate d && d.Method.DeclaringType == typeof(WorldSpotScene)) reload = d;
            Assert.IsNotNull(reload, "the Scene part listens for a script reload");
            reload.DynamicInvoke();
            Assert.AreEqual(WorldSpotScene.Mode.Off, WorldSpotScene.Now, "a script reload ends it");
            Assert.IsTrue(preview == null, "and its preview is gone");

            WorldSpotScene.Begin(WorldSpotScene.Mode.Place, Made(), Host.Documents.Config, Picture());
            preview = WorldSpotScene.PreviewForTest;
            _window.Close();
            _window = null;
            for (int i = 0; i < 3; i++) yield return null;
            Assert.AreEqual(WorldSpotScene.Mode.Off, WorldSpotScene.Now, "closing the window ends it");
            Assert.IsTrue(preview == null, "and its preview is gone");
        }

        [UnityTest]
        public IEnumerator Scene_OnThePanoramaWall_ThePrintedWallComesAndGoesWithTheMode()
        {
            string back = EditorSceneManager.GetActiveScene().path;
            EditorSceneManager.OpenScene(PanoramaScene, OpenSceneMode.Single);
            WorldSpotScene.FrameForTest = null;
            try
            {
                var docs = WallDataStore.LoadAuthoring(PanoramaData, null).Documents;
                var config = AuthoringWallDataSource.LoadFolder(PanoramaData);
                var r = docs.Items(WallRegistrations.Media).First(x => x.kind == MediaRecordKinds.Picture);
                var backdrop = Object.FindFirstObjectByType<WallPrintsBackdrop>(FindObjectsInactive.Include);
                Assert.IsNotNull(backdrop, "precondition: the printed wall's builder in the scene");
                WorldSpotScene.Begin(WorldSpotScene.Mode.Place, r, config, null);
                Assert.IsNotNull(backdrop.Root, "Place it lays the printed wall under the picture");
                var preview = WorldSpotScene.PreviewForTest;
                WorldSpotScene.OnPlayMode(PlayModeStateChange.ExitingEditMode);
                Assert.IsTrue(backdrop.Root == null, "Play takes the printed wall away");
                Assert.IsTrue(preview == null, "and the preview");
            }
            finally
            {
                WorldSpotScene.End();
                if (!string.IsNullOrEmpty(back)) EditorSceneManager.OpenScene(back, OpenSceneMode.Single); else EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            }
            yield return null;
        }

        private static readonly string PrintFolder = System.IO.Path.GetFullPath(Application.dataPath + "/../../TestEvidence/rounds/U-WC2-6");
        private const string PanoramaData = FrameworkPaths.Apps + "/Panorama/Data", PanoramaScene = FrameworkPaths.Apps + "/Panorama/Dev/PanoramaDevScene.unity";

        private SceneView _view;

        private IEnumerator Prints(string name)
        {
            SceneView.RepaintAll();
            yield return Repaint();
            float wide = _window.Width;
            _window.SavePrint(PrintFolder + "/" + name + "_window.png");
            yield return _window.Resize(620f);
            _window.SavePrint(PrintFolder + "/" + name + "_window_620.png");
            yield return _window.Resize(wide);
            if (_view == null) yield break;
            PoiEditorWindowHost.PaintNow(_view);
            PoiEditorWindowHost.PaintNow(_view);
            var parent = typeof(EditorWindow).GetField("m_Parent", Instance).GetValue(_view);
            var grab = parent.GetType().GetMethod("GrabPixels", BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);
            float ppp = EditorGUIUtility.pixelsPerPoint;
            int w = Mathf.RoundToInt(_view.position.width * ppp), h = Mathf.RoundToInt(_view.position.height * ppp);
            var rt = new RenderTexture(w, h, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
            grab.Invoke(parent, new object[] { rt, new Rect(0f, 0f, w, h) });
            var was = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0f, 0f, w, h), 0, 0);
            RenderTexture.active = was;
            var px = tex.GetPixels32();
            var flipped = new Color32[px.Length];
            for (int y = 0; y < h; y++) System.Array.Copy(px, y * w, flipped, (h - 1 - y) * w, w);
            tex.SetPixels32(flipped);
            tex.Apply();
            System.IO.File.WriteAllBytes(PrintFolder + "/" + name + "_scene.png", tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            rt.Release();
            Object.DestroyImmediate(rt);
        }

        [UnityTest, Explicit("print walk: run by name")]
        public IEnumerator PrintWalk_ItsPlace_PlaceIt_Match_FourthPoint_StandHere_Tab9_DarkSkin()
        {
            Assert.IsTrue(EditorGUIUtility.isProSkin, "the developer's dark skin");
            string back = EditorSceneManager.GetActiveScene().path;
            EditorSceneManager.OpenScene(PanoramaScene, OpenSceneMode.Single);
            WorldSpotScene.FrameForTest = null;
            System.IO.Directory.CreateDirectory(PrintFolder);
            var main = SceneView.lastActiveSceneView;
            var (pivot, rotation, size) = main != null ? (main.pivot, main.rotation, main.size) : (Vector3.zero, Quaternion.identity, 10f);
            _view = ScriptableObject.CreateInstance<SceneView>();
            UnityBehind.ShowUtility(_view);
            _view.position = new Rect(60f, 60f, 900f, 640f);
            try
            {
                var config = AuthoringWallDataSource.LoadFolder(PanoramaData);
                _window = new PoiEditorWindowHost(config, "_showPoiCardContent");
                _window.SetWindowField("_wallDataFolder", PanoramaData);
                var r = Host.Documents.Items(WallRegistrations.Media).First(x => x.kind == MediaRecordKinds.Picture && x.id.StartsWith("m_castelo"));
                _file = r.file;
                OutlineFolds.SetNodeOpen("library.all-media", true);
                EditorPartContext.SetOpen(MediaRecordRows.RecordsPart, null, true);
                EditorPartContext.SetOpen(MediaRecordRows.RecordsPart, r.id, true);
                _window.SetWindowField("_selectedTab", "library");
                yield return Repaint();
                r.world ??= new MediaWorld();
                r.world.verb = MediaWorldVerbs.Fit;
                r.world.w = WorldMediaRule.Address("castelo_de_sao_jorge");
                r.world.match = new List<MediaMatch>();
                yield return Repaint();
                if (_window.ScreenRects.ContainsKey(WorldSpotRows.HowLabel)) yield return _window.ScrollTo(WorldSpotRows.HowLabel);

                WorldSpotScene.Begin(WorldSpotScene.Mode.Place, r, Host.Documents.Config, Picture());
                WorldSpotScene.FrameView(_view);
                yield return Prints("a_place_it");

                var start = WorldSpotScene.Pose;
                double aspect = WorldSpotScene.AspectOf(r, Picture());
                WorldSpotScene.Begin(WorldSpotScene.Mode.Match, r, Host.Documents.Config, Picture());
                WorldSpotScene.FrameView(_view);
                var truth = new WorldMatch(start.Position + new Vector3(0.03f, -0.02f, 0f), start.Rotation * Quaternion.AngleAxis(3f, Vector3.forward), start.Scale * 0.9f);
                var items = new[] { new Vector3(0.1f, -0.1f, 0f), new Vector3(0.9f, -0.15f, 0f), new Vector3(0.2f, (float)(-aspect * 0.9), 0f), new Vector3(0.7f, (float)(-aspect * 0.6), 0f) };
                for (int i = 0; i < 2; i++) { WorldSpotScene.ClickItem(items[i]); WorldSpotScene.ClickWall(truth.Apply(items[i])); }
                yield return Prints("b_match_two_pairs");
                for (int i = 2; i < 4; i++) { WorldSpotScene.ClickItem(items[i]); WorldSpotScene.ClickWall(truth.Apply(items[i]) + (i == 3 ? new Vector3(0f, 0.02f, 0f) : Vector3.zero)); }
                yield return Prints("c_fourth_point");
                WorldSpotScene.Begin(WorldSpotScene.Mode.Place, r, Host.Documents.Config, Picture());
                WorldSpotScene.FrameView(_view);

                if (_window.ScreenRects.ContainsKey(StandingRows.BestLabel)) yield return _window.ScrollTo(StandingRows.BestLabel);
                StandingRows.PickForTest = l => l == StandingRows.StandHere ? "1" : null;
                Send();
                StandingRows.PickForTest = null;
                var stood = SceneView.lastActiveSceneView;
                if (stood != null && stood != _view) _view.LookAt(stood.pivot, stood.rotation, stood.size, false, true);
                yield return Prints("d_best_seen_from_stand_here");

                var media = Host.Documents.Items(WallRegistrations.Media);
                media.Add(new MediaRecord { id = "m_print_lost", name = "Lost picture", file = "images/x.jpg", world = new MediaWorld { verb = MediaWorldVerbs.Fit } });
                r.world.stand_m = 30f;
                var standing = Host.Documents.Config.standing ??= new WallStanding();
                standing.spots = new List<WallStandingSpot> { new() { id = "sp_print", name = new List<ScopeCell> { new("en", "By the river") }, x_m = 2f, back_m = 2f, reach_from_m = 1f, reach_to_m = 3f } };
                OutlineFolds.SetNodeOpen("publish", true);
                OutlineFolds.SetNodeOpen(DataChecksRows.Group, true);
                _window.SetWindowField("_selectedTab", "publish");
                _window.SetWindowField("_scrollPos", Vector2.zero);
                yield return Prints("f_tab9_two_warnings");
            }
            finally
            {
                WorldSpotScene.End();
                if (_view != null) _view.Close();
                _view = null;
                if (main != null) main.LookAt(pivot, rotation, size, false, true);
                if (!string.IsNullOrEmpty(back)) EditorSceneManager.OpenScene(back, OpenSceneMode.Single); else EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            }
        }
    }
}
