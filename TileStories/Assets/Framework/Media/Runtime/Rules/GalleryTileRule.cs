using System.Collections.Generic;
using TileStories.Data;

namespace TileStories.Media
{
    // A gallery tile's shape (MD-131, MD-282, MD-678), pure. The big tile (the first, MD-131) spans the full width of a 2-column grid and,
    // in the dock at 3 columns, two columns and two rows with two squares stacked beside it (md-02); an audio record is one wide row (cover,
    // kind line, title, play) while the tiles carry words (a Grid on the screen under MarkOnlyFrom columns), and a square with its mark in
    // the dock, the Strip and from MarkOnlyFrom columns up; every other tile is a square. Shapes: the whole list's shapes --
    // at 2 columns the first video that starts a row with two squares after it stands two tiles tall, the two stacked beside it (MD-678,
    // md-01; one tall video, then pairs; the author's order is kept). Rows: the grid's rows from the shapes, in order (a big or wide tile
    // alone at 2 columns; a tall one, or the big one at 3, with up to two squares beside it; squares by the columns). Height: a tile's height for its width
    // (in the dock from 3 columns md-02's 6:5, the big tile as tall as the two beside it);
    // LaneHeight: a timeline lane's tile (md-11 at 3 columns 87 x 73, about 6:5, MD-696).
    public enum TileShape { Square, Big, Wide, Tall }

    public static class GalleryTileRule
    {
        // md-01 at 390 pt: the big tile 16:9, the squares at 2 columns 172 x 95; from 3 columns square
        public const float BigAspect = 0.5625f;
        public const float PairAspect = 0.55f;
        public const float LaneAspect = 0.84f;

        public static TileShape Shape(string kind, int index, int columns, GridLayout layout, bool inDock = false)
        {
            bool grid = layout == GridLayout.Grid;
            if (grid && kind == MediaRecordKinds.Audio && !MarkOnly(columns, inDock)) return TileShape.Wide;
            if (grid && index == 0 && (columns == 2 || inDock && columns == 3)) return TileShape.Big;
            return TileShape.Square;
        }

        // The chip keeps only its mark: in the dock, else from MarkOnlyFrom columns up (GridDensityRule)
        public static bool MarkOnly(int columns, bool inDock) => inDock || GridDensityRule.MarkOnly(columns);

        public static List<TileShape> Shapes(IReadOnlyList<string> kinds, int columns, GridLayout layout, bool inDock = false)
        {
            var shapes = new List<TileShape>();
            for (int i = 0; i < (kinds?.Count ?? 0); i++) shapes.Add(Shape(kinds[i], i, columns, layout, inDock));
            if (layout != GridLayout.Grid || columns != 2) return shapes;
            for (int i = 0; i < shapes.Count;)
            {
                if (shapes[i] != TileShape.Square) { i++; continue; }
                if (kinds[i] == MediaRecordKinds.Video && i + 2 < shapes.Count && shapes[i + 1] == TileShape.Square && shapes[i + 2] == TileShape.Square)
                {
                    shapes[i] = TileShape.Tall;
                    break;
                }
                i += i + 1 < shapes.Count && shapes[i + 1] == TileShape.Square ? 2 : 1;
            }
            return shapes;
        }

        public static List<List<int>> Rows(IReadOnlyList<TileShape> shapes, int columns)
        {
            var rows = new List<List<int>>();
            int width = columns < 1 ? 1 : columns;
            for (int i = 0; i < (shapes?.Count ?? 0);)
            {
                var row = new List<int> { i };
                if (shapes[i] == TileShape.Tall || shapes[i] == TileShape.Big && width == 3)
                    while (row.Count < 3 && i + row.Count < shapes.Count && shapes[i + row.Count] == TileShape.Square) row.Add(i + row.Count);
                else if (shapes[i] == TileShape.Square)
                    while (row.Count < width && i + row.Count < shapes.Count && shapes[i + row.Count] == TileShape.Square) row.Add(i + row.Count);
                rows.Add(row);
                i += row.Count;
            }
            return rows;
        }

        public static float Height(TileShape shape, float width, int columns, bool inDock = false) =>
            shape == TileShape.Big ? width * BigAspect : columns <= 2 ? width * PairAspect : inDock ? width * LaneAspect : width;

        public static float LaneHeight(float width) => width * LaneAspect;
    }
}
