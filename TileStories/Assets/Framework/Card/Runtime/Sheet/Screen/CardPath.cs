// The card's own line on the app's path.
// A place's card = one line "poi:<id>" (kind card), kept at rest (scroll, stop) before a page opens from it and shown again as it was; the
// full view's lines are its takeover's PathPage's. Without a router (dev scenes, Edit Mode fixtures) nothing is visited.
using UnityEngine.UIElements;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Card
{
    public sealed class CardPageState
    {
        public float Scroll;
        public SheetStopRule.Stop Stop = SheetStopRule.Stop.Half;
    }

    public sealed class CardPath
    {
        public const string Kind = "card", BlockKind = "block", ViewerKind = "viewer";

        private readonly PoiCardSheetView _sheet;
        private IScreenRouter _router;

        public CardPath(PoiCardSheetView sheet)
        {
            _sheet = sheet;
            sheet.Root.RegisterCallback<AttachToPanelEvent>(_ => Hook());
            sheet.Root.RegisterCallback<DetachFromPanelEvent>(_ => Unhook());
        }

        public static string AddressOf(string poiId) => string.IsNullOrEmpty(poiId) ? "" : ShowTarget.Child("", ShowTarget.Place, poiId);

        public static string BlockAddress(string poiId, string blockKey) => ShowTarget.Child(AddressOf(poiId), ShowTarget.Block, blockKey ?? "");

        public static string ViewerAddress(string under, int page) =>
            string.IsNullOrEmpty(under) ? "" : ShowTarget.Child(under, ShowTarget.Media, page.ToString(System.Globalization.CultureInfo.InvariantCulture));

        public static string CardOf(string address)
        {
            var segments = ShowTarget.Parse(address ?? "");
            return segments != null && segments.Count > 0 && segments[0].Prefix == ShowTarget.Place ? AddressOf(segments[0].Id) : "";
        }

        public static string PictureOf(string address, System.Collections.Generic.IReadOnlyList<TileStories.Data.POIData> places)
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
            var router = ScreenRouter.Current;
            string address = AddressOf(poiId);
            if (router == null || address == "" || router.Here != address && CardOf(router.Here) == address) return;
            router.Visit(address, Kind, start: router.Here != address);
        }

        public IScreenRouter Router => _router != null && _router == ScreenRouter.Current ? _router : null;

        public void OpenOther(string poiId)
        {
            var router = Router;
            if (router == null || string.IsNullOrEmpty(poiId)) return;
            KeepCard();
            router.Visit(AddressOf(poiId), Kind, PathJump.Place);
        }

        public void KeepCard()
        {
            var router = Router;
            string address = AddressOf(_sheet.Context?.Poi?.id);
            if (router == null || address == "" || !_sheet.IsOpen) return;
            router.Keep(address, new CardPageState { Scroll = _sheet.Stack.Scroll.scrollOffset.y, Stop = _sheet.Stop });
        }

        private void Hook()
        {
            Unhook();
            _router = ScreenRouter.Current;
            if (_router != null) _router.PageReturned += OnPageReturned;
        }

        private void Unhook()
        {
            if (_router != null) _router.PageReturned -= OnPageReturned;
            _router = null;
        }

        private void OnPageReturned(string address, object state)
        {
            var takeover = _sheet.Takeover;
            if (PathPage.Replaying || state is PageState) return;
            if (address == "")
            {
                takeover.Close();
                if (_sheet.IsOpen) SelectionEventBus.Clear();
                return;
            }
            var segments = ShowTarget.Parse(address);
            bool ours = state == null || state is CardPageState;
            if (!ours || segments == null || segments.Count == 0 || segments[0].Prefix != ShowTarget.Place)
            {
                takeover.Close();
                return;
            }
            string poi = segments[0].Id;
            if (segments.Count != 1) return;
            takeover.Close();
            if (_sheet.Context?.Poi?.id != poi && SelectionEventBus.CurrentPoiId != poi) SelectionEventBus.Select(poi);
            if (state is CardPageState card) Restore(poi, card);
        }

        private void Restore(string poi, CardPageState state)
        {
            _sheet.Root.schedule.Execute(() =>
            {
                if (!_sheet.IsOpen || _sheet.Context?.Poi?.id != poi) return;
                if (state.Stop != SheetStopRule.Stop.Dismissed && state.Stop != _sheet.Stop) _sheet.SetStop(state.Stop);
                _sheet.Stack.Scroll.scrollOffset = new UnityEngine.Vector2(0f, state.Scroll);
            }).ExecuteLater(120);
        }
    }
}
