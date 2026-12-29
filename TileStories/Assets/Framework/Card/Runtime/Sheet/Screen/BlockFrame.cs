using System;
using UnityEngine.UIElements;
using TileStories.Data;

namespace TileStories.Card
{
    // The universal block frame (_3.3 R13.1, R12.5, P4.4b, S4a): every block of the scroll sits in an opaque surface inside a metal rim. The
    // SLOT itself carries the surface and the rim's outer line -- the dark hairline that is the block's measured edge --, so a block's words
    // read on an ancestor's background (what the contrast checks walk); three parts at the slot's back draw the rest -- the shadow, an
    public static class BlockFrame
    {
        public const string FramedClass = "card-block-slot--framed";
        public const string ShadowClass = "card-block-frame__shadow";
        public const string RimClass = "card-block-frame__rim";
        public const string GrooveClass = "card-block-frame__groove";
        public const int PartCount = 3;
        public const string BleedClass = "card-block-bleed";
        public const string ColumnClass = "card-block-bleed--column";
        private const string EmphasisClassPrefix = "card-block-slot--";

        public static void Bleed(VisualElement region) => region.AddToClassList(BleedClass);

        public static void BleedOnColumn(VisualElement region) => SetBleedOnColumn(region, true);

        public static void SetBleedOnColumn(VisualElement region, bool on)
        {
            region.EnableInClassList(BleedClass, on);
            region.EnableInClassList(ColumnClass, on);
        }

        public static void Build(VisualElement slot)
        {
            var shadow = new VisualElement { name = "card-block-shadow", pickingMode = PickingMode.Ignore };
            shadow.AddToClassList(ShadowClass);
            var rim = new VisualElement { name = "card-block-rim", pickingMode = PickingMode.Ignore };
            rim.AddToClassList(RimClass);
            var groove = new VisualElement { name = "card-block-groove", pickingMode = PickingMode.Ignore };
            groove.AddToClassList(GrooveClass);
            slot.Insert(0, shadow);
            slot.Insert(1, rim);
            slot.Insert(2, groove);
        }

        public static void Apply(VisualElement slot, bool framed, string emphasis)
        {
            slot.EnableInClassList(FramedClass, framed);
            string shown = EmphasisOf(emphasis);
            foreach (string option in CardOptions.Emphases)
                slot.EnableInClassList(EmphasisClassPrefix + option, framed && option == shown);
        }

        public static string EmphasisOf(string emphasis) =>
            Array.IndexOf(CardOptions.Emphases, emphasis) >= 0 ? emphasis : CardOptions.EmphasisNormal;
    }
}
