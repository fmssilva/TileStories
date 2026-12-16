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
        private readonly TsText _words = new("", "label") { UnityBox = true, name = "words", pickingMode = PickingMode.Ignore };
        private Label _line;
        private TsIcon _icon;
        private VisualElement _picture;
        private VisualElement _trailing;
        private Label _about;
        private TsProgress _progress;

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
        // Chosen on the plain face: the accent edge only, not the family's wash (a whole card of its own: the Path's page shown, MD-540)
        [UxmlAttribute] public bool ChosenPlain { get => ClassListContains(Block + "--chosen-plain"); set => EnableInClassList(Block + "--chosen-plain", value); }
        [UxmlAttribute] public bool ShowPressed { get => ClassListContains(TsParts.PressedClass); set => EnableInClassList(TsParts.PressedClass, value); }
        [UxmlAttribute] public bool ShowFocus { get => ClassListContains(TsParts.FocusClass); set => EnableInClassList(TsParts.FocusClass, value); }

        [UxmlAttribute] public string Words { get => _words.Words; set => _words.Words = value ?? ""; }

        // Bare (U-CL A5): the row's parts on one line with no height, room, divider or press of its own (a dock head's words and its
        // button, md-28); the host's row gives the room
        public const string BareClass = Block + "--bare";
        [UxmlAttribute] public bool Bare { get => ClassListContains(BareClass); set { EnableInClassList(BareClass, value); focusable = !value; } }

        // A ● in the words wears the wall's gold (TsText.WallDot: «12 media · ● 6 on the wall», MD-640)
        [UxmlAttribute] public bool WallDot { get => _words.WallDot; set => _words.WallDot = value; }

        [UxmlAttribute]
        public string Line
        {
            get => _line?.text ?? "";
            set
            {
                if (string.IsNullOrEmpty(value)) { _line?.RemoveFromHierarchy(); _line = null; EnableInClassList(Block + "--two", false); return; }
                if (_line == null) { _line = new TsText("", "caption") { UnityBox = true, pickingMode = PickingMode.Ignore }; _line.AddToClassList(Block + "__line"); _text.Add(_line); }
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
                if (_picture == null) { _picture = new VisualElement { name = "picture", pickingMode = PickingMode.Ignore }; _picture.AddToClassList(Block + "__pic"); TsMediaFrame.Thumb(_picture); Insert(0, _picture); }
                _picture.style.backgroundImage = new StyleBackground(value);
            }
        }

        // Expanded (MD-154): the row shows its About text under its line (a chevron in Trailing says it; the host flips it on a tap)
        [UxmlAttribute] public bool Expanded { get => ClassListContains(Block + "--expanded"); set { EnableInClassList(Block + "--expanded", value); ShowAbout(); } }

        // The words an expanded row shows under its line ("" none)
        [UxmlAttribute]
        public string About
        {
            get => _about?.text ?? "";
            set
            {
                if (string.IsNullOrEmpty(value)) { _about?.RemoveFromHierarchy(); _about = null; return; }
                if (_about == null) { _about = new TsText("", "caption") { UnityBox = true, name = "about", pickingMode = PickingMode.Ignore }; _about.AddToClassList(Block + "__about"); _text.Add(_about); }
                _about.text = value;
                ShowAbout();
            }
        }

        // How far the row's item has played, 0..1, a thin line under its words (MD-154: the playing row); below 0 removes it
        [UxmlAttribute]
        public float Progress
        {
            get => _progress == null ? -1f : _progress.Value;
            set
            {
                if (value < 0f) { _progress?.RemoveFromHierarchy(); _progress = null; return; }
                if (_progress == null)
                {
                    _progress = new TsProgress("bar", 0f) { name = "progress", Thin = true };
                    _progress.AddToClassList(Block + "__progress");
                    _text.Add(_progress);
                }
                _progress.Value = value;
            }
        }

        private void ShowAbout()
        {
            if (_about == null) return;
            _about.style.display = Expanded ? DisplayStyle.Flex : DisplayStyle.None;
            if (_progress != null) _progress.BringToFront();
        }

        public const string EndDiscClass = "ts-row__end--disc";

        // The part at the row's end (a switch, a chip, a value); null removes it
        public VisualElement Trailing
        {
            get => _trailing;
            set
            {
                _trailing?.RemoveFromHierarchy();
                _trailing?.RemoveFromClassList(EndDiscClass);
                _trailing = value;
                if (value == null) return;
                value.AddToClassList(Block + "__end");
                // - a disc at the end (MD-342, 393): 8 pt inside the row's content edge, one column with every row's and the dock head's
                value.EnableInClassList(EndDiscClass, value is TsIconButton);
                Add(value);
            }
        }
    }
}
