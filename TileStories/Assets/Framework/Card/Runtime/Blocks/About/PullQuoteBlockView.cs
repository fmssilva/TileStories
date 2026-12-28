// The pull_quote block: a quotation set apart, with who said it.
// serif: the quote in the title size beside the kit's bar; minimal: the body size, author and source on one line.
// All kit parts (TsBeside for the bar and the minimal line, TsDivider, TsText); the quote is a CardTextView, kit italic.
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class PullQuoteBlockView : IBlockView
    {
        public VisualElement Root { get; }
        public CardTextView Quote { get; private set; }
        public VisualElement Attribution { get; }
        public TsText Author { get; }
        public TsText Source { get; }

        private readonly TsBeside _beside, _line = new();
        private readonly CardTextView _serif;
        private readonly CardTextView _minimal;
        private string _variantClass;

        public PullQuoteBlockView()
        {
            Root = new VisualElement { name = "card-pull-quote" };
            Root.AddToClassList("card-block");
            Root.AddToClassList("card-quote");
            _serif = new CardTextView("card-quote__paragraph", TsText.Block, TsText.Block + "--title", TsText.Block + "--italic", TsText.Block + "--weight-regular");
            _minimal = new CardTextView("card-quote__paragraph", TsText.Block, TsText.Block + "--body", TsText.Block + "--italic");
            _beside = new TsBeside(new TsDivider(TsDivider.Track, true));
            Root.Add(_beside);
            Author = new TsText("", "caption") { Weight = "bold" };
            Author.AddToClassList("card-quote__author");
            Source = new TsText("", "caption") { Quiet = true };
            Source.AddToClassList("card-quote__source");
            Attribution = new VisualElement();
            Attribution.AddToClassList("card-quote__attribution");
            Attribution.Add(Author);
            Attribution.Add(Source);
            Quote = _serif;
        }

        public void Bind(BlockInstanceData instance, BlockBindContext context)
        {
            Unbind();
            _variantClass = "card-quote--" + context.Variant;
            Root.AddToClassList(_variantClass);
            bool serif = context.Variant != BuiltInBlocks.PullQuoteMinimal;
            Quote = serif ? _serif : _minimal;
            if (serif) { Attribution.Add(Author); Attribution.Add(Source); }
            else { _line.Mark = Author; _line.Add(Source); Attribution.Add(_line); }
            if (serif) { _beside.Add(Quote.Root); _beside.Add(Attribution); Root.Add(_beside); }
            else { Root.Add(Quote.Root); Root.Add(Attribution); }
            var read = new BlockFieldReader(instance, context.At);
            Quote.Bind(GlossaryMarkup.Paragraphs(read.Text(BuiltInBlocks.PullQuoteTextField)), context.Glossary);
            Show(Author, read.Text(BuiltInBlocks.PullQuoteAuthorField));
            Show(Source, read.Text(BuiltInBlocks.PullQuoteSourceField));
            Attribution.style.display = Author.text.Length > 0 || Source.text.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
        }

        public void Unbind()
        {
            _serif.Clear();
            _minimal.Clear();
            _serif.Root.RemoveFromHierarchy();
            _minimal.Root.RemoveFromHierarchy();
            Attribution.RemoveFromHierarchy();
            _beside.RemoveFromHierarchy();
            _line.RemoveFromHierarchy();
            if (_variantClass != null) Root.RemoveFromClassList(_variantClass);
            _variantClass = null;
        }

        private static void Show(TsText text, string words)
        {
            text.Words = words;
            text.style.display = words.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}
