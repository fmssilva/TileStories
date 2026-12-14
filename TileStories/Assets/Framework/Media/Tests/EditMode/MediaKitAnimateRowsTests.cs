using System;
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
    // Filter and View rows of 1.2.12 Animate on the real window (MD-255, 265).
    //   The framework's value until set, one field, one Undo step.
    //   The wall's 3.1.8 inherits the App tab's, sets its own over it, and Reset inherits again.
    [Category("Media")]
    public class MediaKitAnimateRowsTests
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
            EditorPartContext.SetOpen("ap:media", MediaKitRows.AppPrefix + "animate", true);
            EditorPartContext.SetOpen("wall:media", MediaKitRows.WallPrefix + "this-wall-changes", true);
        }

        [TearDown]
        public void TearDown()
        {
            Inherit.PickForTest = null;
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

        private IEnumerator Walk(string label, string field, string framework, string appValue, string wallValue,
            Func<MediaKitSettings, string> own, Func<MediaKitSettings, string> resolved)
        {
            yield return Open("app", AppNode);
            var app = Host.Record(MediaRegistrations.AppMedia);
            Assert.IsTrue(app.IsEmpty, "precondition: the LivingRoom's App tab sets no media kit value");
            Assert.AreEqual((framework, MediaKitRule.Framework), (resolved(MediaKitRule.Resolve(app, null)), MediaKitRule.Where(app, null, field)), "the framework's");

            int undo = _window.UndoStepsLeft;
            Pick(label, appValue);
            app = Host.Record(MediaRegistrations.AppMedia);
            Assert.AreEqual(appValue, own(app), "1.2.12: the App tab's own");
            CollectionAssert.AreEqual(new[] { field }, MediaKitRule.Fields.Where(f => MediaKitRule.IsSet(app, f)).ToArray(), "only that field");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");
            Assert.IsTrue(_window.Unsaved);

            yield return Open("places", WallNode);
            Assert.AreEqual(MediaKitRule.AppTab, MediaKitRule.Where(app, Host.Record(MediaRegistrations.Kit), field), "the wall inherits the App tab's");
            Pick(label, wallValue);
            Assert.AreEqual(wallValue, own(Host.Record(MediaRegistrations.Kit).changes), "3.1.8: this wall's own");
            Assert.AreEqual(wallValue, resolved(MediaKitRule.Resolve(app, Host.Record(MediaRegistrations.Kit))), "the wall's own wins");
            Pick(label, "reset");
            Assert.AreEqual("", own(Host.Record(MediaRegistrations.Kit).changes));
            Assert.AreEqual(appValue, resolved(MediaKitRule.Resolve(app, Host.Record(MediaRegistrations.Kit))), "Reset: the App tab's again");

            yield return Open("app", AppNode);
            Pick(label, "reset");
            Assert.IsTrue(Host.Record(MediaRegistrations.AppMedia).IsEmpty, "Reset: the document is empty again");
        }

        [UnityTest]
        public IEnumerator Filter_ByGroupUntilSet_WritesOnlyItsField_OneUndo_TheWallInherits_ResetInherits()
        {
            yield return Walk("Filter", "animate.filter", "by_group", "chips", "list_map", s => s.animate.filter, s => s.animate.filter);
        }

        [UnityTest]
        public IEnumerator View_ListUntilSet_WritesOnlyItsField_OneUndo_TheWallInherits_ResetInherits()
        {
            yield return Walk("View", "animate.view", "list", "grid", "list", s => s.animate.view, s => s.animate.view);
        }

        private static readonly string PrintFolder = System.IO.Path.GetFullPath(Application.dataPath + "/../TestEvidence/U-MD9");

        private static void FoldTo(string node)
        {
            foreach (var n in EditorIndex.Shared.AllNodes()) OutlineFolds.SetNodeOpen(n.Id, n.Id == node || node.StartsWith(n.Id + "."));
        }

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
            for (int y = 0; y < h; y++) Array.Copy(px, y * w, flipped, (h - 1 - y) * w, w);
            tex.SetPixels32(flipped);
            tex.Apply();
            System.IO.Directory.CreateDirectory(PrintFolder);
            System.IO.File.WriteAllBytes(PrintFolder + "/" + name + ".png", tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
            rt.Release();
            UnityEngine.Object.DestroyImmediate(rt);
        }

        [UnityTest, Explicit("print walk: run by name")]
        public IEnumerator PrintWalk_FilterAndView_DarkSkin_DefaultAnd620()
        {
            Assert.IsTrue(UnityEditor.EditorGUIUtility.isProSkin, "the developer's dark skin");
            EditorPartContext.SetOpen("ap:media", MediaKitRows.AppPrefix + "gallery", false);
            yield return Open("app", AppNode);
            FoldTo(AppNode);
            _window.SetWindowField("_scrollPos", Vector2.zero);
            yield return _window.Resize(900f);
            Print("umd9a_app_default");
            yield return _window.Resize(620f);
            Print("umd9a_app_620");
            yield return _window.Resize(900f);
            Pick("Filter", "chips");
            yield return _window.WaitForRepaint();
            Print("umd9a_app_filter_own");
            yield return Open("places", WallNode);
            FoldTo(WallNode);
            yield return _window.Resize(900f);
            _window.SetWindowField("_scrollPos", new Vector2(0f, 500f));
            yield return _window.WaitForRepaint();
            Print("umd9a_wall_inherits");
            Pick("Filter", "list_map");
            yield return _window.WaitForRepaint();
            Print("umd9a_wall_changed");
            yield return _window.Resize(620f);
            _window.SetWindowField("_scrollPos", new Vector2(0f, 500f));
            yield return _window.WaitForRepaint();
            Print("umd9a_wall_620");
            yield return Open("app", AppNode);
            FoldTo(AppNode);
            yield return _window.Resize(900f);
            _window.SetWindowField("_scrollPos", Vector2.zero);
            yield return _window.WaitForRepaint();
            Pick("Filter", "reset");
            Assert.IsTrue(Host.Record(MediaRegistrations.AppMedia).IsEmpty, "the walk leaves the document empty");
        }
    }
}
