using UnityEngine.UIElements;

namespace TileStories.Services
{
    // Progress as dots: the current step a pill on the accent, the others dots, the count in words beside them.
    // Progress as dots (the Lab's components/messages.js "progress", form dots): one dot per step, the steps done and the current one
    // on the accent (the current one long), the rest on the hairline; the first pages' progress over Hello and Choose.
    [UxmlElement]
    public partial class TsDots : VisualElement
    {
        public const string Block = "ts-dots";

        private int _count, _at;
        private readonly TsText _words = new("", "caption") { UnityBox = true, name = "count", pickingMode = PickingMode.Ignore };

        public TsDots() : this(3, 0) { }

        public TsDots(int count, int at)
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            _words.AddToClassList(Block + "__count");
            Set(count, at);
        }

        [UxmlAttribute] public int Count { get => _count; set => Set(value, _at); }
        [UxmlAttribute] public int At { get => _at; set => Set(_count, value); }

        public string CountText { get => _words.text; set { _words.text = value ?? ""; _words.style.display = string.IsNullOrEmpty(_words.text) ? DisplayStyle.None : DisplayStyle.Flex; } }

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
                dot.EnableInClassList(Block + "__dot--now", i == at);
                Add(dot);
            }
            Add(_words);
        }
    }
}
