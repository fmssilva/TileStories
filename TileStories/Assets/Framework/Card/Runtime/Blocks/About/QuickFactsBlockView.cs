using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;
using TileStories.WallTime;

namespace TileStories.Card
{
    // The quick_facts block (_3.1 Tier 1): short label + value pairs ("Built" 1147), in four looks -- rows (default, DC-306: one fact a
    // line, the label at the start, the value at the end, a hairline under each), chips (pills that wrap), grid_hairline (two columns
    // split by thin lines), big_numbers (the value large, the label under it). A row with neither text is left out; a row with only one
    // of them shows that one. Show Category puts the point's category first. Under the facts, Its Life Line (DC-307): «Its life» and a
    // rail with the place's built, lost and today (LifeLineRowRule); a dot's tap takes the wall to that year (TimeMover.Card). Only
    // classes here.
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
        // The shown facts, in order
        public IReadOnlyList<(VisualElement Cell, Label Label, Label Value)> Facts => _facts.Shown;
        // The life line row (hidden when the block or the place has none) and its shown dots, in order
        public VisualElement Life { get; }
        public IReadOnlyList<LifeDot> LifeDots => _dots.Shown;

        private readonly ElementPool<(VisualElement Cell, Label Label, Label Value)> _facts;
        private readonly ElementPool<LifeDot> _dots;
        private readonly TsText _lifeLabel;
        private readonly VisualElement _rail;
        private string _variantClass;
        private TimeState _time;

        public QuickFactsBlockView()
        {
            Root = new VisualElement { name = "card-quick-facts" };
            Root.AddToClassList("card-block");
            Root.AddToClassList("card-facts");
            _facts = new ElementPool<(VisualElement Cell, Label Label, Label Value)>(_ => NewFact(), fact => fact.Cell.RemoveFromHierarchy());
            Life = new VisualElement { name = "card-facts-life" };
            Life.AddToClassList("card-facts__life");
            _lifeLabel = new TsText("", "eyebrow") { Caps = true };
            _lifeLabel.AddToClassList("card-facts__life-label");
            _rail = new VisualElement();
            _rail.AddToClassList("card-facts__rail");
            // - the rail's line, centred on the dots (a band as tall as a dot's touch target)
            var band = new VisualElement { pickingMode = PickingMode.Ignore };
            band.AddToClassList("card-facts__rail-band");
            var line = new VisualElement { pickingMode = PickingMode.Ignore };
            line.AddToClassList("card-facts__rail-line");
            band.Add(line);
            _rail.Add(band);
            Life.Add(_lifeLabel);
            Life.Add(_rail);
            _dots = new ElementPool<LifeDot>(_ => NewDot(), dot => dot.Hit.RemoveFromHierarchy());
        }

        public void Bind(BlockInstanceData instance, BlockBindContext context)
        {
            Unbind();
            _variantClass = "card-facts--" + context.Variant;
            Root.AddToClassList(_variantClass);
            var read = new BlockFieldReader(instance, context.At);
            // - Show Category: the point's category first (the header names none since P4.4a), by its name in the card's language
            string category = read.Value(BuiltInBlocks.QuickFactsCategoryField);
            if (category == BuiltInBlocks.QuickFactsCategoryOnly || category == BuiltInBlocks.QuickFactsCategoryAndLevel)
                AddFact(context.Strings?.Get(CardStrings.Keys.FactsCategory) ?? "",
                    PoiSubtitle.Of(context.Poi, context.Taxonomy, category == BuiltInBlocks.QuickFactsCategoryAndLevel, context.Language));
            foreach (var item in read.Items(BuiltInBlocks.QuickFactsItemsField))
                AddFact(read.ItemText(item, BuiltInBlocks.QuickFactsLabelField), read.ItemText(item, BuiltInBlocks.QuickFactsValueField));
            BindLife(read, context);
        }

        // Its life line: shown by the block's field (else the Block Library's default) when the place has a life to draw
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
                var dot = _dots.Take();
                dot.Dot = d;
                dot.Words.text = d.Words;
                dot.Mark.EnableInClassList("card-facts__dot--built", d.Kind == LifeLineKind.Built);
                dot.Mark.EnableInClassList("card-facts__dot--fall", d.Kind == LifeLineKind.Fall);
                dot.Mark.EnableInClassList("card-facts__dot--today", d.Kind == LifeLineKind.Today);
                _rail.Add(dot.Hit);
            }
            Root.Add(Life);
        }

        // A dot's tap: the wall goes to its year
        public void Tap(LifeDot dot)
        {
            if (_time == null || dot == null) return;
            _time.SetTime(_time.Rule.YearsId, LifeLineRowRule.TargetOf(_time.Rule, dot.Dot), TimeMover.Card);
        }

        // One fact: a row with neither text is left out, one with only one of them shows that one
        private void AddFact(string label, string value)
        {
            if (label.Length == 0 && value.Length == 0) return;
            var fact = _facts.Take();
            fact.Cell.EnableInClassList("card-facts__cell--first", _facts.Shown.Count == 1);
            fact.Label.text = label;
            fact.Label.style.display = label.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            fact.Value.text = value;
            fact.Value.style.display = value.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            Root.Add(fact.Cell);
        }

        public void Unbind()
        {
            _facts.ReleaseAll();
            _dots.ReleaseAll();
            Life.RemoveFromHierarchy();
            _time = null;
            if (_variantClass != null) Root.RemoveFromClassList(_variantClass);
            _variantClass = null;
        }

        // One fact's cell: its label and value
        private static (VisualElement Cell, Label Label, Label Value) NewFact()
        {
            var cell = new VisualElement();
            cell.AddToClassList("card-facts__cell");
            var value = new Label();
            value.AddToClassList("card-facts__value");
            var label = new Label();
            label.AddToClassList("card-facts__label");
            // - the look's USS orders them (chips read "label value", big numbers "value over label")
            cell.Add(label);
            cell.Add(value);
            return (cell, label, value);
        }

        // One dot of the life line: its mark over its words, the whole a touch target, its tap wired once
        private LifeDot NewDot()
        {
            var dot = new LifeDot { Hit = new VisualElement(), Mark = new VisualElement { pickingMode = PickingMode.Ignore }, Words = new Label { pickingMode = PickingMode.Ignore } };
            dot.Hit.AddToClassList("card-facts__dot-hit");
            dot.Hit.AddToClassList("card-tap");
            dot.Mark.AddToClassList("card-facts__dot");
            dot.Words.AddToClassList("card-facts__dot-words");
            var markBox = new VisualElement { pickingMode = PickingMode.Ignore };
            markBox.AddToClassList("card-facts__dot-box");
            markBox.Add(dot.Mark);
            dot.Hit.Add(markBox);
            dot.Hit.Add(dot.Words);
            dot.Hit.AddManipulator(new Clickable(() => Tap(dot)));
            return dot;
        }
    }
}
