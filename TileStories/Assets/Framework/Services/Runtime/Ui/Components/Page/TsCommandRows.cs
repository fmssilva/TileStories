// The Command rows: an item's two floors of commands (AT-208, MD-475/476): row 1 this item's (a sunk tier, also for one control: sized to it, or the full width with Fill), row 2 the ones every item has.
// KIT-U4A (AT-276/226): no divider, 132 high from --ts-commands-* sizes; U-MD-B1 a1: the body paints nothing (it sits on its panel's glass),
// the item tier wears its level-4 pick (sunk), the base slots stand on the glass.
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
            All = Floor("all");
            Form = Floors;
        }

        public VisualElement Item { get; }
        public VisualElement All { get; }
        public VisualElement ItemFloor => Item.parent;
        public VisualElement AllFloor => All.parent;

        [UxmlAttribute] public string Form { get => _form; set { _form = value == One ? One : Floors;
 TsParts.Modifier(this, Block, Forms, _form); } }

        public const string FillClass = Block + "--fill";
        [UxmlAttribute] public bool Fill { get => ClassListContains(FillClass); set => EnableInClassList(FillClass, value); }

        public TsProgress Progress { get; private set; }

        public TsProgress ShowProgress(float value)
        {
            if (Progress == null)
            {
                Progress = new TsProgress("bar", value) { name = "progress" };
                Progress.AddToClassList(Block + "__progress");
                Insert(0, Progress);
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
                    if (shown > 0) TsSurface.Wear(floor, ComponentPicks.Of(floor, ComponentPicks.CommandsItem), "m"); else TsSurface.Bare(floor);
                }
                ButtonStates.Hook(floor, Well);
                row.RegisterCallback<GeometryChangedEvent>(_ => Well());
            }
            Add(floor);
            return row;
        }
    }
}
