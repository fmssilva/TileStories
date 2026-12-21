// The points list's open rows (U-MD-B1, 21 Dec; pure): the list starts closed; a tap on a point (picture, 3D, 360 or its row) opens its row
// and selects it; the same point again closes its row and clears the selection; several rows stay open, the selection (the row's
// highlight, the ring on the media) is only the last tapped.
using System.Collections.Generic;
using TileStories.Data;
using Stop = TileStories.Services.SheetStopRule.Stop;

namespace TileStories.Media
{
    public static class PointOpenRule
    {
        public static List<string> After(IReadOnlyList<string> open, string point, string selected)
        {
            var rows = new List<string>(open ?? new List<string>());
            if (string.IsNullOrEmpty(point)) return rows;
            if (selected == point) { if (!rows.Contains(point)) rows.Add(point); }
            else rows.Remove(point);
            return rows;
        }

        public static PointTapRule.Result EntryTap(MediaRecord record, string selected, string point, Stop? panelStop, Stop? stopBefore) =>
            point == (selected ?? "") ? new PointTapRule.Result("", panelStop, stopBefore, -1, false)
                : PointTapRule.EntryTap(record, point, panelStop, stopBefore);
    }
}
