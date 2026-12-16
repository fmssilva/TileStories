using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Mini: the card's small sheet at the screen's foot, the guide's controls with it.
    // The Mini (the Lab's card/mini-player.js, App > 1.2.4 Mini player): a glass panel in the action bar's place. Row 1: X, the photo and
    // name (a tap opens the card on the screen), the face's controls (the guide's capsule and -10 s; the card's audio play), the trailing
    // button (put on the wall / back: hidden until the card can stand on the wall). Row 2: the caption, only while the guide speaks. Above:
    // the picture box of the step being told (a tap opens the card at its block). It draws what a face writes in it and owns no state.
    public class TsMini : TsPanel
    {
        public new const string Block = "ts-mini";

        private readonly TsIconButton _close = new("close", "glass", "s") { name = "mini-close" };
        private readonly Button _open = new() { name = "mini-open" };
        private readonly VisualElement _pic = new() { name = "mini-pic", pickingMode = PickingMode.Ignore };
        private readonly TsText _title = new("", "chip") { UnityBox = true, name = "mini-title", pickingMode = PickingMode.Ignore, Weight = "bold", Ellipsis = true };
        private readonly TsText _sub = new("", "small") { UnityBox = true, name = "mini-sub", pickingMode = PickingMode.Ignore, Ellipsis = true };
        private readonly VisualElement _controls = new() { name = "mini-controls" };
        private readonly TsIconButton _end = new("pin", "glass", "s") { name = "mini-end" };
        private readonly TsText _caption = new("", "caption") { UnityBox = true, name = "mini-caption", pickingMode = PickingMode.Ignore };
        private readonly VisualElement _foot = new() { name = "mini-foot" };
        private readonly Button _pop = new() { name = "mini-pop" };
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
            _open.RemoveFromClassList(Button.ussClassName);
            _open.AddToClassList(Block + "__open");
            _pic.AddToClassList(Block + "__pic");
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
            _pop.RemoveFromClassList(Button.ussClassName);
            _pop.AddToClassList(Block + "__pop");
            TsSurface.Wear(_pop, "card", "s");
            _popPic.AddToClassList(Block + "__pop-pic");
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
        // Row 1's foot: a face's line under the row (a Media item's time bar with its chapter marks, MD-389); empty = hidden
        public VisualElement Foot => _foot;
        public TsIconButton EndButton => _end;
        public Button PopButton => _pop;
        public Label CaptionLabel => _caption;
        public Label TitleLabel => _title;
        public Label SubLabel => _sub;
        public VisualElement Pic => _pic;
        public bool PopShown => _pop.style.display == DisplayStyle.Flex;
        public bool CaptionShown => _caption.style.display == DisplayStyle.Flex;
        public bool Up { get => ClassListContains(Block + "--above"); set => EnableInClassList(Block + "--above", value); }
        // The picture box as the guide's small media panel above the Mini at the right (Mini only, the camera clear: WP-110), else the chip
        public bool PopAsMedia { get => ClassListContains(Block + "--pop-media"); set => EnableInClassList(Block + "--pop-media", value); }

        // Row 1's name and its quiet line under it ("" none); the photo (null: none)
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

        // The trailing button: an icon, its words for a screen reader, its tap; null icon hides it
        public void End(string icon, string tooltip, Action tapped)
        {
            _end.style.display = string.IsNullOrEmpty(icon) ? DisplayStyle.None : DisplayStyle.Flex;
            if (!string.IsNullOrEmpty(icon)) _end.Icon = icon;
            _end.tooltip = tooltip ?? "";
            _endTapped = tapped;
        }

        // The step's picture box above the Mini (null hides it)
        public void Pop(Texture2D picture, string eyebrow, string title)
        {
            _pop.style.display = picture == null && string.IsNullOrEmpty(title) ? DisplayStyle.None : DisplayStyle.Flex;
            _popPic.style.backgroundImage = picture != null ? new StyleBackground(picture) : new StyleBackground(StyleKeyword.None);
            _popEyebrow.text = eyebrow ?? "";
            _popTitle.text = title ?? "";
        }

        // Show or hide row 1's foot (what is in it is the face's)
        public void ShowFoot(bool on) => _foot.style.display = on ? DisplayStyle.Flex : DisplayStyle.None;

        // Nothing drawn: no caption, no picture box, no controls, no foot, no trailing button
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
