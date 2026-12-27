// The card's own line on the app's path: its PathPage.
// Keeps the stop and the stack's scroll before a page opens over it, then shows them again.
// ‹ (TsSheet.AnswerBack) after every other owner: inner things, then its stops; a line a link brought skips the stops.
using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Card
{
    public sealed class CardPageState
    {
        public SheetStopRule.Stop Stop = SheetStopRule.Stop.Half;
    }

    public sealed class CardPath
    {
        public const string Kind = "card", BlockKind = "block", ViewerKind = "viewer";

        private static readonly List<CardPath> _attached = new();

        private readonly PoiCardSheetView _sheet;
        private readonly ScrollPart _scroll;
        private System.Action _pending;

        public PathPage Page { get; }

        public CardPath(PoiCardSheetView sheet)
        {
            _sheet = sheet;
            _scroll = new ScrollPart(sheet.Stack.Scroll);
            Page = new PathPage(Kind, sheet.Root) { Motion = false, Capture = () => new CardPageState { Stop = sheet.Stop }, Restore = Restore, Lost = Lost };
            sheet.Sheet.AnswerBack(Page, () => Root, () => !ByLink);
            Page.Add(_scroll);
            sheet.Shown += () => _pending?.Invoke();
            sheet.Root.RegisterCallback<AttachToPanelEvent>(_ => { if (!_attached.Contains(this)) _attached.Add(this); });
            sheet.Root.RegisterCallback<DetachFromPanelEvent>(_ => _attached.Remove(this));
            if (sheet.Root.panel != null) _attached.Add(this);
        }

        public static void ResetStaticState() => _attached.Clear();

        public static string AddressOf(string poiId) => string.IsNullOrEmpty(poiId) ? "" : ShowTarget.Child("", ShowTarget.Place, poiId);

        public static string BlockAddress(string poiId, string blockKey) => ShowTarget.Child(AddressOf(poiId), ShowTarget.Block, blockKey ?? "");

        public static string ViewerAddress(string under, int page) =>
            string.IsNullOrEmpty(under) ? "" : ShowTarget.Child(under, ShowTarget.Media, page.ToString(System.Globalization.CultureInfo.InvariantCulture));

        public static string CardOf(string address)
        {
            var segments = ShowTarget.Parse(address ?? "");
            return segments != null && segments.Count > 0 && segments[0].Prefix == ShowTarget.Place ? AddressOf(segments[0].Id) : "";
        }

        public static string PictureOf(string address, IReadOnlyList<TileStories.Data.POIData> places)
        {
            var segments = ShowTarget.Parse(address ?? "");
            if (segments == null || segments.Count == 0 || segments[0].Prefix != ShowTarget.Place || places == null) return "";
            TileStories.Data.POIData place = null;
            foreach (var p in places) if (p != null && p.id == segments[0].Id) { place = p; break; }
            if (place == null) return "";
            string block = null;
            int item = 0;
            foreach (var s in segments)
            {
                if (s.Prefix == ShowTarget.Block) block = s.Id;
                else if (s.Prefix == ShowTarget.Media && int.TryParse(s.Id, out int n)) item = n;
            }
            if (block == null) return BlockMediaRule.PlacePhoto(place);
            var images = BlockMediaRule.Images(place.card?.blocks?.Find(b => b != null && b.key == block));
            return images.Count == 0 ? "" : images[item >= 0 && item < images.Count ? item : 0];
        }

        public static void Opened(string poiId)
        {
            if (_attached.Count > 0) _attached[_attached.Count - 1].Open(poiId);
        }

        public IScreenRouter Router => _sheet.Root.panel != null ? ScreenRouter.Current : null;

        private bool Root => Router == null || Router.List().Count <= 1;

        private bool ByLink => Router != null && Router.List().Count > 0 && Router.List()[0].Here && Router.List()[0].Jump == PathJump.Link;

        public void Open(string poiId)
        {
            var router = ScreenRouter.Current;
            string address = AddressOf(poiId);
            if (router == null || address == "" || router.Here != address && CardOf(router.Here) == address) return;
            Page.Open(address, Kind, start: router.Here != address);
        }

        public void OpenOther(string poiId, string jump = PathJump.Place)
        {
            if (Router == null || string.IsNullOrEmpty(poiId)) return;
            Page.Open(AddressOf(poiId), Kind, jump: jump);
        }

        private void Restore(PageState state)
        {
            _pending = null;
            var segments = ShowTarget.Parse(state.Address);
            if (segments == null || segments.Count != 1 || segments[0].Prefix != ShowTarget.Place) return;
            string poi = segments[0].Id;
            _sheet.Takeover.Close();
            if (_sheet.Context?.Poi?.id != poi && SelectionEventBus.CurrentPoiId != poi) SelectionEventBus.Select(poi);
            if (!(state.Own is CardPageState card)) return;
            _pending = () =>
            {
                if (!_sheet.IsOpen || _sheet.Context?.Poi?.id != poi) return;
                _pending = null;
                if (card.Stop != SheetStopRule.Stop.Dismissed && card.Stop != _sheet.Stop) _sheet.SetStop(card.Stop);
                _scroll.Load(state);
            };
            _pending();
        }

        public void KeepScroll(System.Action rebind)
        {
            var state = new PageState();
            _scroll.Save(state);
            rebind();
            if (!float.IsNaN(state.Scroll)) _scroll.Load(state);
        }

        private void Lost()
        {
            _pending = null;
            _sheet.Takeover.Close();
            if (ScreenRouter.Current?.Here == "" && _sheet.IsOpen) SelectionEventBus.Clear();
        }
    }
}
