// POIEditorToolWindow.CardContent.cs
//
// Partial: Specific Marker > "Card Content" (_3.1 section 8.2), one POI's Detail Card blocks, top to bottom. A
// table (reorder, Kind, Variant, Display, open, delete) whose open rows draw the block's fields through the
// generic BlockFieldDrawer; under a row that would not show, the reason BlockStackBuilder gives. "+ Add block"
// appends the kind picked beside it. A delete asks nothing: Ctrl+Z brings the block back. Above the table, the Card
// Starter row (POIEditorToolWindow.CardStarter.cs) replaces the blocks with a ready-made set.

using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using TileStories.Card;
using TileStories.Data;
using TileStories.Media;
using TileStories.Wall;
using System.Linq;
using TileStories.Services;

namespace TileStories.Editor
{
    public partial class POIEditorToolWindow
    {
        private const float CardBlockMoveButtonWidth = 22f;
        private const float CardBlockKindColumnWidth = 130f;
        private const float CardBlockVariantColumnWidth = 150f;
        private const float CardBlockDisplayColumnWidth = 90f;
        // The widest a block row grows (its summary column takes what is left up to it): on a wide window the delete stays near the
        // row's cells instead of running to the far edge
        private const float CardBlockRowMaxWidth = 800f;
        private const string CardBlockDefaultVariantLabel = "(Block Library default)";
        // The end of a summary cut to fit its column (ASCII, like every Editor text)
        private const string CardBlockSummaryEllipsis = "...";

        // Which block rows are open, by "poiId/blockKey" (UI state, never saved)
        private readonly Dictionary<string, bool> _cardBlockFoldouts = new();
        // The kind "+ Add block" adds (index into BlockRegistry.Shared.Ordered: the picker lists kinds by family)
        private int _newCardBlockKindIndex;

        private void DrawPoiCardContent(POIData poi)
        {
            if (poi == null) return;
            var settings = _config.card_settings ?? new CardSettings();
            if (!settings.enabled)
                EditorGUILayout.HelpBox(CardContentOffNote, MessageType.Info);

            DrawEditorRow(out float titleRow, out _);
            GUILayout.Label("Blocks", EditorStyles.miniBoldLabel, GUILayout.Width(Mathf.Max(40f, titleRow - 36f)), GUILayout.ExpandWidth(false));
            HelpInfoButton.Draw("Card Content", CardContentHelp);
            EditorRowEnd();
            // - the section's first row: a ready-made set of blocks is where an author starts a point's card (_3.2 step 17b)
            DrawCardStarterRow(poi);

            var blocks = poi.card?.blocks ?? new List<BlockInstanceData>();
            var built = BlockStackBuilder.Build(poi, settings, BlockRegistry.Shared, _config.pois, null, _config.langs);
            // - once per draw, not per block: the actions this card offers more than once
            var repeatedActions = RepeatedActionRule.Find(built.Entries);
            int deleteIndex = -1, moveIndex = -1, moveBy = 0;

            for (int i = 0; i < blocks.Count; i++)
            {
                var block = blocks[i];
                BlockRegistry.Shared.TryGet(block.kind, out var definition);
                string foldoutKey = poi.id + "/" + block.key;
                _cardBlockFoldouts.TryGetValue(foldoutKey, out bool open);
                // - read before TableRowScope zeroes the indent: the row's cells start there
                float rowIndent = EditorGUI.IndentedRect(new Rect(0f, 0f, 0f, 0f)).x;

                using (new TableRowScope())
                // - a width-capped group, so the summary (the one flexible cell, last) stops at the row's end, inside the window
                using (new EditorGUILayout.HorizontalScope(GUILayout.Width(CardBlockRowWidth(EditorGUIUtility.currentViewWidth, rowIndent))))
                {
                    using (new EditorGUI.DisabledScope(i == 0))
                        if (GUILayout.Button("^", EditorStyles.miniButton, GUILayout.Width(CardBlockMoveButtonWidth))) { moveIndex = i; moveBy = -1; }
                    ReportTableCellRect("Card block up", i);
                    using (new EditorGUI.DisabledScope(i >= blocks.Count - 1))
                        if (GUILayout.Button("v", EditorStyles.miniButton, GUILayout.Width(CardBlockMoveButtonWidth))) { moveIndex = i; moveBy = 1; }
                    ReportTableCellRect("Card block down", i);

                    string kindName = definition != null ? definition.DisplayName : block.kind + " (unknown)";
                    var foldRect = GUILayoutUtility.GetRect(new GUIContent(kindName), EditorStyles.foldout,
                        GUILayout.Width(CardBlockKindColumnWidth), GUILayout.ExpandWidth(false));
                    open = EditorGUI.Foldout(foldRect, open, kindName, true);
                    ReportTableCellRect("Card block open", i, foldRect);

                    if (definition != null)
                    {
                        var variantOptions = new List<string> { "" };
                        variantOptions.AddRange(definition.Variants);
                        var variantLabels = new List<string> { CardBlockDefaultVariantLabel };
                        variantLabels.AddRange(definition.Variants);
                        int variantIndex = Mathf.Max(0, variantOptions.IndexOf(block.variant ?? ""));
                        int pickedVariant = EditorGUILayout.Popup(variantIndex, variantLabels.ToArray(), GUILayout.Width(CardBlockVariantColumnWidth));
                        if (pickedVariant != variantIndex) block.variant = variantOptions[pickedVariant];

                        if (CardBlockOffersDisplayChoice(definition))
                        {
                            var modes = new List<string>(definition.DisplayModes);
                            // - an unknown or missing display reads as the kind's first, as the card shows it (BlockDisplayRule)
                            int modeIndex = modes.IndexOf(BlockDisplayRule.Resolve(definition, block.display));
                            int pickedMode = EditorGUILayout.Popup(modeIndex, modes.ConvertAll(CardBlockDisplayLabel).ToArray(), GUILayout.Width(CardBlockDisplayColumnWidth));
                            ReportTableCellRect("Card block display", i);
                            if (pickedMode >= 0 && pickedMode != modeIndex) block.display = modes[pickedMode];
                        }
                        else
                            // - one display only: nothing to pick, but the column keeps its place so the next cells stay aligned
                            GUILayoutUtility.GetRect(CardBlockDisplayColumnWidth, EditorGUIUtility.singleLineHeight, EditorStyles.popup,
                                GUILayout.Width(CardBlockDisplayColumnWidth));
                    }

                    // - the delete right after the row's cells, never at the far edge of a wide window
                    GUILayout.Space(TableGapBeforeDelete);
                    if (DeleteButton.DrawLayout("Delete block: " + kindName)) deleteIndex = i;
                    ReportTableCellRect("Card block delete", i);

                    // - then, in what is left of the row, a collapsed row says what the block holds in one line (cut with "..." to fit; the
                    //   whole text in its tooltip). The flexible cell stops at the capped row's end; an open row shows its fields instead
                    GUILayout.Space(TableGapBetweenGroups);
                    Rect summaryRect = GUILayoutUtility.GetRect(0f, EditorGUIUtility.singleLineHeight, EditorStyles.miniLabel, GUILayout.ExpandWidth(true));
                    // - a block that composes its page says, open or closed, how many of its rows wait for the developer's check (R14.8)
                    if (definition != null && BlockSurfaces.Composes(definition))
                        summaryRect = DrawStoryValidationStatus(summaryRect, BlockSurfaces.RowsToValidate(block, definition), i);
                    if (!open && definition != null && Event.current.type == EventType.Repaint)
                    {
                        string summary = BlockSummaryRule.FirstWords(block, definition, SummaryAt(WallLanguageRule.Codes(_config.langs)));
                        string shown = FitWithEllipsis(summary, summaryRect.width, EditorStyles.miniLabel);
                        GUI.Label(summaryRect, new GUIContent(shown, summary), EditorStyles.miniLabel);
                        if (shown.Length > 0) ReportTableCellRect("Card block summary", i, summaryRect);
                    }
                }
                _cardBlockFoldouts[foldoutKey] = open;

                foreach (var skipped in built.Skipped)
                    if (ReferenceEquals(skipped.Instance, block))
                        EditorGUILayout.HelpBox(CardBlockSkipText(skipped.Reason, definition?.Field(skipped.FieldKey), definition?.NotShownForPoiNote), MessageType.Warning);

                if (definition != null)
                {
                    var missing = MissingGlossaryTerms(block, definition, settings.glossary);
                    if (missing.Count > 0) EditorGUILayout.HelpBox(CardGlossaryMissingText(missing), MessageType.Warning);
                    foreach (string warning in CardBlockWarnings(block, definition, settings, poi, _config.langs))
                    {
                        EditorGUILayout.HelpBox(warning, MessageType.Warning);
                        ReportTableCellRect("Card block warning", i);
                    }
                    foreach (string warning in CardRepeatedActionWarnings(block, repeatedActions, poi, WallLanguageRule.Codes(_config.langs)))
                    {
                        EditorGUILayout.HelpBox(warning, MessageType.Warning);
                        ReportTableCellRect("Card repeated action warning", i);
                    }
                }

                if (open && definition != null)
                    DrawBlockFields(block, definition, i, poi, built);
            }

            // - applied after the loop: a row is never left half-drawn
            if (deleteIndex >= 0) blocks.RemoveAt(deleteIndex);
            if (moveIndex >= 0)
            {
                int target = moveIndex + moveBy;
                (blocks[moveIndex], blocks[target]) = (blocks[target], blocks[moveIndex]);
            }

            DrawCardAddBlockRow(poi);
        }

        // A display's name in the Display popup (never its id): Inline, Expandable, Takeover
        internal static string CardBlockDisplayLabel(string display)
        {
            switch (display)
            {
                case CardOptions.DisplayInline: return "Inline";
                case CardOptions.DisplayExpandable: return "Expandable";
                case CardOptions.DisplayTakeover: return "Takeover";
                default: return display;
            }
        }

        // Whether a block row offers the Display popup: only a kind with two displays or more has something to choose
        internal static bool CardBlockOffersDisplayChoice(BlockKindDefinition definition) => definition?.DisplayModes != null && definition.DisplayModes.Count > 1;

        // The wall's first language (null with none): what a Card Content row's one-line summary is read in (BlockSummaryRule)
        internal static string FirstLanguageOf(List<string> languages) => languages != null && languages.Count > 0 ? languages[0] : null;

        // Where a row's one-line summary is read: the wall's first language, the framework's default visitor's audience
        internal static WordAt SummaryAt(List<string> languages) => new WordAt(FirstLanguageOf(languages), DefaultEditorAudience);

        // A block row's width after its indent: the window's width less the scrollbar margin, never more than CardBlockRowMaxWidth.
        // From the view width and the indent only, so the Layout and Repaint passes agree (_5.1 "Rows")
        internal static float CardBlockRowWidth(float viewWidth, float indent) => Mathf.Max(0f, Mathf.Min(viewWidth - AddButtonRowRightMargin - indent, CardBlockRowMaxWidth));

        // `text` cut so it fits `width` in `style`, ending in "..." when cut ("" when not even that fits)
        internal static string FitWithEllipsis(string text, float width, GUIStyle style)
        {
            if (string.IsNullOrEmpty(text)) return "";
            if (style.CalcSize(new GUIContent(text)).x <= width) return text;
            if (style.CalcSize(new GUIContent(CardBlockSummaryEllipsis)).x > width) return "";
            // - the longest start that still fits with the dots after it (binary search: each try is one CalcSize)
            int fits = 0, tooLong = text.Length;
            while (tooLong - fits > 1)
            {
                int mid = (fits + tooLong) / 2;
                if (style.CalcSize(new GUIContent(text.Substring(0, mid).TrimEnd() + CardBlockSummaryEllipsis)).x <= width) fits = mid;
                else tooLong = mid;
            }
            return text.Substring(0, fits).TrimEnd() + CardBlockSummaryEllipsis;
        }

        // The kind picker + "+ Add block": appends a new block of that kind, open, with a fresh key
        private void DrawCardAddBlockRow(POIData poi)
        {
            var kinds = BlockRegistry.Shared.Ordered;
            if (kinds.Count == 0) return;
            var labels = new string[kinds.Count];
            for (int k = 0; k < kinds.Count; k++) labels[k] = kinds[k].Family + "/" + kinds[k].DisplayName;
            _newCardBlockKindIndex = Mathf.Clamp(_newCardBlockKindIndex, 0, kinds.Count - 1);

            DrawEditorRow(out float rowWidth, out _);
            float third = (rowWidth - 8f) / 3f;
            _newCardBlockKindIndex = EditorGUILayout.Popup(_newCardBlockKindIndex, labels, GUILayout.Width(third), GUILayout.ExpandWidth(false));
            if (GUILayout.Button("+ Add block", GUILayout.Width(third), GUILayout.ExpandWidth(false)))
                AddCardBlock(poi, kinds[_newCardBlockKindIndex]);
            ReportTableCellRect("Card add block", 0);
            // - or a block made from a template (_3.3 R14.5): its rows copied, ready to fill
            if (GUILayout.Button(new GUIContent("+ From a template...", "Add a block made from one of Detail Card > Block Library > Templates"),
                    GUILayout.Width(third), GUILayout.ExpandWidth(false)))
                EditorPopup.ShowAt(CreateBlockTemplatePickerPopup(poi.id), GUILayoutUtility.GetLastRect());
            ReportTableCellRect("Card add from template", 0);
            EditorRowEnd();
        }

        // Add to `poiId`'s card ONE block made from template `templateKey` (BlockTemplates.NewBlock: its rows copied, fresh ids, no content),
        // open in the table. Called inside a mutation scope (the picker's ApplyPopupEdit): one undo step
        internal void AddCardBlockFromTemplate(string poiId, string templateKey)
        {
            var poi = _config?.pois?.Find(p => p != null && p.id == poiId);
            var template = BlockTemplates.Find(_config?.card_settings, ElementRegistry.Shared, templateKey);
            if (poi == null || template == null) return;
            poi.card ??= new POICardData();
            poi.card.blocks ??= new List<BlockInstanceData>();
            var block = BlockTemplates.NewBlock(poi.card, template, ElementRegistry.Shared);
            poi.card.blocks.Add(block);
            _cardBlockFoldouts[poi.id + "/" + block.key] = true;
        }

        // The [[terms]] of a block's long texts (every language, item rows included) that the wall's Glossary lacks
        internal static List<string> MissingGlossaryTerms(BlockInstanceData block, BlockKindDefinition definition, List<GlossaryEntry> glossary)
        {
            var texts = new List<string>();
            foreach (var field in definition.Fields)
            {
                var value = block.fields?.Find(f => f != null && f.key == field.Key);
                if (value == null) continue;
                if (field.Type == BlockFieldType.LocalizedLongText && value.text != null)
                    foreach (var t in value.text) if (t != null) texts.Add(t.value);
                if (field.Type != BlockFieldType.Items || value.items == null) continue;
                foreach (var sub in field.ItemFields)
                {
                    if (sub.Type != BlockFieldType.LocalizedLongText) continue;
                    foreach (var item in value.items)
                    {
                        var subValue = item?.fields?.Find(f => f != null && f.key == sub.Key);
                        if (subValue?.text != null) foreach (var t in subValue.text) if (t != null) texts.Add(t.value);
                    }
                }
            }
            var missing = new List<string>();
            foreach (string text in texts)
                foreach (string term in GlossaryMarkup.Terms(text))
                    if (CardGlossary.Find(glossary, term) == null && !missing.Exists(m => CardGlossary.SameTerm(m, term))) missing.Add(term);
            return missing;
        }

        // What a block that DOES show hides or gets wrong, in the Editor's words (the "Not shown" reasons are
        // BlockStackBuilder's): a sticky call to action with more than one button shows only the first; a compare block
        // pointed at its own point compares it with itself; a header picture look without its picture(s) shows text only
        internal static List<string> CardBlockWarnings(BlockInstanceData block, BlockKindDefinition definition, CardSettings settings, POIData poi,
            WallLanguages languages = null)
        {
            var warnings = new List<string>();
            string variant = definition.HasVariant(block.variant) ? block.variant : BlockLibraryRule.DefaultVariant(settings, definition);
            if (definition.Key == BuiltInBlocks.ActionsKind && variant == BuiltInBlocks.ActionsStickyCta)
            {
                int rows = block.fields?.Find(f => f != null && f.key == BuiltInBlocks.ActionsItemsField)?.items?.Count ?? 0;
                if (rows > 1) warnings.Add(CardStickyExtraButtonsText(rows - 1));
            }
            if (definition.Key == BuiltInBlocks.ComparePointsKind && poi != null
                && new BlockFieldReader(block, WordAt.Author).Value(BuiltInBlocks.ComparePointsOtherField) == poi.id)
                warnings.Add(CardCompareWithItselfNote);
            // - a header picture look without its picture(s) -- the video loop without its clip, the turntable without its model --
            //   quietly falls back to text only: say so
            if (definition.Key == BuiltInBlocks.HeaderKind
                && (System.Array.IndexOf(BuiltInBlocks.HeaderImageVariants, variant) >= 0
                    || variant == BuiltInBlocks.HeaderVideoLoop || variant == BuiltInBlocks.HeaderModelTurntable)
                && !BuiltInBlocks.HeaderShowsPicture(variant, block))
                warnings.Add(CardHeaderNeedsPictureText(variant));
            // - a hero title of 3+ lines on a phone, per language (the hero's own face and size; the picture looks only: there the words
            //   sit over the picture and every extra line pushes it out of view at Half)
            if (definition.Key == BuiltInBlocks.HeaderKind && BuiltInBlocks.HeaderShowsPicture(variant, block) && settings != null)
                foreach (string language in WallLanguageRule.Codes(languages ?? new WallLanguages()))
                {
                    string title = new BlockFieldReader(block, new WordAt(language, DefaultEditorAudience)).Text(BlockStackBuilder.HeaderTitleField);
                    if (title.Length == 0) title = PlaceText.Name(poi, new WordAt(language, DefaultEditorAudience));
                    int lines = HeroTitleMeasure.Lines(title);
                    if (HeroTitleFitRule.NeedsNotice(lines)) warnings.Add(CardHeroTitleLinesText(language, title, lines));
                }
            // - a block that waits for the reading, in the middle of the card, is revealed above the visitor
            if (definition.ShowAfterViewedField != null && new BlockFieldReader(block, WordAt.Author).Flag(definition.ShowAfterViewedField))
            {
                var blocks = poi?.card?.blocks;
                int at = blocks?.IndexOf(block) ?? -1;
                if (at >= 0 && !ContentSeenRule.RevealsInView(FamiliesAfter(blocks, at)))
                    warnings.Add(CardShowAfterReadingMidCardNote);
            }
            // - a poll with more options than it shows
            if (definition.Key == BuiltInBlocks.PollKind)
            {
                var read = new BlockFieldReader(block, WordAt.Author);
                int withWords = 0;
                foreach (var row in read.Items(BuiltInBlocks.PollOptionsField))
                    if (read.ItemText(row, BuiltInBlocks.PollOptionTextField).Length > 0) withWords++;
                if (withWords > PollRule.MaxOptions) warnings.Add(CardPollExtraOptionsText(withWords - PollRule.MaxOptions));
            }
            // - a dialogue's rows that will not show, and replies nobody can pick
            if (definition.Key == BuiltInBlocks.DialogueKind)
            {
                DialogueRule.Problems(new BlockFieldReader(block, WordAt.Author), out var noWords, out var hiddenReplies);
                if (noWords.Count > 0) warnings.Add(CardDialogueEmptyRowsText(noWords));
                // - one warning per reply, naming it and the Choice to write
                foreach (var reply in hiddenReplies) warnings.Add(CardDialogueHiddenReplyText(reply));
            }
            // - a question row the look would leave out (the block still shows its other rows): name the row and the reason
            if (definition.Key == BuiltInBlocks.KnowledgeCheckKind)
            {
                var read = new BlockFieldReader(block, WordAt.Author);
                var rows = read.Items(BuiltInBlocks.KnowledgeCheckQuestionsField);
                for (int row = 0; row < rows.Count; row++)
                {
                    var problem = KnowledgeCheckRule.Read(read, rows[row], row, variant, out _);
                    if (problem != KnowledgeCheckRule.Problem.None) warnings.Add(CardQuestionProblemText(row + 1, problem, variant));
                }
            }
            return warnings;
        }

        // One warning per action this block takes part in offering more than once (RepeatedActionRule over the shown blocks of the card): the
        // same text under every block that offers it, so whichever one the developer opens says it and names the others (and, for Open
        // Block, the block of `poi` every offer opens)
        internal static List<string> CardRepeatedActionWarnings(BlockInstanceData block, IReadOnlyList<RepeatedActionRule.Repeat> repeats,
            POIData poi = null, List<string> languages = null)
        {
            var warnings = new List<string>();
            if (block == null || repeats == null) return warnings;
            foreach (var repeat in repeats)
                if (repeat.Offers.Exists(o => ReferenceEquals(o.Block, block)))
                    warnings.Add(CardRepeatedActionText(repeat, repeat.Target.Length > 0 ? CardBlockName(poi, repeat.Target, languages) : ""));
            return warnings;
        }

        // The family of every block written after `blocks[index]` (a kind that is not registered counts as content)
        private static IEnumerable<string> FamiliesAfter(List<BlockInstanceData> blocks, int index)
        {
            for (int i = index + 1; i < blocks.Count; i++)
                yield return BlockRegistry.Shared.TryGet(blocks[i]?.kind, out var later) ? later.Family : "";
        }

        internal void AddCardBlock(POIData poi, BlockKindDefinition kind)
        {
            poi.card ??= new POICardData();
            poi.card.blocks ??= new List<BlockInstanceData>();
            var block = new BlockInstanceData
            {
                key = TaxonomyRowKeys.TakeBlockKey(poi.card),
                kind = kind.Key,
                variant = "",
                display = kind.DisplayModes[0],
            };
            poi.card.blocks.Add(block);
            _cardBlockFoldouts[poi.id + "/" + block.key] = true;
        }

        // ---- 3.3.6 Card › a picture field › Details (DC-212; places.a-poi.card.picture-details) ----

        internal const string PictureDetailsRow = "places.a-poi.card.picture-details";
        internal const string PictureDetailsHelp = "Draw the parts of this picture the guide can show: drag a box on it, name it in each language. "
            + "A tour step and the live guide pick them by name; the guide frames them and zooms in when they are small.";

        // Which pictures' Details are open, by "place/block/picture" (UI state, never saved)
        private readonly Dictionary<string, bool> _pictureDetailFoldouts = new();

        // Test seam: the Details foldout's rect, by picture path
        internal static System.Action<string, Rect> PictureDetailsProbe;

        // Under a picture field: its Details foldout ("Details (2)") and, open, the region drawer on the picture's media record (made the
        // first time a detail is drawn). Nothing for an empty field, a stock picture or a file that is not there (the row above warns)
        private void DrawPictureDetails(POIData poi, BlockInstanceData block, string stored, float indent)
        {
            if (poi == null || block == null || string.IsNullOrWhiteSpace(stored) || MediaPathRule.IsDefaultKey(stored)) return;
            var picture = MediaAssetFor(stored, _config.card_settings?.media_resources_path, MediaKind.Image) as Texture;
            if (picture == null) return;
            var media = Documents.Items(WallRegistrations.Media);
            var record = RegionLookupRule.RecordOf(media, stored);
            string key = poi.id + "/" + block.key + "/" + RegionLookupRule.Key(stored);
            _pictureDetailFoldouts.TryGetValue(key, out bool open);

            DrawEditorRow(out float rowWidth, out _, indent);
            var fold = GUILayoutUtility.GetRect(new GUIContent("Details"), EditorStyles.foldout, GUILayout.Width(Mathf.Max(40f, rowWidth - 36f)),
                GUILayout.ExpandWidth(false));
            int count = record?.regions?.Count ?? 0;
            open = EditorGUI.Foldout(fold, open, "Details (" + count + ")", true);
            if (PictureDetailsProbe != null && Event.current.type == EventType.Repaint) PictureDetailsProbe(RegionLookupRule.Key(stored), fold);
            HelpInfoButton.Draw("Details", PictureDetailsHelp);
            EditorRowEnd();
            _pictureDetailFoldouts[key] = open;
            if (!open) return;

            int item = BlockMediaRule.Images(block).IndexOf(RegionLookupRule.Key(stored));
            string place = poi.id, blockKey = block.key;
            RegionDrawer.Draw(new RegionDrawer.Host
            {
                Picture = picture,
                Key = RegionLookupRule.Key(stored),
                Regions = record?.regions,
                Add = rect =>
                {
                    var r = RegionLookupRule.RecordOf(media, stored);
                    if (r == null)
                        media.Add(r = new MediaRecord { id = RegionLookupRule.NewRecordId(media, place), file = RegionLookupRule.Key(stored) });
                    var region = new MediaRegion { id = RegionRectRule.NewId(r.regions.Select(x => x?.id)), rect = RegionRectRule.Stored(rect) };
                    r.regions.Add(region);
                    return region;
                },
                Languages = WallLanguageRule.Codes(_config.langs) ?? new List<string>(),
                CanPlay = Application.isPlaying && item >= 0,
                Play = region => ShowDetailOnGameView(RegionLookupRule.Path(place, blockKey, item, region.id)),
                Indent = indent + IndentStepPixels,
                Nest = IndentStepPixels,
            });
        }

        // The guide's show action on the running app: the card at the picture, the mark on the detail (a path that does not resolve says why)
        private static void ShowDetailOnGameView(string path)
        {
            if (TileStories.Guide.GuideActions.ShowPath(path, "", out string why)) return;
            EditorNotice.Queue("The detail cannot be shown", "The running app could not show it" + (string.IsNullOrEmpty(why) ? "." : ": " + why));
        }
    }
}
