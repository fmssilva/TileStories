// The Page link: a neighbour page's card, label over name.
// End: the next page's card (words at the right, chevron after). Show with a null name hides it but keeps its place;
// its tooltip (the accessible name) reads label and name together.
using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsPageLink : TsPressable
    {
        public const string Block = "ts-page-link";

        public TsText Label { get; }
        public TsText Name { get; }
        public TsChevron Chevron { get; }

        public TsPageLink() : this(false) { }

        public TsPageLink(bool end, Action clicked = null) : base(Block, clicked)
        {
            text = "";
            TsSurface.Wear(this);
            Chevron = new TsChevron(TsChevron.Left, TsChevron.Secondary) { Passive = true, pickingMode = PickingMode.Ignore };
            Chevron.AddToClassList(Block + "__chevron");
            var column = new VisualElement { name = "column", pickingMode = PickingMode.Ignore };
            column.AddToClassList(Block + "__column");
            Label = new TsText("", "caption") { Quiet = true, name = "label", pickingMode = PickingMode.Ignore };
            Label.AddToClassList(Block + "__label");
            Name = new TsText("", "label") { name = "name", pickingMode = PickingMode.Ignore };
            Name.AddToClassList(Block + "__name");
            column.Add(Label);
            column.Add(Name);
            Add(Chevron);
            Add(column);
            End = end;
            Presses(this);
        }

        [UxmlAttribute]
        public bool End
        {
            get => ClassListContains(Block + "--end");
            set { EnableInClassList(Block + "--end", value); Chevron.Direction = value ? TsChevron.Right : TsChevron.Left; }
        }

        public void Show(string label, string name)
        {
            bool there = name != null;
            visible = there;
            pickingMode = there ? PickingMode.Position : PickingMode.Ignore;
            Label.Words = label ?? "";
            Name.Words = name ?? "";
            tooltip = there ? (string.IsNullOrEmpty(label) ? name : label + ": " + name) : "";
        }
    }
}
