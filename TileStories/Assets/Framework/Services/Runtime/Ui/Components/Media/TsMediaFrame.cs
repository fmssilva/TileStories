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
        public static float ArchRise => KitTheme.Number("--ts-media-arch-rise-frame");

        private readonly VisualElement _frame = new() { name = "frame" };
        private readonly TsMaskedImage _picture = new() { name = "picture" };
        private TsProgress _progress;
        private readonly TsText _caption = new("", "caption") { UnityBox = true, name = "caption", pickingMode = PickingMode.Ignore };
        private TsBadge _tag;
        private TsIconButton _control;
        private VisualElement _fill;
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

        // Flush (AT-172): the frame fills its own box, square-cornered (a page's picture placed by its client: md-09, md-12, md-23)
        [UxmlAttribute] public bool Flush { get => ClassListContains(Block + "--flush"); set => EnableInClassList(Block + "--flush", value); }

        // Bleed (V12d, AT-255): the picture at the head of its panel -- its top corners the panel's (--ts-radius-l), its foot square (the
        // picture runs on under the frame's lower edge), the frame's own corners none
        [UxmlAttribute]
        public bool Bleed
        {
            get => ClassListContains(Block + "--bleed");
            set
            {
                EnableInClassList(Block + "--bleed", value);
                _picture.RadiusToken = value ? "--ts-radius-l" : "--ts-radius-m";
                _picture.Motif = _shape == "arch" ? "arch" : "soft";
            }
        }

        // The played share on the picture's foot (V12d, AT-255: a thin line over the picture, 0-1; NaN none)
        public float Progress
        {
            get => _progress != null && _progress.parent != null ? _progress.Value : float.NaN;
            set
            {
                if (float.IsNaN(value)) { _progress?.RemoveFromHierarchy(); return; }
                if (_progress == null)
                {
                    _progress = new TsProgress("bar", value) { name = "progress" };
                    _progress.AddToClassList(Block + "__progress");
                }
                if (_progress.parent == null) _frame.Add(_progress);
                _progress.Value = value;
            }
        }

        // Its fill (AT-172; MD-42): the picture again, blurred and cropped to cover, for the client to lay behind the frame where the
        // picture does not reach (a picture flatter than 2:1 or taller than its stage); made on first use
        public VisualElement Fill
        {
            get
            {
                if (_fill != null) return _fill;
                _fill = new VisualElement { name = "fill", pickingMode = PickingMode.Ignore };
                _fill.AddToClassList(Block + "__fill");
                if (Picture != null) _fill.style.backgroundImage = Picture;
                return _fill;
            }
        }

        // The thumb wear (AT-172; KIT-29): every small picture cropped to fill on the medium radius (s: the small; round: the disc thumb, its
        // light outline: a point's crop, md-04), on the picture ground unless `ground` is false; its part gives its size
        public static readonly string[] ThumbRadii = { "m", "s", "round" };

        public static void Thumb(VisualElement picture, string radius = "m", bool ground = true)
        {
            picture.AddToClassList("ts-thumb");
            picture.EnableInClassList("ts-thumb--s", radius == "s");
            picture.EnableInClassList("ts-thumb--round", radius == "round");
            picture.EnableInClassList("ts-thumb--ground", ground);
        }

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
