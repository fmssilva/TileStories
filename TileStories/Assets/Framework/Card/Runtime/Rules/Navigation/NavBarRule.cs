using System.Collections.Generic;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    // The Navigation Bar (_3.3 S4 third round, v5), pure: what NavBarView draws from card_settings.navigation.bar and the card's map.
    //   - Items: the wall's Bar Groups rows, or -- with none -- the framework's six groups (DefaultRows: one per navigable family, in the
    //     families' effective order, AR inside Media and Community inside Play), each with its first family's words, icon and colour
    public static class NavBarRule
    {
        public const int MinEntries = 2;

        public readonly struct Item
        {
            public readonly string Key;
            public readonly IReadOnlyList<ScopeCell> Label;
            public readonly string LabelKey;
            public readonly string Icon;
            public readonly string SelectedIcon;
            public readonly string ColorToken;
            public readonly IReadOnlyList<string> Families;

            public Item(string key, IReadOnlyList<ScopeCell> label, string labelKey, string icon, string selectedIcon, string colorToken,
                IReadOnlyList<string> families)
            {
                Key = key;
                Label = label;
                LabelKey = labelKey;
                Icon = icon;
                SelectedIcon = selectedIcon;
                ColorToken = colorToken;
                Families = families;
            }
        }

        public readonly struct Entry
        {
            public readonly Item Item;
            public readonly IReadOnlyList<string> Targets;
            public string FirstTarget => Targets.Count > 0 ? Targets[0] : null;

            public Entry(Item item, IReadOnlyList<string> targets)
            {
                Item = item;
                Targets = targets;
            }
        }

        public static bool Enabled(CardNavigationSettings nav) => nav?.bar != null && nav.bar.enabled;

        public static List<Item> Items(CardNavigationSettings nav, BlockRegistry registry)
        {
            var rows = nav?.bar?.items;
            if (rows == null || rows.Count == 0) return DefaultItems(nav, registry);
            var items = new List<Item>();
            foreach (var row in rows)
                if (row != null && row.shown && !string.IsNullOrEmpty(row.key)) items.Add(ItemOf(row, registry));
            return items;
        }

        public static readonly IReadOnlyDictionary<string, string> DefaultJoins = new Dictionary<string, string>
        {
            { BuiltInFamilies.Ar, BuiltInFamilies.Visit },
            { BuiltInFamilies.Guides, BuiltInFamilies.Media },
            { BuiltInFamilies.Community, BuiltInFamilies.Play },
        };

        public static Dictionary<string, string> SectionFamilies(CardNavigationSettings nav, BlockRegistry registry)
        {
            var map = new Dictionary<string, string>();
            foreach (var item in Items(nav, registry))
            {
                if (item.Families == null || item.Families.Count == 0) continue;
                foreach (string family in item.Families)
                    if (!map.ContainsKey(family)) map[family] = item.Families[0];
            }
            return map;
        }

        public static List<CardNavBarItem> DefaultRows(CardNavigationSettings nav, BlockRegistry registry)
        {
            var rows = new List<CardNavBarItem>();
            var navigable = new List<FamilyDefinition>();
            foreach (var family in FamiliesInOrder(nav, registry))
                if (family.InNav) navigable.Add(family);
            bool Hosted(FamilyDefinition family) =>
                DefaultJoins.TryGetValue(family.Key, out string host) && navigable.Exists(f => f.Key == host);
            foreach (var family in navigable)
                if (!Hosted(family)) rows.Add(new CardNavBarItem { key = family.Key, families = new List<string> { family.Key } });
            foreach (var family in navigable)
                if (Hosted(family)) rows.Find(row => row.key == DefaultJoins[family.Key]).families.Add(family.Key);
            return rows;
        }

        public static List<Item> DefaultItems(CardNavigationSettings nav, BlockRegistry registry)
        {
            var items = new List<Item>();
            foreach (var row in DefaultRows(nav, registry)) items.Add(ItemOf(row, registry));
            return items;
        }

        public static Item ItemOf(CardNavBarItem row, BlockRegistry registry)
        {
            var families = row.families ?? new List<string>();
            FamilyDefinition first = null;
            foreach (string key in families)
                if (registry != null && registry.TryGetFamily(key, out first)) break;
            string icon = !string.IsNullOrEmpty(row.icon) ? row.icon : first?.IconKey;
            string selected = !string.IsNullOrEmpty(row.icon_selected) ? row.icon_selected : icon;
            string colour = !string.IsNullOrEmpty(row.color) ? row.color : first?.ColorToken;
            return new Item(row.key, row.label, string.IsNullOrEmpty(first?.LabelKey) ? null : first.LabelKey, icon, selected, colour, families);
        }

        public static List<Entry> Entries(IReadOnlyList<Item> items, IReadOnlyList<string> targets, System.Func<string, string> familyOf,
            ICollection<string> present = null)
        {
            var entries = new List<Entry>();
            if (items == null || targets == null || familyOf == null) return entries;
            var ofItem = new List<string>[items.Count];
            for (int i = 0; i < items.Count; i++) ofItem[i] = new List<string>();
            foreach (string target in targets)
            {
                int at = ItemOfFamily(items, familyOf(target));
                if (at >= 0) ofItem[at].Add(target);
            }
            for (int i = 0; i < items.Count; i++)
                if (ofItem[i].Count > 0 || present != null && items[i].Families != null && items[i].Families.Count > 0 && present.Contains(items[i].Families[0]))
                    entries.Add(new Entry(items[i], ofItem[i]));
            return entries;
        }

        public static int EntryOf(IReadOnlyList<Entry> entries, string block)
        {
            if (entries == null || block == null) return -1;
            for (int i = 0; i < entries.Count; i++)
                foreach (string target in entries[i].Targets)
                    if (target == block) return i;
            return -1;
        }

        public static int ItemOfFamily(IReadOnlyList<Item> items, string family)
        {
            if (items == null || family == null) return -1;
            for (int i = 0; i < items.Count; i++)
                if (items[i].Families != null)
                    foreach (string key in items[i].Families)
                        if (key == family) return i;
            return -1;
        }

        public static bool Shows(CardNavigationSettings nav, bool cardShowsNavigation, int entries) =>
            Enabled(nav) && cardShowsNavigation && entries >= MinEntries;

        public static string Words(Item item, CardStrings strings)
        {
            if (item.Label != null && item.Label.Count > 0)
            {
                string own = (strings != null ? new WordAt(strings.Language, strings.Audience) : WordAt.Author).Of(item.Label);
                if (!string.IsNullOrWhiteSpace(own)) return own;
            }
            if (item.LabelKey != null && strings != null)
            {
                string words = strings.Get(item.LabelKey);
                if (!string.IsNullOrWhiteSpace(words)) return words;
            }
            return item.Key;
        }

        public static string Position(CardNavBarSettings bar) =>
            bar?.position == CardOptions.NavBarUnderTitle ? CardOptions.NavBarTop : Pick(bar?.position, CardOptions.NavBarPositions, CardOptions.NavBarBottom);
        public static bool AtBottom(CardNavBarSettings bar) => Position(bar) == CardOptions.NavBarBottom;
        public static string Shape(CardNavBarSettings bar) => Pick(bar?.shape, CardOptions.NavBarShapes, CardOptions.NavBarFloating);
        public static bool Floating(CardNavBarSettings bar) => Shape(bar) == CardOptions.NavBarFloating;
        public static string Fill(CardNavBarSettings bar) => Pick(bar?.fill, CardOptions.NavBarFills, CardOptions.NavBarSolid);
        public static string Indicator(CardNavBarSettings bar) => Pick(bar?.indicator, CardOptions.NavBarIndicators, CardOptions.NavBarIndicatorRaised);
        public static bool Raised(CardNavBarSettings bar) => Indicator(bar) == CardOptions.NavBarIndicatorRaised;
        public static string ChosenIcon(CardNavBarSettings bar) => Pick(bar?.chosen_icon, CardOptions.NavBarChosenIcons, CardOptions.NavBarChosenIconFilled);
        public static string Labels(CardNavBarSettings bar) => Pick(bar?.labels, CardOptions.NavBarLabels, CardOptions.NavBarLabelsIconAndText);
        public static string SelectedColour(CardNavBarSettings bar) =>
            Pick(bar?.selected_color, CardOptions.NavBarSelectedColours, CardOptions.NavBarColourGroup);
        public static string IconColour(CardNavBarSettings bar) => Pick(bar?.icon_color, CardOptions.NavBarIconColours, CardOptions.NavBarIconGroup);

        public static bool BoldChosen(CardNavBarSettings bar) => bar?.bold_selected ?? true;
        public static string Show(CardNavBarSettings bar) => Pick(bar?.show, CardOptions.NavBarShows, CardOptions.NavBarShowAlways);
        public static string HideOnScroll(CardNavBarSettings bar) => Pick(bar?.hide_on_scroll, CardOptions.NavBarHides, CardOptions.NavBarHideNever);
        public static bool HidesWhileScrolling(CardNavBarSettings bar) => HideOnScroll(bar) == CardOptions.NavBarHideDown;
        public static string StickyAction(CardNavBarSettings bar) => Pick(bar?.sticky_action, CardOptions.NavBarStickyActions, CardOptions.NavBarStickyAuto);

        public static bool StickyActionShown(CardNavigationSettings nav)
        {
            if (!Enabled(nav)) return true;
            string sticky = StickyAction(nav.bar);
            return sticky == CardOptions.NavBarStickyShown || sticky == CardOptions.NavBarStickyAuto && !AtBottom(nav.bar);
        }

        public static bool OverHero(bool atBottom, float barTop, float barBottom, float heroBottom, float margin) =>
            !float.IsNaN(heroBottom) && (atBottom ? barTop : barBottom) < heroBottom - margin;

        public static bool ClearsHeroFoot(CardNavigationSettings nav) =>
            Enabled(nav) && AtBottom(nav.bar) && Show(nav.bar) == CardOptions.NavBarShowAlways;

        public static bool ChosenDisc(CardNavBarSettings bar) =>
            NavBarLookRule.ChosenDisc(Raised(bar), ChosenIcon(bar) == CardOptions.NavBarChosenIconFilled, Labels(bar));

        private static string Pick(string value, string[] options, string fallback)
        {
            foreach (string option in options)
                if (option == value) return value;
            return fallback;
        }

        private static List<FamilyDefinition> FamiliesInOrder(CardNavigationSettings nav, BlockRegistry registry)
        {
            var families = registry != null ? new List<FamilyDefinition>(registry.Families) : new List<FamilyDefinition>();
            int OrderOf(FamilyDefinition family)
            {
                if (nav?.families != null)
                    foreach (var row in nav.families)
                        if (row != null && row.family == family.Key) return row.order;
                return family.Order;
            }
            for (int i = 1; i < families.Count; i++)
            {
                var family = families[i];
                int order = OrderOf(family);
                int at = i;
                while (at > 0 && OrderOf(families[at - 1]) > order) { families[at] = families[at - 1]; at--; }
                families[at] = family;
            }
            return families;
        }
    }
}
