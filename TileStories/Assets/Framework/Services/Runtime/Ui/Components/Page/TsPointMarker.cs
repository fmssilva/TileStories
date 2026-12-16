using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Point marker: a numbered disc, a link badge, a ring when chosen.
    // The App tab's Point marker (1.2.4, MD-405; the hotspot block's pin promoted): the numbered disc in the section's colour with a white
    // ring, in a 44 pt target; a point that opens another place wears the link badge (the pin's arrow); the chosen point an accent ring.
    // The same on a photo, a video (at its moment), a 360, a 3D model and the wall. A 360 point to another view of its group takes the
    // path form: a glass pill with the view's name and an arrow, no disc (Path).
    [UxmlElement]
    public partial class TsPointMarker : Button
    {
        public const string Block = "ts-pointmarker";

        private readonly VisualElement _chosen = new() { name = "chosen", pickingMode = PickingMode.Ignore };
        private readonly TsText _disc = new("", "caption") { UnityBox = true, name = "disc", pickingMode = PickingMode.Ignore, Weight = "bold", Align = "center" };
        private readonly VisualElement _badge = new() { name = "badge", pickingMode = PickingMode.Ignore };
        private readonly TsHalo _blur = new() { Soft = true, name = "chosen-blur" };
        private TsButton _path;
        private int _number;

        public TsPointMarker() : this(1) { }

        public TsPointMarker(int number, bool link = false, Action clicked = null) : base(clicked)
        {
            RemoveFromClassList(ussClassName);
            AddToClassList(Block);
            text = "";
            _chosen.AddToClassList(Block + "__chosen");
            _chosen.Add(_blur);
            Add(_chosen);
            _disc.RegisterCallback<GeometryChangedEvent>(_ => _blur.SoftColour = _disc.resolvedStyle.backgroundColor);
            _disc.AddToClassList(Block + "__disc");
            Add(_disc);
            _badge.AddToClassList(Block + "__badge");
            var arrow = TsChevron.Glyph(TsChevron.Right);
            arrow.name = "arrow";
            arrow.pickingMode = PickingMode.Ignore;
            arrow.AddToClassList(Block + "__arrow");
            _badge.Add(arrow);
            _disc.Add(_badge);
            Number = number;
            Link = link;
        }

        [UxmlAttribute] public int Number { get => _number; set { _number = value; _disc.text = value > 0 ? value.ToString() : ""; } }
        [UxmlAttribute] public bool Link { get => ClassListContains(Block + "--link"); set => EnableInClassList(Block + "--link", value); }
        [UxmlAttribute] public bool Chosen { get => ClassListContains(Block + "--chosen"); set => EnableInClassList(Block + "--chosen", value); }
        public Color Colour => _disc.resolvedStyle.backgroundColor;

        // The path form's words (the view it goes to; "" = the numbered disc)
        [UxmlAttribute]
        public string Path
        {
            get => _path?.Words ?? "";
            set
            {
                bool on = !string.IsNullOrEmpty(value);
                EnableInClassList(Block + "--path", on);
                if (!on) { _path?.RemoveFromHierarchy(); _path = null; return; }
                if (_path == null)
                {
                    _path = new TsButton("", "glass", "s") { name = "path", Icon = "chev", pickingMode = PickingMode.Ignore };
                    _path.AddToClassList(Block + "__path");
                    _path.Query<VisualElement>().ForEach(e => e.pickingMode = PickingMode.Ignore);
                    Add(_path);
                }
                _path.Words = value;
            }
        }
    }
}
