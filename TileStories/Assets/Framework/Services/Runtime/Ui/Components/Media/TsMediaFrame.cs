using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Media frame: every block picture's frame, its tag, its one control and its caption.
    // The Media frame (the Lab's components/media.js "media"): one frame for every media kind -- the picture (a TsMaskedImage: Shape
    // Rounded on the medium radius, or Arch; the dark mode's picture dim, Dim in dark: Standard / Off) on the letterbox ground, its tag at
    // the top left (the Badge's tag), ONE control (Play in its middle: the main Icon button, L; or Full screen at its corner, S glass) and
    // its caption with its credit under it. Playful: the sticker outline and its hard shadow (a lip: no box-shadow in USS). Media.uss.
    [UxmlElement]
    public partial class TsMediaFrame : VisualElement
    {
        public const string Block = "ts-media";
        public static readonly string[] Shapes = { "rounded", "arch" };
        public static readonly string[] Controls = { "none", "play", "expand" };
        // Arch: a half circle over the medium feet (the Lab's radius-round top corners), whatever the look's motif rise
        public const float ArchRise = 0.5f;

        private readonly VisualElement _frame = new() { name = "frame" };
        private readonly TsMaskedImage _picture = new() { name = "picture" };
        private readonly TsText _caption = new("", "caption") { UnityBox = true, name = "caption", pickingMode = PickingMode.Ignore };
        private TsBadge _tag;
        private TsIconButton _control;
        private string _shape = "rounded", _controlKind = "none";

        public TsMediaFrame() : this(null) { }

        public TsMediaFrame(Texture2D picture, string caption = "", string shape = "rounded")
        {
            AddToClassList(Block);
            _frame.AddToClassList(Block + "__frame");
            _picture.AddToClassList(Block + "__picture");
            _picture.RadiusToken = "--ts-radius-m";
            _frame.Add(_picture);
            _frame.Add(TsParts.Frame());
            Add(_frame);
            _caption.AddToClassList(Block + "__caption");
            Add(_caption);
            Picture = picture;
            Caption = caption;
            Shape = shape;
        }

        public TsMaskedImage Image => _picture;
        public VisualElement Frame => _frame;
        public TsIconButton ControlButton => _control;

        [UxmlAttribute] public Texture2D Picture { get => _picture.Picture; set => _picture.Picture = value; }
        [UxmlAttribute] public string Caption { get => _caption.text; set { _caption.text = value ?? ""; _caption.EnableInClassList(Block + "__caption--none", string.IsNullOrEmpty(value)); } }

        // The corner: Rounded (the medium radius, it follows Roundness) or Arch (a rounded top over the medium feet)
        [UxmlAttribute] public string Shape { get => _shape; set { _shape = Array.IndexOf(Shapes, value) >= 0 ? value : "rounded"; TsParts.Option(this, Block, "shape", Shapes, _shape); _picture.Motif = _shape == "arch" ? "arch" : "soft"; _picture.OwnRise = _shape == "arch" ? ArchRise : float.NaN; } }

        // Pictures at full strength in dark too (Dim in dark: Off)
        [UxmlAttribute] public bool DimOff { get => ClassListContains(Block + "--dim-off"); set => EnableInClassList(Block + "--dim-off", value); }

        // What it is, at its top left ("Video · 0:55", "360°"); empty = none
        [UxmlAttribute]
        public string Tag
        {
            get => _tag?.Words ?? "";
            set
            {
                if (string.IsNullOrEmpty(value)) { _tag?.RemoveFromHierarchy(); _tag = null; return; }
                if (_tag == null)
                {
                    _tag = new TsBadge(value, "tag") { name = "tag" };
                    _tag.AddToClassList(Block + "__tag");
                    _frame.Add(_tag);
                }
                _tag.Words = value;
            }
        }

        // Its one control: none, play (its middle) or expand (its corner)
        [UxmlAttribute]
        public string Control
        {
            get => _controlKind;
            set
            {
                _controlKind = Array.IndexOf(Controls, value) >= 0 ? value : "none";
                _control?.RemoveFromHierarchy();
                _control = null;
                if (_controlKind == "none") return;
                _control = _controlKind == "play" ? new TsIconButton("play", "main", "l") : new TsIconButton("expand", "glass", "s") { OverMedia = true };
                _control.name = "control";
                _control.AddToClassList(Block + "__ctl");
                _control.AddToClassList(Block + "__ctl--" + _controlKind);
                _frame.Add(_control);
            }
        }
    }
}
