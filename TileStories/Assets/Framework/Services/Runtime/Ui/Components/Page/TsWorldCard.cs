// The world card: a card page laid on the wall (the world container's card), its frame material and its design size.
// The kit owns the frame (TsMaterial «frame»), the page's size and the hero's height; the client puts its page in Page and sizes nothing.
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public sealed class TsWorldCard
    {
        public const string Block = "ts-world-card";

        // The card's design size on the wall and its hero's height (the phone card's width; one place for these numbers).
        public const string WidthToken = "--ts-cmp-world-card-width", HeightToken = "--ts-cmp-world-card-height", HeroToken = "--ts-cmp-world-card-hero";
        public static Vector2 DesignSize => new(KitTheme.Number(WidthToken), KitTheme.Number(HeightToken));
        public static float HeroPx => KitTheme.Number(HeroToken);

        public VisualElement Root { get; }
        public VisualElement Page { get; }

        public TsWorldCard(string name)
        {
            Root = new VisualElement { name = name };
            Root.AddToClassList(Block);
            Root.style.width = DesignSize.x;
            Root.style.height = DesignSize.y;
            TsMaterial.Wear(Root, "frame");
            Page = new VisualElement { name = name + "-page" };
            Page.AddToClassList(Block + "__page");
            Root.Add(Page);
        }
    }
}
