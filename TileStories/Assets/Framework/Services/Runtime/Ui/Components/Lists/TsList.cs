// A list: rows with dividers between them, on the card's frame in Playful.
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsList : VisualElement
    {
        public const string Block = "ts-list";

        public TsList()
        {
            AddToClassList(Block);
            Insert(0, TsParts.Frame());
            RegisterCallback<GeometryChangedEvent>(_ => MarkLast());
        }

        private void MarkLast()
        {
            var last = childCount > 0 ? this[childCount - 1] : null;
            foreach (var c in Children()) c.EnableInClassList(TsListRow.Block + "--last", c == last);
        }
    }
}
