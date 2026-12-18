// Two hand-drawn hills (accent behind, ground in front), shown where --ts-hills is above 0.
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public sealed class TsHills : VisualElement
    {
        public const string Block = "ts-hills", HillClass = "ts-hill";
        public const string HillsToken = "--ts-hills";

        public VisualElement Back { get; } = Hill("back");
        public VisualElement Front { get; } = Hill("front");

        public TsHills()
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            style.display = DisplayStyle.None;
            Add(Back);
            Add(Front);
            RegisterCallback<CustomStyleResolvedEvent>(_ => Show());
            RegisterCallback<AttachToPanelEvent>(_ => Show());
        }

        private void Show() =>
            style.display = ThemeController.TryResolverFor(this, out var theme) && theme.TryNumber(HillsToken, out float on) && on > 0f ? DisplayStyle.Flex : DisplayStyle.None;

        private static VisualElement Hill(string which)
        {
            var hill = new VisualElement { pickingMode = PickingMode.Ignore };
            hill.AddToClassList(HillClass);
            hill.AddToClassList(HillClass + "--" + which);
            hill.Add(TsParts.Frame());
            return hill;
        }
    }
}
