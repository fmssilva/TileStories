// The lede and paragraph elements: long text as kit TsText paragraphs.
// CardTextView wears TsText lede / body on the row's Size; Drop Cap On raises the first letter beside the first lines, the rest under it.
// Tone colours the words (the drop cap wears the family colour whatever the tone: an ornament); alignment is a class.
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class ProseElement : IElementComponent
    {
        public VisualElement Root { get; } = new();
        public CardTextView Text { get; }
        public string Kind { get; }

        private readonly NavTint _tint;
        private float _leading;
        private ElementRow _row;
        private ElementBindContext _context;

        public ProseElement(string kind)
        {
            Kind = kind;
            ElementStyle.Init(Root, kind);
            Text = new CardTextView("ts-el__paragraph", TsText.Block, TsText.Block + "--" + (kind == BuiltInElements.Lede ? "lede" : "body"));
            Root.Add(Text.Root);
            _tint = new NavTint(Root);
            Root.RegisterCallback<CustomStyleResolvedEvent>(_ =>
            {
                float leading = ElementStyle.LeadingOf(Root);
                if (leading == _leading) return;
                _leading = leading;
                if (_context != null) Show();
            });
        }

        public bool HasDropCap => Kind == BuiltInElements.Paragraph && _context != null &&
                                  _context.StyleOf(BuiltInElements.DropCapStyle, _row) == BuiltInElements.On;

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
            Text.Clear();
            Unpaint();
        }

        private void Show()
        {
            ElementStyle.Apply(Root, _row, _context);
            string words = new BlockFieldReader(null, _context.At).ItemText(_row.Data, BuiltInElements.TextField);
            Text.Leading = _leading;
            Text.Size = ElementStyle.SizeOf(_row, _context);
            Text.Bind(GlossaryMarkup.Paragraphs(words), _context.Block?.Glossary,
                HasDropCap ? CardTextView.FirstParagraph.DropCapFlow : CardTextView.FirstParagraph.Normal);
            Unpaint();
            if (HasDropCap) _tint.Ink(Text.DropCap, _context.FamilyToken);
            if (!ElementStyle.IsFamilyTone(_row, _context)) return;
            foreach (var paragraph in Text.Paragraphs) _tint.Ink(paragraph, _context.FamilyToken);
        }

        private void Unpaint()
        {
            _tint.Clear();
            Text.DropCap.style.color = StyleKeyword.Null;
            foreach (var label in Text.Root.Query<Label>().ToList()) label.style.color = StyleKeyword.Null;
        }
    }
}
