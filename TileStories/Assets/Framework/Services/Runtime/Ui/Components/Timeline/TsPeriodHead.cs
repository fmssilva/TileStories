// The period section header: date key, name, count, line to the end.
// The period section header (AT-209, M19, U-CL C7): a period's date key, its name and count over its tiles, then the kit's line to the
// row's end (AT-226 option B, M2: TsDivider); a tap picks it.
using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsPeriodHead : TsPressable
    {
        public const string Block = "ts-period";

        public TsPeriodHead() : this("", "", "") { }

        public TsPeriodHead(string date, string name, string count, Action clicked = null) : base(Block, clicked)
        {
            Key = TsPeriodKey.Wear(Part(new VisualElement(), "key"));
            Date = Part(new TsText(date, "heading") { Weight = "bold" }, "date");
            Key.Add(Date);
            Add(Key);
            Name = Part(new TsText(name, "label") { Ellipsis = true }, "name");
            Add(Name);
            Count = Part(new TsText(count, "caption"), "count");
            Add(Count);
            Rule = new TsDivider { name = "rule" };
            Rule.AddToClassList(Block + "__rule");
            Add(Rule);
            Presses(Key);
            HookState();
        }

        public VisualElement Key { get; }
        public TsText Date { get; }
        public TsText Name { get; }
        public TsText Count { get; }
        public TsDivider Rule { get; }

        [UxmlAttribute] public string Words { get => Date.Words; set => Date.Words = value ?? ""; }

        protected override void ShowState() => ButtonStates.Show(this, Block, Key, Shown, "", TsHalo.Pill, Date);

        private static T Part<T>(T part, string name) where T : VisualElement
        {
            part.name = name;
            part.pickingMode = PickingMode.Ignore;
            part.AddToClassList(Block + "__" + name);
            return part;
        }
    }
}
