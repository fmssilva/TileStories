using System;
using TileStories.Card;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.AppShell
{
    // Media's composition at boot (AppBoot): the port the domains below Media open it through (MediaPort.Resolve: a session's object →
    // its MediaService), the card's files of a place for the implicit set (MediaService.FilesOf: CardMediaFilesRule over the shared
    // block registry) and the app's show targets for links (MediaService.Targets, MD-523). The one place that names both Card and Media
    // for this, and the path's link (MediaPathLink).
    public static class AppMediaHost
    {
        public static void Compose()
        {
            MediaPort.Resolve = go => go == null ? null : MediaService.Of(go.GetComponent<WallSession>());
            MediaService.FilesOf = (place, settings) => CardMediaFilesRule.Files(place, settings, BlockRegistry.Shared);
            MediaService.Targets = () => AppShowTargets.Current;
        }

        // Media's pages on the app's path for one wall session (the screens host holds it while the wall is in use; null: nothing to link)
        public static IDisposable LinkPath(WallSession session, IScreenRouter router) =>
            session == null || router == null ? null : new MediaPathLink(MediaService.Of(session), router);
    }

    // Media's pages on the app's path (NB-73, MD-546; Media stays below AppShell: this is the one place naming both for it):
    //   - Opened (a level pushed) → Visit(its address, gallery | item) with its line state;
    //   - Followed (a link, MD-523) → Visit("link"): a Media target = the item page it opened; a place = that place's card (the card takes
    //     over: its line, the block inside it its state);
    //   - Changed at rest → Keep(the page's state); the carousel's next item = the same line, its address following (Q3); a level popped
    //     by Media's own Back (no router step) = the path returned to it;
    //   - PageReturned: a Media page's line → MediaService.Return (paused, MD-506); any other page or the path closed → Media closes.
    public sealed class MediaPathLink : IDisposable
    {
        private readonly MediaService _media;
        private readonly IScreenRouter _router;
        private string _shown = "";
        private int _depth;
        private bool _returning;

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
            if (depth < _depth) _router.ReturnTo(line.Address);
            else if (line.Address != _shown && depth == _depth && _shown != "") _router.Keep(_shown, line, line.Address);
            else _router.Keep(line.Address, line);
            Remember();
        }

        private void OnClosed()
        {
            _shown = "";
            _depth = 0;
        }

        private void OnReturned(string address, object state)
        {
            _returning = true;
            try
            {
                if (state is MediaLineState line) _media.Return(line);
                else if (_media.IsOpen) _media.Close();
            }
            finally { _returning = false; }
            Remember();
        }

        private void Remember()
        {
            _shown = _media.Address;
            _depth = _media.Levels.Count;
        }
    }
}
