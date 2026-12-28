// The callout element: a kit TsPanel box, a bar beside its words.
// TsBeside holds a TsDivider bar down its leading edge, a TsText eyebrow title and the text as TsText body on the row's Size.
// Tone picks the panel and the bar's ink: neutral a well, family / accent a solid panel with that bar, inverse the ink panel with no bar.
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class CalloutElement : IElementComponent
    {
        public VisualElement Root { get; } = new();
        public TsPanel Panel { get; } = new("well") { name = "ts-el-callout-panel", pickingMode = PickingMode.Ignore };
        public TsDivider Bar { get; } = new(TsDivider.Track, true) { name = "ts-el-callout-bar", Strong = true, pickingMode = PickingMode.Ignore };
        public TsBeside Beside { get; }
        public TsText Title { get; }
        public CardTextView Text { get; }

        private readonly NavTint _tint;
        private float _leading;
        private ElementRow _row;
        private ElementBindContext _context;

        public CalloutElement()
        {
            ElementStyle.Init(Root, BuiltInElements.Callout);
            Beside = new TsBeside(Bar) { name = "ts-el-callout-beside", pickingMode = PickingMode.Ignore };
            Title = new TsText("", "eyebrow") { name = "ts-el-callout-title", pickingMode = PickingMode.Ignore, Size = "s" };
            Title.AddToClassList("ts-el-callout__title");
            Text = new CardTextView("ts-el__paragraph", TsText.Block, TsText.Block + "--body");
            Beside.Add(Title);
            Beside.Add(Text.Root);
            Panel.Add(Beside);
            Root.Add(Panel);
            _tint = new NavTint(Root);
            Root.RegisterCallback<CustomStyleResolvedEvent>(_ =>
            {
                float leading = ElementStyle.LeadingOf(Root);
                if (leading == _leading) return;
                _leading = leading;
                if (_context != null) Show();
            });
        }

        public static string KindOf(string tone) =>
            tone == BuiltInElements.ToneNeutral ? "well" : tone == BuiltInElements.ToneInverse ? "ink" : "solid";

        public static string BarInkOf(string tone, string familyToken) =>
            tone == BuiltInElements.ToneFamily ? familyToken : TsTones.Bar(tone == BuiltInElements.ToneInverse ? TsTones.Neutral : tone);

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
            string tone = _context.StyleOf(BuiltInElements.ToneStyle, _row);
            Panel.Kind = KindOf(tone);
            Bar.Ink = BarInkOf(tone, _context.FamilyToken);
            Bar.style.display = tone == BuiltInElements.ToneInverse ? DisplayStyle.None : DisplayStyle.Flex;
            var read = new BlockFieldReader(null, _context.At);
            string title = read.ItemText(_row.Data, BuiltInElements.CalloutTitleField);
            Title.Words = ElementStyle.Capitals(title, _context.Language);
            Title.style.display = title.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            Text.Leading = _leading;
            Text.Size = ElementStyle.SizeOf(_row, _context);
            Text.Bind(GlossaryMarkup.Paragraphs(read.ItemText(_row.Data, BuiltInElements.TextField)), _context.Block?.Glossary);
            Unpaint();
            if (ElementStyle.IsFamilyTone(_row, _context)) _tint.Ink(Title, _context.FamilyToken);
        }

        private void Unpaint()
        {
            _tint.Clear();
            Title.style.color = StyleKeyword.Null;
        }
    }
}
