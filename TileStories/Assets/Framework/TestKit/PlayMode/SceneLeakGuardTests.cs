using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine.TestTools;
using TileStories.Wall;

namespace TileStories.Tests
{
    // The leak guard on its own and its planted case on the real wall.
    // The leak guard of a shared wall scene (SceneLeakGuard): its diff on its own, and the planted case on the real wall -- a test that
    // leaves a selection is reported by name of what it left, the card it opened with it.
    [Category("TestKit")]
    public class SceneLeakGuardTests
    {
        // A changed line is named with both values; a config member by its name only; equal readings give nothing
        [Test]
        public void TheDiff_NamesEachChangedLine_AndOnlyThose()
        {
            var was = new SceneLeakGuard();
            was.Readings["selection"] = "none";
            was.Readings["config.lod_settings"] = "{\"enabled\":false}";
            was.Readings["zoom"] = "1.000";
            var now = new SceneLeakGuard();
            now.Readings["selection"] = "lamp";
            now.Readings["config.lod_settings"] = "{\"enabled\":true}";
            now.Readings["zoom"] = "1.000";
            CollectionAssert.AreEqual(new[] { "config.lod_settings changed", "selection: lamp (was none)" }, SceneLeakGuard.Diff(was, now));
            Assert.IsEmpty(SceneLeakGuard.Diff(was, was));
        }
    }

    [Category("TestKit")]
    public class SceneLeakGuardSceneTests : SearchSceneFixture
    {
        // The planted leak: a selection made and never cleared shows in the guard's lines (the reset then clears it for the next test)
        [UnityTest]
        public IEnumerator ASelectionLeftBehind_IsReported_WithTheCardItOpened()
        {
            Assert.IsEmpty(LeakLinesNow(), "precondition: the wall is as it was after its load");
            SelectionEventBus.Select("lamp");
            yield return CardTestInput.UntilSettled(Card.Sheet);
            var lines = LeakLinesNow();
            Assert.IsTrue(lines.Any(l => l.StartsWith("selection: lamp (was none)")), "the selection is reported: " + string.Join("; ", lines));
            Assert.IsTrue(lines.Any(l => l.StartsWith("card: open on lamp")), "and the card it opened: " + string.Join("; ", lines));
        }

        // The planted search: a query left in the bar shows in the guard's lines (it keeps a result set on the markers)
        [UnityTest]
        public IEnumerator AQueryLeftBehind_IsReported()
        {
            Assert.IsEmpty(LeakLinesNow(), "precondition: the wall is as it was after its load");
            Host.SetQuery("lamp");
            yield return null;
            var lines = LeakLinesNow();
            Assert.IsTrue(lines.Any(l => l.StartsWith("search: query 'lamp'")), "the query is reported: " + string.Join("; ", lines));
        }
    }
}
