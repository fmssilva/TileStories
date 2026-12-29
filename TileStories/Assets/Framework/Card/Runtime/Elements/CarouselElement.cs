// The carousel element: a swiped strip of captioned pictures.
// A NavStrip, not a horizontal ScrollView: sideways moves the strip, up or down scrolls the page; on the page a tap opens the item (ItemTap).
using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class CarouselElement : IElementComponent
    {
        public sealed class Item
        {
            public VisualElement Figure;
            public MediaFrame Frame;
            public MediaCaption Words;
            public TsTap Tap;
            public string OpensItem = "";
        }

        public const string GlidesClass = "ts-el-carousel__row--glides";
        private const string LastClass = "ts-el-carousel__item--last";

        public VisualElement Root { get; } = new();
        public NavStrip Strip { get; }
        public IReadOnlyList<Item> Items => _shown;

        private readonly List<Item> _pool = new();
        private readonly List<Item> _shown = new();

        public CarouselElement()
        {
            ElementStyle.Init(Root, BuiltInElements.Carousel);
            Root.AddToClassList("ts-el-media");
            Strip = new NavStrip("ts-el-carousel", "ts-el-carousel__viewport", "ts-el-carousel__row") { SnapsToItems = true };
            Root.Add(Strip.Viewport);
        }

        public void Bind(ElementRow row, ElementBindContext context)
        {
            Unbind();
            ElementStyle.Apply(Root, row, context);
            Strip.Row.EnableInClassList(GlidesClass, UiMotion.Plays(Root, MotionRule.ScrollTo));
            bool arch = ElementStyle.IsArch(row, context);
            foreach (var media in row.Media)
            {
                var item = Take();
                var (caption, credit) = MediaFrame.WordsOf(media, context);
                item.Frame.Show(context.Block?.Media, media.Asset, context.Block?.Strings, arch, ElementMediaRule.CarouselAspect);
                item.Words.Show(context.Compact ? "" : caption, context.Compact ? "" : credit);
                item.OpensItem = ItemTap.KeyOf(row, context, media.Asset);
                item.Tap = ItemTap.Hook(item.Figure, context, item.OpensItem);
                item.Figure.RemoveFromClassList(LastClass);
                Strip.Row.Add(item.Figure);
                _shown.Add(item);
            }
            if (_shown.Count > 0) _shown[_shown.Count - 1].Figure.AddToClassList(LastClass);
            Strip.Reset();
        }

        public void Unbind()
        {
            foreach (var item in _shown)
            {
                item.Figure.RemoveFromHierarchy();
                ItemTap.Unhook(item.Figure, ref item.Tap);
                item.OpensItem = "";
                item.Frame.Clear();
                item.Words.Show("", "");
                _pool.Add(item);
            }
            _shown.Clear();
            Strip.Row.RemoveFromClassList(NavStrip.SettlingClass);
            Strip.Reset();
        }

        private Item Take()
        {
            if (_pool.Count > 0)
            {
                var reused = _pool[_pool.Count - 1];
                _pool.RemoveAt(_pool.Count - 1);
                return reused;
            }
            var item = new Item { Figure = new VisualElement { name = "ts-el-carousel-item" }, Frame = new MediaFrame(), Words = new MediaCaption() };
            item.Figure.AddToClassList("ts-el-carousel__item");
            item.Figure.Add(item.Frame.Root);
            item.Figure.Add(item.Words.Root);
            return item;
        }
    }
}
