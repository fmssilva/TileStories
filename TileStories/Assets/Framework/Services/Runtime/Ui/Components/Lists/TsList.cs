// A list: rows with dividers between them, framed in Playful.
// Marker bullet / number: a reading list instead, TsListPoints with no dividers and no frame.
using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsList : VisualElement
    {
        public const string Block = "ts-list";
        public static readonly string[] Markers = { "", "bullet", "number" };
        public const string PointsClass = Block + "--points";

        private string _marker = "";

        [UxmlAttribute]
        public string Marker
        {
            get => _marker;
            set { _marker = Array.IndexOf(Markers, value) >= 0 ? value : ""; TsParts.Option(this, Block, "marker", Markers, _marker); EnableInClassList(PointsClass, _marker != ""); }
        }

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
