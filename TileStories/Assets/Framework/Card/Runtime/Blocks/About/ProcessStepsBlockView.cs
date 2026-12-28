// The process_steps block: how something was made, step by step.
// numbered: each step a TsBeside, its number a TsBadge count joined to the next by the beside's rail, then its title
// (TsText heading) and optional text (CardTextView). The card numbers the shown steps, so a left-out row leaves no gap.
using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class ProcessStepsBlockView : IBlockView
    {
        public sealed class Step
        {
            public TsBeside Row;
            public TsBadge Number;
            public TsText Title;
            public CardTextView Text;
        }

        public VisualElement Root { get; }
        public IReadOnlyList<Step> Steps => _steps.Shown;

        private readonly ElementPool<Step> _steps;
        private string _variantClass;

        public ProcessStepsBlockView()
        {
            Root = new VisualElement { name = "card-steps" };
            Root.AddToClassList("card-block");
            Root.AddToClassList("card-steps");
            _steps = new ElementPool<Step>(_ => NewStep(), step =>
            {
                step.Text.Clear();
                step.Row.RemoveFromHierarchy();
            });
        }

        public void Bind(BlockInstanceData instance, BlockBindContext context)
        {
            Unbind();
            _variantClass = "card-steps--" + context.Variant;
            Root.AddToClassList(_variantClass);
            var read = new BlockFieldReader(instance, context.At);
            var rowFields = BuiltInBlocks.ProcessSteps.Field(BuiltInBlocks.ProcessStepsItemsField).ItemFields;
            foreach (var item in read.Items(BuiltInBlocks.ProcessStepsItemsField))
            {
                if (!BlockFieldReader.ItemIsComplete(item, rowFields)) continue;
                var step = _steps.Take();
                step.Number.Words = _steps.Shown.Count.ToString();
                step.Title.Words = read.ItemText(item, BuiltInBlocks.ProcessStepsTitleField);
                var paragraphs = GlossaryMarkup.Paragraphs(read.ItemText(item, BuiltInBlocks.ProcessStepsTextField));
                step.Text.Bind(paragraphs, context.Glossary);
                step.Text.Root.style.display = paragraphs.Count > 0 ? DisplayStyle.Flex : DisplayStyle.None;
                Root.Add(step.Row);
            }
            var shown = _steps.Shown;
            for (int i = 0; i < shown.Count; i++) shown[i].Row.Rail = i < shown.Count - 1;
        }

        public void Unbind()
        {
            _steps.ReleaseAll();
            if (_variantClass != null) Root.RemoveFromClassList(_variantClass);
            _variantClass = null;
        }

        private static Step NewStep()
        {
            var step = new Step
            {
                Number = new TsBadge("1", "count"),
                Title = new TsText("", "heading"),
                Text = new CardTextView("card-steps__paragraph"),
            };
            step.Row = new TsBeside(step.Number) { Level = true };
            step.Row.AddToClassList("card-steps__step");
            step.Title.AddToClassList("card-steps__title");
            step.Row.Add(step.Title);
            step.Row.Add(step.Text.Root);
            return step;
        }
    }
}
