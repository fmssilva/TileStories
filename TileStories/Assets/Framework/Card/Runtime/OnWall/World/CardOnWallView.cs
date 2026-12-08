using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Card
{
    // The card on the wall (WP-01..08, WP-106, WP-110 "tablet + Mini"; the Lab's world/card-wall.js; plan WC W7 / WP2 T1): a client of the
    // world container. The phone card's own blocks (a second BlockStackView bound with the open card's entries, no header bar, no buttons)
    // at the phone card's width in a 390 x 560 page inside the App tab's "frame" material (Premium a thin dense-glass edge, Playful the hand
    // frame and its tape), scrolling; held by a WallPanelView beside the place (UiDocumentContent: spot, size, turn, gestures, the reset,
    // the edge guide, one panel per place), class "panel" with card.json > on_the_wall's cells, the container's soft S line (WP-106).
    // The host (PoiCardHost) opens and closes it as CardFlowRule says; it holds no flow state.
    public sealed class CardOnWallView
    {
        public static readonly Vector2 DesignSize = new(390, 560);
        public const string FrameName = "card-on-wall", LineKind = "string";
        // The hero's height on the wall's 560 px page (the Lab's card-wall.js: the picture first, about half the page)
        public const float HeroPx = 280f;

        private readonly PoiCardSheetView _sheet;
        private VisualElement _frame;
        private BlockStackView _stack;
        private UiDocumentContent _content;

        public CardOnWallView(PoiCardSheetView sheet) => _sheet = sheet;

        public WallPanelView Panel { get; private set; }
        public string PoiId { get; private set; }
        public bool Shown => Panel != null;
        public BlockStackView Stack => _stack;
        public VisualElement Frame => _frame;

        // Put the card of `poiId` (its stack entries and context, the sheet's) on the wall beside its place; false without its marker
        public bool Open(WallSession session, string poiId, System.Collections.Generic.IReadOnlyList<BlockStackBuilder.Entry> entries,
            BlockBindContext context, CardSettings settings)
        {
            if (session == null || entries == null || context == null) return false;
            Build();
            var copy = context.ForBlock(context.Media, context.Variant);
            copy.Host = new WallHost(_sheet);
            _stack.Bind(entries, copy);
            // - the hero to the frame's edge at the tablet's own height (no sheet stops on the wall), its words at its foot
            _stack.HeaderView?.SetHeroLayout(HeroPx, HeroPx);
            _content ??= new UiDocumentContent(_frame, DesignSize);
            var onWall = settings?.on_the_wall;
            var panel = WallPanelView.Make(session, poiId, WorldClasses.Panel, () => onWall?.world, _content);
            if (panel == null) { _stack.UnbindAll(); return false; }
            panel.LineCell = () => onWall?.line;
            panel.LineKind = LineKind;
            panel.HeldShape = TsHalo.Box;
            Panel = panel;
            PoiId = poiId;
            return true;
        }

        // Over everything on the wall, as On tap (OT-67): the other places' markers (world canvases, order 0) never draw over the card; its
        // document's renderer comes a frame after the panel, so the host keeps it each frame
        public void KeepOnTop()
        {
            if (Panel == null) return;
            foreach (var r in Panel.GetComponentsInChildren<Renderer>())
                if (r.sortingOrder != OnTapHost.SortingOrder) r.sortingOrder = OnTapHost.SortingOrder;
        }

        // Take the card off the wall: its panel goes (the place's next client makes its own)
        public void Close()
        {
            var panel = Panel;
            Panel = null;
            PoiId = null;
            _stack?.UnbindAll();
            if (panel != null && panel.Content == _content) Object.Destroy(panel.gameObject);
        }

        private void Build()
        {
            if (_frame != null) return;
            _frame = new VisualElement { name = FrameName };
            _frame.style.width = DesignSize.x;
            _frame.style.height = DesignSize.y;
            foreach (var sheet in SheetsOf(_sheet.Layer)) _frame.styleSheets.Add(sheet);
            TsMaterial.Wear(_frame, "frame");
            var page = new VisualElement { name = FrameName + "-page" };
            page.style.flexGrow = 1;
            page.style.overflow = Overflow.Hidden;
            page.AddToClassList(WallPanelView.PageClass);
            // - the card's own classes on the page: its tokens and block looks reach the copy as on the phone
            page.AddToClassList("ts-card");
            page.AddToClassList("poi-card--on-wall");
            _frame.Add(page);
            _stack = new BlockStackView(page, page, BlockRegistry.Shared);
            // - no bar, buttons or footer CTA on the wall (WP-01): the hero runs to the frame's edge, then the blocks
            _stack.Footer.style.display = DisplayStyle.None;
            _stack.Scroll.style.flexGrow = 1;
            _frame.Q(className: TsMaterial.TapeClass)?.BringToFront();
        }

        private static System.Collections.Generic.IEnumerable<StyleSheet> SheetsOf(VisualElement e)
        {
            for (int i = 0; i < e.styleSheets.count; i++) yield return e.styleSheets[i];
        }

        // What a block on the wall may ask of its card: drawn as at Full in its 560 px page; everything else is the phone sheet's
        private sealed class WallHost : IBlockHost
        {
            private readonly PoiCardSheetView _sheet;
            public WallHost(PoiCardSheetView sheet) => _sheet = sheet;
            public SheetStopRule.Stop Stop => SheetStopRule.Stop.Full;
            public float FullHeight => DesignSize.y;
            public void ShowOnWall() { }
            public void ShowHeaderAtPeek() { }
            public void SelectPoi(string poiId) => ((IBlockHost)_sheet).SelectPoi(poiId);
            public bool TryGetViewer(out Vector3 wallPosition) => ((IBlockHost)_sheet).TryGetViewer(out wallPosition);
            public void OpenUrl(string url) => ((IBlockHost)_sheet).OpenUrl(url);
            public void OpenTakeover(string name, int pageCount, int startPage, TakeoverPageDrawer drawPage) => _sheet.OpenTakeover(name, pageCount, startPage, drawPage);
            public void ScrollToBlock(string blockKey, string elementKey) { }
            public void OpenFullView(string blockKey) => _sheet.OpenFullView(blockKey);
        }
    }
}
