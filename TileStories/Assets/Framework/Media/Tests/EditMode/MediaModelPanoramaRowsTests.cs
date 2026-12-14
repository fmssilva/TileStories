using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;
using TileStories.Tests;
using TileStories.Wall;
using TileStories.WallTime;

namespace TileStories.Editor.Tests
{
    // 5.1 All media > a 360 record and a 3D record: their fields editable (MD-331, 332, 350, 356, 474) on the REAL window
    // (PoiEditorWindowHost), one test per control. One edit writes only the field it edits; an entry view is set or «the app's default»
    // (yaw 0 is a view). Words name things, never ids.
    [Category("Media")]
    public class MediaModelPanoramaRowsTests
    {
        private const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;
        private const string Pano = "m_view", Model = "m_lamp", Group = "library.all-media.";
        private PoiEditorWindowHost _window;
        private WallDocumentSet _docs;
        private GameObject _lamp;

        [TearDown]
        public void TearDown()
        {
            POIEditorToolWindow.PopupPickForTest = null;
            MediaKitRows.PressForTest = null;
            ModelNodes.LoaderForTest = null;
            EditorPartContext.Forget(MediaRecordRows.RecordsPart);
            OutlineFolds.ForgetNode("library.all-media");
            _window?.Close();
            _window = null;
            if (_lamp != null) Object.DestroyImmediate(_lamp);
        }

        private List<MediaRecord> Media => _docs.Items(WallRegistrations.Media);

        private IEnumerator Open(MediaRecord record, string group, params string[] foldouts)
        {
            _lamp = new GameObject("Lamp");
            new GameObject("Shade").transform.SetParent(_lamp.transform);
            new GameObject("Base").transform.SetParent(_lamp.transform);
            new GameObject("Bulb").transform.SetParent(_lamp.transform.Find("Shade"));
            ModelNodes.LoaderForTest = file => file == "models/lamp.glb" ? _lamp : null;
            _window = new PoiEditorWindowHost(TestWall.Load(), "_showPoiCardContent");
            var host = (IEditorPartHost)typeof(POIEditorToolWindow).GetProperty("HostOfParts", Instance).GetValue(_window.Editor);
            _docs = host.Documents;
            Media.Add(record);
            OutlineFolds.SetNodeOpen("library.all-media", true);
            EditorPartContext.SetOpen(MediaRecordRows.RecordsPart, null, true);
            EditorPartContext.SetOpen(MediaRecordRows.RecordsPart, record.id, true);
            EditorPartContext.SetOpen(MediaRecordRows.RecordsPart, record.id + "/" + Group + group, true);
            foreach (string f in foldouts) EditorPartContext.SetOpen(MediaRecordRows.RecordsPart, f, true);
            _window.SetWindowField("_selectedTab", "library");
            yield return _window.WaitForRepaint();
            _window.PaintNow();
        }

        private static MediaRecord Panorama() => new MediaRecord { id = Pano, kind = MediaRecordKinds.Panorama, file = "panoramas/room.jpg", name = "The room" };
        private static MediaRecord Lamp() => new MediaRecord { id = Model, kind = MediaRecordKinds.Model, file = "models/lamp.glb", name = "The lamp" };

        private void Pick(string label, string key)
        {
            POIEditorToolWindow.PopupPickForTest = l => l == label ? key : null;
            _window.Send(new Event { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPick" });
            POIEditorToolWindow.PopupPickForTest = null;
            _window.PaintNow();
        }

        private void Press(string label)
        {
            MediaKitRows.PressForTest = l => l == label;
            _window.Send(new Event { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPress" });
            MediaKitRows.PressForTest = null;
            _window.PaintNow();
        }

        private string KeyStarting(string start) => _window.ScreenRects.Keys.First(k => k.StartsWith(start));

        private IEnumerator Type(string key, string text)
        {
            _window.BringIntoView(key);
            yield return _window.WaitForRepaint();
            yield return _window.ReplaceText(key, text);
            yield return _window.ClickAway();
        }

        private MediaPanorama P => Media.Single(r => r.id == Pano).panorama;
        private MediaModel M => Media.Single(r => r.id == Model).model;

        // ---- 360 ----

        [UnityTest]
        public IEnumerator The360_NameAndGroup_AreWords_EachWritesOnlyItsField()
        {
            yield return Open(Panorama(), "panorama");
            int steps = _window.UndoStepsLeft;
            yield return Type(KeyStarting("Name ("), "The tiled room");
            Assert.AreEqual("The tiled room", WordAt.Author.Of(P.name));
            Assert.IsEmpty(P.group, "the group is not touched");
            Assert.AreEqual(steps + 1, _window.UndoStepsLeft, "one edit, one Undo step");
            yield return Type(KeyStarting("Group ("), "Upper floor");
            Assert.AreEqual("Upper floor", WordAt.Author.Of(P.group));
            yield return _window.PressUndo();
            Assert.IsEmpty(P.group, "Undo takes the group away");
            Assert.AreEqual("The tiled room", WordAt.Author.Of(P.name));
        }

        [UnityTest]
        public IEnumerator The360_Order_AndNorth_AreNumbers()
        {
            yield return Open(Panorama(), "panorama");
            yield return Type("Order", "2");
            Assert.AreEqual(2, P.order);
            yield return Type("North (deg)", "120");
            Assert.AreEqual(120f, P.north);
            yield return Type("North (deg)", "480");
            Assert.AreEqual(120f, P.north, "a bearing wraps around the circle");
        }

        [UnityTest]
        public IEnumerator The360_EntryView_IsTheAppsDefaultOrAViewOfItsOwn_YawZeroIsAView()
        {
            yield return Open(Panorama(), "panorama");
            Assert.IsFalse(MediaViewRule.IsSet(P.entry_view), "fresh: the app's default");
            Assert.IsFalse(_window.ScreenRects.ContainsKey("Entry view yaw"), "no numbers until it is a view");
            int steps = _window.UndoStepsLeft;
            Pick("Entry view", "view");
            yield return _window.WaitForRepaint();
            Assert.IsTrue(P.entry_view.has_view, "This view: set, at yaw 0");
            Assert.AreEqual((0f, 0f, 0f), (P.entry_view.yaw, P.entry_view.pitch, P.entry_view.zoom));
            Assert.AreEqual(steps + 1, _window.UndoStepsLeft, "one Undo step (unsaved: " + _window.Unsaved + ") " + JsonUtility.ToJson(P.entry_view) + " docs " + Media.Count);
            Assert.IsTrue(_window.ScreenRects.ContainsKey("Entry view yaw"), "the three numbers show once it is a view");
            Assert.Less(_window.ScreenRects["Entry view yaw"].y, _window.ScreenRects["Entry view zoom"].y, "yaw, pitch, zoom: three rows, in that order");
            yield return Type("Entry view yaw", "40");
            Assert.AreEqual(40f, P.entry_view.yaw);
            yield return Type("Entry view pitch", "-5");
            Assert.AreEqual(-5f, P.entry_view.pitch);
            yield return Type("Entry view zoom", "1.5");
            Assert.AreEqual(1.5f, P.entry_view.zoom);
            Pick("Entry view", "");
            Assert.IsFalse(MediaViewRule.IsSet(P.entry_view), "The app's default clears it");
            Assert.AreEqual((0f, 0f, 0f), (P.entry_view.yaw, P.entry_view.pitch, P.entry_view.zoom));
            yield return _window.PressUndo();
            Assert.IsTrue(P.entry_view.has_view, "Undo brings the view back");
            Assert.AreEqual(1.5f, P.entry_view.zoom);
        }

        // ---- 3D ----

        [UnityTest]
        public IEnumerator The3D_EntryView_RealSize_AndStands_AreFields()
        {
            yield return Open(Lamp(), "model");
            Pick("Entry view", "view");
            yield return _window.WaitForRepaint();
            Assert.IsTrue(M.entry_view.has_view);
            yield return Type("Entry view yaw", "30");
            Assert.AreEqual(30f, M.entry_view.yaw);
            yield return Type("Real size (m)", "0.6");
            Assert.AreEqual(0.6f, M.size_m, 1e-4f);
            Assert.AreEqual("", M.stands, "ground is the default and is not written");
            int before = _window.UndoStepsLeft;
            Pick("Stands", MediaStands.Wall);
            Assert.AreEqual(MediaStands.Wall, M.stands);
            Assert.AreEqual(before + 1, _window.UndoStepsLeft, "a popup pick is one Undo step (unsaved: " + _window.Unsaved + ")");
            Pick("Stands", "");
            Assert.AreEqual("", M.stands);
        }

        [UnityTest]
        public IEnumerator Parts_AddAndRemove_AreOneEditEach()
        {
            yield return Open(Lamp(), "model");
            int steps = _window.UndoStepsLeft;
            Press("Add part");
            yield return _window.WaitForRepaint();
            Assert.AreEqual(1, M.parts.Count);
            StringAssert.StartsWith("pt", M.parts[0].id);
            Assert.AreEqual(steps + 1, _window.UndoStepsLeft);
            EditorPartContext.SetOpen(MediaRecordRows.RecordsPart, "parts/" + M.parts[0].id, true);
            yield return _window.WaitForRepaint();
            _window.PaintNow();
            Press("Remove: 1. (no name)");
            yield return _window.WaitForRepaint();
            Assert.IsEmpty(M.parts, "Remove takes the part out");
            yield return _window.PressUndo();
            Assert.AreEqual(1, M.parts.Count, "Undo brings it back");
        }

        private static MediaRecord LampWithAPart()
        {
            var r = Lamp();
            r.model.parts.Add(new MediaPart { id = "shade" });
            return r;
        }

        [UnityTest]
        public IEnumerator APart_NameAndText_AreWords()
        {
            yield return Open(LampWithAPart(), "model", "parts/shade");
            yield return Type(KeyStarting("Name ("), "The shade");
            Assert.AreEqual("The shade", WordAt.Author.Of(M.parts[0].name));
            yield return Type(KeyStarting("Text ("), "Hand-painted glass");
            Assert.AreEqual("Hand-painted glass", WordAt.Author.Of(M.parts[0].text));
            Assert.IsEmpty(M.parts[0].nodes, "no other field written");
        }

        [UnityTest]
        public IEnumerator APart_Nodes_ArePickedByNameFromTheModel_AndTakenOut()
        {
            yield return Open(LampWithAPart(), "model", "parts/shade");
            Pick("Add node", "Lamp/Shade");
            Assert.AreEqual(new[] { "Lamp/Shade" }, M.parts[0].nodes.ToArray());
            Pick("Add node", "Lamp/Base");
            Assert.AreEqual(2, M.parts[0].nodes.Count);
            Pick("Node 1", "Lamp/Shade/Bulb");
            Assert.AreEqual("Lamp/Shade/Bulb", M.parts[0].nodes[0], "another node by name");
            Pick("Node 2", "(remove)");
            Assert.AreEqual(1, M.parts[0].nodes.Count, "taken out");
        }

        [UnityTest]
        public IEnumerator APart_Opens_IsPickedFromTheTargetsByName_NothingWritesEmpty()
        {
            yield return Open(LampWithAPart(), "model", "parts/shade");
            var target = RegionPicker.Targets(_docs.Config, Media, "").First();
            POIEditorToolWindow.PopupPickForTest = l => l == "Part opens" ? target.Path : null;
            _window.Send(new Event { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPick" });
            POIEditorToolWindow.PopupPickForTest = null;
            Assert.AreEqual(target.Path, M.parts[0].opens);
            POIEditorToolWindow.PopupPickForTest = l => l == "Part opens" ? RegionPicker.NothingKey : null;
            _window.Send(new Event { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPick" });
            POIEditorToolWindow.PopupPickForTest = null;
            Assert.AreEqual("", M.parts[0].opens, "(nothing) writes empty");
        }

        [UnityTest]
        public IEnumerator APart_When_IsTheTimePicker_AndColourIsAutomaticAndReadOnly()
        {
            yield return Open(LampWithAPart(), "model", "parts/shade");
            Assert.IsEmpty(M.parts[0].when);
            Pick("When", TimeTagPicker.Years);
            Assert.AreEqual(1, M.parts[0].when.Count, "a year or span");
            Pick("When", TimeTagPicker.NotSaid);
            Assert.IsEmpty(M.parts[0].when, "Not said empties it");
            Assert.AreEqual("", M.parts[0].color, "the colour stays automatic: no control writes it");
        }

        [UnityTest]
        public IEnumerator Tour_AddAStop_PickWhatItShowsByName_ItsViewAndRemove()
        {
            var r = LampWithAPart();
            r.model.parts[0].name = new List<ScopeCell> { new ScopeCell("en", "The shade") };
            yield return Open(r, "model", "tour/0");
            Press("Add stop");
            yield return _window.WaitForRepaint();
            Assert.AreEqual(1, M.tour.stops.Count);
            Pick("Shows", "part:shade");
            Assert.AreEqual("shade", M.tour.stops[0].part);
            Pick("View", "view");
            yield return _window.WaitForRepaint();
            Assert.IsTrue(M.tour.stops[0].view.has_view, "the stop's own view");
            yield return Type("View yaw", "200");
            Assert.AreEqual(200f, M.tour.stops[0].view.yaw);
            Pick("Shows", "");
            Assert.AreEqual("", M.tour.stops[0].part, "a view only");
            Press("Remove stop: 1. (a view only)");
            yield return _window.WaitForRepaint();
            Assert.IsEmpty(M.tour.stops);
        }
    }
}
