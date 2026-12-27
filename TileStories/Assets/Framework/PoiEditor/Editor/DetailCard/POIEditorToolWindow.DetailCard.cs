// Partial: the Detail Card tab's Card Container and Block Library sections.
using TileStories.AppShell;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;
using System.Linq;

namespace TileStories.Editor
{
    public partial class POIEditorToolWindow
    {
        private const float BlockLibraryKindColumnWidth = 120f;
        private const float BlockLibraryFamilyColumnWidth = 80f;
        private const float BlockLibraryEnabledColumnWidth = 60f;
        private const float BlockLibraryVariantColumnWidth = 130f;
        private const float BlockLibraryFieldDefaultIndent = 12f;
        private const string BlockLibraryFieldDefaultPrefix = "Default ";
        private const float BlockLibraryDetailsToHelpGap = 4f;
        private const float BlockLibrarySkippedControlMargins = 6f;

        private static GUIStyle _blockLibraryFamilyStyle;
        private static GUIStyle BlockLibraryFamilyStyle =>
            _blockLibraryFamilyStyle ??= new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.MiddleLeft, fixedHeight = 0f };

        private readonly TestGuideState _cardContainerTest = new TestGuideState();
        private readonly TestGuideState _blockLibraryTest = new TestGuideState();
        private readonly TestGuideState _cardGlossaryTest = new TestGuideState();
        private readonly TestGuideState _cardDefaultMediaTest = new TestGuideState();

        private CardSettings CardSettingsForDrawing() => _config.card_settings ??= new CardSettings();

        [EditorPart("s1")]
        private void DrawCardContainerPart()
        {
            CardSettingsForDrawing();
            _showCardContainer = DrawFramedFoldout(ref _showCardContainer, DrawCardContainerSection, "Card Container", CardContainerSectionColor);
            _showCardMini = DrawFramedFoldout(ref _showCardMini, () => DrawBoundRows("s1"), "Mini Player", CardContainerSectionColor);
        }

        [EditorPart("s2")]
        private void DrawCardSectionsPart()
        {
            CardSettingsForDrawing();
            _showCardSections = DrawFramedFoldout(ref _showCardSections, DrawCardSectionsSection, "Sections", CardSectionsSectionColor);
        }

        [EditorPart("s3", Covers = new[] { "tpl:blocks" })]
        private void DrawBlockLibraryPart()
        {
            CardSettingsForDrawing();
            _showCardBlockLibrary = DrawFramedFoldout(ref _showCardBlockLibrary, DrawBlockLibrarySection, "Block Library", BlockLibrarySectionColor);
            _showCardDockHeights = DrawFramedFoldout(ref _showCardDockHeights, () => DrawDrawerRows("s3"), "Dock Height By Family (cm)", BlockLibrarySectionColor);
        }

        [EditorPart("s5")]
        private void DrawCardControlsPart()
        {
            CardSettingsForDrawing();
            _showCardNavigation = DrawFramedFoldout(ref _showCardNavigation, DrawCardNavigationSection, "Navigation", CardNavigationSectionColor);
            _showCardGuideButton = DrawFramedFoldout(ref _showCardGuideButton, () => DrawBoundRows("s5"), "The Guide Button", CardNavigationSectionColor);
            _showCardComponents = DrawFramedFoldout(ref _showCardComponents, DrawCardComponentsSection, "Card Components", CardComponentsSectionColor);
        }

        [EditorPart("lib:stock")]
        private void DrawCardDefaultMediaPart()
        {
            CardSettingsForDrawing();
            _showCardDefaultMedia = DrawFramedFoldout(ref _showCardDefaultMedia, DrawCardDefaultMediaSection, "Default Media", CardDefaultMediaSectionColor);
        }

        [EditorPart("w2")]
        private void DrawCardGlossaryPart()
        {
            CardSettingsForDrawing();
            _showCardGlossary = DrawFramedFoldout(ref _showCardGlossary, DrawCardGlossarySection, "Glossary", CardGlossarySectionColor);
        }

        [EditorPart("w3")]
        private void DrawCardTextsPart()
        {
            CardSettingsForDrawing();
            _showCardTexts = DrawFramedFoldout(ref _showCardTexts, DrawCardTextsSection, "Texts check", CardTextsSectionColor);
        }

        private void DrawBoundRows(string partId)
        {
            var index = EditorIndex.Shared;
            foreach (var node in index.AllNodes())
                foreach (var row in EditorIndex.AllRows(node.RowsOf(partId)))
                    if (!string.IsNullOrEmpty(row.Field)) EditorRowDispatch.DrawOne(new EditorPartContext(partId, HostOfParts), index, node, row);
        }

        private const string ReduceMotionRow = "card.card.reduce-motion";

        private void DrawIndexRow(string partId, string rowId)
        {
            var index = EditorIndex.Shared;
            foreach (var node in index.AllNodes())
                foreach (var row in EditorIndex.AllRows(node.RowsOf(partId)))
                    if (row.Id == rowId) EditorRowDispatch.DrawOne(new EditorPartContext(partId, HostOfParts), index, node, row);
        }

        private void DrawDrawerRows(string partId)
        {
            var index = EditorIndex.Shared;
            foreach (var node in index.AllNodes())
                foreach (var row in EditorIndex.AllRows(node.RowsOf(partId)))
                    if (EditorRowRegistry.Drawers.ContainsKey(row.Id)) EditorRowDispatch.DrawOne(new EditorPartContext(partId, HostOfParts), index, node, row);
        }

        private void DrawCardContainerSection()
        {
            var s = _config.card_settings;
            s.enabled = DrawToggleField("Enable Detail Card", s.enabled, CardEnabledHelp);

            if (s.enabled)
            {
                var c = s.container ??= new CardContainerSettings();
                DrawCardLanguagesRow(_config);
                s.media_resources_path = DrawTextRow("Media Folder", s.media_resources_path, CardMediaFolderHelp, IndentLevel0);
                c.open_stop = DrawPopupField("Open At", c.open_stop, CardOptions.OpenStops, CardOpenStopLabels, CardOpenAtHelp);
                c.half_max_ratio = DrawSliderField("Half Height Max", c.half_max_ratio, CardContainerSettings.HalfMaxRatioMin,
                    CardContainerSettings.HalfMaxRatioMax, CardHalfHeightHelp);
                c.full_height = DrawPopupField("Full Height", c.full_height, CardOptions.FullHeights, CardOptions.FullHeightLabels, CardFullHeightHelp);
                c.blocks = DrawPopupField("Blocks", c.blocks, CardOptions.Blocks, CardOptions.BlockLabels, CardBlocksHelp);
                c.dismiss_on_tap_outside = DrawToggleField("Tap Outside Closes", c.dismiss_on_tap_outside, CardTapOutsideHelp);
                c.keep_audio_on_close = DrawToggleField("Keep Audio Playing", c.keep_audio_on_close, CardKeepAudioHelp);
                c.audio_when_another_starts = DrawPopupField("Audio Overlap", c.audio_when_another_starts, CardOptions.AudioModes, CardOptions.AudioModeLabels, CardAudioSwitchHelp);
                c.audio_android_output_poll = DrawToggleField("Android Earbud Check", c.audio_android_output_poll, CardAudioAndroidPollHelp);
                DrawIndexRow("s1", ReduceMotionRow);
                c.peek_next_card = DrawToggleField("Peek Next Card", c.peek_next_card, CardPeekNextHelp);
                var placement = s.navigation ??= new CardNavigationSettings();
                placement.placed_model_control = DrawPopupField("Placed Model Control", placement.placed_model_control, CardOptions.PlacedModelControls,
                    CardOptions.PlacedModelControlLabels, CardPlacedModelControlHelp);
            }

            DrawDomainTestSubSection(_cardContainerTest, CardSceneTestGuide, CardPlaymodeTestGuide, CardDeviceTestGuide, DrawCardTestRows);
        }

        private void DrawCardTestRows()
        {
            DrawCardStateResetRow();
            _config.dev_places_enabled = DrawToggleField("Show dev test places", _config.dev_places_enabled, DevPlacesHelp, IndentLevel1);
            DrawCardDemoRows();
        }

        private void DrawCardDemoRows()
        {
            var demo = _config.card_settings.demo_card ??= new CardDemoSettings();
            demo.enabled = DrawToggleField("Show demo card", demo.enabled, CardDemoShowHelp, IndentLevel1);
            if (demo.enabled)
            {
                DemoPointChoices(out var ids, out var titles);
                string poi = DrawReferencePopupField("Demo Point", demo.poi_id, ids, titles, allowNone: true, CardDemoPoiHelp, IndentLevel1 * 2);
                if (poi != demo.poi_id) SetCardDemoPoi(poi);
                string stop = DrawPopupField("Demo Stop", demo.stop, CardOptions.DemoStops, CardDemoStopLabels, CardDemoStopHelp, IndentLevel1 * 2);
                if (stop != demo.stop) SetCardDemoStop(stop);
                if (string.IsNullOrEmpty(demo.poi_id))
                    EditorGUILayout.HelpBox(CardDemoNoPointNote, MessageType.Info);
            }

            DrawEditorRow(out float rowWidth, out _, IndentLevel1);
            if (GUILayout.Button("Open Gallery", GUILayout.Width(Mathf.Max(40f, rowWidth - 36f)), GUILayout.ExpandWidth(false)))
                CardGalleryOpener.Open();
            ReportTableCellRect("Card gallery open", 0);
            HelpInfoButton.Draw("Open Gallery", CardGalleryHelp);
            EditorRowEnd();
        }

        internal void SetCardDemoPoi(string poiId) => _config.card_settings.demo_card.poi_id = poiId ?? "";

        internal void SetCardDemoStop(string stop) => _config.card_settings.demo_card.stop = stop;

        private void DrawCardStateResetRow()
        {
            DrawEditorRow(out float rowWidth, out _, IndentLevel1);
            if (GUILayout.Button("Forget the Visitor (New Visitor)", GUILayout.Width(Mathf.Max(40f, rowWidth - 36f)), GUILayout.ExpandWidth(false)))
                ForgetVisitor();
            ReportTableCellRect("Card state reset", 0);
            HelpInfoButton.Draw("Forget the Visitor (New Visitor)", CardStateResetHelp);
            EditorRowEnd();
        }

        internal IReadOnlyList<string> ForgetVisitor()
        {
            var kept = AppSaveSlices.Build().Forget().Keep;
            var cleared = AppStudy.NewVisitor();
            EditorNotice.Queue("Visitor forgotten", ForgetVisitorMessage(cleared, kept));
            return cleared;
        }

        internal static string ForgetVisitorMessage(IReadOnlyList<string> cleared, IReadOnlyList<string> kept)
        {
            return "Cleared on this computer, for every wall: " + string.Join(", ", cleared) + ". Kept: " + string.Join(", ", kept) +
                   ". The consent is asked again, with a new anonymous id. The wall's data is untouched.";
        }

        private void DrawCardLanguagesRow(WallConfigData wall)
        {
            var current = WallLanguageRule.Codes(wall.langs);
            DrawEditorRow(out float rowWidth, out _);
            EditorGUILayout.PrefixLabel("Languages");
            var edited = DrawKeywordListField(current, GUILayout.Width(Mathf.Max(40f, rowWidth - EditorGUIUtility.labelWidth - 36f)), GUILayout.ExpandWidth(false));
            ReportTableCellRect("Card languages", 0);
            HelpInfoButton.Draw("Languages", CardLanguagesHelp);
            EditorRowEnd();
            if (!ReferenceEquals(edited, current)) SetCardLanguageCodes(wall, edited);
            if (WallLanguageRule.Codes(wall.langs).Count == 0)
                EditorGUILayout.HelpBox(CardNoLanguageNote, MessageType.Warning);
        }

        internal static void SetCardLanguageCodes(WallConfigData wall, IReadOnlyList<string> codes)
        {
            var langs = wall.langs ??= new WallLanguages();
            var kept = langs.list ?? new List<WallLanguage>();
            langs.list = (codes ?? new List<string>()).Select(c => c?.Trim()).Where(c => !string.IsNullOrEmpty(c)).Distinct()
                .Select(c => kept.FirstOrDefault(l => l != null && l.code == c) ?? new WallLanguage { code = c, name = LanguageNames.Of(c) }).ToList();
        }

        private void DrawBlockLibrarySection()
        {
            var s = _config.card_settings;
            using (new TableRowScope())
            {
                GUILayout.Label("Kind", EditorStyles.miniBoldLabel, GUILayout.Width(BlockLibraryKindColumnWidth));
                GUILayout.Label("Family", EditorStyles.miniBoldLabel, GUILayout.Width(BlockLibraryFamilyColumnWidth));
                GUILayout.Space(TableGapBetweenGroups);
                GUILayout.Label("Enabled", EditorStyles.miniBoldLabel, GUILayout.Width(BlockLibraryEnabledColumnWidth));
                GUILayout.Label("Default Variant", EditorStyles.miniBoldLabel, GUILayout.Width(BlockLibraryVariantColumnWidth));
                HelpInfoButton.Draw("Block Library", BlockLibraryHelp, 26f);
                GUILayout.FlexibleSpace();
                GUILayout.Space(AddButtonRowRightMargin);
            }

            var kinds = BlockRegistry.Shared.Ordered;
            for (int i = 0; i < kinds.Count; i++)
            {
                var kind = kinds[i];
                using (new TableRowScope())
                {
                    GUILayout.Label(kind.DisplayName, GUILayout.Width(BlockLibraryKindColumnWidth));
                    GUILayout.Label(kind.Family, BlockLibraryFamilyStyle, GUILayout.Width(BlockLibraryFamilyColumnWidth), GUILayout.Height(EditorGUIUtility.singleLineHeight));
                    GUILayout.Space(TableGapBetweenGroups);

                    bool enabled = BlockLibraryRule.IsEnabled(s, kind.Key);
                    using (new EditorGUI.DisabledScope(kind.Key == BuiltInBlocks.HeaderKind))
                    {
                        bool toggled = EditorGUILayout.Toggle(enabled, GUILayout.Width(BlockLibraryEnabledColumnWidth));
                        ReportTableCellRect("Block Library enabled", i);
                        if (toggled != enabled) SetBlockLibraryEnabled(kind.Key, toggled);
                    }

                    string variant = BlockLibraryRule.DefaultVariant(s, kind);
                    var variants = new List<string>(kind.Variants);
                    int picked = EditorGUILayout.Popup(variants.IndexOf(variant), variants.ToArray(), GUILayout.Width(BlockLibraryVariantColumnWidth));
                    if (picked >= 0 && variants[picked] != variant) SetBlockLibraryVariant(kind.Key, variants[picked]);

                    if (GUILayout.Button(DetailsIcon, GUILayout.Width(26f), GUILayout.Height(20f)))
                        EditorPopup.ShowAt(CreateDetailsPopup(kind.DisplayName, () => BlockLibraryRule.Row(_config.card_settings, kind.Key)?.details ?? "",
                            v => EnsureBlockLibraryRow(kind.Key).details = v), GUILayoutUtility.GetLastRect());
                    HelpInfoButton.Draw(kind.DisplayName, kind.Help);
                    GUILayout.FlexibleSpace();
                    GUILayout.Space(AddButtonRowRightMargin);
                }
                DrawBlockLibraryFieldDefaults(kind, i);
            }

            DrawBlockTemplatesTable();

            DrawDomainTestSubSection(_blockLibraryTest, BlockLibrarySceneTestGuide, BlockLibraryPlaymodeTestGuide, BlockLibraryDeviceTestGuide);
        }

        private void DrawBlockLibraryFieldDefaults(BlockKindDefinition kind, int kindIndex)
        {
            foreach (var field in kind.Fields)
            {
                if (!field.LibraryDefault) continue;
                if (!FieldVisibilityRule.IsShownInLibrary(field, kind, _config.card_settings, _config.pois)) continue;
                using (new TableRowScope())
                {
                    GUILayout.Space(BlockLibraryFieldDefaultIndent);
                    GUILayout.Label(BlockLibraryFieldDefaultPrefix + field.Label, GUILayout.Width(BlockLibraryKindColumnWidth + BlockLibraryFamilyColumnWidth - BlockLibraryFieldDefaultIndent));
                    GUILayout.Space(TableGapBetweenGroups + BlockLibraryEnabledColumnWidth + BlockLibrarySkippedControlMargins);
                    if (field.Type == BlockFieldType.Toggle)
                    {
                        bool ticked = BlockLibraryRule.FlagDefault(_config.card_settings, kind, field);
                        bool edited = EditorGUILayout.Toggle(ticked, GUILayout.Width(EditorGUIUtility.singleLineHeight));
                        ReportTableCellRect("Block Library default " + kind.Key + "." + field.Key, kindIndex);
                        if (edited != ticked) SetBlockLibraryFieldDefault(kind.Key, field.Key, edited ? BlockLibraryRule.FlagTrue : BlockLibraryRule.FlagFalse);
                        GUILayout.Space(BlockLibraryVariantColumnWidth - EditorGUIUtility.singleLineHeight);
                    }
                    else
                    {
                        string current = BlockLibraryRule.ChoiceDefault(_config.card_settings, kind, field);
                        var options = new List<string>(field.Options);
                        var labels = new List<string>();
                        for (int o = 0; o < options.Count; o++) labels.Add(field.OptionLabels != null ? field.OptionLabels[o] : options[o]);
                        int picked = EditorGUILayout.Popup(options.IndexOf(current), labels.ToArray(), GUILayout.Width(BlockLibraryVariantColumnWidth));
                        ReportTableCellRect("Block Library default " + kind.Key + "." + field.Key, kindIndex);
                        if (picked >= 0 && options[picked] != current) SetBlockLibraryFieldDefault(kind.Key, field.Key, options[picked]);
                    }
                    GUILayout.Space(26f + BlockLibraryDetailsToHelpGap);
                    HelpInfoButton.Draw(field.Label, field.Help);
                    GUILayout.FlexibleSpace();
                    GUILayout.Space(AddButtonRowRightMargin);
                }
            }
        }

        internal void SetBlockLibraryFieldDefault(string kind, string fieldKey, string value)
        {
            var row = EnsureBlockLibraryRow(kind);
            row.field_defaults ??= new List<BlockFieldDefault>();
            var entry = row.field_defaults.Find(e => e != null && e.key == fieldKey);
            if (entry == null) row.field_defaults.Add(new BlockFieldDefault { key = fieldKey, value = value });
            else entry.value = value;
        }

        private BlockKindSetting EnsureBlockLibraryRow(string kind)
        {
            var s = _config.card_settings;
            var row = BlockLibraryRule.Row(s, kind);
            if (row != null) return row;
            s.kinds ??= new List<BlockKindSetting>();
            s.kinds.Add(row = new BlockKindSetting { kind = kind });
            return row;
        }

        internal void SetBlockLibraryEnabled(string kind, bool enabled) => EnsureBlockLibraryRow(kind).enabled = enabled;

        internal void SetBlockLibraryVariant(string kind, string variant) => EnsureBlockLibraryRow(kind).default_variant = variant;
    }
}
