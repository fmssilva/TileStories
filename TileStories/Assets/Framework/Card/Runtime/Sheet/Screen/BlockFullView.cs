// A block in full view, on the takeover's scroll page.
// Bound through the takeover's media scope (BlockBindContext.FullView) while the card's own view stays bound under it; the page's scroll
// starts at the top, a view that fills the screen takes its height; the foot's page links turn to a sibling.
using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class BlockFullView
    {
        public const string BlockClass = "card-full-view__block";

        private readonly TakeoverView _takeover;
        private readonly BlockViewPool _views;
        private readonly PageFootView _foot = new();

        public PageFootView Foot => _foot;

        public ScrollView Scroll => _takeover.Scroll;

        public BlockFullView(TakeoverView takeover, BlockViewPool views)
        {
            _takeover = takeover;
            _views = views;
        }

        public bool TurnsBetweenBlocks => View != null && _takeover.IsOpen && _takeover.PageCount > 1;

        public TakeoverPageDrawer PagesFor(IReadOnlyList<BlockStackBuilder.Entry> entries, BlockBindContext context)
        {
            return (takeover, container, media, page) => PageFor(entries[page], context)(takeover, container, media, page);
        }

        public string BlockKey { get; private set; }
        public IBlockView View { get; private set; }
        public bool IsOpen => View != null && _takeover.IsOpen;

        public TakeoverPageDrawer PageFor(BlockStackBuilder.Entry entry, BlockBindContext context)
        {
            return (takeover, container, media, page) =>
            {
                string kind = entry.Definition?.Key;
                var view = _views.Take(kind);
                if (view == null) return;
                var full = context.ForBlock(media, entry.Variant);
                full.FullView = true;
                view.Bind(entry.Instance, full);
                view.Root.AddToClassList(BlockClass);
                TsScroll.Place(Scroll, 0f);
                container.Add(view.Root);
                View = view;
                BlockKey = entry.Instance.key;
                var chrome = PageChromeRule.Of(context.Settings?.components, entry.Instance);
                _takeover.ApplyChrome(chrome);
                _takeover.ShowTitle(!ShowsItsOwnTitle(entry, full));
                ShowFoot(container, chrome, context.Strings);
                takeover.WhenPageLeaves(() => Release(kind, view));
            };
        }

        private static bool ShowsItsOwnTitle(BlockStackBuilder.Entry entry, BlockBindContext bound) =>
            BlockSurfaces.Composes(entry.Definition)
            && ElementRules.HasOwnTitle(new ElementScope(entry.Instance, entry.Definition, bound.Poi?.card?.blocks, null, null), ElementRegistry.Shared,
                bound.At);

        private void ShowFoot(VisualElement container, PageChromeChoice chrome, CardStrings strings)
        {
            int page = _takeover.PageIndex, last = _takeover.PageCount - 1;
            if (!chrome.PrevNext || last < 1) return;
            string previous = page > 0 ? _takeover.NameOf(page - 1) : null;
            string next = page < last ? _takeover.NameOf(page + 1) : null;
            _foot.Show(strings?.Get(CardStrings.Keys.PagePrevious), previous, () => _takeover.Turn(-1),
                strings?.Get(CardStrings.Keys.PageNext), next, () => _takeover.Turn(1));
            container.Add(_foot.Root);
        }

        private void Release(string kind, IBlockView view)
        {
            if (_takeover.IsOpen) (view as ICollapsibleBlockView)?.Collapsing();
            view.Unbind();
            view.Root.RemoveFromClassList(BlockClass);
            view.Root.RemoveFromHierarchy();
            _foot.Root.RemoveFromHierarchy();
            _views.Return(kind, view);
            if (View != view) return;
            View = null;
            BlockKey = null;
        }
    }
}
