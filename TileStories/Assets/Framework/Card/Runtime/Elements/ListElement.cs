// The list element: one item per line, a bullet or number first.
// The words and numbers are kit TsText body on the row's Size; tone colours the words and the markers; alignment is a class.
// The rows come from an ElementPool (made once per place).
using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class ListElement : IElementComponent
    {
        public VisualElement Root { get; } = new();
        public IReadOnlyList<(VisualElement Row, VisualElement Bullet, TsText Number, TsText Words)> Items => _items.Shown;

        private readonly ElementPool<(VisualElement Row, VisualElement Bullet, TsText Number, TsText Words)> _items;
        private readonly NavTint _tint;
        private float _leading;
        private ElementRow _row;
        private ElementBindContext _context;

        public ListElement()
        {
            ElementStyle.Init(Root, BuiltInElements.List);
            _items = new ElementPool<(VisualElement Row, VisualElement Bullet, TsText Number, TsText Words)>(_ => NewItem(), item =>
            {
                item.Words.style.color = StyleKeyword.Null;
                item.Number.style.color = StyleKeyword.Null;
                item.Bullet.style.backgroundColor = StyleKeyword.Null;
                item.Row.RemoveFromHierarchy();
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

        private void Show()
        {
            ElementStyle.Apply(Root, _row, _context);
            string size = ElementStyle.SizeOf(_row, _context);
            _tint.Clear();
            _items.ReleaseAll();
            bool family = ElementStyle.IsFamilyTone(_row, _context);
            var glossary = _context.Block?.Glossary;
            var lines = ItemsOf(new BlockFieldReader(null, _context.At).ItemText(_row.Data, BuiltInElements.TextField));
            for (int i = 0; i < lines.Count; i++)
            {
                var item = _items.Take();
                item.Bullet.style.display = Numbered ? DisplayStyle.None : DisplayStyle.Flex;
                item.Number.style.display = Numbered ? DisplayStyle.Flex : DisplayStyle.None;
                item.Number.Size = size;
                item.Words.Size = size;
                item.Number.Words = (i + 1).ToString(System.Globalization.CultureInfo.InvariantCulture) + ".";
                string words = GlossaryMarkup.ToRichText(GlossaryMarkup.Parse(lines[i]), t => glossary != null && glossary.Knows(t));
                item.Words.Words = ElementStyle.WithLeading(words, _leading);
                Root.Add(item.Row);
                if (!family) continue;
                _tint.Ink(item.Words, _context.FamilyToken);
                _tint.Ink(item.Number, _context.FamilyToken);
                _tint.Fill(item.Bullet, _context.FamilyToken);
            }
        }

        private static (VisualElement, VisualElement, TsText, TsText) NewItem()
        {
            var row = new VisualElement { pickingMode = PickingMode.Ignore };
            row.AddToClassList("ts-el-list__item");
            var bullet = new VisualElement { pickingMode = PickingMode.Ignore };
            bullet.AddToClassList("ts-el-list__bullet");
            var number = new TsText("", "body") { pickingMode = PickingMode.Ignore, Weight = "bold" };
            number.AddToClassList("ts-el-list__number");
            var words = new TsText("", "body") { enableRichText = true, pickingMode = PickingMode.Ignore };
            words.AddToClassList("ts-el-list__words");
            row.Add(bullet);
            row.Add(number);
            row.Add(words);
            return (row, bullet, number, words);
        }
    }
}
