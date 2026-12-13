using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // A page over its host: its head, page area, path list and media scope.
    // The shell every domain's full-screen page stands on (the card's TakeoverView, the Media item page): the head (PageTopBar: Close, the
    // page's name over the app's path, Back), the page area its client draws into, "Your path history" under the head, and a media scope of
    // its own (closing gives every file back). On the app's path when its client names the page's address: Back is the router's one line
    // back, Close ends the path (NB-71), a close the router did not ask for takes the page's lines off the path and returns it to the base under
    // the page (`baseAddress`). Without a router (dev scenes, Edit Mode) Back just closes. Plain C#: built into the layer it is handed.
    public sealed class PageView
    {
        public VisualElement Root { get; }
        public PageTopBar Bar { get; }
        public VisualElement Page { get; }
        // The path's list this view opened (null until the first)
        public PathListView List { get; private set; }
        public bool IsOpen { get; private set; }
        // The page's own media scope (null before the first opening)
        public ScopedMediaSource Media { get; private set; }
        // How many files the open page holds (0 once closed: nothing kept)
        public int HeldMedia => Media?.HeldCount ?? 0;
        // The address of the page shown ("" closed or unnamed)
        public string Address => IsOpen ? _address?.Invoke() ?? "" : "";
        // True while the view takes its lines off the path (a close the router did not ask for): the host's PageReturned leaves it be
        public bool Syncing { get; private set; }
        // The app's path this page's lines are on; null = off the path (Back closes)
        public Func<IScreenRouter> PathRouter { get; set; }

        // Close with no router (dev scenes, Edit Mode): the page closed, its host is asked to close too
        public event Action CloseAllRequested;
        // The page is closing: its client lets go of what it built around the page (after the page's files went back)
        public event Action Closing;

        private readonly List<Action> _leaving = new();
        private IMediaSource _hostMedia;
        private Func<string> _address;
        private string _base = "";

        public PageView(VisualElement layer, string rootName, string pageName)
        {
            Root = new VisualElement { name = rootName };
            Bar = new PageTopBar(EndPath, GoBack, OpenList);
            Page = new VisualElement { name = pageName };
            Root.Add(Bar);
            Root.Add(Page);
            layer.Add(Root);
            Root.style.display = DisplayStyle.None;
        }

        // Open over the host: `hostMedia` the host's media (the list's pictures; the page loads through its own scope over it), `address`
        // the shown page's address on the path (null: no line), `baseAddress` the host's own address under the page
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

        // Before the next page is drawn: a sibling page turned keeps the same line (its address following, Q3), the page shown leaves
        // (its releases run), its files go back and the page area empties. `was` = the address before the turn
        public void Clear(string was)
        {
            var router = PathRouter?.Invoke();
            if (router != null && was != "" && router.Here == was && Address != was) router.Keep(was, null, Address);
            LeavePage();
            Media.ReleaseAll();
            Page.Clear();
        }

        // The page being drawn asks for `release` to run when it leaves the screen -- another page shown, or the view closed -- BEFORE the
        // view's media scope gives its files back. Explicit, not DetachFromPanelEvent: that never fires for a page that was never on a
        // panel (Edit Mode). While it runs, IsOpen still tells a turn (true) from the view closing (false)
        public void WhenPageLeaves(Action release)
        {
            if (IsOpen && release != null) _leaving.Add(release);
        }

        // Close (NB-71): the path empties and its base shows (the router's PageReturned "" closes the page and its host); off the path the
        // page closes and its host is asked to close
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

        // "Your path history" under the head (the path line tapped, Back held); nothing off the path or with one page
        public void OpenList()
        {
            var router = PathRouter?.Invoke();
            if (!IsOpen || router == null) return;
            List = PathListView.Open(Bar, Root, router, _hostMedia) ?? List;
        }

        // The visitor's Back (Back, the system Back): on the path, the router's one line back; else the page closes
        public void GoBack()
        {
            var router = PathRouter?.Invoke();
            if (router != null && Address != "" && router.Here == Address) router.Back();
            else Close();
        }

        // Back to the host: every file given back, the host as it was; the page's lines leave the path (the host's line shows again)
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

        private void LeavePage()
        {
            // - a copy: a release that closes or reopens the view adds to a fresh list
            var leaving = _leaving.ToArray();
            _leaving.Clear();
            foreach (var release in leaving) release();
        }

        // Close without touching the path (a new opening, or nothing to show): the page leaves, its files go back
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
