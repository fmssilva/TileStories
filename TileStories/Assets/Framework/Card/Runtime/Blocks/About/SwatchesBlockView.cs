// The swatches block: the point's own colours in a two-column TsGrid.
// Each a TsStatusDot sample (its colour is content from config.json, parsed by BlockFieldReader.TryParseColor) beside its
// name, its hex code (only with Show Code) and an optional note. A row with no name or no real colour is left out.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class SwatchesBlockView : IBlockView
    {
        public sealed class Swatch
        {
            public VisualElement Cell;
            public TsStatusDot Sample;
            public Label Name;
            public Label Code;
            public Label Note;
            public Color Color;
        }

        public VisualElement Root { get; }
        public IReadOnlyList<Swatch> Swatches => _swatches.Shown;

        private readonly TsGrid _grid = new(2);
        private readonly ElementPool<Swatch> _swatches;
        private string _variantClass;

        public SwatchesBlockView()
        {
            Root = new VisualElement { name = "card-swatches" };
            Root.AddToClassList("card-block");
            Root.AddToClassList("card-swatches");
            Root.Add(_grid);
            _swatches = new ElementPool<Swatch>(_ => NewSwatch(), swatch => swatch.Cell.RemoveFromHierarchy());
        }

        public void Bind(BlockInstanceData instance, BlockBindContext context)
        {
            Unbind();
            _variantClass = "card-swatches--" + context.Variant;
            Root.AddToClassList(_variantClass);
            var read = new BlockFieldReader(instance, context.At);
            var rowFields = BuiltInBlocks.Swatches.Field(BuiltInBlocks.SwatchesItemsField).ItemFields;
            bool showCode = read.Flag(BuiltInBlocks.SwatchesShowCodeField);
            foreach (var item in read.Items(BuiltInBlocks.SwatchesItemsField))
            {
                if (!BlockFieldReader.ItemIsComplete(item, rowFields) || !read.ItemColor(item, BuiltInBlocks.SwatchesColourField, out var color)) continue;
                var swatch = _swatches.Take();
                swatch.Color = color;
                swatch.Sample.Sample = color;
                swatch.Name.text = read.ItemText(item, BuiltInBlocks.SwatchesNameField);
                swatch.Code.text = HexCode(color);
                swatch.Code.style.display = showCode ? DisplayStyle.Flex : DisplayStyle.None;
                string note = read.ItemText(item, BuiltInBlocks.SwatchesNoteField);
                swatch.Note.text = note;
                swatch.Note.style.display = note.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
                _grid.Put(swatch.Cell);
            }
        }

        public void Unbind()
        {
            _swatches.ReleaseAll();
            if (_variantClass != null) Root.RemoveFromClassList(_variantClass);
            _variantClass = null;
        }

        private static string HexCode(Color color)
        {
            Color32 c = color;
            return $"#{c.r:X2}{c.g:X2}{c.b:X2}";
        }

        private static Swatch NewSwatch()
        {
            var swatch = new Swatch
            {
                Sample = new TsStatusDot("sample"), Name = new TsText("", "label") { Weight = "bold" },
                Code = new TsText("", "caption") { Quiet = true }, Note = new TsText("", "caption") { Quiet = true },
            };
            var cell = new TsBeside(swatch.Sample);
            cell.AddToClassList("card-swatches__cell");
            cell.Add(swatch.Name);
            cell.Add(swatch.Code);
            cell.Add(swatch.Note);
            swatch.Cell = cell;
            return swatch;
        }
    }
}
