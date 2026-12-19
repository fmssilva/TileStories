// The Mini: the card's small sheet at the screen's foot, the guide's controls with it.
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public class TsMini : TsPanel
    {
        public new const string Block = "ts-mini";

        private readonly TsIconButton _close = new("close", "glass", "s") { name = "mini-close" };
        private readonly TsPressable _open = new(Block + "__open") { name = "mini-open" };
        private readonly VisualElement _pic = new() { name = "mini-pic", pickingMode = PickingMode.Ignore };
        private readonly TsText _title = new("", "chip") { UnityBox = true, name = "mini-title", pickingMode = PickingMode.Ignore, Weight = "bold", Ellipsis = true };
        private readonly TsText _sub = new("", "small") { UnityBox = true, name = "mini-sub", pickingMode = PickingMode.Ignore, Ellipsis = true };
        private readonly VisualElement _controls = new() { name = "mini-controls" };
        private readonly TsIconButton _end = new("pin", "glass", "s") { name = "mini-end" };
        private readonly TsText _caption = new("", "caption") { UnityBox = true, name = "mini-caption", pickingMode = PickingMode.Ignore };
        private readonly VisualElement _foot = new() { name = "mini-foot" };
        private readonly TsPressable _pop = new(Block + "__pop") { name = "mini-pop" };
        private readonly VisualElement _popPic = new() { name = "mini-pop-pic", pickingMode = PickingMode.Ignore };
        private readonly TsText _popEyebrow = new("", "small") { UnityBox = true, name = "mini-pop-eyebrow", pickingMode = PickingMode.Ignore };
        private readonly TsText _popTitle = new("", "chip") { UnityBox = true, name = "mini-pop-title", pickingMode = PickingMode.Ignore, Weight = "bold" };
        private Action _endTapped;

        public TsMini() : base("glass")
        {
            AddToClassList(Block);
            var row = new VisualElement { name = "mini-row" };
            row.AddToClassList(Block + "__row");
            _close.AddToClassList(Block + "__close");
            _close.clicked += () => CloseTapped?.Invoke();
            row.Add(_close);
            _pic.AddToClassList(Block + "__pic");
            TsMediaFrame.Thumb(_pic, "s");
            _open.Add(_pic);
            var words = new VisualElement { pickingMode = PickingMode.Ignore };
            words.AddToClassList(Block + "__words");
            _title.AddToClassList(Block + "__title");
            _sub.AddToClassList(Block + "__sub");
            words.Add(_title);
            words.Add(_sub);
            _open.Add(words);
            _open.clicked += () => OpenTapped?.Invoke();
            row.Add(_open);
            _controls.AddToClassList(Block + "__controls");
            row.Add(_controls);
            _end.AddToClassList(Block + "__end");
            _end.clicked += () => _endTapped?.Invoke();
            row.Add(_end);
            Add(row);
            _foot.AddToClassList(Block + "__foot");
            Add(_foot);
            _caption.AddToClassList(Block + "__caption");
            Add(_caption);
            TsSurface.Wear(_pop, "card", "s");
            Pick = ComponentPicks.MiniBody;
            _popPic.AddToClassList(Block + "__pop-pic");
            TsMediaFrame.Thumb(_popPic, "s", false);
            _pop.Add(_popPic);
            var popWords = new VisualElement { pickingMode = PickingMode.Ignore };
            popWords.AddToClassList(Block + "__pop-words");
            _popEyebrow.AddToClassList(Block + "__pop-eyebrow");
            _popTitle.AddToClassList(Block + "__pop-title");
            popWords.Add(_popEyebrow);
            popWords.Add(_popTitle);
            _pop.Add(popWords);
            _pop.clicked += () => PopTapped?.Invoke();
            Add(_pop);
            Clear();
        }

        public event Action CloseTapped, OpenTapped, PopTapped;

        public TsIconButton CloseButton => _close;
        public Button OpenButton => _open;
        public VisualElement Controls => _controls;
        public VisualElement Foot => _foot;
        public TsIconButton EndButton => _end;
        public Button PopButton => _pop;
        public Label CaptionLabel => _caption;
        public Label TitleLabel => _title;
        public Label SubLabel => _sub;
        public VisualElement Pic => _pic;

        public static void DressMark(VisualElement mark)
        {
            mark.AddToClassList(Block + "__mark");
            ButtonStates.Hook(mark, () => ButtonStates.Wear(mark, mark, ButtonStateRule.PickPrefix + "disc-light", size: "round"));
        }
        public bool PopShown => _pop.style.display == DisplayStyle.Flex;
        public bool CaptionShown => _caption.style.display == DisplayStyle.Flex;
        public bool Up { get => ClassListContains(Block + "--above"); set => EnableInClassList(Block + "--above", value); }
        public bool PopAsMedia { get => ClassListContains(Block + "--pop-media"); set => EnableInClassList(Block + "--pop-media", value); }

        public void Name(string title, string sub, Texture2D photo)
        {
            _title.text = title ?? "";
            _sub.text = sub ?? "";
            _sub.style.display = string.IsNullOrEmpty(sub) ? DisplayStyle.None : DisplayStyle.Flex;
            _pic.style.backgroundImage = photo != null ? new StyleBackground(photo) : new StyleBackground(StyleKeyword.None);
            _pic.style.display = photo != null ? DisplayStyle.Flex : DisplayStyle.None;
        }

        public void Caption(string words)
        {
            _caption.text = words ?? "";
            _caption.style.display = string.IsNullOrEmpty(words) ? DisplayStyle.None : DisplayStyle.Flex;
        }

        public void End(string icon, string tooltip, Action tapped)
        {
            _end.style.display = string.IsNullOrEmpty(icon) ? DisplayStyle.None : DisplayStyle.Flex;
            if (!string.IsNullOrEmpty(icon)) _end.Icon = icon;
            _end.tooltip = tooltip ?? "";
            _endTapped = tapped;
        }

        public void Pop(Texture2D picture, string eyebrow, string title)
        {
            _pop.style.display = picture == null && string.IsNullOrEmpty(title) ? DisplayStyle.None : DisplayStyle.Flex;
            _popPic.style.backgroundImage = picture != null ? new StyleBackground(picture) : new StyleBackground(StyleKeyword.None);
            _popEyebrow.text = eyebrow ?? "";
            _popTitle.text = title ?? "";
        }

        public void Guide(TsAvatarButton azu, string eyebrow, string words, Action up)
        {
            _close.style.display = DisplayStyle.None;
            Name(words, "", null);
            if (_eyebrow == null)
            {
                _eyebrow = new TsText("", "eyebrow") { UnityBox = true, name = "mini-eyebrow", pickingMode = PickingMode.Ignore, Gold = true, Caps = true };
                _eyebrow.AddToClassList(Block + "__eyebrow");
                _title.parent.Insert(0, _eyebrow);
            }
            _eyebrow.text = eyebrow ?? "";
            if (azu != null && azu.parent != _close.parent)
            {
                azu.AddToClassList(Block + "__azu");
                _close.parent.Insert(0, azu);
            }
            _controls.Clear();
            _controls.Add(new TsChevron(TsChevron.Up, TsChevron.Secondary, up) { name = "mini-up" });
        }
        private TsText _eyebrow;

        public void ShowFoot(bool on) => _foot.style.display = on ? DisplayStyle.Flex : DisplayStyle.None;

        public void Clear()
        {
            _foot.Clear();
            ShowFoot(false);
            Name("", "", null);
            Caption("");
            Pop(null, "", "");
            End(null, "", null);
            _controls.Clear();
        }
    }
}
