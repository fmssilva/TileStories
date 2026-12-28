// The Axis: a line with marks placed along it by share.
// Each mark keeps its own look (a TsStatusDot, a ring); the axis only lines it up, centred on its place.
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsAxis : VisualElement
    {
        public const string Block = "ts-axis";
        public const string LineClass = Block + "__line", MarkClass = Block + "__mark";

        public TsAxis()
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            Line = new TsDivider(TsDivider.Track) { name = "line", pickingMode = PickingMode.Ignore };
            Line.AddToClassList(LineClass);
            Add(Line);
        }

        public TsDivider Line { get; }

        public T Place<T>(T mark, float share) where T : VisualElement
        {
            mark.AddToClassList(MarkClass);
            mark.pickingMode = PickingMode.Ignore;
            mark.style.left = Length.Percent(Mathf.Clamp01(share) * 100f);
            if (mark.parent != this) Add(mark);
            return mark;
        }
    }
}
