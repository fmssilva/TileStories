using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    // The card's Navigation Bar bound onto the kit's TsNavBar.
    public sealed class NavBarView : INavElementView
    {
        public const string ElementKey = "nav_bar";

        private List<NavBarRule.Entry> _entries = new();
        private IReadOnlyList<ShownItem> _actions = System.Array.Empty<ShownItem>();
        private NavController _nav;
        private string _place;

        public NavBarView()
        {
            Drawing = new TsNavBar { Halo = true };
            Drawing.AddToClassList(TsSurface.OverContentClass);
            Drawing.Tapped += OnTapped;
            Guide = new TsAvatarButton(AvatarBadgeRule.S) { name = GuideName, pickingMode = PickingMode.Ignore };
            Guide.AddToClassList(GuideClass);
        }

        public const string GuideName = "nav-bar-guide", GuideClass = "poi-card-nav__guide";

        public TsNavBar Drawing { get; }
        public VisualElement Root => Drawing;
        public IReadOnlyList<NavBarRule.Entry> Entries => _entries;
        public IReadOnlyList<ShownItem> Actions => _actions;
        public TsAvatarButton Guide { get; }
        public CardNavBarSettings Settings { get; private set; }

        public void Bind(CardNavModel model, NavController nav, BlockBindContext context)
        {
            Unbind();
            _nav = nav;
            var navSettings = context?.Settings?.navigation;
            Settings = navSettings?.bar ?? new CardNavBarSettings();
            var items = NavBarRule.Items(navSettings, BlockRegistry.Shared);
            _entries = NavBarRule.Entries(items, model?.Targets, block =>
                nav != null && nav.TryGetEntry(block, out var entry) ? entry.Family : null,
                context?.PlaceMedia?.Items?.Count > 0 ? new[] { BuiltInFamilies.Media } : null);
            _actions = model?.Actions ?? System.Array.Empty<ShownItem>();
            _place = context?.Poi?.id;
            var looks = new List<TsNavBar.ItemLook>();
            foreach (var a in _actions) looks.Add(ActionLook(a));
            foreach (var e in _entries) looks.Add(ItemLook(e.Item, context?.Strings));
            Drawing.Show(Look(Settings), looks);
            for (int i = 0; i < _actions.Count; i++) Drawing.Items[i].Button.tooltip = AppWords.Get(_actions[i].Word);
            ShowGuide();
            if (nav != null)
            {
                nav.CurrentBlockChanged += OnCurrentBlockChanged;
                nav.Scrolled += OnScrolled;
                OnCurrentBlockChanged(nav.CurrentBlock);
                Drawing.RegisterCallback<GeometryChangedEvent>(OnLaidOut);
            }
            else Drawing.Choose(-1);
        }

        public void Unbind()
        {
            Drawing.UnregisterCallback<GeometryChangedEvent>(OnLaidOut);
            if (_nav != null)
            {
                _nav.CurrentBlockChanged -= OnCurrentBlockChanged;
                _nav.Scrolled -= OnScrolled;
            }
            _nav = null;
            _entries = new List<NavBarRule.Entry>();
            _actions = System.Array.Empty<ShownItem>();
            Drawing.Clear();
            ShowGuide();
        }

        public bool Tap(int index)
        {
            if (index < 0 || index >= _entries.Count || _nav == null) return false;
            if (GroupIntercept?.Invoke(_entries[index]) == true)
            {
                Drawing.Choose(index + _actions.Count);
                return true;
            }
            return _nav.JumpToBlock(_entries[index].FirstTarget, ElementKey);
        }

        public System.Func<NavBarRule.Entry, bool> GroupIntercept { get; set; }

        public bool TapAction(int index) =>
            index >= 0 && index < _actions.Count && (Intercept?.Invoke(_actions[index].Action) == true
                || PoiCardHost.RunAction(_actions[index].Action, _place, "the card's bar"));

        public System.Func<string, bool> Intercept { get; set; }

        private void OnTapped(int index)
        {
            if (index < _actions.Count) TapAction(index);
            else Tap(index - _actions.Count);
        }

        private void ShowGuide()
        {
            bool lit = _actions.Count > 0 && TsNavBar.AppHighlight == TsNavBar.HighlightOne;
            Drawing.Highlight(lit ? 0 : -1);
            if (lit) PoiCardHost.DressGuideFace?.Invoke(Guide.Face);
            if (lit && Guide.parent != Drawing.Hi) Drawing.Hi.Add(Guide);
            else if (!lit) Guide.RemoveFromHierarchy();
            Drawing.HiFace.style.display = lit ? DisplayStyle.None : StyleKeyword.Null;
        }

        private static TsNavBar.ItemLook ActionLook(ShownItem item) => new()
        {
            Words = AppWords.Get(item.Word),
            Icon = item.Icon,
            SelectedIcon = item.Icon,
            IconToken = "--ts-ink-2",
            ChosenToken = "--ts-accent",
            DiscInkToken = NavBarLookRule.InkOn("--ts-accent"),
        };

        public void SetOverHero(bool overHero) => Drawing.SetOverHero(overHero);

        private static TsNavBar.Look Look(CardNavBarSettings bar) => new()
        {
            Position = NavBarRule.Position(bar),
            Shape = NavBarRule.Shape(bar),
            Fill = NavBarRule.Fill(bar),
            Indicator = NavBarRule.Indicator(bar),
            Depth = TsNavBar.AppDepth,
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
                Icon = CardIconKeys.KitKeyOf(item.Icon),
                SelectedIcon = CardIconKeys.KitKeyOf(item.SelectedIcon),
                IconToken = NavBarLookRule.IconToken(NavBarRule.IconColour(Settings), item.ColorToken),
                ChosenToken = chosen,
                DiscInkToken = selected == CardOptions.NavBarColourInk ? "--ts-surface" : NavBarLookRule.InkOn(chosen),
            };
        }

        private void OnLaidOut(GeometryChangedEvent _)
        {
            Drawing.UnregisterCallback<GeometryChangedEvent>(OnLaidOut);
            OnScrolled();
        }

        private void OnScrolled()
        {
            if (_nav == null || _nav.IsJumping) return;
            if (!_nav.InSections)
            {
                if (Drawing.ChosenIndex >= 0) Drawing.Choose(-1);
            }
            else if (Drawing.ChosenIndex < 0) OnCurrentBlockChanged(_nav.CurrentBlock);
        }

        public void ChooseFamily(string family)
        {
            int index = _entries.FindIndex(e => e.Item.Families != null && e.Item.Families.Count > 0 && e.Item.Families[0] == family);
            if (index >= 0) Drawing.Choose(index + _actions.Count);
            else if (_nav != null) OnCurrentBlockChanged(_nav.CurrentBlock);
        }

        private void OnCurrentBlockChanged(string block)
        {
            if (_nav != null && !_nav.IsJumping && !_nav.InSections)
            {
                Drawing.Choose(-1);
                return;
            }
            int index = NavBarRule.EntryOf(_entries, block);
            if (index < 0 && block != null && Drawing.ChosenIndex >= 0) return;
            Drawing.Choose(index < 0 ? -1 : index + _actions.Count);
        }
    }
}
