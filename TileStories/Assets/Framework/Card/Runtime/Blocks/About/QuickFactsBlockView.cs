// The quick_facts block: short label and value pairs, then its life line.
// rows (DC-306): lined fact rows (TsListRow.Value); chips: bare fact rows; grid_hairline: a lined TsGrid; big_numbers: stats.
// Life line: a horizontal TsTimeline of built, lost and today (LifeLineRowRule); a dot's tap takes the wall to that year.
using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;
using TileStories.WallTime;

namespace TileStories.Card
{
    public sealed class QuickFactsBlockView : IBlockView
    {
        public sealed class LifeDot
        {
            public VisualElement Hit;
            public VisualElement Mark;
            public Label Words;
            public LifeLineRowRule.Dot Dot;
        }

        public VisualElement Root { get; }
        public IReadOnlyList<(VisualElement Cell, Label Label, Label Value)> Facts => _facts;
        public VisualElement Life { get; }
        public IReadOnlyList<LifeDot> LifeDots => _dots;

        private readonly List<(VisualElement Cell, Label Label, Label Value)> _facts = new();
        private readonly List<LifeDot> _dots = new();
        private readonly TsText _lifeLabel;
        private readonly TsTimeline _rail;
        private VisualElement _box;
        private string _variant;
        private string _variantClass;
        private TimeState _time;

        public QuickFactsBlockView()
        {
            Root = new VisualElement { name = "card-quick-facts" };
            Root.AddToClassList("card-block");
            Root.AddToClassList("card-facts");
            Life = new VisualElement { name = "card-facts-life" };
            Life.AddToClassList("card-facts__life");
            _lifeLabel = new TsText("", "eyebrow") { Caps = true };
            _lifeLabel.AddToClassList("card-facts__life-label");
            _rail = new TsTimeline(TsTimeline.Events, TsTimeline.Horizontal) { Fit = true };
            _rail.AddToClassList("card-facts__rail");
            Life.Add(new TsDivider(TsDivider.Track));
            Life.Add(_lifeLabel);
            Life.Add(_rail);
        }

        public void Bind(BlockInstanceData instance, BlockBindContext context)
        {
            Unbind();
            _variant = context.Variant;
            _variantClass = "card-facts--" + _variant;
            Root.AddToClassList(_variantClass);
            _box = _variant == BuiltInBlocks.QuickFactsGrid ? new TsGrid(2, true)
                : _variant == BuiltInBlocks.QuickFactsBigNumbers ? new TsGrid(2)
                : new TsList();
            Root.Add(_box);
            var read = new BlockFieldReader(instance, context.At);
            string category = read.Value(BuiltInBlocks.QuickFactsCategoryField);
            if (category == BuiltInBlocks.QuickFactsCategoryOnly || category == BuiltInBlocks.QuickFactsCategoryAndLevel)
                AddFact(context.Strings?.Get(CardStrings.Keys.FactsCategory) ?? "",
                    PoiSubtitle.Of(context.Poi, context.Taxonomy, category == BuiltInBlocks.QuickFactsCategoryAndLevel, context.Language));
            foreach (var item in read.Items(BuiltInBlocks.QuickFactsItemsField))
                AddFact(read.ItemText(item, BuiltInBlocks.QuickFactsLabelField), read.ItemText(item, BuiltInBlocks.QuickFactsValueField));
            BindLife(read, context);
        }

        private void BindLife(BlockFieldReader read, BlockBindContext context)
        {
            _time = context.Time;
            bool shown = BlockLibraryRule.Choice(context.Settings, BuiltInBlocks.QuickFacts,
                BuiltInBlocks.QuickFacts.Field(BuiltInBlocks.QuickFactsLifeField), read) != BuiltInBlocks.QuickFactsLifeHidden;
            var dots = LifeLineRowRule.Dots(shown, _time?.Rule, PlaceTimeRule.FactsOf(context.Poi, null), key => context.Strings?.Get(key) ?? "");
            if (dots.Count == 0) return;
            _lifeLabel.Words = context.Strings?.Get(CardStrings.Keys.TimeLife) ?? "";
            foreach (var d in dots)
            {
                var e = _rail.AddEvent(d.Words, "", d.Kind == LifeLineKind.Today, d.Kind == LifeLineKind.Fall);
                var dot = new LifeDot { Hit = e.Box, Mark = e.Dot, Words = e.Date, Dot = d };
                e.Box.AddToClassList("card-tap");
                TsTap.Hook(e.Box, () => Tap(dot), look: TsTap.Looks.None);
                _dots.Add(dot);
            }
            Root.Add(Life);
        }

        public void Tap(LifeDot dot)
        {
            if (_time == null || dot == null) return;
            _time.SetTime(_time.Rule.YearsId, LifeLineRowRule.TargetOf(_time.Rule, dot.Dot), TimeMover.Card);
        }

        private void AddFact(string label, string value)
        {
            if (label.Length == 0 && value.Length == 0) return;
            VisualElement cell;
            Label words, val;
            if (_box is TsList list)
            {
                var row = new TsListRow(label) { Bare = _variant == BuiltInBlocks.QuickFactsChips, Value = value, focusable = false };
                row.pickingMode = PickingMode.Ignore;
                list.Add(row);
                (cell, words, val) = (row, label.Length > 0 ? row.WordsPart : Hidden(), row.ValuePart ?? Hidden());
            }
            else
            {
                bool big = _variant == BuiltInBlocks.QuickFactsBigNumbers;
                cell = ((TsGrid)_box).Put(new VisualElement());
                var l = new TsText(label, "caption") { Quiet = !big };
                var v = new TsText(value, big ? "stat" : "heading");
                v.AddToClassList("card-facts__value");
                if (big) { cell.Add(v); cell.Add(l); } else { cell.Add(l); cell.Add(v); }
                (words, val) = (l, v);
            }
            words.style.display = label.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            val.style.display = value.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            _facts.Add((cell, words, val));
        }

        private static TsText Hidden() => new("") { style = { display = DisplayStyle.None } };

        public void Unbind()
        {
            _facts.Clear();
            _dots.Clear();
            _rail.ClearEvents();
            _box?.RemoveFromHierarchy();
            _box = null;
            Life.RemoveFromHierarchy();
            _time = null;
            if (_variantClass != null) Root.RemoveFromClassList(_variantClass);
            _variantClass = null;
        }
    }
}
