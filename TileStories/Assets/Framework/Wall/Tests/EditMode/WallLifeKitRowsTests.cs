// App 1.2.7 Wall life kit rows on the real POI Editor window.
// On a copy of the theme: the index's rows, one real test per button. A token row writes its one value in the theme's shared set (the four looks), one Undo step; Motion, Play an effect and Option sheet reach the stage only in Play.
// A press is EditorRowDrawers.PickForTest, Play is WorldRows.PlayingForTest, the stage is WallLifeKitRows' MotionForTest, PlayForTest, OptionsForTest and CloseForTest.
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.DevTools;
using TileStories.Services;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class WallLifeKitRowsTests
    {
        private PoiEditorWindowHost _window;
        private ThemeAsset _copy;
        private readonly List<(string Id, string Family, string Label, string Help, string Value)> _drawn = new();
        private readonly List<string> _motion = new(), _played = new();
        private int _sheets, _closed;

        private static EditorIndex.Node Node => EditorIndex.Shared.Find(WallLifeKitRows.Node).Node;
        private static List<EditorIndex.Row> Groups => Node.RowsOf(WallLifeKitRows.Part).Where(r => r.Kind == EditorIndex.KindGroup).ToList();
        private static List<EditorIndex.Row> TokenRows => Groups.SelectMany(g => g.Rows).ToList();

        [SetUp]
        public void SetUp()
        {
            _copy = Object.Instantiate(AssetDatabase.LoadAssetAtPath<ThemeAsset>(ThemeTableImport.AssetPath));
            WallLifeKitRows.AssetForTest = _copy;
            _drawn.Clear();
            _motion.Clear();
            _played.Clear();
            _sheets = 0;
            _closed = 0;
            EditorRowDrawers.DrawnProbe = (id, family, label, help, value) => _drawn.Add((id, family, label, help, value));
            WallLifeKitRows.MotionForTest = _motion.Add;
            WallLifeKitRows.PlayForTest = _played.Add;
            WallLifeKitRows.OptionsForTest = () => _sheets++;
            WallLifeKitRows.CloseForTest = () => _closed++;
            EditorPartContext.SetOpen(WallLifeKitRows.Part, null, true);
            foreach (var g in Groups) EditorPartContext.SetOpen(WallLifeKitRows.Part, g.Id, true);
            OutlineFolds.SetNodeOpen(WallLifeKitRows.Node, true);
        }

        [TearDown]
        public void TearDown()
        {
            EditorRowDrawers.DrawnProbe = null;
            EditorRowDrawers.PickForTest = null;
            WorldRows.PlayingForTest = null;
            WallLifeKitRows.AssetForTest = null;
            WallLifeKitRows.MotionForTest = null;
            WallLifeKitRows.PlayForTest = null;
            WallLifeKitRows.OptionsForTest = null;
            WallLifeKitRows.CloseForTest = null;
            foreach (var g in Groups) EditorPartContext.SetOpen(WallLifeKitRows.Part, g.Id, false);
            EditorPartContext.SetOpen(WallLifeKitRows.Part, null, false);
            OutlineFolds.ForgetNode(WallLifeKitRows.Node);
            _window?.Close();
            _window = null;
            Object.DestroyImmediate(_copy);
        }

        private IEnumerator Open(bool playing)
        {
            WorldRows.PlayingForTest = () => playing;
            _window = new PoiEditorWindowHost(TestWall.Load(), "_showGlobalMarker");
            _window.SetWindowField("_selectedTab", "app");
            yield return Repaint();
        }

        private IEnumerator Repaint()
        {
            yield return _window.WaitForRepaint();
            _drawn.Clear();
            _window.PaintNow();
        }

        private IEnumerator Pick(string rowId, string value)
        {
            EditorRowDrawers.PickForTest = (row, shown) => row.Id == rowId ? value ?? shown : null;
            _window.Send(new Event { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPick" });
            EditorRowDrawers.PickForTest = null;
            yield return Repaint();
        }

        private float Number(string token) => _copy.Shared.numbers.Single(t => t.name == token).value;
        private Color Colour(string token) => _copy.Shared.colours.Single(t => t.name == token).value;
        private (string Id, string Family, string Label, string Help, string Value) Drawn(string id, string family = null) =>
            _drawn.Single(d => d.Id == id && (family == null || d.Family == family));

        [UnityTest]
        public IEnumerator TheRows_FromTheIndex_OneSharedTokenEach_TheStageGreyedOutOfPlay()
        {
            yield return Open(false);
            Assert.AreEqual(("1.2.7", 6), (Node.Number, Groups.Count), "1.2.7 Effects and motion, six groups");
            int life = _copy.Shared.colours.Count(t => t.name.StartsWith(LifeLook.Prefix)) + _copy.Shared.numbers.Count(t => t.name.StartsWith(LifeLook.Prefix));
            Assert.AreEqual(life, TokenRows.Count, "one row per --ts-mat-life-* token");
            foreach (var row in TokenRows)
            {
                string token = WallLifeKitRows.TokenOf(row.Id);
                int colours = _copy.Shared.colours.Count(t => t.name == token), numbers = _copy.Shared.numbers.Count(t => t.name == token);
                Assert.AreEqual(1, colours + numbers, token + ": once, in the theme's shared set");
                var d = Drawn(row.Id);
                Assert.AreEqual((row.Name, row.Help, colours == 1 ? "colour" : "number"), (d.Label, d.Help, d.Family), row.Id);
                Assert.AreEqual(EditorIndex.CellNone, row.Cell, row.Id + ": one value in the four looks");
            }
            Assert.AreEqual(("passive", WorldRows.PlayFirst), (Drawn(WallLifeKitRows.MotionRow).Family, Drawn(WallLifeKitRows.MotionRow).Value), "Motion waits for Play");
            Assert.AreEqual(("press", WorldRows.PlayFirst), (Drawn(WallLifeKitRows.PlayRow, "press").Family, Drawn(WallLifeKitRows.PlayRow, "press").Value), "▶ greyed out of Play");
            Assert.AreEqual(("press", WorldRows.PlayFirst), (Drawn(WallLifeKitRows.OptionsRow).Family, Drawn(WallLifeKitRows.OptionsRow).Value));
            yield return Pick(WallLifeKitRows.PlayRow, null);
            yield return Pick(WallLifeKitRows.OptionsRow, null);
            yield return Pick(WallLifeKitRows.CloseRow, null);
            Assert.AreEqual((0, 0, 0), (_played.Count, _sheets, _closed), "out of Play the buttons do nothing");
        }

        [UnityTest]
        public IEnumerator ANumberRow_WritesItsSharedValue_OneUndoStep()
        {
            yield return Open(false);
            const string row = WallLifeKitRows.Prefix + "light.halo-cm", token = LifeLook.Prefix + "halo-cm";
            float before = Number(token);
            Undo.IncrementCurrentGroup();
            yield return Pick(row, "6.5");
            Assert.AreEqual(6.5f, Number(token), 1e-4f, "the one value the four looks read");
            Assert.AreEqual("6.5", Drawn(row).Value, "the row shows it");
            Undo.PerformUndo();
            Assert.AreEqual(before, Number(token), 1e-4f, "one Undo step");
        }

        [UnityTest]
        public IEnumerator AColourRow_WritesItsSharedColour_OneUndoStep()
        {
            yield return Open(false);
            const string row = WallLifeKitRows.Prefix + "light.light", token = LifeLook.Prefix + "light";
            var before = Colour(token);
            Assert.AreEqual("FFB347", ColorUtility.ToHtmlStringRGB(before), "precondition: lamp amber, the developer's default (30 Dec)");
            Undo.IncrementCurrentGroup();
            yield return Pick(row, "#FFD27A");
            Assert.AreEqual("FFD27A", ColorUtility.ToHtmlStringRGB(Colour(token)));
            Undo.PerformUndo();
            Assert.AreEqual(before, Colour(token), "one Undo step");
        }

        [UnityTest]
        public IEnumerator Motion_InPlay_APick_GoesToTheStage()
        {
            yield return Open(true);
            Assert.AreEqual("choice", Drawn(WallLifeKitRows.MotionRow).Family);
            yield return Pick(WallLifeKitRows.MotionRow, "reduced");
            yield return Pick(WallLifeKitRows.MotionRow, "calm");
            CollectionAssert.AreEqual(new[] { "reduced", "calm" }, _motion, "each pick sets the stage's motion");
            Assert.AreEqual("calm", Drawn(WallLifeKitRows.MotionRow).Value, "the row shows the pick");
        }

        [UnityTest]
        public IEnumerator PlayAnEffect_InPlay_ThePressPlaysThePickedUse_APickPlaysIt()
        {
            yield return Open(true);
            var play = Drawn(WallLifeKitRows.PlayRow, "press");
            StringAssert.StartsWith(WallLifeKitRows.PlayWords, play.Value, "the ▶ is live in Play");
            string shown = Drawn(WallLifeKitRows.PlayRow, "choice").Value;
            yield return Pick(WallLifeKitRows.PlayRow, null);
            CollectionAssert.AreEqual(new[] { shown }, _played, "the ▶ plays the shown use");
            yield return Pick(WallLifeKitRows.PlayRow, "kit_r4");
            CollectionAssert.AreEqual(new[] { shown, "kit_r4" }, _played, "a pick plays it at once");
            var fixture = JsonUtility.FromJson<WallLifeKitDemo.Fixture>(System.IO.File.ReadAllText(WallLifeKitDemo.FixturePath));
            CollectionAssert.AreEqual(fixture.uses.Select(u => u.use.id), Node.RowsOf(WallLifeKitRows.Part).Single(r => r.Id == WallLifeKitRows.PlayRow).Options.Select(o => o.Key),
                "the options are the fixture's uses, in its order");
        }

        [UnityTest]
        public IEnumerator OptionSheet_InPlay_ThePressPrintsOneSheet()
        {
            yield return Open(true);
            StringAssert.StartsWith(WallLifeKitRows.OptionsWords, Drawn(WallLifeKitRows.OptionsRow).Value);
            string before = EditorJsonUtility.ToJson(_copy);
            yield return Pick(WallLifeKitRows.OptionsRow, null);
            Assert.AreEqual(1, _sheets, "one press, one sheet");
            Assert.AreEqual(before, EditorJsonUtility.ToJson(_copy), "the press never changes a value");
        }

        [UnityTest]
        public IEnumerator CloseStage_InPlay_ThePressClosesTheStage_TheEditorStaysOnItsRowAndScroll()
        {
            yield return Open(true);
            StringAssert.StartsWith(WallLifeKitRows.CloseWords, Drawn(WallLifeKitRows.CloseRow).Value, "the close is live in Play");
            var scroll = typeof(POIEditorToolWindow).GetField("_scrollPos", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            _window.SetWindowField("_scrollPos", new Vector2(0, 240));
            yield return Pick(WallLifeKitRows.PlayRow, "kit_r9_zone");
            yield return Pick(WallLifeKitRows.CloseRow, null);
            Assert.AreEqual(1, _closed, "one press, the stage closes once");
            Assert.AreEqual(new Vector2(0, 240), (Vector2)scroll.GetValue(_window.Editor), "the Editor stays where it was scrolled");
            Assert.IsNotEmpty(_drawn.Where(d => d.Id == WallLifeKitRows.CloseRow), "and on its row");
        }
    }
}
