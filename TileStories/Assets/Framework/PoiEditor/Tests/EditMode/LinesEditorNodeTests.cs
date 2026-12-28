// App > 1.2.3 Lines and light and Separators, in the POI Editor.
// One pick per row writes its theme cell the screens read (a light line's glow follows); each Demo screen opens the wall picked.
// Found by key, on a copy of the theme.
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
            EditorPartContext.SetOpen(LineRows.SeparatorsPart, null, true);
        }

        [TearDown]
        public void TearDown()
        {
            EditorRowDrawers.DrawnProbe = null;
            EditorRowDrawers.PickForTest = null;
            EditorPartContext.SetOpen(LineRows.Part, null, false);
            EditorPartContext.SetOpen(LineRows.SeparatorsPart, null, false);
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

        private static IEnumerable<string> Rows() => LineRows.TokenOf.Keys.Concat(LineRows.SeparatorTokenOf.Keys);

        private static IEnumerable<string> Picks() => LineRows.SeparatorPickOf.Keys;

        private static string TokenOf(string rowId) => LineRows.TokenOf.TryGetValue(rowId, out string t) ? t : LineRows.SeparatorTokenOf[rowId];

        private static string PartOf(string rowId) => LineRows.TokenOf.ContainsKey(rowId) ? LineRows.Part : LineRows.SeparatorsPart;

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
            CollectionAssert.AreEqual(LineRows.TokenOf.Keys.Append(EdgesRow).Append(LineRows.DemoRow).Append(LineRows.ReadingLightRow), rows.Select(r => r.Id),
                "one row per level-2 look, Control edges, Demo screen, then the reading light's demo: one place edits level 2");
            Assert.AreEqual("choice", _drawn.Single(x => x.Id == EdgesRow).Family, "Control edges is the style's knob");
            foreach (var row in rows.Where(r => r.Id != LineRows.DemoRow && r.Id != LineRows.ReadingLightRow && r.Id != EdgesRow))
            {
                var d = _drawn.Single(x => x.Id == row.Id);
                Assert.AreEqual((row.Name, row.Help, "number"), (d.Label, d.Help, d.Family), row.Id + ": the index's name and (i), a slider");
                Assert.AreEqual(EditorIndex.CellThemeMode, row.Cell, row.Id + ": one design cell per Theme x Mode");
            }
            Assert.AreEqual("Demo screen", _drawn.Single(x => x.Id == LineRows.DemoRow).Label, "the demo row is drawn on 1.2.3");
        }

        [UnityTest]
        public IEnumerator TheSeparatorsGroup_DrawsItsRows_FromTheIndex_SlidersPicksAndItsDemo()
        {
            yield return Open("balloons");
            var node = EditorIndex.Shared.Find(LineRows.Node).Node;
            var rows = node.RowsOf(LineRows.SeparatorsPart).ToList();
            CollectionAssert.AreEquivalent(LineRows.SeparatorTokenOf.Keys.Concat(LineRows.SeparatorPickOf.Keys).Append(LineRows.SeparatorsDemoRow), rows.Select(r => r.Id),
                "Separators holds every TsDivider strength, size and pick, and its demo: one place edits the five levels");
            Assert.AreEqual(LineRows.SeparatorsDemoRow, rows.Last().Id, "its Demo screen closes the group");
            foreach (var row in rows.Where(r => r.Id != LineRows.SeparatorsDemoRow))
            {
                var d = _drawn.Single(x => x.Id == row.Id);
                string family = LineRows.SeparatorPickOf.ContainsKey(row.Id) ? "choice" : "number";
                Assert.AreEqual((row.Name, row.Help, family), (d.Label, d.Help, d.Family), row.Id + ": the index's name and (i), a " + family);
                Assert.AreEqual(EditorIndex.CellThemeMode, row.Cell, row.Id + ": one design cell per Theme x Mode");
            }
            CollectionAssert.AreEquivalent(TsDivider.Patterns, rows.Single(r => r.Id == LineRows.Prefix + "separator-pattern").Options.Select(o => o.Key), "the pattern pick offers the three patterns");
            CollectionAssert.AreEquivalent(TsDivider.TilesMotions, rows.Single(r => r.Id == LineRows.Prefix + "separator-tiles-motion").Options.Select(o => o.Key), "the tile motions");
            CollectionAssert.AreEquivalent(TsDivider.FlourishMotions, rows.Single(r => r.Id == LineRows.Prefix + "separator-flourish-motion").Options.Select(o => o.Key), "the flourish motions");
            Assert.IsTrue(rows.Single(r => r.Id == LineRows.Prefix + "separator-symbol").Options.All(o => TsIcons.IsSymbol(o.Key)), "the symbol pick offers TsIcons.Symbols names only");
        }

        [UnityTest]
        public IEnumerator OnePick_PerSeparatorChoice_WritesItsCell_AndTheLinesReadIt([ValueSource(nameof(Picks))] string rowId)
        {
            yield return Open("balloons");
            string style = "balloons", mode = _copy.DefaultMode, token = LineRows.SeparatorPickOf[rowId];
            var row = EditorIndex.Shared.Find(LineRows.Node).Node.RowsOf(LineRows.SeparatorsPart).Single(r => r.Id == rowId);
            string before = ElementRows.OwnPick(_copy, style, mode, token);
            Assert.IsNotNull(before, rowId + ": precondition: the look holds the pick");
            string want = row.Options.First(o => o.Key != before).Key;
            string other = _copy.ModeKeys.First(m => m != mode), otherBefore = ElementRows.OwnPick(_copy, style, other, token);

            EditorRowDrawers.PickForTest = (r, shown) => r.Id == rowId ? want : null;
            _window.Send(InputEvent());
            EditorRowDrawers.PickForTest = null;

            Assert.AreEqual(want, ElementRows.OwnPick(_copy, style, mode, token), rowId + ": the pick wrote the scope's cell");
            Assert.AreEqual(otherBefore, ElementRows.OwnPick(_copy, style, other, token), rowId + ": the other mode's cell is untouched");
            Assert.IsTrue(_copy.ResolverFor(mode, new[] { "style-" + style }).TryPick(token, out string seen) && seen == want, rowId + ": what every line resolves is the edit");
            Undo.PerformUndo();
            Assert.AreEqual(before, ElementRows.OwnPick(_copy, style, mode, token), rowId + ": one Undo step restores it");
        }

        [UnityTest]
        public IEnumerator SeparatorsDemo_OnePick_OpensThatWall([Values("normal", "interior")] string wall)
        {
            var opened = new List<ComponentGalleryHarness.Page>();
            LineRows.OpenForTest = opened.Add;
            yield return Open("balloons");
            foreach (var pick in LineRows.SeparatorsDemoOf.Keys.Where(k => k != wall).Append(wall))
            {
                EditorRowDrawers.PickForTest = (row, shown) => row.Id == LineRows.SeparatorsDemoRow ? pick : null;
                _window.Send(InputEvent());
                EditorRowDrawers.PickForTest = null;
                yield return Repaint();
            }
            Assert.AreEqual(LineRows.SeparatorsDemoOf[wall], opened.Last(), wall + ": one pick opens the separators demo page");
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
        public IEnumerator DividerLight_TheHairsStrength_TheGlowFollowsInProportion([Values(LineRows.LightRow, LineRows.FineRow)] string rowId)
        {
            yield return Open("glass");
            string style = "glass", mode = _copy.DefaultMode;
            string inkToken = rowId == LineRows.FineRow ? TsDivider.FineInk : TsDivider.LightInk, glowToken = rowId == LineRows.FineRow ? TsDivider.FineGlow : TsDivider.LightGlow;
            float ink = SurfaceRows.Own(_copy, style, mode, inkToken).Value, glow = SurfaceRows.Own(_copy, style, mode, glowToken).Value;
            Assume.That(ink, Is.GreaterThan(0.1f), "precondition: the hair shows");
            float want = Mathf.Round(ink * 50f) / 100f;
            EditorRowDrawers.PickForTest = (row, shown) => row.Id == rowId ? want.ToString(CultureInfo.InvariantCulture) : null;
            _window.Send(InputEvent());
            EditorRowDrawers.PickForTest = null;
            Assert.AreEqual(want, SurfaceRows.Own(_copy, style, mode, inkToken).Value, 0.006f, "the row sets the hair");
            Assert.AreEqual(glow * want / ink, SurfaceRows.Own(_copy, style, mode, glowToken).Value, 0.011f, "the glow follows in proportion: one strength");
            Undo.PerformUndo();
            Assert.AreEqual(ink, SurfaceRows.Own(_copy, style, mode, inkToken).Value, 0.006f, "one Undo step restores the hair");
            Assert.AreEqual(glow, SurfaceRows.Own(_copy, style, mode, glowToken).Value, 0.006f, "and the glow");
        }

        [UnityTest]
        public IEnumerator OnePick_PerRow_WritesItsCell_AndTheScreensReadIt([ValueSource(nameof(Rows))] string rowId)
        {
            yield return Open("balloons");
            string style = "balloons", mode = _copy.DefaultMode;
            string token = TokenOf(rowId);
            float before = SurfaceRows.Own(_copy, style, mode, token).Value;
            var range = EditorIndex.Shared.Find(LineRows.Node).Node.RowsOf(PartOf(rowId)).Single(r => r.Id == rowId).Range;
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
