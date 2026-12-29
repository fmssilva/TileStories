// The picture pair element: two pictures side by side in one proportion.
// Each with its caption and credit (ElementMediaRule.PairAspect); on the page a tap on either opens its own file's Média item (ItemTap).
// Both pictures move with the row's motion (IFramedPictures).
using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class PicturePairElement : IElementComponent, IFramedPictures
    {
        public sealed class Side
        {
            public VisualElement Figure;
            public MediaFrame Frame;
            public MediaCaption Words;
            public TsTap Tap;
            public string OpensItem = "";
        }

        public VisualElement Root { get; } = new();
        public IReadOnlyList<Side> Sides => _sides;
        public IReadOnlyList<VisualElement> Pictures => _pictures;

        private readonly Side[] _sides = new Side[2];
        private readonly List<VisualElement> _pictures = new();

        public PicturePairElement()
        {
            ElementStyle.Init(Root, BuiltInElements.PicturePair);
            Root.AddToClassList("ts-el-media");
            for (int i = 0; i < _sides.Length; i++)
            {
                var side = new Side { Figure = new VisualElement { name = "ts-el-pair-" + i }, Frame = new MediaFrame(), Words = new MediaCaption() };
                side.Figure.AddToClassList("ts-el-picture-pair__side");
                if (i > 0) side.Figure.AddToClassList("ts-el-picture-pair__side--second");
                side.Figure.Add(side.Frame.Root);
                side.Figure.Add(side.Words.Root);
                _sides[i] = side;
                Root.Add(side.Figure);
            }
        }

        public void Bind(ElementRow row, ElementBindContext context)
        {
            ElementStyle.Apply(Root, row, context);
            var media = row.Media;
            bool arch = ElementStyle.IsArch(row, context);
            _pictures.Clear();
            for (int i = 0; i < _sides.Length; i++)
            {
                var side = _sides[i];
                var item = i < media.Count ? media[i] : default;
                var (caption, credit) = i < media.Count ? MediaFrame.WordsOf(item, context) : ("", "");
                bool shown = side.Frame.Show(context.Block?.Media, item.Asset, context.Block?.Strings, arch, ElementMediaRule.PairAspect);
                side.Words.Show(context.Compact ? "" : caption, context.Compact ? "" : credit);
                if (shown) _pictures.Add(side.Frame.Picture);
                ItemTap.Unhook(side.Figure, ref side.Tap);
                side.OpensItem = shown ? ItemTap.KeyOf(row, context, item.Asset) : "";
                side.Tap = ItemTap.Hook(side.Figure, context, side.OpensItem);
            }
        }

        public void Unbind()
        {
            foreach (var side in _sides)
            {
                ItemTap.Unhook(side.Figure, ref side.Tap);
                side.OpensItem = "";
                side.Frame.Clear();
                side.Words.Show("", "");
            }
            _pictures.Clear();
        }
    }
}
