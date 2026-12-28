// The callout element: a highlighted box, eyebrow title and body text.
// A bar down its leading edge; the title is TsText eyebrow, the text TsText body on the row's Size. Tone is the box's:
// neutral (a quiet well), family / accent (bar and title in that colour), inverse (a dark plate); the words stay the page's ink (R12.6).
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class CalloutElement : IElementComponent
    {
        public VisualElement Root { get; } = new();
        public VisualElement Bar { get; }
        public TsText Title { get; }
        public CardTextView Text { get; }

        private readonly NavTint _tint;
        private float _leading;
        private ElementRow _row;
        private ElementBindContext _context;

        public CalloutElement()
        {
            ElementStyle.Init(Root, BuiltInElements.Callout);
            Bar = new VisualElement { name = "ts-el-callout-bar", pickingMode = PickingMode.Ignore };
            Bar.AddToClassList("ts-el-callout__bar");
            var column = new VisualElement { pickingMode = PickingMode.Ignore };
            column.AddToClassList("ts-el-callout__body");
            Title = new TsText("", "eyebrow") { name = "ts-el-callout-title", pickingMode = PickingMode.Ignore, Size = "s" };
            Title.AddToClassList("ts-el-callout__title");
            Text = new CardTextView("ts-el__paragraph", TsText.Block, TsText.Block + "--body");
            column.Add(Title);
            column.Add(Text.Root);
            Root.Add(Bar);
            Root.Add(column);
            _tint = new NavTint(Root);
            Root.RegisterCallback<CustomStyleResolvedEvent>(_ =>
            {
                float leading = ElementStyle.LeadingOf(Root);
                if (leading == _leading) return;
                _leading = leading;
                if (_context != null) Show();
            });
        }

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
            Title.Words = "";
            Unpaint();
        }

        private void Show()
        {
            ElementStyle.Apply(Root, _row, _context);
            var read = new BlockFieldReader(null, _context.At);
            string title = read.ItemText(_row.Data, BuiltInElements.CalloutTitleField);
            Title.Words = ElementStyle.Capitals(title, _context.Language);
            Title.style.display = title.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            Text.Leading = _leading;
            Text.Size = ElementStyle.SizeOf(_row, _context);
            Text.Bind(GlossaryMarkup.Paragraphs(read.ItemText(_row.Data, BuiltInElements.TextField)), _context.Block?.Glossary);
            Unpaint();
            if (!ElementStyle.IsFamilyTone(_row, _context)) return;
            _tint.Fill(Bar, _context.FamilyToken);
            _tint.Ink(Title, _context.FamilyToken);
        }

        private void Unpaint()
        {
            _tint.Clear();
            Bar.style.backgroundColor = StyleKeyword.Null;
            Title.style.color = StyleKeyword.Null;
        }
    }
}
