// The picture element: one picture in the kit's frame.
// Its own proportion, rectangle or arch, inset or full bleed; on the page a tap opens the shared viewer when the row's Tap says so.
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
        public bool OpensViewer { get; private set; }

        private readonly List<VisualElement> _pictures = new();
        private TsTap _tap;
        private ElementBindContext _context;
        private PictureViewer.Picture _shown;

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
            _context = context;
            ElementStyle.Apply(Root, row, context);
            var media = row.Media;
            var item = media.Count > 0 ? media[0] : default;
            var (caption, credit) = media.Count > 0 ? MediaFrame.WordsOf(item, context) : ("", "");
            bool shown = Frame.Show(context.Block?.Media, item.Asset, context.Block?.Strings, ElementStyle.IsArch(row, context));
            Words.Show(context.Compact ? "" : caption, context.Compact ? "" : credit);
            _shown = new PictureViewer.Picture(Frame.Image.Path, caption, credit);
            _pictures.Clear();
            if (shown) _pictures.Add(Frame.Picture);
            OpensViewer = shown && context.Surface == ElementSurface.Page
                && ElementRules.TapOf(row, context.Element) == ElementOptions.TapOpenViewer && context.Block?.Host != null;
            Untap();
            if (OpensViewer) _tap = TsTap.Hook(Root, OpenViewer, look: TsTap.Looks.None);
            Root.EnableInClassList("card-tap", OpensViewer);
        }

        private void Untap()
        {
            _tap?.Unhook();
            _tap = null;
        }

        public void Unbind()
        {
            Untap();
            OpensViewer = false;
            _pictures.Clear();
            Frame.Clear();
            Words.Show("", "");
            _context = null;
        }

        private void OpenViewer()
        {
            if (!OpensViewer || _context?.Block == null) return;
            PictureViewer.Open(_context.Block.Host, _context.Block.Strings?.Get(CardStrings.Keys.GalleryName) ?? "", new[] { _shown }, 0, _context.Block.Strings);
        }
    }
}
