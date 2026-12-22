// The full view over the card: a page, a chip per sibling.
// Covers the card layer above the sheet (_3.1 section 4, "Takeover"): PageView's head, path and media scope, the chips (one clipped line,
// the current one centred, bold, ringed and filled), the page drawn by its opener. The sheet underneath is never rebound.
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

        public PageView View { get; }
        public VisualElement Root => View.Root;
        public VisualElement ChipIcon(int page) => page >= 0 && page < _chipIcons.Count ? _chipIcons[page] : null;
        public Label ChipWords(int page) => page >= 0 && page < _chipWords.Count ? _chipWords[page] : null;
        public TsTopBar Bar => View.Bar;
        public Button Back => Bar.Back;
        public Button CloseAll => Bar.Close;
        public string TitleText => Bar.Title.style.display == DisplayStyle.None ? "" : Bar.TitleText;
        public string PathText => Bar.PathText;
        public PathListView List => View.List;
        public PageChromeChoice Chrome { get; private set; } = PageChromeChoice.Both;
        public VisualElement Chips => _chipStrip.Row;
        public VisualElement ChipStrip => _chipStrip.Viewport;
        public VisualElement Page => View.Page;

        public bool IsOpen => View.IsOpen;
        public int PageIndex { get; private set; }
        public int PageCount { get; private set; }
        public int HeldMedia => View.HeldMedia;
        public string Address => View.Address;
        public PathPage Path => View.Path;
        public Func<IScreenRouter> PathRouter { get => View.PathRouter; set => View.PathRouter = value; }

        public event Action CloseAllRequested { add => View.CloseAllRequested += value; remove => View.CloseAllRequested -= value; }

        private readonly List<TsChip> _chips = new();
        private readonly List<VisualElement> _chipIcons = new();
        private readonly List<Label> _chipWords = new();
        private readonly NavStrip _chipStrip;
        private TakeoverPageDrawer _draw;
        private Func<int, string> _nameOfPage;
        private Func<int, string> _addressOfPage;

        public TakeoverView(VisualElement layer)
        {
            View = new PageView(layer, "poi-card-takeover", "poi-card-takeover-page");
            Root.AddToClassList("ts-card");
            Root.AddToClassList("ts-theme-default");
            Root.AddToClassList("card-takeover");
            Page.AddToClassList("card-takeover__page");
            _chipStrip = new NavStrip("poi-card-takeover-chips", "card-takeover__chips-strip", "card-takeover__chips");
            Chips.RegisterCallback<GeometryChangedEvent>(_ =>
            {
                if (IsOpen && PageCount > 1) _chipStrip.ShowCentred(_chips[PageIndex]);
            });
            Root.Add(_chipStrip.Viewport);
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
            View.Open(cardMedia, ShownAddress(), kind, origin, "", CardPath.CardOf(addressOfPage?.Invoke(0)));
            Named(strings);
            for (int i = 0; i < pageCount; i++)
            {
                if (i >= _chips.Count)
                {
                    int page = i;
                    var chip = new TsChip("", "filter", false, () => ShowPage(page));
                    chip.AddToClassList("card-takeover__chip");
                    var icon = CardIconKeys.Slot();
                    icon.AddToClassList("card-takeover__chip-icon");
                    var words = chip.Q<Label>(className: TsChip.Block + "__words");
                    chip.Insert(chip.IndexOf(words), icon);
                    _chips.Add(chip);
                    _chipIcons.Add(icon);
                    _chipWords.Add(words);
                }
                string iconKey = iconOfPage?.Invoke(i);
                bool hasIcon = !string.IsNullOrEmpty(iconKey);
                _chips[i].Words = hasIcon ? NameOf(i) : (i + 1).ToString();
                _chips[i].EnableInClassList(IconChipClass, hasIcon);
                CardIconKeys.Set(_chipIcons[i], hasIcon ? iconKey : null);
                _chipIcons[i].style.display = hasIcon ? DisplayStyle.Flex : DisplayStyle.None;
                _chipWords[i].style.display = hasIcon ? DisplayStyle.None : DisplayStyle.Flex;
                _chips[i].tooltip = NameOf(i);
                Chips.Add(_chips[i]);
            }
            _chipStrip.Reset();
            _chipStrip.Viewport.style.display = pageCount > 1 ? DisplayStyle.Flex : DisplayStyle.None;
            ShowPage(start);
        }

        public void ApplyChrome(PageChromeChoice chrome) => Chrome = chrome;

        public void ShowTitle(bool shown) => Bar.SetLook(shown, false);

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

        public void ShowPage(int page)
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
                if (_chips[i].ClassListContains(IconChipClass)) _chipWords[i].style.display = i == PageIndex ? DisplayStyle.Flex : DisplayStyle.None;
            }
            if (PageCount > 1) _chipStrip.ShowCentred(_chips[PageIndex]);
        }

        public void Turn(int direction)
        {
            int page = PageIndex + direction;
            if (IsOpen && page >= 0 && page < PageCount) ShowPage(page);
        }

        public void WhenPageLeaves(Action release) => View.WhenPageLeaves(release);

        public void GoBack() => View.GoBack();

        public void Close() => View.Close();

        private string ShownAddress() => PageIndex >= 0 && PageIndex < PageCount ? _addressOfPage?.Invoke(PageIndex) ?? "" : "";

        private void LetGo()
        {
            foreach (var chip in _chips) chip.RemoveFromHierarchy();
            _draw = null;
            _nameOfPage = null;
            _addressOfPage = null;
        }
    }
}
