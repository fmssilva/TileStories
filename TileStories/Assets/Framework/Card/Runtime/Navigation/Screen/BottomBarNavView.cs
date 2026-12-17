using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Card
{
    // The bottom bar (_3.2 section 5.2, B1): up to Bar Slots icon tabs sharing the width; the rest under More, a list above the bar or the
    // wall's Menu (NavOntologyRule.SectionsInBar); the section read is marked, More shows an overflow section; the list is a client of
    // the card's overlay owner (CardMenuOverlay). Views only; bar_sheet is a thin subclass (the protected members are its hooks).
    public abstract class BottomBarNavView : INavElementView
    {
        public const string MoreOpenClass = "nav-bar--more-open";
        public const string MoreListKey = "more_list";

        public VisualElement Root { get; }
        public VisualElement Bar { get; }
        public VisualElement MoreList { get; }
        public IReadOnlyList<NavTab> Items => _items.Shown;
        public NavTab More { get; }
        public IReadOnlyList<NavTab> MoreRows => _rows.Shown;
        public bool HasMore { get; private set; }
        public bool MoreOpen { get; private set; }
        public int CurrentIndex { get; private set; } = -1;
        public VisualElement MoreArrow { get; }

        protected string ElementKey { get; }
        protected NavController Nav => _nav;
        protected CardMenuOverlay Overlay => _overlay;

        private readonly ElementPool<NavTab> _items;
        private readonly ElementPool<NavTab> _rows;
        private readonly NavTint _tint;
        private NavController _nav;
        private CardMenuOverlay _overlay;
        private CardNavModel _model;
        private CardStrings _strings;
        private string _labels;

        protected BottomBarNavView(string elementKey)
        {
            ElementKey = elementKey;
            Root = new VisualElement { name = "nav-" + elementKey.Replace('_', '-') };
            Root.AddToClassList("nav-bar");
            MoreList = new VisualElement { name = "nav-bottom-bar-more-list" };
            MoreList.AddToClassList("nav-bar__more-list");
            TsSurface.Strip(MoreList, false);
            Bar = new VisualElement { name = "nav-bottom-bar-items" };
            Bar.AddToClassList("nav-bar__items");
            Root.Add(MoreList);
            Root.Add(Bar);
            _items = new ElementPool<NavTab>(index => Slot(NavTab.Create("nav-bottom-bar-item-", index, true, () => Tap(index))),
                tab => tab.Button.RemoveFromHierarchy());
            _rows = new ElementPool<NavTab>(index => Row(NavTab.Create("nav-bottom-bar-more-row-", index, true, () => Tap(_items.Shown.Count + index))),
                tab => tab.Button.RemoveFromHierarchy());
            More = Slot(NavTab.Create("nav-bottom-bar-more", 0, true, OpenMore));
            More.Button.name = "nav-bottom-bar-more";
            CardIconKeys.Set(More.Icon, CardIconKeys.More);
            MoreArrow = CardIconKeys.Slot();
            CardIconKeys.Set(MoreArrow, CardIconKeys.OpenBlock);
            MoreArrow.AddToClassList("nav-bar__arrow");
            More.Button.Add(MoreArrow);
            _tint = new NavTint(Root);
            ShowMore(false);
        }

        public virtual void Bind(CardNavModel model, NavController nav, BlockBindContext context)
        {
            Unbind();
            _nav = nav;
            _overlay = context?.Overlay;
            _model = model;
            _strings = context?.Strings;
            _labels = context?.Settings?.navigation?.labels;
            foreach (var section in model.BarSections)
            {
                var tab = _items.Take();
                Fill(tab, section, _strings, _labels, alwaysWords: false);
                Bar.Add(tab.Button);
            }
            HasMore = model.MoreSections.Count > 0;
            if (HasMore)
            {
                Bar.Add(More.Button);
                foreach (var section in model.MoreSections)
                {
                    var row = _rows.Take();
                    Fill(row, section, _strings, _labels, alwaysWords: true);
                    MoreList.Add(row.Button);
                }
            }
            nav.CurrentChanged += OnCurrentChanged;
            OnCurrentChanged(nav.Current);
        }

        public virtual void Unbind()
        {
            if (_nav != null) _nav.CurrentChanged -= OnCurrentChanged;
            _overlay?.Close(MoreListKey);
            _nav = null;
            _overlay = null;
            _model = null;
            _strings = null;
            _items.ReleaseAll();
            _rows.ReleaseAll();
            More.Button.RemoveFromHierarchy();
            _tint.Clear();
            HasMore = false;
            CurrentIndex = -1;
            ShowMore(false);
        }

        public virtual void OpenMore()
        {
            if (!HasMore) return;
            if (_overlay != null && _overlay.HasMenu)
            {
                _overlay.OpenMenu();
                return;
            }
            if (MoreOpen)
            {
                CloseMore();
                return;
            }
            ShowMore(true);
            _overlay?.Open(MoreListKey, null, () => ShowMore(false));
        }

        public virtual void Tap(int section) => JumpTo(section);

        protected void JumpTo(int section)
        {
            CloseMore();
            _nav?.JumpTo(section, ElementKey);
        }

        protected void CloseMore()
        {
            if (_overlay != null && _overlay.OpenKey == MoreListKey) _overlay.Close();
            else ShowMore(false);
        }

        private void ShowMore(bool open)
        {
            MoreOpen = open;
            MoreList.style.display = open ? DisplayStyle.Flex : DisplayStyle.None;
            Root.EnableInClassList(MoreOpenClass, open);
        }

        private void Fill(NavTab tab, CardNavModel.Section section, CardStrings strings, string labels, bool alwaysWords)
        {
            tab.Label.text = SectionWords(section, strings);
            tab.Button.tooltip = tab.Label.text;
            bool hasIcon = section.IconKey != null;
            CardIconKeys.Set(tab.Icon, section.IconKey);
            ShowLabels(tab, hasIcon, labels, alwaysWords);
            _tint.Icon(tab.Icon, section.ColorToken);
        }

        private void ShowLabels(NavTab tab, bool hasIcon, string labels, bool alwaysWords)
        {
            tab.Icon.style.display = NavLabelRule.ShowsIcon(labels, hasIcon) ? DisplayStyle.Flex : DisplayStyle.None;
            tab.Label.style.display = alwaysWords || NavLabelRule.ShowsWords(labels, hasIcon) ? DisplayStyle.Flex : DisplayStyle.None;
        }

        protected virtual void OnCurrentChanged(int index)
        {
            CurrentIndex = index;
            foreach (var tab in _items.Shown) tab.Button.EnableInClassList(NavTab.CurrentClass, tab.Index == index);
            foreach (var row in _rows.Shown) row.Button.EnableInClassList(NavTab.CurrentClass, _items.Shown.Count + row.Index == index);
            More.Button.EnableInClassList(NavTab.CurrentClass, MoreMarks(index));
            ShowMoreSlot(index);
        }

        private void ShowMoreSlot(int index)
        {
            if (!HasMore || _model == null) return;
            bool standsFor = MoreMarks(index) && index < _model.Sections.Count;
            var section = standsFor ? _model.Sections[index] : null;
            string words = section != null ? SectionWords(section, _strings) : _strings?.Get(CardStrings.Keys.NavMore) ?? "";
            More.Label.text = words;
            More.Button.tooltip = words;
            CardIconKeys.Set(More.Icon, section != null ? section.IconKey : CardIconKeys.More);
            _tint.Icon(More.Icon, section?.ColorToken);
            ShowLabels(More, hasIcon: section == null || section.IconKey != null, _labels, alwaysWords: false);
            MoreArrow.style.display = section != null ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private static string SectionWords(CardNavModel.Section section, CardStrings strings)
        {
            string words = section.LabelKey != null && strings != null ? strings.Get(section.LabelKey) : "";
            return string.IsNullOrEmpty(words) ? section.Key : words;
        }

        private bool MoreMarks(int index) => HasMore && index >= _items.Shown.Count;

        private static NavTab Slot(NavTab tab)
        {
            tab.Button.AddToClassList("nav-bar__item");
            return tab;
        }

        private static NavTab Row(NavTab tab)
        {
            tab.Button.AddToClassList("nav-bar__more-row");
            return tab;
        }
    }
}
