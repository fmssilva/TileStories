using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Card
{
    // Phase A data list of the card's navigation elements and layouts.
    // Every element x every fixture case, over real gallery blocks; CardNavGalleryHarness shows it.
    // Add an element: one key in ElementKeys; a case: one row in Cases.
    public static class CardNavGalleryDefinitions
    {
        public sealed class Case
        {
            public readonly string Key;
            public readonly string Language;
            public readonly IReadOnlyList<(string GalleryEntry, int Copies)> Blocks;

            public Case(string key, string language, params (string, int)[] blocks)
            {
                Key = key;
                Language = language;
                Blocks = blocks;
            }
        }

        public readonly struct Entry
        {
            public readonly string Name;
            public readonly string ElementKey;
            public readonly Case Case;
            public readonly bool IsBlock;
            public readonly string Layout;

            public Entry(string elementKey, Case fixtureCase, bool isBlock = false, string layout = null)
            {
                ElementKey = elementKey;
                Case = fixtureCase;
                IsBlock = isBlock;
                Layout = layout;
                Name = layout != null ? "Nav_layout_" + layout + "_" + fixtureCase.Key : "Nav_" + elementKey + "_" + fixtureCase.Key;
            }
        }

        public static readonly IReadOnlyList<string> ElementKeys = new[]
        {
            BuiltInNavElements.IconTabsChips, BuiltInNavElements.KindChips, BuiltInNavElements.ProgressMap, BuiltInNavElements.FamilyPager,
            BuiltInNavElements.BarSheet, BuiltInNavElements.NextUp, BuiltInNavElements.DrawerTree,
        };

        public static readonly IReadOnlyList<string> BlockKinds = new[] { BuiltInBlocks.NavContentsKind };

        public static readonly IReadOnlyList<string> Layouts = new[] { CardOptions.LayoutAccordion, CardOptions.LayoutTabs, CardOptions.LayoutPages };

        public const int ContentsMinutes = 4;

        public const string InFlow = "in_flow";

        public const int ShowNavigationFrom = 2;

        public static readonly IReadOnlyList<Case> Cases = new[]
        {
            Big("big", "en"),
            new Case("small", "en", ("rich_text_plain_short", 2), ("quick_facts_chips_short", 1), ("gallery_carousel_short", 2), ("timeline_vertical_short", 1)),
            new Case("one_family", "en", OneFamily),
            Big("pt_long", "pt"),
            new Case("two_families", "en", OneFamily.Append(("gallery_carousel_short", 1)).ToArray()),
        };

        private static (string, int)[] OneFamily => new[] { ("rich_text_plain_short", 3), ("pull_quote_serif_short", 1), ("process_steps_numbered_short", 1) };

        private static Case Big(string key, string language) => new(key, language,
            ("rich_text_plain_short", 8), ("quick_facts_chips_short", 4), ("fun_fact_flip_short", 3), ("pull_quote_serif_short", 3), ("process_steps_numbered_short", 2),
            ("gallery_carousel_short", 8), ("before_after_slider_short", 4), ("zoom_image_pinch_short", 4),
            ("timeline_vertical_short", 3), ("person_row_short", 3), ("story_chapters_segmented_short", 2),
            ("place_in_ar_button_short", 3),
            ("poll_bars_short", 2), ("knowledge_check_multiple_choice_short", 2),
            ("practical_info_rows_short", 4), ("today_map_static_short", 3),
            ("feedback_thumbs_short", 3),
            ("sources_list_short", 1));

        public static readonly IReadOnlyList<Entry> All = ElementKeys.SelectMany(key => Cases.Select(c => new Entry(key, c)))
            .Concat(BlockKinds.SelectMany(key => Cases.Select(c => new Entry(key, c, isBlock: true))))
            .Concat(Layouts.SelectMany(layout => Cases.Select(c => new Entry(BuiltInNavElements.FamilyPager, c, layout: layout)))).ToList();

        public static string SlotOf(Entry entry) =>
            entry.IsBlock ? InFlow : NavElementRegistry.Shared.TryGet(entry.ElementKey, out var element) ? element.Slot : NavSlotKeys.Top;

        public static bool IsMenu(Entry entry) => SlotOf(entry) == NavSlotKeys.Menu;

        public static WallConfigData Wall(Entry entry)
        {
            var wall = CardGalleryDefinitions.Taxonomy();
            string slot = SlotOf(entry);
            wall.card_settings.navigation.top = slot == NavSlotKeys.Top ? entry.ElementKey : CardOptions.NavNone;
            wall.card_settings.navigation.bottom = slot == NavSlotKeys.Bottom ? entry.ElementKey : CardOptions.NavNone;
            wall.card_settings.navigation.menu = slot == NavSlotKeys.Menu ? entry.ElementKey : CardOptions.NavNone;
            wall.card_settings.navigation.min_blocks = ShowNavigationFrom;
            if (entry.Layout != null) wall.card_settings.navigation.layout = entry.Layout;
            if (entry.Case.Language != "en") wall.langs = WallLanguageRule.Of("en", entry.Case.Language);
            return wall;
        }

        public static POIData Poi(Entry entry)
        {
            var poi = new POIData
            {
                id = entry.Name, name = PlaceText.Words("Castle"), category = CardGalleryDefinitions.CategoryKey, hierarchy_level_key = CardGalleryDefinitions.LevelKey,
                card = new POICardData(),
            };
            var header = new BlockInstanceData { key = "block_1", kind = BuiltInBlocks.HeaderKind, variant = BuiltInBlocks.HeaderTextOnly };
            header.fields.Add(new BlockFieldValue { key = BlockStackBuilder.HeaderTitleField, text = new List<ScopeCell> { new ScopeCell("en", "Castle") } });
            poi.card.blocks.Add(header);
            foreach (var (galleryEntry, copies) in entry.Case.Blocks)
            {
                var source = CardGalleryDefinitions.All.First(e => e.Name == galleryEntry).Block;
                for (int i = 0; i < copies; i++)
                {
                    var copy = JsonUtility.FromJson<BlockInstanceData>(JsonUtility.ToJson(source));
                    copy.key = "block_" + (poi.card.blocks.Count + 1);
                    bool carries = BlockRegistry.Shared.TryGet(copy.kind, out var kind) && kind.Field(BlockKindDefinition.MinutesField) != null;
                    if (entry.ElementKey == BuiltInBlocks.NavContentsKind && i == 0 && carries)
                        copy.fields.Add(new BlockFieldValue { key = BlockKindDefinition.MinutesField, number = ContentsMinutes });
                    poi.card.blocks.Add(copy);
                }
            }
            if (entry.IsBlock) poi.card.blocks.Insert(1, new BlockInstanceData { key = NavBlockKey, kind = entry.ElementKey });
            return poi;
        }

        public const string NavBlockKey = "block_900";
    }
}
