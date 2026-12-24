// The Text field, search box and Field button of the kit.
// Its box, tools, clear X, message. Level 3 (KIT-U3): the box wears its pick (--ts-el-field-content / -search / -button); open or chosen adds the
// chosen ring, no halo of its own; a Field button's words that do not fit drop whole parts, last first, down to the first (22 Dec rule).
using System;
using TileStories.LookKit;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsField : VisualElement
    {
        public const string Block = "ts-field";
        public static readonly string[] Kinds = { "text", "search", "button" };
        public static readonly string[] Sizes = { "regular", "compact" };
        public static readonly string[] Contexts = { "content", "chrome" };
        public static readonly string[] Materials = { "glass", "solid" };
        public static readonly string[] States = { "focus", "error", "disabled", "loading" };
        public static readonly string[] Lifts = { "raised" };

        private readonly VisualElement _box = new() { name = "box" };
        private readonly TsIcon _glass = new(TsIcons.Search) { name = "glass" };
        private readonly TextField _input = new() { name = "input" };
        private readonly VisualElement _tools = new() { name = "tools", pickingMode = PickingMode.Ignore };
        private readonly TsIconButton _clear;
        private readonly TsSpinner _spinner = new() { name = "spinner" };
        private readonly VisualElement _message = new() { name = "message", pickingMode = PickingMode.Ignore };
        private readonly TsText _messageWords = new("", "caption") { UnityBox = true, pickingMode = PickingMode.Ignore, Weight = "bold" };
        private string _kind = "text", _context = "content", _material = "", _state = "", _error = "", _lift = "";
        private string _placeholder = "", _placeholderShort = "";
        private int _lines = FieldLinesRule.One;
        private TsIconButton _ask;
        private readonly VisualElement _wordsBox = new() { name = "words-box", pickingMode = PickingMode.Ignore };
        private readonly TsText _words = new("", "body") { UnityBox = true, name = "words", pickingMode = PickingMode.Ignore, enableRichText = true };
        private readonly TsIcon _filter = new(TsIcons.Filter) { name = "filter" };
        private TsTap _press;
        private string _lead = "", _rest = "", _size = "regular";
        private bool _chosen, _open;
        private Action<string> _send;

        public TsField() : this("text") { }

        public TsField(string kind, string placeholder = "")
        {
            AddToClassList(Block + "-group");
            AddToClassList(TsIconButton.NoIconLabelsClass);
            _box.AddToClassList(Block);
            _box.Add(TsParts.Frame());
            TsParts.Volume(_box);
            TsParts.Pill(_box);
            _glass.AddToClassList(Block + "__glass");
            _input.AddToClassList(Block + "__input");
            _placeholder = placeholder ?? "";
            _input.textEdition.placeholder = _placeholder;
            _input.textEdition.hidePlaceholderOnFocus = false;
            _tools.AddToClassList(Block + "__tools");
            _clear = new TsIconButton(TsIcons.Close, "glass", "s", () => Value = "") { name = "clear" };
            _clear.Context = "field";
            _clear.AddToClassList(Block + "__clear");
            _spinner.AddToClassList(Block + "__spinner");
            _box.Add(_glass);
            _box.Add(_input);
            _box.Add(_spinner);
            _box.Add(_clear);
            _box.Add(_tools);
            _wordsBox.AddToClassList(Block + "__words-box");
            _words.AddToClassList(Block + "__words");
            _filter.AddToClassList(Block + "__filter");
            _wordsBox.Add(_words);
            _box.Add(_wordsBox);
            _box.Add(_filter);
            _wordsBox.RegisterCallback<GeometryChangedEvent>(_ => ShowWords());
            _message.AddToClassList(Block + "__msg");
            _message.Add(new TsIcon(TsIcons.Info));
            _message.Add(_messageWords);
            Add(_box);
            Add(_message);
            _input.RegisterValueChangedCallback(_ => { ShowParts(); Fit(); Changed?.Invoke(Value); });
            _input.RegisterCallback<GeometryChangedEvent>(_ => Fit());
            _input.RegisterCallback<KeyDownEvent>(OnKey, TrickleDown.TrickleDown);
            _input.RegisterCallback<FocusInEvent>(_ => _box.AddToClassList(Block + "--focused"));
            _input.RegisterCallback<FocusOutEvent>(_ => _box.RemoveFromClassList(Block + "--focused"));
            Kind = kind;
            Context = "content";
            Size = "regular";
            ShowParts();
            ButtonStates.Hook(this, Wear);
        }

        public event Action Clicked;
        public Label Words => _words;
        public TsIcon FilterIcon => _filter;
        public ButtonStateRule.State ButtonState => ButtonStateRule.Of(_open, _chosen || _open);

        [UxmlAttribute] public string Lead { get => _lead; set { _lead = value ?? ""; ShowWords(); } }
        [UxmlAttribute] public string Rest { get => _rest; set { _rest = value ?? ""; ShowWords(); } }
        [UxmlAttribute] public string Size { get => _size; set { _size = Array.IndexOf(Sizes, value) >= 0 ? value : "regular"; TsParts.Modifier(_box, Block, Sizes, _size); } }
        [UxmlAttribute] public bool Chosen { get => _chosen; set { _chosen = value; ShowButtonState(); } }
        [UxmlAttribute] public bool Open { get => _open; set { _open = value; ShowButtonState(); } }
        public bool ShowPressed { get => _box.ClassListContains(TsParts.PressedClass); set => _box.EnableInClassList(TsParts.PressedClass, value); }
        public const char Dot = TsText.WallDotGlyph;
        public const string DotToken = TsText.WallDotToken;
        public const char PartBreak = '\u00b7';

        public static string PartsMarkup(string lead, string rest, Func<string, float> widthOf, float room, string dot = null)
        {
            lead ??= "";
            rest ??= "";
            var cuts = Cuts(lead + rest);
            if (float.IsNaN(room) || room <= 0f) return Prefix(lead, rest, cuts[cuts.Count - 1], dot);
            for (int k = cuts.Count - 1; k > 0; k--)
                if (widthOf(Prefix(lead, rest, cuts[k])) <= room + 0.5f) return Prefix(lead, rest, cuts[k], dot);
            return Prefix(lead, rest, cuts[0], dot);
        }

        private static System.Collections.Generic.List<int> Cuts(string all)
        {
            var cuts = new System.Collections.Generic.List<int>();
            for (int i = 0; i < all.Length; i++)
            {
                if (all[i] != PartBreak) continue;
                int end = i;
                while (end > 0 && all[end - 1] == ' ') end--;
                if (end > 0 && (cuts.Count == 0 || cuts[cuts.Count - 1] < end)) cuts.Add(end);
            }
            if (cuts.Count == 0 || cuts[cuts.Count - 1] < all.Length) cuts.Add(all.Length);
            return cuts;
        }

        private static string Prefix(string lead, string rest, int count, string dot = null)
        {
            int l = Mathf.Min(count, lead.Length), r = Mathf.Clamp(count - lead.Length, 0, rest.Length);
            return (l > 0 ? "<b>" + Escape(lead.Substring(0, l), dot) + "</b>" : "") + Escape(rest.Substring(0, r), dot);
        }

        private static string Escape(string words, string dot = null)
        {
            words = words.Replace("<", "<noparse><</noparse>");
            return TsText.DotMarkup(words, dot);
        }

        private void ShowWords()
        {
            if (_kind != "button") return;
            float room = _wordsBox.contentRect.width;
            string dot = ThemeController.TryResolverFor(_words, out var theme) && theme.TryColour(DotToken, out var gold) ? ColorUtility.ToHtmlStringRGB(gold) : null;
            if (_words.panel == null)
            {
                _words.text = Prefix(_lead, _rest, _lead.Length + _rest.Length, dot);
                return;
            }
            Func<string, float> width = m => _words.MeasureTextSize(m, 0f, MeasureMode.Undefined, 0f, MeasureMode.Undefined).x;
            float all = Mathf.Ceil(width(Prefix(_lead, _rest, _lead.Length + _rest.Length)));
            if (Mathf.Abs(_wordsBox.style.flexBasis.value.value - all) > 0.5f) _wordsBox.style.flexBasis = all;
            _words.text = PartsMarkup(_lead, _rest, width, room, dot);
            KeepLead(_lead == "" ? 0f : width(Prefix(_lead, _rest, Cuts(_lead + _rest)[0])));
        }

        private void KeepLead(float lead)
        {
            var box = _box.resolvedStyle;
            var icon = _filter.resolvedStyle;
            float least = Mathf.Ceil(lead + box.paddingLeft + box.paddingRight + box.borderLeftWidth + box.borderRightWidth
                + (icon.display == DisplayStyle.Flex ? icon.width + icon.marginLeft + icon.marginRight : 0f));
            if (style.minWidth.keyword != StyleKeyword.Undefined || Mathf.Abs(style.minWidth.value.value - least) > 0.5f) style.minWidth = least;
        }

        private void ShowButtonState()
        {
            var state = ButtonState;
            _box.EnableInClassList(Block + "--chosen", ButtonStateRule.Strong(state));
            _box.EnableInClassList(Block + "--open", _open);
            _filter.Function = _open ? TsIcons.Up : TsIcons.Filter;
            Wear();
        }

        public string PickToken => _kind != "button" && _context == "chrome" ? ComponentPicks.Search : ButtonStateRule.PickPrefix + (_kind == "button" ? "field-button" : "field-content");

        private void Wear() => ButtonStates.Wear(_box, _box, PickToken, null, null,
            _kind == "button" && (_open || _chosen) ? LineMark.Chosen : LineMark.None, _kind == "text" ? "s" : "round");

        public event Action<string> Changed;

        public VisualElement Box => _box;
        public TextField Input => _input;
        public VisualElement Tools => _tools;
        public TsIconButton ClearButton => _clear;
        public VisualElement Message => _message;

        [UxmlAttribute] public string Kind { get => _kind; set { _kind = Array.IndexOf(Kinds, value) >= 0 ? value : "text"; TsParts.Modifier(_box, Block, Kinds, _kind); EnableInClassList(Block + "-group--button", _kind == "button"); ShowParts(); Wear(); } }
        [UxmlAttribute] public string Context { get => _context; set { _context = Array.IndexOf(Contexts, value) >= 0 ? value : "content"; TsParts.Modifier(_box, Block, Contexts, _context); Wear(); } }
        [UxmlAttribute] public string Material { get => _material; set { _material = Array.IndexOf(Materials, value) >= 0 ? value : ""; TsParts.Option(_box, Block, "material", Materials, _material); } }
        [UxmlAttribute] public string State { get => _state; set { _state = Array.IndexOf(States, value) >= 0 ? value : ""; TsParts.Modifier(_box, Block, States, _state); _input.SetEnabled(_state != "disabled"); ShowParts(); } }
        [UxmlAttribute] public string Value { get => _input.value; set { _input.value = value ?? ""; ShowParts(); } }
        [UxmlAttribute] public string Placeholder { get => _placeholder; set { _placeholder = value ?? ""; Fit(); } }
        [UxmlAttribute] public string PlaceholderShort { get => _placeholderShort; set { _placeholderShort = value ?? ""; Fit(); } }
        public string PlaceholderShown => _input.textEdition.placeholder;
        [UxmlAttribute]
        public int Lines
        {
            get => _lines;
            set
            {
                _lines = value > FieldLinesRule.One ? FieldLinesRule.UpTo : FieldLinesRule.One;
                _input.multiline = _lines > FieldLinesRule.One;
                _input.verticalScrollerVisibility = ScrollerVisibility.Hidden;
                _box.EnableInClassList(Block + "--multiline", _input.multiline);
                Fit();
            }
        }
        public int LinesShown { get; private set; } = FieldLinesRule.One;
        [UxmlAttribute] public string Lift { get => _lift; set { _lift = Array.IndexOf(Lifts, value) >= 0 ? value : ""; TsParts.Option(_box, Block, "lift", Lifts, _lift); } }

        [UxmlAttribute]
        public string Error
        {
            get => _error;
            set
            {
                _error = value ?? "";
                _messageWords.text = _error;
                _box.EnableInClassList(Block + "--error", _error != "" || _state == "error");
                ShowParts();
            }
        }

        public TsIconButton AddAskTools(Action<string> send)
        {
            _send = send;
            _ask = AddTool(TsIcons.Mic, "", () => { if (FieldLinesRule.SendShown(Value)) SendNow(); });
            _ask.name = "ask";
            _ask.RegisterCallback<PointerDownEvent>(e =>
            {
                if (FieldLinesRule.SendShown(Value) || MicPressed == null) return;
                MicPressed.Invoke(e);
                e.StopPropagation();
            }, TrickleDown.TrickleDown);
            ShowParts();
            return _ask;
        }

        public event Action<PointerDownEvent> MicPressed;
        public TsIconButton AskTool => _ask;
        public bool SendShown => _ask != null && FieldLinesRule.SendShown(Value);

        public TsIconButton AddTool(string icon, string aria, Action clicked = null, bool bare = false)
        {
            var tool = new TsIconButton(icon, bare ? "plain" : "glass", "s", clicked) { tooltip = aria };
            tool.Context = "field";
            tool.AddToClassList(Block + "__tool");
            _box.AddToClassList(Block + "--tools");
            _tools.Add(tool);
            _tools.pickingMode = PickingMode.Ignore;
            return tool;
        }

        private void ShowParts()
        {
            bool loading = _state == "loading";
            bool button = _kind == "button";
            _input.style.display = button ? DisplayStyle.None : DisplayStyle.Flex;
            _wordsBox.style.display = button ? DisplayStyle.Flex : DisplayStyle.None;
            _filter.style.display = button ? DisplayStyle.Flex : DisplayStyle.None;
            bool tappable = button && _state != "disabled";
            if (tappable && _press == null) _press = TsTap.Hook(_box, () => Clicked?.Invoke());
            else if (!tappable && _press != null) { _press.Unhook(); _press = null; }
            if (button) ShowWords();
            _glass.style.display = _kind == "search" ? DisplayStyle.Flex : DisplayStyle.None;
            _spinner.style.display = loading ? DisplayStyle.Flex : DisplayStyle.None;
            _clear.style.display = !button && _ask == null && !loading && _state != "disabled" && !string.IsNullOrEmpty(_input.value) ? DisplayStyle.Flex : DisplayStyle.None;
            _message.style.display = _error != "" ? DisplayStyle.Flex : DisplayStyle.None;
            if (_ask == null) return;
            bool send = FieldLinesRule.SendShown(_input.value);
            _ask.Icon = send ? TsIcons.Send : TsIcons.Mic;
            _ask.Kind = send ? "main" : "glass";
            _ask.tooltip = AppWords.Get(send ? "vrec_send" : "vrec_mic");
        }

        private void SendNow()
        {
            string words = Value.Trim();
            Value = "";
            _send?.Invoke(words);
        }

        private void OnKey(KeyDownEvent e)
        {
            if (_ask == null || (e.keyCode != KeyCode.Return && e.keyCode != KeyCode.KeypadEnter)) return;
            if (!FieldLinesRule.ReturnSends(e.ctrlKey, e.commandKey, Value)) return;
            e.StopImmediatePropagation();
            SendNow();
        }

        private void Fit()
        {
            var text = _input.Q<TextElement>();
            var box = _input.Q(className: TextField.inputUssClassName);
            if (_input.panel == null || text == null || box == null) { _input.textEdition.placeholder = _placeholder; return; }
            var t = text.resolvedStyle;
            float room = box.contentRect.width - (t.paddingLeft + t.paddingRight + t.borderLeftWidth + t.borderRightWidth + t.marginLeft + t.marginRight);
            float full = text.MeasureTextSize(_placeholder, 0f, MeasureMode.Undefined, 0f, MeasureMode.Undefined).x;
            _input.textEdition.placeholder = FieldLinesRule.UseShort(full, room, _placeholderShort != "") ? _placeholderShort : _placeholder;
            if (_lines == FieldLinesRule.One || float.IsNaN(room) || room <= 0f) { LinesShown = FieldLinesRule.One; return; }
            float line = text.MeasureTextSize("A", 0f, MeasureMode.Undefined, 0f, MeasureMode.Undefined).y;
            float words = text.MeasureTextSize(string.IsNullOrEmpty(Value) ? "A" : Value, room, MeasureMode.Exactly, 0f, MeasureMode.Undefined).y;
            LinesShown = FieldLinesRule.Lines(words, line, _lines);
            float h = FieldLinesRule.Height(LinesShown, line, box.resolvedStyle.minHeight.value, box.resolvedStyle.paddingTop);
            if (!Mathf.Approximately(box.resolvedStyle.height, h)) box.style.height = h;
        }
    }
}
