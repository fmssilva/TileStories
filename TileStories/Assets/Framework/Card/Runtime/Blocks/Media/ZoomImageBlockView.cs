// The zoom_image block (_3.1 Tier 2): one picture in a ZoomPanSurface.
// Two fingers or Ctrl + wheel zoom 1x..4x about the point; at 1x a one-finger drag scrolls the stack.
// This view adds the caption and the hint (TsText).
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class ZoomImageBlockView : IBlockView
    {
        public VisualElement Root { get; }
        public VisualElement Frame => _surface.Frame;
        public CardImage Image => _surface.Image;
        public TsText Caption { get; }
        public TsText Hint { get; }

        public ZoomPan State => _surface.State;
        public float Scale => _surface.Scale;

        private readonly ZoomPanSurface _surface = new("card-zoom__frame", "card-zoom__image");

        public ZoomImageBlockView()
        {
            Root = new VisualElement();
            Root.AddToClassList("card-block");
            Root.AddToClassList("card-zoom");
            Frame.name = "card-zoom-frame";
            BlockFrame.BleedOnColumn(Frame);
            Caption = new TsText("", "caption") { Quiet = true, Below = true };
            Hint = new TsText("", "caption") { Quiet = true, Below = true };
            Root.Add(Frame);
            Root.Add(Caption);
            Root.Add(Hint);
        }

        public void Bind(BlockInstanceData instance, BlockBindContext context)
        {
            var read = new BlockFieldReader(instance, context.At);
            _surface.Show(context.Media, read.ValidAsset(BuiltInBlocks.ZoomImageImageField, MediaKind.Image), context.Strings);
            Caption.text = read.Text(BuiltInBlocks.ZoomImageCaptionField);
            Caption.style.display = Caption.text.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            Hint.text = context.Strings?.Get(CardStrings.Keys.ZoomHint) ?? "";
        }

        public void Unbind() => _surface.Clear();

        public void ZoomAbout(float factor, Vector2 point) => _surface.ZoomAbout(factor, point);
    }
}
