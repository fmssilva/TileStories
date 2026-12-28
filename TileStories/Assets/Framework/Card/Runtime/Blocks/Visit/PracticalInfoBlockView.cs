// The practical_info block (_3.1 Tier 1 group B): visit-planning facts.
// rows: a lined one-column TsGrid; each row a TsBeside: the set's icon on a still TsIconButton disc, the label (caption) over
// the value. A row with no drawn icon keeps the disc's space, hidden, so the words line up; a row with no label is left out.
using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class PracticalInfoBlockView : IBlockView
    {
        public sealed class Row
        {
            public VisualElement Box;
            public string Key;
            public TsIconButton Badge;
            public TsIcon Icon => Badge.Q<TsIcon>();
            public TsText Label;
            public TsText Value;
        }

        public VisualElement Root { get; }
        public TsGrid List { get; }
        public IReadOnlyList<Row> Rows => _rows.Shown;

        private readonly ElementPool<Row> _rows = new(_ => NewRow(), row => row.Box.RemoveFromHierarchy());
        private string _variantClass;

        public PracticalInfoBlockView()
        {
            Root = new VisualElement { name = "card-practical" };
            Root.AddToClassList("card-block");
            Root.AddToClassList("card-practical");
            List = new TsGrid(1, lined: true);
            Root.Add(List);
        }

        public void Bind(BlockInstanceData instance, BlockBindContext context)
        {
            Unbind();
            _variantClass = "card-practical--" + context.Variant;
            Root.AddToClassList(_variantClass);
            var read = new BlockFieldReader(instance, context.At);
            var rowFields = BuiltInBlocks.PracticalInfo.Field(BuiltInBlocks.PracticalInfoItemsField).ItemFields;
            foreach (var item in read.Items(BuiltInBlocks.PracticalInfoItemsField))
            {
                if (!BlockFieldReader.ItemIsComplete(item, rowFields)) continue;
                var row = _rows.Take();
                List.Put(row.Box);
                string icon = read.ItemValue(item, BuiltInBlocks.PracticalInfoIconField);
                bool drawn = System.Array.IndexOf(BuiltInBlocks.PracticalInfoIcons, icon) >= 0;
                row.Key = drawn ? icon : null;
                row.Badge.Icon = drawn ? CardIconKeys.KitKeyOf(icon) : TsIcons.About;
                row.Badge.style.visibility = drawn ? Visibility.Visible : Visibility.Hidden;
                row.Label.Words = read.ItemText(item, BuiltInBlocks.PracticalInfoLabelField);
                string value = read.ItemText(item, BuiltInBlocks.PracticalInfoValueField);
                row.Value.Words = value;
                row.Value.style.display = value.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            }
        }

        public void Unbind()
        {
            _rows.ReleaseAll();
            if (_variantClass != null) Root.RemoveFromClassList(_variantClass);
            _variantClass = null;
        }

        private static Row NewRow()
        {
            var badge = new TsIconButton(TsIcons.About, "solid", "s") { focusable = false, pickingMode = PickingMode.Ignore };
            badge.Query<VisualElement>().ForEach(e => e.pickingMode = PickingMode.Ignore);
            var row = new Row { Badge = badge, Label = new TsText("", "caption") { Quiet = true }, Value = new TsText("", "label") { Weight = "bold" } };
            var beside = new TsBeside(badge);
            beside.Add(row.Label);
            beside.Add(row.Value);
            row.Box = beside;
            return row;
        }
    }
}
