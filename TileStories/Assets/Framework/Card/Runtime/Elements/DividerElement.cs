// The Divider element: the kit's TsDivider between two parts of a page.
// Its Separator choice names the form (old Line / Tile Ornament rows read as track / symbol); the block family's colour inks it.
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class DividerElement : IElementComponent
    {
        public TsDivider Line { get; } = new() { name = "ts-el-divider-line" };
        public VisualElement Root => Line;
        public string Form => Line.Form;

        public DividerElement() => ElementStyle.Init(Line, BuiltInElements.Divider);

        public void Bind(ElementRow row, ElementBindContext context)
        {
            ElementStyle.Apply(Line, row, context);
            Line.Form = DividerNameRule.Element(context.StyleOf(BuiltInElements.SeparatorStyle, row));
            Line.Colour = context.FamilyToken;
        }

        public void Unbind() => Line.Colour = null;
    }
}
