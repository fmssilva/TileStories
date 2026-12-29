using System;
using System.Collections.Generic;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    // The collapse rules of the card's navigation, pure.
    // Only targets count; a card below Show Navigation From shows none; a lone target is jumped to directly.
    // Sections offer a choice from two up.
    public static class NavOntologyRule
    {
        private static readonly CardNavigationSettings Defaults = new();

        public static bool IsTarget(BlockStackBuilder.Entry entry, BlockRegistry registry, Func<string, bool> isRevealed)
        {
            var kind = entry.Definition;
            if (kind == null || kind.Key == BuiltInBlocks.HeaderKind) return false;
            if (kind.IsFooter(entry.Variant)) return false;
            if (WaitsToBeRevealed(entry, isRevealed)) return false;
            return registry != null && registry.TryGetFamily(entry.Family, out var family) && family.InNav;
        }

        public static bool WaitsToBeRevealed(BlockStackBuilder.Entry entry, Func<string, bool> isRevealed)
        {
            string field = entry.Definition?.ShowAfterViewedField;
            if (field == null || !new BlockFieldReader(entry.Instance, WordAt.Author).Flag(field)) return false;
            return !(isRevealed?.Invoke(entry.Instance?.key) ?? false);
        }

        public static string GroupBy(CardNavigationSettings settings) =>
            settings?.group_by == CardOptions.GroupByFormat ? CardOptions.GroupByFormat : CardOptions.GroupByFamily;

        public static int MinBlocks(CardNavigationSettings settings) =>
            Clamp((settings ?? Defaults).min_blocks, CardNavigationSettings.MinBlocksMin, CardNavigationSettings.MinBlocksMax);

        public static bool ShowsNavigation(int targetCount, CardNavigationSettings settings) => targetCount >= MinBlocks(settings);

        public static string DirectTarget(IReadOnlyList<string> targets) => targets != null && targets.Count == 1 ? targets[0] : null;

        public const int MinSectionsToChooseFrom = 2;

        public static bool OffersASectionChoice(int sectionCount) => sectionCount >= MinSectionsToChooseFrom;

private static int Clamp(int value, int min, int max) => value < min ? min : value > max ? max : value;
    }
}
