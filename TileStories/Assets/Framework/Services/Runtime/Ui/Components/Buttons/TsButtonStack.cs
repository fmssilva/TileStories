using UnityEngine.UIElements;

namespace TileStories.Services
{
    // A button pair or stack: equal widths side by side, stacked when words overflow.
    // The App tab's button stack (U-CL K4, was the consent's Yes and No): its buttons share the row in equal widths, in the order they
    // were added, --ts-space-2 apart; when any button's words and padding are wider than its share they stand one above the other (the
    // Lab's flex-wrap), full width, the same gap between. It fits itself at each layout; a client calls Fit after changing the words.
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

        // One above the other now
        public bool Stacked => ClassListContains(StackedClass);

        // Side by side while every button's words fit its share of the row; else stacked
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

        // The button's words plus its side padding and border are wider than `room`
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
