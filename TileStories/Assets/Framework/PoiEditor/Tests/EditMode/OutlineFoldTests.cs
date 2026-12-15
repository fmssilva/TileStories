using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine.TestTools;
using TileStories.Tests;

namespace TileStories.Editor.Tests
{
    // The outline's folds (0.6, 0.10) on the real window, by real clicks.
    // What it pins:
    //   - fresh (Open to level Closed): every node one closed line, nothing opens by itself;
    //   - a node opened by a click is kept; an Open to level pick forgets it and opens that deep;
    //   - a node's lone part shows its rows with no foldout repeating the title;
    //   - One section open at a time follows its preference: off, sections open side by side; on, opening one closes the others;
    //   - Start the app has one home, 1.3.2.
    [Category("PoiEditor")]
    public class OutlineFoldTests
    {
        private PoiEditorWindowHost _window;
        private readonly List<string> _titles = new List<string>();
        private readonly List<(string Key, string Title)> _foldouts = new List<(string, string)>();
        private readonly List<string> _inline = new List<string>();
        private bool _oneOpen;
        private int _level;

        private static EditorIndex.Tab App => EditorIndex.Shared.TabOf("app");
        private static EditorIndex.Node Node(string id) => EditorIndex.Shared.Find(id).Node;
        private static string NodeKey(string id) => OutlineFolds.ProbePrefix + id + "#0";
        private static string LevelKey(int level) => ScopeBar.ProbePrefix + "level|" + level + "#0";

        [SetUp]
        public void SetUp()
        {
            (_oneOpen, _level) = (OutlineFolds.OneOpen, OutlineFolds.Level);
            POIEditorToolWindow.OutlineTitleProbe = (title, scope) => _titles.Add(title);
            EditorPartContext.FoldoutProbe = (key, title) => _foldouts.Add((key, title));
            EditorPartContext.InlineProbe = part => _inline.Add(part);
        }

        [TearDown]
        public void TearDown()
        {
            POIEditorToolWindow.OutlineTitleProbe = null;
            EditorPartContext.FoldoutProbe = null;
            EditorPartContext.InlineProbe = null;
            _window?.Close();
            _window = null;
            OutlineFolds.OpenToLevel(App, _level);
            OutlineFolds.OneOpen = _oneOpen;
        }

        private IEnumerator OpenFresh()
        {
            _window = new PoiEditorWindowHost(TestWall.Load(), "_showGlobalMarker");
            _window.SetWindowField("_selectedTab", "app");
            OutlineFolds.OpenToLevel(App, 0);
            yield return Repaint();
        }

        private IEnumerator Repaint()
        {
            yield return _window.WaitForRepaint();
            _titles.Clear();
            _foldouts.Clear();
            _inline.Clear();
            _window.ScreenRects.Clear();
            _window.PaintNow();
        }

        private IEnumerator Click(string probeKey)
        {
            _window.Click(probeKey);
            yield return Repaint();
        }

        private bool Drawn(string id) => _window.ScreenRects.ContainsKey(NodeKey(id));

        [UnityTest]
        public IEnumerator Fresh_EveryNodeOneClosedLine_NothingOpensByItself()
        {
            yield return OpenFresh();
            Assert.AreEqual(0, OutlineFolds.Level, "Open to level: Closed");
            foreach (string number in new[] { "app.profiles", "app.design-system", "app.screens", "app.sound-and-haptics", "app.policy", "app.feedback" })
                Assert.IsTrue(Drawn(number), number + ": one line");
            Assert.IsFalse(Drawn("app.design-system.looks") || Drawn("app.screens.start-and-first-run"), "no sub-node shows: every node closed");
            Assert.IsEmpty(_foldouts, "no part draws: nothing opened by itself");
        }

        [UnityTest]
        public IEnumerator AClickedNodeIsKept_AnOpenToLevelPickForgetsIt_AndOpensThatDeep()
        {
            yield return OpenFresh();
            yield return Click(NodeKey("app.screens"));
            Assert.IsTrue(OutlineFolds.IsNodeOpen(Node("app.screens").Id), "the click opens 1.3");
            Assert.IsTrue(Drawn("app.screens.start-and-first-run"), "its sub-nodes show, each one closed line");
            Assert.IsFalse(Drawn("app.design-system.looks"), "the others stay closed");
            yield return Repaint();
            Assert.IsTrue(Drawn("app.screens.start-and-first-run"), "kept on the next draw");

            yield return Click(LevelKey(1));
            Assert.AreEqual(1, OutlineFolds.Level);
            Assert.IsTrue(Drawn("app.design-system.looks") && Drawn("app.screens.start-and-first-run"), "level 1: every node open");
            Assert.IsEmpty(_foldouts.Where(f => f.Key.Contains("/") && !_inline.Contains(f.Key.Substring(0, f.Key.IndexOf('/')))), "level 1: the framed parts stay closed (nothing inside them draws)");

            yield return Click(NodeKey("app.screens"));
            Assert.IsFalse(Drawn("app.screens.start-and-first-run"), "closing 1.3 by a click is kept over the level");
            yield return Click(LevelKey(0));
            Assert.IsFalse(Drawn("app.screens.start-and-first-run") || Drawn("app.design-system.looks"), "Closed again");
            yield return Click(LevelKey(1));
            Assert.IsTrue(Drawn("app.screens.start-and-first-run"), "the pick forgot the closed 1.3: it opens with its level");
        }

        [UnityTest]
        public IEnumerator ANodesLonePart_ShowsItsRows_WithNoFoldoutRepeatingTheTitle()
        {
            yield return OpenFresh();
            var nodes = App.Nodes.Where(n => Drawn(n.Id)).ToList();
            var node = nodes.FirstOrDefault(n => n.Parts.Count(p => p.Flag != EditorIndex.FlagLab) == 1);
            Assert.IsNotNull(node, "precondition: a top node with one part");
            var part = node.Parts.Single(p => p.Flag != EditorIndex.FlagLab);
            float before = _window.RectOf(NodeKey(node.Id)).yMax;
            int drawnBefore = _window.ScreenRects.Count;
            yield return Click(NodeKey(node.Id));
            Assert.IsTrue(OutlineFolds.IsNodeOpen(node.Id), node.Number + ": the click opens it");
            Assert.Greater(_window.ScreenRects.Count + _foldouts.Count, drawnBefore, node.Number + ": the part's rows show at once under the node");
            Assert.AreEqual(before, _window.RectOf(NodeKey(node.Id)).yMax, 1f, "the node's own line stays put");
            CollectionAssert.Contains(_inline, part.Id, node.Number + ": the lone part drawn inline, no framed foldout repeating the node's title");
            Assert.IsFalse(_foldouts.Any(f => f.Key.Contains("/") && f.Title == node.Name), "no inner foldout repeats it either");
        }

        [UnityTest]
        public IEnumerator OneSectionOpenAtATime_FollowsItsPreference()
        {
            OutlineFolds.OneOpen = false;
            yield return OpenFresh();
            OutlineFolds.OneOpen = false;
            yield return Click(NodeKey("app.profiles"));
            yield return Click(NodeKey("app.screens"));
            Assert.IsTrue(OutlineFolds.IsNodeOpen(Node("app.profiles").Id) && OutlineFolds.IsNodeOpen(Node("app.screens").Id), "Off (the default): both open");

            OutlineFolds.OneOpen = true;
            yield return Click(NodeKey("app.design-system"));
            Assert.IsTrue(OutlineFolds.IsNodeOpen(Node("app.design-system").Id), "On: the one opened");
            Assert.IsFalse(OutlineFolds.IsNodeOpen(Node("app.profiles").Id) || OutlineFolds.IsNodeOpen(Node("app.screens").Id), "On: the others closed");
            Assert.IsTrue(Drawn("app.design-system.looks") && !Drawn("app.screens.start-and-first-run"), "and drawn so");
        }

        [Test]
        public void StartTheApp_HasOneHome_132()
        {
            var homes = EditorIndex.Shared.AllNodes()
                .Where(n => n.Parts.Any(p => p.Flag != EditorIndex.FlagLab && p.Name.StartsWith("Start the app"))
                    || EditorIndex.AllRows(n.Rows).Any(r => r.Flag != EditorIndex.FlagLab && r.Name.StartsWith("Start the app")))
                .Select(n => n.Number).ToList();
            CollectionAssert.AreEqual(new[] { "1.3.2" }, homes, "Start the app is drawn only in 1.3.2 (elsewhere a LAB reference)");
        }
    }
}
