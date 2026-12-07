using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Sub-row: a row of buttons whose open one shows its second row under it.
    [UxmlElement]
    public partial class SubRowView : VisualElement
    {
        public const string Block = "ts-subrow";
        public const string LinesOption = "lines";
        public static readonly string[] LinesValues = { "both", "long" };

        public static string AppLines { get; private set; } = "both";

        private readonly VisualElement _main = Part("main");
        private readonly VisualElement _row = Part("row");
        private readonly VisualElement _subs = Part("subs");
        private readonly List<VisualElement> _cells = new();
        private readonly List<TsButton> _buttons = new();
        private int _open = -1;
        private string _lines = "";

        public event Action<int> OpenChanged;

        public SubRowView()
        {
            AddToClassList(Block);
            Tab = Part("tab");
            Tab.Add(TsParts.Frame());
            Rule = Part("rule");
            Rule.Add(TsParts.Frame());
            Add(_main);
            _row.Add(Rule);
            _row.Add(_subs);
            Add(_row);
            RegisterCallback<AttachToPanelEvent>(_ => ShowLines());
            ShowLines();
            Show();
        }

        public VisualElement Tab { get; }
        public VisualElement Rule { get; }
        public VisualElement SecondRow => _row;
        public IReadOnlyList<TsButton> Buttons => _buttons;
        public IReadOnlyList<VisualElement> Cells => _cells;

        public int Open
        {
            get => _open;
            set { _open = value >= 0 && value < _buttons.Count ? value : -1; Show(); }
        }

        [UxmlAttribute] public string Lines { get => _lines; set { _lines = Array.IndexOf(LinesValues, value) >= 0 ? value : ""; ShowLines(); } }

        public string ShownLines => _lines != "" ? _lines : AppLines;

        public TsButton AddButton(string words, string icon = "", string role = "")
        {
            int index = _buttons.Count;
            var button = new TsButton(words, "tonal", "s", () => Toggle(index)) { Icon = icon };
            if (role != "") button.Role = role;
            var cell = Part("cell");
            cell.Add(button);
            _cells.Add(cell);
            _buttons.Add(button);
            _main.Add(cell);
            Show();
            return button;
        }

        public TsButton AddSub(string words, Action clicked = null)
        {
            var button = new TsButton(words, "tonal", "s", clicked);
            _subs.Add(button);
            return button;
        }

        public static void UseLines(string lines) => AppLines = Array.IndexOf(LinesValues, lines) >= 0 ? lines : LinesValues[0];

        public static void ResetStaticState() => AppLines = LinesValues[0];

        private void Toggle(int index)
        {
            Open = _open == index ? -1 : index;
            OpenChanged?.Invoke(_open);
        }

        private void ShowLines() => TsParts.Option(this, Block, LinesOption, LinesValues, ShownLines);

        private void Show()
        {
            for (int i = 0; i < _cells.Count; i++)
            {
                _cells[i].EnableInClassList(Block + "__cell--open", i == _open);
                _buttons[i].EnableInClassList(TsButton.Block + "--open", i == _open);
            }
            Tab.RemoveFromHierarchy();
            if (_open >= 0) _cells[_open].Add(Tab);
            EnableInClassList(Block + "--open", _open >= 0);
        }

        private static VisualElement Part(string name)
        {
            var part = new VisualElement { name = name, pickingMode = PickingMode.Ignore };
            part.AddToClassList(Block + "__" + name);
            return part;
        }
    }
}
