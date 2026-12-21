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
    // The media kit's rows on the real window (MediaKitRows through Inherit): a value set in 1.2.9 is the App tab's own and writes only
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
            MediaKitRows.ForgetNotices();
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
            int had = Host.Documents.Items(WallRegistrations.Media).Count;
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
            Assert.AreEqual(had + 2, Host.Documents.Items(WallRegistrations.Media).Count);
        }

        [UnityTest]
        public IEnumerator BestOfAutoplayAndHandDemo_AreOnUntilSet_OneUndoEach_TheWallsOwnWins_ResetInherits()
        {
            yield return Open("app", AppNode);
            var app = Host.Record(MediaRegistrations.AppMedia);
            Assert.AreEqual(("", ""), (app.gallery.autoplay, app.gallery.hand_demo), "precondition: inherited (On)");
            int undo = _window.UndoStepsLeft;
            Pick("Best of: Autoplay", "off");
            app = Host.Record(MediaRegistrations.AppMedia);
            CollectionAssert.AreEqual(new[] { "gallery.autoplay" }, MediaKitRule.Fields.Where(f => MediaKitRule.IsSet(app, f)).ToArray(), "only that field");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");
            Pick("Best of: Hand demo", "off");
            Assert.AreEqual(("off", "off"), (Host.Record(MediaRegistrations.AppMedia).gallery.autoplay, Host.Record(MediaRegistrations.AppMedia).gallery.hand_demo));

            yield return Open("places", WallNode);
            Pick("Best of: Hand demo", "on");
            Assert.AreEqual("on", Host.Record(MediaRegistrations.Kit).changes.gallery.hand_demo);
            var resolved = MediaKitRule.Resolve(Host.Record(MediaRegistrations.AppMedia), Host.Record(MediaRegistrations.Kit));
            Assert.AreEqual(("off", "on"), (resolved.gallery.autoplay, resolved.gallery.hand_demo), "the wall's own wins, the rest from the App tab");
            Pick("Best of: Hand demo", "reset");
            Assert.AreEqual("", Host.Record(MediaRegistrations.Kit).changes.gallery.hand_demo);
            yield return Open("app", AppNode);
            Pick("Best of: Autoplay", "reset");
            Pick("Best of: Hand demo", "reset");
            Assert.IsTrue(Host.Record(MediaRegistrations.AppMedia).IsEmpty, "Reset: inherits again");
        }

        [UnityTest, Explicit("print walk: run by name")]
        public IEnumerator PrintWalk_BestOfRows_DarkSkin_DefaultAnd620()
        {
            Assert.IsTrue(UnityEditor.EditorGUIUtility.isProSkin, "the developer's dark skin");
            FoldTo(AppNode);
            yield return Open("app", AppNode);
            FoldTo(AppNode);
            yield return _window.Resize(900f);
            _window.SetWindowField("_scrollPos", new Vector2(0f, 620f));
            yield return _window.WaitForRepaint();
            Print("umd12c_1212_gallery_default");
            yield return _window.Resize(620f);
            _window.SetWindowField("_scrollPos", new Vector2(0f, 680f));
            yield return _window.WaitForRepaint();
            Print("umd12c_1212_gallery_620");
            yield return Open("places", WallNode);
            FoldTo(WallNode);
            yield return _window.Resize(900f);
            _window.SetWindowField("_scrollPos", new Vector2(0f, 500f));
            yield return _window.WaitForRepaint();
            Print("umd12c_318_gallery_default");
            yield return _window.Resize(620f);
            yield return _window.WaitForRepaint();
            Print("umd12c_318_gallery_620");
        }

        [UnityTest]
        public IEnumerator GalleryLookRows_FilterBarPeriodsSecondLine_OwnField_WallWins_ResetInherits()
        {
            var rows = new[] { ("Filter bar look", "gallery.filter_bar_look", "titled", "subrow"), ("Periods look", "gallery.periods.look", "tabs", "header"),
                ("Periods: second line", "gallery.periods.inner_open", "open", "closed") };
            foreach (var (label, field, appValue, wallValue) in rows)
            {
                yield return Open("app", AppNode);
                var app = Host.Record(MediaRegistrations.AppMedia);
                Assert.IsFalse(MediaKitRule.IsSet(app, field), label + ": precondition inherited");
                int undo = _window.UndoStepsLeft;
                Pick(label, appValue);
                app = Host.Record(MediaRegistrations.AppMedia);
                CollectionAssert.AreEqual(new[] { field }, MediaKitRule.Fields.Where(f => MediaKitRule.IsSet(app, f)).ToArray(), label + ": only that field");
                Assert.AreEqual(undo + 1, _window.UndoStepsLeft, label + ": one Undo step");
                Assert.AreEqual(appValue, Value(MediaKitRule.Resolve(app, Host.Record(MediaRegistrations.Kit)), field));

                yield return Open("places", WallNode);
                Pick(label, wallValue);
                Assert.AreEqual(wallValue, Value(MediaKitRule.Resolve(app, Host.Record(MediaRegistrations.Kit)), field), label + ": the wall's own wins");
                Pick(label, "reset");
                Assert.AreEqual(appValue, Value(MediaKitRule.Resolve(app, Host.Record(MediaRegistrations.Kit)), field), label + ": Reset, the App tab's again");
                yield return Open("app", AppNode);
                Pick(label, "reset");
                Assert.IsTrue(Host.Record(MediaRegistrations.AppMedia).IsEmpty, label + ": Reset inherits again");
            }
        }

        private static string Value(MediaKitSettings s, string field) => field switch
        {
            "gallery.filter_bar_look" => s.gallery.filter_bar_look,
            "gallery.periods.look" => s.gallery.periods.look,
            _ => s.gallery.periods.inner_open,
        };

        [UnityTest, Explicit("print walk: run by name")]
        public IEnumerator PrintWalk_GalleryLookRows_DarkSkin_DefaultAnd620()
        {
            Assert.IsTrue(UnityEditor.EditorGUIUtility.isProSkin, "the developer's dark skin");
            FoldTo(AppNode);
            yield return Open("app", AppNode);
            FoldTo(AppNode);
            yield return _window.Resize(900f);
            _window.SetWindowField("_scrollPos", new Vector2(0f, 560f));
            yield return _window.WaitForRepaint();
            Print("umd4b_1212_looks_default");
            yield return _window.Resize(620f);
            _window.SetWindowField("_scrollPos", new Vector2(0f, 620f));
            yield return _window.WaitForRepaint();
            Print("umd4b_1212_looks_620");
            yield return Open("places", WallNode);
            FoldTo(WallNode);
            yield return _window.Resize(900f);
            _window.SetWindowField("_scrollPos", new Vector2(0f, 440f));
            yield return _window.WaitForRepaint();
            Print("umd4b_318_looks_default");
            yield return _window.Resize(620f);
            yield return _window.WaitForRepaint();
            Print("umd4b_318_looks_620");
        }

        [UnityTest]
        public IEnumerator CollapseOnScroll_IsOnUntilSet_OneUndoStep_AndResetInheritsAgain()
        {
            yield return Open("app", AppNode);
            var app = Host.Record(MediaRegistrations.AppMedia);
            Assert.AreEqual("", app.gallery.collapse, "precondition: inherited (On)");
            int undo = _window.UndoStepsLeft;
            Pick("Collapse on scroll", "off");
            app = Host.Record(MediaRegistrations.AppMedia);
            Assert.AreEqual("off", app.gallery.collapse);
            CollectionAssert.AreEqual(new[] { "gallery.collapse" }, MediaKitRule.Fields.Where(f => MediaKitRule.IsSet(app, f)).ToArray(), "only that field");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");

            yield return Open("places", WallNode);
            Assert.AreEqual(MediaKitRule.AppTab, MediaKitRule.Where(app, Host.Record(MediaRegistrations.Kit), "gallery.collapse"), "the wall inherits the App tab's");
            Pick("Collapse on scroll", "on");
            Assert.AreEqual("on", Host.Record(MediaRegistrations.Kit).changes.gallery.collapse);
            Assert.AreEqual("on", MediaKitRule.Resolve(app, Host.Record(MediaRegistrations.Kit)).gallery.collapse, "the wall's own wins");
            Pick("Collapse on scroll", "reset");
            Assert.AreEqual("", Host.Record(MediaRegistrations.Kit).changes.gallery.collapse);
            Assert.AreEqual("off", MediaKitRule.Resolve(app, Host.Record(MediaRegistrations.Kit)).gallery.collapse, "Reset: the App tab's again");
            yield return Open("app", AppNode);
            Pick("Collapse on scroll", "reset");
            Assert.AreEqual("", Host.Record(MediaRegistrations.AppMedia).gallery.collapse);
        }

        [UnityTest]
        public IEnumerator Breakpoints_AreAPair_FirstOverSecond_ABadPairWritesNothingAndSaysWhy_ResetInherits()
        {
            const string First = "Grid to 4 columns below", Second = "Strip below";
            yield return Open("app", AppNode);
            var app = Host.Record(MediaRegistrations.AppMedia);
            Assert.IsEmpty(app.gallery.world_breaks, "precondition: inherited (400, 280)");
            int undo = _window.UndoStepsLeft;
            Pick(First, "420");
            app = Host.Record(MediaRegistrations.AppMedia);
            CollectionAssert.AreEqual(new[] { 420f, 280f }, app.gallery.world_breaks, "one edit writes the pair, the other cell as shown");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");
            Pick(Second, "260");
            CollectionAssert.AreEqual(new[] { 420f, 260f }, Host.Record(MediaRegistrations.AppMedia).gallery.world_breaks);
            CollectionAssert.AreEqual(new[] { "gallery.world_breaks" },
                MediaKitRule.Fields.Where(f => MediaKitRule.IsSet(Host.Record(MediaRegistrations.AppMedia), f)).ToArray(), "only that field");

            yield return Open("places", WallNode);
            var appNow = Host.Record(MediaRegistrations.AppMedia);
            Assert.AreEqual(MediaKitRule.AppTab, MediaKitRule.Where(appNow, Host.Record(MediaRegistrations.Kit), "gallery.world_breaks"));
            Pick(First, "300");
            CollectionAssert.AreEqual(new[] { 300f, 260f }, Host.Record(MediaRegistrations.Kit).changes.gallery.world_breaks, "300 is over the inherited 260");
            Pick(Second, "320");
            CollectionAssert.AreEqual(new[] { 300f, 260f }, Host.Record(MediaRegistrations.Kit).changes.gallery.world_breaks, "300 / 320: nothing is written");
            Assert.AreEqual(MediaKitRows.BreaksProblem, MediaKitRows.BreaksNoticeOf(true), "the notice says why");
            Pick(Second, "200");
            Assert.IsNull(MediaKitRows.BreaksNoticeOf(true), "a good pair clears it");
            CollectionAssert.AreEqual(new[] { 300f, 200f }, Host.Record(MediaRegistrations.Kit).changes.gallery.world_breaks);
            Pick(First, "reset");
            Assert.IsEmpty(Host.Record(MediaRegistrations.Kit).changes.gallery.world_breaks, "Own · Reset on either cell: both inherit again");
            Assert.AreEqual(260f, MediaKitRule.Resolve(appNow, Host.Record(MediaRegistrations.Kit)).gallery.world_breaks[1]);

            yield return Open("app", AppNode);
            Pick(Second, "reset");
            Assert.IsEmpty(Host.Record(MediaRegistrations.AppMedia).gallery.world_breaks);
            Assert.IsTrue(Host.Record(MediaRegistrations.AppMedia).IsEmpty, "everything reset: the document is empty again");
        }

        [UnityTest]
        public IEnumerator PointLabel_AndFullScreenCommands_WriteOnlyTheirField_TheWallSetsItsOwn_ResetInherits()
        {
            const string Label = "Point label", Full = "Full screen commands";
            EditorPartContext.SetOpen("ap:media", MediaKitRows.AppPrefix + "item", true);
            yield return Open("app", AppNode);
            Assert.IsTrue(Host.Record(MediaRegistrations.AppMedia).IsEmpty, "precondition: inherited (entry, 2 s)");
            int undo = _window.UndoStepsLeft;
            Pick(Label, "panel");
            var app = Host.Record(MediaRegistrations.AppMedia);
            Assert.AreEqual("panel", app.item.point_label);
            CollectionAssert.AreEqual(new[] { "item.point_label" }, MediaKitRule.Fields.Where(f => MediaKitRule.IsSet(app, f)).ToArray(), "only that field");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");
            Pick(Full, "3");
            Assert.AreEqual(3f, Host.Record(MediaRegistrations.AppMedia).item.full_controls_s);

            yield return Open("places", WallNode);
            app = Host.Record(MediaRegistrations.AppMedia);
            Assert.AreEqual(MediaKitRule.AppTab, MediaKitRule.Where(app, Host.Record(MediaRegistrations.Kit), "item.point_label"), "the wall inherits the App tab's");
            Pick(Full, "1.5");
            Assert.AreEqual(1.5f, Host.Record(MediaRegistrations.Kit).changes.item.full_controls_s, "3.1.8: this wall's own, in half seconds");
            Assert.AreEqual(1.5f, MediaKitRule.Resolve(app, Host.Record(MediaRegistrations.Kit)).item.full_controls_s);
            Pick(Label, MediaKitDefaults.PointLabel);
            Assert.AreEqual("entry", Host.Record(MediaRegistrations.Kit).changes.item.point_label);
            Pick(Full, "reset");
            Pick(Label, "reset");
            Assert.AreEqual((-1f, ""), (Host.Record(MediaRegistrations.Kit).changes.item.full_controls_s, Host.Record(MediaRegistrations.Kit).changes.item.point_label));
            Assert.AreEqual(("panel", 3f), (MediaKitRule.Resolve(app, Host.Record(MediaRegistrations.Kit)).item.point_label,
                MediaKitRule.Resolve(app, Host.Record(MediaRegistrations.Kit)).item.full_controls_s), "Reset: the App tab's again");

            yield return Open("app", AppNode);
            Pick(Label, "reset");
            Pick(Full, "reset");
            Assert.IsTrue(Host.Record(MediaRegistrations.AppMedia).IsEmpty, "everything reset: the document is empty again");
        }

        [UnityTest]
        public IEnumerator Invitations_AndTheWallsCaptionsAndSpeeds_WriteOnlyTheirField_ResetInherits()
        {
            const string Invitations = "Invitations";
            EditorPartContext.SetOpen("ap:media", MediaKitRows.AppPrefix + "item", true);
            yield return Open("app", AppNode);
            Assert.IsTrue(Host.Record(MediaRegistrations.AppMedia).IsEmpty, "precondition: inherited (on)");
            int undo = _window.UndoStepsLeft;
            Pick(Invitations, MediaKitDefaults.Off);
            var app = Host.Record(MediaRegistrations.AppMedia);
            CollectionAssert.AreEqual(new[] { "item.invitations" }, MediaKitRule.Fields.Where(f => MediaKitRule.IsSet(app, f)).ToArray(), "only that field");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");

            yield return Open("places", WallNode);
            Pick(Invitations, MediaKitDefaults.On);
            Pick("Captions at start", MediaKitDefaults.Off);
            Pick("Speeds", "wide");
            var wall = Host.Record(MediaRegistrations.Kit).changes.item;
            Assert.AreEqual((MediaKitDefaults.On, MediaKitDefaults.Off, "wide"), (wall.invitations, wall.captions, wall.speeds), "the wall's own three");
            Assert.AreEqual(MediaKitDefaults.On, MediaKitRule.Resolve(Host.Record(MediaRegistrations.AppMedia), Host.Record(MediaRegistrations.Kit)).item.invitations, "the wall's over the App tab's");
            Pick(Invitations, "reset");
            Pick("Captions at start", "reset");
            Pick("Speeds", "reset");
            Assert.AreEqual(MediaKitDefaults.Off, MediaKitRule.Resolve(Host.Record(MediaRegistrations.AppMedia), Host.Record(MediaRegistrations.Kit)).item.invitations, "Reset: the App tab's again");

            yield return Open("app", AppNode);
            Pick(Invitations, "reset");
            Assert.IsTrue(Host.Record(MediaRegistrations.AppMedia).IsEmpty, "everything reset: the document is empty again");
        }

        [UnityTest]
        public IEnumerator ScrollsToTheList_OnUntilSet_WritesOnlyItsField_OneUndo_TheWallInherits_ResetInherits()
        {
            const string Scrolls = "Scrolls to the list";
            EditorPartContext.SetOpen("ap:media", MediaKitRows.AppPrefix + "animate", true);
            yield return Open("app", AppNode);
            var app = Host.Record(MediaRegistrations.AppMedia);
            Assert.IsTrue(app.IsEmpty, "precondition: inherited");
            Assert.AreEqual((MediaKitDefaults.On, MediaKitRule.Framework), (MediaKitRule.Resolve(app, null).animate.scroll_to_list,
                MediaKitRule.Where(app, null, "animate.scroll_to_list")), "On, the framework's");
            int undo = _window.UndoStepsLeft;
            Pick(Scrolls, "off");
            app = Host.Record(MediaRegistrations.AppMedia);
            Assert.AreEqual("off", app.animate.scroll_to_list);
            CollectionAssert.AreEqual(new[] { "animate.scroll_to_list" }, MediaKitRule.Fields.Where(f => MediaKitRule.IsSet(app, f)).ToArray(), "only that field");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");

            yield return Open("places", WallNode);
            Assert.AreEqual(MediaKitRule.AppTab, MediaKitRule.Where(app, Host.Record(MediaRegistrations.Kit), "animate.scroll_to_list"), "the wall inherits the App tab's");
            Pick(Scrolls, "on");
            Assert.AreEqual("on", Host.Record(MediaRegistrations.Kit).changes.animate.scroll_to_list, "3.1.8: this wall's own");
            Assert.AreEqual("on", MediaKitRule.Resolve(app, Host.Record(MediaRegistrations.Kit)).animate.scroll_to_list, "the wall's own wins");
            Pick(Scrolls, "reset");
            Assert.AreEqual("", Host.Record(MediaRegistrations.Kit).changes.animate.scroll_to_list);
            Assert.AreEqual("off", MediaKitRule.Resolve(app, Host.Record(MediaRegistrations.Kit)).animate.scroll_to_list, "Reset: the App tab's again");

            yield return Open("app", AppNode);
            Pick(Scrolls, "reset");
            Assert.IsTrue(Host.Record(MediaRegistrations.AppMedia).IsEmpty, "Reset: the document is empty again");
        }

        private static readonly string PrintFolder = System.IO.Path.GetFullPath(Application.dataPath + "/../TestEvidence/Editor");

        private void Print(string name)
        {
            _window.PaintNow();
            var host = (UnityEditor.EditorWindow)typeof(PoiEditorWindowHost).GetField("_host", Instance).GetValue(_window);
            var parent = typeof(UnityEditor.EditorWindow).GetField("m_Parent", Instance).GetValue(host);
            var grab = parent.GetType().GetMethod("GrabPixels", BindingFlags.NonPublic | BindingFlags.Public | Instance);
            float ppp = UnityEditor.EditorGUIUtility.pixelsPerPoint;
            int w = Mathf.RoundToInt(host.position.width * ppp), h = Mathf.RoundToInt(host.position.height * ppp);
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
            System.IO.Directory.CreateDirectory(PrintFolder);
            System.IO.File.WriteAllBytes(PrintFolder + "/" + name + ".png", tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            rt.Release();
            Object.DestroyImmediate(rt);
        }

        private static void FoldTo(string node)
        {
            foreach (var n in EditorIndex.Shared.AllNodes()) OutlineFolds.SetNodeOpen(n.Id, n.Id == node || node.StartsWith(n.Id + "."));
        }

        [UnityTest, Explicit("print walk: run by name")]
        public IEnumerator PrintWalk_ItemPageRows_DarkSkin_DefaultAnd620()
        {
            Assert.IsTrue(UnityEditor.EditorGUIUtility.isProSkin, "the developer's dark skin");
            EditorPartContext.SetOpen("ap:media", MediaKitRows.AppPrefix + "gallery", false);
            EditorPartContext.SetOpen("ap:media", MediaKitRows.AppPrefix + "item", true);
            FoldTo(AppNode);
            yield return Open("app", AppNode);
            FoldTo(AppNode);
            _window.SetWindowField("_scrollPos", Vector2.zero);
            yield return _window.Resize(900f);
            Print("umd6a_1212_item_default");
            yield return _window.Resize(620f);
            Print("umd6a_1212_item_620");
            yield return _window.Resize(900f);
            int undo = _window.UndoStepsLeft;
            Pick("Point label", "panel");
            yield return _window.WaitForRepaint();
            var app = Host.Record(MediaRegistrations.AppMedia);
            Debug.Log("[U-MD6a walk] after Panel only: " + JsonUtility.ToJson(app.item) + " set=" + string.Join(",", MediaKitRule.Fields.Where(f => MediaKitRule.IsSet(app, f))) + " undo " + undo + "->" + _window.UndoStepsLeft);
            Print("umd6a_1212_pointlabel_own");

            yield return Open("places", WallNode);
            FoldTo(WallNode);
            yield return _window.Resize(900f);
            _window.SetWindowField("_scrollPos", new Vector2(0f, 500f));
            yield return _window.WaitForRepaint();
            Print("umd6a_318_item_default");
            yield return _window.Resize(620f);
            _window.SetWindowField("_scrollPos", new Vector2(0f, 500f));
            yield return _window.WaitForRepaint();
            Print("umd6a_318_item_620");

            yield return Open("app", AppNode);
            FoldTo(AppNode);
            _window.SetWindowField("_scrollPos", Vector2.zero);
            yield return _window.Resize(900f);
            yield return _window.PressUndo();
            app = Host.Record(MediaRegistrations.AppMedia);
            Debug.Log("[U-MD6a walk] after one Undo: point_label='" + app.item.point_label + "' empty=" + app.IsEmpty + " undo " + _window.UndoStepsLeft);
            Print("umd6a_1212_after_undo");
            Assert.IsTrue(app.IsEmpty, "one Undo removes it");
        }
        [UnityTest, Explicit("print walk: run by name")]
        public IEnumerator PrintWalk_AnimateRows_DarkSkin_DefaultAnd620()
        {
            Assert.IsTrue(UnityEditor.EditorGUIUtility.isProSkin, "the developer's dark skin");
            EditorPartContext.SetOpen("ap:media", MediaKitRows.AppPrefix + "gallery", false);
            EditorPartContext.SetOpen("ap:media", MediaKitRows.AppPrefix + "animate", true);
            FoldTo(AppNode);
            yield return Open("app", AppNode);
            FoldTo(AppNode);
            _window.SetWindowField("_scrollPos", Vector2.zero);
            yield return _window.Resize(900f);
            Print("umd7a_1212_animate_default");
            yield return _window.Resize(620f);
            Print("umd7a_1212_animate_620");
            yield return _window.Resize(900f);
            int undo = _window.UndoStepsLeft;
            string before = JsonUtility.ToJson(Host.Record(MediaRegistrations.AppMedia));
            Pick("Scrolls to the list", "off");
            yield return _window.WaitForRepaint();
            var app = Host.Record(MediaRegistrations.AppMedia);
            Debug.Log("[U-MD7a walk] before: " + before + " | after Off: " + JsonUtility.ToJson(app) + " set=" + string.Join(",", MediaKitRule.Fields.Where(f => MediaKitRule.IsSet(app, f))) + " undo " + undo + "->" + _window.UndoStepsLeft);
            Print("umd7a_1212_scrolls_own");

            yield return Open("places", WallNode);
            FoldTo(WallNode);
            yield return _window.Resize(900f);
            _window.SetWindowField("_scrollPos", new Vector2(0f, 500f));
            yield return _window.WaitForRepaint();
            Print("umd7a_318_animate_default");
            yield return _window.Resize(620f);
            _window.SetWindowField("_scrollPos", new Vector2(0f, 500f));
            yield return _window.WaitForRepaint();
            Print("umd7a_318_animate_620");

            yield return Open("app", AppNode);
            FoldTo(AppNode);
            _window.SetWindowField("_scrollPos", Vector2.zero);
            yield return _window.Resize(900f);
            yield return _window.PressUndo();
            app = Host.Record(MediaRegistrations.AppMedia);
            Debug.Log("[U-MD7a walk] after one Undo: scroll_to_list='" + app.animate.scroll_to_list + "' empty=" + app.IsEmpty + " undo " + _window.UndoStepsLeft);
            Print("umd7a_1212_after_undo");
            Assert.IsTrue(app.IsEmpty, "one Undo removes it");
        }
    }
}
