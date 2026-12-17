// A gallery tile's shape, rows and height (MD-131, MD-282, MD-678, MD-696), pure: the big first tile, a 2-column grid's tall video,
// an audio's wide row, squares otherwise; the Timeline's period sections are squares only (AT-209, like a phone's photos by month).
// Heights: md-01 at 390 pt (big 16:9, pairs 172 x 95), from 3 columns square, in the dock md-02's 6:5.
using System.Collections.Generic;
using TileStories.Data;

namespace TileStories.Media
{
    public enum TileShape { Square, Big, Wide, Tall }

    public static class GalleryTileRule
    {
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

        public static List<TileShape> Squares(int count)
        {
            var shapes = new List<TileShape>();
            for (int i = 0; i < count; i++) shapes.Add(TileShape.Square);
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
    }
}
