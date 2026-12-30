// The media tile: one picture tile for every grid and strip.
// Flush: no rounding, it fills its parent (a hero's picture). Corner: an icon function in the accent disc at its foot right, animated.
// Live frames replace the still: a model's clear backdrop never shows the picture under it.
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsMediaTile : VisualElement
    {
        public const string Block = "ts-media-tile";
        public static readonly string[] Shapes = { "square", "big", "wide", "tall" };
        public static readonly string[] Sizes = { "m", "s" };

        public VisualElement Picture { get; }
        public VisualElement Live { get; }
        public TsBadge Chip { get; }
        public TsBadge Tag { get; }
        public TsIconButton Play { get; private set; }
        public TsIconButton Full { get; private set; }
        public VisualElement Wide { get; private set; }
        public TsText WideLine { get; private set; }
        public TsText WideTitle { get; private set; }
        public TsStatusDot WallDot { get; private set; }
        public VisualElement CornerDisc { get; private set; }
        public TsAnimatedIcon CornerIcon { get; private set; }

        public event Action Tapped;
        public event Action FullTapped;
        public TsTap Answer { get; }

        private string _shape = "square", _size = "m";

        public TsMediaTile()
        {
            name = Block;
            AddToClassList(Block);
            Answer = TsTap.Hook(this, () => Tapped?.Invoke());
            Picture = new VisualElement { name = "picture", pickingMode = PickingMode.Ignore };
            Picture.AddToClassList(Block + "__picture");
            Add(Picture);
            Live = new VisualElement { name = "live", pickingMode = PickingMode.Ignore };
            Live.AddToClassList(Block + "__live");
            Add(Live);
            ShowLive(null);
            Tag = new TsBadge("") { name = "tag" };
            Tag.AddToClassList(Block + "__tag");
            Add(Tag);
            Chip = new TsBadge("") { name = "chip" };
            Chip.AddToClassList(Block + "__chip");
            Add(Chip);
            ShowTag("");
            ShowChip("", ""); // no words, no chip: an empty badge drew a dark blob at the tile's foot
        }

        [UxmlAttribute] public string Shape { get => _shape; set { _shape = Array.IndexOf(Shapes, value) >= 0 ? value : "square"; EnableInClassList(Block + "--big", _shape == "big"); EnableInClassList(Block + "--wide", _shape == "wide"); if (Wide != null) Wide.style.display = _shape == "wide" ? DisplayStyle.Flex : DisplayStyle.None; } }

        [UxmlAttribute] public string Size { get => _size; set { _size = Array.IndexOf(Sizes, value) >= 0 ? value : "m"; EnableInClassList(Block + "--s", _size == "s"); } }

        [UxmlAttribute] public bool Stage { get => ClassListContains(Block + "--stage"); set => EnableInClassList(Block + "--stage", value); }

        [UxmlAttribute] public bool Flush { get => ClassListContains(Block + "--flush"); set => EnableInClassList(Block + "--flush", value); }

        [UxmlAttribute] public string Corner
        {
            get => CornerIcon?.Glyph ?? "";
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    CornerDisc?.RemoveFromHierarchy();
                    return;
                }
                if (CornerDisc == null)
                {
                    CornerDisc = new VisualElement { name = "corner", pickingMode = PickingMode.Ignore };
                    CornerDisc.AddToClassList(Block + "__corner");
                    CornerIcon = new TsAnimatedIcon(value) { pickingMode = PickingMode.Ignore };
                    CornerDisc.Add(CornerIcon);
                }
                CornerIcon.Glyph = value;
                Add(CornerDisc);
                CornerIcon.Play();
            }
        }

        [UxmlAttribute] public bool Mark { get => ClassListContains(Block + "--mark"); set { EnableInClassList(Block + "--mark", value); } }

        public void SetPicture(Texture2D picture, Vector2? focus = null)
        {
            Picture.style.backgroundImage = picture != null ? new StyleBackground(picture) : new StyleBackground(StyleKeyword.None);
            EnableInClassList(Block + "--no-picture", picture == null);
            var f = focus ?? new Vector2(0.5f, 0.5f);
            Picture.style.backgroundPositionX = new BackgroundPosition(BackgroundPositionKeyword.Left, Length.Percent(Mathf.Clamp01(f.x) * 100f));
            Picture.style.backgroundPositionY = new BackgroundPosition(BackgroundPositionKeyword.Top, Length.Percent(Mathf.Clamp01(f.y) * 100f));
        }

        public void ShowChip(string words, string icon)
        {
            Chip.Words = words ?? "";
            Chip.Icon = icon ?? "";
            Chip.style.display = string.IsNullOrEmpty(words) ? DisplayStyle.None : DisplayStyle.Flex;
        }

        public void ShowTag(string words, string icon = TsIcons.Animate)
        {
            Tag.Words = words ?? "";
            Tag.Icon = string.IsNullOrEmpty(words) ? "" : icon;
            Tag.style.display = string.IsNullOrEmpty(words) ? DisplayStyle.None : DisplayStyle.Flex;
        }

        public void ShowLive(Texture frames)
        {
            Live.style.backgroundImage = frames is RenderTexture rt ? new StyleBackground(Background.FromRenderTexture(rt))
                : frames is Texture2D t ? new StyleBackground(t) : new StyleBackground(StyleKeyword.None);
            Live.style.display = frames != null ? DisplayStyle.Flex : DisplayStyle.None;
            Picture.style.visibility = frames != null ? Visibility.Hidden : Visibility.Visible;
            Live.MarkDirtyRepaint();
        }

        public void Gallery(bool play, bool full, bool wallDot, string wideLine = "", string wideTitle = "")
        {
            Parts();
            AddToClassList(Block + "--gallery");
            Play.style.display = play ? DisplayStyle.Flex : DisplayStyle.None;
            Full.style.display = full ? DisplayStyle.Flex : DisplayStyle.None;
            Wide.style.display = _shape == "wide" ? DisplayStyle.Flex : DisplayStyle.None;
            WideLine.Words = wideLine ?? "";
            WideTitle.Words = wideTitle ?? "";
            WallDot.style.display = wallDot ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private void Parts()
        {
            if (Play != null) return;
            Play = new TsIconButton(TsIcons.Play) { Lead = true, name = "play", pickingMode = PickingMode.Ignore, focusable = false };
            Play.AddToClassList(Block + "__play");
            Add(Play);
            Full = new TsIconButton(TsIcons.FullScreen, clicked: () => FullTapped?.Invoke()) { Minor = true, name = "full" };
            Full.AddToClassList(Block + "__full");
            Add(Full);
            Wide = new VisualElement { name = "wide", pickingMode = PickingMode.Ignore };
            Wide.AddToClassList(Block + "__wide");
            var words = new VisualElement { name = "wide-words", pickingMode = PickingMode.Ignore };
            words.AddToClassList(Block + "__wide-words");
            WideLine = new TsText("", "eyebrow") { name = "wide-line", pickingMode = PickingMode.Ignore };
            WideLine.AddToClassList(Block + "__wide-line");
            WideTitle = new TsText("", "body") { name = "wide-title", pickingMode = PickingMode.Ignore, Ellipsis = true };
            WideTitle.AddToClassList(Block + "__wide-title");
            words.Add(WideLine);
            words.Add(WideTitle);
            Wide.Add(words);
            var play = new TsIconButton(TsIcons.Play) { Act = TsIconButton.MainAct, name = "wide-play", pickingMode = PickingMode.Ignore, focusable = false };
            play.AddToClassList(Block + "__wide-play");
            Wide.Add(play);
            Add(Wide);
            Play.Query<VisualElement>().ForEach(e => e.pickingMode = PickingMode.Ignore);
            play.Query<VisualElement>().ForEach(e => e.pickingMode = PickingMode.Ignore);
            WallDot = new TsStatusDot("wall") { name = "wall-dot" };
            WallDot.AddToClassList(Block + "__wall-dot");
            Add(WallDot);
            RegisterCallback<GeometryChangedEvent>(_ => PlacePlay());
            Play.RegisterCallback<GeometryChangedEvent>(_ => PlacePlay());
        }

        private void PlacePlay()
        {
            if (Play == null || Play.resolvedStyle.display != DisplayStyle.Flex || float.IsNaN(layout.height) || Play.layout.height <= 0f) return;
            float h = layout.height, half = Play.layout.height * 0.5f, edge = Chip.layout.y;
            bool chipOnTop = Chip.resolvedStyle.display == DisplayStyle.Flex && !Mark && Chip.layout.height > 0f;
            float centre = h * 0.5f;
            if (chipOnTop) centre = Mathf.Min(Mathf.Max(centre, Chip.layout.yMax + edge + half), Mathf.Max(centre, h - edge - half));
            if (Mathf.Abs(Play.resolvedStyle.top - centre) > 0.5f) Play.style.top = centre;
        }
    }
}
