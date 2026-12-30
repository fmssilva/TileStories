// The full view over the card: a kit scroll page, sibling chips.
// TsScrollPage.Over on the card layer (DC-11, CA-09): the kit head and path, the siblings' chips in the head's filter row (the current one on,
// an icon chip named only while read), a sideways swipe turns to a sibling (Turns); the page drawn by its opener. The sheet underneath is never rebound.
using System;
using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class TakeoverView : ITakeoverPage
    {
        public const string CurrentChipClass = TsChip.Block + "--on";
        public const string IconChipClass = "card-takeover__chip--icon";

        public TsScrollPage Skeleton { get; }
        public PageView View => Skeleton.View;
        public VisualElement Root => View.Root;
        public VisualElement ChipIcon(int page) => page >= 0 && page < _chips.Count ? _chips[page].Q<TsIcon>() : null;
        public Label ChipWords(int page) => page >= 0 && page < _chips.Count ? _chips[page].Q<Label>(className: TsChip.Block + "__words") : null;
        public string ChipIconKey(int page) => page >= 0 && page < _iconKeys.Count ? _iconKeys[page] : null;
        public TsTopBar Bar => View.Bar;
        public Button Back => Bar.Back;
        public Button CloseAll => Bar.Close;
        public string TitleText => Bar.Title.style.display == DisplayStyle.None ? "" : Bar.TitleText;
        public string PathText => Bar.PathText;
        public PathListView List => View.List;
        public PageChromeChoice Chrome { get; private set; } = PageChromeChoice.Both;
        public TsChipRow ChipRow { get; } = new() { name = "poi-card-takeover-chips" };
        public IReadOnlyList<TsChip> Chips => _chips;
        public VisualElement ChipStrip => ChipRow;
        public VisualElement Page => Skeleton.Body;
        public TsScroll Scroll => Skeleton.Scroll;

        public bool IsOpen => View.IsOpen;
        public int PageIndex { get; private set; }
        public int PageCount { get; private set; }
        public int HeldMedia => View.HeldMedia;
        public string Address => View.Address;
        public PathPage Path => Skeleton.Path;
        public Func<IScreenRouter> PathRouter { get => View.PathRouter; set => View.PathRouter = value; }

        public event Action CloseAllRequested { add => View.CloseAllRequested += value; remove => View.CloseAllRequested -= value; }

        private readonly List<TsChip> _chips = new();
        private readonly List<string> _iconKeys = new();
        private TakeoverPageDrawer _draw;
        private Func<int, string> _nameOfPage;
        private Func<int, string> _addressOfPage;

        public TakeoverView(VisualElement layer)
        {
            Skeleton = TsScrollPage.Over(layer, "poi-card-takeover");
            Root.AddToClassList("ts-card");
            Root.AddToClassList("ts-theme-default");
            Scroll.FillPage = true;
            Skeleton.Turns(direction => IsOpen && PageIndex + direction >= 0 && PageIndex + direction < PageCount, Turn);
            View.Closing += LetGo;
        }

        public void Open(Func<int, string> nameOfPage, int pageCount, int start, IMediaSource cardMedia, TakeoverPageDrawer draw,
            CardStrings strings, Func<int, string> iconOfPage = null, Func<int, string> addressOfPage = null, PageChromeChoice? chrome = null,
            string kind = "", VisualElement origin = null)
        {
            View.Shut();
            if (pageCount <= 0 || draw == null) return;
            _addressOfPage = addressOfPage;
            _draw = draw;
            _nameOfPage = nameOfPage;
            PageCount = pageCount;
            PageIndex = UnityEngine.Mathf.Clamp(start, 0, pageCount - 1);
            ShowTitle(true);
            ApplyChrome(chrome ?? PageChromeChoice.Both);
            Skeleton.Open(cardMedia, ShownAddress(), kind, origin, CardPath.CardOf(addressOfPage?.Invoke(0)));
            Cover(true);
            Named(strings);
            _iconKeys.Clear();
            for (int i = 0; i < pageCount; i++)
            {
                if (i >= _chips.Count)
                {
                    int page = i;
                    _chips.Add(new TsChip("", "filter", false, () => ShowPage(page)));
                }
                string iconKey = iconOfPage?.Invoke(i);
                bool hasIcon = !string.IsNullOrEmpty(CardIconKeys.KitKeyOf(iconKey));
                _iconKeys.Add(hasIcon ? iconKey : null);
                _chips[i].Icon = hasIcon ? CardIconKeys.KitKeyOf(iconKey) : "";
                _chips[i].EnableInClassList(IconChipClass, hasIcon);
                _chips[i].tooltip = NameOf(i);
                ChipRow.Add(_chips[i]);
            }
            Skeleton.Pin(pageCount > 1 ? ChipRow : null);
            ShowPage(start, false);
        }

        public void ApplyChrome(PageChromeChoice chrome) => Chrome = chrome;

        public void ShowTitle(bool shown) { Bar.ShowTitle(shown); Bar.PathOnPicture = false; }

        public void Named(CardStrings strings)
        {
            Bar.Path.Refresh();
            var crumb = PathRouter?.Invoke()?.Crumb();
            string close = crumb != null && crumb.BaseKey != "" ? AppWords.Get("path_close_" + crumb.BaseKey) : strings?.Get(CardStrings.Keys.Close) ?? "";
            Bar.SetNames(close, AppWords.Get("path_back"));
        }

        public void EndPath() => View.EndPath();

        public void OpenList() => View.OpenList();

        public string NameOf(int page) => _nameOfPage?.Invoke(page) ?? "";

        public void ShowPage(int page) => ShowPage(page, true);

        private void ShowPage(int page, bool glide)
        {
            if (!IsOpen) return;
            PageIndex = UnityEngine.Mathf.Clamp(page, 0, PageCount - 1);
            View.Clear(ShownAddress());
            Bar.SetTitle(NameOf(PageIndex));
            ShowTitle(true);
            _draw(this, Page, View.Media, PageIndex);
            Bar.Path.Refresh();
            for (int i = 0; i < PageCount; i++)
            {
                _chips[i].On = i == PageIndex;
                _chips[i].Words = _iconKeys[i] == null ? (i + 1).ToString() : i == PageIndex ? NameOf(i) : "";
            }
            if (PageCount > 1) ChipRow.Reveal(_chips[PageIndex], glide);
        }

        public void Turn(int direction)
        {
            int page = PageIndex + direction;
            if (IsOpen && page >= 0 && page < PageCount) ShowPage(page);
        }

        public void WhenPageLeaves(Action release) => View.WhenPageLeaves(release);

        public void Close() => Skeleton.Close();

        private string ShownAddress() => PageIndex >= 0 && PageIndex < PageCount ? _addressOfPage?.Invoke(PageIndex) ?? "" : "";

        // The card under an open page is not drawn (U-KIT-LAYERS W4, coordinator A): the page's ground is the one glass over the wall, as every page;
        // the card stays bound and laid out, and is drawn again as it was the moment the page starts closing.
        private readonly List<(VisualElement Part, StyleEnum<Visibility> Was)> _covered = new();

        private void Cover(bool on)
        {
            foreach (var (part, was) in _covered) part.style.visibility = was;
            _covered.Clear();
            if (!on || Root.hierarchy.parent == null) return;
            var layer = Root.hierarchy.parent;
            for (int i = 0, at = layer.hierarchy.IndexOf(Root); i < at; i++)
            {
                var part = layer.hierarchy[i];
                _covered.Add((part, part.style.visibility));
                part.style.visibility = Visibility.Hidden;
            }
        }

        private void LetGo()
        {
            Cover(false);
            Skeleton.Pin(null);
            foreach (var chip in _chips) chip.RemoveFromHierarchy();
            _draw = null;
            _nameOfPage = null;
            _addressOfPage = null;
        }
    }
}
