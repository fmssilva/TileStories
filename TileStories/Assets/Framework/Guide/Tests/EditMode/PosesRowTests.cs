// Guide > 7.1.1 Who and look > Poses on the real window: the rows, the same-name rule, a pick per column (one Undo step), ▶, 9.7.
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Guide;
using TileStories.Tests;

namespace TileStories.Editor.Tests
{
    // DC-198 on the REAL POI Editor window (PoiEditorWindowHost) and the shipped wall: the stock mascot's 15 poses are drawn in the
    // contract's order, each with its ▶; the shipped wall stores no line (the same-name rule fills them: the model's 12 clips, its head
    // and body bones, its 3 stills) and 9.7 has nothing to say; a column's pick is one Undo step into guide.json mascot.catalog[]; a pick
    // back to the same name drops the line; a mascot left with idle alone warns in 9.7 once per recommended pose, naming what plays
    // instead, as warnings (never a block); ▶ (a real click) plays its pose, greyed outside Play Mode; the preview figure shows the pose's
    // still on a screen.
    [Category("Guide")]
    public class PosesRowTests
    {
        private const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;
        private const string Part = "gt:poses";
        private static readonly string[] Nodes = { "guide.the-mascot", "guide.the-mascot.who-and-look" };

        private PoiEditorWindowHost _window;
        private readonly List<string> _played = new List<string>();

        private IEditorPartHost Host => (IEditorPartHost)typeof(POIEditorToolWindow).GetProperty("HostOfParts", Instance).GetValue(_window.Editor);
        private GuideDocument Guide => _window.Config.guide;

        [SetUp]
        public void SetUp()
        {
            EditorPartContext.SetOpen(Part, null, true);
            MascotPoseRows.CanPlay = () => true;
            MascotPoseRows.Play = p => _played.Add(p);
        }

        [TearDown]
        public void TearDown()
        {
            MascotPoseRows.PickForTest = null;
            MascotPoseRows.RectProbe = null;
            MascotPoseRows.CanPlay = () => Application.isPlaying;
            MascotPoseRows.Play = MascotPoseRows.ShowOnGameView;
            EditorPartContext.SetOpen(Part, null, false);
            foreach (var n in Nodes) OutlineFolds.ForgetNode(n);
            _window?.Close();
            _window = null;
            _played.Clear();
        }

        private IEnumerator Open()
        {
            _window = new PoiEditorWindowHost(TestWall.Load(), "_showGlobalMarker");
            foreach (var n in Nodes) OutlineFolds.SetNodeOpen(n, true);
            _window.SetWindowField("_selectedTab", "guide");
            MascotPoseRows.RectProbe = (pose, rect) => _window.ScreenRects["play " + pose] = GUIUtility.GUIToScreenRect(rect);
            yield return _window.WaitForRepaint();
            _window.PaintNow();
        }

        private void Pick(string pose, string column, string value)
        {
            MascotPoseRows.PickForTest = (p, c) => p == pose && c == column ? value : null;
            _window.Send(new Event { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPick" });
            MascotPoseRows.PickForTest = null;
        }

        private List<MascotPoseSource> Lines => MascotProfile.Entry(Guide.mascot, MascotProfile.Current)?.poses ?? new List<MascotPoseSource>();

        [UnityTest]
        public IEnumerator TheRows_FillThemselves_APickIsOneUndoStep_BackToTheSameNameDropsIt()
        {
            yield return Open();
            CollectionAssert.AreEqual(MascotContract.Poses.Select(p => "play " + p.Name), _window.ScreenRects.Keys.Where(k => k.StartsWith("play ")).ToList(),
                "15 rows in the contract's order, each with its play button");
            CollectionAssert.IsEmpty(Lines, "the shipped wall stores no line: the names match");
            var sources = MascotProfile.Sources(MascotProfile.Current, null, MascotPoseRows.Model(MascotProfile.Current));
            CollectionAssert.AreEquivalent(new[] { "hop", "sit_on" }, MascotContract.Missing(sources.Poses()).Select(p => p.Name),
                "the explorer's model: 12 clips (sit fills sit_edge), its bones fill look; no hop, no sit_on");
            CollectionAssert.IsEmpty(MascotPoseRows.Warnings(Guide), "nothing recommended is missing: 9.7 is ready");

            int undo = _window.UndoStepsLeft;
            Pick("talk", "clip", "wave");
            Assert.AreEqual("wave", Lines.Single(l => l.pose == "talk").clip, "the pick is stored");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");
            Assert.IsTrue(_window.Unsaved);
            yield return _window.PressUndo();
            CollectionAssert.IsEmpty(Lines, "Undo takes it back");
            yield return _window.PressRedo();
            Assert.AreEqual("wave", Lines.Single(l => l.pose == "talk").clip);
            yield return _window.WaitForRepaint();
            Pick("talk", "clip", "");
            CollectionAssert.IsEmpty(Lines, "back to the same name: the line (and the empty entry) is dropped");
            Assert.IsEmpty(Guide.mascot.catalog);
        }

        [UnityTest]
        public IEnumerator OnlyIdle_EveryOtherRowWarns_9_7ListsTheRecommended_AsWarnings_NeverABlock()
        {
            yield return Open();
            foreach (var pose in MascotContract.Poses.Where(p => !p.Required))
            {
                Pick(pose.Name, "clip", MascotPoseSource.None);
                Pick(pose.Name, "picture", MascotPoseSource.None);
                yield return _window.WaitForRepaint();
            }
            var sources = MascotProfile.Sources(MascotProfile.Current, MascotProfile.Entry(Guide.mascot, MascotProfile.Current),
                MascotPoseRows.Model(MascotProfile.Current));
            CollectionAssert.AreEquivalent(new[] { "idle" }, sources.Poses(), "a mascot with idle alone");
            Assert.AreEqual("Missing: it will look instead", MascotPoseRows.State(MascotContract.Find("point"), false));
            Assert.AreEqual("Ready", MascotPoseRows.State(MascotContract.Find("idle"), true));

            var line = PublishChecks.Lines(EditorIndex.Shared, "publish.before-a-build", Host.Documents, PublishChecks.All).Single(l => l.RowId == MascotPoseRows.PosesRow);
            Assert.AreEqual(PublishLine.States.ToLookAt, line.State);
            Assert.AreEqual("warn", line.Severity, "a warning: never blocks the build");
            CollectionAssert.AreEqual(new[]
            {
                "The explorer has no Talk pose: the face grows with the voice",
                "The explorer has no Look pose: it turns (mirrors) toward the thing",
                "The explorer has no Point pose: it will look instead",
                "The explorer has no Walk pose: it slides with the comet",
            }, line.Items);
            StringAssert.DoesNotContain("blocks", ContentTabRows.Summary(line));
        }

        [UnityTest]
        public IEnumerator Play_ARealClick_PlaysItsPose_GreyedOutsidePlayMode_ThePreviewShowsTheStill()
        {
            yield return Open();
            _window.BringIntoView("play point");
            yield return _window.WaitForRepaint();
            _window.Click("play point");
            yield return _window.WaitForRepaint();
            CollectionAssert.AreEqual(new[] { "point" }, _played, "a real click plays point");

            MascotPoseRows.CanPlay = () => false;
            _window.PaintNow();
            _window.Click("play point");
            yield return _window.WaitForRepaint();
            Assert.AreEqual(1, _played.Count, "outside Play Mode it is greyed: nothing plays");

            var root = new VisualElement();
            var figure = MascotPoseRows.Preview(root, "point", 0f);
            Assert.AreEqual("point", figure.Played.Pose);
            Assert.IsTrue(figure.Still.ClassListContains(MascotProfile.StillClass(MascotProfile.Current, "point")), "the point still");
            MascotPoseRows.Preview(root, "walk", 0f);
            Assert.AreEqual(1, root.Query<MascotFigureView>(MascotPoseRows.PreviewName).ToList().Count, "a second play replaces it");
        }
    }
}
