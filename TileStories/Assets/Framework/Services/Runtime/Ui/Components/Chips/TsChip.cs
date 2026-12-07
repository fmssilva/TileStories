using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Chip: a filter or a suggestion, with an icon, dot or value.
    // The Chip (the Lab's components/chips.js "chip"): a filter (on or off, a check when on) or a suggestion, with an icon or a dot, a
    // value after its words, over a picture. Premium: a tinted pill; Playful: its hand-drawn frame (chip-up / chip-on-up, Chips.uss).
    [UxmlElement]
    public partial class TsChip : Button
    {
        public const string Block = "ts-chip";
        public static readonly string[] Kinds = { "filter", "suggestion" };

        private readonly Label _words = new() { name = "words", pickingMode = PickingMode.Ignore };
        private readonly TsIcon _check = new("check") { name = "check" };
        private TsIcon _icon;
        private VisualElement _dot;
        private Label _value;
        private string _kind = "filter";

        public TsChip() : this("") { }

        public TsChip(string words, string kind = "filter", bool on = false, Action clicked = null) : base(clicked)
        {
            // - Unity's own button look (its hover, press and disabled grounds) would outrank the kit's one-class rules
            RemoveFromClassList(ussClassName);
            AddToClassList(Block);
            TsParts.AddFrameAndRing(this);
            TsParts.Volume(this);
            _check.AddToClassList(Block + "__check");
            Add(_check);
            _words.AddToClassList(Block + "__words");
            Add(_words);
            Words = words;
            Kind = kind;
            On = on;
        }

        [UxmlAttribute] public string Words { get => _words.text; set => _words.text = value ?? ""; }
        [UxmlAttribute] public string Kind { get => _kind; set { _kind = Array.IndexOf(Kinds, value) >= 0 ? value : "filter"; TsParts.Modifier(this, Block, Kinds, _kind); } }
        [UxmlAttribute] public bool On { get => ClassListContains(Block + "--on"); set => EnableInClassList(Block + "--on", value); }
        [UxmlAttribute] public bool OverMedia { get => ClassListContains(Block + "--over-media"); set => EnableInClassList(Block + "--over-media", value); }

        // The icon before the words (a UiIcons key), "" for none
        [UxmlAttribute]
        public string Icon
        {
            get => _icon?.Key ?? "";
            set
            {
                if (string.IsNullOrEmpty(value)) { _icon?.RemoveFromHierarchy(); _icon = null; return; }
                _icon ??= new TsIcon();
                _icon.Key = value;
                Insert(IndexOf(_words), _icon);
            }
        }

        // A coloured dot before the words (a family's colour token, e.g. --ts-family-stories), "" for none
        public void Dot(bool shown, string familyClass = "")
        {
            if (!shown) { _dot?.RemoveFromHierarchy(); _dot = null; return; }
            if (_dot == null) { _dot = new VisualElement { pickingMode = PickingMode.Ignore }; _dot.AddToClassList(Block + "__dot"); }
            if (familyClass != "") _dot.AddToClassList(familyClass);
            Insert(IndexOf(_words), _dot);
        }

        // Its value after the words ("1x"), "" for none
        [UxmlAttribute]
        public string Value
        {
            get => _value?.text ?? "";
            set
            {
                if (string.IsNullOrEmpty(value)) { _value?.RemoveFromHierarchy(); _value = null; return; }
                if (_value == null) { _value = new Label { pickingMode = PickingMode.Ignore }; _value.AddToClassList(Block + "__value"); Add(_value); }
                _value.text = value;
            }
        }

        public bool ShowPressed { get => ClassListContains(TsParts.PressedClass); set => EnableInClassList(TsParts.PressedClass, value); }
        public bool ShowFocus { get => ClassListContains(TsParts.FocusClass); set => EnableInClassList(TsParts.FocusClass, value); }
    }
}
