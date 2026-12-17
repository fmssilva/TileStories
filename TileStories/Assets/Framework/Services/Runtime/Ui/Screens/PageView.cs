using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // A page over its host (the card's TakeoverView, the Media item page): the kit Top bar on its own surface (Page; the Sheet page form
    // Opaque with the Screen || Wall disc, MD-226/482), the page area, the path list and a media scope of its own; Back is the router's
    // one line back, Close ends the path (NB-71). The Sheet page's head row sits under the head on the screen, in the world it rides a dock.
    public sealed class PageView
    {
        public TsScreen Root { get; }
        public TsTopBar Bar { get; }
        public VisualElement Page { get; }
        public PathListView List { get; private set; }
        public bool IsOpen { get; private set; }
        public ScopedMediaSource Media { get; private set; }
        public int HeldMedia => Media?.HeldCount ?? 0;
        public string Address => IsOpen ? _address?.Invoke() ?? "" : "";
        public bool Syncing { get; private set; }
        public Func<IScreenRouter> PathRouter { get; set; }

        public TsPanelBar SheetHead { get; }
        public VisualElement HeadRow { get; }
        public TsSheet Dock { get; }
        public bool IsSheetPage => SheetHead != null;
        public PagePlace Place { get; private set; } = PagePlaceRule.Default;
        public Func<bool> MayGoOnWall { get; set; } = () => true;
        public Func<bool> WorldAvailable { get; set; } = () => false;

        public event Action ShowOnWallAsked;
        public event Action CloseAllRequested;
        public event Action Closing;

        private readonly List<Action> _leaving = new();
        private IMediaSource _hostMedia;
        private Func<string> _address;
        private string _base = "";

        public const string SheetClass = "ts-pageview--sheet", RowClass = "ts-pageview__row", PageClass = "ts-pageview__page", WorldClass = "ts-pageview--world";

        public PageView(VisualElement layer, string rootName, string pageName, bool sheetPage = false)
        {
            Root = new TsScreen(sheetPage ? TsScreen.SheetForm : TsScreen.OverForm) { name = rootName };
            Bar = new TsTopBar(EndPath, GoBack, OpenList, sheetPage ? TogglePlace : null);
            Page = new VisualElement { name = pageName };
            if (sheetPage)
            {
                Root.AddToClassList(SheetClass);
                Page.AddToClassList(PageClass);
                Root.Add(Bar);
                Bar.Surface = TsPanelBar.Opaque;
                SheetHead = Bar.Band;
                SheetHead.name = rootName + "-head";
                SheetHead.RemoveFromHierarchy();
                HeadRow = new VisualElement { name = rootName + "-row" };
                HeadRow.AddToClassList(RowClass);
                Dock = new TsSheet(true) { name = rootName + "-dock" };
                Root.Add(SheetHead);
                SetPlace(PagePlace.Screen);
            }
            else
            {
                Root.Add(Bar);
                Bar.Surface = TsPanelBar.Page;
                Root.Add(Page);
            }
            layer.Add(Root);
            Root.style.display = DisplayStyle.None;
        }

        public void Open(IMediaSource hostMedia, Func<string> address, string baseAddress)
        {
            Shut();
            _address = address;
            _base = baseAddress ?? "";
            _hostMedia = hostMedia;
            Media = new ScopedMediaSource(hostMedia);
            Bar.Path.Use(() => PathRouter?.Invoke());
            IsOpen = true;
            Root.style.display = DisplayStyle.Flex;
        }

        public void Clear(string was)
        {
            var router = PathRouter?.Invoke();
            if (router != null && was != "" && router.Here == was && Address != was) router.Keep(was, null, Address);
            LeavePage();
            Media.ReleaseAll();
            Page.Clear();
        }

        public void WhenPageLeaves(Action release)
        {
            if (IsOpen && release != null) _leaving.Add(release);
        }

        public void EndPath()
        {
            var router = PathRouter?.Invoke();
            if (router != null && Address != "" && router.Here == Address)
            {
                router.ClosePath();
                return;
            }
            Close();
            CloseAllRequested?.Invoke();
        }

        public void OpenList()
        {
            var router = PathRouter?.Invoke();
            if (!IsOpen || router == null) return;
            List = PathListView.Open(Bar, Root, router, _hostMedia) ?? List;
        }

        public void GoBack()
        {
            var router = PathRouter?.Invoke();
            if (router != null && Address != "" && router.Here == Address) router.Back();
            else Close();
        }

        public void Close()
        {
            var router = PathRouter?.Invoke();
            bool online = router != null && Address != "" && router.Here == Address && _base != "";
            Shut();
            if (!online) return;
            Syncing = true;
            try { router.ReturnTo(_base); }
            finally { Syncing = false; }
        }

        public void SetPlace(PagePlace place)
        {
            if (!IsSheetPage) return;
            Place = place;
            bool world = place == PagePlace.World;
            Root.EnableInClassList(WorldClass, world);
            Bar.Where.Icon = world ? "toScreen" : "onWall";
            HeadRow.RemoveFromHierarchy();
            Page.RemoveFromHierarchy();
            Dock.RemoveFromHierarchy();
            if (world)
            {
                Dock.FilterRow.Add(HeadRow);
                Dock.Add(Page);
                Dock.Head = DockHead.FilterRow;
                Root.Add(Dock);
            }
            else
            {
                Root.Add(HeadRow);
                Root.Add(Page);
            }
        }

        public void TogglePlace()
        {
            bool world = WorldAvailable();
            var to = PagePlaceRule.Toggle(Place, MayGoOnWall(), world);
            if (to == Place && Place == PagePlace.Screen && !world && MayGoOnWall()) ShowOnWallAsked?.Invoke();
            else SetPlace(to);
        }

        private void LeavePage()
        {
            var leaving = _leaving.ToArray();
            _leaving.Clear();
            foreach (var release in leaving) release();
        }

        public void Shut()
        {
            if (!IsOpen) return;
            IsOpen = false;
            LeavePage();
            Media.ReleaseAll();
            Page.Clear();
            Closing?.Invoke();
            _hostMedia = null;
            _address = null;
            Root.style.display = DisplayStyle.None;
        }
    }
}
