// POIEditorToolWindow partial: the Global Scene tab's sections
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using TileStories.Data;

namespace TileStories.Editor
{
    public partial class POIEditorToolWindow
    {

        [EditorPart("cat:table")]
        private void DrawMarkerPart() =>
            _showGlobalMarker = DrawFramedFoldout(ref _showGlobalMarker, DrawMarkerGlobalSection, "Marker", MarkerSectionColor);

        [EditorPart("g:6")]
        private void DrawHierarchyPart() =>
            _showGlobalHierarchy = DrawFramedFoldout(ref _showGlobalHierarchy, DrawGlobalHierarchySection, "Hierarchy Levels", HierarchySectionColor);

        [EditorPart("g:0")]
        private void DrawLabelsAndFontsPart() =>
            _showGlobalLabelsAndFonts = DrawFramedFoldout(ref _showGlobalLabelsAndFonts, DrawGlobalLabelsAndFontsSection, "Labels, Text & Fonts", LabelsAndFontsSectionColor);

        [EditorPart("mk:looks")]
        private void DrawEffectsPart() =>
            _showGlobalEffects = DrawFramedFoldout(ref _showGlobalEffects, DrawGlobalEffectsSection, "Effects", EffectsSectionColor);

        [EditorPart("cond:table")]
        private void DrawConditionPart()
        {
            _showGlobalBadge = DrawFramedFoldout(ref _showGlobalBadge, DrawGlobalBadgeSection, "Badge", BadgeSectionColor);
            EditorGUILayout.Space(4f);
            _showGlobalOutline = DrawFramedFoldout(ref _showGlobalOutline, DrawGlobalOutlineSection, "Outline", OutlineSectionColor);
        }

        [EditorPart("g:2")]
        private void DrawOrientationPart() =>
            _showGlobalOrientation = DrawFramedFoldout(ref _showGlobalOrientation, DrawGlobalOrientationSection, "Orientation", OrientationSectionColor);

        [EditorPart("g:7")]
        private void DrawLodPart() =>
            _showGlobalLod = DrawFramedFoldout(ref _showGlobalLod, DrawGlobalLodSection, "LOD", LodSectionColor);

        [EditorPart("g:9")]
        private void DrawDisplacementPart() =>
            _showGlobalDisplacement = DrawFramedFoldout(ref _showGlobalDisplacement, DrawGlobalDisplacementSection, "Displacement", DisplacementSectionColor);

        [EditorPart("g:10")]
        private void DrawSearchFilterPart() =>
            _showGlobalSearchFilter = DrawFramedFoldout(ref _showGlobalSearchFilter, DrawGlobalSearchFilterSection, "Select, Filter & Search", SearchFilterSectionColor);

        private readonly TestGuideState _hierarchyTest = new TestGuideState();

        internal static Action<string, int, Rect> HierarchyCheckboxRectProbe;

        private static void ReportCheckboxRect(string column, int row, Rect rect)
        {
            if (HierarchyCheckboxRectProbe != null && Event.current.type == EventType.Repaint)
                HierarchyCheckboxRectProbe(column, row, rect);
        }

        private void DrawGlobalHierarchySection()
        {
            if (_config.hierarchy_levels == null)
                _config.hierarchy_levels = new List<HierarchyLevelEntry>();
            EnsureEffectDefaultsExist();

            EditorGUILayout.HelpBox(
                "Each row is one hierarchy level; every POI picks its level in Specific Marker > " +
                "Marker Style > Hierarchy Level. A level sets its markers' size, text label (shown or " +
                "not, and its style), effects (Ripple / Halo / Pulse, defined in the Effects section), " +
                "outline spin, reveal timing, facing and extra search keywords. A POI with no level " +
                "uses the framework default (12cm, no label, no effects, 0.35s reveal).",
                MessageType.Info);

            int count = _config.hierarchy_levels.Count;
            if (count == 0)
            {
                EditorGUILayout.HelpBox("No hierarchy levels defined. Add at least one row to enable hierarchy-based marker sizing.", MessageType.Info);
            }

            const float NameW = 140f, PriorityW = 75f, DetailsW = 26f, LabelStyleW = 26f, SizeW = 88f, ShowLabelW = 130f,
                RippleW = 110f, HaloW = 110f, PulseW = 70f, RotateW = 100f, DelayW = 80f, DurationW = 80f,
                FacingW = 175f, HelpBtnW = 22f, CheckboxGlyphW = 17f;

            bool outlineEnabled = !string.Equals(_config.marker_outline_mode, "none", StringComparison.OrdinalIgnoreCase);
            if (count > 0)
            {
                using (new TableRowScope())
                {
                    Rect nameRect = GUILayoutUtility.GetRect(NameW + PriorityW, EditorGUIUtility.singleLineHeight, GUILayout.Width(NameW + PriorityW));
                    Rect priorityRect = new Rect(nameRect.x + NameW, nameRect.y, PriorityW, nameRect.height);
                    nameRect.width = NameW;
                    EditorGUI.LabelField(nameRect, "Hierarchy Level Name", EditorStyles.miniBoldLabel);
                    EditorGUI.LabelField(priorityRect, "Priority", EditorStyles.miniBoldLabel);
                    GUILayout.Space(TableGapWithinGroup);
                    HelpInfoButton.Draw("Hierarchy Level Name, Priority, Details",
                        "HIERARCHY LEVEL NAME: identifies this level for humans -- shown in the 'which hierarchy " +
                        "level' dropdown on every POI. This is NOT the text that appears under any marker on the " +
                        "wall: that is always the POI's own name. Priority alone cannot serve as this identifying " +
                        "name, since two levels are allowed to share the same priority (a tie is legal).\n\n" +
                        "PRIORITY: sort key for draw order and count-cap survival (lower number = higher priority). " +
                        "A whole number of 1 or more (any range you like, e.g. 10 to 100); " +
                        "values below 1 are raised to 1. A new POI starts on the level with the smallest number. Duplicate values are legal and meaningful (a tie), not an error.\n\n" +
                        "DETAILS (...): your own free-text notes about this level, saved into the wall's data.", DetailsW);

                    GUILayout.Space(TableGapBetweenGroups);

                    EditorGUILayout.LabelField("Marker Size (cm)", EditorStyles.miniBoldLabel, GUILayout.Width(SizeW));

                    GUILayout.Space(TableGapBetweenGroups);

                    Rect showLabelRect = GUILayoutUtility.GetRect(ShowLabelW, EditorGUIUtility.singleLineHeight, GUILayout.Width(ShowLabelW));
                    EditorGUI.LabelField(showLabelRect, "Show Marker Label?", EditorStyles.miniBoldLabel);
                    GUILayout.Space(TableGapWithinGroup);
                    HelpInfoButton.Draw("Marker Label",
                        "SHOW MARKER LABEL?: whether a persistent text label (the POI's own name) is shown under " +
                        "the marker Symbol at this level. Levels meant to stand out (a framework default " +
                        "suggestion: your most important tier) commonly show one; lower tiers commonly do not, to " +
                        "reduce visual clutter.\n\n" +
                        "AA (Marker Label Style): opens a small window where this level can use its own label " +
                        "gap, font size and font instead of the wall default (Global Scene > Labels, Text & Fonts) " +
                        "-- e.g. to keep this level's text large for accessibility even though its marker is small. " +
                        "The button text is bold while the level uses its own style.",
                        LabelStyleW);

                    GUILayout.Space(TableGapBetweenGroups);

                    Rect rippleHeaderRect = GUILayoutUtility.GetRect(RippleW + HaloW, EditorGUIUtility.singleLineHeight, GUILayout.Width(RippleW + HaloW));
                    Rect haloHeaderRect = new Rect(rippleHeaderRect.x + RippleW, rippleHeaderRect.y, HaloW, rippleHeaderRect.height);
                    rippleHeaderRect.width = RippleW;
                    EditorGUI.LabelField(rippleHeaderRect, "Ripple", CenteredMiniBoldLabel);
                    EditorGUI.LabelField(haloHeaderRect, "Halo", CenteredMiniBoldLabel);
                    GUILayout.Space(TableGapWithinGroup);
                    Rect pulseHeaderRect = GUILayoutUtility.GetRect(PulseW, EditorGUIUtility.singleLineHeight, GUILayout.Width(PulseW));
                    EditorGUI.LabelField(pulseHeaderRect, "Pulse", CenteredMiniBoldLabel);

                    GUILayout.Space(TableGapBetweenGroups);

                    if (outlineEnabled)
                    {
                        Rect spinHeaderRect = GUILayoutUtility.GetRect(RotateW, EditorGUIUtility.singleLineHeight, GUILayout.Width(RotateW));
                        EditorGUI.LabelField(spinHeaderRect, "Spin Ring", CenteredMiniBoldLabel);
                        GUILayout.Space(TableGapBetweenGroups);
                    }

                    Rect revealHeaderRect = GUILayoutUtility.GetRect(DelayW + DurationW, EditorGUIUtility.singleLineHeight, GUILayout.Width(DelayW + DurationW));
                    EditorGUI.LabelField(revealHeaderRect, "Reveal Timing (s)", EditorStyles.miniBoldLabel);
                    Rect revealHelpRect = new Rect(revealHeaderRect.xMax - HelpBtnW, revealHeaderRect.y, HelpBtnW, revealHeaderRect.height);
                    HelpInfoButton.Draw(revealHelpRect, "Reveal Delay vs Duration",
                        "DELAY: seconds after spawn before this level's markers start fading/scaling in.\n" +
                        "DURATION: how long that fade/scale-in animation itself takes. A longer delay staggers when " +
                        "markers appear; a longer duration makes each one enter more slowly.");

                    GUILayout.Space(TableGapBetweenGroups);

                    EditorGUILayout.LabelField("Facing Override", EditorStyles.miniBoldLabel, GUILayout.Width(FacingW));
                    HelpInfoButton.Draw("Facing Override",
                        "Overrides the wall's own Facing Options mode (Global Scene > Orientation) for POIs at this " +
                        "level only. Inherit (default) uses the wall's setting. A framework default suggestion: let " +
                        "your most important tier stay Always Facing Camera for legibility, while lower tiers use " +
                        "Wall Fixed to sit flat and reduce rotation cost.", HelpBtnW);

                    GUILayout.Space(TableGapBetweenGroups);

                    EditorGUILayout.LabelField("Search Keywords", EditorStyles.miniBoldLabel);
                    HelpInfoButton.Draw("Search Keywords", HierarchySearchKeywordsHelp, HelpBtnW);

                    GUILayout.Space(TableGapBeforeDelete);
                    EditorGUILayout.LabelField("", GUILayout.Width(26f));
                    GUILayout.Space(AddButtonRowRightMargin);
                }
            }

            for (int i = 0; i < count; i++)
            {
                var entry = _config.hierarchy_levels[i] ?? new HierarchyLevelEntry();
                using (new TableRowScope())
                {
                    Rect nameFieldRect = GUILayoutUtility.GetRect(NameW + PriorityW, EditorGUIUtility.singleLineHeight, GUILayout.Width(NameW + PriorityW));
                    Rect priorityFieldRect = new Rect(nameFieldRect.x + NameW, nameFieldRect.y, PriorityW, nameFieldRect.height);
                    nameFieldRect.width = NameW;
                    entry.level_name = EditorGUI.TextField(nameFieldRect, entry.level_name);
                    entry.priority = Mathf.Max(1, EditorGUI.IntField(priorityFieldRect, entry.priority));
                    GUILayout.Space(TableGapWithinGroup);
                    Rect detailsBtnRect = GUILayoutUtility.GetRect(DetailsW, 22f, GUILayout.Width(DetailsW), GUILayout.Height(22f));
                    if (GUI.Button(detailsBtnRect, DetailsIcon))
                        EditorPopup.ShowAt(CreateDetailsPopup(
                            entry.level_name ?? "Hierarchy level", () => entry.details, v => entry.details = v), detailsBtnRect);

                    GUILayout.Space(TableGapBetweenGroups);

                    using (new EditorGUILayout.HorizontalScope(GUILayout.Width(SizeW)))
                    {
                        GUILayout.FlexibleSpace();
                        entry.size_cm = EditorGUILayout.FloatField(entry.size_cm, GUILayout.Width(60f));
                        if (entry.size_cm < 0.5f || entry.size_cm > 100f)
                        {
                            var warnContent = EditorGUIUtility.IconContent("console.warnicon.sml");
                            warnContent.tooltip = "Unusually large or small -- is this a cm/m typo? (0.5-100cm is the expected range)";
                            GUILayout.Label(warnContent, GUILayout.Width(20f), GUILayout.Height(18f));
                        }
                        GUILayout.FlexibleSpace();
                    }

                    GUILayout.Space(TableGapBetweenGroups);

                    Rect showLabelCellRect = GUILayoutUtility.GetRect(ShowLabelW, EditorGUIUtility.singleLineHeight, GUILayout.Width(ShowLabelW));
                    Rect showLabelCheckRect = new Rect(showLabelCellRect.x + (ShowLabelW - CheckboxGlyphW) / 2f, showLabelCellRect.y, CheckboxGlyphW, showLabelCellRect.height);
                    ReportCheckboxRect("show_label", i, showLabelCheckRect);
                    entry.show_label = EditorGUI.Toggle(showLabelCheckRect, entry.show_label);
                    GUILayout.Space(TableGapWithinGroup);
                    var labelStyleContent = new GUIContent("Aa", entry.override_label_style
                        ? "Marker Label Style: this level uses its own gap/font size/font"
                        : "Marker Label Style: this level follows the wall default");
                    Rect aaBtnRect = GUILayoutUtility.GetRect(LabelStyleW, 22f, GUILayout.Width(LabelStyleW), GUILayout.Height(22f));
                    var aaStyle = entry.override_label_style ? BoldTableButton : GUI.skin.button;
                    if (GUI.Button(aaBtnRect, labelStyleContent, aaStyle))
                        LevelLabelStylePopup.Open(this, entry.key, aaBtnRect);

                    GUILayout.Space(TableGapBetweenGroups);

                    Rect rippleBodyRect = GUILayoutUtility.GetRect(RippleW + HaloW, EditorGUIUtility.singleLineHeight, GUILayout.Width(RippleW + HaloW));
                    Rect haloBodyRect = new Rect(rippleBodyRect.x + RippleW, rippleBodyRect.y, HaloW, rippleBodyRect.height);
                    rippleBodyRect.width = RippleW;
                    entry.ripple_effect = DrawEffectOptionPopup(rippleBodyRect, entry.ripple_effect, RippleEffectOptions, RippleEffectLabels);
                    entry.halo_effect = DrawEffectOptionPopup(haloBodyRect, entry.halo_effect, HaloEffectOptions, HaloEffectLabels);
                    GUILayout.Space(TableGapWithinGroup);
                    Rect pulseCellRect = GUILayoutUtility.GetRect(PulseW, EditorGUIUtility.singleLineHeight, GUILayout.Width(PulseW));
                    Rect pulseCheckRect = new Rect(pulseCellRect.x + (PulseW - CheckboxGlyphW) / 2f, pulseCellRect.y, CheckboxGlyphW, pulseCellRect.height);
                    ReportCheckboxRect("pulse", i, pulseCheckRect);
                    using (new EditorGUI.DisabledScope(!_config.effect_defaults.IsEffectEnabled(MarkerEffectFlags.Pulse)))
                        entry.pulse = EditorGUI.Toggle(pulseCheckRect, entry.pulse);

                    GUILayout.Space(TableGapBetweenGroups);

                    if (outlineEnabled)
                    {
                        Rect spinCellRect = GUILayoutUtility.GetRect(RotateW, EditorGUIUtility.singleLineHeight, GUILayout.Width(RotateW));
                        Rect spinCheckRect = new Rect(spinCellRect.x + (RotateW - CheckboxGlyphW) / 2f, spinCellRect.y, CheckboxGlyphW, spinCellRect.height);
                        ReportCheckboxRect("rotate_contour", i, spinCheckRect);
                        entry.rotate_contour = EditorGUI.Toggle(spinCheckRect, entry.rotate_contour);
                        GUILayout.Space(TableGapBetweenGroups);
                    }

                    Rect delayRect = GUILayoutUtility.GetRect(DelayW + DurationW, EditorGUIUtility.singleLineHeight, GUILayout.Width(DelayW + DurationW));
                    Rect durationRect = new Rect(delayRect.x + DelayW, delayRect.y, DurationW, delayRect.height);
                    delayRect.width = DelayW;
                    entry.reveal_delay_s = EditorGUI.FloatField(delayRect, entry.reveal_delay_s);
                    entry.reveal_duration_s = EditorGUI.FloatField(durationRect, entry.reveal_duration_s);

                    GUILayout.Space(TableGapBetweenGroups);

                    int facingIdx = Array.IndexOf(FacingModeOverrideOptions, entry.facing_mode_override ?? "");
                    if (facingIdx < 0) facingIdx = 0;
                    facingIdx = EditorGUILayout.Popup(GUIContent.none, facingIdx, FacingModeOverrideLabels, GUILayout.Width(FacingW));
                    entry.facing_mode_override = FacingModeOverrideOptions[facingIdx];

                    GUILayout.Space(TableGapBetweenGroups);

                    entry.search_keywords = DrawKeywordListField(entry.search_keywords, GUILayout.ExpandWidth(true));

                    GUILayout.Space(TableGapBeforeDelete);

                    string entryDisplayName = EditorNames.Level(entry);
                    bool deleteHierarchyClicked = DeleteButton.DrawLayout($"Delete hierarchy level: {entryDisplayName}");
                    ReportCheckboxRect("delete", i, GUILayoutUtility.GetLastRect());

                    GUILayout.Space(AddButtonRowRightMargin);

                    if (deleteHierarchyClicked)
                    {
                        if (IdentityDeleteGuard.Confirm("Hierarchy level", entryDisplayName, CountPoisUsingHierarchyLevel(entry.key)))
                        {
                            _config.hierarchy_levels.RemoveAt(i);
                            i--;
                            count--;
                            continue;
                        }
                    }
                }

                _config.hierarchy_levels[i] = entry;
            }

            EditorGUILayout.Space(4f);
            DrawEditorRow(out float rowWidth, out _);
            if (GUILayout.Button("+ Add hierarchy level", GUILayout.Width(rowWidth), GUILayout.ExpandWidth(false)))
            {
                _config.hierarchy_levels.Add(new HierarchyLevelEntry
                {
                    key = TaxonomyRowKeys.NextFree(_config.hierarchy_levels, e => e.key, TaxonomyRowKeys.LevelPrefix),
                    level_name = (_config.hierarchy_levels.Count + 1).ToString(),
                    priority = NextLowestPriority(_config.hierarchy_levels),
                    size_cm = 12f,
                    show_label = false,
                    ripple_effect = "none",
                    halo_effect = "none",
                    pulse = false,
                    rotate_contour = false,
                    reveal_delay_s = 0f,
                    reveal_duration_s = 0.35f
                });
            }
            EditorRowEnd();

            DrawDomainTestSubSection(_hierarchyTest, HierarchySceneTestGuide, HierarchyPlaymodeTestGuide, HierarchyDeviceTestGuide, DrawHierarchyPreviewSwitch);
        }

        private void DrawHierarchyPreviewSwitch()
        {
            var preview = _config.effect_defaults.preview;
            bool wasOn = preview.enabled;
            preview.enabled = DrawToggleField("Add Hierarchy demo grid", preview.enabled, HierarchyPreviewHelp, IndentLevel1);
            MakeThisTheOnlyActiveDemoView(DemoView.EffectsGrid, justTurnedOn: preview.enabled && !wasOn);
            if (preview.enabled)
            {
                EffectUsageSummary.PreviewBaseOptions(_config, out string[] ids, out string[] labels);
                preview.base_poi_id = DrawPopupField("Base marker", preview.base_poi_id, ids, labels,
                    EffectPreviewBaseHelp, IndentLevel1 + ConditionalAdvance);
            }
        }

    }
}
