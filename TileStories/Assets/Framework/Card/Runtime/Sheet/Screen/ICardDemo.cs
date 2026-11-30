using System;
using System.Collections.Generic;
using TileStories.Data;

namespace TileStories.Card
{
    // The card's dev hook: the developer-only demo card (card_settings.demo_card, _3.1 section 8.4) that opens a chosen point's card by
    // itself. PoiCardHost owns the seam and never names the demo: TileStories.DevTools fills PoiCardHost.DemoFactory at load (Editor and
    // development builds only), and a release build has none.
    public interface ICardDemo
    {
        // Forget the last request (the host was switched off): the next Apply acts on the switch as it stands
        void Forget();

        // Act on the wall's demo settings after the host subscribed and after every wall data change
        void Apply(CardSettings settings, IReadOnlyList<POIData> wallPois, bool allowed, string shownPoiId, Action<string> show, PoiCardSheetView sheet);
    }
}
