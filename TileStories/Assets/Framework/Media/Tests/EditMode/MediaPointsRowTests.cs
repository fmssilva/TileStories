using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Card;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // 5.1 All media › a record › Points & links and Linked from, and 9.6's line, on the REAL window (PoiEditorWindowHost), one test per
    // control: a click on a photo is a point (one Undo step), a drag a box, a click on a 360 a direction (yaw, pitch), Opens writes the
    // bare absolute path («(nothing)» writes empty), Play is greyed outside Play Mode, the red delete asks nothing and Undo brings the
    // point back, Linked from › Go to opens the source record, 9.6's Go to selects the Library tab. Words name things, never ids.
    [Category("Media")]
    public class MediaPointsRowTests
    {
        private const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;
        private const string Gallery = "block_5", Panorama360 = "default:tiled_room_360";
        private PoiEditorWindowHost _window;
        private WallDocumentSet _docs;

        [TearDown]
        public void TearDown()
        {
            RegionDrawer.RectProbe = null;
            POIEditorToolWindow.PopupPickForTest = null;
            MediaKitRows.PressForTest = null;
            EditorPartContext.Forget(MediaRecordRows.RecordsPart);
            OutlineFolds.ForgetNode("library.all-media");
            OutlineFolds.ForgetNode("publish.data-checks");
            _window?.Close();
            _window = null;
        }

        private static string PaintingFile(WallConfigData config) =>
            BlockMediaRule.Images(config.pois.Single(p => p.id == "painting").card.blocks.Single(b => b.key == Gallery))[1];

        private List<MediaRecord> Media => _docs.Items(WallRegistrations.Media);
        private readonly HashSet<string> _added = new();
        private List<MediaRecord> Ours => Media.Where(m => _added.Contains(m.id)).ToList();

        // The window on the shipped wall with these records, `open` shown (one open record at a time: the probes are by part name)
        private IEnumerator Open(string tab, string open, params MediaRecord[] records)
        {
            var config = TestWall.Load();
            _window = new PoiEditorWindowHost(config, "_showPoiCardContent");
            var host = (IEditorPartHost)typeof(POIEditorToolWindow).GetProperty("HostOfParts", Instance).GetValue(_window.Editor);
            _docs = host.Documents;
            _docs.Items(WallRegistrations.Media).RemoveAll(m => records.Any(r => r.id == m.id));
            _docs.Items(WallRegistrations.Media).AddRange(records);
            _added.Clear();
            foreach (var r in records) _added.Add(r.id);
            OutlineFolds.SetNodeOpen("library.all-media", true);
            OutlineFolds.SetNodeOpen("publish.data-checks", true);
            EditorPartContext.SetOpen(MediaRecordRows.RecordsPart, null, true);
            if (open != null) EditorPartContext.SetOpen(MediaRecordRows.RecordsPart, open, true);
            _window.SetWindowField("_selectedTab", tab);
            RegionDrawer.RectProbe = (part, rect) => _window.ScreenRects[part] = GUIUtility.GUIToScreenRect(rect);
            yield return _window.WaitForRepaint();
            _window.PaintNow();
        }

        private static MediaRecord Picture(string file, params MediaRegion[] regions)
        {
            var shipped = WallDataStore.LoadAuthoring(TestPaths.WallData, null).Documents.Items(WallRegistrations.Media).SingleOrDefault(m => m.file == file);
            Assert.IsNotNull(shipped, "precondition: the wall ships a record of " + file);
            Assert.IsEmpty(shipped.regions, "precondition: the shipped record has no points");
            return new MediaRecord { id = shipped.id, file = file, name = "Before 1755", regions = regions.ToList() };
        }

        private static MediaRegion Region(string id, string name, string opens = "") =>
            new MediaRegion { id = id, name = new List<ScopeCell> { new("en", name) }, rect = new[] { 0.1f, 0.2f, 0.3f, 0.4f }, opens = opens };

        private Vector2 At(float x, float y)
        {
            var r = _window.RectOf("picture");
            return new Vector2(r.x + x * r.width, r.y + y * r.height);
        }

        private IEnumerator Drag(Vector2 from, Vector2 to, int moves = 4)
        {
            _window.Send(new Event { type = EventType.MouseDown, button = 0, clickCount = 1, mousePosition = _window.Local(from) });
            _window.PaintNow();
            for (int i = 1; i <= moves; i++)
            {
                var p = Vector2.Lerp(from, to, (float)i / moves);
                _window.Send(new Event { type = EventType.MouseDrag, button = 0, mousePosition = _window.Local(p), delta = (to - from) / moves });
                _window.PaintNow();
            }
            _window.Send(new Event { type = EventType.MouseUp, button = 0, clickCount = 1, mousePosition = _window.Local(to) });
            _window.PaintNow();
            yield return _window.WaitForRepaint();
        }

        private void Pick(string label, string key)
        {
            POIEditorToolWindow.PopupPickForTest = l => l == label ? key : null;
            _window.Send(new Event { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPick" });
            POIEditorToolWindow.PopupPickForTest = null;
        }

        [Test]
        public void Where_ReadsPerKind_ByNames()
        {
            var parts = new System.Func<string, string>(id => id == "pt1" ? "The wick" : "");
            string W(MediaPoint p, MediaPointRule.Home h) => RegionDrawer.WhereText(p, h, parts);
            Assert.AreEqual("box x 0.1   y 0.2   w 0.3   h 0.4", W(new MediaPoint { rect = new[] { 0.1f, 0.2f, 0.3f, 0.4f } }, MediaPointRule.Home.Regions));
            Assert.AreEqual("at 12.5 s", W(new MediaPoint { time = new[] { 12.5f } }, MediaPointRule.Home.Regions));
            Assert.AreEqual("12.5-20 s", W(new MediaPoint { time = new[] { 12.5f, 20f } }, MediaPointRule.Home.Regions));
            Assert.AreEqual("yaw 40  pitch -5", W(new MediaPoint { yaw = 40f, pitch = -5f }, MediaPointRule.Home.Panorama));
            Assert.AreEqual("part: The wick", W(new MediaPoint { part = "pt1" }, MediaPointRule.Home.Model));
            Assert.AreEqual("x 0.1  y 0.2  z 0.3", W(new MediaPoint { at = new[] { 0.1f, 0.2f, 0.3f } }, MediaPointRule.Home.Model));
            Assert.AreEqual("a label only", W(new MediaPoint(), MediaPointRule.Home.Model));
        }

        [Test]
        public void ThePicturePointOf360_RoundTripsToYawAndPitch()
        {
            Assert.AreEqual((90f, 45f), MediaPointRule.DirectionOf(new Vector2(0.75f, 0.25f)));
            Assert.AreEqual((0f, 0f), MediaPointRule.DirectionOf(new Vector2(0.5f, 0.5f)), "the middle looks ahead, at the horizon");
            var back = MediaPointRule.UvOf(90f, 45f);
            Assert.AreEqual((0.75f, 0.25f), (back.x, back.y));
        }

        [UnityTest]
        public IEnumerator AClick_OnAPhoto_IsAPoint_OneUndoStep_ADragIsABox()
        {
            var r = Picture(PaintingFile(TestWall.Load()));
            yield return Open("library", r.id, r);
            _window.BringIntoView("picture");
            yield return _window.WaitForRepaint();
            int steps = _window.UndoStepsLeft;

            yield return Drag(At(0.5f, 0.5f), At(0.5f, 0.5f), 0);
            var point = Ours.Single().regions.Single();
            var box = MediaPointRule.RectOf(point);
            Assert.AreEqual((RegionRectRule.MinSide, RegionRectRule.MinSide), (box.width, box.height), "the minimum box");
            Assert.AreEqual(0.5f, box.center.x, 0.011f);
            Assert.AreEqual(steps + 1, _window.UndoStepsLeft, "a click is ONE undo step");
            yield return _window.PressUndo();
            Assert.IsEmpty(Ours.Single().regions, "Ctrl+Z takes the point away");

            yield return Drag(At(0.2f, 0.3f), At(0.6f, 0.7f));
            var drawn = MediaPointRule.RectOf(Ours.Single().regions.Single());
            Assert.AreEqual(0.4f, drawn.width, 0.011f, "a drag draws the box");
            Assert.AreEqual(0.4f, drawn.height, 0.011f);
        }

        [UnityTest]
        public IEnumerator AClick_On360_IsADirection_YawAndPitch_ADragOnItsDotMovesIt()
        {
            var r = new MediaRecord { id = "m_view", kind = MediaRecordKinds.Panorama, file = Panorama360, name = "The view" };
            yield return Open("library", r.id, r);
            Assert.IsTrue(_window.ScreenRects.ContainsKey("picture"), "precondition: the 360's picture is drawn");
            _window.BringIntoView("picture");
            yield return _window.WaitForRepaint();
            int steps = _window.UndoStepsLeft;

            yield return Drag(At(0.75f, 0.25f), At(0.75f, 0.25f), 0);
            var point = Ours.Single().panorama.points.Single();
            // a click lands on a whole pixel, so allow 1 degree (one pixel at the picture's width)
            Assert.AreEqual(90f, point.yaw, 1f, "x 0.75 = yaw 90"); Assert.AreEqual(45f, point.pitch, 1f, "y 0.25 = pitch 45");
            StringAssert.StartsWith("p", point.id);
            Assert.AreEqual(steps + 1, _window.UndoStepsLeft, "one undo step");

            yield return Drag(At(0.75f, 0.25f), At(0.25f, 0.5f));
            point = Ours.Single().panorama.points.Single();
            Assert.AreEqual(-90f, point.yaw, 1f, "a drag on its dot moves it"); Assert.AreEqual(0f, point.pitch, 1f, "a drag on its dot moves it");
        }

        [UnityTest]
        public IEnumerator OpensPick_WritesTheBareAbsolutePath_NothingWritesEmpty()
        {
            var config = TestWall.Load();
            var r = Picture(PaintingFile(config), Region("dtower", "The tower"));
            yield return Open("library", r.id, r);
            var targets = RegionPicker.Targets(_docs.Config, Media, "poi:painting");
            var pick = targets.First(t => t.Path.StartsWith("poi:painting/b:" + Gallery) && !t.Path.Contains("/s:"));
            int steps = _window.UndoStepsLeft;

            Pick("detail 1 opens", pick.Path);
            Assert.AreEqual(pick.Path, Ours.Single().regions[0].opens, "the absolute path, no section");
            Assert.AreEqual(steps + 1, _window.UndoStepsLeft, "one undo step");
            yield return _window.WaitForRepaint();

            Pick("detail 1 opens", RegionPicker.NothingKey);
            Assert.AreEqual("", Ours.Single().regions[0].opens, "«(nothing: a label only)» writes empty");
            foreach (var t in targets) StringAssert.DoesNotContain("/s:", t.Path, "written without its section");
        }

        [UnityTest]
        public IEnumerator Play_IsGreyedOutsidePlayMode_AClickChangesNothing()
        {
            var r = Picture(PaintingFile(TestWall.Load()), Region("dtower", "The tower", "poi:painting"));
            yield return Open("library", r.id, r);
            Assert.IsFalse(Application.isPlaying, "precondition: Edit Mode");
            int steps = _window.UndoStepsLeft;
            _window.Click("detail 1 play");
            yield return _window.WaitForRepaint();
            _window.Click("detail 1 opens play");
            yield return _window.WaitForRepaint();
            Assert.AreEqual(steps, _window.UndoStepsLeft, "greyed: nothing happens");
            StringAssert.Contains("Press Play first", RegionDrawer.PlayNeedsPlayMode, "its reason");
        }

        [UnityTest]
        public IEnumerator TheRedDelete_AsksNothing_UndoBringsThePointBack_WordsAreTyped()
        {
            var r = Picture(PaintingFile(TestWall.Load()), Region("dtower", "The tower"));
            yield return Open("library", r.id, r);
            yield return _window.ReplaceText("detail 1 text en", "Terzi's tower");
            yield return _window.ReplaceText("detail 1 en", "The old tower");
            yield return _window.ClickAway();
            var point = Ours.Single().regions.Single();
            Assert.AreEqual(("The old tower", "Terzi's tower"), (WordAt.OwnCell(point.name, "en"), WordAt.OwnCell(point.text, "en")));
            Assert.IsNull(WordAt.OwnCell(point.text, "pt"), "an untouched language writes no empty cell");

            string whole = JsonUtility.ToJson(point);
            _window.Click("detail 1 delete");
            yield return _window.WaitForRepaint();
            Assert.IsEmpty(Ours.Single().regions, "deleted at once");
            yield return _window.PressUndo();
            Assert.AreEqual(whole, JsonUtility.ToJson(Ours.Single().regions.Single()), "Ctrl+Z: the point back, words and box");
        }

        [UnityTest]
        public IEnumerator Video_ShowsTheTableAlone_TheMomentAsWritten()
        {
            var r = new MediaRecord
            {
                id = "m_film", kind = MediaRecordKinds.Video, file = "film.mp4", name = "The film",
                regions = new List<MediaRegion> { new MediaRegion { id = "dm", name = new List<ScopeCell> { new("en", "The bell") }, time = new[] { 12.5f } } },
            };
            yield return Open("library", r.id, r);
            Assert.IsFalse(_window.ScreenRects.ContainsKey("picture"), "no picture to click on");
            Assert.IsTrue(_window.ScreenRects.ContainsKey("detail 1 delete"), "its row is drawn");
            Assert.AreEqual("at 12.5 s", RegionDrawer.WhereText(r.regions[0], MediaPointRule.Home.Regions));
        }

        [UnityTest]
        public IEnumerator LinkedFrom_GoTo_OpensTheSourceRecord()
        {
            var config = TestWall.Load();
            var target = Picture(PaintingFile(config), Region("dtower", "The tower"));
            var source = new MediaRecord
            {
                id = "m_lamp_3d", kind = MediaRecordKinds.Model, file = "lamp.glb", name = "Lamp",
                model = new MediaModel { points = new List<MediaPoint> { new MediaPoint { id = "p8c01d2", name = new List<ScopeCell> { new("en", "Look up") }, opens = "poi:painting/m:" + target.id + "/d:dtower" } } },
            };
            yield return Open("library", target.id, target, source);
            Assert.IsFalse(EditorPartContext.IsOpen(MediaRecordRows.RecordsPart, source.id), "precondition: the source is closed");
            var from = MediaPointChecks.LinkedFrom(_docs, Media.Single(m => m.id == target.id));
            Assert.AreEqual("1. Look up", from.Single().Title, "named, never by id");

            MediaKitRows.PressForTest = label => label == "Go to: Lamp › 1. Look up";
            _window.Send(new Event { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPress" });
            MediaKitRows.PressForTest = null;
            Assert.IsTrue(EditorPartContext.IsOpen(MediaRecordRows.RecordsPart, source.id), "Go to › opens the source record");
        }

        [UnityTest]
        public IEnumerator The96Line_GoTo_SelectsTheLibraryTab()
        {
            var config = TestWall.Load();
            var r = Picture(PaintingFile(config), Region("dkiln", "The kiln", "m:m_gone"));
            yield return Open("publish", null, r);
            string line = "[!] Broken links";
            Assert.IsTrue(_window.ScreenRects.ContainsKey(line), "9.6 draws its «Broken links» line, to look at");
            _window.Click(line);
            yield return _window.WaitForRepaint();
            Assert.AreEqual("library", typeof(POIEditorToolWindow).GetField("_selectedTab", Instance).GetValue(_window.Editor), "Go to › selects the tab of 5.1");
        }
    }
}
