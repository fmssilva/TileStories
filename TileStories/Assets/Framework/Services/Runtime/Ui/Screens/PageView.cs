// A page over its host: head, page area, path list.
// The card's full view (on TsScrollPage.Over), the Media item page, on the app's path (PathPage: opens from its button, closes back to it); Content is what Clear empties (the page, or a skeleton's body). Sheet form: the head
// Opaque with the Screen || Wall disc (MD-226/482), in the world its row and page seated in the kit dock (TsSheet.Seat, U-KIT-DOCKHEAD); else the head floats over the page, drawn after it (U-KIT-TOPBAR-D).
using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public sealed class PageView
    {
        public TsScreen Root { get; }
        public TsTopBar Bar { get; }
        public VisualElement Page { get; }
        public VisualElement Content { get; set; }
        public PathListView List { get; private set; }
        public bool IsOpen { get; private set; }
        public ScopedMediaSource Media { get; private set; }
        public int HeldMedia => Media?.HeldCount ?? 0;
        public string Address => IsOpen ? Path.Address : "";
        public Func<IScreenRouter> PathRouter { get; set; }
        public PathPage Path { get; }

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
        private Action _gone;

        public const string HeadClass = "ts-pageview__head";
        public const string SheetClass = "ts-pageview--sheet", RowClass = "ts-pageview__row", PageClass = "ts-pageview__page", WorldClass = "ts-pageview--world";

        public PageView(VisualElement layer, string rootName, string pageName, bool sheetPage = false, string owner = null)
        {
            Root = new TsScreen(sheetPage ? TsScreen.SheetForm : TsScreen.OverForm) { name = rootName, PathOwner = owner ?? rootName };
            Path = Root.Path;
            Path.Router = () => PathRouter?.Invoke();
            Path.Hide = () => Shut(true);
            Path.ToScreen = () => { if (!IsOpen || Place != PagePlace.World) return false; SetPlace(PagePlaceRule.Toggle(Place, MayGoOnWall(), true)); return true; };
            Bar = new TsTopBar(EndPath, GoBack, OpenList, sheetPage ? TogglePlace : null);
            Page = new VisualElement { name = pageName };
            Content = Page;
            if (sheetPage)
            {
                Root.AddToClassList(SheetClass);
                Page.AddToClassList(PageClass);
                Root.Add(Bar);
                SheetHead = Bar.Banded();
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
                Root.Add(Page);
                Root.Add(Bar);
                Bar.Surface = TsPanelBar.Page;
                Bar.Band.AddToClassList(HeadClass);
                Bar.Band.RegisterCallback<GeometryChangedEvent>(e => { if (System.Math.Abs(Page.resolvedStyle.paddingTop - e.newRect.height) > 0.5f) Page.style.paddingTop = e.newRect.height; });
            }
            layer.Add(Root);
            Root.style.display = DisplayStyle.None;
        }

        public void Open(IMediaSource hostMedia, string address, string kind, VisualElement origin = null, string jump = "", string baseAddress = "")
        {
            Show(hostMedia);
            Path.Open(address, kind, origin, jump, false, baseAddress);
        }

        public void Scroll(ScrollView scroll) => Path.Add(new ScrollPart(scroll));

        public void Clear(string now)
        {
            Path.Show(now);
            LeavePage();
            Media.ReleaseAll();
            Content.Clear();
        }

        public void WhenPageLeaves(Action release)
        {
            if (IsOpen && release != null) _leaving.Add(release);
        }

        public void EndPath()
        {
            if (Path.IsHere)
            {
                Path.End();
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

        public void GoBack() => Path.Back();

        public void Close() => Path.Close();

        public void SetPlace(PagePlace place)
        {
            Place = place;
            bool world = place == PagePlace.World;
            Bar.Where.Icon = world ? TsIcons.ToScreen : TsIcons.Map;
            if (!IsSheetPage) return;
            Root.EnableInClassList(WorldClass, world);
            Dock.SetLine(DockHead.FilterRow, null);
            HeadRow.RemoveFromHierarchy();
            Page.RemoveFromHierarchy();
            Dock.RemoveFromHierarchy();
            TsSurface.GlassGround(Root, !world); // on the screen the page is ONE glass under its band, row and body; in the world they sit on the dock's glass
            if (world)
            {
                Dock.Seat(Page, HeadRow);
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

        public void Shut() => Shut(false);

        private void Show(IMediaSource hostMedia)
        {
            Shut();
            _gone?.Invoke();
            _hostMedia = hostMedia;
            Media = new ScopedMediaSource(hostMedia);
            Bar.Path.Use(() => PathRouter?.Invoke());
            IsOpen = true;
            Root.style.display = DisplayStyle.Flex;
        }

        private void Shut(bool leaving)
        {
            if (!IsOpen) return;
            Path.Shut();
            IsOpen = false;
            Closing?.Invoke();
            _hostMedia = null;
            var media = Media;
            var taps = leaving ? Root.Query<VisualElement>().Where(e => e.pickingMode == PickingMode.Position).ToList() : new List<VisualElement>();
            foreach (var e in taps) e.pickingMode = PickingMode.Ignore;
            Action gone = null;
            gone = () =>
            {
                if (_gone != gone) return;
                _gone = null;
                foreach (var e in taps) e.pickingMode = PickingMode.Position;
                LeavePage();
                media.ReleaseAll();
                Content.Clear();
                if (!IsOpen) Root.style.display = DisplayStyle.None;
            };
            _gone = gone;
            if (!leaving || !Path.CloseToOrigin(gone)) gone();
        }
    }
}
