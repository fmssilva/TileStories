// The Command rows: an item's two floors of commands (AT-208, MD-475/476): row 1 this item's, a rule, row 2 the ones every item has.
using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsCommandRows : VisualElement
    {
        public const string Block = "ts-commands";
        public const string Floors = "floors", Banded = "banded", One = "one";
        public static readonly string[] Forms = { Floors, Banded, One };
        private string _form = Floors;

        public TsCommandRows()
        {
            AddToClassList(Block);
            Item = Floor("item");
            Rule = new VisualElement { name = "rule", pickingMode = PickingMode.Ignore };
            Rule.AddToClassList(Block + "__rule");
            Add(Rule);
            All = Floor("all");
            Form = Floors;
        }

        public VisualElement Item { get; }
        public VisualElement Rule { get; }
        public VisualElement All { get; }
        public VisualElement ItemFloor => Item.parent;
        public VisualElement AllFloor => All.parent;

        [UxmlAttribute] public string Form { get => _form; set { _form = Array.IndexOf(Forms, value) >= 0 ? value : Floors; TsParts.Modifier(this, Block, Forms, _form); } }

        public T AddSlot<T>(T command) where T : VisualElement
        {
            command.AddToClassList(Block + "__slot");
            All.Add(command);
            return command;
        }

        public VisualElement AddGap()
        {
            var gap = new VisualElement { name = "slot-gap", pickingMode = PickingMode.Ignore };
            gap.AddToClassList(Block + "__gap");
            All.Add(gap);
            return gap;
        }

        private VisualElement Floor(string name)
        {
            var floor = new VisualElement { name = name + "-floor" };
            floor.AddToClassList(Block + "__floor");
            floor.AddToClassList(Block + "__floor--" + name);
            if (name == "item") TsSurface.Wear(floor, "well", "m", false); else TsParts.Volume(floor);
            var row = new VisualElement { name = name };
            row.AddToClassList(Block + "__" + name);
            floor.Add(row);
            Add(floor);
            return row;
        }
    }
}
