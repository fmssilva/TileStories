// App > 1.2.3 Lines and light, in the real POI Editor.
// Its rows (outlines, light line, disc light, glows, divider and its light form, brush, control edges) are the index's; one pick per row writes
// its theme cell the screens read (the light divider's glow follows); Demo screen opens the wall picked. Found by key, on a copy of the theme.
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
    public class LinesEditorNodeTests
    {
        private PoiEditorWindowHost _window;
        private ThemeAsset _copy;
        private readonly List<(string Id, string Family, string Label, string Help, string Value)> _drawn = new();

        [SetUp]
        public void SetUp()
        {
            _copy = Object.Instantiate(AssetDatabase.LoadAssetAtPath<ThemeAsset>(ThemeTableImport.AssetPath));
            LineRows.AssetForTest = _copy;
            _drawn.Clear();
            EditorRowDrawers.DrawnProbe = (id, family, label, help, value) => _drawn.Add((id, family, label, help, value));
            EditorPartContext.SetOpen(LineRows.Part, null, true);
        }

        [TearDown]
        public void TearDown()
        {
            EditorRowDrawers.DrawnProbe = null;
            EditorRowDrawers.PickForTest = null;
            EditorPartContext.SetOpen(LineRows.Part, null, false);
            LineRows.AssetForTest = null;
            LineRows.OpenForTest = null;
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

        private static IEnumerable<string> Rows() => LineRows.TokenOf.Keys;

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

        private static float Seen(ThemeAsset asset, string style, string mode, string token)
        {
            var resolver = asset.ResolverFor(mode, new[] { "style-" + style });
            if (resolver.TryColour(token, out var c)) return c.a;
            if (resolver.TryPixels(token, out float px)) return px;
            if (resolver.TryNumber(token, out float n)) return n;
            return resolver.TryShadow(token, out var shadow) && shadow.layers?.Count > 0 ? shadow.layers[^1].colour.a : -1f;
        }

        private const string EdgesRow = "app.design-system.looks.control-edges";

        [UnityTest]
        public IEnumerator TheNode_DrawsItsRows_FromTheIndex()
        {
            yield return Open("balloons");
            var node = EditorIndex.Shared.Find(LineRows.Node).Node;
            Assert.AreEqual(("1.2.3", "Level 2 · Lines and light"), (node.Number, node.Name), "Lines and light is 1.2.3, level 2 (AT-270)");
            var rows = node.RowsOf(LineRows.Part).ToList();
            CollectionAssert.AreEqual(Rows().Append(EdgesRow).Append(LineRows.DemoRow), rows.Select(r => r.Id),
                "one row per level-2 look, Control edges, then Demo screen: one place edits level 2");
            Assert.AreEqual("choice", _drawn.Single(x => x.Id == EdgesRow).Family, "Control edges is the style's knob");
            foreach (var row in rows.Where(r => r.Id != LineRows.DemoRow && r.Id != EdgesRow))
            {
                var d = _drawn.Single(x => x.Id == row.Id);
                Assert.AreEqual((row.Name, row.Help, "number"), (d.Label, d.Help, d.Family), row.Id + ": the index's name and (i), a slider");
                Assert.AreEqual(EditorIndex.CellThemeMode, row.Cell, row.Id + ": one design cell per Theme x Mode");
            }
            Assert.AreEqual("Demo screen", _drawn.Single(x => x.Id == LineRows.DemoRow).Label, "the demo row is drawn on 1.2.3");
        }

        [UnityTest]
        public IEnumerator Premium_HasNoBrush_ItsRowSaysSo()
        {
            yield return Open("glass");
            var brush = _drawn.Single(x => x.Id == LineRows.Prefix + "brush");
            Assert.AreNotEqual("number", brush.Family, "Premium has no brush cell: the row is passive, not a slider");
            Assert.AreEqual("number", _drawn.Single(x => x.Id == LineRows.Prefix + "outline-normal").Family, "precondition: Premium's outline is a slider");
        }

        [UnityTest]
        public IEnumerator DemoScreen_OnePick_OpensThatWall([Values("normal", "interior")] string wall)
        {
            var opened = new List<ComponentGalleryHarness.Page>();
            LineRows.OpenForTest = opened.Add;
            yield return Open("balloons");
            var others = LineRows.DemoOf.Keys.Where(k => k != wall).ToList();
            foreach (var pick in new[] { wall }.Concat(others).Append(wall))
            {
                EditorRowDrawers.PickForTest = (row, shown) => row.Id == LineRows.DemoRow ? pick : null;
                _window.Send(InputEvent());
                EditorRowDrawers.PickForTest = null;
                yield return Repaint();
            }
            Assert.AreEqual(LineRows.DemoOf[others.Last()], opened[opened.Count - 2], "the wall picked before opens its demo screen");
            Assert.AreEqual(LineRows.DemoOf[wall], opened.Last(), wall + ": one pick opens that wall's level-2 demo screen");
        }

        [UnityTest]
        public IEnumerator DividerLight_TheHairsStrength_TheGlowFollowsInProportion()
        {
            yield return Open("glass");
            string style = "glass", mode = _copy.DefaultMode, rowId = LineRows.Prefix + "divider-light";
            float ink = SurfaceRows.Own(_copy, style, mode, TsDivider.LightInk).Value, glow = SurfaceRows.Own(_copy, style, mode, TsDivider.LightGlow).Value;
            Assume.That(ink, Is.GreaterThan(0.1f), "precondition: the hair shows");
            float want = Mathf.Round(ink * 50f) / 100f;
            EditorRowDrawers.PickForTest = (row, shown) => row.Id == rowId ? want.ToString(CultureInfo.InvariantCulture) : null;
            _window.Send(InputEvent());
            EditorRowDrawers.PickForTest = null;
            Assert.AreEqual(want, SurfaceRows.Own(_copy, style, mode, TsDivider.LightInk).Value, 0.006f, "the row sets the hair");
            Assert.AreEqual(glow * want / ink, SurfaceRows.Own(_copy, style, mode, TsDivider.LightGlow).Value, 0.011f, "the glow follows in proportion: one strength");
            Undo.PerformUndo();
            Assert.AreEqual(ink, SurfaceRows.Own(_copy, style, mode, TsDivider.LightInk).Value, 0.006f, "one Undo step restores the hair");
            Assert.AreEqual(glow, SurfaceRows.Own(_copy, style, mode, TsDivider.LightGlow).Value, 0.006f, "and the glow");
        }

        [UnityTest]
        public IEnumerator OnePick_PerRow_WritesItsCell_AndTheScreensReadIt([ValueSource(nameof(Rows))] string rowId)
        {
            yield return Open("balloons");
            string style = "balloons", mode = _copy.DefaultMode;
            string token = LineRows.TokenOf[rowId];
            float before = SurfaceRows.Own(_copy, style, mode, token).Value;
            var range = EditorIndex.Shared.Find(LineRows.Node).Node.RowsOf(LineRows.Part).Single(r => r.Id == rowId).Range;
            float want = (float)(before > (range.Min + range.Max) / 2 ? range.Min + (range.Max - range.Min) / 4 : range.Max - (range.Max - range.Min) / 4);
            want = (float)(range.Min + System.Math.Round((want - range.Min) / range.Step) * range.Step);
            string other = _copy.ModeKeys.First(m => m != mode);
            float otherBefore = SurfaceRows.Own(_copy, style, other, token).Value;

            EditorRowDrawers.PickForTest = (row, shown) => row.Id == rowId ? want.ToString(CultureInfo.InvariantCulture) : null;
            _window.Send(InputEvent());
            EditorRowDrawers.PickForTest = null;

            Assert.AreEqual(want, SurfaceRows.Own(_copy, style, mode, token).Value, 0.006f, rowId + ": the pick wrote the scope's cell");
            Assert.AreEqual(otherBefore, SurfaceRows.Own(_copy, style, other, token).Value, 1e-4f, rowId + ": the other mode's cell is untouched");
            Assert.AreEqual(want, Seen(_copy, style, mode, token), 0.006f, rowId + ": what every surface (and the demo screen) resolves is the edit");
            Undo.PerformUndo();
            Assert.AreEqual(before, SurfaceRows.Own(_copy, style, mode, token).Value, 0.006f, rowId + ": one Undo step restores it");
        }
    }
}
