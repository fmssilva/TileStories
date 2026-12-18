// A button pair or stack: equal widths side by side, stacked when words overflow.
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsButtonStack : VisualElement
    {
        public const string Block = "ts-button-stack";
        public const string StackedClass = Block + "--stacked", FirstClass = Block + "__first";

        public TsButtonStack()
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            RegisterCallback<GeometryChangedEvent>(_ => Fit());
        }

        public bool Stacked => ClassListContains(StackedClass);

        public void Fit()
        {
            for (int i = 0; i < childCount; i++) this[i].EnableInClassList(FirstClass, i == 0);
            float room = contentRect.width;
            if (float.IsNaN(room) || room <= 0f || childCount == 0) return;
            float share = room / childCount;
            bool stack = false;
            foreach (var child in Children())
                if (child is TsButton b && Wider(b, share)) stack = true;
            if (stack != Stacked) EnableInClassList(StackedClass, stack);
        }

        private static bool Wider(TsButton b, float room)
        {
            var words = b.Q<Label>();
            if (words == null) return false;
            float text = words.MeasureTextSize(b.Words ?? "", 0f, MeasureMode.Undefined, 0f, MeasureMode.Undefined).x;
            float pad = b.resolvedStyle.paddingLeft + b.resolvedStyle.paddingRight + b.resolvedStyle.borderLeftWidth + b.resolvedStyle.borderRightWidth;
            return text + pad > room;
        }
    }
}
