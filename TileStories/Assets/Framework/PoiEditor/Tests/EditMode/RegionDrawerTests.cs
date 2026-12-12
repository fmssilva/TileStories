using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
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
    // The region drawer (DC-212, DC-181) on the REAL window (PoiEditorWindowHost) and the shipped wall: Places › The Ribeira Palace ›
    // Card › its Zoom Image block › the picture › Details. A real drag draws a detail (the record made with it: m_painting_1) as ONE
    // undo step; a tiny drag gives the 0.04 minimum; typing names it per language; a drag inside moves it, its corner resizes it; the red
    // delete asks nothing and Ctrl+Z brings it back; Save writes media/m_painting_1.json (Temp/ files). Each gesture is one editor tick
    // (events with PaintNow between). The picker (3.3.7 Spots it names, hosted by M5) offers the place's details by name, a gone one as
    // "<word> (missing)".
    [Category("PoiEditor")]
    public class RegionDrawerTests
    {
        private const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;
        private const string Place = "painting", Block = "block_10";

        private PoiEditorWindowHost _window;
        private string _dir;
        private string _file;

        [TearDown]
        public void TearDown()
        {
            RegionDrawer.RectProbe = null;
            _window?.Close();
            _window = null;
            if (_dir != null && Directory.Exists(_dir)) Directory.Delete(_dir, true);
        }

        // The window's live records (Undo replaces the list: read it each time)
        private List<MediaRecord> Media =>
            ((WallDocumentSet)typeof(POIEditorToolWindow).GetProperty("Documents", Instance).GetValue(_window.Editor)).Items(WallRegistrations.Media);
        private List<MediaRegion> Regions => RegionLookupRule.RecordOf(Media, _file)?.regions ?? new List<MediaRegion>();

        // The window on the shipped wall, its data folder a Temp/ copy-to-be, the Zoom Image block and its picture's Details open
        private IEnumerator Open()
        {
            _dir = Path.GetFullPath("Temp/__RegionDrawerTests");
            if (Directory.Exists(_dir)) Directory.Delete(_dir, true);
            Directory.CreateDirectory(Path.Combine(_dir, "Data"));
            var config = TestWall.Load();
            var block = config.pois.Single(p => p.id == Place).card.blocks.Single(b => b.key == Block);
            _file = BlockMediaRule.Images(block)[0];
            _window = new PoiEditorWindowHost(config, "_showPoiCardContent");
            _window.SetWindowField("_wallDataFolder", Path.Combine(_dir, "Data"));
            _window.SetWindowField("_selectedTab", "places");
            ((Dictionary<string, bool>)typeof(POIEditorToolWindow).GetField("_poiFoldouts", Instance).GetValue(_window.Editor))[Place] = true;
            ((Dictionary<string, bool>)typeof(POIEditorToolWindow).GetField("_cardBlockFoldouts", Instance).GetValue(_window.Editor))[Place + "/" + Block] = true;
            ((Dictionary<string, bool>)typeof(POIEditorToolWindow).GetField("_pictureDetailFoldouts", Instance).GetValue(_window.Editor))[Place + "/" + Block + "/" + _file] = true;
            RegionDrawer.RectProbe = (part, rect) => _window.ScreenRects[part] = GUIUtility.GUIToScreenRect(rect);
            yield return _window.WaitForRepaint();
            Assert.IsTrue(_window.ScreenRects.ContainsKey("picture"), "precondition: the picture's Details are drawn");
            _window.BringIntoView("picture");
            yield return _window.WaitForRepaint();
        }

        // A screen point at (x, y) of the picture (0-1)
        private Vector2 At(float x, float y)
        {
            var r = _window.RectOf("picture");
            return new Vector2(r.x + x * r.width, r.y + y * r.height);
        }

        // One real drag on the picture, in one editor tick: press, moves, let go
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

        private static Rect RectOf(MediaRegion r) => RegionRectRule.Of(r);

        [UnityTest]
        public IEnumerator ADrag_DrawsADetail_AsOneUndoStep_ThePressAloneDrawsAPoint()
        {
            yield return Open();
            Assert.IsFalse(_window.Unsaved, "drawing the Details writes nothing");
            Assert.IsEmpty(Media, "precondition: the wall has no media record");
            int steps = _window.UndoStepsLeft;

            // - a press and let go without a drag on empty picture: a point = the 0.04 box centred on it (MD-438), one undo step
            yield return Drag(At(0.5f, 0.5f), At(0.5f, 0.5f), 0);
            Assert.AreEqual(1, Regions.Count, "a click draws a point");
            var click = RectOf(Regions[0]);
            Assert.AreEqual((0.04f, 0.04f), (click.width, click.height), "the minimum box");
            Assert.AreEqual(0.5f, click.center.x, 0.011f, "centred on the click");
            Assert.AreEqual(0.5f, click.center.y, 0.011f);
            Assert.AreEqual(steps + 1, _window.UndoStepsLeft, "the click is ONE undo step");
            yield return _window.PressUndo();
            Assert.IsEmpty(Media, "one Ctrl+Z takes the point and the record made with it away");
            steps = _window.UndoStepsLeft;

            yield return Drag(At(0.2f, 0.3f), At(0.6f, 0.7f));
            Assert.AreEqual(1, Regions.Count, "one detail");
            var r = RectOf(Regions[0]);
            Assert.AreEqual(0.2f, r.x, 0.011f);
            Assert.AreEqual(0.3f, r.y, 0.011f);
            Assert.AreEqual(0.4f, r.width, 0.011f);
            Assert.AreEqual(0.4f, r.height, 0.011f);
            Assert.IsTrue(Regions[0].rect.All(v => Mathf.Approximately(v, RegionRectRule.Round(v))), "3 decimals");
            Assert.AreEqual("m_" + Place + "_1", Media.Single().id, "the record made with the first detail");
            Assert.AreEqual(_file, Media.Single().file);
            Assert.AreEqual(steps + 1, _window.UndoStepsLeft, "the whole drag is ONE undo step");
            Assert.IsTrue(_window.Unsaved);

            yield return _window.PressUndo();
            Assert.AreEqual(0, Regions.Count, "one Ctrl+Z takes the drawn detail away");
            yield return _window.PressRedo();
            Assert.AreEqual(1, Regions.Count);

            // - a tiny drag: the 0.04 minimum
            yield return Drag(At(0.8f, 0.1f), At(0.8f, 0.1f) + new Vector2(5f, 4f), 1);
            Assert.AreEqual(2, Regions.Count);
            Assert.AreEqual((0.04f, 0.04f), (RectOf(Regions[1]).width, RectOf(Regions[1]).height), "at least 0.04 a side");
        }

        [UnityTest]
        public IEnumerator ADetail_IsNamedPerLanguage_Moved_Resized_Deleted_AndSaved()
        {
            yield return Open();
            yield return Drag(At(0.1f, 0.1f), At(0.4f, 0.5f));
            Assert.AreEqual(1, Regions.Count, "precondition: one detail");
            string id = Regions[0].id;

            // - its name in each language, typed
            yield return _window.ReplaceText("detail 1 en", "the tower");
            yield return _window.ReplaceText("detail 1 pt", "o torreão");
            yield return _window.ClickAway();
            Assert.AreEqual(("the tower", "o torreão"), (WordAt.OwnCell(Regions[0].name, "en"), WordAt.OwnCell(Regions[0].name, "pt")));

            // - a drag inside moves it (its size kept); a drag of its bottom-right corner resizes it
            var before = RectOf(Regions[0]);
            yield return Drag(At(0.25f, 0.3f), At(0.45f, 0.4f));
            var moved = RectOf(Regions[0]);
            Assert.AreEqual(before.x + 0.2f, moved.x, 0.011f, "moved right");
            Assert.AreEqual(before.y + 0.1f, moved.y, 0.011f, "moved down");
            Assert.AreEqual((before.width, before.height), (moved.width, moved.height), "its size kept");
            yield return Drag(At(moved.xMax, moved.yMax), At(0.9f, 0.9f));
            var resized = RectOf(Regions[0]);
            Assert.AreEqual((moved.x, moved.y), (resized.x, resized.y), "the opposite corner stays");
            Assert.AreEqual(0.9f, resized.xMax, 0.011f);
            Assert.AreEqual(0.9f, resized.yMax, 0.011f);
            Assert.AreEqual(1, Regions.Count, "a move and a resize draw nothing new");

            // - Play is greyed outside Play Mode: a click shows nothing and changes nothing
            int steps = _window.UndoStepsLeft;
            _window.Click("detail 1 play");
            yield return _window.WaitForRepaint();
            Assert.AreEqual(steps, _window.UndoStepsLeft);

            // - the red delete asks nothing; Ctrl+Z brings it back whole
            string whole = JsonUtility.ToJson(Regions[0]);
            _window.Click("detail 1 delete");
            yield return _window.WaitForRepaint();
            Assert.AreEqual(0, Regions.Count, "deleted at once");
            Assert.AreEqual(1, Media.Count, "the record stays (its id is never given again)");
            yield return _window.PressUndo();
            Assert.AreEqual(whole, JsonUtility.ToJson(Regions.Single()), "Ctrl+Z: the detail back, name and box");

            // - Save writes the picture's record as its own file
            typeof(POIEditorToolWindow).GetMethod("SaveAllToJson", Instance).Invoke(_window.Editor, null);
            Assert.IsFalse(_window.Unsaved, "saved");
            string file = Path.Combine(_dir, "Data", "media", "m_" + Place + "_1.json");
            Assert.IsTrue(File.Exists(file), "media/m_painting_1.json written");
            var saved = JsonUtility.FromJson<MediaRecord>(File.ReadAllText(file));
            Assert.AreEqual((_file, id, "the tower"), (saved.file, saved.regions.Single().id, WordAt.OwnCell(saved.regions[0].name, "en")));
        }

        // MD-413, 429: the gesture is keyed by the picture, not by the control's place in the window. A row opened above the picture
        // mid-drag (here: the Quick facts block) shifts every control after it; the drag still lands, as ONE undo step
        [UnityTest]
        public IEnumerator ARowOpenedAboveMidDrag_TheDragStillLands_AsOneUndoStep()
        {
            yield return Open();
            yield return Drag(At(0.1f, 0.1f), At(0.4f, 0.5f));
            Assert.AreEqual(1, Regions.Count, "precondition: one detail");
            var before = RectOf(Regions[0]);
            int steps = _window.UndoStepsLeft;

            // - press inside it, move a little, then a block above opens (its rows push the picture down)
            _window.Send(new Event { type = EventType.MouseDown, button = 0, clickCount = 1, mousePosition = _window.Local(At(0.25f, 0.3f)) });
            _window.PaintNow();
            _window.Send(new Event { type = EventType.MouseDrag, button = 0, mousePosition = _window.Local(At(0.3f, 0.32f)) });
            _window.PaintNow();
            float top = _window.RectOf("picture").y;
            ((Dictionary<string, bool>)typeof(POIEditorToolWindow).GetField("_cardBlockFoldouts", Instance).GetValue(_window.Editor))[Place + "/block_2"] = true;
            _window.PaintNow();
            _window.PaintNow();
            Assert.AreNotEqual(top, _window.RectOf("picture").y, "precondition: the picture moved under the drag");

            // - the drag goes on over the picture where it is now, and lets go
            for (int i = 1; i <= 3; i++)
            {
                _window.Send(new Event { type = EventType.MouseDrag, button = 0, mousePosition = _window.Local(At(0.3f + i * 0.05f, 0.32f + i * 0.026f)) });
                _window.PaintNow();
            }
            _window.Send(new Event { type = EventType.MouseUp, button = 0, clickCount = 1, mousePosition = _window.Local(At(0.45f, 0.4f)) });
            _window.PaintNow();
            yield return _window.WaitForRepaint();

            var moved = RectOf(Regions[0]);
            Assert.AreEqual(before.x + 0.2f, moved.x, 0.011f, "the whole drag moved it right");
            Assert.AreEqual(before.y + 0.1f, moved.y, 0.011f, "the whole drag moved it down");
            Assert.AreEqual(steps + 1, _window.UndoStepsLeft, "still ONE undo step");
            Assert.AreEqual(0, GUIUtility.hotControl, "the drag let go of the mouse");
        }

        [Test]
        public void ThePicker_OffersThePlacesDetails_ByName_AGoneOneAsItsWordMissing()
        {
            var config = TestWall.Load();
            string file = BlockMediaRule.Images(config.pois.Single(p => p.id == Place).card.blocks.Single(b => b.key == Block))[0];
            var media = new List<MediaRecord>
            {
                new MediaRecord
                {
                    id = "m_painting_1", file = file, regions = new List<MediaRegion>
                    {
                        new MediaRegion { id = "dtower1", name = new List<ScopeCell> { new("en", "the tower") }, rect = new[] { 0f, 0.2f, 0.25f, 0.42f } },
                    },
                },
            };
            var options = RegionPicker.Options(config, media, Place);
            Assert.AreEqual(1, options.Count, "one detail on the place's pictures");
            Assert.AreEqual("poi:painting/b:block_10/m:0/d:dtower1", options[0].Path, "the path without its section");
            StringAssert.EndsWith(" > the tower", options[0].Name, "its picture, then its name");
            StringAssert.DoesNotContain("dtower1", options[0].Name, "names, never ids");
            Assert.AreEqual(options[0].Name, RegionPicker.Label(options, "poi:painting/s:media/b:block_10/m:0/d:dtower1", "tower"), "a path with its section is the same detail");
            Assert.AreEqual("tower (missing)", RegionPicker.Label(options, "poi:painting/b:block_10/m:0/d:gone", "tower"));
            Assert.AreEqual("a detail (missing)", RegionPicker.Label(options, "poi:painting/b:block_10/m:0/d:gone", ""));
            Assert.IsEmpty(RegionPicker.Options(config, new List<MediaRecord>(), Place), "no details: nothing to pick");
        }
    }
}
