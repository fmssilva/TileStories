// The picture element: one picture in the kit's frame.
// Its own proportion, rectangle or arch, inset or full bleed; on the page a tap opens its file's Média item (ItemTap).
// Its picture is what the row's parallax / slow zoom / pan moves (IFramedPictures); loads through the block's media scope.
using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class PictureElement : IElementComponent, IFramedPictures
    {
        public VisualElement Root { get; } = new();
        public MediaFrame Frame { get; }
        public MediaCaption Words { get; }
        public IReadOnlyList<VisualElement> Pictures => _pictures;
        public string OpensItem { get; private set; } = "";

        private readonly List<VisualElement> _pictures = new();
        private TsTap _tap;

        public PictureElement()
        {
            ElementStyle.Init(Root, BuiltInElements.Picture);
            Root.AddToClassList("ts-el-media");
            Frame = new MediaFrame();
            Frame.Root.name = "ts-el-picture-frame";
            Words = new MediaCaption();
            Root.Add(Frame.Root);
            Root.Add(Words.Root);
        }

        public void Bind(ElementRow row, ElementBindContext context)
        {
            ElementStyle.Apply(Root, row, context);
            var media = row.Media;
            var item = media.Count > 0 ? media[0] : default;
            var (caption, credit) = media.Count > 0 ? MediaFrame.WordsOf(item, context) : ("", "");
            bool shown = Frame.Show(context.Block?.Media, item.Asset, context.Block?.Strings, ElementStyle.IsArch(row, context));
            Words.Show(context.Compact ? "" : caption, context.Compact ? "" : credit);
            _pictures.Clear();
            if (shown) _pictures.Add(Frame.Picture);
            ItemTap.Unhook(Root, ref _tap);
            OpensItem = shown ? ItemTap.KeyOf(row, context, item.Asset) : "";
            _tap = ItemTap.Hook(Root, context, OpensItem);
        }

        public void Unbind()
        {
            ItemTap.Unhook(Root, ref _tap);
            OpensItem = "";
            _pictures.Clear();
            Frame.Clear();
            Words.Show("", "");
        }
    }
}
