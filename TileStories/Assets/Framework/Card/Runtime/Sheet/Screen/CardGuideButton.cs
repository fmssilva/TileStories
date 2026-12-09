using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    // The card's floating Guide button (DC-20, DC-44, DC-79): the App tab's Avatar button (M) at the sheet's bottom left, where the card shows
    // no bar -- at Half always, at Full on a card too poor for a bar (DC-13) -- so the guide is one tap away in every state of the card's flow
    // (CardFlowRule.GuideFloats). A tap runs the bar's Guide action (CardNavBarSettings.GuideAction) for the place. It FLOATS in its own layer
    // right after the sheet, as the Locate Button does: drawn over the sheet, never clipped by it, taking none of its room. The sheet owns one.
    public sealed class CardGuideButton
    {
        public const string LayerClass = "poi-card-guide";
        public const string ButtonName = "poi-card-guide-button";

        private static readonly CustomStyleProperty<float> GapToken = new("--ts-fab-gap");
        private static readonly CustomStyleProperty<float> InsetToken = new("--ts-navbar-inset");

        private string _place;

        // Its layer over the sheet (no finger of its own: a tap beside the button reaches the card under it)
        public VisualElement Layer { get; }
        public TsAvatarButton Button { get; }
        public bool IsShown => Button.style.display == DisplayStyle.Flex;

        public CardGuideButton()
        {
            // - the card's tokens live on these classes (CardTokens.uss), the theme's arrive from the app root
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

        // The place a tap asks the guide about, and Reduce motion (the button's ring and voice still)
        public void Bind(string place, bool reduceMotion)
        {
            _place = place;
            Button.ReduceMotion = reduceMotion;
            PoiCardHost.DressGuideFace?.Invoke(Button.Face);
        }

        // Shown or not, `bottom` above the sheet's foot (its gap over what lies under it), at the bar's side inset from the left edge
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
