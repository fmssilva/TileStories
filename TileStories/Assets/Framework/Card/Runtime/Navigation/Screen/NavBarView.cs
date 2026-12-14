using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    // The card's Navigation Bar: its action items (the Guide, DC-43) and its groups bound onto the kit's TsNavBar as it is (DC-97). The
    // first action is the bar's lit item, its face the App tab's Avatar button (S) dressed with the guide's mascot; a tap on it runs its
    // action, a tap on a group jumps to the group's first block, unless GroupIntercept takes it (a page over the blocks: Media's gallery
    // for the Media family, U-MD4b), the group then lit.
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
        private IReadOnlyList<ShownItem> _actions = System.Array.Empty<ShownItem>();
        private NavController _nav;
        private string _place;

        public NavBarView()
        {
            Drawing = new TsNavBar(new CardBarIcons());
            Drawing.Tapped += OnTapped;
            Guide = new TsAvatarButton(AvatarBadgeRule.S) { name = GuideName, pickingMode = PickingMode.Ignore };
            Guide.AddToClassList(GuideClass);
        }

        public const string GuideName = "nav-bar-guide", GuideClass = "poi-card-nav__guide";

        public TsNavBar Drawing { get; }
        public VisualElement Root => Drawing;
        // The groups this card shows (the action items not among them)
        public IReadOnlyList<NavBarRule.Entry> Entries => _entries;
        // The action items before the groups, in the bar's order (the Guide first)
        public IReadOnlyList<ShownItem> Actions => _actions;
        // The Guide's face on the lit item (shown while the bar has an action item)
        public TsAvatarButton Guide { get; }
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
                nav != null && nav.TryGetEntry(block, out var entry) ? entry.Family : null);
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
                // - the stack may not be laid out yet (a rebind from a config edit): read again once the bar has its size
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

        // Jump to group `index` (an index of Entries)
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

        // The sheet's say before a group jumps: true = handled there (the group lit, no jump)
        public System.Func<NavBarRule.Entry, bool> GroupIntercept { get; set; }

        // Run action item `index` (an index of Actions) for the card's place
        public bool TapAction(int index) =>
            index >= 0 && index < _actions.Count && (Intercept?.Invoke(_actions[index].Action) == true
                || PoiCardHost.RunAction(_actions[index].Action, _place, "the card's bar"));

        // The sheet's say before an action item runs: true = handled there (DC-43: the Guide with the card's guide panel in view only
        // focuses its field)
        public System.Func<string, bool> Intercept { get; set; }

        // A tap on the drawing's item `index`: the action items first, then the groups
        private void OnTapped(int index)
        {
            if (index < _actions.Count) TapAction(index);
            else Tap(index - _actions.Count);
        }

        // The first action item is the lit one (the App tab's Highlight, NB-18), its face the Avatar button in the lit disc's place: the
        // disc's own face hides, the button rides in it (it takes no tap: the lit disc's own click runs the action)
        private void ShowGuide()
        {
            bool lit = _actions.Count > 0 && TsNavBar.AppHighlight == TsNavBar.HighlightOne;
            Drawing.Highlight(lit ? 0 : -1);
            if (lit) PoiCardHost.DressGuideFace?.Invoke(Guide.Face);
            if (lit && Guide.parent != Drawing.Hi) Drawing.Hi.Add(Guide);
            else if (!lit) Guide.RemoveFromHierarchy();
            Drawing.HiFace.style.display = lit ? DisplayStyle.None : StyleKeyword.Null;
        }

        // An action item's look: its words under the lit face, its icon the action's (shown only where the face is not)
        private static TsNavBar.ItemLook ActionLook(ShownItem item) => new()
        {
            Words = AppWords.Get(item.Word),
            Icon = item.Icon,
            SelectedIcon = item.Icon,
            IconToken = "--ts-ink-2",
            ChosenToken = "--ts-accent",
            ChosenWordsToken = "--ts-ink",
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
                Icon = item.Icon,
                SelectedIcon = item.SelectedIcon,
                IconToken = NavBarLookRule.IconToken(NavBarRule.IconColour(Settings), item.ColorToken),
                ChosenToken = chosen,
                ChosenWordsToken = selected == CardOptions.NavBarColourGroup ? "--ts-ink" : null,
                DiscInkToken = selected == CardOptions.NavBarColourInk ? "--ts-surface" : NavBarLookRule.InkOn(chosen),
            };
        }

        // The first layout after a Bind: choose again what the card's position says, as a scroll would (OnScrolled)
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
