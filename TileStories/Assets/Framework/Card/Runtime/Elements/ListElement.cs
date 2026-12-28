// The list element: a kit TsList reading list, one point per line.
// Its Marker (bullet or number) is the row's List option; the points' words step with the row's Size; tone colours the words and,
// through the point's Ink, the bullets. The points come from an ElementPool (made once per place).
using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class ListElement : IElementComponent
    {
        public VisualElement Root { get; } = new();
        public TsList List { get; } = new() { name = "ts-el-list-points", pickingMode = PickingMode.Ignore };
        public IReadOnlyList<TsListPoint> Items => _items.Shown;

        private readonly ElementPool<TsListPoint> _items;
        private readonly NavTint _tint;
        private float _leading;
        private ElementRow _row;
        private ElementBindContext _context;

        public ListElement()
        {
            ElementStyle.Init(Root, BuiltInElements.List);
            Root.Add(List);
            _items = new ElementPool<TsListPoint>(_ => NewItem(), item =>
            {
                item.Words.style.color = StyleKeyword.Null;
                item.Number.style.color = StyleKeyword.Null;
                item.Ink = null;
                item.RemoveFromHierarchy();
            });
            _tint = new NavTint(Root);
            Root.RegisterCallback<CustomStyleResolvedEvent>(_ =>
            {
                float leading = ElementStyle.LeadingOf(Root);
                if (leading == _leading) return;
                _leading = leading;
                if (_context != null) Show();
            });
        }

        public bool Numbered => _context != null && _context.StyleOf(BuiltInElements.ListStyle, _row) == BuiltInElements.ListNumbers;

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
            _tint.Clear();
            _items.ReleaseAll();
        }

        public static List<string> ItemsOf(string text)
        {
            var items = new List<string>();
            if (string.IsNullOrEmpty(text)) return items;
            foreach (string line in text.Replace("\r\n", "\n").Split('\n'))
                if (line.Trim().Length > 0) items.Add(line.Trim());
            return items;
        }

        public static string InkOf(string tone, string familyToken) => tone == BuiltInElements.ToneFamily ? familyToken : TsTones.Ink(tone);

        private void Show()
        {
            ElementStyle.Apply(Root, _row, _context);
            _tint.Clear();
            _items.ReleaseAll();
            List.Marker = Numbered ? "number" : "bullet";
            string size = ElementStyle.SizeOf(_row, _context);
            bool family = ElementStyle.IsFamilyTone(_row, _context);
            string ink = InkOf(_context.StyleOf(BuiltInElements.ToneStyle, _row), _context.FamilyToken);
            var glossary = _context.Block?.Glossary;
            var lines = ItemsOf(new BlockFieldReader(null, _context.At).ItemText(_row.Data, BuiltInElements.TextField));
            for (int i = 0; i < lines.Count; i++)
            {
                var item = _items.Take();
                item.Size = size;
                item.Ink = ink;
                string words = GlossaryMarkup.ToRichText(GlossaryMarkup.Parse(lines[i]), t => glossary != null && glossary.Knows(t));
                item.Show(i + 1, ElementStyle.WithLeading(words, _leading));
                List.Add(item);
                if (!family) continue;
                _tint.Ink(item.Words, _context.FamilyToken);
                _tint.Ink(item.Number, _context.FamilyToken);
            }
        }

        private static TsListPoint NewItem()
        {
            var item = new TsListPoint();
            item.Words.AddToClassList("ts-el-list__words");
            item.Number.AddToClassList("ts-el-list__number");
            return item;
        }
    }
}
