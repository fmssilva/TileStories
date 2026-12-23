// 1.2.8 Place states and At once on the real window.
// 1.2.8 › Place states and At once on the real window: read-only, from the rules; ▶ greyed until Play. In Play the ▶ shows the next state on the running wall (WorldStatesDemo; its print is WorldLayerHoldSceneTests').
// A press is EditorRowDrawers.PickForTest, as every row test; Play is WorldRows.PlayingForTest.
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Services;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class WorldContainerEditorTests
    {
        private const string Node = "app.design-system.in-the-world", Part = "ap:world";
        private readonly List<(string id, string family, string label, string help, string value)> _drawn = new();
        private PoiEditorWindowHost _window;
        private int _played;

        [SetUp]
        public void SetUp()
        {
            _drawn.Clear();
            _played = 0;
            EditorRowDrawers.DrawnProbe = (id, family, label, help, value) => _drawn.Add((id, family, label, help, value));
            EditorPartContext.SetOpen(Part, null, true);
            WorldRows.PlayForTest = () => { _played++; return PlaceState.OnTap; };
        }

        [TearDown]
        public void TearDown()
        {
            EditorRowDrawers.DrawnProbe = null;
            EditorRowDrawers.PickForTest = null;
            WorldRows.PlayingForTest = null;
            WorldRows.PlayForTest = null;
            EditorPartContext.SetOpen(Part, null, false);
            OutlineFolds.ForgetNode(Node);
            _window?.Close();
            _window = null;
        }

        private IEnumerator Open()
        {
            _window = new PoiEditorWindowHost(TestWall.Load(), "_showGlobalMarker");
            OutlineFolds.SetNodeOpen(Node, true);
            _window.SetWindowField("_selectedTab", "app");
            yield return Repaint();
        }

        private IEnumerator Repaint()
        {
            yield return _window.WaitForRepaint();
            _drawn.Clear();
            _window.PaintNow();
        }

        private void Press(string rowId)
        {
            EditorRowDrawers.PickForTest = (row, shown) => row.Id == rowId ? shown : null;
            _window.Send(new Event { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPick" });
            EditorRowDrawers.PickForTest = null;
        }

        [UnityTest]
        public IEnumerator PlaceStatesAndAtOnce_ReadOnlyFromTheRules_ThePlayButtonGreyedUntilPlay()
        {
            yield return Open();
            var states = _drawn.FirstOrDefault(d => d.id == WorldRows.StatesRow);
            Assert.AreEqual("press", states.family, "1.2.8 › Place states draws with its ▶");
            Assert.AreEqual(WorldRows.PlayFirst, states.value, "out of Play: Press Play first");
            var atOnce = _drawn.FirstOrDefault(d => d.id == WorldRows.AtOnceRow);
            Assert.AreEqual("passive", atOnce.family, "At once is read only");
            StringAssert.Contains("Snap 1", atOnce.value);
            StringAssert.Contains("Float 3", atOnce.value);
            Assert.AreEqual(WorldRows.AtOnce(), atOnce.value, "the rule's caps");
            foreach (var s in PlaceGroupRule.States)
                StringAssert.Contains("Identity ", WorldRows.StateLine(s), "each state's line names its children");
            StringAssert.Contains("the wall inert", WorldRows.StateLine(PlaceState.Handling));

            Press(WorldRows.StatesRow);
            Assert.AreEqual(0, _played, "greyed: the press does nothing out of Play");

            WorldRows.PlayingForTest = () => true;
            yield return Repaint();
            Assert.AreEqual(WorldRows.PlayWords, _drawn.First(d => d.id == WorldRows.StatesRow).value, "in Play: the next state");
            Press(WorldRows.StatesRow);
            Assert.AreEqual(1, _played, "in Play the ▶ shows the next state, once a press");
        }

        [UnityTest]
        public IEnumerator PlacingHints_CelebrateAgain_ReadOnlySoft()
        {
            yield return Open();
            var again = _drawn.FirstOrDefault(d => d.id == WorldRows.AgainRow);
            Assert.AreEqual("passive", again.family, "1.2.8 › Placing hints › Celebrate again is read only");
            StringAssert.Contains("Celebrate again", again.label);
            Assert.AreEqual("Soft", again.value, "from the rule: a later snap's party");
            Assert.AreEqual(SnapParty.Soft.ToString(), WorldRows.Again());
        }
    }
}
