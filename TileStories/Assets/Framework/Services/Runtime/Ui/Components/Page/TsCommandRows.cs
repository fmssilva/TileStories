using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Command rows: an item's two floors of commands (AT-208, MD-475/476): row 1 this item's, a rule, row 2 the ones every item has.
    // Forms: floors (under the piece, on its plate's glass), banded (the floors on the narrow glass of a stage plate, MD-252, AT-123/207),
    // one (Full, MD-286: row 1 | row 2 in one narrow glass row). Each floor's face, inset, radius and relief, and the rule's inks, the theme's.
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
            TsParts.Volume(floor);
            var row = new VisualElement { name = name };
            row.AddToClassList(Block + "__" + name);
            floor.Add(row);
            Add(floor);
            return row;
        }
    }
}
