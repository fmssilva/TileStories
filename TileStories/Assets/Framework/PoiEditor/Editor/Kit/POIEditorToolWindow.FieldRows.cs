// POIEditorToolWindow.FieldRows.cs
//
// Partial: the shared labelled-row drawers every section builds on (_5.1_Editor_Tab.md, "Shared row
// helpers and buttons"). Each is one shared editor row (DrawEditorRow ... EditorRowEnd): the row pays
// the indent once and runs its controls at indentLevel 0, the labelled control takes rowWidth (minus a
// help-button allowance when helpText is set), FieldLabelWidthCompensationScope keeps the value column
// aligned under extraIndentPixels, and ExpandWidth(false) keeps a control from stretching the panel.

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace TileStories.Editor
{
    public partial class POIEditorToolWindow
    {
        // Width left for the labelled control once a help button shares the row
        private static float FieldWidth(float rowWidth, string helpText) =>
            string.IsNullOrEmpty(helpText) ? rowWidth : Mathf.Max(40f, rowWidth - 36f);

        // The row's trailing (i) button, when it has a help text
        private static void DrawRowHelp(string label, string helpText)
        {
            if (!string.IsNullOrEmpty(helpText))
                HelpInfoButton.Draw(label, helpText);
        }

        internal static float DrawScalarField(string label, float value, string helpText = "", float extraIndentPixels = 0f)
        {
            DrawEditorRow(out float rowWidth, out _, extraIndentPixels);
            using (new FieldLabelWidthCompensationScope(extraIndentPixels))
                value = EditorGUILayout.FloatField(label, value, GUILayout.Width(FieldWidth(rowWidth, helpText)), GUILayout.ExpandWidth(false));
            DrawRowHelp(label, helpText);
            EditorRowEnd();
            return value;
        }

        internal static string DrawTextField(string label, string value, string helpText = "", float extraIndentPixels = 0f)
        {
            DrawEditorRow(out float rowWidth, out _, extraIndentPixels);
            using (new FieldLabelWidthCompensationScope(extraIndentPixels))
            {
                value = EditorGUILayout.TextField(label, value ?? "", GUILayout.Width(FieldWidth(rowWidth, helpText)), GUILayout.ExpandWidth(false));
                ReportValueColumn(label);
            }
            DrawRowHelp(label, helpText);
            EditorRowEnd();
            return value;
        }

        internal static int DrawIntField(string label, int value, string helpText = "", float extraIndentPixels = 0f)
        {
            DrawEditorRow(out float rowWidth, out _, extraIndentPixels);
            using (new FieldLabelWidthCompensationScope(extraIndentPixels))
            {
                value = EditorGUILayout.IntField(label, value, GUILayout.Width(FieldWidth(rowWidth, helpText)), GUILayout.ExpandWidth(false));
                ReportValueColumn(label);
            }
            DrawRowHelp(label, helpText);
            EditorRowEnd();
            return value;
        }

        internal static bool DrawToggleField(string label, bool value, string helpText = "", float extraIndentPixels = 0f)
        {
            DrawEditorRow(out float rowWidth, out _, extraIndentPixels);
            using (new FieldLabelWidthCompensationScope(extraIndentPixels))
            {
                // A toggle's label column must never clip its own text (it did: "Add Hierarchy demo
                // gri"): widen it just enough, and only when the label is longer than the column.
                // Measured here, inside the real OnGUI pass, where CalcSize is reliable.
                float needed = EditorStyles.label.CalcSize(new GUIContent(label)).x + 6f;
                if (EditorGUIUtility.labelWidth < needed) EditorGUIUtility.labelWidth = needed;
                value = EditorGUILayout.Toggle(label, value, GUILayout.Width(FieldWidth(rowWidth, helpText)), GUILayout.ExpandWidth(false));
                // - the checkbox itself (right of the label column): clicking a toggle's label does not toggle it
                if (FieldRowRectProbe != null && Event.current.type == EventType.Repaint)
                {
                    Rect r = GUILayoutUtility.GetLastRect();
                    FieldRowRectProbe(label, new Rect(r.x + EditorGUIUtility.labelWidth, r.y, EditorGUIUtility.singleLineHeight, r.height));
                }
            }
            DrawRowHelp(label, helpText);
            EditorRowEnd();
            return value;
        }

        // helpTitle: the (i)'s title when the label carries a mark beyond the row's name
        internal static string DrawPopupField(string label, string current, string[] options, string[] labels, string helpText = "", float extraIndentPixels = 0f,
            string helpTitle = null)
        {
            DrawEditorRow(out float rowWidth, out _, extraIndentPixels);
            int idx = Array.IndexOf(options, current);
            if (idx < 0) idx = 0;
            using (new FieldLabelWidthCompensationScope(extraIndentPixels))
            {
                idx = EditorGUILayout.Popup(label, idx, labels, GUILayout.Width(FieldWidth(rowWidth, helpText)), GUILayout.ExpandWidth(false));
                ReportValueColumn(helpTitle ?? label);
            }
            DrawRowHelp(helpTitle ?? label, helpText);
            EditorRowEnd();
            string test = PopupTestPick(helpTitle ?? label);
            if (test != null && Array.IndexOf(options, test) >= 0) return test;
            return idx >= 0 ? options[idx] : current;
        }

        // A test's pick for a popup row: asked (label) on any event but Layout and Repaint; its answer is the key picked (null: none).
        // A popup's menu cannot be clicked from a test; everything after the pick is the window's own path
        internal static Func<string, string> PopupPickForTest;

        internal static string PopupTestPick(string label)
        {
            var e = Event.current;
            if (PopupPickForTest == null || e == null || e.type == EventType.Layout || e.type == EventType.Repaint) return null;
            return PopupPickForTest(label);
        }

        // Same shared-row shape, for a popup whose value REFERENCES a taxonomy row (a POI's
        // category, badge, hierarchy level, status level). Unlike DrawPopupField it never swaps a
        // value it cannot find for the first option: a stale key stays selected as "<key> (missing)"
        // until the developer picks another row (ReferencePopupOptions).
        internal static string DrawReferencePopupField(string label, string current, IList<string> keys, IList<string> labels,
            bool allowNone, string helpText = "", float extraIndentPixels = 0f)
        {
            var options = ReferencePopupOptions.Build(keys, labels, current, allowNone);
            DrawEditorRow(out float rowWidth, out _, extraIndentPixels);
            int idx;
            using (new FieldLabelWidthCompensationScope(extraIndentPixels))
            {
                idx = EditorGUILayout.Popup(label, options.SelectedIndex, options.Labels, GUILayout.Width(FieldWidth(rowWidth, helpText)), GUILayout.ExpandWidth(false));
                ReportValueColumn(label);
            }
            DrawRowHelp(label, helpText);
            EditorRowEnd();
            string test = PopupTestPick(label);
            if (test != null && keys.Contains(test)) return test;
            // Nothing picked: hand back the stored value untouched (null and "" stay as they were)
            return idx == options.SelectedIndex ? current : options.KeyAt(idx);
        }

        // A min/max-clamped slider instead of a free-typed float
        // Test seam: reports a slider or toggle row's rect (label, rect) on Repaint, so a test can drag / click the real control.
        // Null in production, so zero cost (same idea as TableCellRectProbe).
        internal static Action<string, Rect> FieldRowRectProbe;

        // Report the last labelled control's VALUE column (right of the label column; called inside its label-width scope): where its field
        // starts, what a test compares between rows that must line up
        internal static void ReportValueColumn(string label)
        {
            if (FieldRowRectProbe == null || Event.current.type != EventType.Repaint) return;
            Rect r = GUILayoutUtility.GetLastRect();
            FieldRowRectProbe(label, new Rect(r.x + EditorGUIUtility.labelWidth, r.y, r.width - EditorGUIUtility.labelWidth, r.height));
        }

        internal static float DrawSliderField(string label, float value, float min, float max, string helpText = "", float extraIndentPixels = 0f)
        {
            DrawEditorRow(out float rowWidth, out _, extraIndentPixels);
            using (new FieldLabelWidthCompensationScope(extraIndentPixels))
                value = EditorGUILayout.Slider(label, value, min, max, GUILayout.Width(FieldWidth(rowWidth, helpText)), GUILayout.ExpandWidth(false));
            if (FieldRowRectProbe != null && Event.current.type == EventType.Repaint)
                FieldRowRectProbe(label, GUILayoutUtility.GetLastRect());
            DrawRowHelp(label, helpText);
            EditorRowEnd();
            return value;
        }

        // A read-only row: the label column, then a value that wraps (a code declaration, a count, a derived state)
        internal static void DrawReadOnlyField(string label, string value, string helpText = "", float extraIndentPixels = 0f, bool hideLabel = false)
        {
            DrawEditorRow(out float rowWidth, out _, extraIndentPixels);
            using (new FieldLabelWidthCompensationScope(extraIndentPixels))
            {
                // - label and value share one group as wide as a popup row, so the (i) sits in the same column as a popup row's
                //   (two controls side by side add a layout gap of their own, which pushed the (i) right)
                using (new EditorGUILayout.HorizontalScope(GUILayout.Width(FieldWidth(rowWidth, helpText))))
                {
                    // - a row under a title that already names it: the value takes the label's room too
                    if (!hideLabel) EditorGUILayout.PrefixLabel(label);
                    GUILayout.Label(value, EditorStyles.wordWrappedMiniLabel);
                }
            }
            DrawRowHelp(label, helpText);
            EditorRowEnd();
        }

        // A link row: the label column, then a link that reads as one ("Edit in 1.4 Sound and haptics >"); true when clicked
        internal static bool DrawLinkField(string label, string link, string helpText = "", float extraIndentPixels = 0f, bool hideLabel = false)
        {
            DrawEditorRow(out float rowWidth, out _, extraIndentPixels);
            bool clicked;
            using (new FieldLabelWidthCompensationScope(extraIndentPixels))
            {
                // - one group as wide as a popup row, so its (i) sits in the same column as a popup row's (see DrawReadOnlyField)
                using (new EditorGUILayout.HorizontalScope(GUILayout.Width(FieldWidth(rowWidth, helpText))))
                {
                    if (!hideLabel) EditorGUILayout.PrefixLabel(label);
                    clicked = GUILayout.Button(link, EditorStyles.linkLabel);
                    if (FieldRowRectProbe != null && Event.current.type == EventType.Repaint)
                        FieldRowRectProbe(label, GUILayoutUtility.GetLastRect());
                }
            }
            DrawRowHelp(label, helpText);
            EditorRowEnd();
            return clicked;
        }

        // A whole-number slider (counts)
        // fitLabel: widen the label column to a name longer than it, so the name is never clipped (as a toggle row does)
        internal static int DrawIntSliderField(string label, int value, int min, int max, string helpText = "", float extraIndentPixels = 0f, bool fitLabel = false)
        {
            DrawEditorRow(out float rowWidth, out _, extraIndentPixels);
            using (new FieldLabelWidthCompensationScope(extraIndentPixels))
            {
                float needed = EditorStyles.label.CalcSize(new GUIContent(label)).x + 6f;
                if (fitLabel && EditorGUIUtility.labelWidth < needed) EditorGUIUtility.labelWidth = needed;
                value = EditorGUILayout.IntSlider(label, value, min, max, GUILayout.Width(FieldWidth(rowWidth, helpText)), GUILayout.ExpandWidth(false));
            }
            if (FieldRowRectProbe != null && Event.current.type == EventType.Repaint)
                FieldRowRectProbe(label, GUILayoutUtility.GetLastRect());
            DrawRowHelp(label, helpText);
            EditorRowEnd();
            return value;
        }

        // A LABELLED standalone colour field (picker + hex) outside a taxonomy table. PrefixLabel draws
        // the label column like every other row; the picker + hex pair is the tables' own
        // DrawColorSwatchAndHex, so both look the same.
        internal static void DrawColorField(string label, ref string colorHex, string helpText = "", float extraIndentPixels = 0f)
        {
            DrawEditorRow(out _, out _, extraIndentPixels);
            using (new FieldLabelWidthCompensationScope(extraIndentPixels))
                EditorGUILayout.PrefixLabel(label);
            string hex = colorHex;
            DrawColorSwatchAndHex(ref hex, out _, out _);
            colorHex = hex;
            DrawRowHelp(label, helpText);
            EditorRowEnd();
        }
    }
}
