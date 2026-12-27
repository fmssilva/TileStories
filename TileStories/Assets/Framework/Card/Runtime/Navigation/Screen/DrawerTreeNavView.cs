// The drawer_tree element: the card's outline in a drawer (_3.2 section 5.3).
// Every section with its block count, its kinds under it; a tap jumps (any block in two levels); the one being read marked twice.
// Its head is the kit Top bar In panel (title + ✕; U-CL-CARD-2); facet chips narrow the outline in place.
using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class DrawerTreeNavView : INavElementView
    {
        public const string KindRowClass = "nav-drawer__kind";

        public VisualElement Root { get; }
        public TsTopBar Header { get; }
        public NavFacetBar Facets { get; }
        public ScrollView List { get; }
        public IReadOnlyList<NavTab> SectionRows => _sections.Shown;
        public IReadOnlyList<(NavTab Row, int Section, CardNavModel.Kind Kind)> KindRows => _kindRows;

        private readonly ElementPool<NavTab> _sections;
        private readonly ElementPool<NavTab> _kinds;
        private readonly List<(NavTab Row, int Section, CardNavModel.Kind Kind)> _kindRows = new();
        private readonly List<int> _sectionOfRow = new();
        private readonly List<List<string>> _passingOfSection = new();
        private readonly List<List<string>> _passingOfKind = new();
        private readonly NavTint _tint;
        private CardNavModel _model;
        private NavController _nav;
        private CardMenuOverlay _overlay;
        private CardStrings _strings;

        public DrawerTreeNavView()
        {
            Root = new VisualElement { name = "nav-drawer-tree" };
            Root.AddToClassList("nav-drawer");
            Header = new TsTopBar(() => _overlay?.Close(), null, null) { name = "nav-drawer-bar", Form = TsTopBar.InPanel, Inset = true };
            Header.Close.name = "nav-drawer-close";
            Facets = new NavFacetBar("nav-drawer-facets");
            Facets.Changed += Draw;
            List = new ScrollView(ScrollViewMode.Vertical)
            {
                name = "nav-drawer-list",
                verticalScrollerVisibility = ScrollerVisibility.Hidden,
                horizontalScrollerVisibility = ScrollerVisibility.Hidden,
            };
            List.AddToClassList("nav-drawer__list");
            Root.Add(Header);
            Root.Add(Facets.Root);
            Root.Add(List);
            _sections = new ElementPool<NavTab>(index => Row(NavTab.Create("nav-drawer-section-", index, true, () => PickSection(index)), "nav-drawer__section"),
                tab => tab.Button.RemoveFromHierarchy());
            _kinds = new ElementPool<NavTab>(index => Row(NavTab.Create("nav-drawer-kind-", index, false, () => PickKind(index)), KindRowClass),
                tab => tab.Button.RemoveFromHierarchy());
            _tint = new NavTint(Root);
        }

        public void Bind(CardNavModel model, NavController nav, BlockBindContext context)
        {
            Unbind();
            _model = model;
            _nav = nav;
            _overlay = context?.Overlay;
            _strings = context?.Strings;
            Header.SetTitle(_strings?.Get(CardStrings.Keys.NavMenu) ?? "");
            Header.Close.Label = _strings?.Get(CardStrings.Keys.Close) ?? "";
            Facets.Bind(model, nav, context);
            nav.CurrentBlockChanged += OnCurrentBlockChanged;
            Draw();
        }

        public void Unbind()
        {
            if (_nav != null) _nav.CurrentBlockChanged -= OnCurrentBlockChanged;
            Facets.Unbind();
            _nav = null;
            _model = null;
            _overlay = null;
            _strings = null;
            ClearRows();
        }

        private void Draw()
        {
            if (_model == null) return;
            ClearRows();
            for (int s = 0; s < _model.Sections.Count; s++)
            {
                var section = _model.Sections[s];
                var passing = Facets.Passing(section.Targets);
                if (passing.Count == 0) continue;
                var row = _sections.Take();
                _sectionOfRow.Add(s);
                _passingOfSection.Add(passing);
                row.Label.text = Words(section.LabelKey, section.Key, _strings);
                row.Button.tooltip = row.Label.text;
                CardIconKeys.Set(row.Icon, section.IconKey);
                row.Icon.style.display = section.IconKey != null ? DisplayStyle.Flex : DisplayStyle.None;
                _tint.Icon(row.Icon, section.ColorToken);
                NavCount.Set(row.Count, true, passing.Count);
                List.Add(row.Button);
                var kinds = new List<(CardNavModel.Kind Kind, List<string> Passing)>();
                foreach (var kind in section.Kinds)
                {
                    var ofKind = Facets.Passing(kind.Targets);
                    if (ofKind.Count > 0) kinds.Add((kind, ofKind));
                }
                if (!NavOntologyRule.OffersAKindChoice(kinds.Count)) continue;
                foreach (var (kind, ofKind) in kinds)
                {
                    var kindRow = _kinds.Take();
                    kindRow.Label.text = Words(kind.LabelKey, kind.Key, _strings);
                    kindRow.Button.tooltip = kindRow.Label.text;
                    NavCount.Set(kindRow.Count, true, ofKind.Count);
                    List.Add(kindRow.Button);
                    _kindRows.Add((kindRow, s, kind));
                    _passingOfKind.Add(ofKind);
                }
            }
            List.scrollOffset = UnityEngine.Vector2.zero;
            OnCurrentBlockChanged(_nav?.CurrentBlock);
        }

        private void ClearRows()
        {
            _sections.ReleaseAll();
            _kinds.ReleaseAll();
            _kindRows.Clear();
            _sectionOfRow.Clear();
            _passingOfSection.Clear();
            _passingOfKind.Clear();
            _tint.Clear();
        }

        public int SectionOf(int row) => row >= 0 && row < _sectionOfRow.Count ? _sectionOfRow[row] : -1;

        public void PickSection(int index)
        {
            if (_model == null || index < 0 || index >= _sectionOfRow.Count) return;
            if (Facets.Facets.IsActive) _nav?.JumpToBlock(_passingOfSection[index][0], BuiltInNavElements.DrawerTree);
            else _nav?.JumpTo(_sectionOfRow[index], BuiltInNavElements.DrawerTree);
        }

        public void PickKind(int index)
        {
            if (index < 0 || index >= _kindRows.Count) return;
            _nav?.JumpToBlock(_passingOfKind[index][0], BuiltInNavElements.DrawerTree);
        }

        private void OnCurrentBlockChanged(string block)
        {
            if (_model == null) return;
            int section = _model.SectionOf(block);
            var kind = _model.KindOf(block);
            if (section < 0) section = _nav?.Current ?? -1;
            for (int i = 0; i < _sections.Shown.Count; i++)
                _sections.Shown[i].Button.EnableInClassList(NavTab.CurrentClass, _sectionOfRow[i] == section);
            foreach (var (row, s, k) in _kindRows) row.Button.EnableInClassList(NavTab.CurrentClass, s == section && ReferenceEquals(k, kind));
        }

        private static string Words(string labelKey, string key, CardStrings strings)
        {
            string words = labelKey != null && strings != null ? strings.Get(labelKey) : "";
            return string.IsNullOrEmpty(words) ? key : words;
        }

        private static NavTab Row(NavTab tab, string rowClass)
        {
            tab.Button.AddToClassList("nav-drawer__row");
            tab.Button.AddToClassList(rowClass);
            return tab;
        }
    }
}
