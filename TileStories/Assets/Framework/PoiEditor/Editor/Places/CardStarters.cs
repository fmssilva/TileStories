// CardStarters.cs
//
// Specific Marker > Card Content > Card Starter (_3.1 "Card Starter", _3.2 step 17b): ready-made sets of BLOCKS a developer applies to a

using System.Collections.Generic;
using TileStories.Card;
using TileStories.Data;

namespace TileStories.Editor
{
    internal static class CardStarters
    {
        internal sealed class Entry
        {
            public readonly string Kind;
            public readonly string Variant;
            public readonly IReadOnlyList<(string Field, string Option)> Choices;

            public Entry(string kind, string variant, params (string Field, string Option)[] choices)
            {
                Kind = kind;
                Variant = variant;
                Choices = choices;
            }
        }

        internal sealed class Starter
        {
            public readonly string Label;
            public readonly string Suits;
            public readonly IReadOnlyList<Entry> Entries;

            public Starter(string label, string suits, params Entry[] entries)
            {
                Label = label;
                Suits = suits;
                Entries = entries;
            }

            public bool IsEmpty => Entries.Count == 0;
        }

        public const string PickerKind = "card-starter-picker";
        public const string PickerTitle = "Card Starters";

        private static Entry Header => new(BuiltInBlocks.HeaderKind, BuiltInBlocks.HeaderImageParallax);
        private static Entry Story => new(BuiltInBlocks.RichTextKind, BuiltInBlocks.RichTextLede);
        private static Entry WhereOnTheWall => new(BuiltInBlocks.WallLocatorKind, BuiltInBlocks.WallLocatorStrip);
        private static Entry Nearby => new(BuiltInBlocks.RelatedKind, BuiltInBlocks.RelatedCarousel,
            (BuiltInBlocks.RelatedSourceField, RelatedPoisRule.SourceNearest));
        private static Entry Sources => new(BuiltInBlocks.SourcesKind, BuiltInBlocks.SourcesList);

        public static readonly IReadOnlyList<Starter> All = new[]
        {
            new Starter("Simple point", "A point told in a few lines: the story, where it is on the wall, the points nearby, the sources.",
                Header, Story, WhereOnTheWall, Nearby, Sources),
            new Starter("Rich point", "A point worth a long visit: facts, the story, a timeline, a fun fact, an audio guide, where it is and what is near.",
                Header,
                new Entry(BuiltInBlocks.QuickFactsKind, BuiltInBlocks.QuickFactsGrid),
                Story,
                new Entry(BuiltInBlocks.TimelineKind, BuiltInBlocks.TimelineVertical),
                new Entry(BuiltInBlocks.FunFactKind, BuiltInBlocks.FunFactFlip),
                new Entry(BuiltInBlocks.AudioGuideKind, BuiltInBlocks.AudioGuidePlayer),
                WhereOnTheWall, Nearby, Sources),
            new Starter("AR point", "A point with a 3D model: the story, a button to place it in the room and one to find it on the wall.",
                Header, Story,
                new Entry(BuiltInBlocks.PlaceInArKind, BuiltInBlocks.PlaceInArButton),
                new Entry(BuiltInBlocks.ShowOnWallKind, BuiltInBlocks.ShowOnWallButton),
                Nearby, Sources),
            new Starter("Start from scratch", "No blocks: the card shows the point's name and summary until you add blocks with + Add block."),
        };

        public static int SeparatorBefore => All.Count - 1;

        public static IReadOnlyList<NamedOptionPickerPopup.Option> PickerOptions()
        {
            var options = new List<NamedOptionPickerPopup.Option>(All.Count);
            foreach (var starter in All) options.Add(new NamedOptionPickerPopup.Option(starter.Label, starter.Suits));
            return options;
        }

        public static void Apply(POIData poi, Starter starter)
        {
            if (poi == null || starter == null) return;
            var replaced = poi.card?.blocks ?? new List<BlockInstanceData>();
            if (starter.IsEmpty && replaced.Count == 0) return;

            poi.card ??= new POICardData();
            var blocks = new List<BlockInstanceData>(starter.Entries.Count);
            foreach (var entry in starter.Entries)
            {
                BlockRegistry.Shared.TryGet(entry.Kind, out var definition);
                var block = new BlockInstanceData
                {
                    key = TaxonomyRowKeys.TakeBlockKey(poi.card),
                    kind = entry.Kind,
                    variant = entry.Variant,
                    display = definition?.DisplayModes != null && definition.DisplayModes.Count > 0 ? definition.DisplayModes[0] : CardOptions.DisplayInline,
                };
                foreach (var (field, option) in entry.Choices)
                    block.fields.Add(new BlockFieldValue { key = field, value = option });
                blocks.Add(block);
            }
            poi.card.blocks = blocks;
        }

        public static Starter Matching(POIData poi)
        {
            var blocks = poi?.card?.blocks;
            foreach (var starter in All)
            {
                if ((blocks?.Count ?? 0) != starter.Entries.Count) continue;
                bool same = true;
                for (int i = 0; i < starter.Entries.Count && same; i++)
                    same = blocks[i] != null && blocks[i].kind == starter.Entries[i].Kind && blocks[i].variant == starter.Entries[i].Variant;
                if (same) return starter;
            }
            return null;
        }

        public static int IndexOf(Starter starter)
        {
            for (int i = 0; i < All.Count; i++)
                if (ReferenceEquals(All[i], starter)) return i;
            return -1;
        }
    }
}
