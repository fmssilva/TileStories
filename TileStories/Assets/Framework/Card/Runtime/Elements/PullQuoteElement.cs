// The pull quote element: mark, quoted words, who said it.
// The words are TsText quote on the row's Size, the attribution a TsText caption; tone colours the mark and the bar, the words stay ink.
// Centred by default; the mark asks the Quote icon by function.
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class PullQuoteElement : IElementComponent
    {
        public VisualElement Root { get; } = new();
        public TsIcon Mark { get; }
        public CardTextView Quote { get; }
        public TsText Attribution { get; }
        public TsDivider Bar { get; }

        private readonly NavTint _tint;
        private float _leading;
        private ElementRow _row;
        private ElementBindContext _context;

        public PullQuoteElement()
        {
            ElementStyle.Init(Root, BuiltInElements.PullQuote);
            Mark = CardIconKeys.Glyph(TsIcons.Quote);
            Mark.name = "ts-el-quote-mark";
            Mark.AddToClassList("ts-el-pull-quote__mark");
            Quote = new CardTextView("ts-el__paragraph", TsText.Block, TsText.Block + "--quote");
            Quote.Root.AddToClassList("ts-el-pull-quote__words");
            Quote.Root.AddToClassList(ElementStyle.DisplayClass);
            Attribution = new TsText("", "caption") { name = "ts-el-quote-attribution", pickingMode = PickingMode.Ignore };
            Attribution.AddToClassList("ts-el-pull-quote__attribution");
            Bar = new TsDivider(TsDivider.Track) { name = "ts-el-quote-bar", Strong = true, pickingMode = PickingMode.Ignore };
            Bar.AddToClassList("ts-el-pull-quote__bar");
            Root.Add(Mark);
            Root.Add(Quote.Root);
            Root.Add(Attribution);
            Root.Add(Bar);
            _tint = new NavTint(Root);
            Root.RegisterCallback<CustomStyleResolvedEvent>(_ =>
            {
                float leading = ElementStyle.LeadingOf(Root);
                if (leading == _leading) return;
                _leading = leading;
                if (_context != null) Show();
            });
        }

        public static string BarInkOf(string tone, string familyToken) => tone == BuiltInElements.ToneFamily ? familyToken : TsTones.Bar(tone);

        public void Bind(ElementRow row, ElementBindContext context)
        {
            _row = row;
            _context = context;
            Show();
        }

        public void Unbind()
        {
            _row = default;
            _context = null;
            Quote.Clear();
            Attribution.Words = "";
            Unpaint();
        }

        private void Show()
        {
            ElementStyle.Apply(Root, _row, _context);
            var read = new BlockFieldReader(null, _context.At);
            Quote.Leading = _leading;
            Quote.Size = ElementStyle.SizeOf(_row, _context);
            Quote.Bind(GlossaryMarkup.Paragraphs(read.ItemText(_row.Data, BuiltInElements.TextField)), _context.Block?.Glossary);
            Attribution.Words = read.ItemText(_row.Data, BuiltInElements.AttributionField);
            Attribution.style.display = Attribution.Words.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            Bar.Ink = BarInkOf(_context.StyleOf(BuiltInElements.ToneStyle, _row), _context.FamilyToken);
            Unpaint();
            if (ElementStyle.IsFamilyTone(_row, _context)) _tint.Ink(Mark, _context.FamilyToken);
        }

        private void Unpaint()
        {
            _tint.Clear();
            Mark.style.color = StyleKeyword.Null;
        }
    }
}
