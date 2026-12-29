using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Card
{
    // The facet chips of a card's menu: reading time, needs, formats, Clear.
    // NavFacetRule decides; this view draws the chips and holds the visitor's NavFacets for the card.
    // A chip on shows a border and bolder words, never colour alone.
    public sealed class NavFacetBar
    {
        public const string ClearClass = "nav-facets__clear";

        public VisualElement Root { get; }
        public NavStrip Strip { get; }
        public NavFacets Facets { get; } = new();
        public IReadOnlyList<NavChip> Chips => _chips.Shown;
        public IReadOnlyList<NavFacetRule.Chip> Offered => _offered;
        public bool HasClear => _chips.Shown.Count > _offered.Count;
        public event Action Changed;

        private readonly ElementPool<NavChip> _chips;
        private readonly Dictionary<string, BlockFacts> _facts = new();
        private List<BlockFacts> _card = new();
        private List<NavFacetRule.Chip> _offered = new();
        private CardStrings _strings;

        public NavFacetBar(string name)
        {
            Root = new VisualElement { name = name };
            Root.AddToClassList("nav-facets");
            Strip = new NavStrip(name, "nav-facets__viewport", "nav-facets__row");
            Root.Add(Strip.Viewport);
            _chips = new ElementPool<NavChip>(index => NewChip(name, index), chip => chip.Button.RemoveFromHierarchy());
            Root.style.display = DisplayStyle.None;
        }

        public void Bind(CardNavModel model, NavController nav, BlockBindContext context)
        {
            Unbind();
            _strings = context?.Strings;
            var at = context?.At ?? WordAt.Author;
            foreach (string block in model.Targets)
            {
                if (!nav.TryGetEntry(block, out var entry)) continue;
                var facts = NavFacetRule.FactsOf(entry.Definition, ReadingTimeRule.Minutes(entry.Definition, entry.Instance, at));
                _facts[block] = facts;
                _card.Add(facts);
            }
            Redraw();
        }

        public void Unbind()
        {
            _strings = null;
            _facts.Clear();
            _card = new List<BlockFacts>();
            _offered = new List<NavFacetRule.Chip>();
            Facets.Clear();
            _chips.ReleaseAll();
            Root.style.display = DisplayStyle.None;
        }

        public BlockFacts FactsOf(string block) => _facts.TryGetValue(block, out var facts) ? facts : default;

        public List<string> Passing(IReadOnlyList<string> blocks) => NavFacetRule.Passing(blocks, FactsOf, Facets);

        public void Tap(int index)
        {
            if (index < 0 || index >= _chips.Shown.Count) return;
            if (index < _offered.Count) _offered[index].Toggle(Facets);
            else Facets.Clear();
            Redraw();
            Changed?.Invoke();
        }

        private void Redraw()
        {
            _chips.ReleaseAll();
            _offered = NavFacetRule.Chips(_card, Facets);
            foreach (var chip in _offered) Fill(_chips.Take(), chip);
            if (Facets.IsActive) FillClear(_chips.Take());
            Root.style.display = _chips.Shown.Count > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            foreach (var chip in _chips.Shown) Strip.Row.Add(chip.Button);
            Strip.Reset();
        }

        private void Fill(NavChip chip, NavFacetRule.Chip offered)
        {
            string words = Words(NavFacetRule.LabelKeyOf(offered), offered.Value);
            if (offered.Dimension == NavFacetRule.Dimension.Time) words = string.Format(CultureInfo.InvariantCulture, words, offered.Minutes);
            chip.Label.text = words;
            chip.Button.tooltip = words;
            chip.Button.EnableInClassList(NavChip.CurrentClass, offered.Active);
            chip.Button.EnableInClassList(ClearClass, false);
        }

        private void FillClear(NavChip chip)
        {
            chip.Label.text = Words(CardStrings.Keys.NavFacetClear, "");
            chip.Button.tooltip = chip.Label.text;
            chip.Button.EnableInClassList(NavChip.CurrentClass, false);
            chip.Button.EnableInClassList(ClearClass, true);
        }

        private string Words(string key, string fallback)
        {
            string words = key != null && _strings != null ? _strings.Get(key) : "";
            return string.IsNullOrEmpty(words) ? fallback : words;
        }

        private NavChip NewChip(string name, int index)
        {
            var chip = NavChip.Create(name + "-chip-", index, () => Tap(index));
            chip.Dot.style.display = DisplayStyle.None;
            NavCount.Set(chip.Count, false, 0);
            return chip;
        }
    }
}
