// The printer: a picture leaves the dock and returns (MD-195/325).
// A slot whose middle crosses above the dock's top edge prints once; scrolled back a quarter of its height below the edge it returns; a still scroll never flickers.
// Pure: PlaceWorldGroup.Print runs it per slot; the pieces at once are WorldBudgetRule's (a piece the budget sent back is not printed again until its slot returns).
namespace TileStories.Wall
{
    public enum PrintAct { Keep, Lay, Return }

    public static class WorldPrintRule
    {
        public const double Hysteresis = 0.25;

        public static PrintAct Act(double slotTop, double slotBottom, double dockTop, bool printed)
        {
            double h = slotBottom - slotTop;
            if (h <= 0) return PrintAct.Keep;
            double mid = slotTop + h / 2;
            if (!printed && mid < dockTop) return PrintAct.Lay;
            if (printed && mid > dockTop + h * Hysteresis) return PrintAct.Return;
            return PrintAct.Keep;
        }
    }
}
