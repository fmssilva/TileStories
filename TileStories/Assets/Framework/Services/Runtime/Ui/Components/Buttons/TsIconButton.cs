using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Icon button: a glass, solid or main disc in a 48 pt target.
    // The Icon button (the Lab's components/buttons.js "iconButton"): a disc in a 48 pt target, glass or solid, S 36 / M 44 / L 52, the
    // main action's accent disc, over a picture; an optional label under it. Buttons.uss draws it on the theme's tokens.
    [UxmlElement]
    public partial class TsIconButton : Button
    {
        public const string Block = "ts-ibtn";
        public static readonly string[] Kinds = { "glass", "solid", "main" };
        public static readonly string[] Sizes = { "s", "m", "l" };
        public static readonly string[] Contexts = { "chrome", "field" };

        private readonly VisualElement _disc = new() { name = "disc", pickingMode = PickingMode.Ignore };
        private readonly TsIcon _icon = new();
        private readonly TsStatusDot _dot = new() { name = "dot" };
        private Label _label;
        private string _kind = "glass", _size = "m";

        public TsIconButton() : this("") { }

        public TsIconButton(string icon, string kind = "glass", string size = "m", Action clicked = null) : base(clicked)
        {
            // - Unity's own button look (its hover, press and disabled grounds) would outrank the kit's one-class rules
            RemoveFromClassList(ussClassName);
            AddToClassList(Block);
            _disc.AddToClassList(Block + "__disc");
            _disc.Add(TsParts.Frame());
            _disc.Add(new TsRing());
            _disc.Add(_icon);
            _disc.Add(_dot);
            TsParts.Volume(_disc);
            Add(_disc);
            Icon = icon;
            Kind = kind;
            Size = size;
            // - the kit's press: every icon button answers with the Tap cue (seen, heard, felt)
            clicked += () => UiCueService.Play(UiCueRule.Tap);
        }

        [UxmlAttribute] public string Icon { get => _icon.Key; set { _icon.Key = value; _icon.Filled = _kind == "main" && value == "play"; } }
        [UxmlAttribute] public string Kind { get => _kind; set { _kind = Array.IndexOf(Kinds, value) >= 0 ? value : "glass"; TsParts.Modifier(this, Block, Kinds, _kind); } }
        [UxmlAttribute] public string Size { get => _size; set { _size = Array.IndexOf(Sizes, value) >= 0 ? value : "m"; TsParts.Modifier(this, Block, Sizes, _size); } }
        [UxmlAttribute] public string Context { get => ClassListContains(Block + "--in-field") ? "field" : "chrome"; set => EnableInClassList(Block + "--in-field", value == "field"); }
        [UxmlAttribute] public bool OverMedia { get => ClassListContains(Block + "--over-media"); set => EnableInClassList(Block + "--over-media", value); }

        // The words under the disc ("" for none)
        [UxmlAttribute]
        public string Label
        {
            get => _label?.text ?? "";
            set
            {
                if (string.IsNullOrEmpty(value)) { _label?.RemoveFromHierarchy(); _label = null; return; }
                if (_label == null) { _label = new Label { pickingMode = PickingMode.Ignore }; _label.AddToClassList(Block + "__label"); Add(_label); }
                _label.text = value;
            }
        }

        public string Status { get => _dot.Status; set => _dot.Status = value; }
        public TsStatusDot Dot => _dot;

        public bool Open { get => ClassListContains(Block + "--open"); set => EnableInClassList(Block + "--open", value); }
        public bool Selected { get => ClassListContains(Block + "--selected"); set => EnableInClassList(Block + "--selected", value); }
        public bool ShowPressed { get => ClassListContains(TsParts.PressedClass); set => EnableInClassList(TsParts.PressedClass, value); }
        public bool ShowFocus { get => ClassListContains(TsParts.FocusClass); set => EnableInClassList(TsParts.FocusClass, value); }
    }
}
