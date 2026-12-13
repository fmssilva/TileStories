using System;
using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Card
{

    // The full-screen view over the card (_3.1 section 4, "Takeover"; first user: the gallery's lightbox, step 7). It
    // covers the whole card layer above the sheet: the page's head (PageTopBar: ✕, the page's name over the app's path, ‹), one chip per sibling page, and the page itself,
    // drawn by whoever opened it (TakeoverPageDrawer). The sheet underneath is never rebound, so closing returns to the same stop and scroll
    // position. The view loads through its OWN media scope: switching page gives the previous page's files back, closing gives back everything.
    //   - the head (AP1b, NB-69..81): the page's name as its title (left out while the page shows a big title of its own, ShowTitle: a
    //     story), the app's path under it (always, NB-81), ✕ back to where the path started (NB-71: the router's ClosePath; off the path
    //     the view and the card close), ‹ one page back; the path line or a long press on ‹ opens «Your path history» (PathListView)
    //   - the chips are ONE line clipped at the screen's width (NavStrip: the current chip is centred, so the next one is always a tap away), each a whole touch
    //     target named by its page; the current one is bold with a ring as well as filled -- never colour alone
    //   - each page is a line of the app's path when the opener names its address (CardPath, NB-61, 73): Back (‹, the system Back:
    //     GoBack) is then the router's one line back -- a picture's viewer opened from a block's page goes back to that page at its scroll
    //     (_3.3 S2b) through PageReturned; a sibling page turned keeps the same line, its address following (Q3); Close (a jump, the card
    //     closing) never returns and takes the view's lines off the path. Without a router (dev scenes, Edit Mode) Back just closes
    // Plain C#: built into the layer it is handed; Media.uss styles it.
    public sealed class TakeoverView : ITakeoverPage
    {
        public const string CurrentChipClass = "card-takeover__chip--current";
        // A chip that shows its page's icon (and, while it is the page being read, its name) instead of a page number
        public const string IconChipClass = "card-takeover__chip--icon";

        public VisualElement Root { get; }
        // The icon and the words inside chip `page` (null before the chip exists): what a test reads to know what a chip says
        public VisualElement ChipIcon(int page) => page >= 0 && page < _chipIcons.Count ? _chipIcons[page] : null;
        public Label ChipWords(int page) => page >= 0 && page < _chipWords.Count ? _chipWords[page] : null;
        // The page's head: ✕, the title over the path, ‹
        public PageTopBar Bar { get; }
        public Button Back => Bar.Back;
        public Button CloseAll => Bar.Close;
        // The title as a visitor reads it ("" while the page shows its own) and the path under it ("Home › St George's Castle")
        public string TitleText => Bar.Title.style.display == DisplayStyle.None ? "" : Bar.TitleText;
        public string PathText => Bar.PathText;
        // The path's list this view opened (null until the first)
        public PathListView List { get; private set; }
        // What the open page's chrome shows (the wall's default, or the block's own choice: PageChromeRule)
        public PageChromeChoice Chrome { get; private set; } = PageChromeChoice.Both;
        // The row of chips (one per page) inside its clipped strip
        public VisualElement Chips => _chipStrip.Row;
        public VisualElement ChipStrip => _chipStrip.Viewport;
        public VisualElement Page { get; }

        public bool IsOpen { get; private set; }
        public int PageIndex { get; private set; }
        public int PageCount { get; private set; }
        // How many files the open page holds (0 once closed: nothing kept)
        public int HeldMedia => _media?.HeldCount ?? 0;

        // ✕ with no router (dev scenes, Edit Mode): the view closed, the card is asked to close too
        public event Action CloseAllRequested;

        private readonly List<Button> _chips = new();
        // Per chip: the kind's icon and the words of the page being read (_3.2 step 17a); a page with no icon keeps its number as its text
        private readonly List<VisualElement> _chipIcons = new();
        private readonly List<Label> _chipWords = new();
        private readonly NavStrip _chipStrip;
        // What the open page asked to run when it leaves the screen (WhenPageLeaves), run before its files are given back
        private readonly List<Action> _leaving = new();
        private ScopedMediaSource _media;
        // The card's media (the list's pictures load through it, never the page's scope)
        private IMediaSource _cardMedia;
        private TakeoverPageDrawer _draw;
        private Func<int, string> _nameOfPage;
        // Each page's address on the app's path (null: the opener named none, the view is no line)
        private Func<int, string> _addressOfPage;
        // The address of the page shown ("" closed or unnamed)
        public string Address => IsOpen && PageIndex >= 0 && PageIndex < PageCount ? _addressOfPage?.Invoke(PageIndex) ?? "" : "";
        // The card's own address under the view (where a close that is not the router's returns the path)
        private string _card = "";
        // True while the view takes its lines off the path (a close the router did not ask for): the card's PageReturned leaves it be
        public bool Syncing { get; private set; }
        // The app's path this view's pages are lines of (its card's CardPath: the router it listens to); null = off the path (Back closes)
        public Func<IScreenRouter> PathRouter { get; set; }


        public TakeoverView(VisualElement layer)
        {
            Root = new VisualElement { name = "poi-card-takeover" };
            // - the card's own tokens live on these classes (CardTokens.uss), the theme's arrive from the app root; the view is the
            //   sheet's sibling, not its child
            Root.AddToClassList("ts-card");
            Root.AddToClassList("ts-theme-default");
            Root.AddToClassList("card-takeover");
            Bar = new PageTopBar(EndPath, GoBack, OpenList);
            _chipStrip = new NavStrip("poi-card-takeover-chips", "card-takeover__chips-strip", "card-takeover__chips");
            // - the chips are reused from one opening to the next: right after Open they still carry the LAST layout (the row had shrunk to
            //   nothing when they left it), so a centring asked then measures a stale row. Centre again once the row is really laid out (found
            //   by the Portuguese render: the second opening showed chips 1-6 with the current one, 11, out of view). A translate is no layout
            //   change, so this never calls itself again
            Chips.RegisterCallback<GeometryChangedEvent>(_ =>
            {
                if (IsOpen && PageCount > 1) _chipStrip.ShowCentred(_chips[PageIndex]);
            });
            Page = new VisualElement { name = "poi-card-takeover-page" };
            Page.AddToClassList("card-takeover__page");
            Root.Add(Bar);
            Root.Add(Page);
            Root.Add(_chipStrip.Viewport);
            layer.Add(Root);
            Root.style.display = DisplayStyle.None;
        }

        // Open over the card: the head's title is `nameOfPage(page)` for the page shown; `pageCount` pages (a chip
        // each when more than one, named by its page), at `start`. `iconOfPage` (optional) gives a
        // CardIcons key per page: such a chip shows that icon instead of a number, and the chip of the page being read adds the page's name
        // beside it (a block's siblings: its kind's icon says what each one is); null or a null key keeps the page number. `returnTo` (optional):
        // each page's address on the app's path (CardPath; null: no line). `chrome` (optional): what the Page Chrome shows until a page of a
        // block says otherwise (ApplyChrome); null = both parts
        public void Open(Func<int, string> nameOfPage, int pageCount, int start, IMediaSource cardMedia, TakeoverPageDrawer draw,
            CardStrings strings, Func<int, string> iconOfPage = null, Func<int, string> addressOfPage = null, PageChromeChoice? chrome = null)
        {
            Shut();
            if (pageCount <= 0 || draw == null) return;
            _addressOfPage = addressOfPage;
            _card = CardPath.CardOf(addressOfPage?.Invoke(0));
            _cardMedia = cardMedia;
            _media = new ScopedMediaSource(cardMedia);
            _draw = draw;
            _nameOfPage = nameOfPage;
            PageCount = pageCount;
            ShowTitle(true);
            ApplyChrome(chrome ?? PageChromeChoice.Both);
            Bar.Path.Use(() => PathRouter?.Invoke());
            Named(strings);
            for (int i = 0; i < pageCount; i++)
            {
                if (i >= _chips.Count)
                {
                    int page = i;
                    var chip = new Button(() => ShowPage(page));
                    chip.AddToClassList("card-takeover__chip");
                    var icon = CardIcons.Create();
                    icon.AddToClassList("card-takeover__chip-icon");
                    var words = new Label { pickingMode = PickingMode.Ignore };
                    words.AddToClassList("card-takeover__chip-words");
                    chip.Add(icon);
                    chip.Add(words);
                    _chips.Add(chip);
                    _chipIcons.Add(icon);
                    _chipWords.Add(words);
                }
                string iconKey = iconOfPage?.Invoke(i);
                bool hasIcon = !string.IsNullOrEmpty(iconKey);
                // - an icon (the page's kind) when the opener gave one, else a page number: nothing to translate either way; the page's own
                //   name is the chip's tooltip (and accessible name), whatever it shows
                _chips[i].text = hasIcon ? "" : (i + 1).ToString();
                _chips[i].EnableInClassList(IconChipClass, hasIcon);
                CardIcons.SetKey(_chipIcons[i], hasIcon ? iconKey : null);
                _chipIcons[i].style.display = hasIcon ? DisplayStyle.Flex : DisplayStyle.None;
                _chipWords[i].text = hasIcon ? NameOf(i) : "";
                _chipWords[i].style.display = DisplayStyle.None;
                _chips[i].tooltip = NameOf(i);
                Chips.Add(_chips[i]);
            }
            _chipStrip.Reset();
            _chipStrip.Viewport.style.display = pageCount > 1 ? DisplayStyle.Flex : DisplayStyle.None;
            IsOpen = true;
            Root.style.display = DisplayStyle.Flex;
            ShowPage(start);
        }

        // What the Page Chrome shows now (its foot's Previous / Next row is BlockFullView's; the head is always whole, NB-81)
        public void ApplyChrome(PageChromeChoice chrome) => Chrome = chrome;

        // Whether the head shows the page's name: off while the page shows a big title of its own (the path alone is its context); every
        // opening starts with it on
        public void ShowTitle(bool shown) => Bar.Title.style.display = shown ? DisplayStyle.Flex : DisplayStyle.None;

        // The buttons' names: ‹ «Back one page», ✕ «Back to <the base the path started at>» (off the path: the card's Close); the opener
        // asks again once the page is on the path, the line redrawn with it
        public void Named(CardStrings strings)
        {
            Bar.Path.Refresh();
            var crumb = PathRouter?.Invoke()?.Crumb();
            string close = crumb != null && crumb.BaseKey != "" ? AppWords.Get("path_close_" + crumb.BaseKey) : strings?.Get(CardStrings.Keys.Close) ?? "";
            Bar.SetNames(close, AppWords.Get("path_back"));
        }

        // ✕ (NB-71): the path empties and its base shows (the router's PageReturned "" closes this view and the card); off the path the view
        // closes and the card is asked to close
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

        // «Your path history» under the head (the path line tapped, ‹ held); nothing off the path or with one page
        public void OpenList()
        {
            var router = PathRouter?.Invoke();
            if (!IsOpen || router == null) return;
            List = PathListView.Open(Bar, Root, router, _cardMedia) ?? List;
        }

        // The name of page `page` (what its chip, the head's title and a foot card say)
        public string NameOf(int page) => _nameOfPage?.Invoke(page) ?? "";

        // Show page `page` (clamped): the previous page's files go back first; the head names it and its chip is marked and brought into view
        public void ShowPage(int page)
        {
            if (!IsOpen) return;
            string was = Address;
            PageIndex = UnityEngine.Mathf.Clamp(page, 0, PageCount - 1);
            // - a sibling page turned: the same line of the path, its address follows the page shown (Q3)
            var router = PathRouter?.Invoke();
            if (router != null && was != "" && router.Here == was && Address != was) router.Keep(was, null, Address);
            LeavePage();
            _media.ReleaseAll();
            Page.Clear();
            Bar.SetTitle(NameOf(PageIndex));
            ShowTitle(true);
            _draw(this, Page, _media, PageIndex);
            Bar.Path.Refresh();
            for (int i = 0; i < PageCount; i++)
            {
                _chips[i].EnableInClassList(CurrentChipClass, i == PageIndex);
                // - the page being read says what it is (its name beside its icon); the others stay icons, so seven fit a phone's width
                if (_chips[i].ClassListContains(IconChipClass)) _chipWords[i].style.display = i == PageIndex ? DisplayStyle.Flex : DisplayStyle.None;
            }
            if (PageCount > 1) _chipStrip.ShowCentred(_chips[PageIndex]);
        }

        // Turn `direction` pages (+1 the next, -1 the previous; a page swipe): nothing past the first or the last page
        public void Turn(int direction)
        {
            int page = PageIndex + direction;
            if (IsOpen && page >= 0 && page < PageCount) ShowPage(page);
        }

        // The page being drawn asks for `release` to run when it leaves the screen -- another page shown, or the view closed -- BEFORE the
        // view's media scope gives its files back (a block view unbinds first, as the stack does). Explicit, not DetachFromPanelEvent: that
        // never fires for a page that was never on a panel (Edit Mode), and its order against the release is not the view's to decide.
        // While it runs, IsOpen still tells a TURN (true: another page comes) from the view closing (false)
        public void WhenPageLeaves(Action release)
        {
            if (IsOpen && release != null) _leaving.Add(release);
        }

        private void LeavePage()
        {
            // - a copy: a release that closes or reopens the view adds to a fresh list
            var leaving = _leaving.ToArray();
            _leaving.Clear();
            foreach (var release in leaving) release();
        }

        // The visitor's Back (‹, the system Back): with the page on the app's path, the router's one line back (the page under it
        // shows again through PageReturned: a block's page at its scroll, else the card); else the view closes and the card shows as it was
        public void GoBack()
        {
            var router = PathRouter?.Invoke();
            if (router != null && Address != "" && router.Here == Address) router.Back();
            else Close();
        }

        // Back to the card: every file of the view given back, the card as it was (nothing reopened: a jump, the card closing); the view's
        // lines leave the path (the card's line shows again, its state left as it is)
        public void Close()
        {
            var router = PathRouter?.Invoke();
            bool online = router != null && Address != "" && router.Here == Address && _card != "";
            Shut();
            if (!online) return;
            Syncing = true;
            try { router.ReturnTo(_card); }
            finally { Syncing = false; }
        }

        private void Shut()
        {
            if (!IsOpen) return;
            IsOpen = false;
            LeavePage();
            _media.ReleaseAll();
            Page.Clear();
            foreach (var chip in _chips) chip.RemoveFromHierarchy();
            _draw = null;
            _cardMedia = null;
            _nameOfPage = null;
            _addressOfPage = null;
            Root.style.display = DisplayStyle.None;
        }
    }
}
