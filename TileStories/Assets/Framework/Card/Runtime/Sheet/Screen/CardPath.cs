using UnityEngine.UIElements;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Card
{
    // The card's line state on the app's path: where the card was scrolled and its stop (AP1 §1, dev 12 Dec: the stop comes back too)
    public sealed class CardPageState
    {
        public float Scroll;
        public SheetStopRule.Stop Stop = SheetStopRule.Stop.Half;
    }

    // A block's page in the full view: its block and where it was scrolled (a viewer over it returns to it there, _3.3 S2b)
    public sealed class CardFullPageState
    {
        public string Block = "";
        public float Scroll;
    }

    // The card's pages on the app's path (NB-61, 73; the lines are AppShell's router's, reached through IScreenRouter):
    //   - a place's card = one line "poi:<id>" (kind card): visited when it opens -- a base's own control (a marker, an Explore or You row)
    //     starts a new path; an opener inside a page visits first with its jump (another place: "place"; a link: "link");
    //   - before a page opens from the card its state is kept on its line (scroll, stop; Screen ‖ Wall never: it follows the last place);
    //   - the full view's pages: a block's page "poi:<id>/b:<key>" (kind block), a viewer "<the page or card under it>/m:<n>" (kind viewer);
    //   - PageReturned: the card again (another place's card selected first) at its scroll and stop; a block's page again at its scroll;
    //     "" (the path closed) or a page of another owner closes the full view (and "" the card).
    // Without a router (dev scenes, Edit Mode fixtures) nothing is visited: the sheet behaves as before.
    public sealed class CardPath
    {
        public const string Kind = "card", BlockKind = "block", ViewerKind = "viewer";

        private readonly PoiCardSheetView _sheet;
        private IScreenRouter _router;

        public CardPath(PoiCardSheetView sheet)
        {
            _sheet = sheet;
            // - the router's PageReturned reaches the sheet only while it is on a panel (no listener left behind by a scene that went)
            sheet.Root.RegisterCallback<AttachToPanelEvent>(_ => Hook());
            sheet.Root.RegisterCallback<DetachFromPanelEvent>(_ => Unhook());
        }

        // "poi:<id>" ("" for no place)
        public static string AddressOf(string poiId) => string.IsNullOrEmpty(poiId) ? "" : ShowTarget.Child("", ShowTarget.Place, poiId);

        // "poi:<id>/b:<key>"
        public static string BlockAddress(string poiId, string blockKey) => ShowTarget.Child(AddressOf(poiId), ShowTarget.Block, blockKey ?? "");

        // The card an address of the card's pages sits on ("poi:<id>" of "poi:<id>/b:x/m:1"); "" when it is not a place's
        public static string CardOf(string address)
        {
            var segments = ShowTarget.Parse(address ?? "");
            return segments != null && segments.Count > 0 && segments[0].Prefix == ShowTarget.Place ? AddressOf(segments[0].Id) : "";
        }

        // The card of `poiId` opened (PoiCardHost.Show): a new path unless an opener already put it on top
        public static void Opened(string poiId)
        {
            var router = ScreenRouter.Current;
            string address = AddressOf(poiId);
            if (router == null || address == "") return;
            router.Visit(address, Kind, start: router.Here != address);
        }

        // The router this card listens to (hooked while the sheet is on a panel and it is the app's one); null = the card is off the path
        public IScreenRouter Router => _router != null && _router == ScreenRouter.Current ? _router : null;

        // A block of this card opens another place's card (NB-61: a jump "place"): this card's state kept, the other card visited first
        public void OpenOther(string poiId)
        {
            var router = Router;
            if (router == null || string.IsNullOrEmpty(poiId)) return;
            KeepCard();
            router.Visit(AddressOf(poiId), Kind, PathJump.Place);
        }

        // The card's state at rest on its line (before a page opens from it)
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
            if (takeover.Syncing) return;
            if (address == "")
            {
                takeover.Close();
                if (_sheet.IsOpen) SelectionEventBus.Clear();
                return;
            }
            var segments = ShowTarget.Parse(address);
            // - another owner's page (Media's gallery may share a block's address, MD-549): told apart by its state
            bool ours = state == null || state is CardPageState || state is CardFullPageState;
            if (!ours || segments == null || segments.Count == 0 || segments[0].Prefix != ShowTarget.Place)
            {
                takeover.Close();
                return;
            }
            string poi = segments[0].Id;
            if (segments.Count == 1)
            {
                takeover.Close();
                if (_sheet.Context?.Poi?.id != poi && SelectionEventBus.CurrentPoiId != poi) SelectionEventBus.Select(poi);
                if (state is CardPageState card) Restore(poi, card);
                return;
            }
            // - a block's page of this card: open again at its scroll (a viewer is never returned to: it is always the top line)
            if (segments.Count == 2 && segments[1].Prefix == ShowTarget.Block && _sheet.Context?.Poi?.id == poi)
                _sheet.FullViewOpener.ReturnToPage(segments[1].Id, state as CardFullPageState);
        }

        // The card back as it was: its stop, then its scroll once the stack is laid out again (another place's card binds first)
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
