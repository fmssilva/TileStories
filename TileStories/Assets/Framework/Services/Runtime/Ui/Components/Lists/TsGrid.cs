// The Grid: equal-width cells in rows that wrap (one to six columns).
// Lined: a hairline over each cell; Centred: each cell's parts centred; Spaced: one column, a gap between cells. Parts go in with Put.
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsGrid : VisualElement
    {
        public const string Block = "ts-grid";
        public const string CellClass = Block + "__cell", LinedClass = Block + "--lined", CentredClass = Block + "--centred",
            SpacedClass = Block + "--spaced", FirstClass = CellClass + "--first";
        public static readonly string[] ColumnCounts = { "1", "2", "3", "4", "5", "6" };

        private int _columns;

        public TsGrid() : this(2) { }

        public TsGrid(int columns, bool lined = false)
        {
            AddToClassList(Block);
            Columns = columns;
            Lined = lined;
        }

        [UxmlAttribute]
        public int Columns
        {
            get => _columns;
            set { _columns = System.Math.Clamp(value, 1, ColumnCounts.Length); TsParts.Option(this, Block, "cols", ColumnCounts, _columns.ToString()); }
        }

        [UxmlAttribute] public bool Lined { get => ClassListContains(LinedClass); set => EnableInClassList(LinedClass, value); }

        [UxmlAttribute] public bool Centred { get => ClassListContains(CentredClass); set => EnableInClassList(CentredClass, value); }

        [UxmlAttribute] public bool Spaced { get => ClassListContains(SpacedClass); set => EnableInClassList(SpacedClass, value); }

        public T Put<T>(T cell) where T : VisualElement
        {
            cell.AddToClassList(CellClass);
            cell.EnableInClassList(FirstClass, childCount == 0);
            Add(cell);
            return cell;
        }
    }
}
