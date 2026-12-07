using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // A list: rows with dividers between them (full or none), on the card's frame in Playful.
    // A list (the Lab's components/lists.js .ts-list): the container of TsListRow, its dividers full width or none; Playful draws it as
    // one stitched hand card and the rows sit inside it (Lists.uss).
    [UxmlElement]
    public partial class TsList : VisualElement
    {
        public const string Block = "ts-list";
        public static readonly string[] Dividers = { "full", "none" };
        private string _dividers = "full";

        public TsList()
        {
            AddToClassList(Block);
            Insert(0, TsParts.Frame());
            DividerStyle = "full";
            RegisterCallback<GeometryChangedEvent>(_ => MarkLast());
        }

        // The last row has no divider under it (USS has no :last-child here)
        private void MarkLast()
        {
            var last = childCount > 0 ? this[childCount - 1] : null;
            foreach (var c in Children()) c.EnableInClassList(TsListRow.Block + "--last", c == last);
        }

        [UxmlAttribute] public string DividerStyle { get => _dividers; set { _dividers = Array.IndexOf(Dividers, value) >= 0 ? value : "full"; TsParts.Option(this, Block, "dividers", Dividers, _dividers); } }
    }
}
