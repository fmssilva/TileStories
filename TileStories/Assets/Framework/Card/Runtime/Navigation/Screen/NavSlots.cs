// The card sheet's navigation slots: the Navigation Bar at the TOP or the BOTTOM.
// TOP is the card head's filter row (TsTopBar.Filters) while no page pins its own there; BOTTOM closes the bottom area.
// When the bar shows is NavBarRule's and CardChromeRule's; no menu element exists, so MenuView stays null.
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class NavSlots
    {
        public VisualElement Top { get; }
        public VisualElement Bottom { get; }
        public INavElementView TopView { get; private set; }
        public string TopKey { get; private set; }
        public INavElementView BottomView { get; private set; }
        public string BottomKey { get; private set; }
        public INavElementView MenuView => null;
        public string MenuKey => null;
        public NavBarView Bar { get; } = new NavBarView();
        public const string TopBarClass = "poi-card__nav-top--bar";
        public const string BottomBarClass = "poi-card__nav-bottom--bar";
        public const string SheetBarBottomClass = "poi-card--bar-bottom";

        private readonly VisualElement _sheetRoot;
        private readonly TsTopBar _head;

        public NavSlots(VisualElement sheetRoot, TsTopBar head, VisualElement bottomArea)
        {
            _sheetRoot = sheetRoot;
            _head = head;
            Top = new VisualElement { name = "poi-card-nav-top" };
            Top.AddToClassList("poi-card__nav-top");
            Top.style.display = DisplayStyle.None;
            Bottom = new VisualElement { name = "poi-card-nav-bottom" };
            Bottom.AddToClassList("poi-card__nav-bottom");
            TsSurface.Strip(Bottom, true);
            bottomArea.Add(Bottom);
            Bottom.style.display = DisplayStyle.None;
            head.FiltersChanged += () => { if (_head.FiltersRow == null && TopView != null) _head.Filters(Top); };
        }

        public void Bind(CardNavModel model, NavController nav, BlockBindContext context)
        {
            Unbind();
            if (model == null) return;
            var settings = context?.Settings?.navigation;
            if (NavBarRule.Enabled(settings)) BindBar(model, nav, context, settings);
        }

        private void BindBar(CardNavModel model, NavController nav, BlockBindContext context, CardNavigationSettings settings)
        {
            Bar.Bind(model, nav, context);
            if (!NavBarRule.Shows(settings, model.ShowsNavigation, Bar.Entries.Count))
            {
                Bar.Unbind();
                return;
            }
            bool bottom = NavBarRule.AtBottom(settings.bar);
            var host = bottom ? Bottom : Top;
            host.Add(Bar.Root);
            host.style.display = DisplayStyle.Flex;
            host.pickingMode = PickingMode.Ignore;
            Top.EnableInClassList(TopBarClass, !bottom);
            Bottom.EnableInClassList(BottomBarClass, bottom);
            if (bottom) TsSurface.Off(host, true);
            _sheetRoot.EnableInClassList(SheetBarBottomClass, bottom);
            if (bottom)
            {
                BottomView = Bar;
                BottomKey = NavBarView.ElementKey;
            }
            else
            {
                TopView = Bar;
                TopKey = NavBarView.ElementKey;
            }
            SeatTop();
        }

        private void SeatTop()
        {
            if (_head.FiltersRow == null || _head.FiltersRow == Top) _head.Filters(TopView != null ? Top : null);
        }

        public bool TopHidden { set { if (_head.FiltersRow == Top) _head.FiltersHidden = value; } }

        public void Unbind()
        {
            bool barBound = TopKey == NavBarView.ElementKey || BottomKey == NavBarView.ElementKey;
            if (barBound)
            {
                Bar.Unbind();
                Bar.Root.RemoveFromHierarchy();
                if (TopKey == NavBarView.ElementKey) TopKey = null;
                if (BottomKey == NavBarView.ElementKey) BottomKey = null;
            }
            Top.RemoveFromClassList(TopBarClass);
            Bottom.RemoveFromClassList(BottomBarClass);
            TsSurface.Off(Bottom, false);
            Top.pickingMode = PickingMode.Position;
            Bottom.pickingMode = PickingMode.Position;
            _sheetRoot.RemoveFromClassList(SheetBarBottomClass);
            TopView = null;
            TopKey = null;
            BottomView = null;
            BottomKey = null;
            Top.style.display = DisplayStyle.None;
            Bottom.style.display = DisplayStyle.None;
            SeatTop();
        }

    }
}
