// The media grid (U-CL C7): rows of TsMediaTile, a tall or big tile's column of two beside it, holes that keep a short row's widths.
// The gaps and the big tile's two-column span (BigSpan: the dock at 3 columns, md-02) are Media.uss's; which tile goes where is the
// client's (Media's GalleryTileRule). Dense: the marks-only density (4+ columns).
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsMediaGrid : VisualElement
    {
        public const string Block = "ts-media-grid";
        public const string RowClass = Block + "__row", ColumnClass = Block + "__column", HoleClass = Block + "__hole";
        public const string NextClass = Block + "__tile--next";

        public TsMediaGrid() => AddToClassList(Block);

        [UxmlAttribute] public bool Dense { get => ClassListContains(Block + "--dense"); set => EnableInClassList(Block + "--dense", value); }
        [UxmlAttribute] public bool BigSpan { get => ClassListContains(Block + "--big-span"); set => EnableInClassList(Block + "--big-span", value); }

        public VisualElement AddRow()
        {
            var row = Part(RowClass);
            Add(row);
            return row;
        }

        public VisualElement AddColumn(VisualElement row)
        {
            var column = Part(ColumnClass);
            row.Add(column);
            return column;
        }

        public void Place(VisualElement into, VisualElement tile)
        {
            tile.EnableInClassList(NextClass, into.childCount > 0);
            into.Add(tile);
        }

        public void AddHole(VisualElement row) => row.Add(Part(HoleClass));

        public static void Release(VisualElement tile) => tile.RemoveFromClassList(NextClass);

        private static VisualElement Part(string cls)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            e.AddToClassList(cls);
            return e;
        }
    }
}
