// A system notice or toast: the app speaking about itself.
// Level 4 (U-CL KIT-U4B, AT-268): the plate wears its pick (a system notice the inverse tone, its state halo the state's colour); the
// state disc is the level-3 status disc carrying the icon; two actions wear the same neutral face (Column: the soft tonal face, stacked); an Eyebrow over the words (U-WC2-8d). Its tap goes through TsTap.
using System;
using System.Linq;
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

        public const string NeutralAct = "glass", ColumnAct = "tonal";

        private readonly TsStatusDot _disc = new("disc") { name = "status" };
        private readonly VisualElement _strip = new() { name = "strip", pickingMode = PickingMode.Ignore };
        private readonly VisualElement _text = new() { name = "text", pickingMode = PickingMode.Ignore };
        private readonly TsText _eyebrow = new("", "eyebrow") { UnityBox = true, name = "eyebrow", pickingMode = PickingMode.Ignore };
        private readonly TsText _words = new("", "chip-label") { UnityBox = true, name = "words", pickingMode = PickingMode.Ignore };
        private readonly TsText _sub = new("", "small") { UnityBox = true, name = "sub", pickingMode = PickingMode.Ignore };
        private readonly VisualElement _acts = new() { name = "actions", pickingMode = PickingMode.Ignore };
        private readonly TsIconButton _close;
        private Action _closed;
        private string _kind = "system", _status = "info", _look = "";
        private TsTap _tap;

        public TsNotice() : this("") { }

        public TsNotice(string words, string kind = "system", string status = "info")
        {
            AddToClassList(Block);
            ButtonStates.Hook(this, Plate);
            _strip.AddToClassList(Block + "__strip");
            TsParts.Volume(_strip);
            Add(_strip);
            _disc.AddToClassList(Block + "__status");
            Add(_disc);
            _text.AddToClassList(Block + "__text");
            _words.AddToClassList(Block + "__words");
            _sub.AddToClassList(Block + "__sub");
            _eyebrow.AddToClassList(Block + "__eyebrow");
            _text.Add(_eyebrow);
            _text.Add(_words);
            _text.Add(_sub);
            Add(_text);
            _acts.AddToClassList(Block + "__acts");
            Add(_acts);
            _close = new TsIconButton(TsIcons.Close, clicked: () => _closed?.Invoke()) { Act = TsIconButton.QuietAct, Minor = true, name = "close" };
            _close.AddToClassList(Block + "__close");
            Add(_close);
            Closed = null;
            Words = words;
            Kind = kind;
            Status = status;
            Icon = "";
            Sub = "";
            Eyebrow = "";
            ShowActions();
            ApplyLook();
            RegisterCallback<AttachToPanelEvent>(_ => ApplyLook());
        }

        [UxmlAttribute] public string Words { get => _words.text; set => _words.text = value ?? ""; }
        [UxmlAttribute] public string Kind { get => _kind; set { _kind = Array.IndexOf(Kinds, value) >= 0 ? value : "system"; TsParts.Modifier(this, Block, Kinds, _kind); Plate(); } }
        [UxmlAttribute] public string Status { get => _status; set { _status = Array.IndexOf(Statuses, value) >= 0 ? value : "info"; TsParts.Modifier(this, Block, Statuses, _status); _disc.Tone = _status; Plate(); } }

        private void Plate()
        {
            if (_kind == "system") TsSurface.Wear(this, ComponentPicks.Of(this, ComponentPicks.NoticePlate), "m", _status);
            else TsSurface.Wear(this, ComponentPicks.Of(this, ComponentPicks.ToastPlate), "m");
            TsSurface.Wear(_strip, ComponentPicks.Of(this, ComponentPicks.NoticePlate).Chosen(), "m", _status);
        }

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
        public string Eyebrow
        {
            get => _eyebrow.text;
            set
            {
                _eyebrow.text = value ?? "";
                _eyebrow.style.display = _eyebrow.text == "" ? DisplayStyle.None : DisplayStyle.Flex;
            }
        }

        [UxmlAttribute]
        public string Icon
        {
            get => _disc.Icon;
            set
            {
                _disc.Icon = value ?? "";
                EnableInClassList(Block + "--icon", _disc.Icon != "");
            }
        }

        [UxmlAttribute] public bool Compact { get => ClassListContains(Block + "--compact"); set { EnableInClassList(Block + "--compact", value); _words.Role = value ? "caption-label" : "chip-label"; } }

        [UxmlAttribute] public bool Wide { get => ClassListContains(Block + "--wide"); set => EnableInClassList(Block + "--wide", value); }

        [UxmlAttribute] public bool Stack { get => ClassListContains(Block + "--stack"); set => EnableInClassList(Block + "--stack", value); }

        [UxmlAttribute] public bool Column { get => ClassListContains(Block + "--column"); set { EnableInClassList(Block + "--column", value); if (value) Stack = true; if (_kind == "system") SystemActs(); } }

        [UxmlAttribute]
        public bool Below
        {
            get => ClassListContains(Block + "--below");
            set
            {
                EnableInClassList(Block + "--below", value);
                _acts.RemoveFromHierarchy();
                if (value) Add(_acts);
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
                _tap?.Unhook();
                _tap = value != null ? TsTap.Hook(this, value) : null;
                focusable = value != null;
                EnableInClassList(Block + "--button", value != null);
            }
        }

        public VisualElement Actions => _acts;

        public TsButton AddAction(string words, Action clicked, string act = TsButton.QuietAct)
        {
            var button = new TsButton(words, TsButton.KindOf(act), clicked: clicked) { Minor = true, name = "act-" + _acts.childCount };
            button.AddToClassList(Block + "__act");
            button.EnableInClassList(Block + "__act--first", _acts.childCount == 0);
            _acts.Add(button);
            if (_kind == "system") SystemActs();
            ShowActions();
            return button;
        }

        private void SystemActs()
        {
            bool one = _acts.childCount == 1;
            foreach (var b in _acts.Children().OfType<TsButton>())
            {
                string bare = b.Words.Replace("<u>", "").Replace("</u>", "");
                b.Kind = one ? "text" : Column ? ColumnAct : NeutralAct;
                b.Tone = one ? "system" : "";
                b.Words = one && bare != "" ? "<u>" + bare + "</u>" : bare;
            }
        }

        public void ApplyLook() => TsParts.Option(this, Block, LookOption, Looks, ShownLook);

        private void ShowActions() => _acts.EnableInClassList(Block + "__acts--none", _acts.childCount == 0);
    }
}
