// Media's composition at boot and its two pages on the app's path.
// The item page (MediaPageMount) and the card's gallery (MediaGalleryMount), PathPages of owner "media": the item grows from its tile,
// a Media line handed back is MediaService.Return (paused), one left off the path closes Media; MD-677: the card's gallery has no line; its place is the visitor's media.place (U-MD11), on the wall its dock prints its tiles through its skeleton; the layer reads its records by id (See through, the printer) and loads a 3D record's model from the card's media (Models, U-MD-3D-WORLD).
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
    public static class AppMediaHost
    {
        public static void Compose()
        {
            MediaPort.Resolve = go => go == null ? null : MediaService.Of(go.GetComponent<WallSession>());
            MediaService.FilesOf = (place, settings) => CardMediaFilesRule.Files(place, settings, BlockRegistry.Shared);
            MediaService.Targets = () => AppShowTargets.Current;
        }

        public static IDisposable LinkPath(WallSession session, IScreenRouter router, VisualElement pages, PoiCardHost card = null,
            Action<bool> hideUnder = null)
        {
            if (session == null || router == null || pages == null) return null;
            var media = MediaService.Of(session);
            var layer = WorldLayer.Of(session);
            ResourcesMediaSource files = null;
            if (layer != null)
            {
                layer.Records = id => media?.Set?.Items.FirstOrDefault(r => r?.id == id) ?? media?.Records.FirstOrDefault(r => r?.id == id);
                layer.Models = () => card != null ? card.Files : files ??= new ResourcesMediaSource(session.Config?.card_settings?.media_resources_path ?? "")
                {
                    FrameworkDefaults = CardMediaLibraryLookup.Framework,
                    WallDefaults = CardMediaLibraryLookup.WallFrom(session.Config?.card_settings?.default_media_library_resources_path),
                };
            }
            var page = new MediaPageMount(media, router, pages, card, () => WallTimeHost.Of(session)?.State?.Rule,
                () => session.Config?.card_settings?.media_resources_path ?? "", hideUnder);
            IDisposable mounts = card == null ? page : new Both(page, new MediaGalleryMount(media, card, () => WallTimeHost.Of(session)?.State?.Rule,
                () => WallTimeHost.Of(session)?.State, () => WallTimeHost.Of(session)?.Sweeper, () => router.View == RouterRule.Main, router));
            return new Both(mounts, new Unlink(() => { if (layer != null) (layer.Records, layer.Models) = (null, null); }));
        }

        public const string Owner = "media";

        public static MediaLineState LineOf(MediaService media, string address, MediaLineState shown, MediaItemState page = null)
        {
            var line = media != null && media.IsOpen ? media.LineAt(address) : null;
            if (line != null || shown == null || shown.Address != address) return line ?? shown;
            return new MediaLineState
            {
                Address = shown.Address, Kind = shown.Kind, Subject = shown.Subject, Item = shown.Item, Origin = shown.Origin, Page = page?.Copy() ?? shown.Page,
                Filter = shown.Filter, List = shown.List, Way = shown.Way, Under = shown.Under,
            };
        }

        public static bool InCardGallery(MediaService media)
        {
            var way = media.Origin?.Way ?? MediaOrigin.Kind.None;
            return media.Levels.Count >= 1 && media.Levels[0] == MediaDepthRule.Gallery && (way == MediaOrigin.Kind.CardBar || way == MediaOrigin.Kind.SeeAll);
        }

        private sealed class Unlink : IDisposable
        {
            private Action _undo;

            public Unlink(Action undo) => _undo = undo;

            public void Dispose()
            {
                _undo?.Invoke();
                _undo = null;
            }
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

    public sealed class MediaPageMount : IDisposable
    {
        private readonly MediaService _media;
        private readonly IScreenRouter _router;
        private readonly Func<TimeRule> _time;
        private readonly PoiCardHost _card;
        private readonly Func<string> _filesRoot;
        private readonly Action<bool> _hideUnder;
        private ResourcesMediaSource _files;
        private IDisposable _about;
        private MediaLineState _shown;
        private string _jump = "";
        private string _under = "";

        public PageView View { get; }
        public MediaItemPage Page { get; private set; }
        public static MediaPageMount Current { get; private set; }

        public static void ResetStaticState() => Current = null;

        public MediaPageMount(MediaService media, IScreenRouter router, VisualElement layer, PoiCardHost card, Func<TimeRule> time, Func<string> filesRoot = null,
            Action<bool> hideUnder = null)
        {
            _media = media;
            _router = router;
            _hideUnder = hideUnder;
            _filesRoot = filesRoot;
            _card = card;
            _time = time;
            View = TsItemPage.NewView(layer, "md-item", "md-item-page", AppMediaHost.Owner);
            View.PathRouter = () => router;
            View.Path.Capture = () => AppMediaHost.LineOf(_media, View.Path.Address, _shown, Page?.State);
            View.Path.Restore = Restore;
            View.Path.Lost = Lost;
            Current = this;
            View.CloseAllRequested += () => { if (_media.IsOpen) _media.Close(); };
            MainScreenHost.PageOver = () => View.IsOpen;
            if (_media == null) return;
            _media.Opened += Show;
            _media.Changed += Show;
            _media.Closed += Shut;
            _media.Followed += OnFollowed;
        }

        public void Dispose()
        {
            if (_media != null)
            {
                _media.Opened -= Show;
                _media.Changed -= Show;
                _media.Closed -= Shut;
                _media.Followed -= OnFollowed;
            }
            Close(false);
            View.Root.RemoveFromHierarchy();
            MainScreenHost.PageOver = null;
            if (Current == this) Current = null;
        }

        private void Restore(PageState state)
        {
            if (state.Own is MediaLineState line) _media.Return(line);
        }

        private void Lost()
        {
            if (!_media.IsOpen) return;
            if (CardsOwnGalleryIsBack()) while (_media.Levels.Count > 1) _media.Back();
            else _media.Close();
        }

        private bool CardsOwnGalleryIsBack() => AppMediaHost.InCardGallery(_media) && _under != "" && _router.Here == _under;

        private string LineUnder(string address)
        {
            string here = _router.Here;
            if (here != address) return here;
            var rows = _router.List();
            return rows.Count >= 2 ? rows[1].Address : "";
        }

        private void OnFollowed(string from, string to, bool missing)
        {
            if (MediaAddressRule.PageOf(to) != "")
            {
                _jump = PathJump.Link;
                return;
            }
            var segments = ShowTarget.Parse(to ?? "");
            if (segments != null && segments.Count > 0 && segments[0].Prefix == ShowTarget.Place) _card?.Sheet?.Path.OpenOther(segments[0].Id, PathJump.Link);
        }

        private void Show()
        {
            if (!_media.IsOpen || _media.Levels.LastOrDefault() != MediaDepthRule.Item) { Shut(); return; }
            string item = _media.State.Item;
            string jump = _jump;
            _jump = "";
            if (Page != null && View.IsOpen && Page.Record?.id == item && _media.State.Page == Page.State && jump == "") return;
            var line = _media.Line;
            bool stay = View.IsOpen && jump == "" && !PathPage.Replaying;
            var previous = stay ? Page : null;
            if (stay) View.Clear(line.Address);
            else
            {
                _under = LineUnder(line.Address);
                View.Open(Files(), line.Address, line.Kind, _media.From, jump, _under);
            }
            _shown = line;
            var record = _media.Set?.Items.FirstOrDefault(r => r?.id == item) ?? _media.Records.FirstOrDefault(r => r?.id == item);
            Page = new MediaItemPage(_media, record, _media.State.Page, View, _time?.Invoke(), _card != null ? _card.Audio : null,
                _card != null ? _card.VideoService : null, _card != null ? _card.Preview : null, previous);
            PoiCardHost.DressGuideFace?.Invoke(Page.ItemBar.Guide.Face);
            ShowAbout(record);
            Cover(true);
        }

        private IMediaSource Files()
        {
            if (_card != null && _card.Media != null) return _card.Media;
            string root = _filesRoot?.Invoke() ?? "";
            if (_files == null || _files.Root != root) _files = new ResourcesMediaSource(root);
            return _files;
        }

        private void ShowAbout(MediaRecord record)
        {
            _about?.Dispose();
            _about = record?.about != null && record.about.Count > 0 && _card != null ? _card.DrawBlocks(record.about, Page.Panel.About) : null;
            Page.Panel.About.style.display = _about != null ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private void Shut() => Close(true);

        private void Close(bool leaving)
        {
            if (leaving) View.Close();
            else View.Shut();
            _about?.Dispose();
            _about = null;
            Page = null;
            Cover(false);
        }

        private void Cover(bool on)
        {
            var sheet = _card != null ? _card.Sheet : null;
            if (sheet != null) sheet.Root.style.visibility = on ? Visibility.Hidden : StyleKeyword.Null;
            _hideUnder?.Invoke(on);
        }
    }

    public sealed class MediaGalleryMount : IDisposable
    {
        private readonly MediaService _media;
        private readonly PoiCardHost _card;
        private readonly Func<TimeRule> _time;
        private readonly Func<TimeState> _clock;
        private readonly Func<TimeSweepRunner> _sweeper;
        private readonly Func<bool> _wallShown;
        private readonly IScreenRouter _router;
        private PoiCardSheetView _hooked;
        private PathPage _path;
        private MediaLineState _shown;

        public MediaGalleryPage Page { get; private set; }
        public VideoPreviewPool Previews { get; private set; }
        public PagePlace Place { get; private set; } = PagePlaceRule.Default;
        public TsSheet Dock { get; private set; }
        public static MediaGalleryMount Current { get; private set; }

        public static void ResetStaticState() => Current = null;

        public MediaGalleryMount(MediaService media, PoiCardHost card, Func<TimeRule> time, Func<TimeState> clock, Func<TimeSweepRunner> sweeper = null,
            Func<bool> wallShown = null, IScreenRouter router = null)
        {
            _media = media;
            _router = router;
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
            if (Page != null)
            {
                _shown = _path != null ? _media.LineAt(_path.Address) ?? _shown : _shown;
                return;
            }
            if (_hooked == null)
            {
                _hooked = sheet;
                sheet.Flow.Moved += CardMoved;
                sheet.CloseRequested += CardClosed;
            }
            Page = new MediaGalleryPage(_media, _card.Media, _time, _clock, _sweeper, AppMediaHost.Owner);
            Previews = VideoPreviewPool.Players(() => _card.Media);
            Page.UseMotion(_card.Preview, _card.VideoService, _card.ReduceMotionShown, _card.ShownPoiId, Previews);
            sheet.Flow.WhereIntercept = TakeWhere;
            Put(PagePlaceRule.Open(MediaSettings.PlaceChoice, sheet.MayGoOnWallFamily(BuiltInFamilies.Media), _wallShown()));
            if (_router == null || AppMediaHost.InCardGallery(_media) || _media.Levels.LastOrDefault() != MediaDepthRule.Gallery) return;
            _shown = _media.Line;
            _path = Page.Skeleton.Path;
            _path.Router = () => _router;
            _path.Motion = false;
            _path.Hide = null;
            _path.Lost = () => { if (_media.IsOpen) _media.Close(); };
            _path.ToScreen = ToScreen;
            _path.Capture = () => AppMediaHost.LineOf(_media, _path.Address, _shown);
            _path.Open(_shown.Address, _shown.Kind, _media.From);
        }

        public bool ToScreen()
        {
            if (Page == null || _card?.Sheet == null || Place != PagePlace.World) return false;
            Put(PagePlace.Screen);
            return true;
        }

        private bool TakeWhere()
        {
            var sheet = _card?.Sheet;
            if (Page == null || sheet == null) return false;
            var to = PagePlaceRule.Toggle(Place, sheet.MayGoOnWallFamily(BuiltInFamilies.Media), _wallShown());
            if (to == Place) return false;
            MediaSettings.PlaceChoice = to;
            Put(to);
            return true;
        }

        private void Put(PagePlace place)
        {
            var sheet = _card.Sheet;
            Place = place;
            Page.Skeleton.Head = place == PagePlace.World ? null : sheet.Flow.Bar;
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
            if (DevLog.IsOn(LogDomain.Card)) DevLog.Detail(LogDomain.Card, "[Media] the gallery's place: " + place + " (chosen " + MediaSettings.PlaceChoice + ")");
        }

        private void Shut()
        {
            if (Page == null) return;
            _path?.Shut();
            _path = null;
            Page.PlaceIn(null);
            Page.Skeleton.Head = null;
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
