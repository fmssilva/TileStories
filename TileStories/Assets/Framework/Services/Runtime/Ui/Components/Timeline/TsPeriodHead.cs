// The period section header (AT-209, M19, U-CL C7): a period's date key, its name and count over its tiles, a tap picks it.
// The chosen period is lit as the CTA (AT-217: the gold light round its date key, ButtonStates + TsHalo); the row's plate, its rule and
// the key's rest face are the theme's (--ts-period-*). TsTimeline's periods look owns one per section.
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
            Key = Part(new VisualElement(), "key");
            Date = Part(new TsText(date, "heading") { Weight = "bold" }, "date");
            Key.Add(Date);
            Add(Key);
            Name = Part(new TsText(name, "label") { Ellipsis = true }, "name");
            Add(Name);
            Count = Part(new TsText(count, "caption"), "count");
            Add(Count);
            Rule = Part(new VisualElement(), "rule");
            Add(Rule);
            Presses(Key);
            HookState();
        }

        public VisualElement Key { get; }
        public TsText Date { get; }
        public TsText Name { get; }
        public TsText Count { get; }
        public VisualElement Rule { get; }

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
