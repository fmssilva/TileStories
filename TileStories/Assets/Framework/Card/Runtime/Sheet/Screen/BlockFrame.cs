using System;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    // The universal block frame (_3.3 R13.1, R12.5, P4.4b, S4a): every framed block of the scroll sits on the kit's one glass (TsVeil as it
    // is, U-KIT-ONE-LOOK-CLIENTS); no surface, rim, groove or shadow of the card's own.
    public static class BlockFrame
    {
        public const string FramedClass = "card-block-slot--framed";
        public const int PartCount = 1;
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

        // The frame is the kit's Veil as it is (its default glass, U-KIT-ONE-LOOK-CLIENTS): one part at the slot's back, shown while framed
        public static void Build(VisualElement slot)
        {
            slot.Insert(0, new TsVeil { name = "card-block-frame", pickingMode = PickingMode.Ignore });
        }

        public static void Apply(VisualElement slot, bool framed, string emphasis)
        {
            slot.EnableInClassList(FramedClass, framed);
            if (slot.childCount > 0 && slot[0] is TsVeil frame) frame.style.display = framed ? StyleKeyword.Null : DisplayStyle.None;
            string shown = EmphasisOf(emphasis);
            foreach (string option in CardOptions.Emphases)
                slot.EnableInClassList(EmphasisClassPrefix + option, framed && option == shown);
        }

        public static string EmphasisOf(string emphasis) =>
            Array.IndexOf(CardOptions.Emphases, emphasis) >= 0 ? emphasis : CardOptions.EmphasisNormal;
    }
}
