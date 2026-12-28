// The rich_text block: the body's paragraphs with glossary words (CardTextView).
// Four looks: plain; drop_cap (a raised initial); lede (a larger first paragraph); sections (an introduction, then each
// Sections item as a kit heading over its own paragraphs).
using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class RichTextBlockView : IBlockView
    {
        public VisualElement Root { get; }
        public CardTextView Body { get; }
        public IReadOnlyList<(VisualElement Box, TsText Heading, CardTextView Text)> Sections => _sections.Shown;

        private readonly VisualElement _sectionsRoot;
        private readonly ElementPool<(VisualElement Box, TsText Heading, CardTextView Text)> _sections = new(_ => NewSection(), section =>
        {
            section.Text.Clear();
            section.Box.RemoveFromHierarchy();
        });

        public RichTextBlockView()
        {
            Root = new VisualElement { name = "card-rich-text" };
            Root.AddToClassList("card-block");
            Root.AddToClassList("card-rich");
            Body = new CardTextView("card-rich__paragraph");
            Root.Add(Body.Root);
            _sectionsRoot = new VisualElement();
            _sectionsRoot.AddToClassList("card-rich__sections");
            Root.Add(_sectionsRoot);
        }

        public void Bind(BlockInstanceData instance, BlockBindContext context)
        {
            var read = new BlockFieldReader(instance, context.At);
            string variant = context.Variant;
            var first = variant == BuiltInBlocks.RichTextDropCap ? CardTextView.FirstParagraph.DropCap
                : variant == BuiltInBlocks.RichTextLede ? CardTextView.FirstParagraph.Lede
                : CardTextView.FirstParagraph.Normal;
            Body.Bind(GlossaryMarkup.Paragraphs(read.Text(BuiltInBlocks.RichTextBodyField)), context.Glossary, first);

            _sections.ReleaseAll();
            if (variant != BuiltInBlocks.RichTextSections) return;
            var items = read.Items(BuiltInBlocks.RichTextSectionsField);
            foreach (var item in items)
            {
                string heading = read.ItemText(item, BuiltInBlocks.RichTextSectionTitleField);
                var paragraphs = GlossaryMarkup.Paragraphs(read.ItemText(item, BuiltInBlocks.RichTextSectionBodyField));
                if (heading.Length == 0 && paragraphs.Count == 0) continue;
                var section = _sections.Take();
                section.Heading.Words = heading;
                section.Heading.style.display = heading.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
                section.Text.Bind(paragraphs, context.Glossary);
                _sectionsRoot.Add(section.Box);
            }
        }

        public void Unbind()
        {
            Body.Clear();
            _sections.ReleaseAll();
        }

        private static (VisualElement Box, TsText Heading, CardTextView Text) NewSection()
        {
            var box = new VisualElement();
            box.AddToClassList("card-rich__section");
            var heading = new TsText("", "heading");
            heading.AddToClassList("card-rich__heading");
            var text = new CardTextView("card-rich__paragraph");
            box.Add(heading);
            box.Add(text.Root);
            return (box, heading, text);
        }
    }
}
