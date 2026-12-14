// The animate block's view: nothing drawn until AnimatePage (ShowsFor keeps it off every card).
using UnityEngine.UIElements;
using TileStories.Data;

namespace TileStories.Card
{
    public sealed class AnimateBlockView : IBlockView
    {
        public VisualElement Root { get; } = new VisualElement { name = "card-animate" };

        public AnimateBlockView() => Root.AddToClassList("card-block");

        public void Bind(BlockInstanceData instance, BlockBindContext context) { }

        public void Unbind() { }
    }
}
