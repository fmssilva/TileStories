// The Media frame: every block picture's frame.
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsMediaFrame : VisualElement
    {
        public const string Block = "ts-media";
        public const string Letterbox = Block + "-letterbox", LetterboxSoft = Letterbox + "--soft", StageSolid = Block + "-stage--solid";

        private readonly VisualElement _frame = new() { name = "frame" };
        private readonly TsMaskedImage _picture = new() { name = "picture" };
        private TsProgress _progress;
        private VisualElement _fill;

        public TsMediaFrame() : this(null) { }

        public TsMediaFrame(Texture2D picture)
        {
            AddToClassList(Block);
            _frame.AddToClassList(Block + "__frame");
            _picture.AddToClassList(Block + "__picture");
            _picture.RadiusToken = "--ts-radius-m";
            _picture.Motif = "soft";
            _frame.Add(_picture);
            _frame.Add(TsParts.Frame());
            Add(_frame);
            Picture = picture;
        }

        public TsMaskedImage Image => _picture;
        public VisualElement Frame => _frame;

        [UxmlAttribute] public Texture2D Picture { get => _picture.Picture; set => _picture.Picture = value; }

        [UxmlAttribute] public bool Flush { get => ClassListContains(Block + "--flush"); set => EnableInClassList(Block + "--flush", value); }

        [UxmlAttribute]
        public bool Bleed
        {
            get => ClassListContains(Block + "--bleed");
            set
            {
                EnableInClassList(Block + "--bleed", value);
                _picture.RadiusToken = value ? "--ts-radius-l" : "--ts-radius-m";
            }
        }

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

        public static void Show(VisualElement part, StyleBackground picture) => part.style.backgroundImage = picture;

        public static void Through(VisualElement part, float shown) => part.style.opacity = Mathf.Clamp01(shown);

        public static readonly string[] ThumbRadii = { "m", "s", "round" };

        public static void Thumb(VisualElement picture, string radius = "m", bool ground = true)
        {
            picture.AddToClassList("ts-thumb");
            picture.EnableInClassList("ts-thumb--s", radius == "s");
            picture.EnableInClassList("ts-thumb--round", radius == "round");
            picture.EnableInClassList("ts-thumb--ground", ground);
        }
    }
}
