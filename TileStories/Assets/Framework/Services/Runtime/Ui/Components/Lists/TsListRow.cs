// A list row: icon, words, line, value and a trailing part.
// Value: a fact row's value at its end; a long value drops under its words (DC-306). Mark: the client's leading mark.
using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsListRow : VisualElement
    {
        public const string Block = "ts-row";

        private readonly VisualElement _text = new() { name = "text", pickingMode = PickingMode.Ignore };
        private readonly TsText _words = new("", "label") { UnityBox = true, name = "words", pickingMode = PickingMode.Ignore };
        private Label _line;
        private TsIcon _icon;
        private VisualElement _well;
        private VisualElement _picture;
        private VisualElement _trailing;
        private VisualElement _mark;
        private float _gap;
        private Label _about;
        private TsText _value;
        private TsProgress _progress;

        public TsTap Answer { get; }

        public TsListRow() : this("") { }

        public TsListRow(string words, string line = "", string icon = "")
        {
            AddToClassList(Block);
            focusable = true;
            TsParts.AddFrameAndRing(this);
            Answer = TsTap.Hook(this, () => Tapped?.Invoke());
            _text.AddToClassList(Block + "__text");
            _words.AddToClassList(Block + "__words");
            _text.Add(_words);
            Add(_text);
            Words = words;
            Line = line;
            Icon = icon;
        }

        public event Action Tapped;

        // chosen = the kit's sunk effect by role (on a glass: the effect only, TsVolume.OnGlass) + the accent bar; no face of its own (U-KIT-LAYERS W3)
        [UxmlAttribute]
        public bool Chosen
        {
            get => ClassListContains(Block + "--chosen");
            set
            {
                EnableInClassList(Block + "--chosen", value);
                if (value) TsSurface.Wear(this, SurfaceDepth.Sunk);
                else if (TsSurface.Worn(this)) TsSurface.Bare(this);
            }
        }
        [UxmlAttribute] public bool ChosenPlain { get => ClassListContains(Block + "--chosen-plain"); set => EnableInClassList(Block + "--chosen-plain", value); }
        [UxmlAttribute] public bool ShowPressed { get => ClassListContains(TsParts.PressedClass); set => EnableInClassList(TsParts.PressedClass, value); }
        [UxmlAttribute] public bool ShowFocus { get => ClassListContains(TsParts.FocusClass); set => EnableInClassList(TsParts.FocusClass, value); }

        [UxmlAttribute] public string Words { get => _words.Words; set => _words.Words = value ?? ""; }

        public const string BareClass = Block + "--bare";
        [UxmlAttribute] public bool Bare { get => ClassListContains(BareClass); set { EnableInClassList(BareClass, value); focusable = !value; } }

        [UxmlAttribute] public bool WallDot { get => _words.WallDot; set => _words.WallDot = value; }

        // Read: a row already read (a contents list) shows its words at the regular weight, unread ones keep the label's bold.
        public const string ReadClass = Block + "--read";
        [UxmlAttribute] public bool Read { get => ClassListContains(ReadClass); set { EnableInClassList(ReadClass, value); _words.Weight = value ? "regular" : "role"; } }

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
                if (string.IsNullOrEmpty(value)) { _icon?.RemoveFromHierarchy(); _icon = null; PlaceIcon(); return; }
                if (_icon == null) { _icon = new TsIcon(); _icon.AddToClassList(Block + "__icon"); }
                _icon.Key = value;
                PlaceIcon();
            }
        }

        public const string IconWellClass = Block + "--icon-well";
        [UxmlAttribute] public bool IconWell { get => ClassListContains(IconWellClass); set { EnableInClassList(IconWellClass, value); PlaceIcon(); } }

        private void PlaceIcon()
        {
            bool well = _icon != null && IconWell;
            if (well && _well == null) { _well = new VisualElement { name = "well", pickingMode = PickingMode.Ignore }; _well.AddToClassList(Block + "__well"); TsSurface.Wear(_well, "well", "s", false); }
            if (!well) { _well?.RemoveFromHierarchy(); _well = null; }
            if (_icon == null) return;
            if (well) { _well.Add(_icon); Insert(0, _well); }
            else Insert(0, _icon);
        }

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

        public const string FactClass = Block + "--fact", BelowClass = Block + "--value-below";

        public TsText WordsPart => _words;

        public TsText ValuePart => _value;

        [UxmlAttribute]
        public string Value
        {
            get => _value?.text ?? "";
            set
            {
                bool fact = !string.IsNullOrEmpty(value);
                EnableInClassList(FactClass, fact);
                if (!fact) { _value?.RemoveFromHierarchy(); _value = null; return; }
                if (_value == null)
                {
                    _value = new TsText("", "heading") { UnityBox = true, name = "value", pickingMode = PickingMode.Ignore };
                    _value.AddToClassList(Block + "__value");
                    Insert(IndexOf(_text) + 1, _value);
                    RegisterCallback<GeometryChangedEvent>(_ => PlaceValue());
                }
                _value.text = value;
                PlaceValue();
            }
        }

        private void PlaceValue()
        {
            float room = contentRect.width;
            if (_value == null || panel == null || float.IsNaN(room) || room <= 0f) return;
            float words = _words.MeasureTextSize(_words.text, float.NaN, MeasureMode.Undefined, float.NaN, MeasureMode.Undefined).x;
            float value = _value.MeasureTextSize(_value.text, float.NaN, MeasureMode.Undefined, float.NaN, MeasureMode.Undefined).x;
            if (!ClassListContains(BelowClass)) _gap = _text.resolvedStyle.marginRight;
            EnableInClassList(BelowClass, words + _gap + value > room);
        }

        [UxmlAttribute] public bool Expanded { get => ClassListContains(Block + "--expanded"); set { EnableInClassList(Block + "--expanded", value); ShowAbout(); } }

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

        [UxmlAttribute]
        public float Progress
        {
            get => _progress == null ? -1f : _progress.Value;
            set
            {
                if (value < 0f) { _progress?.RemoveFromHierarchy(); _progress = null; return; }
                if (_progress == null)
                {
                    _progress = new TsProgress("bar", 0f) { name = "progress" };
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

        public VisualElement Mark
        {
            get => _mark;
            set
            {
                _mark?.RemoveFromHierarchy();
                _mark = value;
                if (value == null) return;
                value.AddToClassList(Block + "__mark");
                value.pickingMode = PickingMode.Ignore;
                Insert(IndexOf(_text), value);
            }
        }

        public const string EndDiscClass = "ts-row__end--disc";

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
                value.EnableInClassList(EndDiscClass, value is TsIconButton);
                Add(value);
            }
        }
    }
}
