using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Data;
using TileStories.Media;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The media kit's rows on the real window (MediaKitRows through Inherit): a value set in 1.2.12 is the App tab's own and writes only
    // that field of app/media.json, one Undo step; the wall's 3.1.8 sets its own over it and Reset inherits again; the kinds order is the
    // framework's until a move makes it own; the wall's set adds and removes records by name. One real test per button
    [Category("Media")]
    public class MediaKitRowsTests
    {
        private const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;
        private const string AppNode = "app.design-system.media-kit", WallNode = "places.the-wall.the-wall-s-media";
        private static readonly string[] Nodes = { AppNode, WallNode };
        private PoiEditorWindowHost _window;

        private IEditorPartHost Host => (IEditorPartHost)typeof(POIEditorToolWindow).GetProperty("HostOfParts", Instance).GetValue(_window.Editor);

        [SetUp]
        public void SetUp()
        {
            EditorPartContext.SetOpen("ap:media", null, true);
            EditorPartContext.SetOpen("wall:media", null, true);
            EditorPartContext.SetOpen("ap:media", MediaKitRows.AppPrefix + "gallery", true);
            EditorPartContext.SetOpen("wall:media", MediaKitRows.WallPrefix + "this-wall-changes", true);
        }

        [TearDown]
        public void TearDown()
        {
            Inherit.PickForTest = null;
            MediaKitRows.PressForTest = null;
            EditorPartContext.Forget("ap:media");
            EditorPartContext.Forget("wall:media");
            foreach (var n in Nodes) OutlineFolds.ForgetNode(n);
            _window?.Close();
            _window = null;
        }

        private IEnumerator Open(string tab, string node)
        {
            _window = _window ?? new PoiEditorWindowHost(TestWall.Load(), "_showPoiCardContent");
            foreach (var n in Nodes) OutlineFolds.SetNodeOpen(n, n == node);
            _window.SetWindowField("_selectedTab", tab);
            yield return _window.WaitForRepaint();
            _window.PaintNow();
        }

        private void Pick(string label, string value)
        {
            Inherit.PickForTest = l => l == label ? value : null;
            _window.Send(new Event { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPick" });
            Inherit.PickForTest = null;
        }

        private void Press(string label)
        {
            MediaKitRows.PressForTest = l => l == label;
            _window.Send(new Event { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPick" });
            MediaKitRows.PressForTest = null;
        }

        [UnityTest]
        public IEnumerator AnAppValue_WritesOnlyItsField_TheWallsOwnWinsOverIt_AndResetInheritsAgain()
        {
            yield return Open("app", AppNode);
            var app = Host.Record(MediaRegistrations.AppMedia);
            Assert.IsTrue(app.IsEmpty, "precondition: the LivingRoom's App tab sets no media kit value");

            int undo = _window.UndoStepsLeft;
            Pick("Columns", "3");
            app = Host.Record(MediaRegistrations.AppMedia);
            Assert.AreEqual(3, app.gallery.columns, "1.2.12: the App tab's own");
            CollectionAssert.AreEqual(new[] { "gallery.columns" }, MediaKitRule.Fields.Where(f => MediaKitRule.IsSet(app, f)).ToArray(), "only that field");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");
            Assert.IsTrue(_window.Unsaved);

            yield return Open("places", WallNode);
            var kit = Host.Record(MediaRegistrations.Kit);
            Assert.AreEqual(MediaKitRule.AppTab, MediaKitRule.Where(app, kit, "gallery.columns"), "precondition: the wall inherits the App tab's");
            Pick("Columns", "4");
            Assert.AreEqual(4, Host.Record(MediaRegistrations.Kit).changes.gallery.columns, "3.1.8: this wall's own");
            Assert.AreEqual(4, MediaKitRule.Resolve(app, Host.Record(MediaRegistrations.Kit)).gallery.columns, "the wall's own wins");
            Pick("Media Sub-row", MediaKitDefaults.On);
            Assert.AreEqual(MediaKitDefaults.On, Host.Record(MediaRegistrations.Kit).changes.gallery.subrow);
            Pick("Columns", "reset");
            Assert.AreEqual(-1, Host.Record(MediaRegistrations.Kit).changes.gallery.columns, "Own · Reset: empty, it inherits 3 again");
            Assert.AreEqual(3, MediaKitRule.Resolve(app, Host.Record(MediaRegistrations.Kit)).gallery.columns);
        }

        [UnityTest]
        public IEnumerator TheKindsOrder_IsTheFrameworks_UntilAMoveMakesItOwn_AndResetInheritsAgain()
        {
            yield return Open("app", AppNode);
            Assert.IsEmpty(Host.Record(MediaRegistrations.AppMedia).gallery.kinds_order, "precondition: inherited");
            Press("Move down: 3D");
            CollectionAssert.AreEqual(new[] { "panorama", "model", "animation", "then_now", "picture", "video", "audio" },
                Host.Record(MediaRegistrations.AppMedia).gallery.kinds_order, "the move makes the whole order the App tab's own");
            Press("Move up: Audio");
            Assert.AreEqual("audio", Host.Record(MediaRegistrations.AppMedia).gallery.kinds_order[5]);
            Press("Reset: Kinds order");
            Assert.IsEmpty(Host.Record(MediaRegistrations.AppMedia).gallery.kinds_order, "Reset: the framework's again");
        }

        [UnityTest]
        public IEnumerator TheWallsSet_AddsAndRemovesRecordsByName()
        {
            yield return Open("places", WallNode);
            Host.Documents.Items(WallRegistrations.Media).Add(new MediaRecord { id = "m_wall_1", name = "Ribeira Palace", file = "images/a.jpg" });
            Host.Documents.Items(WallRegistrations.Media).Add(new MediaRecord { id = "m_wall_2", file = "images/the_square.jpg" });
            yield return _window.WaitForRepaint();
            Press("Add: the_square");
            Press("Add: Ribeira Palace");
            CollectionAssert.AreEqual(new[] { "m_wall_2", "m_wall_1" }, Host.Record(MediaRegistrations.Kit).set.items, "added by name, in the author's order");
            Press("Move up: Ribeira Palace");
            CollectionAssert.AreEqual(new[] { "m_wall_1", "m_wall_2" }, Host.Record(MediaRegistrations.Kit).set.items);
            Press("Remove: the_square");
            CollectionAssert.AreEqual(new[] { "m_wall_1" }, Host.Record(MediaRegistrations.Kit).set.items, "the record stays in 5.1");
            Assert.AreEqual(2, Host.Documents.Items(WallRegistrations.Media).Count);
        }
    }
}
