using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Point marker: a numbered disc, a link badge, a ring when chosen.
    // The App tab's Point marker (1.2.4, MD-405; the hotspot block's pin promoted): the numbered disc in the section's colour with a white
    // ring, in a 44 pt target; a point that opens another place wears the link badge (the pin's arrow); the chosen point an accent ring.
    // The same on a photo, a video (at its moment), a 360, a 3D model and the wall.
    [UxmlElement]
    public partial class TsPointMarker : Button
    {
        public const string Block = "ts-pointmarker";

        private readonly VisualElement _chosen = new() { name = "chosen", pickingMode = PickingMode.Ignore };
        private readonly Label _disc = new() { name = "disc", pickingMode = PickingMode.Ignore };
        private readonly VisualElement _badge = new() { name = "badge", pickingMode = PickingMode.Ignore };
        private int _number;

        public TsPointMarker() : this(1) { }

        public TsPointMarker(int number, bool link = false, Action clicked = null) : base(clicked)
        {
            RemoveFromClassList(ussClassName);
            AddToClassList(Block);
            text = "";
            _chosen.AddToClassList(Block + "__chosen");
            Add(_chosen);
            _disc.AddToClassList(Block + "__disc");
            Add(_disc);
            _badge.AddToClassList(Block + "__badge");
            var arrow = new TsIcon("chev") { name = "arrow", pickingMode = PickingMode.Ignore };
            arrow.AddToClassList(Block + "__arrow");
            _badge.Add(arrow);
            _disc.Add(_badge);
            Number = number;
            Link = link;
        }

        [UxmlAttribute] public int Number { get => _number; set { _number = value; _disc.text = value > 0 ? value.ToString() : ""; } }
        [UxmlAttribute] public bool Link { get => ClassListContains(Block + "--link"); set => EnableInClassList(Block + "--link", value); }
        [UxmlAttribute] public bool Chosen { get => ClassListContains(Block + "--chosen"); set => EnableInClassList(Block + "--chosen", value); }
    }
}
