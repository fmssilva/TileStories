// The card sheet's navigation slots: TOP, BOTTOM and the MENU's element.
// TOP is the card head's filter row (TsTopBar.Filters) while no page pins its own there; BOTTOM closes the bottom area; the MENU the overlay draws.
// Which element is NavSlotRule's, when it shows CardChromeRule's; elements pooled per key; the Navigation Bar draws its own.
using System;
using System.Collections.Generic;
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
        public INavElementView MenuView { get; private set; }
        public string MenuKey { get; private set; }
        public NavBarView Bar { get; } = new NavBarView();
        public const string TopBarClass = "poi-card__nav-top--bar";
        public const string BottomBarClass = "poi-card__nav-bottom--bar";
        public const string SheetBarBottomClass = "poi-card--bar-bottom";

        private readonly NavElementRegistry _registry;
        private readonly VisualElement _sheetRoot;
        private readonly TsTopBar _head;
        private readonly Dictionary<string, ElementPool<INavElementView>> _pools = new();

        public NavSlots(VisualElement sheetRoot, TsTopBar head, VisualElement bottomArea, NavElementRegistry registry)
        {
            _registry = registry;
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
            if (NavBarRule.Enabled(settings))
            {
                BindBar(model, nav, context, settings);
                return;
            }
            var top = BindSlot(Top, NavSlotRule.TopElement(settings, model, ElementOf(NavSlotKeys.Top)), model, nav, context);
            TopView = top.View;
            TopKey = top.Key;
            var bottom = BindSlot(Bottom, NavSlotRule.BottomElement(settings, model, ElementOf(NavSlotKeys.Bottom)), model, nav, context);
            BottomView = bottom.View;
            BottomKey = bottom.Key;
            SeatTop();
            string menuKey = NavSlotRule.MenuElement(settings, model, ElementOf(NavSlotKeys.Menu));
            if (menuKey != null && PoolOf(menuKey).Take() is { } menu)
            {
                menu.Bind(model, nav, context);
                MenuView = menu;
                MenuKey = menuKey;
            }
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
            if (TopKey != null) _pools[TopKey].ReleaseAll();
            if (BottomKey != null) _pools[BottomKey].ReleaseAll();
            if (MenuKey != null) _pools[MenuKey].ReleaseAll();
            TopView = null;
            TopKey = null;
            BottomView = null;
            BottomKey = null;
            MenuView = null;
            MenuKey = null;
            Top.style.display = DisplayStyle.None;
            Bottom.style.display = DisplayStyle.None;
            SeatTop();
        }

        private (INavElementView View, string Key) BindSlot(VisualElement slot, string key, CardNavModel model, NavController nav, BlockBindContext context)
        {
            if (key == null) return (null, null);
            var view = PoolOf(key).Take();
            if (view == null) return (null, null);
            view.Bind(model, nav, context);
            slot.Add(view.Root);
            slot.style.display = DisplayStyle.Flex;
            return (view, key);
        }

        private Func<string, NavElementDefinition> ElementOf(string slot) => key =>
            _registry.TryGet(key, out var definition) && definition.Slot == slot ? definition : null;

        private ElementPool<INavElementView> PoolOf(string key)
        {
            if (!_pools.TryGetValue(key, out var pool))
                _pools[key] = pool = new ElementPool<INavElementView>(_ => _registry.CreateView(key), view =>
                {
                    view.Unbind();
                    view.Root.RemoveFromHierarchy();
                });
            return pool;
        }
    }
}
