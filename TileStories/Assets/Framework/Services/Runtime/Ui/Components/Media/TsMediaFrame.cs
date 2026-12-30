// The Media frame: every block picture's frame.
// Plain: a background picture (Fit cover / contain / stretch) instead of the masked one, the frame behind the root's own
// children; Missing shows the Unavailable words, Crop shows the plain picture enlarged round a focus (SpotlightCropRule).
using System;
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
        private VisualElement _plain;
        private TsText _unavailable;

        public static readonly string[] Fits = { "cover", "contain", "stretch" };

        public TsMediaFrame() : this(null) { }

        public TsMediaFrame(Texture2D picture)
        {
            AddToClassList(Block);
            _frame.AddToClassList(Block + "__frame");
            _picture.AddToClassList(Block + "__picture");
            _frame.Add(_picture);
            _frame.Add(TsParts.Frame());
            Add(_frame);
            Picture = picture;
        }

        public TsMaskedImage Image => _picture;
        public VisualElement PlainPicture => _plain;

        [UxmlAttribute]
        public bool Plain
        {
            get => ClassListContains(Block + "--plain");
            set
            {
                EnableInClassList(Block + "--plain", value);
                if (value)
                {
                    if (_plain == null)
                    {
                        _plain = new VisualElement { name = "plain", pickingMode = PickingMode.Ignore };
                        _plain.AddToClassList(Block + "__plain");
                    }
                    _picture.RemoveFromHierarchy();
                    _frame.Insert(0, _plain);
                }
                else if (_plain != null && _plain.parent != null)
                {
                    _plain.RemoveFromHierarchy();
                    _frame.Insert(0, _picture);
                }
            }
        }

        private string _fit = "cover";
        [UxmlAttribute]
        public string Fit
        {
            get => _fit;
            set
            {
                _fit = Array.IndexOf(Fits, value) >= 0 ? value : "cover";
                foreach (string f in Fits) EnableInClassList(Block + "--" + f, f == _fit && f != "cover");
            }
        }

        public TsText Unavailable
        {
            get
            {
                if (_unavailable != null) return _unavailable;
                _unavailable = new TsText("", "caption") { Quiet = true, name = "unavailable", pickingMode = PickingMode.Ignore };
                _unavailable.AddToClassList(Block + "__unavailable");
                _frame.Add(_unavailable);
                return _unavailable;
            }
        }

        public Vector2? Crop(Vector2 focus, float zoom, float aspect)
        {
            if (_plain == null) return null;
            var box = _frame.contentRect.size;
            if (float.IsNaN(box.x) || box.x <= 0f || box.y <= 0f) return null;
            Fit = "stretch";
            var place = SpotlightCropRule.Place(box, aspect, focus, zoom);
            _plain.style.left = place.Offset.x;
            _plain.style.top = place.Offset.y;
            _plain.style.width = place.Size.x;
            _plain.style.height = place.Size.y;
            return place.Focus;
        }

        [UxmlAttribute] public bool Missing { get => ClassListContains(Block + "--missing"); set => EnableInClassList(Block + "--missing", value); }
        public VisualElement Frame => _frame;

        [UxmlAttribute] public Texture2D Picture { get => _picture.Picture; set => _picture.Picture = value; }

        [UxmlAttribute] public bool Flush { get => ClassListContains(Block + "--flush"); set => EnableInClassList(Block + "--flush", value); }

        [UxmlAttribute]
        public bool Bleed
        {
            get => ClassListContains(Block + "--bleed");
            set => EnableInClassList(Block + "--bleed", value);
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

        // A video's frame (a RenderTexture or a picture) shown on a part; with no frame yet its poster, and with neither the part is hidden.
        // Every player's one door (the item page's video, the float player).
        public static void Video(VisualElement part, Texture frame, Texture2D poster = null)
        {
            var shown = frame ?? poster;
            Show(part, shown is RenderTexture rt ? new StyleBackground(Background.FromRenderTexture(rt))
                : shown is Texture2D t ? new StyleBackground(t) : new StyleBackground(StyleKeyword.None));
            part.style.display = shown != null ? DisplayStyle.Flex : DisplayStyle.None;
        }

        public static readonly string[] ThumbRadii = { "m", "s", "round" };

        // A thumb inside words (a bubble's showed picture): the small corners, no ground of its own.
        public static void InlineThumb(VisualElement picture) => Thumb(picture, "s", false);

        public static void Thumb(VisualElement picture, string radius = "m", bool ground = true)
        {
            picture.AddToClassList("ts-thumb");
            picture.EnableInClassList("ts-thumb--s", radius == "s");
            picture.EnableInClassList("ts-thumb--round", radius == "round");
            picture.EnableInClassList("ts-thumb--ground", ground);
        }
    }
}
