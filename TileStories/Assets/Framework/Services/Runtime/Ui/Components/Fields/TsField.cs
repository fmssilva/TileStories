using System;
using System.Text;
using TileStories.LookKit;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Text field, search box and Field button: the kit's box, tools, clear X, message.
    // The Field button (MD-168, 184, 264, 480): the whole box one target, bold lead words + the rest fading under the filter icon by
    // their own alpha (FadeEdgeRule Mask, never a band), sized to its words; pressed 97 % sunk, chosen ring + accent words, open = chosen
    // + a crisp band of the accent ring outside it (AT-100), one line (md-22, AT-64/96; no notch: MD-481) + up; Size regular (the touch target) / compact 40 pt.
    // A dot in its words (Dot, the wall's spots: "all time . (dot) 6", md-02) wears the gold-dot token (DotToken, the tiles' gold dot).
    [UxmlElement]
    public partial class TsField : VisualElement
    {
        public const string Block = "ts-field";
        public static readonly string[] Kinds = { "text", "search", "button" };
        public static readonly string[] Sizes = { "regular", "compact" };
        public static readonly string[] Forms = { "plain", "outlined" };
        public static readonly string[] Contexts = { "content", "chrome" };
        public static readonly string[] Materials = { "glass", "solid" };
        public static readonly string[] States = { "focus", "error", "disabled", "loading" };
        public static readonly string[] Lifts = { "raised" };

        private readonly TsText _label = new("", "caption") { UnityBox = true, name = "label", pickingMode = PickingMode.Ignore, Weight = "bold" };
        private readonly VisualElement _box = new() { name = "box" };
        private readonly TsIcon _glass = new("search") { name = "glass" };
        private readonly TextField _input = new() { name = "input" };
        private readonly VisualElement _tools = new() { name = "tools", pickingMode = PickingMode.Ignore };
        private readonly TsIconButton _clear;
        private readonly TsSpinner _spinner = new() { name = "spinner" };
        private readonly VisualElement _message = new() { name = "message", pickingMode = PickingMode.Ignore };
        private readonly TsText _messageWords = new("", "caption") { UnityBox = true, pickingMode = PickingMode.Ignore, Weight = "bold" };
        private string _kind = "text", _form = "", _context = "content", _material = "", _state = "", _error = "", _lift = "";
        private string _placeholder = "", _placeholderShort = "";
        private int _lines = FieldLinesRule.One;
        private TsIconButton _ask;
        private readonly VisualElement _wordsBox = new() { name = "words-box", pickingMode = PickingMode.Ignore };
        private readonly TsText _words = new("", "body") { UnityBox = true, name = "words", pickingMode = PickingMode.Ignore, enableRichText = true };
        private readonly TsIcon _filter = new("sliders") { name = "filter" };
        private readonly Clickable _press;
        private string _lead = "", _rest = "", _size = "regular";
        private bool _chosen, _open;
        private Action<string> _send;

        public TsField() : this("text") { }

        public TsField(string kind, string placeholder = "")
        {
            AddToClassList(Block + "-group");
            _label.AddToClassList(Block + "__label");
            _box.AddToClassList(Block);
            _box.Add(TsParts.Frame());
            TsParts.Volume(_box);
            TsParts.Pill(_box);
            _box.RegisterCallback<CustomStyleResolvedEvent>(_ => TintOpenHalo());
            _glass.AddToClassList(Block + "__glass");
            _input.AddToClassList(Block + "__input");
            _placeholder = placeholder ?? "";
            _input.textEdition.placeholder = _placeholder;
            _input.textEdition.hidePlaceholderOnFocus = false;
            _tools.AddToClassList(Block + "__tools");
            _clear = new TsIconButton("close", "glass", "s", () => Value = "") { name = "clear" };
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
            _press = new Clickable(() => { if (_kind == "button" && _state != "disabled") Clicked?.Invoke(); });
            _message.AddToClassList(Block + "__msg");
            _message.Add(new TsIcon("info"));
            _message.Add(_messageWords);
            Add(_label);
            Add(_box);
            Add(_message);
            _input.RegisterValueChangedCallback(_ => { ShowParts(); Fit(); Changed?.Invoke(Value); });
            _input.RegisterCallback<GeometryChangedEvent>(_ => Fit());
            _input.RegisterCallback<KeyDownEvent>(OnKey, TrickleDown.TrickleDown);
            _input.RegisterCallback<FocusInEvent>(_ => _box.AddToClassList(Block + "--focused"));
            _input.RegisterCallback<FocusOutEvent>(_ => _box.RemoveFromClassList(Block + "--focused"));
            Kind = kind;
            Form = "";
            Context = "content";
            Size = "regular";
            ShowParts();
        }

        public event Action Clicked;
        public Label Words => _words;
        public TsIcon FilterIcon => _filter;
        public TsHalo OpenHalo { get; } = new() { Soft = true, Shape = TsHalo.Pill, name = "open-halo" };
        public const string OpenHaloToken = "--ts-field-open-halo";
        public ButtonStateRule.State ButtonState => ButtonStateRule.Of(_open, _chosen || _open);

        [UxmlAttribute] public string Lead { get => _lead; set { _lead = value ?? ""; ShowWords(); } }
        [UxmlAttribute] public string Rest { get => _rest; set { _rest = value ?? ""; ShowWords(); } }
        [UxmlAttribute] public string Size { get => _size; set { _size = Array.IndexOf(Sizes, value) >= 0 ? value : "regular"; TsParts.Modifier(_box, Block, Sizes, _size); } }
        [UxmlAttribute] public bool Chosen { get => _chosen; set { _chosen = value; ShowButtonState(); } }
        [UxmlAttribute] public bool Open { get => _open; set { _open = value; ShowButtonState(); } }
        public bool ShowPressed { get => _box.ClassListContains(TsParts.PressedClass); set => _box.EnableInClassList(TsParts.PressedClass, value); }
        public float FadeWidth => FadeEdgeRule.Width(0f, KitTheme.Number(TsScroll.FadeStripToken));
        public const char Dot = TsText.WallDotGlyph;
        public const string DotToken = TsText.WallDotToken;

        // `dot`: the dot's colour as RRGGBB (null: the words' own)
        public static string FadeMarkup(string lead, string rest, Func<string, float> widthOf, float room, float fade, string dot = null)
        {
            lead ??= "";
            rest ??= "";
            string all = lead + rest;
            float total = widthOf(Prefix(lead, rest, all.Length));
            var edges = float.IsNaN(room) || room <= 0f ? FadeEdges.None : FadeEdgeRule.Edges(0f, room, total);
            if (edges == FadeEdges.None) return Prefix(lead, rest, all.Length, dot);
            var sb = new StringBuilder();
            float before = 0f;
            for (int i = 0; i < all.Length; i++)
            {
                float after = widthOf(Prefix(lead, rest, i + 1));
                float a = FadeEdgeRule.AlphaAt((before + after) / 2f, room, edges, fade);
                if (i == 0 && lead.Length > 0) sb.Append("<b>");
                if (i == lead.Length && lead.Length > 0) sb.Append("</b>");
                string alpha = Mathf.RoundToInt(Mathf.Clamp01(a) * 255f).ToString("X2");
                sb.Append("<alpha=#").Append(alpha).Append('>');
                sb.Append(all[i] == '<' ? "<noparse><</noparse>" : all[i] == Dot && dot != null ? "<color=#" + dot + alpha + ">" + Dot + "</color>" : all[i].ToString());
                if (i == all.Length - 1 && i < lead.Length) sb.Append("</b>");
                before = after;
            }
            return sb.ToString();
        }

        public static float[] AlphasOf(string markup)
        {
            var found = new System.Collections.Generic.List<float>();
            int at = 0;
            while ((at = markup.IndexOf("<alpha=#", at, StringComparison.Ordinal)) >= 0)
            {
                found.Add(Convert.ToInt32(markup.Substring(at + 8, 2), 16) / 255f);
                at += 8;
            }
            return found.ToArray();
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
            _words.text = _words.panel == null
                ? Prefix(_lead, _rest, _lead.Length + _rest.Length, dot)
                : FadeMarkup(_lead, _rest, m => _words.MeasureTextSize(m, 0f, MeasureMode.Undefined, 0f, MeasureMode.Undefined).x, room, FadeWidth, dot);
        }

        private void ShowButtonState()
        {
            var state = ButtonState;
            _box.EnableInClassList(Block + "--chosen", ButtonStateRule.Strong(state));
            _box.EnableInClassList(Block + "--open", _open);
            _filter.Key = _open ? "up" : "sliders";
            if (ButtonStateRule.Lit(state) && OpenHalo.parent == null) _box.Insert(0, OpenHalo);
            if (!ButtonStateRule.Lit(state)) OpenHalo.RemoveFromHierarchy();
            TintOpenHalo();
        }

        private void TintOpenHalo()
        {
            if (!ThemeController.TryResolverFor(_box, out var theme)) return;
            if (theme.TryColour("--ts-accent-ring", out var ring)) OpenHalo.SoftColour = ring;
            if (theme.TryPixels(OpenHaloToken, out var band)) OpenHalo.BandWidth = band;
        }

        public event Action<string> Changed;

        public VisualElement Box => _box;
        public TextField Input => _input;
        public VisualElement Tools => _tools;
        public TsIconButton ClearButton => _clear;
        public VisualElement Message => _message;

        [UxmlAttribute] public string Kind { get => _kind; set { _kind = Array.IndexOf(Kinds, value) >= 0 ? value : "text"; TsParts.Modifier(_box, Block, Kinds, _kind); EnableInClassList(Block + "-group--button", _kind == "button"); ShowParts(); } }
        [UxmlAttribute] public string Form { get => _form; set { _form = Array.IndexOf(Forms, value) >= 0 ? value : ""; TsParts.Option(_box, Block, "form", Forms, _form); } }
        [UxmlAttribute] public string Context { get => _context; set { _context = Array.IndexOf(Contexts, value) >= 0 ? value : "content"; TsParts.Modifier(_box, Block, Contexts, _context); } }
        [UxmlAttribute] public string Material { get => _material; set { _material = Array.IndexOf(Materials, value) >= 0 ? value : ""; TsParts.Option(_box, Block, "material", Materials, _material); } }
        [UxmlAttribute] public string State { get => _state; set { _state = Array.IndexOf(States, value) >= 0 ? value : ""; TsParts.Modifier(_box, Block, States, _state); _input.SetEnabled(_state != "disabled"); ShowParts(); } }
        [UxmlAttribute] public string Value { get => _input.value; set { _input.value = value ?? ""; ShowParts(); } }
        [UxmlAttribute] public string Placeholder { get => _placeholder; set { _placeholder = value ?? ""; Fit(); } }
        // The short words the placeholder falls to when the long ones do not fit (DC-104; "" = none)
        [UxmlAttribute] public string PlaceholderShort { get => _placeholderShort; set { _placeholderShort = value ?? ""; Fit(); } }
        // The placeholder shown now: the long words or, when they do not fit, the short
        public string PlaceholderShown => _input.textEdition.placeholder;
        // Up to how many lines the field grows (1, or FieldLinesRule.UpTo: Enter a new line, the device keyboard multiline)
        [UxmlAttribute]
        public int Lines
        {
            get => _lines;
            set
            {
                _lines = value > FieldLinesRule.One ? FieldLinesRule.UpTo : FieldLinesRule.One;
                _input.multiline = _lines > FieldLinesRule.One;
                _input.verticalScrollerVisibility = ScrollerVisibility.Hidden; // grows to 3 lines, then scrolls by touch
                _box.EnableInClassList(Block + "--multiline", _input.multiline);
                Fit();
            }
        }
        // The lines the words take now (1.._lines)
        public int LinesShown { get; private set; } = FieldLinesRule.One;
        // Raised (DC-100 a): lifted off a lit panel with its glass volume; Premium only, Playful keeps its outlined field (DC-102)
        [UxmlAttribute] public string Lift { get => _lift; set { _lift = Array.IndexOf(Lifts, value) >= 0 ? value : ""; TsParts.Option(_box, Block, "lift", Lifts, _lift); } }
        [UxmlAttribute] public string LabelWords { get => _label.text; set { _label.text = value ?? ""; ShowParts(); } }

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

        // The ask tools (DC-68, DC-93): one disc, the mic while the field is empty, Send (the plane on the main disc) once it holds words;
        // Send hands the words on and empties the field. The mic's touch is the client's (the Voice recorder takes it from MicPressed).
        public TsIconButton AddAskTools(Action<string> send)
        {
            _send = send;
            _ask = AddTool("mic", "", () => { if (FieldLinesRule.SendShown(Value)) SendNow(); });
            _ask.name = "ask";
            // the client takes the finger: the button's own press would capture it and keep the recorder from the move and the lift
            _ask.RegisterCallback<PointerDownEvent>(e =>
            {
                if (FieldLinesRule.SendShown(Value) || MicPressed == null) return;
                MicPressed.Invoke(e);
                e.StopPropagation();
            }, TrickleDown.TrickleDown);
            ShowParts();
            return _ask;
        }

        // A finger down on the mic (the ask tools while the field is empty)
        public event Action<PointerDownEvent> MicPressed;
        public TsIconButton AskTool => _ask;
        public bool SendShown => _ask != null && FieldLinesRule.SendShown(Value);

        public TsIconButton AddTool(string icon, string aria, Action clicked = null)
        {
            var tool = new TsIconButton(icon, "glass", "s", clicked) { tooltip = aria };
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
            if (button) _box.AddManipulator(_press); else _box.RemoveManipulator(_press);
            if (button) ShowWords();
            _glass.style.display = _kind == "search" ? DisplayStyle.Flex : DisplayStyle.None;
            _label.style.display = _kind == "text" && _label.text != "" ? DisplayStyle.Flex : DisplayStyle.None;
            _spinner.style.display = loading ? DisplayStyle.Flex : DisplayStyle.None;
            _clear.style.display = !button && _ask == null && !loading && _state != "disabled" && !string.IsNullOrEmpty(_input.value) ? DisplayStyle.Flex : DisplayStyle.None;
            _message.style.display = _error != "" ? DisplayStyle.Flex : DisplayStyle.None;
            if (_ask == null) return;
            bool send = FieldLinesRule.SendShown(_input.value);
            _ask.Icon = send ? "send" : "mic";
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

        // The placeholder that fits and the lines the words take, measured on a panel only (20 S1)
        private void Fit()
        {
            var text = _input.Q<TextElement>();
            var box = _input.Q(className: TextField.inputUssClassName);
            if (_input.panel == null || text == null || box == null) { _input.textEdition.placeholder = _placeholder; return; }
            // - DC-104: the room is the words' own box (the input less the text's padding, border and margin), never the input's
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
