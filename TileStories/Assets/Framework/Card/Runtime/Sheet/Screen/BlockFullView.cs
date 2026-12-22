// A block in full view: its second view in the takeover.
// Bound through the takeover's media scope (BlockBindContext.FullView) while the card's own view stays bound under it; the page scrolls,
// a view that fills the screen takes its height; among its siblings a swipe or a chip turns to the next. Its PathPage keeps the scroll.
using System;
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

        public ScrollView Scroll { get; }

        public BlockFullView(TakeoverView takeover, BlockViewPool views)
        {
            _takeover = takeover;
            _views = views;
            Scroll = new ScrollView(ScrollViewMode.Vertical)
            {
                name = "card-full-view",
                verticalScrollerVisibility = ScrollerVisibility.Hidden,
                horizontalScrollerVisibility = ScrollerVisibility.Hidden,
            };
            Scroll.AddToClassList("card-full-view");
            Scroll.contentViewport.RegisterCallback<GeometryChangedEvent>(e => Scroll.contentContainer.style.minHeight = e.newRect.height);

            var swipe = new SwipeGrab(Scroll.contentViewport, travel => TurnsBetweenBlocks && SwipeGrabRule.ClaimsPointer(travel), leavesToParts: true);
            swipe.Moved += travel => Scroll.style.translate = new Translate(
                SwipePageRule.DragOffset(travel.x, _takeover.PageIndex > 0, _takeover.PageIndex < _takeover.PageCount - 1), 0f);
            swipe.Released += travel =>
            {
                Scroll.style.translate = StyleKeyword.Null;
                int direction = SwipePageRule.Direction(travel, Scroll.contentViewport.layout.width);
                if (direction != 0) _takeover.Turn(direction);
            };
            swipe.Cancelled += () => Scroll.style.translate = StyleKeyword.Null;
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
                Scroll.scrollOffset = UnityEngine.Vector2.zero;
                Scroll.Add(view.Root);
                container.Add(Scroll);
                View = view;
                BlockKey = entry.Instance.key;
                var chrome = PageChromeRule.Of(context.Settings?.components, entry.Instance);
                _takeover.ApplyChrome(chrome);
                _takeover.ShowTitle(!ShowsItsOwnTitle(entry, full));
                ShowFoot(chrome, context.Strings);
                takeover.WhenPageLeaves(() => Release(kind, view));
            };
        }

        private static bool ShowsItsOwnTitle(BlockStackBuilder.Entry entry, BlockBindContext bound) =>
            BlockSurfaces.Composes(entry.Definition)
            && ElementRules.HasOwnTitle(new ElementScope(entry.Instance, entry.Definition, bound.Poi?.card?.blocks, null, null), ElementRegistry.Shared,
                bound.At);

        private void ShowFoot(PageChromeChoice chrome, CardStrings strings)
        {
            int page = _takeover.PageIndex, last = _takeover.PageCount - 1;
            if (!chrome.PrevNext || last < 1) return;
            string previous = page > 0 ? _takeover.NameOf(page - 1) : null;
            string next = page < last ? _takeover.NameOf(page + 1) : null;
            _foot.Show(strings?.Get(CardStrings.Keys.PagePrevious), previous, () => _takeover.Turn(-1),
                strings?.Get(CardStrings.Keys.PageNext), next, () => _takeover.Turn(1));
            Scroll.Add(_foot);
        }

        private void Release(string kind, IBlockView view)
        {
            if (_takeover.IsOpen) (view as ICollapsibleBlockView)?.Collapsing();
            view.Unbind();
            view.Root.RemoveFromClassList(BlockClass);
            view.Root.RemoveFromHierarchy();
            _foot.RemoveFromHierarchy();
            _views.Return(kind, view);
            if (View != view) return;
            View = null;
            BlockKey = null;
        }
    }
}
