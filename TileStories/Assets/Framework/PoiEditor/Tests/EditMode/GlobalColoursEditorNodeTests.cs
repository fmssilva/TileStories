// U-CL KIT-U5 (AT-269): App > 1.2.1 Base > Global colours in the real POI Editor window: one colour row per group, the accent picked,
// the CTA gold, the gold ink and the four states, each the index's; one real edit per row writes its theme cell (the other mode untouched),
// what the navigation bar and every element read is the edit, and one Undo restores it. Base's and 1.2.6's Demo screen rows open their
// pages. On a copy of the theme.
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

namespace TileStories.Editor.Tests
{
    [Category("PoiEditor")]
    public class GlobalColoursEditorNodeTests
    {
        private PoiEditorWindowHost _window;
        private ThemeAsset _copy;
        private readonly List<(string Id, string Family, string Label, string Help, string Value)> _drawn = new();

        [SetUp]
        public void SetUp()
        {
            _copy = Object.Instantiate(AssetDatabase.LoadAssetAtPath<ThemeAsset>(ThemeTableImport.AssetPath));
            ColourRows.AssetForTest = _copy;
            _drawn.Clear();
            EditorRowDrawers.DrawnProbe = (id, family, label, help, value) => _drawn.Add((id, family, label, help, value));
            EditorPartContext.SetOpen(ColourRows.Part, null, true);
            EditorPartContext.SetOpen("ap:look", null, true);
            EditorPartContext.SetOpen("ap:tpl", null, true);
        }

        [TearDown]
        public void TearDown()
        {
            EditorRowDrawers.DrawnProbe = null;
            EditorRowDrawers.PickForTest = null;
            EditorPartContext.SetOpen(ColourRows.Part, null, false);
            EditorPartContext.SetOpen("ap:look", null, false);
            EditorPartContext.SetOpen("ap:tpl", null, false);
            ColourRows.AssetForTest = null;
            ColourRows.OpenForTest = null;
            ColourRows.AccentForTest = null;
            DesignRows.OpenForTest = null;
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

        private static IEnumerable<string> CellRows() => ColourRows.TokenOf.Keys;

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

        private void Type(string rowId, string hex)
        {
            EditorRowDrawers.PickForTest = (row, shown) => row.Id == rowId ? hex : null;
            _window.Send(InputEvent());
            EditorRowDrawers.PickForTest = null;
        }

        // A colour far from the one shown, so the edit is never a no-op
        private static string Other(Color c) => c.r > 0.5f ? "#102030" : "#E0D0C0";

        [UnityTest]
        public IEnumerator TheGroup_DrawsItsRows_FromTheIndex()
        {
            yield return Open("glass");
            var node = EditorIndex.Shared.Find(ColourRows.Node).Node;
            Assert.AreEqual(("1.2.1", "Base"), (node.Number, node.Name), "Base is 1.2.1 (AT-270)");
            Assert.AreEqual("Global colours", node.Parts.Single(p => p.Id == ColourRows.Part).Name, "the group is named by the index");
            var rows = node.RowsOf(ColourRows.Part).ToList();
            var want = ColourRows.Groups.Select(ColourRows.GroupRow)
                .Concat(new[] { "accent", "accent-colour", "cta-gold", "gold-ink", "status-info", "status-warn", "status-ok", "status-error" }.Select(t => ColourRows.Prefix + t));
            CollectionAssert.AreEqual(want, rows.Select(r => r.Id), "the five groups, the accent and its colour, the CTA gold, the gold ink, the four states");
            foreach (var row in rows)
            {
                var d = _drawn.Single(x => x.Id == row.Id);
                Assert.AreEqual((row.Name, row.Help), (d.Label, d.Help), row.Id + ": the index's name and (i)");
                Assert.AreEqual(EditorIndex.CellThemeMode, row.Cell, row.Id + ": one design cell per Theme x Mode");
                Assert.AreEqual(row.Id == ColourRows.Prefix + "accent" ? "choice" : "colour", d.Family, row.Id + ": a colour (the accent's pick a choice)");
            }
        }

        [UnityTest]
        public IEnumerator OneEdit_PerColourRow_WritesItsCell_TheNavBarAndElementsReadIt([ValueSource(nameof(CellRows))] string rowId, [Values("glass", "balloons")] string style)
        {
            yield return Open(style);
            string mode = _copy.DefaultMode, other = _copy.ModeKeys.First(m => m != mode), token = ColourRows.TokenOf[rowId];
            var before = ColourRows.Seen(_copy, style, mode, token);
            Assert.IsNotNull(before, rowId + ": the theme resolves the colour in " + style);
            var otherBefore = ColourRows.Seen(_copy, style, other, token);
            string hex = Other(before.Value);

            Type(rowId, hex);

            ColorUtility.TryParseHtmlString(hex, out var want);
            var now = ColourRows.Seen(_copy, style, mode, token).Value;
            Assert.AreEqual(ColorUtility.ToHtmlStringRGB(want), ColorUtility.ToHtmlStringRGB(now), rowId + ": what the navigation bar and the elements read is the edit");
            Assert.AreEqual(otherBefore, ColourRows.Seen(_copy, style, other, token), rowId + ": the other mode's cell is untouched");
            string otherStyle = style == "glass" ? "balloons" : "glass";
            Assert.AreNotEqual(ColorUtility.ToHtmlStringRGB(want), ColorUtility.ToHtmlStringRGB(ColourRows.Seen(_copy, otherStyle, mode, token) ?? Color.clear),
                rowId + ": the other style's cell is untouched");
            Undo.PerformUndo();
            Assert.AreEqual(ColorUtility.ToHtmlStringRGB(before.Value), ColorUtility.ToHtmlStringRGB(ColourRows.Seen(_copy, style, mode, token).Value),
                rowId + ": one Undo step restores it");
        }

        [UnityTest]
        public IEnumerator AGroupColour_IsWhatTheNavigationBarsItemWears()
        {
            yield return Open("glass");
            string mode = _copy.DefaultMode;
            Type(ColourRows.GroupRow("media"), "#2468AC");
            var resolver = _copy.ResolverFor(mode, new[] { "style-glass" });
            Assert.IsTrue(resolver.TryColour(ButtonStateRule.FamilyToken("media"), out var seen), "the bar's Media item resolves its group's token");
            Assert.AreEqual("2468AC", ColorUtility.ToHtmlStringRGB(seen), "the bar's Media item and its chosen face wear the edit");
        }

        [UnityTest]
        public IEnumerator TheAccentColour_EditsThePickedAccent_OnlyIt()
        {
            ColourRows.AccentForTest = "cobalt";
            yield return Open("glass");
            string mode = _copy.DefaultMode;
            var set = ColourRows.AccentSet(_copy, "cobalt", "glass", mode);
            var heritage = ColourRows.AccentSet(_copy, "heritage", "glass", mode);
            Assert.IsNotNull(set, "precondition: the theme holds the Cobalt accent");
            string otherBefore = ColorUtility.ToHtmlStringRGB(heritage.colours.Single(t => t.name == ColourRows.Accent).value);
            Assert.AreEqual("#" + ColorUtility.ToHtmlStringRGB(set.colours.Single(t => t.name == ColourRows.Accent).value),
                _drawn.Single(d => d.Id == ColourRows.AccentRow).Value, "the row shows the accent the cell wears");

            Type(ColourRows.AccentRow, "#123456");

            Assert.AreEqual("123456", ColorUtility.ToHtmlStringRGB(set.colours.Single(t => t.name == ColourRows.Accent).value), "Cobalt's accent is the edit");
            var resolver = _copy.ResolverFor(mode, new[] { "style-glass", "accent-cobalt" });
            Assert.IsTrue(resolver.TryColour(ColourRows.Accent, out var seen) && ColorUtility.ToHtmlStringRGB(seen) == "123456", "what the chosen ring reads is the edit");
            Assert.AreEqual(otherBefore, ColorUtility.ToHtmlStringRGB(heritage.colours.Single(t => t.name == ColourRows.Accent).value), "Heritage is untouched");
            Undo.PerformUndo();
            Assert.AreNotEqual("123456", ColorUtility.ToHtmlStringRGB(set.colours.Single(t => t.name == ColourRows.Accent).value), "one Undo step restores it");
        }

        [UnityTest]
        public IEnumerator BaseDemoScreen_OnePick_OpensThatWallsLevel4([Values("normal", "sun", "interior")] string wall)
        {
            var opened = new List<ComponentGalleryHarness.Page>();
            ColourRows.OpenForTest = opened.Add;
            yield return Open("glass");
            // the row shows the last pick (normal at first): pick another one first, so each pick is a change
            string before = wall == "interior" ? "sun" : "interior";
            foreach (string pick in new[] { before, wall })
            {
                EditorRowDrawers.PickForTest = (row, shown) => row.Id == ColourRows.DemoRow ? pick : null;
                _window.Send(InputEvent());
            }
            EditorRowDrawers.PickForTest = null;
            Assert.AreEqual(ColourRows.DemoOf[wall], opened.Last(), wall + ": one pick opens that wall's level-4 demo screen, where the global colours show");
        }

        [UnityTest]
        public IEnumerator PagesDemoScreen_OnePick_OpensThatTemplate([Values("sheet", "full", "list", "form", "ar")] string template)
        {
            var opened = new List<ComponentGalleryHarness.Page>();
            DesignRows.OpenForTest = opened.Add;
            yield return Open("glass");
            var pages = EditorIndex.Shared.Find("app.design-system.templates").Node;
            Assert.AreEqual(("1.2.6", "Level 5 · Pages and templates"), (pages.Number, pages.Name), "Pages and templates is 1.2.6, level 5 (AT-270)");
            string before = template == "ar" ? "form" : "ar";
            foreach (string pick in new[] { before, template })
            {
                EditorRowDrawers.PickForTest = (row, shown) => row.Id == DesignRows.TemplatesDemoRow ? pick : null;
                _window.Send(InputEvent());
            }
            EditorRowDrawers.PickForTest = null;
            Assert.AreEqual(DesignRows.TemplateOf[template], opened.Last(), template + ": one pick opens that page template");
        }
    }
}
