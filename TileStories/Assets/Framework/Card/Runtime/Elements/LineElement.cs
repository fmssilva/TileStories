// The title, eyebrow and heading elements: one kit TsText run.
// Its role on the row's Size; title and heading speak in the display face, the eyebrow in capitals for the visitor's language.
// Tone colours the words (Family is painted by name); alignment is a class (Components.uss).
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class LineElement : IElementComponent
    {
        public VisualElement Root { get; } = new();
        public TsText Text { get; }
        public string Kind { get; }

        private readonly NavTint _tint;
        private float _leading;
        private ElementRow _row;
        private ElementBindContext _context;

        public LineElement(string kind)
        {
            Kind = kind;
            ElementStyle.Init(Root, kind);
            Text = new TsText("", RoleOf(kind)) { name = "ts-el-text", enableRichText = true, pickingMode = PickingMode.Ignore };
            Text.AddToClassList("ts-el__text");
            if (kind == BuiltInElements.Title) Text.Weight = "bold";
            if (kind != BuiltInElements.Eyebrow) Text.AddToClassList(ElementStyle.DisplayClass);
            Root.Add(Text);
            _tint = new NavTint(Root);
            Root.RegisterCallback<CustomStyleResolvedEvent>(_ =>
            {
                float leading = ElementStyle.LeadingOf(Root);
                if (leading == _leading) return;
                _leading = leading;
                if (_context != null) Show();
            });
        }

        public static string RoleOf(string kind) =>
            kind == BuiltInElements.Eyebrow ? "eyebrow" : kind == BuiltInElements.Heading ? "heading" : "title";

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
            Text.Words = "";
            _tint.Clear();
            Text.style.color = StyleKeyword.Null;
        }

        private void Show()
        {
            ElementStyle.Apply(Root, _row, _context);
            Text.Size = ElementStyle.SizeOf(_row, _context);
            string words = new BlockFieldReader(null, _context.At).ItemText(_row.Data, BuiltInElements.TextField);
            if (Kind == BuiltInElements.Eyebrow) words = ElementStyle.Capitals(words, _context.Language);
            Text.Words = ElementStyle.WithLeading(words, _leading);
            _tint.Clear();
            Text.style.color = StyleKeyword.Null;
            if (ElementStyle.IsFamilyTone(_row, _context)) _tint.Ink(Text, _context.FamilyToken);
        }
    }
}
