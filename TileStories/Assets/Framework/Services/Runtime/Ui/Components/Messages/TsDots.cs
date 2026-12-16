using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // Progress as dots (the Lab's components/messages.js "progress", form dots), the kit's one dots part (U-CL K5): Steps = one short
    // bar per step, the current one long on the accent, the rest on the track (the first pages' progress over Hello and Choose); Round =
    // round dots (--ts-dot-size), the current one on the accent (a picture carousel, a gallery's density). Upto: every dot up to the
    // current one lit (the pinch's columns, MD-133). Pill: the dots on a glass pill (the pinch, md-02). OnScrim: over a picture, the
    // scrim's ink (an audio carousel, md-16). The count in words beside them.
    [UxmlElement]
    public partial class TsDots : VisualElement
    {
        public const string Block = "ts-dots";
        public static readonly string[] Shapes = { "steps", "round" };

        private int _count, _at;
        private string _shape = "steps";
        private bool _upto;
        private readonly TsText _words = new("", "caption") { UnityBox = true, name = "count", pickingMode = PickingMode.Ignore };

        public TsDots() : this(3, 0) { }

        public TsDots(int count, int at, string shape = "steps")
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            _words.AddToClassList(Block + "__count");
            CountText = "";
            Shape = shape;
            Set(count, at);
        }

        [UxmlAttribute] public int Count { get => _count; set => Set(value, _at); }
        [UxmlAttribute] public int At { get => _at; set => Set(_count, value); }

        [UxmlAttribute]
        public string Shape
        {
            get => _shape;
            set { _shape = Array.IndexOf(Shapes, value) >= 0 ? value : "steps"; TsParts.Modifier(this, Block, Shapes, _shape); }
        }

        // Every dot up to the current one lit (a count shown as dots: the pinch's columns)
        [UxmlAttribute] public bool Upto { get => _upto; set { _upto = value; Set(_count, _at); } }

        // On a glass pill (the pinch's dots over the grid)
        [UxmlAttribute] public bool Pill { get => ClassListContains(Block + "--pill"); set => EnableInClassList(Block + "--pill", value); }

        // Over a picture: the scrim's ink, the other dots faint
        [UxmlAttribute] public bool OnScrim { get => ClassListContains(Block + "--on-scrim"); set => EnableInClassList(Block + "--on-scrim", value); }

        public string CountText { get => _words.text; set { _words.text = value ?? ""; _words.style.display = string.IsNullOrEmpty(_words.text) ? DisplayStyle.None : DisplayStyle.Flex; } }

        // Whether the dot at `i` is lit now
        public bool Lit(int i) => _upto ? i <= _at : i == _at;

        // `count` dots, the one at `at` the current one
        public void Set(int count, int at)
        {
            _count = count < 0 ? 0 : count;
            _at = at;
            Clear();
            for (int i = 0; i < _count; i++)
            {
                var dot = new VisualElement { pickingMode = PickingMode.Ignore };
                dot.AddToClassList(Block + "__dot");
                dot.EnableInClassList(Block + "__dot--now", Lit(i));
                Add(dot);
            }
            Add(_words);
        }
    }
}
