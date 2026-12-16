using System;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Media
{
    // Media's binder of the kit's media tile (TsMediaTile, AT-170) for one record: its picture round the record's focus, its kind chip and
    // icon, the beige stage of a 3D or 360 (MD-679), the «Playing» tag. Clients: the card's Best of, wow block and strip (U-MD12; the
    // medium radius: Size s), the gallery page (U-MD4b): Shape (GalleryTileRule) gives the big tile its Full disc, a video its Play disc (a
    // mark: its tap is the tile's), an audio its wide row; MarkOnly keeps the chip's glyph alone; WallDot = the gold dot (part 2).
    // Plain C#: the host adds Root and loads the picture (PictureOf: the record's preview picture, else its first picture, else its file when that is a
    // picture: a model or a clip is never loaded as a texture, the source could not release it). IconOf: a kind's chip icon ("" none).
    public sealed class MediaTileView
    {
        public const string Block = TsMediaTile.Block;
        // The family's overline (a rule and the eyebrow; MediaTile.uss): the Best of's and the gallery page's
        public const string Overline = "md-overline";

        public TsMediaTile Root { get; }
        public VisualElement Picture => Root.Picture;
        // The moving frames over the picture (a loop's video, a 3D or 360 rendered; MediaTileMotion), hidden while none
        public VisualElement Live => Root.Live;
        public TsBadge Chip => Root.Chip;
        public TsBadge Tag => Root.Tag;
        public MediaRecord Record { get; private set; }
        public string Kind { get; private set; } = "";

        public event Action<MediaTileView> Tapped;
        // The big tile's Full view disc was tapped (the item's Full view, not the page)
        public event Action<MediaTileView> FullTapped;

        // The gallery's parts (built on the first Shape: the card's tiles never carry them)
        public TsIconButton Play => Root.Play;
        public TsIconButton Full => Root.Full;
        public VisualElement Wide => Root.Wide;
        public TsText WideLine => Root.WideLine;
        public TsText WideTitle => Root.WideTitle;
        public TsStatusDot WallDot => Root.WallDot;
        public TileShape TileShape { get; private set; } = TileShape.Square;

        public MediaTileView(string size = "m")
        {
            Root = new TsMediaTile { Size = size };
            Root.Tapped += () => Tapped?.Invoke(this);
            Root.FullTapped += () => FullTapped?.Invoke(this);
        }

        public void Bind(MediaRecord record, Texture2D picture, string chip, string tag = "")
        {
            Record = record;
            Kind = record != null ? MediaKindsRule.KindOf(record) : "";
            Root.Stage = Kind == MediaRecordKinds.Model || Kind == MediaRecordKinds.Panorama;
            var focus = record?.focus;
            Root.SetPicture(picture, focus != null && focus.Length >= 2 ? new Vector2(focus[0], focus[1]) : null);
            Root.ShowChip(chip, IconOf(Kind));
            ShowTag(tag);
        }

        // The gallery's form of the tile: its shape, the chip at the top (md-01), the mark (4+ columns, the dock: the glyph and a time or
        // "360" on the dark glass at the foot, md-02), the gold dot. The wide row's words: its kind line and its title
        public void Shape(TileShape shape, bool markOnly, bool wallDot, string wideLine = "", string wideTitle = "")
        {
            TileShape = shape;
            Root.Shape = shape switch { TileShape.Big => "big", TileShape.Wide => "wide", TileShape.Tall => "tall", _ => "square" };
            Root.Mark = markOnly;
            Root.Gallery(shape != TileShape.Wide && Kind == MediaRecordKinds.Video && !markOnly, shape == TileShape.Big && !markOnly, wallDot, wideLine, wideTitle);
            string mark = MarkOf(Kind);
            if (markOnly) (Chip.Words, Chip.Icon) = (MarkWords(Record, Kind), mark);
            Chip.style.display = shape == TileShape.Wide || (markOnly ? mark.Length == 0 : string.IsNullOrEmpty(Chip.Words)) ? DisplayStyle.None : DisplayStyle.Flex;
        }

        public void ShowTag(string words) => Root.ShowTag(words);

        // Draw `frames` over the picture (null: the picture again)
        public void ShowLive(Texture frames) => Root.ShowLive(frames);

        public void Unbind()
        {
            ShowLive(null);
            Record = null;
            Kind = "";
            Root.SetPicture(null);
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
