// The screen documents' one order, from the world's layer to dev.
// Every screen document reads its number here (a scene's through its ScreenSeat, AppScreensHost, WorldLayer.WorldRoot, the dev readout); the system notices are a layer inside the pages' document; screen UI always draws over the world (_app-tab 4b, U-WORLD-LAYERS-1).
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public enum ScreenStackId { Ui, Card, Pages, Dev, World }

    public static class ScreenStack
    {
        public const int World = -1;
        public const int Ui = 1;
        public const int Card = 2;
        public const int Pages = 10;
        public const int Dev = 10000;

        public static int Of(ScreenStackId id) => id switch
        {
            ScreenStackId.Card => Card,
            ScreenStackId.Pages => Pages,
            ScreenStackId.Dev => Dev,
            ScreenStackId.World => World,
            _ => Ui,
        };

        public static void Seat(UIDocument doc, ScreenStackId id)
        {
            int order = Of(id);
            if (doc != null && doc.sortingOrder != order) doc.sortingOrder = order;
        }
    }
}
