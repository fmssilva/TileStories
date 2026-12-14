using System;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Media
{
    // One media tile (MD-141, 156, 353): a record's picture cropped round its focus (the point every crop keeps; none = the middle), a
    // kind chip at its foot (TsChip over the media) and a tag at its top ("Playing" while it moves), the whole tile one tap. Born for the
    // card's Best of, wow block and strip (U-MD12); the gallery page's tiles are its next client (U-MD4b). Its looks are the host's sheet:
    // md-tile, md-tile--big, md-tile__picture, md-tile__chip, md-tile__tag. Plain C#: the host adds Root and loads the picture
    // (PictureOf: the record's preview picture, else its first picture, else its file when that is a picture:
    // a model or a clip is never loaded as a texture, the source could not release it). IconOf: a kind's chip icon ("" none).
    public sealed class MediaTileView
    {
        public const string Block = "md-tile";

        public VisualElement Root { get; }
        public VisualElement Picture { get; }
        public TsChip Chip { get; }
        public TsChip Tag { get; }
        public MediaRecord Record { get; private set; }
        public string Kind { get; private set; } = "";

        public event Action<MediaTileView> Tapped;

        public MediaTileView()
        {
            Root = new VisualElement { name = Block };
            Root.AddToClassList(Block);
            Root.AddManipulator(new Clickable(() => Tapped?.Invoke(this)));
            Picture = new VisualElement { name = "picture", pickingMode = PickingMode.Ignore };
            Picture.AddToClassList(Block + "__picture");
            Root.Add(Picture);
            Tag = new TsChip("", "suggestion") { name = "tag", OverMedia = true, pickingMode = PickingMode.Ignore, focusable = false };
            Tag.AddToClassList(Block + "__tag");
            Root.Add(Tag);
            Chip = new TsChip("", "suggestion") { name = "chip", OverMedia = true, pickingMode = PickingMode.Ignore, focusable = false };
            Chip.AddToClassList(Block + "__chip");
            Root.Add(Chip);
        }

        public void Bind(MediaRecord record, Texture2D picture, string chip, string tag = "")
        {
            Record = record;
            Kind = record != null ? MediaKindsRule.KindOf(record) : "";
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

        public void ShowTag(string words)
        {
            Tag.Words = words ?? "";
            Tag.Icon = string.IsNullOrEmpty(words) ? "" : "animate";
            Tag.style.display = string.IsNullOrEmpty(words) ? DisplayStyle.None : DisplayStyle.Flex;
        }

        public void Unbind()
        {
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
            MediaRecordKinds.Model => "turn3d",
            MediaRecordKinds.Panorama => "compass",
            MediaRecordKinds.Video => "play",
            MediaKindsRule.ThenNow => "compare",
            _ => "",
        };
    }
}
