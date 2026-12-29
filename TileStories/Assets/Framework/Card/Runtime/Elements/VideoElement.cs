// The video element: a muted looping poster that opens its item.
// The poster in the kit's frame with a badge (caption + length); on the page, with a Média record, Média's tile loops the clip muted
// over it (MediaTileMotion: off screen paused, Reduce motion still) and a tap opens the item (ItemTap). No record: a still poster.
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.Video;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class VideoElement : IElementComponent
    {
        public VisualElement Root { get; } = new();
        public VisualElement Teaser { get; }
        public MediaFrame Poster { get; }
        public TsBadge Badge { get; }
        public MediaCaption Words { get; }
        public MediaTileView Tile { get; private set; }
        public MediaTileMotion Motion { get; private set; }

        public float ClipLength { get; private set; }
        public string OpensItem { get; private set; } = "";

        private ElementBindContext _context;

        public VideoElement()
        {
            ElementStyle.Init(Root, BuiltInElements.Video);
            Root.AddToClassList("ts-el-media");
            Teaser = new VisualElement { name = "ts-el-video-teaser" };
            Teaser.AddToClassList("ts-el-video__teaser");
            Poster = new MediaFrame();
            Poster.Root.name = "ts-el-video-poster";
            Badge = new TsBadge("", "tag") { name = "ts-el-video-badge", pickingMode = PickingMode.Ignore };
            Badge.AddToClassList("ts-el-video__badge");
            Poster.Root.Add(Badge);
            Teaser.Add(Poster.Root);
            Words = new MediaCaption();
            Root.Add(Teaser);
            Root.Add(Words.Root);
        }

        public void Bind(ElementRow row, ElementBindContext context)
        {
            Unbind();
            _context = context;
            ElementStyle.Apply(Root, row, context);
            var block = context.Block;
            var media = row.Media;
            var item = media.Count > 0 ? media[0] : default;
            string clipPath = MediaPathRule.IsValid(item.Asset, MediaKind.Video) ? item.Asset : "";
            var clip = clipPath.Length > 0 ? block?.Media?.Load<VideoClip>(clipPath) : null;
            ClipLength = clip != null ? (float)clip.length : 0f;
            string poster = row.Field(BuiltInElements.PosterField)?.asset ?? "";
            string posterPath = MediaPathRule.IsValid(poster, MediaKind.Image) ? poster : "";
            var (caption, credit) = media.Count > 0 ? MediaFrame.WordsOf(item, context) : ("", "");

            float clipAspect = clip != null && clip.height > 0 ? (float)clip.width / clip.height : float.NaN;
            if (posterPath.Length > 0) Poster.Show(block?.Media, posterPath, block?.Strings, ElementStyle.IsArch(row, context), ElementMediaRule.FrameAspect(clipAspect));
            else
            {
                Poster.Clear();
                Poster.Root.style.aspectRatio = new StyleRatio(ElementMediaRule.FrameAspect(clipAspect));
            }
            string length = ClipLength > 0f ? AudioTimeRule.Format(ClipLength) : block?.Strings?.Get(CardStrings.Keys.VideoUnavailable) ?? "";
            var strings = block?.Strings;
            Badge.Words = caption.Length > 0 && length.Length > 0 && strings != null ? string.Format(strings.Get(CardStrings.Keys.MediaBadge), caption, length)
                : caption.Length > 0 ? caption : length;
            Words.Show("", context.Compact ? "" : credit);

            OpensItem = ClipLength > 0f ? ItemTap.KeyOf(row, context, clipPath) : "";
            if (OpensItem.Length > 0) Loop(context, row, posterPath);
        }

        public void Unbind()
        {
            Motion?.Stop();
            Motion = null;
            if (Tile != null)
            {
                Tile.Unbind();
                Tile.Root.RemoveFromHierarchy();
            }
            Poster.Clear();
            Words.Show("", "");
            Badge.Words = "";
            OpensItem = "";
            ClipLength = 0f;
            _context = null;
        }

        private void Loop(ElementBindContext context, ElementRow row, string posterPath)
        {
            var block = context.Block;
            var record = RegionLookupRule.RecordOf(block.MediaRecords, row.Media[0].Asset);
            if (Tile == null)
            {
                Tile = new MediaTileView();
                Tile.Root.Flush = true;
                Tile.Root.name = "ts-el-video-tile";
                Tile.Root.style.position = Position.Absolute;
                Tile.Tapped += t => { if (OpensItem.Length > 0) _context?.Block?.OpenMedia?.Invoke(OpensItem, t.Root); };
            }
            string path = MediaTileView.PictureOf(record);
            if (string.IsNullOrEmpty(path)) path = posterPath;
            Tile.Bind(record, string.IsNullOrEmpty(path) ? null : block.Media?.Load<Texture2D>(path), "");
            Poster.Root.Insert(Poster.Root.IndexOf(Badge), Tile.Root);
            Motion = new MediaTileMotion(Tile, "story:" + (block.Poi?.id ?? "") + ":" + OpensItem, block.Poi?.id ?? "", block.Preview, block.Video,
                block.MediaKit, "", null);
        }
    }
}
