// The Command rows: an item's two floors of commands (AT-208, MD-475/476).
// Row 1 this item's (a sunk tier, also for one control: sized to it, or the full width with Fill), row 2 the ones every item has. KIT-U4A: no divider, --ts-commands-* sizes;
// U-MD-B1 a1: the body paints nothing, the item tier its level-4 pick (sunk); One (Full, md-23) is one glass capsule; World (U-WC2-4): row 1 only, under a piece in the world.
using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsCommandRows : VisualElement
    {
        public const string Block = "ts-commands";
        public const string Floors = "floors", Banded = "banded", One = "one", World = "world";
        public static readonly string[] Forms = { Floors, Banded, One, World };
        private string _form = Floors;

        public TsCommandRows()
        {
            AddToClassList(Block);
            Item = Floor("item");
            All = Floor("all");
            ButtonStates.Hook(this, Capsule);
            Form = Floors;
        }

        public VisualElement Item { get; }
        public VisualElement All { get; }
        public VisualElement ItemFloor => Item.parent;
        public VisualElement AllFloor => All.parent;

        [UxmlAttribute] public string Form { get => _form; set { _form = value == One || value == World ? value : Floors;
 TsParts.Modifier(this, Block, Forms, _form); Capsule(); _well?.Invoke(); } }

        private Action _well;

        private void Capsule()
        {
            if (_form == One) TsSurface.Wear(this, ComponentPicks.Of(this, ComponentPicks.PagePanel), "l"); else TsSurface.Bare(this);
        }

        public const string FillClass = Block + "--fill";
        [UxmlAttribute] public bool Fill { get => ClassListContains(FillClass); set => EnableInClassList(FillClass, value); }

        public TsProgress Progress { get; private set; }

        public TsProgress ShowProgress(float value)
        {
            if (Progress == null)
            {
                Progress = new TsProgress("bar", value) { name = "progress" };
                Progress.AddToClassList(Block + "__progress");
                Insert(IndexOf(ItemFloor), Progress);
            }
            Progress.Value = value;
            return Progress;
        }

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

        private static int Shown(VisualElement row)
        {
            int shown = 0;
            foreach (var child in row.Children())
                if (child.resolvedStyle.display == DisplayStyle.Flex) shown++;
            return shown;
        }

        private VisualElement Floor(string name)
        {
            var floor = new VisualElement { name = name + "-floor" };
            floor.AddToClassList(Block + "__floor");
            floor.AddToClassList(Block + "__floor--" + name);
            var row = new VisualElement { name = name };
            row.AddToClassList(Block + "__" + name);
            floor.Add(row);
            if (name == "item")
            {
                void Well()
                {
                    int shown = Shown(row);
                    floor.EnableInClassList(Block + "__floor--lone", shown == 1);
                    if (shown > 0 && _form != One) TsSurface.Wear(floor, ComponentPicks.Of(floor, ComponentPicks.CommandsItem), "m"); else TsSurface.Bare(floor);
                }
                _well = Well;
                ButtonStates.Hook(floor, Well);
                row.RegisterCallback<GeometryChangedEvent>(_ => Well());
            }
            Add(floor);
            return row;
        }
    }
}
