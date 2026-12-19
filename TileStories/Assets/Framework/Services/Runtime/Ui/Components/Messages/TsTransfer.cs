// The Transfer (U-CL KIT-U4B M7, transferências print): a download's plate -- icon + title, the item and its state, one action,
// the progress in its well while it moves, a divider and the note. Level 4: the plate wears --ts-cmp-transfer-plate; the parts
// inside keep their level-3 picks (TsButton glass, TsProgress track/fill, TsDivider).
using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public class TsTransfer : TsPanel
    {
        public new const string Block = "ts-transfer";
        public const string None = "none", Wifi = "wifi", Loading = "loading", Paused = "paused", Ready = "ready";
        public static readonly string[] States = { None, Wifi, Loading, Paused, Ready };

        private readonly TsIcon _glyph = new("download") { name = "transfer-glyph", pickingMode = PickingMode.Ignore };
        private readonly TsText _title = new("", "heading") { name = "transfer-title", pickingMode = PickingMode.Ignore, Weight = "role" };
        private readonly TsListRow _row = new("") { name = "transfer-row" };
        private readonly TsButton _action = new("", "glass", "s") { name = "transfer-action" };
        private readonly TsProgress _progress = new("bar", 0f) { name = "transfer-progress" };
        private readonly TsText _note = new("", "small") { name = "transfer-note", pickingMode = PickingMode.Ignore };
        private readonly TsDivider _rule = new() { name = "transfer-divider" };
        private string _state = None;
        private Action _tapped;

        public TsTransfer() : this("", "download") { }

        public TsTransfer(string title, string icon = "download") : base("glass")
        {
            AddToClassList(Block);
            Pick = ComponentPicks.TransferPlate;
            var head = new VisualElement { name = "transfer-head", pickingMode = PickingMode.Ignore };
            head.AddToClassList(Block + "__head");
            _glyph.AddToClassList(Block + "__glyph");
            _glyph.Key = icon;
            head.Add(_glyph);
            _title.AddToClassList(Block + "__title");
            _title.AddToClassList("ts-el--display");
            _title.text = title ?? "";
            head.Add(_title);
            Add(head);
            _row.AddToClassList(Block + "__row");
            _action.OwnPick = ComponentPicks.TransferAction;
            _action.clicked += () => _tapped?.Invoke();
            Add(_row);
            _progress.AddToClassList(Block + "__progress");
            Add(_progress);
            _rule.AddToClassList(Block + "__divider");
            Add(_rule);
            _note.AddToClassList(Block + "__note");
            Add(_note);
            Show(None, "", "", 0f);
        }

        public string State => _state;
        public TsButton Action => _action;
        public TsProgress Progress => _progress;

        public string Title { get => _title.text; set => _title.text = value ?? ""; }
        public string Note { get => _note.text; set { _note.text = value ?? ""; _note.style.display = string.IsNullOrEmpty(value) ? DisplayStyle.None : DisplayStyle.Flex; } }

        // One state at a time: the item's words and its state line, the action (none = hidden), the progress while it loads or rests
        public void Show(string state, string item, string stateWords, float progress, string action = "", Action tapped = null)
        {
            _state = Array.IndexOf(States, state) >= 0 ? state : None;
            TsParts.Modifier(this, Block, States, _state);
            _row.Words = item ?? "";
            _row.Line = stateWords ?? "";
            _action.Words = action ?? "";
            _tapped = tapped;
            _row.Trailing = string.IsNullOrEmpty(action) ? null : _action;
            _progress.Value = progress;
            bool moving = _state is Loading or Paused;
            _progress.style.display = moving ? DisplayStyle.Flex : DisplayStyle.None;
            _rule.style.display = moving ? DisplayStyle.None : DisplayStyle.Flex;
        }
    }
}
