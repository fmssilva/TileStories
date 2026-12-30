// Progress as dots, the kit's one dots part (U-CL K5).
// The Lab's components/messages.js "progress", form dots. The kit default is the pill: the level-1 glass (raised n1) with its lines, so
// the dots read on any picture and Playful's brush keeps to the pill's edge (U-KIT-FIX-D); inside another glass the one-glass rule paints
// its effect only (TsVolume.OnGlass). In a stage's foot (over the piece's picture, TsStage.Foot) the dots take the on-picture form:
// the scrim's ink, no face of their own, the round shape; no caller sets it.
using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsDots : VisualElement
    {
        public const string Block = "ts-dots";
        public static readonly string[] Shapes = { "steps", "round" };

        private int _count, _at;
        private string _shape = "steps";
        private bool _upto;
        private readonly System.Collections.Generic.List<VisualElement> _dots = new();
        private readonly TsText _words = new("", "caption") { UnityBox = true, name = "count", pickingMode = PickingMode.Ignore };

        public TsDots() : this(3, 0) { }

        public TsDots(int count, int at, string shape = "steps")
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            _words.AddToClassList(Block + "__count");
            CountText = "";
            Shape = shape;
            Pill = true;
            Set(count, at);
            RegisterCallback<AttachToPanelEvent>(_ => { if (ClassListContains(TsStage.FootClass)) { OnScrim = true; Shape = "round"; } });
        }

        [UxmlAttribute] public int Count { get => _count; set => Set(value, _at); }
        [UxmlAttribute] public int At { get => _at; set => Set(_count, value); }

        [UxmlAttribute]
        public string Shape
        {
            get => _shape;
            set { _shape = Array.IndexOf(Shapes, value) >= 0 ? value : "steps"; TsParts.Modifier(this, Block, Shapes, _shape); }
        }

        [UxmlAttribute] public bool Upto { get => _upto; set { _upto = value; Set(_count, _at); } }

        [UxmlAttribute]
        public bool Pill
        {
            get => ClassListContains(Block + "--pill");
            set
            {
                EnableInClassList(Block + "--pill", value);
                _words.Role = value ? "caption-label" : "caption";
                if (value) TsSurface.Wear(this, SurfaceDepth.Raised, SurfaceTone.Normal, SurfaceStep.N1, "round");
                else TsSurface.Bare(this);
            }
        }

        [UxmlAttribute] public bool OnScrim { get => ClassListContains(Block + "--on-scrim"); set { EnableInClassList(Block + "--on-scrim", value); Pill = !value; } }

        public string CountText { get => _words.text; set { _words.text = value ?? ""; _words.style.display = string.IsNullOrEmpty(_words.text) ? DisplayStyle.None : DisplayStyle.Flex; } }

        public bool Lit(int i) => _upto ? i <= _at : i == _at;

        public void Set(int count, int at)
        {
            _count = count < 0 ? 0 : count;
            _at = at;
            foreach (var old in _dots) old.RemoveFromHierarchy();
            _dots.Clear();
            _words.RemoveFromHierarchy();
            for (int i = 0; i < _count; i++)
            {
                var dot = new VisualElement { pickingMode = PickingMode.Ignore };
                dot.AddToClassList(Block + "__dot");
                dot.EnableInClassList(Block + "__dot--now", Lit(i));
                _dots.Add(dot);
                Add(dot);
            }
            Add(_words);
        }
    }
}
