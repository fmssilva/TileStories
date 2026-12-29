// The video element: a teaser for the card's one video owner.
// The poster in the kit's frame with the kit's play key and a badge (caption + length); it never plays a clip itself.
// The row's Tap: Play In Place (the shared VideoPanel where the poster was) or Open The Player over the same playback.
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
        public TsIconButton PlayDisc { get; }
        public TsBadge Badge { get; }
        public MediaCaption Words { get; }
        public VideoPanel Panel { get; }

        public VideoTrack Track { get; private set; }
        public float ClipLength { get; private set; }
        public string Tap { get; private set; } = ElementOptions.TapNone;
        public bool PlaysInPlace { get; private set; }

        private TsTap _tap;
        private ElementBindContext _context;
        private string _posterPath = "";

        public VideoElement()
        {
            ElementStyle.Init(Root, BuiltInElements.Video);
            Root.AddToClassList("ts-el-media");
            Teaser = new VisualElement { name = "ts-el-video-teaser" };
            Teaser.AddToClassList("ts-el-video__teaser");
            Poster = new MediaFrame();
            Poster.Root.name = "ts-el-video-poster";
            PlayDisc = TsTransport.Key(TsIcons.Play, OnTap, name: "ts-el-video-play");
            PlayDisc.pickingMode = PickingMode.Ignore;
            PlayDisc.AddToClassList("ts-el-video__play");
            Badge = new TsBadge("", "tag") { name = "ts-el-video-badge", pickingMode = PickingMode.Ignore };
            Badge.AddToClassList("ts-el-video__badge");
            Poster.Root.Add(PlayDisc);
            Poster.Root.Add(Badge);
            Teaser.Add(Poster.Root);
            Panel = new VideoPanel("ts-el-video__panel");
            Panel.FullScreenRequested += OnFullScreen;
            Words = new MediaCaption();
            Root.Add(Teaser);
            Root.Add(Panel.Root);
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
            _posterPath = MediaPathRule.IsValid(poster, MediaKind.Image) ? poster : "";
            var (caption, credit) = media.Count > 0 ? MediaFrame.WordsOf(item, context) : ("", "");
            string title = caption.Length > 0 ? caption : BlockStackBuilder.CardTitleOf(block?.Poi, context.At);
            Track = new VideoTrack(block?.Poi?.id, clipPath, title);

            float clipAspect = clip != null && clip.height > 0 ? (float)clip.width / clip.height : float.NaN;
            if (_posterPath.Length > 0) Poster.Show(block?.Media, _posterPath, block?.Strings, ElementStyle.IsArch(row, context), ElementMediaRule.FrameAspect(clipAspect));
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

            Tap = context.Surface == ElementSurface.Page && ClipLength > 0f && block?.Video != null ? ElementRules.TapOf(row, context.Element) : ElementOptions.TapNone;
            if (Tap == ElementOptions.TapOpenPlayer && block.Host == null) Tap = ElementOptions.TapNone;
            _tap?.Unhook();
            _tap = Tap != ElementOptions.TapNone ? TsTap.Hook(Teaser, OnTap, look: TsTap.Looks.None) : null;
            Teaser.EnableInClassList("card-tap", Tap != ElementOptions.TapNone);
            ShowInPlace(false);
        }

        public void Unbind()
        {
            if (PlaysInPlace) PauseMine();
            _tap?.Unhook();
            _tap = null;
            Panel.Unbind();
            ShowInPlace(false);
            Poster.Clear();
            Words.Show("", "");
            Badge.Words = "";
            Tap = ElementOptions.TapNone;
            Track = null;
            ClipLength = 0f;
            _context = null;
        }

        private void OnTap()
        {
            var video = _context?.Block?.Video;
            if (video == null || Track == null) return;
            if (Tap == ElementOptions.TapPlayInPlace)
            {
                Panel.Bind(Track, video, _context.Block.Media, _posterPath, ClipLength, null, false, null, _context.Block.Strings,
                    offerFullScreen: _context.Block.Host != null);
                ShowInPlace(true);
                if (!video.IsCurrent(Track) || video.PlayingLoop || video.State != MediaVideoState.Playing) video.Toggle(Track);
            }
            else if (Tap == ElementOptions.TapOpenPlayer) OpenPlayer();
        }

        private void OnFullScreen()
        {
            if (PlaysInPlace && Track != null && _context?.Block?.Host != null && _context.Block.Video != null) OpenPlayer();
        }

        private void OpenPlayer()
        {
            var block = _context.Block;
            var video = block.Video;
            var track = Track;
            string posterPath = _posterPath;
            float length = ClipLength;
            var strings = block.Strings;
            block.Host.OpenTakeover(track.Title, 1, 0, (view, container, media, page) =>
            {
                var panel = new VideoPanel("card-video--full");
                container.Add(panel.Root);
                panel.Bind(track, video, media, posterPath, length, null, false, null, strings, false);
                if (!video.IsCurrent(track) || video.PlayingLoop || video.State != MediaVideoState.Playing) video.Toggle(track);
                view.WhenPageLeaves(() =>
                {
                    if (video.IsCurrent(track) && !video.PlayingLoop && video.State == MediaVideoState.Playing) video.Pause();
                    panel.Unbind();
                });
            });
        }

        private void ShowInPlace(bool inPlace)
        {
            PlaysInPlace = inPlace;
            Teaser.style.display = inPlace ? DisplayStyle.None : DisplayStyle.Flex;
            Panel.Root.style.display = inPlace ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private void PauseMine()
        {
            var video = _context?.Block?.Video;
            if (video != null && Track != null && video.IsCurrent(Track) && !video.PlayingLoop && video.State == MediaVideoState.Playing) video.Pause();
        }
    }
}
