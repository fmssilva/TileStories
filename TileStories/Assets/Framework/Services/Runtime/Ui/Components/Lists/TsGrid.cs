// The Grid: equal-width cells in rows that wrap (one to six columns).
// Lined: a hairline over each cell. The client puts its parts in with Put; the grid only lays them out.
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsGrid : VisualElement
    {
        public const string Block = "ts-grid";
        public const string CellClass = Block + "__cell", LinedClass = Block + "--lined";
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

        public T Put<T>(T cell) where T : VisualElement
        {
            cell.AddToClassList(CellClass);
            Add(cell);
            return cell;
        }
    }
}
