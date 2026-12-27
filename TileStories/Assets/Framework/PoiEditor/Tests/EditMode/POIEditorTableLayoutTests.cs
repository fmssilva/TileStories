using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

namespace TileStories.Tests
{
    // Table layout gaps in the marker, badge and outline tables.
    // The two shared gap constants exist, the old per-table magic gaps are gone, and both renderers
    // put the between-groups spacer at every group boundary in header and rows (Color and Search Keywords once collided).
    [Category("PoiEditor")]
    public class POIEditorTableLayoutTests
    {
        private static Type WindowType => typeof(TileStories.Editor.POIEditorToolWindow);

        private static FieldInfo ReflectField(string fieldName)
        {
            return WindowType.GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Static);
        }

        private static float ReflectGapConstant(string fieldName)
        {
            var fi = ReflectField(fieldName);
            Assert.IsNotNull(fi, $"Expected private static const '{fieldName}' on POIEditorToolWindow");
            return (float)fi.GetValue(null);
        }

        private static string ReadSource(string assetsRelativePath)
        {
            return File.ReadAllText(Path.Combine(Application.dataPath, assetsRelativePath));
        }

        private static int CountOccurrences(string source, string sub)
        {
            if (string.IsNullOrEmpty(sub)) return 0;
            int count = 0;
            int pos = 0;
            while ((pos = source.IndexOf(sub, pos, StringComparison.Ordinal)) >= 0)
            {
                count++;
                pos += sub.Length;
            }
            return count;
        }

        [Test]
        public void Gap_Constants_ExistAndPositive()
        {
            Assert.That(ReflectGapConstant("TableGapBetweenGroups"), Is.GreaterThan(0f),
                "Between-groups gap must be a positive, visible spacer");
            Assert.That(ReflectGapConstant("TableGapWithinGroup"), Is.GreaterThan(0f),
                "Within-group gap must be a positive, visible spacer");
            Assert.That(ReflectGapConstant("TableGapWithinGroup"), Is.LessThan(ReflectGapConstant("TableGapBetweenGroups")),
                "Within-group element spacing should be tighter than between-group spacing so columns still read as groups");
        }

        [Test]
        public void SymbolColumnPad_DerivedFromWithinGroupGap()
        {
            float within = ReflectGapConstant("TableGapWithinGroup");
            Assert.That(ReflectGapConstant("SymbolColumnPad"), Is.EqualTo(within).Within(0.001f),
                "Header pad must equal the within-group gap so the info button is directly over the preview column");
        }

        [Test]
        public void Gap_Constants_OldScatteredGapsRemoved()
        {
            Assert.IsNull(ReflectField("TableGroupGap"), "TableGroupGap should be replaced by TableGapBetweenGroups");
            Assert.IsNull(ReflectField("SymbolGroupGap"), "SymbolGroupGap should be replaced by TableGapBetweenGroups");
            Assert.IsNull(ReflectField("DeleteButtonGap"), "DeleteButtonGap should be replaced by TableGapBetweenGroups");
        }

        [Test]
        public void Gap_Constants_RemovedFromSourceToo()
        {
            string shared = ReadSource(@"Framework\PoiEditor\Editor\Kit\POIEditorToolWindow.SymbolTable.cs");
            string outline = ReadSource(@"Framework\PoiEditor\Editor\MarkerConfig\POIEditorToolWindow.MarkerDesign.cs");
            foreach (string src in new[] { shared, outline })
            {
                Assert.IsFalse(src.Contains("TableGroupGap"), "Stale TableGroupGap reference in source");
                Assert.IsFalse(src.Contains("SymbolGroupGap"), "Stale SymbolGroupGap reference in source");
                Assert.IsFalse(src.Contains("DeleteButtonGap"), "Stale DeleteButtonGap reference in source");
            }
        }

        [Test]
        public void SharedSymbolTable_GapBetweenGroups_AllBoundaries()
        {
            string src = ReadSource(@"Framework\PoiEditor\Editor\Kit\POIEditorToolWindow.SymbolTable.cs");
            Assert.That(CountOccurrences(src, "GUILayout.Space(TableGapBetweenGroups)"), Is.GreaterThanOrEqualTo(4),
                "Marker/badge renderer needs the between-groups gap at 2 of its 4 boundaries x (header + rows)");
        }

        [Test]
        public void SharedSymbolTable_GapBeforeColor_LargerThanBetweenGroups()
        {
            string src = ReadSource(@"Framework\PoiEditor\Editor\Kit\POIEditorToolWindow.SymbolTable.cs");
            Assert.That(CountOccurrences(src, "GUILayout.Space(TableGapBeforeColor)"), Is.GreaterThanOrEqualTo(2),
                "Marker/badge renderer needs the larger pre-color gap in both the header and the rows");
            Assert.That(ReflectGapConstant("TableGapBeforeColor"), Is.GreaterThan(ReflectGapConstant("TableGapBetweenGroups")),
                "The pre-color gap must be larger than the standard between-groups gap");
        }

        [Test]
        public void SharedSymbolTable_GapBeforeDelete_LargerThanBetweenGroups()
        {
            string src = ReadSource(@"Framework\PoiEditor\Editor\Kit\POIEditorToolWindow.SymbolTable.cs");
            Assert.That(CountOccurrences(src, "GUILayout.Space(TableGapBeforeDelete)"), Is.GreaterThanOrEqualTo(2),
                "Marker/badge renderer needs the larger pre-delete gap in both the header and the rows");
            Assert.That(ReflectGapConstant("TableGapBeforeDelete"), Is.GreaterThan(ReflectGapConstant("TableGapBetweenGroups")),
                "The pre-delete gap must be larger than the standard between-groups gap");
        }

        [Test]
        public void OutlineTable_GapBetweenGroups_AllBoundaries()
        {
            string src = ReadSource(@"Framework\PoiEditor\Editor\MarkerConfig\POIEditorToolWindow.MarkerDesign.cs");
            Assert.That(CountOccurrences(src, "GUILayout.Space(TableGapBetweenGroups)"), Is.GreaterThanOrEqualTo(6),
                "Outline renderer needs the between-groups gap at 3 of its boundaries x (header + rows)");
        }

        [Test]
        public void OutlineTable_GapBeforeColor_LargerThanBetweenGroups()
        {
            string src = ReadSource(@"Framework\PoiEditor\Editor\MarkerConfig\POIEditorToolWindow.MarkerDesign.cs");
            Assert.That(CountOccurrences(src, "GUILayout.Space(TableGapBeforeColor)"), Is.GreaterThanOrEqualTo(2),
                "Outline renderer needs the larger pre-color gap in both the header and the rows");
            Assert.That(ReflectGapConstant("TableGapBeforeColor"), Is.GreaterThan(ReflectGapConstant("TableGapBetweenGroups")),
                "The pre-color gap must be larger than the standard between-groups gap");
        }

        [Test]
        public void OutlineTable_GapBeforeColor_OnlyReservedWhenColorColumnShown()
        {
            string src = ReadSource(@"Framework\PoiEditor\Editor\MarkerConfig\POIEditorToolWindow.MarkerDesign.cs");
            var guardedPattern = new Regex(@"if\s*\(showColorColumn\)\s*\{\s*GUILayout\.Space\(TableGapBeforeColor\);");
            int guardedCount = guardedPattern.Matches(src).Count;
            Assert.That(guardedCount, Is.GreaterThanOrEqualTo(2),
                "TableGapBeforeColor must sit inside the same showColorColumn guard as the Color group itself (header + rows), " +
                "otherwise it still reserves space when the column is hidden and doubles up with the following TableGapBetweenGroups.");
            Assert.That(CountOccurrences(src, "GUILayout.Space(TableGapBeforeColor)"), Is.EqualTo(guardedCount),
                "Every TableGapBeforeColor call must be inside the showColorColumn guard -- none unconditional.");
        }

        [Test]
        public void BothRenderers_GapAfterColorGroup_Present()
        {
            string shared = ReadSource(@"Framework\PoiEditor\Editor\Kit\POIEditorToolWindow.SymbolTable.cs");
            string outline = ReadSource(@"Framework\PoiEditor\Editor\MarkerConfig\POIEditorToolWindow.MarkerDesign.cs");

            int srcPos = shared.IndexOf("EditorGUILayout.LabelField(\"Search Keywords\"", StringComparison.Ordinal);
            Assert.That(srcPos, Is.GreaterThanOrEqualTo(0), "Marker/badge header must still show the Search Keywords title");
            Assert.That(shared.IndexOf("GUILayout.Space(TableGapBetweenGroups)", srcPos - 200, StringComparison.Ordinal), Is.GreaterThanOrEqualTo(0),
                "A between-groups spacer must sit immediately before the Search Keywords title");

            int outlineSrcPos = outline.IndexOf("EditorGUILayout.LabelField(\"Search Keywords\"", StringComparison.Ordinal);
            Assert.That(outlineSrcPos, Is.GreaterThanOrEqualTo(0), "Outline header must still show the Search Keywords title");
            Assert.That(outline.IndexOf("GUILayout.Space(TableGapBetweenGroups)", outlineSrcPos - 200, StringComparison.Ordinal), Is.GreaterThanOrEqualTo(0),
                "A between-groups spacer must sit immediately before the Search Keywords title");
        }

        [Test]
        public void BothRenderers_GapWithinGroup_Present()
        {
            string shared = ReadSource(@"Framework\PoiEditor\Editor\Kit\POIEditorToolWindow.SymbolTable.cs");
            string outline = ReadSource(@"Framework\PoiEditor\Editor\MarkerConfig\POIEditorToolWindow.MarkerDesign.cs");

            Assert.That(CountOccurrences(shared, "GUILayout.Space(TableGapWithinGroup)"), Is.GreaterThanOrEqualTo(4),
                "Marker/badge renderer needs within-group spacing for details, symbol trio and keywords pair");
            Assert.That(CountOccurrences(outline, "GUILayout.Space(TableGapWithinGroup)"), Is.GreaterThanOrEqualTo(3),
                "Outline renderer needs within-group spacing for details and the style trio");
        }

        [Test]
        public void ColorGroup_WidthConstants_DerivedCorrectly()
        {
            float picker = ReflectGapConstant("ColorPickerWidth");
            float hex = ReflectGapConstant("ColorHexFieldWidth");
            Assert.That(picker, Is.GreaterThan(30f), "Real color picker should be forced wide enough to click easily");
            Assert.That(hex, Is.GreaterThan(60f), "Hex field must be wide enough to read the color name");
            Assert.That(ReflectGapConstant("ColorGroupWidth"), Is.EqualTo(picker + hex).Within(0.001f),
                "ColorGroupWidth must be picker + hex so the header lines up with rows; the pair is flush by design");
        }

        [Test]
        public void ColorGroup_NoDeadFlatSwatchPattern()
        {
            string src = ReadSource(@"Framework\PoiEditor\Editor\Kit\POIEditorToolWindow.SymbolTable.cs");
            Assert.IsFalse(src.Contains("EditorGUI.DrawRect(strip"), "Full-bleed DrawRect swatch over the picker must be gone");
            Assert.IsFalse(src.Contains("GUILayoutUtility.GetRect(GUIContent.none, EditorStyles.colorField"),
                "Reserved-rect ColorField hack must be replaced by a real GUILayout ColorField");
        }

        [Test]
        public void ColorGroup_RealPickerIsFirstCellAndWide()
        {
            string src = ReadSource(@"Framework\PoiEditor\Editor\Kit\POIEditorToolWindow.SymbolTable.cs");
            Assert.That(src.Contains("EditorGUILayout.ColorField"), Is.True,
                "The real editor color picker must be drawn");
            Assert.That(src.Contains("GUILayout.Width(ColorPickerWidth)"), Is.True,
                "The real picker must be forced wide via the ColorPickerWidth constant");
        }

        [Test]
        public void ColorGroup_HeaderLabelsUseDerivedWidth()
        {
            string shared = ReadSource(@"Framework\PoiEditor\Editor\Kit\POIEditorToolWindow.SymbolTable.cs");
            string outline = ReadSource(@"Framework\PoiEditor\Editor\MarkerConfig\POIEditorToolWindow.MarkerDesign.cs");

            Assert.That(CountOccurrences(shared, "GUILayout.Width(ColorGroupWidth)"), Is.GreaterThanOrEqualTo(1),
                "Marker/badge header Color label must use ColorGroupWidth");
            Assert.That(CountOccurrences(outline, "GUILayout.Width(ColorGroupWidth)"), Is.GreaterThanOrEqualTo(1),
                "Outline header Color label must use ColorGroupWidth");
            Assert.IsFalse(shared.Contains("GUILayout.Width(150f)"), "Marker/badge table must not hold the stale 150f Color width");
        }

        [Test]
        public void SectionRow_ConstantsExistAndSane()
        {
            Assert.That(ReflectGapConstant("SectionRowIndent"), Is.GreaterThanOrEqualTo(0f),
                "SectionRowIndent must be a non-negative left pad for non-table rows");
            Assert.That(ReflectGapConstant("MaxRowWidth"), Is.GreaterThan(250f),
                "MaxRowWidth must be a sensible cap so rows stay readable but do not span the whole window");
        }

        [Test]
        public void EditorRowWidth_PureRule()
        {
            float cap = ReflectGapConstant("MaxRowWidth");
            float floor = ReflectGapConstant("MinRowWidth");
            Assert.That(global::TileStories.Editor.POIEditorToolWindow.EditorRowWidth(cap + 200f), Is.EqualTo(cap),
                "Wide visible panel must yield MaxRowWidth (capped)");
            Assert.That(global::TileStories.Editor.POIEditorToolWindow.EditorRowWidth(cap + 1f), Is.EqualTo(cap),
                "Panel slightly over the cap must still be capped");
            Assert.That(global::TileStories.Editor.POIEditorToolWindow.EditorRowWidth(cap - 1f), Is.EqualTo(cap - 1f),
                "Panel under the cap but above the floor must yield the panel width");
            Assert.That(global::TileStories.Editor.POIEditorToolWindow.EditorRowWidth(50f), Is.EqualTo(floor),
                "Very narrow panel must be raised to MinRowWidth (readability floor)");
            Assert.That(global::TileStories.Editor.POIEditorToolWindow.EditorRowWidth(0f), Is.EqualTo(floor),
                "Zero visible panel must still meet MinRowWidth");
        }

        [Test]
        public void EditorRowWidthForIndent_RightEdgeStaysAlignedAcrossIndents()
        {
            float margin = ReflectGapConstant("AddButtonRowRightMargin");
            float cap = ReflectGapConstant("MaxRowWidth");
            const float view = 900f;

            float wideEdgeAt0 = 0f + global::TileStories.Editor.POIEditorToolWindow.EditorRowWidthForIndent(view, margin, 0f);
            float wideEdgeAt1 = 15f + global::TileStories.Editor.POIEditorToolWindow.EditorRowWidthForIndent(view, margin, 15f);
            float wideEdgeAt2 = 30f + global::TileStories.Editor.POIEditorToolWindow.EditorRowWidthForIndent(view, margin, 30f);

            Assert.That(wideEdgeAt0, Is.EqualTo(Mathf.Min(view - margin, cap)).Within(0.001f),
                "The row's right edge must land on min(visible panel, MaxRowWidth)");
            Assert.That(wideEdgeAt1, Is.EqualTo(wideEdgeAt0).Within(0.001f),
                "Right edge must not move when the indent deepens (one level)");
            Assert.That(wideEdgeAt2, Is.EqualTo(wideEdgeAt0).Within(0.001f),
                "Right edge must not move when the indent deepens (two levels)");

            const float narrow = 300f;
            float narrowEdgeAt0 = 0f + global::TileStories.Editor.POIEditorToolWindow.EditorRowWidthForIndent(narrow, margin, 0f);
            float narrowEdgeAt2 = 30f + global::TileStories.Editor.POIEditorToolWindow.EditorRowWidthForIndent(narrow, margin, 30f);
            Assert.That(narrowEdgeAt0, Is.EqualTo(narrow - margin).Within(0.001f));
            Assert.That(narrowEdgeAt2, Is.EqualTo(narrowEdgeAt0).Within(0.001f),
                "Right edge must stay pinned to the narrow panel across indents too");

            float wideContentAt0 = global::TileStories.Editor.POIEditorToolWindow.EditorRowWidthForIndent(view, margin, 0f);
            float wideContentAt2 = global::TileStories.Editor.POIEditorToolWindow.EditorRowWidthForIndent(view, margin, 30f);
            Assert.That(wideContentAt2, Is.LessThan(wideContentAt0),
                "Deeper indent must narrow the content when the cap is active");
        }

        [Test]
        public void AddButtonRow_MarkerTable_UsesDrawAddButtonRow()
        {
            string src = ReadSource(@"Framework\PoiEditor\Editor\Kit\POIEditorToolWindow.SymbolTable.cs");
            string rowLayout = ReadSource(@"Framework\PoiEditor\Editor\Kit\POIEditorToolWindow.RowLayout.cs");
            Assert.IsTrue(src.Contains("DrawAddButtonRow(addButtonLabel"),
                "The +Add row must go through the shared DrawAddButtonRow");
            Assert.IsTrue(src.Contains("GUILayout.Width(rowWidth)") && src.Contains("GUILayout.ExpandWidth(false)"),
                "The button width must be set explicitly from EditorRowWidth (ExpandWidth(false) so GUILayout.Width is honored exactly)");
            Assert.IsFalse(src.Contains("GUI.Button(new Rect("),
                "The old manual-Rect button path must be gone (it bypassed the GUILayout indent)");

            Assert.IsTrue(rowLayout.Contains("GUILayout.Button(GUIContent.none, spacerStyle"),
                "The indent spacer must be a real button (real layout geometry)");
            Assert.IsTrue(rowLayout.Contains("spacerStyle.border = new RectOffset(0, 0, 0, 0)"),
                "The transparent spacer must be borderless");
            Assert.IsTrue(rowLayout.Contains("GUI.backgroundColor = new Color(1f, 1f, 1f, 0f)"),
                "The spacer must use a zero-alpha tint so nothing visible is drawn");
            Assert.IsTrue(rowLayout.Contains("EditorGUIUtility.whiteTexture") &&
                          rowLayout.Contains("starts from a real texture background"),
                "Backgrounds must stay a real texture (null falls back to the built-in grey button)");

        }


        [Test]
        public void FieldRows_UseSharedRow()
        {
            string rows = ReadSource(@"Framework\PoiEditor\Editor\Kit\POIEditorToolWindow.FieldRows.cs");
            string global = ReadSource(@"Framework\PoiEditor\Editor\MarkerConfig\POIEditorToolWindow.MarkerDesign.cs");
            string search = ReadSource(@"Framework\PoiEditor\Editor\MarkerConfig\POIEditorToolWindow.SearchFilter.cs");
            string specific = ReadSource(@"Framework\PoiEditor\Editor\Places\POIEditorToolWindow.SpecificMarker.cs");
            string position = ReadSource(@"Framework\PoiEditor\Editor\Places\POIEditorToolWindow.PositionTabs.cs");

            string[] drawers = { "DrawScalarField", "DrawIntField", "DrawToggleField", "DrawPopupField", "DrawReferencePopupField",
                "DrawSliderField", "DrawIntSliderField", "DrawColorField" };
            var bodies = rows.Split(new[] { "internal static " }, System.StringSplitOptions.None);
            foreach (string drawer in drawers)
            {
                string body = bodies.FirstOrDefault(b => b.Contains(" " + drawer + "("));
                Assert.IsNotNull(body, drawer + " must live in Shared/POIEditorToolWindow.FieldRows.cs");
                Assert.IsTrue(body.Contains("DrawEditorRow(") && body.Contains("EditorRowEnd()"), drawer + " must be one shared row");
                Assert.IsFalse(body.Contains("EditorGUI.indentLevel"), drawer + " must not touch indentLevel: the row already runs its controls at 0");
            }
            Assert.IsTrue(rows.Contains("GUILayout.ExpandWidth(false)"), "drawer controls use ExpandWidth(false)");

            AssertFieldRowsUseSharedRow(global, new string[] { "Enable badge", "Background shape", "Badge back shape", "Enable outline", "Outline Color" });

            string effects = ReadSource(@"Framework\PoiEditor\Editor\MarkerConfig\POIEditorToolWindow.Effects.cs");
            foreach (string label in new[] { "Amplitude", "Inner alpha", "Base alpha", "Tint Color", "Enable effects" })
                Assert.IsTrue(effects.Contains("\"" + label + "\""), "Effects row must still be present: " + label);
            Assert.IsTrue(effects.Contains("DrawSliderField(") && effects.Contains("DrawScalarField(") && effects.Contains("DrawColorField(") && effects.Contains("DrawToggleField("),
                "Effects rows must use the shared field helpers");
            foreach (string raw in new[] { "EditorGUILayout.Slider(", "EditorGUILayout.FloatField(", "EditorGUILayout.TextField(" })
                Assert.IsFalse(effects.Contains(raw), "Effects must not draw a raw " + raw + " outside the shared helpers");
            Assert.IsTrue(effects.Contains("DrawEditorRow(") && effects.Contains("EditorRowEnd()"), "Header and note rows open and close the shared row");
            AssertInsideSharedRow(search, "EditorGUILayout.TextField(label, value", "No-Results Message text row");
            AssertInsideSharedRow(search, "EditorGUILayout.Vector3Field(label, value", "Bounds Vector3 row");
            AssertInsideSharedRow(search, "EditorGUILayout.TextField(\"Try a Query\"", "Try a Query row");
            foreach (string raw in new[] { "EditorGUILayout.EnumPopup(", "EditorGUILayout.Popup(", "EditorGUILayout.Slider(", "EditorGUILayout.FloatField(" })
                Assert.IsFalse(search.Contains(raw), "Select, Filter & Search must not draw a raw " + raw + " (use the shared drawers)");
            AssertFieldRowsUseSharedRow(specific, new string[] { "Custom symbol" });
            foreach (string call in new[] { "DrawToggleField(\"Use Custom Symbol\"", "DrawToggleField(\"Has status\"",
                         "DrawToggleField(\"Status unknown\"", "DrawSliderField(\"Status %\"", "DrawReferencePopupField(\"Category\"",
                         "DrawReferencePopupField(\"Hierarchy Level\"", "DrawReferencePopupField(\"Badge category\"",
                         "DrawReferencePopupField(\"Status level\"" })
                Assert.IsTrue(specific.Contains(call), "per-POI row must use the shared drawer: " + call);
            foreach (string raw in new[] { "EditorGUILayout.Popup(", "EditorGUILayout.Toggle(", "EditorGUILayout.Slider(" })
                Assert.IsFalse(specific.Contains(raw), "per-POI rows must not draw a raw " + raw);
            AssertFieldRowsUseSharedRow(position, new string[] { "Rotation", "X" });
        }

        private static void AssertFieldRowsUseSharedRow(string src, string[] labels)
        {
            Assert.IsTrue(src.Contains("DrawEditorRow(out float ") && src.Contains("EditorRowEnd()"),
                "Field section must use the shared row open/close helpers");
            Assert.IsTrue(src.Contains("GUILayout.ExpandWidth(false)"),
                "Field controls must use ExpandWidth(false) so the row cap is honored");
            foreach (string label in labels)
                Assert.IsTrue(src.Contains(label), "Field label must still be present: " + label);
        }

        [Test]
        public void AddButtonRows_UseSharedRowWhereConverted()
        {
            string outline = ReadSource(@"Framework\PoiEditor\Editor\MarkerConfig\POIEditorToolWindow.MarkerDesign.cs");
            string hierarchy = ReadSource(@"Framework\PoiEditor\Editor\MarkerConfig\POIEditorToolWindow.GlobalScene.cs");
            string lod = ReadSource(@"Framework\PoiEditor\Editor\MarkerConfig\POIEditorToolWindow.LodZoom.cs");
            string search = ReadSource(@"Framework\PoiEditor\Editor\MarkerConfig\POIEditorToolWindow.SearchFilter.cs");
            string specific = ReadSource(@"Framework\PoiEditor\Editor\Places\POIEditorToolWindow.SpecificMarker.cs");
            string position = ReadSource(@"Framework\PoiEditor\Editor\Places\POIEditorToolWindow.PositionTabs.cs");

            AssertSharedRow(outline, "+ Add outline level", "Outline");
            AssertSharedRow(hierarchy, "+ Add hierarchy level", "Hierarchy");
            AssertInsideSharedRow(lod, "\"+ Add band\"", "LOD band");
            AssertInsideSharedRow(lod, "\"Suggest Values\"", "LOD suggest");
            AssertInsideSharedRow(search, "\"+ Add synonym group\"", "Synonym group");
            AssertInsideSharedRow(search, "\"+ Add keyword field\"", "Keyword field");
            AssertSharedRow(specific, "+ Add first", "SpecificMarker first");
        }

        private static void AssertInsideSharedRow(string src, string control, string what)
        {
            int at = src.IndexOf(control, System.StringComparison.Ordinal);
            Assert.GreaterOrEqual(at, 0, what + ": control " + control + " must exist");
            int open = src.LastIndexOf("DrawEditorRow(", at, System.StringComparison.Ordinal);
            int closeBefore = src.LastIndexOf("EditorRowEnd()", at, System.StringComparison.Ordinal);
            int close = src.IndexOf("EditorRowEnd()", at, System.StringComparison.Ordinal);
            Assert.IsTrue(open >= 0 && open > closeBefore && close > at, what + " row must be drawn inside the shared DrawEditorRow ... EditorRowEnd");
            StringAssert.Contains("GUILayout.ExpandWidth(false)", src.Substring(open, close - open), what + " row controls must use ExpandWidth(false)");
        }

        private static void AssertSharedRow(string src, string label, string what)
        {
            Assert.IsTrue(src.Contains("DrawEditorRow(out float rowWidth, out _)") ||
                          src.Contains("DrawEditorRow(out float firstRowWidth") ||
                          src.Contains("DrawEditorRow(out float beforeRowWidth") ||
                          src.Contains("DrawEditorRow(out float afterRowWidth") ||
                          src.Contains("DrawEditorRow(out float sepRowWidth") ||
                          src.Contains("DrawEditorRow(out float focusRowWidth") ||
                          src.Contains("DrawEditorRow(out float verifyRowWidth"),
                what + " row must call the shared DrawEditorRow");
            Assert.IsTrue(src.Contains("GUILayout.ExpandWidth(false)") && src.Contains("EditorRowEnd()"),
                what + " row must use ExpandWidth(false) and be closed with EditorRowEnd");
            Assert.IsTrue(src.Contains("GUILayout.Width(rowWidth)") || src.Contains("GUILayout.Width(beforeRowWidth)") ||
                          src.Contains("GUILayout.Width(afterRowWidth)") || src.Contains("GUILayout.Width(sepRowWidth)") ||
                          src.Contains("GUILayout.Width(focusRowWidth)") || src.Contains("GUILayout.Width(verifyRowWidth)") ||
                          src.Contains("GUILayout.Width(firstRowWidth)"),
                what + " row must size the button from the shared row width");
            Assert.IsTrue(src.Contains(label), what + " button label must still be present: " + label);
        }
    }
}

