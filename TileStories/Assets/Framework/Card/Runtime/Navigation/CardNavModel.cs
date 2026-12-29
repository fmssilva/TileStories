using System;
using System.Collections.Generic;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    // The map of one open card: its sections and where each item jumps.
    // Built from the stack BlockStackBuilder made, so the bar and the Contents block never compute structure.
    // Sections follow the wall's grouping (family or format); ShowsNavigation applies Show Navigation From.
    public sealed class CardNavModel
    {
        public sealed class Kind
        {
            public readonly string Key;
            public readonly string LabelKey;
            public readonly string ColorToken;
            public readonly IReadOnlyList<string> Targets;
            public readonly string DirectTarget;
            public int Count => Targets.Count;

            public Kind(string key, string labelKey, string colorToken, IReadOnlyList<string> targets)
            {
                Key = key;
                LabelKey = labelKey;
                ColorToken = colorToken;
                Targets = targets;
                DirectTarget = NavOntologyRule.DirectTarget(targets);
            }
        }

        public sealed class Section
        {
            public readonly string Key;
            public readonly string LabelKey;
            public readonly string IconKey;
            public readonly string ColorToken;
            public readonly IReadOnlyList<Kind> Kinds;
            public readonly IReadOnlyList<string> Targets;
            public readonly string DirectTarget;
            public int Count => Targets.Count;

            public Section(string key, string labelKey, string iconKey, string colorToken, IReadOnlyList<Kind> kinds, IReadOnlyList<string> targets)
            {
                Key = key;
                LabelKey = labelKey;
                IconKey = iconKey;
                ColorToken = colorToken;
                Kinds = kinds;
                Targets = targets;
                DirectTarget = NavOntologyRule.DirectTarget(targets);
            }
        }

        public readonly struct Run
        {
            public readonly int Section;
            public readonly string FirstTarget;

            public Run(int section, string firstTarget)
            {
                Section = section;
                FirstTarget = firstTarget;
            }
        }

        public readonly string GroupBy;
        public readonly IReadOnlyList<Section> Sections;
        public readonly IReadOnlyList<string> Targets;
        public int TargetCount => Targets.Count;
        public readonly IReadOnlyList<Run> Runs;
        public readonly bool ShowsNavigation;
        public IReadOnlyList<ShownItem> Actions { get; private set; } = Array.Empty<ShownItem>();

        public static readonly ItemListSpec ActionSpec = new("Navigation bar actions", ActionScope.Card, 2, "action");

        private readonly Dictionary<string, (int Section, int Kind)> _place;

        private CardNavModel(string groupBy, List<Section> sections, List<string> targets, Dictionary<string, (int, int)> place,
            CardNavigationSettings settings)
        {
            GroupBy = groupBy;
            Sections = sections;
            Targets = targets;
            _place = place;
            Runs = RunsOf(targets, place);
            ShowsNavigation = NavOntologyRule.ShowsNavigation(targets.Count, settings);
        }

        public int SectionOf(string blockKey) => blockKey != null && _place.TryGetValue(blockKey, out var at) ? at.Section : -1;

        public Kind KindOf(string blockKey) =>
            blockKey != null && _place.TryGetValue(blockKey, out var at) ? Sections[at.Section].Kinds[at.Kind] : null;

        public static CardNavModel Build(IReadOnlyList<BlockStackBuilder.Entry> entries, BlockRegistry registry, CardSettings settings,
            Func<string, bool> isRevealed = null, ActionRegistry actions = null, ActionContext ctx = null)
        {
            var model = Build(entries, registry, settings, isRevealed, NavOntologyRule.GroupBy(settings?.navigation));
            var bar = settings?.navigation?.bar;
            if (actions != null && NavBarRule.Enabled(settings.navigation))
                model.Actions = ItemListRule.Resolve(bar.actions, actions, ActionSpec, ctx).Shown;
            return model;
        }

        private static CardNavModel Build(IReadOnlyList<BlockStackBuilder.Entry> entries, BlockRegistry registry, CardSettings settings,
            Func<string, bool> isRevealed, string groupBy)
        {
            var nav = settings?.navigation;
            var order = new List<string>();
            var targetsOf = new Dictionary<string, List<string>>();
            var kindsOf = new Dictionary<string, List<BlockKindDefinition>>();
            var kindTargets = new Dictionary<(string Section, string Kind), List<string>>();
            var targets = new List<string>();
            var hostOf = groupBy == CardOptions.GroupByFamily ? NavBarRule.SectionFamilies(nav, registry) : null;

            if (entries != null)
                foreach (var entry in entries)
                {
                    if (!NavOntologyRule.IsTarget(entry, registry, isRevealed)) continue;
                    var kind = entry.Definition;
                    string section = groupBy == CardOptions.GroupByFormat ? kind.Format
                        : hostOf.TryGetValue(entry.Family, out string host) ? host : entry.Family;
                    if (!targetsOf.TryGetValue(section, out var ofSection))
                    {
                        order.Add(section);
                        targetsOf[section] = ofSection = new List<string>();
                        kindsOf[section] = new List<BlockKindDefinition>();
                    }
                    if (!kindTargets.TryGetValue((section, kind.Key), out var ofKind))
                    {
                        kindsOf[section].Add(kind);
                        kindTargets[(section, kind.Key)] = ofKind = new List<string>();
                    }
                    string block = entry.Instance.key;
                    ofSection.Add(block);
                    ofKind.Add(block);
                    targets.Add(block);
                }

            var place = new Dictionary<string, (int, int)>();
            var sections = new List<Section>(order.Count);
            foreach (string key in order)
            {
                registry.TryGetFamily(key, out var family);
                bool byFamily = groupBy == CardOptions.GroupByFamily;
                var kinds = new List<Kind>();
                foreach (var kind in kindsOf[key])
                {
                    registry.TryGetFamily(kind.Family, out var kindFamily);
                    var kindBlocks = kindTargets[(key, kind.Key)];
                    foreach (string block in kindBlocks) place[block] = (sections.Count, kinds.Count);
                    kinds.Add(new Kind(kind.Key, kind.LabelKey, kindFamily?.ColorToken, kindBlocks));
                }
                sections.Add(new Section(key, LabelKeyOf(key, groupBy, registry), byFamily ? family?.IconKey : null,
                    byFamily ? family?.ColorToken : null, kinds, targetsOf[key]));
            }

            return new CardNavModel(groupBy, sections, targets, place, nav);
        }

        private static List<Run> RunsOf(List<string> targets, Dictionary<string, (int Section, int Kind)> place)
        {
            var runs = new List<Run>();
            int previous = -1;
            foreach (string target in targets)
            {
                int section = place[target].Section;
                if (section != previous) runs.Add(new Run(section, target));
                previous = section;
            }
            return runs;
        }

        private static string LabelKeyOf(string key, string groupBy, BlockRegistry registry)
        {
            if (groupBy == CardOptions.GroupByFamily) return registry.TryGetFamily(key, out var family) ? family.LabelKey : null;
            return FormatLabelKey(key);
        }

        public static string FormatLabelKey(string format)
        {
            switch (format)
            {
                case CardOptions.FormatRead: return CardStrings.Keys.FormatRead;
                case CardOptions.FormatLook: return CardStrings.Keys.FormatLook;
                case CardOptions.FormatWatch: return CardStrings.Keys.FormatWatch;
                case CardOptions.FormatListen: return CardStrings.Keys.FormatListen;
                case CardOptions.FormatModel: return CardStrings.Keys.FormatModel;
                case CardOptions.FormatInteract: return CardStrings.Keys.FormatInteract;
                default: return null;
            }
        }
    }
}
