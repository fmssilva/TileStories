using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // A list row: a leading icon, words, a line and a trailing part.
    // A list row (the Lab's components/lists.js "row"): a leading icon (or a picture: Picture), its words and a line under them, and a trailing part the host
    // gives (a switch, a value, a chevron); 56 pt (72 with a line), a divider under it. Settings and You are lists of these.
    // States: pressed (a press, or ShowPressed), focus, chosen (the visitor's pick: the family's wash and its edge); Playful wears them as a hand box.
    [UxmlElement]
    public partial class TsListRow : VisualElement
    {
        public const string Block = "ts-row";

        private readonly VisualElement _text = new() { name = "text", pickingMode = PickingMode.Ignore };
        private readonly Label _words = new() { name = "words", pickingMode = PickingMode.Ignore };
        private Label _line;
        private TsIcon _icon;
        private VisualElement _picture;
        private VisualElement _trailing;

        public TsListRow() : this("") { }

        public TsListRow(string words, string line = "", string icon = "")
        {
            AddToClassList(Block);
            focusable = true;
            TsParts.AddFrameAndRing(this);
            this.AddManipulator(new Clickable(() => Tapped?.Invoke()));
            _text.AddToClassList(Block + "__text");
            _words.AddToClassList(Block + "__words");
            _text.Add(_words);
            Add(_text);
            Words = words;
            Line = line;
            Icon = icon;
        }

        public event Action Tapped;

        [UxmlAttribute] public bool Chosen { get => ClassListContains(Block + "--chosen"); set => EnableInClassList(Block + "--chosen", value); }
        [UxmlAttribute] public bool ShowPressed { get => ClassListContains(TsParts.PressedClass); set => EnableInClassList(TsParts.PressedClass, value); }
        [UxmlAttribute] public bool ShowFocus { get => ClassListContains(TsParts.FocusClass); set => EnableInClassList(TsParts.FocusClass, value); }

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

        // A picture at the row's start (the path's list: each page's picture, MD-540), in place of the icon; null removes it
        public UnityEngine.Texture2D Picture
        {
            get => _picture?.style.backgroundImage.value.texture;
            set
            {
                if (value == null) { _picture?.RemoveFromHierarchy(); _picture = null; return; }
                if (_picture == null) { _picture = new VisualElement { name = "picture", pickingMode = PickingMode.Ignore }; _picture.AddToClassList(Block + "__pic"); Insert(0, _picture); }
                _picture.style.backgroundImage = new StyleBackground(value);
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
