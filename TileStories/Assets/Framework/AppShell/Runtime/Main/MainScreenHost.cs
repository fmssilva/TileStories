using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Find;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.AppShell
{
    // The main AR screen's chrome: top buttons, action bar, the Mini's place, the guide's panel.
    // On the boot's app object (as AppNoticesHost). The bar, the foot slot and the panel stand on a chrome layer of the screens' document
    // (over the wall, under the screens); the top buttons go into the search's top row (SearchUIHost.TopTrailing). Each list is an item
    // list over the action registry; what shows is ActionBarRule's.
    public sealed class MainScreenHost : MonoBehaviour
    {
        public const string LayerClass = "main-chrome", BarClass = "main-chrome__bar", FootClass = "main-chrome__foot";
        public const string PanelClass = "main-chrome__panel", TopButtonClass = "main-chrome__top-button";
        public static readonly ItemListSpec BarSpec = new ItemListSpec("Action bar > Buttons", ActionScope.App, ActionBarRule.Max, "button");
        public static readonly ItemListSpec TopSpec = new ItemListSpec("Top buttons", ActionScope.App, 3, "button");
        private const int FindEvery = 15;
        private const string Accent = "--ts-accent";

        private VisualElement _layer, _foot, _panel, _panelRows, _trailing;
        private SearchUIHost _search;
        private List<ShownItem> _barItems = new List<ShownItem>();
        private string _drawn = "";

        public TsNavBar Bar { get; private set; }
        private ArPopHost _arPop;
        public ArPopHost ArPop => _arPop ??= new ArPopHost();
        public VisualElement Layer => _layer;
        public VisualElement Foot => _foot;
        public VisualElement Panel => _panel;
        public IReadOnlyList<TsIconButton> TopButtons => _trailing != null ? _trailing.Query<TsIconButton>(className: TopButtonClass).ToList() : new List<TsIconButton>();
        public bool BarShown => _foot != null && Bar.parent == _foot && _layer.resolvedStyle.display == DisplayStyle.Flex && Bar.style.display == DisplayStyle.Flex;
        public bool PanelShown => _panel != null && _panel.style.display == DisplayStyle.Flex;

        public static MainScreenHost Current => FindFirstObjectByType<MainScreenHost>();

        private void OnEnable() => AppWords.Changed += Redraw;
        private void OnDisable() => AppWords.Changed -= Redraw;

        public void Redraw() => _drawn = "";

        private void Update()
        {
            var screens = AppLaunchHost.Host;
            var router = AppScreens.Router;
            if (screens == null || screens.Root == null || router == null) return;
            if (_layer == null || _layer.panel == null) Build(screens);
            if ((_search == null || _search.TopTrailing == null) && Time.frameCount % FindEvery == 0) _search = FindFirstObjectByType<SearchUIHost>();

            var main = AppLaunchHost.Settings.main;
            var actions = AppActions.Current;
            var ctx = new ActionContext { Host = "main" };
            string sig = string.Join(",", main.buttons.Select(b => b.action + b.on)) + "|" + string.Join(",", main.top.Select(b => b.action + b.on)) + "|" + main.guidePanel.h + "|" + _search?.TopTrailing?.GetHashCode() + "|" + Bar.Playful;
            if (sig != _drawn)
            {
                _drawn = sig;
                DrawBar(ItemListRule.Resolve(main.buttons, actions, BarSpec, ctx).Shown);
                DrawTop(ItemListRule.Resolve(main.top, actions, TopSpec, ctx).Shown);
                DrawPanel(actions, ctx);
            }

            var wall = AppLaunchHost.Wall;
            bool tourOn = wall != null && GuideTourHost.Of(wall).Runner?.Playing == true;
            var state = router.State;
            bool barShows = ActionBarRule.BarShows(state, AppLaunchHost.WallHome, tourOn, AppScreens.Current.Overlays) && AppLaunchHost.Host.EntryPage == null;
            bool mini = ActionBarRule.MiniReplacesBar(state.Stop, false, main.miniPlayer);
            _layer.style.display = barShows ? DisplayStyle.Flex : DisplayStyle.None;
            Bar.style.display = ActionBarRule.Shows(_barItems.Count) && !mini ? DisplayStyle.Flex : DisplayStyle.None;
            _panel.style.display = barShows && router.IsOpen(AppShellActions.Menu) ? DisplayStyle.Flex : DisplayStyle.None;
            _search?.SetTopCoveredByCard(!ActionBarRule.TopShows(state, AppLaunchHost.WallHome, tourOn, false, AppScreens.Current.Overlays));
            ArPop.Sync(screens.Root, ActionBarRule.BarShows(state, true, tourOn, AppScreens.Current.Overlays) && AppLaunchHost.Host.EntryPage == null);
            UiEffects.Driver.Tick();
        }

        private void Build(AppScreensHost screens)
        {
            _layer = new VisualElement { name = "main-chrome", pickingMode = PickingMode.Ignore };
            _layer.AddToClassList(LayerClass);
            screens.Root.Insert(Mathf.Min(1, screens.Root.childCount), _layer);
            _panel = new TsPanel("glass") { name = "main-guide-panel" };
            _panel.AddToClassList(PanelClass);
            _panelRows = new VisualElement { name = "main-guide-panel-rows" };
            _panel.Add(_panelRows);
            _layer.Add(_panel);
            _foot = new VisualElement { name = "main-foot", pickingMode = PickingMode.Ignore };
            _foot.AddToClassList(FootClass);
            _layer.Add(_foot);
            Bar = new TsNavBar { name = "main-bar" };
            Bar.AddToClassList(BarClass);
            Bar.Tapped += i => { if (i >= 0 && i < _barItems.Count) Run(_barItems[i].Action, "the action bar"); };
            Bar.RegisterCallback<GeometryChangedEvent>(_ => ChooseGuide());
            _foot.Add(Bar);
            _drawn = "";
        }

        private void DrawBar(List<ShownItem> items)
        {
            _barItems = items;
            var look = new TsNavBar.Look { Fill = Bar.Playful ? TsNavBar.FillSolid : TsNavBar.FillGlass, Indicator = TsNavBar.IndicatorRaised };
            Bar.Show(look, items.Select(it => new TsNavBar.ItemLook
            {
                Words = it.Action == ActionBarRule.GuideKey ? "" : AppWords.Get(it.Word), Icon = it.Icon, SelectedIcon = it.Icon,
                IconToken = NavBarLookRule.IconToken(NavBarLookRule.IconNeutral, Accent), ChosenToken = Accent, ChosenWordsToken = "--ts-ink",
                DiscInkToken = NavBarLookRule.InkOn(Accent),
            }).ToList());
            for (int i = 0; i < items.Count; i++) Bar.Items[i].Button.tooltip = AppWords.Get(items[i].Word);
            ChooseGuide();
        }

        private void ChooseGuide()
        {
            int guide = _barItems.FindIndex(it => it.Action == ActionBarRule.GuideKey);
            if (Bar.ChosenIndex != guide) Bar.Choose(guide);
        }

        private void DrawTop(List<ShownItem> items)
        {
            _trailing?.Clear();
            ArPop.Button = null;
            _trailing = _search != null ? _search.TopTrailing : null;
            if (_trailing == null) return;
            _trailing.Clear();
            foreach (var it in items)
            {
                string key = it.Action;
                var button = new TsIconButton(it.Icon, "glass", "m", () => Run(key, "the top buttons")) { name = "main-top-" + key, tooltip = AppWords.Get(it.Word) };
                button.AddToClassList(TopButtonClass);
                _trailing.Add(button);
                if (key == AppShellActions.ArStatus) ArPop.Button = button;
            }
        }

        private void DrawPanel(ActionRegistry actions, ActionContext ctx)
        {
            _panelRows.Clear();
            _panel.style.height = Length.Percent(AppLaunchHost.Settings.main.guidePanel.h);
            foreach (var def in actions.All.Where(d => d.Scopes.Contains(ActionScope.Guide) && actions.Offered(d.Key, ctx)))
            {
                string key = def.Key;
                var row = new TsListRow(AppWords.Get(def.Word), "", def.Icon) { name = "main-panel-" + key };
                row.Tapped += () => { AppScreens.Router?.Close(AppShellActions.Menu); Run(key, "the guide's panel"); };
                _panelRows.Add(row);
            }
        }

        private static void Run(string key, string from) => AppActions.Current.Run(key, new ActionContext { Host = "main", From = from });
    }
}
