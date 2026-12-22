using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    // The card's floating Guide button: the kit's Avatar button, bottom left.
    public sealed class CardGuideButton
    {
        public const string LayerClass = "poi-card-guide";
        public const string ButtonName = "poi-card-guide-button";

        private static readonly CustomStyleProperty<float> GapToken = new("--ts-fab-gap");
        private static readonly CustomStyleProperty<float> InsetToken = new("--ts-navbar-inset");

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
            float inset = Token(InsetToken), gap = Token(GapToken);
            Button.style.left = inset;
            Button.style.bottom = Mathf.Max(0f, bottom) + gap;
        }

        private float Token(CustomStyleProperty<float> token)
        {
            for (var e = Layer; e != null; e = e.parent)
                if (e.customStyle.TryGetValue(token, out float value)) return value;
            return 0f;
        }
    }
}
