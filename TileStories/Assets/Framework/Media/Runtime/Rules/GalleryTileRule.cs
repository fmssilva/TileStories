using System.Collections.Generic;
using TileStories.Data;

namespace TileStories.Media
{
    // A gallery tile's shape (MD-131, MD-282), pure. The big tile (the first, MD-131) spans the full width of a 2-column grid; the next
    // one stands two tiles tall with the two after it stacked beside it (md-01: the print, no line yet); an audio record is one wide row
    // (cover, kind line, title, play) while the tiles carry words (a Grid under MarkOnlyFrom columns), and a square with its mark in the
    // Strip and from MarkOnlyFrom columns up; every other tile is a square. Rows: the grid's rows from the shapes, in order (a big or
    // wide tile alone; a tall one with up to two squares beside it; squares by the columns). Height: a tile's height for its width.
    public enum TileShape { Square, Big, Wide, Tall }

    public static class GalleryTileRule
    {
        // md-01 at 390 pt: the big tile 16:9, the squares at 2 columns 172 x 95; from 3 columns square
        public const float BigAspect = 0.5625f;
        public const float PairAspect = 0.55f;

        public static TileShape Shape(string kind, int index, int columns, GridLayout layout)
        {
            bool grid = layout == GridLayout.Grid;
            if (grid && kind == MediaRecordKinds.Audio && !GridDensityRule.MarkOnly(columns)) return TileShape.Wide;
            if (grid && index == 0 && columns == 2) return TileShape.Big;
            if (grid && index == 1 && columns == 2) return TileShape.Tall;
            return TileShape.Square;
        }

        public static List<List<int>> Rows(IReadOnlyList<TileShape> shapes, int columns)
        {
            var rows = new List<List<int>>();
            int width = columns < 1 ? 1 : columns;
            for (int i = 0; i < (shapes?.Count ?? 0);)
            {
                var row = new List<int> { i };
                if (shapes[i] == TileShape.Tall)
                    while (row.Count < 3 && i + row.Count < shapes.Count && shapes[i + row.Count] == TileShape.Square) row.Add(i + row.Count);
                else if (shapes[i] == TileShape.Square)
                    while (row.Count < width && i + row.Count < shapes.Count && shapes[i + row.Count] == TileShape.Square) row.Add(i + row.Count);
                rows.Add(row);
                i += row.Count;
            }
            return rows;
        }

        public static float Height(TileShape shape, float width, int columns) =>
            shape == TileShape.Big ? width * BigAspect : columns <= 2 ? width * PairAspect : width;
    }
}
