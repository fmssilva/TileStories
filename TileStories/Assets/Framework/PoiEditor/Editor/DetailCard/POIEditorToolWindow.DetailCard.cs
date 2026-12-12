// POIEditorToolWindow.DetailCard.cs
//
// Partial: the third tab, "Detail Card" (_3.1_POI_Card_Blocks.md section 8.1). One section per card domain, like
// Global Scene holds one per marker domain: Card Container (card_settings: the sheet, languages, media folder)
// and Block Library (card_settings.kinds: every registered block kind, wall-wide) here; Navigation, Card Texts,
// Glossary and Default Media in their own partials (CardNavigation.cs, CardTexts.cs, CardGlossary.cs,
// CardDefaultMedia.cs). Style & Contrast (_3.3) joins later. Texts live in DetailCardHelp.cs; each POI's own blocks are Specific Marker >
// Card Content (CardContent.cs).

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
        // A field-default row under its kind: indented in the Kind column, named "Default <field>"
        private const float BlockLibraryFieldDefaultIndent = 12f;
        private const string BlockLibraryFieldDefaultPrefix = "Default ";
        // GUILayout's gap between the Details button and the (i) of a kind's row (the collapsed margin of two buttons), which a
        // field-default row, with no Details button, reproduces as plain space
        private const float BlockLibraryDetailsToHelpGap = 4f;
        // The margins the Family label and the Enabled toggle add to a kind's row, which a field-default row (plain space where those
        // controls stand) reproduces so its popup starts under the Default Variant popups (measured on a 620 pt capture: 6 pt short)
        private const float BlockLibrarySkippedControlMargins = 6f;

        private static GUIStyle _blockLibraryFamilyStyle;
        // The family word: mini type, vertically centred so it shares the kind name's line
        private static GUIStyle BlockLibraryFamilyStyle =>
            _blockLibraryFamilyStyle ??= new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.MiddleLeft, fixedHeight = 0f };

        private readonly TestGuideState _cardContainerTest = new TestGuideState();
        private readonly TestGuideState _blockLibraryTest = new TestGuideState();
        private readonly TestGuideState _cardGlossaryTest = new TestGuideState();
        private readonly TestGuideState _cardDefaultMediaTest = new TestGuideState();

        // The card's parts (EditorIndex.json), each today's section as it is, collapsed; the outline places them in tabs 4, 5 and 8.
        // Every card drawer works on card_settings, made here when an old config lacks it.
        private CardSettings CardSettingsForDrawing() => _config.card_settings ??= new CardSettings();

        // 4.1 Card: the card container
        [EditorPart("s1")]
        private void DrawCardContainerPart()
        {
            CardSettingsForDrawing();
            _showCardContainer = DrawFramedFoldout(ref _showCardContainer, DrawCardContainerSection, "Card Container", CardContainerSectionColor);
            // - the Mini player's rows bound in the index (the guide's: its controls while it talks, its button with no tour; DC-45)
            _showCardMini = DrawFramedFoldout(ref _showCardMini, () => DrawBoundRows("s1"), "Mini Player", CardContainerSectionColor);
        }

        // 4.2 Sections
        [EditorPart("s2")]
        private void DrawCardSectionsPart()
        {
            CardSettingsForDrawing();
            _showCardSections = DrawFramedFoldout(ref _showCardSections, DrawCardSectionsSection, "Sections", CardSectionsSectionColor);
        }

        // 4.3 Blocks: the Block Library, with the block templates (4.5) inside it as they are today
        [EditorPart("s3", Covers = new[] { "tpl:blocks" })]
        private void DrawBlockLibraryPart()
        {
            CardSettingsForDrawing();
            _showCardBlockLibrary = DrawFramedFoldout(ref _showCardBlockLibrary, DrawBlockLibrarySection, "Block Library", BlockLibrarySectionColor);
            // - the dock's heights by family (U-MD3a): the part's rows that have a drawer of their own
            _showCardDockHeights = DrawFramedFoldout(ref _showCardDockHeights, () => DrawDrawerRows("s3"), "Dock Height By Family (cm)", BlockLibrarySectionColor);
        }

        // 4.6 Card controls: the navigation, the floating Guide button and the shared card components
        [EditorPart("s5")]
        private void DrawCardControlsPart()
        {
            CardSettingsForDrawing();
            _showCardNavigation = DrawFramedFoldout(ref _showCardNavigation, DrawCardNavigationSection, "Navigation", CardNavigationSectionColor);
            // - the floating Guide button (DC-44, DC-50): its rows bound in the index
            _showCardGuideButton = DrawFramedFoldout(ref _showCardGuideButton, () => DrawBoundRows("s5"), "The Guide Button", CardNavigationSectionColor);
            _showCardComponents = DrawFramedFoldout(ref _showCardComponents, DrawCardComponentsSection, "Card Components", CardComponentsSectionColor);
        }

        // 5.3 Framework stock: the card's default media
        [EditorPart("lib:stock")]
        private void DrawCardDefaultMediaPart()
        {
            CardSettingsForDrawing();
            _showCardDefaultMedia = DrawFramedFoldout(ref _showCardDefaultMedia, DrawCardDefaultMediaSection, "Default Media", CardDefaultMediaSectionColor);
        }

        // 8.2 Terms: the glossary
        [EditorPart("w2")]
        private void DrawCardGlossaryPart()
        {
            CardSettingsForDrawing();
            _showCardGlossary = DrawFramedFoldout(ref _showCardGlossary, DrawCardGlossarySection, "Glossary", CardGlossarySectionColor);
        }

        // 8.3 Texts check: the interface's words per language, and each word with no text (read-only)
        [EditorPart("w3")]
        private void DrawCardTextsPart()
        {
            CardSettingsForDrawing();
            _showCardTexts = DrawFramedFoldout(ref _showCardTexts, DrawCardTextsSection, "Texts check", CardTextsSectionColor);
        }

        // A hand-drawn part's rows that the index binds by `field` (EditorRowDispatch draws each: its control, (i), Undo, save)
        private void DrawBoundRows(string partId)
        {
            var index = EditorIndex.Shared;
            foreach (var node in index.AllNodes())
                foreach (var row in EditorIndex.AllRows(node.RowsOf(partId)))
                    if (!string.IsNullOrEmpty(row.Field)) EditorRowDispatch.DrawOne(new EditorPartContext(partId, HostOfParts), index, node, row);
        }

        // A hand-drawn part's rows that an [EditorRow] drawer draws (EditorRowDispatch: its control, (i), Undo, save)
        private void DrawDrawerRows(string partId)
        {
            var index = EditorIndex.Shared;
            foreach (var node in index.AllNodes())
                foreach (var row in EditorIndex.AllRows(node.RowsOf(partId)))
                    if (EditorRowRegistry.Drawers.ContainsKey(row.Id)) EditorRowDispatch.DrawOne(new EditorPartContext(partId, HostOfParts), index, node, row);
        }

        // card_settings: whether the card opens, where, how it closes, which languages and where its media lives
        private void DrawCardContainerSection()
        {
            var s = _config.card_settings;
            s.enabled = DrawToggleField("Enable Detail Card", s.enabled, CardEnabledHelp);

            // off hides the settings (their values are kept); the Test stays, like every domain's
            if (s.enabled)
            {
                var c = s.container ??= new CardContainerSettings();
                DrawCardLanguagesRow(_config);
                s.media_resources_path = DrawTextRow("Media Folder", s.media_resources_path, CardMediaFolderHelp, IndentLevel0);
                c.open_stop = DrawPopupField("Open At", c.open_stop, CardOptions.OpenStops, CardOpenStopLabels, CardOpenAtHelp);
                c.half_max_ratio = DrawSliderField("Half Height Max", c.half_max_ratio, CardContainerSettings.HalfMaxRatioMin,
                    CardContainerSettings.HalfMaxRatioMax, CardHalfHeightHelp);
                c.full_height = DrawPopupField("Full Height", c.full_height, CardOptions.FullHeights, CardOptions.FullHeightLabels, CardFullHeightHelp);
                c.top_band = DrawPopupField("Top Band", c.top_band, CardOptions.TopBands, CardOptions.TopBandLabels, CardTopBandHelp);
                c.blocks = DrawPopupField("Blocks", c.blocks, CardOptions.Blocks, CardOptions.BlockLabels, CardBlocksHelp);
                c.dismiss_on_tap_outside = DrawToggleField("Tap Outside Closes", c.dismiss_on_tap_outside, CardTapOutsideHelp);
                c.keep_audio_on_close = DrawToggleField("Keep Audio Playing", c.keep_audio_on_close, CardKeepAudioHelp);
                c.audio_when_another_starts = DrawPopupField("Audio Overlap", c.audio_when_another_starts, CardOptions.AudioModes, CardOptions.AudioModeLabels, CardAudioSwitchHelp);
                c.audio_android_output_poll = DrawToggleField("Android Earbud Check", c.audio_android_output_poll, CardAudioAndroidPollHelp);
                c.reduce_motion = DrawToggleField("Reduce Motion", c.reduce_motion, CardReduceMotionHelp);
                c.peek_next_card = DrawToggleField("Peek Next Card", c.peek_next_card, CardPeekNextHelp);
                // - Placed Model Control is the AR placement's chip above the card, not navigation (_3.2 audit section 4): its row lives here,
                //   its JSON key stays under card_settings.navigation so no config changes
                var placement = s.navigation ??= new CardNavigationSettings();
                placement.placed_model_control = DrawPopupField("Placed Model Control", placement.placed_model_control, CardOptions.PlacedModelControls,
                    CardOptions.PlacedModelControlLabels, CardPlacedModelControlHelp);
            }

            DrawDomainTestSubSection(_cardContainerTest, CardSceneTestGuide, CardPlaymodeTestGuide, CardDeviceTestGuide, DrawCardTestRows);
        }

        // The Test foldout's own rows: forget the saved answers, then the developer-only demo card and the gallery
        private void DrawCardTestRows()
        {
            DrawCardStateResetRow();
            _config.dev_places_enabled = DrawToggleField("Show dev test places", _config.dev_places_enabled, DevPlacesHelp, IndentLevel1);
            DrawCardDemoRows();
        }

        // Developer-only: Show demo card (+ which point, which stop) opens one card by itself in Play Mode, and Open Gallery loads the card's
        // isolated test scene. Off by default; ignored by release builds (CardDemoRule); registered in DevFeatureBuildGuard.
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

        // The Test row that forgets the last visitor on this computer: the app's New visitor
        private void DrawCardStateResetRow()
        {
            DrawEditorRow(out float rowWidth, out _, IndentLevel1);
            if (GUILayout.Button("Forget the Visitor (New Visitor)", GUILayout.Width(Mathf.Max(40f, rowWidth - 36f)), GUILayout.ExpandWidth(false)))
                ForgetVisitor();
            ReportTableCellRect("Card state reset", 0);
            HelpInfoButton.Draw("Forget the Visitor (New Visitor)", CardStateResetHelp);
            EditorRowEnd();
        }

        // Forget the last visitor on this computer, as the app's New visitor does (AppStudy.NewVisitor: every slice New visitor clears
        // is emptied in the visitor's store, the kept ones stay) and say which slices went and which stayed. Never touches the config.
        internal IReadOnlyList<string> ForgetVisitor()
        {
            var kept = AppSaveSlices.Build().Forget().Keep;
            var cleared = AppStudy.NewVisitor();
            EditorNotice.Queue("Visitor forgotten", ForgetVisitorMessage(cleared, kept));
            return cleared;
        }

        // The forget notice's words: the slices cleared and the slices kept, by name
        internal static string ForgetVisitorMessage(IReadOnlyList<string> cleared, IReadOnlyList<string> kept)
        {
            return "Cleared on this computer, for every wall: " + string.Join(", ", cleared) + ". Kept: " + string.Join(", ", kept) +
                   ". The consent is asked again, with a new anonymous id. The wall's data is untouched.";
        }

        // Languages: one comma-separated list of the codes of 8.1's record (the first is the fallback); written only when the text
        // changes (8.1 from rows replaces it, M2a3 part 4)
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

        // The comma row's codes into the record: a kept code keeps its language (name, locale), a new one is named in its own words
        // (LanguageNames), the order is the row's
        internal static void SetCardLanguageCodes(WallConfigData wall, IReadOnlyList<string> codes)
        {
            var langs = wall.langs ??= new WallLanguages();
            var kept = langs.list ?? new List<WallLanguage>();
            langs.list = (codes ?? new List<string>()).Select(c => c?.Trim()).Where(c => !string.IsNullOrEmpty(c)).Distinct()
                .Select(c => kept.FirstOrDefault(l => l != null && l.code == c) ?? new WallLanguage { code = c, name = LanguageNames.Of(c) }).ToList();
        }

        // card_settings.kinds: one row per registered kind (framework and app kinds alike). Drawing never writes:
        // a kind without a row shows the defaults, and its row is created by the first real edit.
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

            // - by family, so an app's kind sits with its family (Ordered), not after every built-in one
            var kinds = BlockRegistry.Shared.Ordered;
            for (int i = 0; i < kinds.Count; i++)
            {
                var kind = kinds[i];
                using (new TableRowScope())
                {
                    GUILayout.Label(kind.DisplayName, GUILayout.Width(BlockLibraryKindColumnWidth));
                    // - the mini style is shorter than the row and top-aligned: centred at the row's height it sits on the kind's line
                    GUILayout.Label(kind.Family, BlockLibraryFamilyStyle, GUILayout.Width(BlockLibraryFamilyColumnWidth), GUILayout.Height(EditorGUIUtility.singleLineHeight));
                    GUILayout.Space(TableGapBetweenGroups);

                    bool enabled = BlockLibraryRule.IsEnabled(s, kind.Key);
                    // - the header is the card's identity: always on, so its switch is shown but locked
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

            // - the wall's block templates (_3.3 R14.5): ready-made compositions a point's block is made from
            DrawBlockTemplatesTable();

            DrawDomainTestSubSection(_blockLibraryTest, BlockLibrarySceneTestGuide, BlockLibraryPlaymodeTestGuide, BlockLibraryDeviceTestGuide);
        }

        // Under a kind's row, one row per field whose wall-wide default the Library sets (LibraryDefault, e.g. a model's Fit): its
        // label across the Kind and Family columns, its options in the Default Variant column, its (i) in the (i) column. Drawing never writes: the
        // row and its entry are made by the first real pick (SetBlockLibraryFieldDefault).
        private void DrawBlockLibraryFieldDefaults(BlockKindDefinition kind, int kindIndex)
        {
            foreach (var field in kind.Fields)
            {
                if (!field.LibraryDefault) continue;
                // - a default no block of the kind can use (the header's Fit while no header is drawn as a model) is not drawn; it is kept
                if (!FieldVisibilityRule.IsShownInLibrary(field, kind, _config.card_settings, _config.pois)) continue;
                using (new TableRowScope())
                {
                    GUILayout.Space(BlockLibraryFieldDefaultIndent);
                    // - the label spans the Kind AND Family columns (a default row has no family of its own): "Default Scale Mode" fits
                    GUILayout.Label(BlockLibraryFieldDefaultPrefix + field.Label, GUILayout.Width(BlockLibraryKindColumnWidth + BlockLibraryFamilyColumnWidth - BlockLibraryFieldDefaultIndent));
                    GUILayout.Space(TableGapBetweenGroups + BlockLibraryEnabledColumnWidth + BlockLibrarySkippedControlMargins);
                    if (field.Type == BlockFieldType.Toggle)
                    {
                        // - a Toggle's default is a tick in the Default Variant column's own width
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

        // Set a kind's Library default of one field (creates the kind's row and the entry on the first pick)
        internal void SetBlockLibraryFieldDefault(string kind, string fieldKey, string value)
        {
            var row = EnsureBlockLibraryRow(kind);
            row.field_defaults ??= new List<BlockFieldDefault>();
            var entry = row.field_defaults.Find(e => e != null && e.key == fieldKey);
            if (entry == null) row.field_defaults.Add(new BlockFieldDefault { key = fieldKey, value = value });
            else entry.value = value;
        }

        // The Block Library row of a kind, created on the first edit (keeps its kind's defaults until changed)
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
