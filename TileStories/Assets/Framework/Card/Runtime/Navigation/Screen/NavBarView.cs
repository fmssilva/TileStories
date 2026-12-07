using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    // The card's Navigation Bar: its groups and settings bound onto the kit's TsNavBar, a tap jumping to the group's first block.
    public sealed class NavBarView : INavElementView
    {
        public const string ElementKey = "nav_bar";

        private sealed class CardBarIcons : TsNavBar.IIcons
        {
            public VisualElement Create() => CardIcons.Create();
            public void Set(VisualElement icon, string key) => CardIcons.SetKey(icon, key);
            public void Tint(VisualElement icon, Color colour) => CardIcons.Tint(icon, colour);
        }

        private List<NavBarRule.Entry> _entries = new();
        private NavController _nav;

        public NavBarView()
        {
            Drawing = new TsNavBar(new CardBarIcons());
            Drawing.Tapped += index => Tap(index);
        }

        public TsNavBar Drawing { get; }
        public VisualElement Root => Drawing;
        public IReadOnlyList<NavBarRule.Entry> Entries => _entries;
        public CardNavBarSettings Settings { get; private set; }

        public void Bind(CardNavModel model, NavController nav, BlockBindContext context)
        {
            Unbind();
            _nav = nav;
            Drawing.ReduceMotion = context?.ReduceMotion ?? false;
            var navSettings = context?.Settings?.navigation;
            Settings = navSettings?.bar ?? new CardNavBarSettings();
            var items = NavBarRule.Items(navSettings, BlockRegistry.Shared);
            _entries = NavBarRule.Entries(items, model?.Targets, block =>
                nav != null && nav.TryGetEntry(block, out var entry) ? entry.Definition.Family : null);
            var looks = new List<TsNavBar.ItemLook>();
            foreach (var e in _entries) looks.Add(ItemLook(e.Item, context?.Strings));
            Drawing.Show(Look(Settings), looks);
            if (nav != null)
            {
                nav.CurrentBlockChanged += OnCurrentBlockChanged;
                OnCurrentBlockChanged(nav.CurrentBlock);
            }
            else Drawing.Choose(-1);
        }

        public void Unbind()
        {
            if (_nav != null) _nav.CurrentBlockChanged -= OnCurrentBlockChanged;
            _nav = null;
            _entries = new List<NavBarRule.Entry>();
            Drawing.Clear();
        }

        public bool Tap(int index)
        {
            if (index < 0 || index >= _entries.Count || _nav == null) return false;
            return _nav.JumpToBlock(_entries[index].FirstTarget, ElementKey);
        }

        public void SetOverHero(bool overHero) => Drawing.SetOverHero(overHero);

        private static TsNavBar.Look Look(CardNavBarSettings bar) => new()
        {
            Position = NavBarRule.Position(bar),
            Shape = NavBarRule.Shape(bar),
            Fill = NavBarRule.Fill(bar),
            Indicator = NavBarRule.Indicator(bar),
            Depth = NavBarRule.RaisedDepth(bar),
            Labels = NavBarRule.Labels(bar),
            Bold = NavBarRule.BoldChosen(bar),
            ChosenFilled = NavBarRule.ChosenIcon(bar) == CardOptions.NavBarChosenIconFilled,
        };

        private TsNavBar.ItemLook ItemLook(NavBarRule.Item item, CardStrings strings)
        {
            string selected = NavBarRule.SelectedColour(Settings);
            string chosen = selected == CardOptions.NavBarColourInk ? "--ts-ink"
                : selected == CardOptions.NavBarColourGroup && !string.IsNullOrEmpty(item.ColorToken) ? item.ColorToken
                : "--ts-accent";
            return new TsNavBar.ItemLook
            {
                Words = NavBarRule.Words(item, strings),
                Icon = item.Icon,
                SelectedIcon = item.SelectedIcon,
                IconToken = NavBarLookRule.IconToken(NavBarRule.IconColour(Settings), item.ColorToken),
                ChosenToken = chosen,
                ChosenWordsToken = selected == CardOptions.NavBarColourGroup ? "--ts-ink" : null,
                DiscInkToken = selected == CardOptions.NavBarColourInk ? "--ts-surface" : NavBarLookRule.InkOn(chosen),
            };
        }

        private void OnCurrentBlockChanged(string block)
        {
            int index = NavBarRule.EntryOf(_entries, block);
            if (index < 0 && block != null && Drawing.ChosenIndex >= 0) return;
            Drawing.Choose(index);
        }
    }
}
