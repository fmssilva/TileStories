// A system notice or toast: the app speaking about itself.
using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsNotice : VisualElement
    {
        public const string Block = "ts-message";
        public const string LookOption = "notice";
        public static readonly string[] Kinds = { "system", "toast" };
        public static readonly string[] Statuses = { "info", "warn", "ok" };
        public static readonly string[] Looks = { "disc", "edge", "tile" };

        private readonly TsStatusDot _disc = new("notice") { name = "status" };
        private readonly VisualElement _iconBox = new() { name = "icon", pickingMode = PickingMode.Ignore };
        private readonly TsIcon _icon = new() { name = "glyph" };
        private readonly VisualElement _text = new() { name = "text", pickingMode = PickingMode.Ignore };
        private readonly TsText _words = new("", "chip") { UnityBox = true, name = "words", pickingMode = PickingMode.Ignore, Weight = "bold" };
        private readonly TsText _sub = new("", "small") { UnityBox = true, name = "sub", pickingMode = PickingMode.Ignore };
        private readonly VisualElement _acts = new() { name = "actions", pickingMode = PickingMode.Ignore };
        private readonly TsIconButton _close;
        private readonly VisualElement _light = new() { name = "light", pickingMode = PickingMode.Ignore };
        private Action _closed;
        private string _kind = "system", _status = "info", _look = "";
        private Clickable _tap;

        public TsNotice() : this("") { }

        public TsNotice(string words, string kind = "system", string status = "info")
        {
            AddToClassList(Block);
            Add(TsParts.Frame());
            TsParts.Volume(this);
            _disc.AddToClassList(Block + "__status");
            Add(_disc);
            _iconBox.AddToClassList(Block + "__icon");
            _iconBox.Add(_icon);
            Add(_iconBox);
            _text.AddToClassList(Block + "__text");
            _words.AddToClassList(Block + "__words");
            _sub.AddToClassList(Block + "__sub");
            _text.Add(_words);
            _text.Add(_sub);
            Add(_text);
            _acts.AddToClassList(Block + "__acts");
            Add(_acts);
            _close = new TsIconButton("close", "plain", "s", () => _closed?.Invoke()) { name = "close" };
            _close.AddToClassList(Block + "__close");
            Add(_close);
            _light.AddToClassList(Block + "__light");
            _light.Add(new TsVolume { name = "volume" });
            Add(_light);
            Closed = null;
            Words = words;
            Kind = kind;
            Status = status;
            Icon = "";
            Sub = "";
            ShowActions();
            ApplyLook();
            RegisterCallback<AttachToPanelEvent>(_ => ApplyLook());
        }

        [UxmlAttribute] public string Words { get => _words.text; set => _words.text = value ?? ""; }
        [UxmlAttribute] public string Kind { get => _kind; set { _kind = Array.IndexOf(Kinds, value) >= 0 ? value : "system"; TsParts.Modifier(this, Block, Kinds, _kind); } }
        [UxmlAttribute] public string Status { get => _status; set { _status = Array.IndexOf(Statuses, value) >= 0 ? value : "info"; TsParts.Modifier(this, Block, Statuses, _status); _disc.Tone = _status; } }

        [UxmlAttribute]
        public string Sub
        {
            get => _sub.text;
            set
            {
                _sub.text = value ?? "";
                _sub.EnableInClassList(Block + "__sub--none", _sub.text == "");
            }
        }

        [UxmlAttribute]
        public string Icon
        {
            get => _icon.Key;
            set
            {
                _icon.Key = value ?? "";
                EnableInClassList(Block + "--icon", _icon.Key != "");
            }
        }

        [UxmlAttribute] public bool Compact { get => ClassListContains(Block + "--compact"); set { EnableInClassList(Block + "--compact", value); _words.Role = value ? "caption" : "chip"; } }

        [UxmlAttribute] public bool Wide { get => ClassListContains(Block + "--wide"); set => EnableInClassList(Block + "--wide", value); }

        [UxmlAttribute] public bool Stack { get => ClassListContains(Block + "--stack"); set => EnableInClassList(Block + "--stack", value); }

        [UxmlAttribute]
        public bool Below
        {
            get => ClassListContains(Block + "--below");
            set
            {
                EnableInClassList(Block + "--below", value);
                _acts.RemoveFromHierarchy();
                if (value) Insert(IndexOf(_light), _acts);
                else Insert(IndexOf(_close), _acts);
            }
        }

        public Action Closed
        {
            set
            {
                _closed = value;
                _close.EnableInClassList(Block + "__close--none", value == null);
            }
        }

        public TsIconButton CloseButton => _close;

        [UxmlAttribute]
        public string Look
        {
            get => _look;
            set
            {
                _look = Array.IndexOf(Looks, value) >= 0 ? value : "";
                ApplyLook();
            }
        }

        public string ShownLook => _look != "" ? _look : KitOptions.Notice.Of(this);

        public Action Tapped
        {
            set
            {
                if (_tap != null) this.RemoveManipulator(_tap);
                _tap = value != null ? new Clickable(value) : null;
                if (_tap != null) this.AddManipulator(_tap);
                focusable = value != null;
                EnableInClassList(Block + "--button", value != null);
            }
        }

        public VisualElement Actions => _acts;

        public TsButton AddAction(string words, Action clicked, string kind = "text")
        {
            var button = new TsButton(_kind == "system" && kind == "text" && !string.IsNullOrEmpty(words) ? "<u>" + words + "</u>" : words, kind, "s", clicked);
            button.AddToClassList(Block + "__act");
            if (_kind == "system") button.Tone = "system";
            _acts.Add(button);
            ShowActions();
            return button;
        }

        public void ApplyLook() => TsParts.Option(this, Block, LookOption, Looks, ShownLook);

        private void ShowActions() => _acts.EnableInClassList(Block + "__acts--none", _acts.childCount == 0);
    }
}
