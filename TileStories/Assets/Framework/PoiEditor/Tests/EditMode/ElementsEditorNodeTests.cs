// U-CL KIT-U3: App > 1.2.14 Elements in the real POI Editor window: the level-3 rows (one surface pick per element, disc sizes, group
// colours, the two demos) are the index's; one pick per element row writes its theme cell (its line marks kept) and what the elements
// read; one slider per measure; Demo screen and Disc states demo open their pages. Found by key (1.2.4 from U5).
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.DevTools;
using TileStories.Services;
using TileStories.Tests;

namespace TileStories.Editor.Tests
{
    [Category("PoiEditor")]
    public class ElementsEditorNodeTests
    {
        private PoiEditorWindowHost _window;
        private ThemeAsset _copy;
        private readonly List<(string Id, string Family, string Label, string Help, string Value)> _drawn = new();

        [SetUp]
        public void SetUp()
        {
            _copy = Object.Instantiate(AssetDatabase.LoadAssetAtPath<ThemeAsset>(ThemeTableImport.AssetPath));
            ElementRows.AssetForTest = _copy;
            _drawn.Clear();
            EditorRowDrawers.DrawnProbe = (id, family, label, help, value) => _drawn.Add((id, family, label, help, value));
            EditorPartContext.SetOpen(ElementRows.Part, null, true);
        }

        [TearDown]
        public void TearDown()
        {
            EditorRowDrawers.DrawnProbe = null;
            EditorRowDrawers.PickForTest = null;
            EditorPartContext.SetOpen(ElementRows.Part, null, false);
            ElementRows.AssetForTest = null;
            ElementRows.OpenForTest = null;
            _window?.Close();
            _window = null;
            Object.DestroyImmediate(_copy);
        }

        private IEnumerator Repaint()
        {
            yield return _window.WaitForRepaint();
            _drawn.Clear();
            _window.PaintNow();
        }

        private static Event InputEvent() => new() { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPick" };

        private static IEnumerable<string> PickRows() => ElementRows.PickRows.Select(k => ElementRows.Prefix + k);
        private static IEnumerable<string> MeasureRows() => ElementRows.MeasureOf.Keys;

        private string ThemeOf(string style)
        {
            var table = _copy.ToTable();
            return table.Themes.First(t => table.StyleOf(t) == style);
        }

        private IEnumerator Open(string style)
        {
            _window = new PoiEditorWindowHost(TestWall.Load(), "_showGlobalMarker");
            _window.SetWindowField("_selectedTab", "app");
            _window.SetWindowField("_scope", new ScopeOptions(theme: ThemeOf(style), mode: _copy.DefaultMode));
            yield return Repaint();
        }

        [UnityTest]
        public IEnumerator TheNode_DrawsItsRows_FromTheIndex()
        {
            yield return Open("glass");
            var node = EditorIndex.Shared.Find(ElementRows.Node).Node;
            Assert.AreEqual("1.2.14", node.Number, "Elements is 1.2.14 until the Editor's renumbering");
            var rows = node.RowsOf(ElementRows.Part).ToList();
            var want = PickRows().Concat(MeasureRows()).Concat(ElementRows.Groups.Select(ElementRows.GroupRow)).Append(ElementRows.DemoRow).Append(ElementRows.SheetsRow);
            CollectionAssert.AreEqual(want, rows.Select(r => r.Id), "one row per element pick, the measures, the group colours, then the two demos");
            foreach (var row in rows)
            {
                var d = _drawn.Single(x => x.Id == row.Id);
                Assert.AreEqual((row.Name, row.Help), (d.Label, d.Help), row.Id + ": the index's name and (i)");
            }
            foreach (string id in PickRows()) Assert.AreEqual("choice", _drawn.Single(x => x.Id == id).Family, id + ": a surface pick");
            foreach (string id in MeasureRows()) Assert.AreEqual("number", _drawn.Single(x => x.Id == id).Family, id + ": a slider");
            foreach (string g in ElementRows.Groups)
                StringAssert.StartsWith("#", _drawn.Single(x => x.Id == ElementRows.GroupRow(g)).Value, g + ": the group's colour shown from the theme");
        }

        [UnityTest]
        public IEnumerator OnePick_PerElementRow_WritesItsSurface_KeepsItsLines([ValueSource(nameof(PickRows))] string rowId)
        {
            yield return Open("balloons");
            string style = "balloons", mode = _copy.DefaultMode, token = ElementRows.TokenOf(rowId);
            string before = ElementRows.OwnPick(_copy, style, mode, token);
            Assert.IsNotNull(before, rowId + ": the theme holds the pick");
            string want = ElementRows.SurfaceOf(before) == "sunk" ? "raised n3" : "sunk";
            string other = _copy.ModeKeys.First(m => m != mode);
            string otherBefore = ElementRows.OwnPick(_copy, style, other, token);

            EditorRowDrawers.PickForTest = (row, shown) => row.Id == rowId ? want : null;
            _window.Send(InputEvent());
            EditorRowDrawers.PickForTest = null;

            string now = ElementRows.OwnPick(_copy, style, mode, token);
            Assert.AreEqual(want, ElementRows.SurfaceOf(now), rowId + ": the pick wrote the scope's surface");
            Assert.AreEqual(ElementRows.MarksOf(before), ElementRows.MarksOf(now), rowId + ": its lines kept");
            Assert.AreEqual(otherBefore, ElementRows.OwnPick(_copy, style, other, token), rowId + ": the other mode's cell is untouched");
            var resolver = _copy.ResolverFor(mode, new[] { "style-" + style });
            Assert.IsTrue(resolver.TryPick(token, out string seen), rowId + ": the elements resolve the pick");
            Assert.AreEqual(ElementPick.Parse(now).ToString(), ElementPick.Parse(seen).ToString(), rowId + ": what every element reads is the edit");
            Undo.PerformUndo();
            Assert.AreEqual(before, ElementRows.OwnPick(_copy, style, mode, token), rowId + ": one Undo step restores it");
        }

        [UnityTest]
        public IEnumerator OneSlide_PerMeasureRow_WritesItsCell([ValueSource(nameof(MeasureRows))] string rowId)
        {
            yield return Open("glass");
            string style = "glass", mode = _copy.DefaultMode, token = ElementRows.MeasureOf[rowId];
            float before = SurfaceRows.Own(_copy, style, mode, token).Value;
            var range = EditorIndex.Shared.Find(ElementRows.Node).Node.RowsOf(ElementRows.Part).Single(r => r.Id == rowId).Range;
            float want = (float)(before > (range.Min + range.Max) / 2 ? range.Min + (range.Max - range.Min) / 4 : range.Max - (range.Max - range.Min) / 4);
            want = (float)(range.Min + System.Math.Round((want - range.Min) / range.Step) * range.Step);

            EditorRowDrawers.PickForTest = (row, shown) => row.Id == rowId ? want.ToString(CultureInfo.InvariantCulture) : null;
            _window.Send(InputEvent());
            EditorRowDrawers.PickForTest = null;

            Assert.AreEqual(want, SurfaceRows.Own(_copy, style, mode, token).Value, 0.006f, rowId + ": the slide wrote the scope's cell");
            Undo.PerformUndo();
            Assert.AreEqual(before, SurfaceRows.Own(_copy, style, mode, token).Value, 0.006f, rowId + ": one Undo step restores it");
        }

        [UnityTest]
        public IEnumerator DemoScreen_OnePick_OpensThatWall([Values("normal", "sun", "interior")] string wall)
        {
            var opened = new List<ComponentGalleryHarness.Page>();
            ElementRows.OpenForTest = opened.Add;
            yield return Open("balloons");
            var others = ElementRows.DemoOf.Keys.Where(k => k != wall).ToList();
            foreach (var pick in others.Append(wall))
            {
                EditorRowDrawers.PickForTest = (row, shown) => row.Id == ElementRows.DemoRow ? pick : null;
                _window.Send(InputEvent());
                EditorRowDrawers.PickForTest = null;
                yield return Repaint();
            }
            Assert.AreEqual(ElementRows.DemoOf[others[1]], opened[opened.Count - 2], "the wall picked before opens its demo screen");
            Assert.AreEqual(ElementRows.DemoOf[wall], opened.Last(), wall + ": one pick opens that wall's level-3 demo screen");
        }

        [UnityTest]
        public IEnumerator ElementSheets_OnePick_OpensThatSheet()
        {
            var opened = new List<ComponentGalleryHarness.Page>();
            ElementRows.OpenForTest = opened.Add;
            yield return Open("glass");
            foreach (string pick in new[] { "controls", "disc-states" })
            {
                EditorRowDrawers.PickForTest = (row, shown) => row.Id == ElementRows.SheetsRow ? pick : null;
                _window.Send(InputEvent());
                EditorRowDrawers.PickForTest = null;
                yield return Repaint();
            }
            CollectionAssert.AreEqual(new[] { ComponentGalleryHarness.Page.DemoV12Controls, ComponentGalleryHarness.Page.DemoDiscStates }, opened.TakeLast(2),
                "each pick opens its sheet: the controls page, then the disc states");
        }
    }
}
