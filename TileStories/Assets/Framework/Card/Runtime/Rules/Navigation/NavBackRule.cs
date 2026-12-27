// What one system Back press does to the open card, pure.
// Undoes the innermost thing first: full view, menu, open row, then the sheet's stops.
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    public static class NavBackRule
    {
        public enum Step { LeaveToApp, CloseFullView, CloseOverlay, CollapseRow, LowerToHalf, LowerToPeek, CloseCard }

        public static bool StepsDown(CardNavigationSettings settings) => settings?.back_button != CardOptions.BackButtonNone;

        public static Step Next(CardNavigationSettings settings, bool fullViewOpen, bool overlayOpen, bool rowOpen, SheetStopRule.Stop stop)
        {
            if (stop == SheetStopRule.Stop.Dismissed || !StepsDown(settings)) return Step.LeaveToApp;
            if (fullViewOpen) return Step.CloseFullView;
            if (overlayOpen) return Step.CloseOverlay;
            if (rowOpen && stop != SheetStopRule.Stop.Peek) return Step.CollapseRow;
            return stop switch
            {
                SheetStopRule.Stop.Full => Step.LowerToHalf,
                SheetStopRule.Stop.Half => Step.LowerToPeek,
                _ => Step.CloseCard,
            };
        }
    }
}
