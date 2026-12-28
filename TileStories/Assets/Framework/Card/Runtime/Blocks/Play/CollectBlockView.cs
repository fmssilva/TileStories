// The collect block (add_to_story): a stamp, an Add button, the wall's count.
// The stamp is a TsRingMark holding a star (filled once collected), series and name on a nested TsPanel; the count («3 of 12»,
// CollectRule.Items) on a TsProgress bar. Collecting is remembered (CardLocalState) and reported once (ICardEvents).
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class CollectBlockView : IBlockView
    {
        public VisualElement Root { get; }
        public TsPanel Tile { get; }
        public TsRingMark Stamp { get; }
        public TsIcon StampStar { get; }
        public TsText Series { get; }
        public TsText ItemName { get; }
        public TsButton Add { get; }
        public Label AddLabel => Add.Q<Label>(className: TsButton.Block + "__words");
        public TsIcon AddMark => Add.Q<TsIcon>();
        public TsText Progress { get; }
        public TsProgress Bar { get; }
        public VisualElement ProgressTrack => Bar.Q(className: TsProgress.Block + "__track");
        public VisualElement ProgressFill => Bar.Q(className: TsProgress.Block + "__fill");

        public bool IsCollected { get; private set; }

        public int Have { get; private set; }
        public int Total { get; private set; }

        private CardStrings _strings;
        private CardLocalState _state;
        private ICardEvents _events;
        private System.Collections.Generic.IReadOnlyList<CollectRule.Item> _items = System.Array.Empty<CollectRule.Item>();
        private string _wallId = "";
        private string _poiId = "";
        private string _blockKey = "";
        private string _variant = "";
        private string _variantClass;
        private readonly System.Collections.Generic.HashSet<string> _memory = new();

        public CollectBlockView()
        {
            Root = new VisualElement { name = "card-collect" };
            Root.AddToClassList("card-block");
            Root.AddToClassList("card-collect");
            Tile = new TsPanel("nested");
            Stamp = new TsRingMark(RingMarkRule.Solid) { pickingMode = PickingMode.Ignore };
            StampStar = new TsIcon(TsIcons.Rating);
            Stamp.Add(StampStar);
            var beside = new TsBeside(Stamp, centred: true);
            Series = new TsText("", "caption") { Quiet = true };
            ItemName = new TsText("", "heading");
            beside.Add(Series);
            beside.Add(ItemName);
            Tile.Add(beside);
            Add = new TsButton("", "main", "m", Collect) { name = "card-collect-add" };
            Progress = new TsText("", "caption") { Quiet = true };
            Bar = new TsProgress("bar", 0f);
            var column = new TsGrid(1) { Spaced = true };
            column.Put(Tile);
            column.Put(Add);
            var count = column.Put(new VisualElement());
            count.Add(Progress);
            count.Add(Bar);
            Root.Add(column);
        }

        public void Bind(BlockInstanceData instance, BlockBindContext context)
        {
            Unbind();
            _variant = context.Variant;
            _variantClass = "card-collect--" + _variant;
            Root.AddToClassList(_variantClass);
            _strings = context.Strings;
            _state = context.State;
            _events = context.Events;
            _wallId = context.State?.WallId ?? context.Taxonomy?.wall_id ?? "";
            _poiId = context.Poi?.id ?? "";
            _blockKey = instance.key ?? "";
            var read = new BlockFieldReader(instance, context.At);
            string series = CollectRule.Series(read, context.Poi, context.Taxonomy, context.Language);
            Series.Words = series;
            Series.style.display = series.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            ItemName.Words = CollectRule.ItemName(read, context.Poi, context.At);
            _items = CollectRule.Items(context.Taxonomy?.pois, context.Settings);
            Add.tooltip = ItemName.text;
            Refresh();
        }

        public void Unbind()
        {
            _state = null;
            _events = null;
            _items = System.Array.Empty<CollectRule.Item>();
            _memory.Clear();
            IsCollected = false;
            if (_variantClass != null) Root.RemoveFromClassList(_variantClass);
            _variantClass = null;
        }

        public void Collect()
        {
            if (IsCollected) return;
            if (_state != null) _state.SetCollected(_poiId, _blockKey);
            else _memory.Add(_poiId + "/" + _blockKey);
            _events?.Raise(new CardEvent(CardEventKinds.Collect, _wallId, _poiId, _blockKey, _variant, "collected"));
            Refresh();
        }

        private bool Has(string poiId, string blockKey) =>
            _state != null ? _state.Collected(poiId, blockKey) : _memory.Contains(poiId + "/" + blockKey);

        private void Refresh()
        {
            IsCollected = Has(_poiId, _blockKey);
            StampStar.Filled = IsCollected;
            Add.Words = _strings?.Get(IsCollected ? CardStrings.Keys.CollectCollected : CardStrings.Keys.CollectAdd) ?? "";
            Add.Icon = IsCollected ? TsIcons.Check : "";
            (Have, Total) = CollectRule.Progress(_items, _poiId, _blockKey, Has);
            string format = _strings?.Get(CardStrings.Keys.CollectProgress) ?? "";
            Progress.Words = string.Format(System.Globalization.CultureInfo.InvariantCulture, format, Have, Total);
            Bar.Value = Total > 0 ? (float)Have / Total : 0f;
        }
    }
}
