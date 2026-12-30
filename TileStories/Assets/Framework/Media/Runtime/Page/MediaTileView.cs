// Media's binder of the kit's media tile for one record.
// TsMediaTile (AT-170): picture round the focus, kind chip and icon (a function), the 3D or 360 stage, «Playing»; clients: the card's
// Best of, wow and strip, the gallery (Shape: GalleryTileRule). PictureOf never loads a model or clip as a texture; IconOf: "" none.
using System;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Media
{
    public sealed class MediaTileView
    {
        public const string Block = TsMediaTile.Block;

        public TsMediaTile Root { get; }
        public VisualElement Picture => Root.Picture;
        public VisualElement Live => Root.Live;
        public TsBadge Chip => Root.Chip;
        public TsBadge Tag => Root.Tag;
        public MediaRecord Record { get; private set; }
        public string Kind { get; private set; } = "";

        public event Action<MediaTileView> Tapped;
        public event Action<MediaTileView> FullTapped;

        public TsIconButton Play => Root.Play;
        public TsIconButton Full => Root.Full;
        public VisualElement Wide => Root.Wide;
        public TsText WideLine => Root.WideLine;
        public TsText WideTitle => Root.WideTitle;
        public TsStatusDot WallDot => Root.WallDot;
        public TileShape TileShape { get; private set; } = TileShape.Square;

        public MediaTileView()
        {
            Root = new TsMediaTile();
            Root.Tapped += () => Tapped?.Invoke(this);
            Root.FullTapped += () => FullTapped?.Invoke(this);
        }

        // THE look rule: the tile's size is the kit's default; the old size key is ignored until its last caller (Card MediaPreviewView) drops it.
        [Obsolete("No look argument: use new MediaTileView().")]
        public MediaTileView(string size) : this() { }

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

        public static string AudioLine(MediaRecord record)
        {
            if (record.length <= 0f) return AppWords.Get("md_rail_" + MediaRecordKinds.Audio);
            string length = AudioTimeRule.Format(record.length);
            int chapters = record.chapters?.Count ?? 0;
            return chapters > 0 ? string.Format(AppWords.Get("md_audio_line"), length, chapters) : string.Format(AppWords.Get("md_audio_line_short"), length);
        }

        public static string PictureOf(MediaRecord r) =>
            r == null ? "" : !string.IsNullOrEmpty(r.preview?.image) ? r.preview.image : r.picture != null && r.picture.Count > 0 ? r.picture[0] : IsPicture(r.file) ? r.file : "";

        private static bool IsPicture(string path) => MediaPathRule.KindOfExtension(path) is MediaKind.Image or MediaKind.None;

        public static string IconOf(string kind) => kind switch
        {
            MediaRecordKinds.Animation => TsIcons.Animate,
            MediaRecordKinds.Model => TsIcons.Model3d,
            MediaRecordKinds.Panorama => TsIcons.View360,
            MediaRecordKinds.Video => TsIcons.Play,
            MediaKindsRule.ThenNow => TsIcons.BeforeAfter,
            _ => "",
        };

        public static string MarkOf(string kind) => kind == MediaRecordKinds.Audio ? TsIcons.Listen : IconOf(kind);

        public static string MarkWords(MediaRecord record, string kind) => kind switch
        {
            MediaRecordKinds.Video or MediaRecordKinds.Audio => record != null && record.length > 0f ? AudioTimeRule.Format(record.length) : "",
            MediaRecordKinds.Panorama => AppWords.Get("md_tile_mark_360"),
            _ => "",
        };
    }
}
