using System;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Media
{
    // One media tile (MD-141, 156, 353): a record's picture cropped round its focus (the point every crop keeps; none = the middle), a
    // kind chip (a TsBadge tag: the light plate, MD-676) at its foot in the card, at its top in the gallery (md-01), and a tag at its
    // top ("Playing" while it moves), the whole tile one tap. Born for the card's Best of, wow block and strip (U-MD12); the gallery page
    // is its next client (U-MD4b): Shape (GalleryTileRule) gives the big tile its Full view disc (the corner), a video its Play disc (the
    // middle; a mark: its tap is the tile's), an audio its wide row (cover, kind line, title, the accent Play); MarkOnly keeps the chip's
    // glyph alone; WallDot = the gold dot of a record with a place on the wall (part 2); a 3D or 360 tile stands on the beige stage
    // (MD-679); no hand line on a thumbnail in Playful either (AT-67). Its looks are MediaTile.uss (Media's, every client).
    // Plain C#: the host adds Root and loads the picture (PictureOf: the record's preview picture, else its first picture, else its file when that is a
    // picture: a model or a clip is never loaded as a texture, the source could not release it). IconOf: a kind's chip icon ("" none).
    public sealed class MediaTileView
    {
        public const string Block = "md-tile";
        // The family's overline (a rule and the eyebrow; MediaTile.uss): the Best of's and the gallery page's
        public const string Overline = "md-overline";

        public VisualElement Root { get; }
        public VisualElement Picture { get; }
        // The moving frames over the picture (a loop's video, a 3D or 360 rendered; MediaTileMotion), hidden while none
        public VisualElement Live { get; }
        public TsBadge Chip { get; }
        public TsBadge Tag { get; }
        public MediaRecord Record { get; private set; }
        public string Kind { get; private set; } = "";

        public event Action<MediaTileView> Tapped;
        // The big tile's Full view disc was tapped (the item's Full view, not the page)
        public event Action<MediaTileView> FullTapped;

        // The gallery's parts (built on the first Shape: the card's tiles never carry them)
        public TsIconButton Play { get; private set; }
        public TsIconButton Full { get; private set; }
        public VisualElement Wide { get; private set; }
        public TsText WideLine { get; private set; }
        public TsText WideTitle { get; private set; }
        public VisualElement WallDot { get; private set; }
        public TileShape TileShape { get; private set; } = TileShape.Square;

        public MediaTileView()
        {
            Root = new VisualElement { name = Block };
            Root.AddToClassList(Block);
            Root.AddManipulator(new Clickable(() => Tapped?.Invoke(this)));
            Picture = new VisualElement { name = "picture", pickingMode = PickingMode.Ignore };
            Picture.AddToClassList(Block + "__picture");
            Root.Add(Picture);
            Live = new VisualElement { name = "live", pickingMode = PickingMode.Ignore };
            Live.AddToClassList(Block + "__live");
            Root.Add(Live);
            ShowLive(null);
            Tag = new TsBadge("", "tag") { name = "tag", Glass = true };
            Tag.AddToClassList(Block + "__tag");
            Root.Add(Tag);
            // - the kind chip is a light plate (md-25, ly_best_c2); the «Playing» tag stays dark glass
            Chip = new TsBadge("", "tag") { name = "chip" };
            Chip.AddToClassList(Block + "__chip");
            Root.Add(Chip);
        }

        public void Bind(MediaRecord record, Texture2D picture, string chip, string tag = "")
        {
            Record = record;
            Kind = record != null ? MediaKindsRule.KindOf(record) : "";
            Root.EnableInClassList(Block + "--stage", Kind == MediaRecordKinds.Model || Kind == MediaRecordKinds.Panorama);
            Picture.style.backgroundImage = picture != null ? new StyleBackground(picture) : new StyleBackground(StyleKeyword.None);
            var focus = record?.focus;
            bool hasFocus = focus != null && focus.Length >= 2;
            Picture.style.backgroundPositionX = new BackgroundPosition(BackgroundPositionKeyword.Left, Length.Percent((hasFocus ? Mathf.Clamp01(focus[0]) : 0.5f) * 100f));
            Picture.style.backgroundPositionY = new BackgroundPosition(BackgroundPositionKeyword.Top, Length.Percent((hasFocus ? Mathf.Clamp01(focus[1]) : 0.5f) * 100f));
            Chip.Words = chip ?? "";
            Chip.Icon = IconOf(Kind);
            Chip.style.display = string.IsNullOrEmpty(chip) ? DisplayStyle.None : DisplayStyle.Flex;
            ShowTag(tag);
        }

        // The gallery's form of the tile: its shape, the chip at the top (md-01), the mark (4+ columns, the dock: the glyph and a time or
        // "360" on the dark glass at the foot, md-02), the gold dot. The wide row's words: its kind line and its title
        public void Shape(TileShape shape, bool markOnly, bool wallDot, string wideLine = "", string wideTitle = "")
        {
            Parts();
            TileShape = shape;
            Root.AddToClassList(Block + "--gallery");
            Root.EnableInClassList(Block + "--big", shape == TileShape.Big);
            Root.EnableInClassList(Block + "--wide", shape == TileShape.Wide);
            Root.EnableInClassList(Block + "--mark", markOnly);
            Play.style.display = shape != TileShape.Wide && Kind == MediaRecordKinds.Video && !markOnly ? DisplayStyle.Flex : DisplayStyle.None;
            Full.style.display = shape == TileShape.Big && !markOnly ? DisplayStyle.Flex : DisplayStyle.None;
            Wide.style.display = shape == TileShape.Wide ? DisplayStyle.Flex : DisplayStyle.None;
            WideLine.Words = wideLine;
            WideTitle.Words = wideTitle;
            string mark = MarkOf(Kind);
            if (markOnly) (Chip.Words, Chip.Icon) = (MarkWords(Record, Kind), mark);
            Chip.Glass = markOnly;
            Chip.style.display = shape == TileShape.Wide || (markOnly ? mark.Length == 0 : string.IsNullOrEmpty(Chip.Words)) ? DisplayStyle.None : DisplayStyle.Flex;
            WallDot.style.display = wallDot ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private void Parts()
        {
            if (Play != null) return;
            Play = new TsIconButton("play", "solid", "l") { name = "play", pickingMode = PickingMode.Ignore, focusable = false };
            Play.AddToClassList(Block + "__play");
            Root.Add(Play);
            Full = new TsIconButton("expand", "glass", "s", () => FullTapped?.Invoke(this)) { name = "full" };
            Full.AddToClassList(Block + "__full");
            Root.Add(Full);
            Wide = new VisualElement { name = "wide", pickingMode = PickingMode.Ignore };
            Wide.AddToClassList(Block + "__wide");
            var words = new VisualElement { name = "wide-words", pickingMode = PickingMode.Ignore };
            words.AddToClassList(Block + "__wide-words");
            WideLine = new TsText("", "eyebrow") { name = "wide-line", pickingMode = PickingMode.Ignore };
            WideLine.AddToClassList(Block + "__wide-line");
            WideTitle = new TsText("", "body") { name = "wide-title", pickingMode = PickingMode.Ignore };
            WideTitle.AddToClassList(Block + "__wide-title");
            words.Add(WideLine);
            words.Add(WideTitle);
            Wide.Add(words);
            var play = new TsIconButton("play", "main", "m") { name = "wide-play", pickingMode = PickingMode.Ignore, focusable = false };
            play.AddToClassList(Block + "__wide-play");
            Wide.Add(play);
            Root.Add(Wide);
            Play.Query<VisualElement>().ForEach(e => e.pickingMode = PickingMode.Ignore);
            play.Query<VisualElement>().ForEach(e => e.pickingMode = PickingMode.Ignore);
            WallDot = new VisualElement { name = "wall-dot", pickingMode = PickingMode.Ignore };
            WallDot.AddToClassList(Block + "__wall-dot");
            Root.Add(WallDot);
        }

        public void ShowTag(string words)
        {
            Tag.Words = words ?? "";
            Tag.Icon = string.IsNullOrEmpty(words) ? "" : "animate";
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

        public void Unbind()
        {
            ShowLive(null);
            Record = null;
            Kind = "";
            Picture.style.backgroundImage = new StyleBackground(StyleKeyword.None);
            ShowTag("");
            Root.RemoveFromHierarchy();
        }

        public static string PictureOf(MediaRecord r) =>
            r == null ? "" : !string.IsNullOrEmpty(r.preview?.image) ? r.preview.image : r.picture != null && r.picture.Count > 0 ? r.picture[0] : IsPicture(r.file) ? r.file : "";

        private static bool IsPicture(string path) => MediaPathRule.KindOfExtension(path) is MediaKind.Image or MediaKind.None;

        public static string IconOf(string kind) => kind switch
        {
            MediaRecordKinds.Animation => "animate",
            MediaRecordKinds.Model => "model3d",
            MediaRecordKinds.Panorama => "compass",
            MediaRecordKinds.Video => "play",
            MediaKindsRule.ThenNow => "compare",
            _ => "",
        };

        // A kind's glyph on a tile with its mark alone (4+ columns): the chip's icon; an audio square its headphones; a picture none
        public static string MarkOf(string kind) => kind == MediaRecordKinds.Audio ? "headphones" : IconOf(kind);

        // The mark's few words beside its glyph (md-02, md-28): a video's or an audio's length, a 360's "360"; the others none
        public static string MarkWords(MediaRecord record, string kind) => kind switch
        {
            MediaRecordKinds.Video or MediaRecordKinds.Audio => record != null && record.length > 0f ? AudioTimeRule.Format(record.length) : "",
            MediaRecordKinds.Panorama => AppWords.Get("md_tile_mark_360"),
            _ => "",
        };
    }
}
