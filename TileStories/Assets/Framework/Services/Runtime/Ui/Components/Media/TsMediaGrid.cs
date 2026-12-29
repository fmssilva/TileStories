// The media grid (U-CL C7): rows of media tiles, columns and holes.
// Fill: the grid has a given height and its rows and column tiles share it (a mosaic block); Height: best · cell · wide, the Best of, a strip, the wow's row. PlaceCell: an equal cell.
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsMediaGrid : VisualElement
    {
        public const string Block = "ts-media-grid";
        public const string RowClass = Block + "__row", ColumnClass = Block + "__column", HoleClass = Block + "__hole", CellClass = Block + "__cell";
        public const string NextClass = Block + "__tile--next";

        public TsMediaGrid() => AddToClassList(Block);

        [UxmlAttribute] public bool Dense { get => ClassListContains(Block + "--dense"); set => EnableInClassList(Block + "--dense", value); }
        [UxmlAttribute] public bool Fill { get => ClassListContains(Block + "--fill"); set => EnableInClassList(Block + "--fill", value); }

        public static readonly string[] Heights = { "", "best", "cell", "wide" };
        private string _height = "";

        [UxmlAttribute] public string Height
        {
            get => _height;
            set
            {
                if (_height.Length > 0) RemoveFromClassList(Block + "--height-" + _height);
                _height = System.Array.IndexOf(Heights, value) > 0 ? value : "";
                if (_height.Length == 0) return;
                AddToClassList(Block + "--height-" + _height);
                Fill = true;
            }
        }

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

        public void PlaceCell(VisualElement into, VisualElement cell)
        {
            cell.AddToClassList(CellClass);
            Place(into, cell);
        }

        public void AddHole(VisualElement row) => row.Add(Part(HoleClass));

        public static void Release(VisualElement tile)
        {
            tile.RemoveFromClassList(NextClass);
            tile.RemoveFromClassList(CellClass);
        }

        private static VisualElement Part(string cls)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            e.AddToClassList(cls);
            return e;
        }
    }
}
