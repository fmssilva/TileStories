// The card on the wall (WP-110): a world container client.
// The phone card's blocks (no head, no buttons) in a 390 x 560 page in the kit's frame material, held by a WallPanelView beside its place;
// the panel's draw order is WallPanelView.Stack's (WorldStackRule); the host opens and closes it as CardFlowRule says.
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Card
{
    public sealed class CardOnWallView
    {
        public static readonly Vector2 DesignSize = new(390, 560);
        public const string FrameName = "card-on-wall", LineKind = "string";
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

        public bool Open(WallSession session, string poiId, System.Collections.Generic.IReadOnlyList<BlockStackBuilder.Entry> entries,
            BlockBindContext context, CardSettings settings)
        {
            if (session == null || entries == null || context == null) return false;
            Build();
            var copy = context.ForBlock(context.Media, context.Variant);
            copy.Host = new WallHost(_sheet);
            _stack.Bind(entries, copy);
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
            page.AddToClassList("ts-card");
            page.AddToClassList("poi-card--on-wall");
            _frame.Add(page);
            _stack = new BlockStackView(page, page, BlockRegistry.Shared);
            _stack.Footer.style.display = DisplayStyle.None;
            _stack.Scroll.style.flexGrow = 1;
            _frame.Q(className: TsMaterial.TapeClass)?.BringToFront();
        }

        private static System.Collections.Generic.IEnumerable<StyleSheet> SheetsOf(VisualElement e)
        {
            for (int i = 0; i < e.styleSheets.count; i++) yield return e.styleSheets[i];
        }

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
