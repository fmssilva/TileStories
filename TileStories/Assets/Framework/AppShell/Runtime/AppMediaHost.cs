using System;
using System.Linq;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;
using TileStories.WallTime;

namespace TileStories.AppShell
{
    // Media's composition at boot (AppBoot): the port the domains below Media open it through (MediaPort.Resolve: a session's object →
    // its MediaService), the card's files of a place for the implicit set (MediaService.FilesOf: CardMediaFilesRule over the shared
    // block registry) and the app's show targets for links (MediaService.Targets, MD-523). The one place that names both Card and Media
    // for this, the path's link (MediaPathLink), the item page's mount (MediaPageMount) and the gallery's mount in the card
    // (MediaGalleryMount).
    public static class AppMediaHost
    {
        public static void Compose()
        {
            MediaPort.Resolve = go => go == null ? null : MediaService.Of(go.GetComponent<WallSession>());
            MediaService.FilesOf = (place, settings) => CardMediaFilesRule.Files(place, settings, BlockRegistry.Shared);
            MediaService.Targets = () => AppShowTargets.Current;
        }

        // Media's pages on the app's path for one wall session, and its item page on `pages` over the card's media (the screens host holds
        // them while the wall is in use; null: nothing to link)
        public static IDisposable LinkPath(WallSession session, IScreenRouter router, VisualElement pages = null, PoiCardHost card = null,
            Action<bool> hideUnder = null)
        {
            if (session == null || router == null) return null;
            var media = MediaService.Of(session);
            var link = new MediaPathLink(media, router);
            if (pages == null) return link;
            var page = new MediaPageMount(media, router, pages, card, () => WallTimeHost.Of(session)?.State?.Rule,
                () => session.Config?.card_settings?.media_resources_path ?? "", hideUnder);
            if (card == null) return new Both(link, page);
            return new Both(link, new Both(page, new MediaGalleryMount(media, card, () => WallTimeHost.Of(session)?.State?.Rule,
                () => WallTimeHost.Of(session)?.State, () => WallTimeHost.Of(session)?.Sweeper, () => router.View == RouterRule.Main)));
        }

        private sealed class Both : IDisposable
        {
            private readonly IDisposable _a, _b;

            public Both(IDisposable a, IDisposable b)
            {
                _a = a;
                _b = b;
            }

            public void Dispose()
            {
                _a.Dispose();
                _b.Dispose();
            }
        }
    }

    // Media's pages on the app's path (NB-73, MD-546; Media stays below AppShell: this is the one place naming both for it):
    //   - Opened (a level pushed) → Visit(its address, gallery | item) with its line state;
    //   - Followed (a link, MD-523) → Visit("link"): a Media target = the item page it opened; a place = that place's card (the card takes
    //     over: its line, the block inside it its state);
    //   - Changed at rest → Keep(the page's state); the carousel's next item = the same line, its address following (Q3); a level popped
    //     by Media's own Back (no router step) = the path returned to it;
    //   - PageReturned: a Media page's line → MediaService.Return (paused, MD-506); any other page or the path closed → Media closes;
    //   - MD-677: a gallery opened from inside the card (the bar's Media, «Explore all») is part of the card: no line of its own (the card's
    //     head keeps its ⌄); an item over it visits as usual, and the card's line handed back (its ‹) steps Media back to that gallery.
    public sealed class MediaPathLink : IDisposable
    {
        private readonly MediaService _media;
        private readonly IScreenRouter _router;
        private string _shown = "";
        private int _depth;
        private bool _returning;
        // The gallery level that lives in the card (MD-677) and the card's line it lives on
        private bool _inCard;
        private string _cardAddress = "";

        public MediaPathLink(MediaService media, IScreenRouter router)
        {
            _media = media;
            _router = router;
            if (_media == null || _router == null) return;
            _media.Opened += OnOpened;
            _media.Changed += OnChanged;
            _media.Closed += OnClosed;
            _media.Followed += OnFollowed;
            _router.PageReturned += OnReturned;
        }

        public void Dispose()
        {
            if (_media == null || _router == null) return;
            _media.Opened -= OnOpened;
            _media.Changed -= OnChanged;
            _media.Closed -= OnClosed;
            _media.Followed -= OnFollowed;
            _router.PageReturned -= OnReturned;
        }

        private void OnOpened()
        {
            if (!_returning && InCardGallery())
            {
                _inCard = true;
                _cardAddress = _router.Here ?? "";
                Remember();
                return;
            }
            if (!_returning)
            {
                var line = _media.Line;
                if (line != null) _router.Visit(line.Address, line.Kind, state: line);
            }
            Remember();
        }

        private void OnFollowed(string from, string to, bool missing)
        {
            string page = MediaAddressRule.PageOf(to);
            if (page != "" && _media.IsOpen)
            {
                var line = _media.Line;
                _router.Visit(line.Address, MediaDepthRule.Item, PathJump.Link, state: line);
                Remember();
                return;
            }
            var segments = ShowTarget.Parse(to ?? "");
            if (segments != null && segments.Count > 0 && segments[0].Prefix == ShowTarget.Place)
                _router.Visit(ShowTarget.Child("", ShowTarget.Place, segments[0].Id), CardPath.Kind, PathJump.Link);
        }

        private void OnChanged()
        {
            if (_returning || !_media.IsOpen) return;
            var line = _media.Line;
            int depth = _media.Levels.Count;
            if (_inCard && depth == 1)
            {
                if (depth < _depth) Quietly(() => _router.ReturnTo(_cardAddress));
                Remember();
                return;
            }
            if (depth < _depth) _router.ReturnTo(line.Address);
            else if (line.Address != _shown && depth == _depth && _shown != "") _router.Keep(_shown, line, line.Address);
            else _router.Keep(line.Address, line);
            Remember();
        }

        private void OnClosed()
        {
            _inCard = false;
            _cardAddress = "";
            _shown = "";
            _depth = 0;
        }

        private void OnReturned(string address, object state)
        {
            _returning = true;
            try
            {
                if (_inCard && _media.IsOpen && address == _cardAddress && _cardAddress != "")
                    while (_media.Levels.Count > 1) _media.Back();
                else if (state is MediaLineState line) _media.Return(line);
                else if (_media.IsOpen) _media.Close();
            }
            finally { _returning = false; }
            Remember();
        }

        private bool InCardGallery()
        {
            var way = _media.Origin?.Way ?? MediaOrigin.Kind.None;
            return _media.Levels.Count == 1 && _media.Levels[0] == MediaDepthRule.Gallery && (way == MediaOrigin.Kind.CardBar || way == MediaOrigin.Kind.SeeAll);
        }

        private void Quietly(Action step)
        {
            _returning = true;
            try { step(); }
            finally { _returning = false; }
        }

        private void Remember()
        {
            _shown = _media.Address;
            _depth = _media.Levels.Count;
        }
    }

    // Media's item page on the app's pages layer (MD-546, 583): an item level opened or changed → its MediaItemPage on one PageView (a
    // turn along the list keeps the view, its files go back); the gallery level and a closed stack → the page shuts. ✕ ends the path and ‹
    // is the router's (MediaPathLink hands the step to Media); off the path the page's close closes Media. The page loads over the card's
    // media (the wall's media folder before any card); the Item bar's Guide wears the guide's face (PoiCardHost.DressGuideFace); the panel's
    // About holds the record's About blocks in the card's views (PoiCardHost.DrawBlocks, MD-579). While it shows, the main screen's chrome gives way
    // (MainScreenHost.PageOver) and the card under it waits out of sight.
    public sealed class MediaPageMount : IDisposable
    {
        private readonly MediaService _media;
        private readonly Func<TimeRule> _time;
        private readonly PoiCardHost _card;
        private readonly Func<string> _filesRoot;
        private readonly Action<bool> _hideUnder;
        private ResourcesMediaSource _files;
        private IDisposable _about;

        public PageView View { get; }
        public MediaItemPage Page { get; private set; }
        // The mount now (one per app; tests and the Mini read its page)
        public static MediaPageMount Current { get; private set; }

        public static void ResetStaticState() => Current = null;

        public MediaPageMount(MediaService media, IScreenRouter router, VisualElement layer, PoiCardHost card, Func<TimeRule> time, Func<string> filesRoot = null,
            Action<bool> hideUnder = null)
        {
            _media = media;
            _hideUnder = hideUnder;
            _filesRoot = filesRoot;
            _card = card;
            _time = time;
            View = new PageView(layer, "md-item", "md-item-page") { PathRouter = () => router };
            Current = this;
            View.CloseAllRequested += () => { if (_media.IsOpen) _media.Close(); };
            MainScreenHost.PageOver = () => View.IsOpen;
            if (_media == null) return;
            _media.Opened += Show;
            _media.Changed += Show;
            _media.Closed += Shut;
        }

        public void Dispose()
        {
            if (_media != null)
            {
                _media.Opened -= Show;
                _media.Changed -= Show;
                _media.Closed -= Shut;
            }
            Shut();
            View.Root.RemoveFromHierarchy();
            MainScreenHost.PageOver = null;
            if (Current == this) Current = null;
        }

        private void Show()
        {
            if (!_media.IsOpen || _media.Levels.LastOrDefault() != MediaDepthRule.Item) { Shut(); return; }
            string item = _media.State.Item;
            if (Page != null && View.IsOpen && Page.Record?.id == item && _media.State.Page == Page.State) return;
            string was = View.Address;
            if (View.IsOpen) View.Clear(was);
            else View.Open(Files(), () => _media.Address, "");
            var record = _media.Set?.Items.FirstOrDefault(r => r?.id == item) ?? _media.Records.FirstOrDefault(r => r?.id == item);
            // - a video or an audio plays through the card's owners (the sound outlives the page: the Mini takes it, MD-274)
            Page = new MediaItemPage(_media, record, _media.State.Page, View, _time?.Invoke(), _card != null ? _card.Audio : null,
                _card != null ? _card.VideoService : null, _card != null ? _card.Preview : null);
            PoiCardHost.DressGuideFace?.Invoke(Page.ItemBar.Guide.Face);
            ShowAbout(record);
            Cover(true);
        }

        // The card's media when a card has loaded them, else the wall's own media folder (a page opened before any card)
        private IMediaSource Files()
        {
            if (_card != null && _card.Media != null) return _card.Media;
            string root = _filesRoot?.Invoke() ?? "";
            if (_files == null || _files.Root != root) _files = new ResourcesMediaSource(root);
            return _files;
        }

        // The record's About blocks in the panel, drawn by the card's own views (MD-579); none, or no card yet: caption and credit alone
        private void ShowAbout(MediaRecord record)
        {
            _about?.Dispose();
            _about = record?.about != null && record.about.Count > 0 && _card != null ? _card.DrawBlocks(record.about, Page.Panel.About) : null;
            Page.Panel.About.style.display = _about != null ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private void Shut()
        {
            _about?.Dispose();
            _about = null;
            Page = null;
            View.Shut();
            Cover(false);
        }

        // The card under the page waits out of sight (it comes back as it was when the page closes)
        private void Cover(bool on)
        {
            var sheet = _card != null ? _card.Sheet : null;
            if (sheet != null) sheet.Root.style.visibility = on ? Visibility.Hidden : StyleKeyword.Null;
            // - and everything under the pages layer (the screens host's: only the wall and the camera behind the page)
            _hideUnder?.Invoke(on);
        }
    }

    // Media's gallery page in the card (md-01, MD-638; U-MD4b): while the stack holds a gallery level and a card is there, its
    // MediaGalleryPage sits in the card's page slot over the blocks (PoiCardSheetView.PageSlot: the card's head, tile strip and bar stay);
    // an item over it keeps it under the item page (MediaPageMount covers the card), Back finds it as it was; a stack with no gallery
    // level, or closed, takes it away. The page loads over the card's media. A gallery that lives in the card (MD-677: the bar's Media,
    // «Explore all») closes when the card moves (its ⌄) or closes.
    // Its place (MD-226/402/670, U-MD4b part 2): the card's disc (Flow.WhereIntercept) toggles Screen || Wall through PagePlaceRule while
    // the gallery shows; the World place = the card's page over the wall (ShowPage overWall: its head and bar stay, at Full) and the same
    // page moved into a dock (TsSheet) there at the Media family's height; the wall is reachable while the main screen shows it
    // (`wallShown`, the camera or the Editor's demo wall). The place the visitor last used is kept for the session (place.last; saved by
    // the prefs block, MD-654). Its video tiles loop through a muted preview pool built while the gallery shows (VideoPreviewPool, MD-698),
    // never the card's one player.
    public sealed class MediaGalleryMount : IDisposable
    {
        private readonly MediaService _media;
        private readonly PoiCardHost _card;
        private readonly Func<TimeRule> _time;
        private readonly Func<TimeState> _clock;
        private readonly Func<TimeSweepRunner> _sweeper;
        private readonly Func<bool> _wallShown;
        private PoiCardSheetView _hooked;
        private PagePlace _last = PagePlaceRule.Default;

        public MediaGalleryPage Page { get; private set; }
        public VideoPreviewPool Previews { get; private set; }
        public PagePlace Place { get; private set; } = PagePlaceRule.Default;
        // The World place's dock (built on the first use, kept for the mount's life)
        public TsSheet Dock { get; private set; }
        // The mount now (one per app; tests read its page)
        public static MediaGalleryMount Current { get; private set; }

        public static void ResetStaticState() => Current = null;
        // A new visit: the place forgotten (place.last lives for the session only, MD-402)
        public void ForgetLast() => _last = PagePlaceRule.Default;

        public MediaGalleryMount(MediaService media, PoiCardHost card, Func<TimeRule> time, Func<TimeState> clock, Func<TimeSweepRunner> sweeper = null,
            Func<bool> wallShown = null)
        {
            _media = media;
            _wallShown = wallShown ?? (() => false);
            _card = card;
            _time = time;
            _clock = clock;
            _sweeper = sweeper;
            Current = this;
            if (_media == null) return;
            _media.Opened += Show;
            _media.Changed += Show;
            _media.Closed += Shut;
        }

        private void CardMoved(CardFlowRule.Move move) => CardClosed();

        private void CardClosed()
        {
            var way = _media?.Origin?.Way ?? MediaOrigin.Kind.None;
            if (Page != null && _media.IsOpen && (way == MediaOrigin.Kind.CardBar || way == MediaOrigin.Kind.SeeAll)) _media.Close();
        }

        public void Dispose()
        {
            if (_media != null)
            {
                _media.Opened -= Show;
                _media.Changed -= Show;
                _media.Closed -= Shut;
            }
            if (_hooked != null)
            {
                _hooked.Flow.Moved -= CardMoved;
                _hooked.CloseRequested -= CardClosed;
                if (_hooked.Flow.WhereIntercept == TakeWhere) _hooked.Flow.WhereIntercept = null;
            }
            Shut();
            if (Current == this) Current = null;
        }

        private void Show()
        {
            var sheet = _card != null ? _card.Sheet : null;
            if (sheet == null || !_media.IsOpen || !_media.Levels.Contains(MediaDepthRule.Gallery)) { Shut(); return; }
            if (Page != null) return;
            if (_hooked == null)
            {
                _hooked = sheet;
                sheet.Flow.Moved += CardMoved;
                sheet.CloseRequested += CardClosed;
            }
            Page = new MediaGalleryPage(_media, _card.Media, _time, _clock, _sweeper);
            Previews = VideoPreviewPool.Players(() => _card.Media);
            Page.UseMotion(_card.Preview, _card.VideoService, _card.ReduceMotionShown, _card.ShownPoiId, Previews);
            sheet.Flow.WhereIntercept = TakeWhere;
            Put(PagePlaceRule.Open(_last, sheet.MayGoOnWallFamily(BuiltInFamilies.Media), _wallShown()));
        }

        // The card's disc while the gallery shows: the other place when it can be reached (PagePlaceRule); else the card's own move
        private bool TakeWhere()
        {
            var sheet = _card?.Sheet;
            if (Page == null || sheet == null) return false;
            var to = PagePlaceRule.Toggle(Place, sheet.MayGoOnWallFamily(BuiltInFamilies.Media), _wallShown());
            if (to == Place) return false;
            _last = to;
            Put(to);
            return true;
        }

        // The page in `place`: the card's slot over the blocks, or the dock in the card's page over the wall
        private void Put(PagePlace place)
        {
            var sheet = _card.Sheet;
            Place = place;
            if (place == PagePlace.World)
            {
                if (Dock == null) Dock = new TsSheet(true) { name = "md-gallery-dock", BlockCm = _ => _card.Sheet?.DockCmOfFamily(BuiltInFamilies.Media) ?? -1f };
                sheet.PageSlot.Add(Dock);
                Page.PlaceIn(Dock);
                _card.GoTo(CardFlowRule.Place.Full);
                sheet.ShowPage(true, BuiltInFamilies.Media, true);
                Dock.Open(BuiltInFamilies.Media);
            }
            else
            {
                Page.PlaceIn(null);
                Dock?.RemoveFromHierarchy();
                sheet.PageSlot.Add(Page.Root);
                sheet.ShowPage(true, BuiltInFamilies.Media);
            }
            if (DevLog.IsOn(LogDomain.Card)) DevLog.Detail(LogDomain.Card, "[Media] the gallery's place: " + place + " (last " + _last + ")");
        }

        private void Shut()
        {
            if (Page == null) return;
            Page.PlaceIn(null);
            Page.Dispose();
            Page = null;
            Previews?.Dispose();
            Previews = null;
            Dock?.RemoveFromHierarchy();
            Place = PagePlaceRule.Default;
            if (_hooked != null && _hooked.Flow.WhereIntercept == TakeWhere) _hooked.Flow.WhereIntercept = null;
            _card?.Sheet?.ShowPage(false);
        }
    }
}
