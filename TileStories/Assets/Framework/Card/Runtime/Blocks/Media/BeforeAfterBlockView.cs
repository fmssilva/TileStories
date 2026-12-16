using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.Card
{
    // The before_after block (_3.1 Tier 2), slider: the kit's compare frame (TsCompare, AT-171; Framed: the medium radius on the
    // picture ground) -- the After picture fills it, the Before picture lies over it cut off at the handle (Before left of the handle,
    // After right of it); a press anywhere moves the handle there and a drag follows the finger. Each picture is a CardImage inside the
    // frame's holders (its "unavailable" words when it cannot be shown). The tags are the block's own words, else CardStrings' Before /
    // After (md-07's glass tags, D1). Position (0..1) is view state, reset on every bind; ThenNowRule places it (MD-581).
    public sealed class BeforeAfterBlockView : IBlockView
    {
        public VisualElement Root { get; }
        public TsCompare Frame { get; }
        public CardImage After { get; }
        // The Before picture's clip: its width is the handle's position
        public VisualElement BeforeClip => Frame.ThenClip;
        public CardImage Before { get; }
        public VisualElement Handle => Frame.Handle;
        public TsIconButton Knob => Frame.Knob;
        public TsBadge BeforeLabel => Frame.ThenTag;
        public TsBadge AfterLabel => Frame.NowTag;

        // 0 = all After, 1 = all Before
        public float Position => Frame.Position;
        public bool IsDragging => Frame.Dragging;

        public BeforeAfterBlockView()
        {
            Root = new VisualElement();
            Root.AddToClassList("card-block");
            Root.AddToClassList("card-before-after");
            Frame = new TsCompare { name = "card-before-after-frame", Framed = true };
            BlockFrame.BleedOnColumn(Frame);
            After = new CardImage("card-before-after__after");
            Before = new CardImage("card-before-after__before");
            Before.Root.pickingMode = PickingMode.Ignore;
            After.Root.pickingMode = PickingMode.Ignore;
            Frame.Now.Add(After.Root);
            Frame.Then.Add(Before.Root);
            Root.Add(Frame);
        }

        public void Bind(BlockInstanceData instance, BlockBindContext context)
        {
            var read = new BlockFieldReader(instance, context.At);
            Before.Show(context.Media, read.ValidAsset(BuiltInBlocks.BeforeAfterBeforeField, MediaKind.Image), context.Strings);
            After.Show(context.Media, read.ValidAsset(BuiltInBlocks.BeforeAfterAfterField, MediaKind.Image), context.Strings);
            Frame.SetTags(LabelOr(read.Text(BuiltInBlocks.BeforeAfterBeforeLabelField), context.Strings, CardStrings.Keys.BeforeLabel),
                LabelOr(read.Text(BuiltInBlocks.BeforeAfterAfterLabelField), context.Strings, CardStrings.Keys.AfterLabel));
            SetPosition(read.Number(BuiltInBlocks.BeforeAfter.Field(BuiltInBlocks.BeforeAfterStartField)));
        }

        public void Unbind()
        {
            Before.Clear(null);
            After.Clear(null);
        }

        // Put the handle at `position` (clamped to 0..1)
        public void SetPosition(float position) => Frame.Use(ThenNowRule.Slide, position);

        private static string LabelOr(string own, CardStrings strings, string key) => own.Length > 0 ? own : strings?.Get(key) ?? "";
    }
}
