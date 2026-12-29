// The card's floating Guide button: the kit's Avatar button, bottom left.
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class CardGuideButton
    {
        public const string LayerClass = "poi-card-guide";
        public const string ButtonName = "poi-card-guide-button";

        public const string GapToken = "--ts-cmp-card-fab-gap", InsetToken = "--ts-navbar-inset";

        private string _place;

        public VisualElement Layer { get; }
        public TsAvatarButton Button { get; }
        public bool IsShown => Button.style.display == DisplayStyle.Flex;

        public CardGuideButton()
        {
            Layer = new VisualElement { name = LayerClass, pickingMode = PickingMode.Ignore };
            Layer.AddToClassList("ts-card");
            Layer.AddToClassList("ts-theme-default");
            Layer.AddToClassList(LayerClass);
            Button = new TsAvatarButton(AvatarBadgeRule.M, () => PoiCardHost.RunAction(CardNavBarSettings.GuideAction, _place, "the card's Guide button"))
            {
                name = ButtonName,
            };
            Button.AddToClassList(LayerClass + "__button");
            Button.tooltip = AppWords.Get("main_bar_guide");
            Layer.Add(Button);
            Apply(false, 0f);
        }

        public void Bind(string place)
        {
            _place = place;
            PoiCardHost.DressGuideFace?.Invoke(Button.Face);
        }

        public void Apply(bool shown, float bottom)
        {
            Button.style.display = shown ? DisplayStyle.Flex : DisplayStyle.None;
            if (!shown) return;
            float inset = CardTokenColours.Number(Layer, InsetToken), gap = CardTokenColours.Number(Layer, GapToken);
            Button.style.left = inset;
            Button.style.bottom = Mathf.Max(0f, bottom) + gap;
        }
    }
}
