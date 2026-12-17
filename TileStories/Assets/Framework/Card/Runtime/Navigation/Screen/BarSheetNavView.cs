using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Card
{
    // The bar_sheet navigation element (_3.2 section 5.2, B3): the bottom bar whose current family, tapped again, opens a list of its
    // KINDS above the bar (BarSheetRule; no long-press, WCAG 2.5.7), each jumping to its first block; a thin subclass of the bar whose
    // list is a client of the card's overlay owner (CardMenuOverlay): it closes on Back, a jump, a scroll, another menu and every rebind.
    public sealed class BarSheetNavView : BottomBarNavView
    {
        public const string KindsOpenClass = "nav-bar--kinds-open";
        public const string KindsListKey = "kinds_list";

        public VisualElement KindsList { get; }
        public IReadOnlyList<NavTab> KindRows => _kindRows.Shown;
        public bool KindsOpen { get; private set; }
        public int KindsSection { get; private set; } = -1;
        public IReadOnlyList<(NavTab Slot, VisualElement Arrow)> Arrows => _arrows;

        private readonly ElementPool<NavTab> _kindRows;
        private readonly List<(NavTab Slot, VisualElement Arrow)> _arrows = new();
        private CardNavModel _model;
        private CardStrings _strings;

        public BarSheetNavView() : base(BuiltInNavElements.BarSheet)
        {
            KindsList = new VisualElement { name = "nav-bar-sheet-kinds" };
            KindsList.AddToClassList("nav-bar__more-list");
            TsSurface.Strip(KindsList, false);
            Root.Insert(Root.IndexOf(Bar), KindsList);
            _kindRows = new ElementPool<NavTab>(index => KindRow(NavTab.Create("nav-bar-sheet-kind-", index, false, () => PickKind(index))),
                tab => tab.Button.RemoveFromHierarchy());
            ShowKinds(false, -1);
        }

        public override void Bind(CardNavModel model, NavController nav, BlockBindContext context)
        {
            base.Bind(model, nav, context);
            _model = model;
            _strings = context?.Strings;
            foreach (var slot in Items)
            {
                var arrow = CardIconKeys.Slot();
                CardIconKeys.Set(arrow, CardIconKeys.OpenBlock);
                arrow.AddToClassList("nav-bar__arrow");
                slot.Button.Add(arrow);
                _arrows.Add((slot, arrow));
            }
            ShowArrows(CurrentIndex);
        }

        public override void Unbind()
        {
            CloseKinds();
            _kindRows.ReleaseAll();
            foreach (var (_, arrow) in _arrows) arrow.RemoveFromHierarchy();
            _arrows.Clear();
            _model = null;
            _strings = null;
            base.Unbind();
        }

        public override void OpenMore()
        {
            CloseKinds();
            base.OpenMore();
        }

        public override void Tap(int section)
        {
            if (_model != null && section >= 0 && section < _model.Sections.Count
                && BarSheetRule.OpensKinds(section, CurrentIndex, _model.Sections[section].Kinds.Count))
            {
                if (KindsOpen && KindsSection == section) CloseKinds();
                else OpenKinds(section);
                return;
            }
            CloseKinds();
            JumpTo(section);
        }

        protected override void OnCurrentChanged(int index)
        {
            base.OnCurrentChanged(index);
            ShowArrows(index);
        }

        private void OpenKinds(int section)
        {
            CloseMore();
            CloseKinds();
            _kindRows.ReleaseAll();
            foreach (var kind in _model.Sections[section].Kinds)
            {
                var row = _kindRows.Take();
                string words = kind.LabelKey != null && _strings != null ? _strings.Get(kind.LabelKey) : "";
                row.Label.text = string.IsNullOrEmpty(words) ? kind.Key : words;
                row.Button.tooltip = row.Label.text;
                NavCount.Set(row.Count, true, kind.Count);
                KindsList.Add(row.Button);
            }
            ShowKinds(true, section);
            Overlay?.Open(KindsListKey, null, () => ShowKinds(false, -1));
        }

        public void PickKind(int index)
        {
            if (!KindsOpen || _model == null) return;
            var kinds = _model.Sections[KindsSection].Kinds;
            if (index < 0 || index >= kinds.Count) return;
            string block = kinds[index].Targets[0];
            CloseKinds();
            Nav?.JumpToBlock(block, ElementKey);
        }

        private void CloseKinds()
        {
            if (Overlay != null && Overlay.OpenKey == KindsListKey) Overlay.Close();
            else ShowKinds(false, -1);
        }

        private void ShowKinds(bool open, int section)
        {
            KindsOpen = open;
            KindsSection = open ? section : -1;
            KindsList.style.display = open ? DisplayStyle.Flex : DisplayStyle.None;
            Root.EnableInClassList(KindsOpenClass, open);
        }

        private void ShowArrows(int current)
        {
            foreach (var (slot, arrow) in _arrows)
            {
                bool offers = _model != null && slot.Index == current && slot.Index < _model.Sections.Count
                    && BarSheetRule.OpensKinds(slot.Index, current, _model.Sections[slot.Index].Kinds.Count);
                arrow.style.display = offers ? DisplayStyle.Flex : DisplayStyle.None;
            }
        }

        private static NavTab KindRow(NavTab tab)
        {
            tab.Button.AddToClassList("nav-bar__more-row");
            return tab;
        }
    }
}
