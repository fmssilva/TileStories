using UnityEngine.UIElements;

namespace TileStories.Services
{
    // A list row: a leading icon, words, a line and a trailing part.
    // A list row (the Lab's components/lists.js "row"): a leading icon, its words and a line under them, and a trailing part the host
    // gives (a switch, a value, a chevron); 56 pt (72 with a line), a divider under it. Settings and You are lists of these.
    [UxmlElement]
    public partial class TsListRow : VisualElement
    {
        public const string Block = "ts-row";

        private readonly VisualElement _text = new() { name = "text", pickingMode = PickingMode.Ignore };
        private readonly Label _words = new() { name = "words", pickingMode = PickingMode.Ignore };
        private Label _line;
        private TsIcon _icon;
        private VisualElement _trailing;

        public TsListRow() : this("") { }

        public TsListRow(string words, string line = "", string icon = "")
        {
            AddToClassList(Block);
            _text.AddToClassList(Block + "__text");
            _words.AddToClassList(Block + "__words");
            _text.Add(_words);
            Add(_text);
            Words = words;
            Line = line;
            Icon = icon;
        }

        [UxmlAttribute] public string Words { get => _words.text; set => _words.text = value ?? ""; }

        [UxmlAttribute]
        public string Line
        {
            get => _line?.text ?? "";
            set
            {
                if (string.IsNullOrEmpty(value)) { _line?.RemoveFromHierarchy(); _line = null; EnableInClassList(Block + "--two", false); return; }
                if (_line == null) { _line = new Label { pickingMode = PickingMode.Ignore }; _line.AddToClassList(Block + "__line"); _text.Add(_line); }
                _line.text = value;
                EnableInClassList(Block + "--two", true);
            }
        }

        [UxmlAttribute]
        public string Icon
        {
            get => _icon?.Key ?? "";
            set
            {
                if (string.IsNullOrEmpty(value)) { _icon?.RemoveFromHierarchy(); _icon = null; return; }
                if (_icon == null) { _icon = new TsIcon(); _icon.AddToClassList(Block + "__icon"); Insert(0, _icon); }
                _icon.Key = value;
            }
        }

        // The part at the row's end (a switch, a chip, a value); null removes it
        public VisualElement Trailing
        {
            get => _trailing;
            set
            {
                _trailing?.RemoveFromHierarchy();
                _trailing = value;
                if (value != null) { value.AddToClassList(Block + "__end"); Add(value); }
            }
        }
    }
}
