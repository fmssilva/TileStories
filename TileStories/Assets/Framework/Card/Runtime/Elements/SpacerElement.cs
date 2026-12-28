// The spacer element: extra room between two rows.
// Small / medium / large on the spacing scale (--ts-el-space-*); nothing to read, nothing to tap.
using UnityEngine.UIElements;

namespace TileStories.Card
{
    public sealed class SpacerElement : IElementComponent
    {
        public VisualElement Root { get; } = new();

        public SpacerElement()
        {
            ElementStyle.Init(Root, BuiltInElements.Spacer);
            Root.pickingMode = PickingMode.Ignore;
        }

        public void Bind(ElementRow row, ElementBindContext context) => ElementStyle.Apply(Root, row, context);

        public void Unbind() { }
    }
}
