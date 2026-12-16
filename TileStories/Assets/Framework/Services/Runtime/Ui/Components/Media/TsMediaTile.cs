// The media tile: one picture tile for every media grid, card and strip.
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The media tile (MD-141, 156, 353; AT-170): a picture cropped round its focus (none = the middle), the moving frames over it (Live),
    // a kind chip (the Badge's tag: the light plate, or the dark glass as a mark) at its foot -- at its top in the Gallery form (md-01) --
    // and a tag at its top ("Playing", the dark glass); the whole tile one tap. Shape: square, big, wide (the audio row: its cover, kind
    // line, title and the accent Play) or tall; the Gallery form's parts (built on the first Form call): the video's Play disc in the
    // middle, the big tile's Full disc at its corner, the gold dot (TsStatusDot wall). Stage: a 3D or 360 stands on the beige stage
    // (MD-679). Size m (the large radius) or s (the medium radius: the card's tiles, md-25). Data-agnostic: Media's MediaTileView binds it.
    [UxmlElement]
    public partial class TsMediaTile : VisualElement
    {
        public const string Block = "ts-media-tile";
        public static readonly string[] Shapes = { "square", "big", "wide", "tall" };
        public static readonly string[] Sizes = { "m", "s" };

        public VisualElement Picture { get; }
        // The moving frames over the picture (a loop's video, a 3D or 360 rendered), hidden while none
        public VisualElement Live { get; }
        public TsBadge Chip { get; }
        public TsBadge Tag { get; }
        public TsIconButton Play { get; private set; }
        public TsIconButton Full { get; private set; }
        public VisualElement Wide { get; private set; }
        public TsText WideLine { get; private set; }
        public TsText WideTitle { get; private set; }
        public TsStatusDot WallDot { get; private set; }

        public event Action Tapped;
        // The big tile's Full disc was tapped (the item's Full view)
        public event Action FullTapped;

        private string _shape = "square", _size = "m";

        public TsMediaTile()
        {
            name = Block;
            AddToClassList(Block);
            this.AddManipulator(new Clickable(() => Tapped?.Invoke()));
            Picture = new VisualElement { name = "picture", pickingMode = PickingMode.Ignore };
            Picture.AddToClassList(Block + "__picture");
            Add(Picture);
            Live = new VisualElement { name = "live", pickingMode = PickingMode.Ignore };
            Live.AddToClassList(Block + "__live");
            Add(Live);
            ShowLive(null);
            Tag = new TsBadge("", "tag") { name = "tag", Glass = true };
            Tag.AddToClassList(Block + "__tag");
            Add(Tag);
            Chip = new TsBadge("", "tag") { name = "chip" };
            Chip.AddToClassList(Block + "__chip");
            Add(Chip);
            ShowTag("");
        }

        [UxmlAttribute] public string Shape { get => _shape; set { _shape = Array.IndexOf(Shapes, value) >= 0 ? value : "square"; EnableInClassList(Block + "--big", _shape == "big"); EnableInClassList(Block + "--wide", _shape == "wide"); if (Wide != null) Wide.style.display = _shape == "wide" ? DisplayStyle.Flex : DisplayStyle.None; } }

        [UxmlAttribute] public string Size { get => _size; set { _size = Array.IndexOf(Sizes, value) >= 0 ? value : "m"; EnableInClassList(Block + "--s", _size == "s"); } }

        [UxmlAttribute] public bool Stage { get => ClassListContains(Block + "--stage"); set => EnableInClassList(Block + "--stage", value); }

        // The mark (4+ columns, the dock: the chip's glyph and a time on the dark glass at the foot, md-02)
        [UxmlAttribute] public bool Mark { get => ClassListContains(Block + "--mark"); set { EnableInClassList(Block + "--mark", value); Chip.Glass = value; } }

        // The picture, cropped round its focus (0..1 each; null = the middle)
        public void SetPicture(Texture2D picture, Vector2? focus = null)
        {
            Picture.style.backgroundImage = picture != null ? new StyleBackground(picture) : new StyleBackground(StyleKeyword.None);
            // - no picture: the wide row drops its cover slot (U-CL A5 defect 4: no empty hole before the words)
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

        public void ShowTag(string words, string icon = "animate")
        {
            Tag.Words = words ?? "";
            Tag.Icon = string.IsNullOrEmpty(words) ? "" : icon;
            Tag.style.display = string.IsNullOrEmpty(words) ? DisplayStyle.None : DisplayStyle.Flex;
        }

        // Draw `frames` over the picture (null: the picture again)
        public void ShowLive(Texture frames)
        {
            Live.style.backgroundImage = frames is RenderTexture rt ? new StyleBackground(Background.FromRenderTexture(rt))
                : frames is Texture2D t ? new StyleBackground(t) : new StyleBackground(StyleKeyword.None);
            Live.style.display = frames != null ? DisplayStyle.Flex : DisplayStyle.None;
            Live.MarkDirtyRepaint();
        }

        // The Gallery form (md-01): the chip at the top, the Play and Full discs, the wide row's words, the gold dot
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
            Play = new TsIconButton("play", "solid", "l") { name = "play", pickingMode = PickingMode.Ignore, focusable = false };
            Play.AddToClassList(Block + "__play");
            Add(Play);
            Full = new TsIconButton("expand", "glass", "s", () => FullTapped?.Invoke()) { name = "full" };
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
            var play = new TsIconButton("play", "main", "m") { name = "wide-play", pickingMode = PickingMode.Ignore, focusable = false };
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

        // The video's Play disc in the middle, but never on the chip at the top (U-CL A5 defect 3: nothing covers words): on a short tile
        // it sits under the chip, as far below it as the chip is from the tile's top, and never past the foot by less than that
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
