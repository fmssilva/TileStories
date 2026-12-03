using System.Collections.Generic;

namespace TileStories.LivingRoom
{
    // The living room app's own visitor words on the POI Detail Card (_3.1 step 11-fix). The words are the wall's own words
    // (Data/words/card.json: English and Portuguese, a "where" note each), read through the card's word table like any other word;
    // this class only names their keys, so no visitor word is written in the app's code.
    public static class LivingRoomCardTexts
    {
        // Every key the app's code reads. A key is added with the code that first shows it, and starts with the app's word so it can never
        // clash with a Framework key or another app's.
        public static class Keys
        {
            // The names of the familiar objects a size_comparison block draws beside a point (one per FamiliarObjects entry)
            public const string ObjectCreditCard = "living_room_object_credit_card";
            public const string ObjectTwoEuroCoin = "living_room_object_two_euro_coin";
            public const string ObjectSmartphone = "living_room_object_smartphone";
            public const string ObjectSheetA4 = "living_room_object_sheet_a4";

            // The name of the app's own block kind (BlockKindDefinition.LabelKey): what a kind chip of the card's navigation says
            public const string KindSizeComparison = "living_room_kind_size_comparison";

            public static readonly IReadOnlyList<string> All = new[] { ObjectCreditCard, ObjectTwoEuroCoin, ObjectSmartphone, ObjectSheetA4, KindSizeComparison };
        }
    }
}
