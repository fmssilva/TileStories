using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Tile: a compact card (thumb, name, line), tapped as one.
    // The Tile (the Lab's components/lists.js "tile", the Card's tile layout): a thumb, a name and a small line on the surface, the
    // whole tile one button (nearby places, a card's related cards). Its face is the card surface (TsSurface, size m), the glass one
    // over the camera; Playful sinks onto the flat frame when pressed. Lists.uss lays it out.
    [UxmlElement]
    public partial class TsTile : Button
    {
        public const string Block = "ts-tile";

        private readonly VisualElement _pic = new() { name = "pic", pickingMode = PickingMode.Ignore };
        private readonly TsText _name = new("", "label") { UnityBox = true, name = "name", pickingMode = PickingMode.Ignore };
        private readonly TsText _line = new("", "caption") { UnityBox = true, name = "line", pickingMode = PickingMode.Ignore };

        public TsTile() : this("", "") { }

        public TsTile(string name, string line, Texture2D picture = null, Action clicked = null) : base(clicked)
        {
            RemoveFromClassList(ussClassName);
            AddToClassList(Block);
            TsParts.AddFrameAndRing(this);
            TsSurface.Wear(this, "card");
            _pic.AddToClassList(Block + "__pic");
            TsMediaFrame.Thumb(_pic);
            Add(_pic);
            var text = new VisualElement { name = "text", pickingMode = PickingMode.Ignore };
            text.AddToClassList(Block + "__text");
            _name.AddToClassList(Block + "__name");
            _line.AddToClassList(Block + "__line");
            text.Add(_name);
            text.Add(_line);
            Add(text);
            Name = name;
            Line = line;
            Picture = picture;
        }

        [UxmlAttribute] public string Name { get => _name.text; set => _name.text = value ?? ""; }
        [UxmlAttribute] public string Line { get => _line.text; set { _line.text = value ?? ""; _line.EnableInClassList(Block + "__line--none", string.IsNullOrEmpty(value)); } }
        [UxmlAttribute] public Texture2D Picture { get => _pic.resolvedStyle.backgroundImage.texture; set => _pic.style.backgroundImage = value; }

        // Over the camera: the app glass
        [UxmlAttribute] public bool Glass { get => TsSurface.KindOf(this) == "glass"; set => TsSurface.Wear(this, value ? "glass" : "card"); }

        // Show the pressed state (a print)
        public bool ShowPressed { get => ClassListContains(TsParts.PressedClass); set => EnableInClassList(TsParts.PressedClass, value); }
    }
}
