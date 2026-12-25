// App > 1.2.2 Surfaces in the real POI Editor window.
// The index's rows (faces, tones, blur, saturation, top bar max and hold point, Bright light, Shadows; old glass apart); a pick writes its
// cell the screens read, the hold point every look; Demo screen opens its pick (level 1's walls, the top bar shapes). On a copy of the theme.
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
    public class SurfaceEditorNodeTests
    {
        private PoiEditorWindowHost _window;
        private ThemeAsset _copy;
        private readonly List<(string Id, string Family, string Label, string Help, string Value)> _drawn = new();

        [SetUp]
        public void SetUp()
        {
            _copy = Object.Instantiate(AssetDatabase.LoadAssetAtPath<ThemeAsset>(ThemeTableImport.AssetPath));
            SurfaceRows.AssetForTest = _copy;
            _drawn.Clear();
            EditorRowDrawers.DrawnProbe = (id, family, label, help, value) => _drawn.Add((id, family, label, help, value));
            EditorPartContext.SetOpen(SurfaceRows.Part, null, true);
        }

        [TearDown]
        public void TearDown()
        {
            EditorRowDrawers.DrawnProbe = null;
            EditorRowDrawers.PickForTest = null;
            EditorPartContext.SetOpen(SurfaceRows.Part, null, false);
            SurfaceRows.AssetForTest = null;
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

        private static IEnumerable<string> Rows() => SurfaceRows.TokenOf.Keys;

        private (string style, string mode) Cell()
        {
            var table = _copy.ToTable();
            return (table.StyleOf(table.Themes.First()), _copy.DefaultMode);
        }

        private const string BrightRow = "app.design-system.looks.bright-light", ShadowsRow = "app.design-system.looks.shadows";

        [UnityTest]
        public IEnumerator TheNode_DrawsItsRows_FromTheIndex()
        {
            _window = new PoiEditorWindowHost(TestWall.Load(), "_showGlobalMarker");
            _window.SetWindowField("_selectedTab", "app");
            yield return Repaint();
            var node = EditorIndex.Shared.Find(SurfaceRows.Node).Node;
            Assert.AreEqual(("1.2.2", "Level 1 · Surfaces"), (node.Number, node.Name), "Surfaces is 1.2.2, level 1 first after Base (AT-270)");
            var rows = node.RowsOf(SurfaceRows.Part).ToList();
            CollectionAssert.AreEqual(Rows().Append(SurfaceRows.HoldRow).Append(SurfaceRows.HoldShareRow).Append(BrightRow).Append(ShadowsRow)
                .Append(SurfaceRows.DemoRow), rows.Select(r => r.Id),
                "one row per face, tone and glass value, the top bar's max and hold point, Bright light and Shadows, then Demo screen: one place edits level 1");
            foreach (var row in rows.Where(r => r.Id != SurfaceRows.DemoRow))
            {
                var d = _drawn.Single(x => x.Id == row.Id);
                bool slider = SurfaceRows.TokenOf.ContainsKey(row.Id);
                string family = slider ? "number" : row.Id == SurfaceRows.HoldShareRow ? "passive" : "choice";
                Assert.AreEqual((row.Name, row.Help, family), (d.Label, d.Help, d.Family), row.Id + ": the index's name and (i), a slider, a choice or greyed while Auto");
                if (slider) Assert.AreEqual(EditorIndex.CellThemeMode, row.Cell, row.Id + ": one design cell per Theme x Mode");
            }
            CollectionAssert.AreEqual(GlassRows.TokenOf.Keys.OrderBy(k => k), node.RowsOf(SurfaceRows.OldPart).Select(r => r.Id).OrderBy(k => k),
                "the old panels' glass rows stand apart until U6");
            var demo = _drawn.Single(x => x.Id == SurfaceRows.DemoRow);
            Assert.AreEqual("Demo screen", demo.Label, "the demo row is drawn on 1.2.2");
        }

        [UnityTest]
        public IEnumerator DemoScreen_OnePick_OpensThatPage([Values("normal", "interior", "top-bars")] string wall)
        {
            var opened = new List<ComponentGalleryHarness.Page>();
            SurfaceRows.OpenForTest = opened.Add;
            try
            {
                _window = new PoiEditorWindowHost(TestWall.Load(), "_showGlobalMarker");
                _window.SetWindowField("_selectedTab", "app");
                yield return Repaint();
                var others = SurfaceRows.DemoOf.Keys.Where(k => k != wall).ToList();
                foreach (var pick in new[] { wall }.Concat(others).Append(wall))
                {
                    EditorRowDrawers.PickForTest = (row, shown) => row.Id == SurfaceRows.DemoRow ? pick : null;
                    _window.Send(InputEvent());
                    EditorRowDrawers.PickForTest = null;
                    yield return Repaint();
                }
                Assert.AreEqual(SurfaceRows.DemoOf[others.Last()], opened[opened.Count - 2], "the wall picked before opens its demo screen");
                Assert.AreEqual(SurfaceRows.DemoOf[wall], opened.Last(), wall + ": one pick opens that wall's demo screen");
            }
            finally
            {
                SurfaceRows.OpenForTest = null;
            }
        }

        [UnityTest]
        public IEnumerator TheHoldPoint_AutoOrFixed_WritesEveryLook_OneUndoStep()
        {
            _window = new PoiEditorWindowHost(TestWall.Load(), "_showGlobalMarker");
            _window.SetWindowField("_selectedTab", "app");
            yield return Repaint();
            float[] All() => _copy.Styles.SelectMany(s => s.modes.Select(m => SurfaceRows.Own(_copy, s.key, m.key, SurfaceRule.TopHold) ?? -1f)).ToArray();
            CollectionAssert.AreEqual(new[] { 0f, 0f, 0f, 0f }, All(), "precondition: Auto (0) in the 4 looks");
            Assert.AreEqual("passive", _drawn.Single(x => x.Id == SurfaceRows.HoldShareRow).Family, "the share greyed while Auto");

            EditorRowDrawers.PickForTest = (row, shown) => row.Id == SurfaceRows.HoldRow ? SurfaceRows.HoldFixed : null;
            _window.Send(InputEvent());
            EditorRowDrawers.PickForTest = null;
            yield return Repaint();
            foreach (float v in All()) Assert.AreEqual(SurfaceRows.HoldFixedFirst, v, 1e-4f, "Fixed: one share in every look");
            Assert.AreEqual("number", _drawn.Single(x => x.Id == SurfaceRows.HoldShareRow).Family, "the share is a slider now");
            Undo.IncrementCurrentGroup();

            EditorRowDrawers.PickForTest = (row, shown) => row.Id == SurfaceRows.HoldShareRow ? "0.4" : null;
            _window.Send(InputEvent());
            EditorRowDrawers.PickForTest = null;
            foreach (float v in All()) Assert.AreEqual(0.4f, v, 1e-4f, "the slider writes every look");
            var resolver = _copy.ResolverFor(_copy.DefaultMode, new[] { "style-" + Cell().style });
            Assert.IsTrue(resolver.TryNumber(SurfaceRule.TopHold, out float seen) && Mathf.Abs(seen - 0.4f) < 1e-4f, "what every bar resolves is the edit");
            Undo.PerformUndo();
            foreach (float v in All()) Assert.AreEqual(SurfaceRows.HoldFixedFirst, v, 1e-4f, "one Undo step restores every look");
        }

        [UnityTest]
        public IEnumerator OnePick_PerRow_WritesItsCell_AndTheScreensReadIt([ValueSource(nameof(Rows))] string rowId)
        {
            _window = new PoiEditorWindowHost(TestWall.Load(), "_showGlobalMarker");
            _window.SetWindowField("_selectedTab", "app");
            yield return Repaint();
            var (style, mode) = Cell();
            string token = SurfaceRows.TokenOf[rowId];
            float before = SurfaceRows.Own(_copy, style, mode, token).Value;
            var range = EditorIndex.Shared.Find(SurfaceRows.Node).Node.RowsOf(SurfaceRows.Part).Single(r => r.Id == rowId).Range;
            float want = (float)(before > (range.Min + range.Max) / 2 ? range.Min + (range.Max - range.Min) / 4 : range.Max - (range.Max - range.Min) / 4);
            want = (float)(range.Min + System.Math.Round((want - range.Min) / range.Step) * range.Step);
            string other = _copy.ModeKeys.First(m => m != mode);
            float otherBefore = SurfaceRows.Own(_copy, style, other, token).Value;

            EditorRowDrawers.PickForTest = (row, shown) => row.Id == rowId ? want.ToString(CultureInfo.InvariantCulture) : null;
            _window.Send(InputEvent());
            EditorRowDrawers.PickForTest = null;

            Assert.AreEqual(want, SurfaceRows.Own(_copy, style, mode, token).Value, 0.006f, rowId + ": the pick wrote the scope's cell");
            Assert.AreEqual(otherBefore, SurfaceRows.Own(_copy, style, other, token).Value, 1e-4f, rowId + ": the other mode's cell is untouched");
            var resolver = _copy.ResolverFor(mode, new[] { "style-" + style });
            float seen = resolver.TryColour(token, out var c) ? c.a : resolver.TryPixels(token, out float px) ? px : resolver.TryNumber(token, out float n) ? n : -1f;
            Assert.AreEqual(want, seen, 0.006f, rowId + ": what every surface (and the demo screen) resolves is the edit");
            Undo.PerformUndo();
            Assert.AreEqual(before, SurfaceRows.Own(_copy, style, mode, token).Value, 0.006f, rowId + ": one Undo step restores it");
        }
    }
}
