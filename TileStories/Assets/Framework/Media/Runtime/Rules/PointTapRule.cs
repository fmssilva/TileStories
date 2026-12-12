using TileStories.Data;
using TileStories.Services;
using Stop = TileStories.Services.SheetStopRule.Stop;

namespace TileStories.Media
{
    // A tap on a point of a picture, a 360 or a 3D (MD-484, 485, 526), pure. A point = its address under the item, d:<id> (a picture's
    // region) or p:<id> (a 360's or 3D's point). With the kit's item.point_label:
    //   - entry (default): another point = selected, and a panel at its lowest stop (Peek, or none) rises to the middle (Half); Entry =
    //     the point's index in MediaPointRule.All (the panel's «In this picture · N» list). The same point again = none selected and the
    //     panel goes back to the stop it had before the first tap (a second tap closes).
    //   - controls · point · panel: the selection toggles the same way; the panel does not move (their looks are U-MD6b's).
    // A tap on an entry in the panel = that point selected and the media centres on it.
    public static class PointTapRule
    {
        public const string Entry = "entry", Controls = "controls", AtPoint = "point", PanelOnly = "panel";

        public readonly struct Result
        {
            public readonly string Selected;
            public readonly Stop? PanelStop;
            public readonly Stop? StopBefore;
            public readonly int Entry;
            public readonly bool Centre;

            public Result(string selected, Stop? panelStop, Stop? stopBefore, int entry, bool centre)
            {
                Selected = selected ?? "";
                PanelStop = panelStop;
                StopBefore = stopBefore;
                Entry = entry;
                Centre = centre;
            }
        }

        // A tap on `point` with `selected` chosen now, the panel at `panelStop` (null: the page's own start) and `stopBefore` the stop it
        // had before the first tap
        public static Result Tap(MediaRecord record, string selected, string point, Stop? panelStop, Stop? stopBefore, string label)
        {
            selected ??= "";
            bool moves = string.IsNullOrEmpty(label) || label == Entry;
            if (string.IsNullOrEmpty(point)) return new Result(selected, panelStop, stopBefore, IndexOf(record, selected), false);
            if (point == selected)
                return new Result("", moves ? stopBefore : panelStop, null, -1, false);
            if (!moves) return new Result(point, panelStop, null, IndexOf(record, point), false);
            var before = selected == "" ? panelStop : stopBefore;
            bool low = panelStop == null || panelStop == Stop.Peek || panelStop == Stop.Dismissed;
            return new Result(point, low ? Stop.Half : panelStop, before, IndexOf(record, point), false);
        }

        // A tap on a point's entry in the panel: that point selected, the media centres on it; the panel stays where it is
        public static Result EntryTap(MediaRecord record, string point, Stop? panelStop, Stop? stopBefore) =>
            new Result(point, panelStop, stopBefore, IndexOf(record, point), true);

        // The point's index in MediaPointRule.All (-1: not a point of the record)
        public static int IndexOf(MediaRecord record, string point)
        {
            if (string.IsNullOrEmpty(point)) return -1;
            var all = MediaPointRule.All(record);
            for (int i = 0; i < all.Count; i++)
                if (MediaPointRule.PrefixOf(all[i].Home) + ":" + all[i].Point.id == point) return i;
            return -1;
        }
    }
}
