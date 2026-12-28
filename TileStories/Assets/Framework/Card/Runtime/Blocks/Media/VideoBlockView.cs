// The video block (_3.1 Tier 4): a VideoPanel over the owner.
// inline: the whole player; takeover: a teaser (poster, TsTransport play, TsBadge length) that opens it full screen.
// Full screen is the card's TakeoverView, a second panel over the same playback; the full view binds the whole player.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.Video;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class VideoBlockView : IBlockView, ICollapsibleBlockView
    {
        public VisualElement Root { get; }
        public VideoPanel Panel { get; }
        public VisualElement Teaser { get; }
        public CardImage TeaserPoster { get; }
        public TsIconButton TeaserButton { get; }
        public TsBadge TeaserLength { get; }
        public VideoPanel FullScreenPanel { get; private set; }

        public string Variant { get; private set; } = "";
        public string Display { get; private set; } = CardOptions.DisplayInline;
        public VideoTrack Track => _track;

        private BlockBindContext _context;
        private VideoTrack _track;
        private string _posterPath = "";
        private float _clipLength;
        private IReadOnlyList<VttRule.Cue> _cues = System.Array.Empty<VttRule.Cue>();
        private IReadOnlyList<ChapterRule.Chapter> _chapters = System.Array.Empty<ChapterRule.Chapter>();
        private bool _captionsOn;
        private string _title = "";

        public VideoBlockView()
        {
            Root = new VisualElement { name = "card-video-block" };
            Root.AddToClassList("card-block");
            Root.AddToClassList("card-video-block");

            Panel = new VideoPanel();
            Panel.FullScreenRequested += OpenFullScreen;

            Teaser = new VisualElement { name = "card-video-teaser" };
            Teaser.AddToClassList("card-video__surface");
            Teaser.AddToClassList("card-video-teaser");
            TeaserPoster = new CardImage("card-video__poster");
            TeaserButton = TsTransport.Key(TsIcons.Play, PlayFullScreen, name: "card-video-teaser-open");
            TeaserLength = new TsBadge("", "tag") { pickingMode = PickingMode.Ignore };
            TeaserLength.AddToClassList("card-video__length");
            Teaser.Add(TeaserPoster.Root);
            Teaser.Add(TeaserButton);
            Teaser.Add(TeaserLength);

            Root.Add(Panel.Root);
            Root.Add(Teaser);
        }

        public void Bind(BlockInstanceData instance, BlockBindContext context)
        {
            Unbind();
            _context = context;
            Variant = context.Variant;
            Display = context.FullView ? CardOptions.DisplayInline : BlockDisplayRule.Resolve(BuiltInBlocks.Video, instance?.display);
            var read = new BlockFieldReader(instance, context.At);

            _title = read.Text(BuiltInBlocks.VideoTitleField);
            if (_title.Length == 0) _title = BlockStackBuilder.CardTitleOf(context.Poi, context.At);
            string clipPath = read.ValidAsset(BuiltInBlocks.VideoClipField, MediaKind.Video);
            _track = new VideoTrack(context.Poi?.id, clipPath, _title);
            var clip = clipPath.Length > 0 ? context.Media?.Load<VideoClip>(clipPath) : null;
            _clipLength = clip != null ? (float)clip.length : 0f;
            _posterPath = read.ValidAsset(BuiltInBlocks.VideoPosterField, MediaKind.Image);

            string captionsPath = read.ValidAsset(BuiltInBlocks.VideoCaptionsField, MediaKind.Captions);
            var captions = captionsPath.Length > 0 ? context.Media?.Load<TextAsset>(captionsPath) : null;
            _cues = captions != null ? VttRule.Parse(captions.text) : System.Array.Empty<VttRule.Cue>();
            _captionsOn = MediaKitRule.Captions(read.Value(BuiltInBlocks.VideoCaptionsStartField), context.MediaKit);
            _chapters = Variant == BuiltInBlocks.VideoChapters ? ChaptersOf(read, _clipLength) : System.Array.Empty<ChapterRule.Chapter>();

            Panel.Root.EnableInClassList("card-video--full", context.FullView);
            bool teaser = Display == CardOptions.DisplayTakeover;
            Root.EnableInClassList("card-video-block--takeover", teaser);
            Panel.Root.style.display = teaser ? DisplayStyle.None : DisplayStyle.Flex;
            Teaser.style.display = teaser ? DisplayStyle.Flex : DisplayStyle.None;
            if (teaser)
            {
                if (_posterPath.Length > 0) TeaserPoster.Show(context.Media, _posterPath, context.Strings);
                else TeaserPoster.Clear(null);
                TeaserPoster.Root.style.display = _posterPath.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
                TeaserLength.Words = _clipLength > 0f ? AudioTimeRule.Format(_clipLength) : context.Strings?.Get(CardStrings.Keys.VideoUnavailable) ?? "";
                TeaserButton.tooltip = context.Strings?.Get(CardStrings.Keys.VideoFullScreen) ?? "";
                TeaserButton.SetEnabled(_clipLength > 0f);
            }
            else Panel.Bind(_track, context.Video, context.Media, _posterPath, _clipLength, _cues, _captionsOn, _chapters, context.Strings, !context.FullView);
        }

        public void Collapsing()
        {
            var video = _context?.Video;
            if (video != null && _track != null && video.IsCurrent(_track) && !video.PlayingLoop && video.State == CardVideoState.Playing) video.Pause();
        }

        public void Unbind()
        {
            Panel.Unbind();
            FullScreenPanel?.Unbind();
            FullScreenPanel = null;
            TeaserPoster.Clear(null);
            _context = null;
            _track = null;
        }

        private static IReadOnlyList<ChapterRule.Chapter> ChaptersOf(BlockFieldReader read, float length)
        {
            var rows = new List<(string, string)>();
            foreach (var item in read.Items(BuiltInBlocks.VideoChaptersField))
                rows.Add((read.ItemValue(item, BuiltInBlocks.VideoChapterTimeField), read.ItemText(item, BuiltInBlocks.VideoChapterLabelField)));
            return ChapterRule.From(rows, length);
        }

        private void PlayFullScreen()
        {
            var video = _context?.Video;
            if (video == null || _track == null || _clipLength <= 0f) return;
            if (!video.IsCurrent(_track) || video.PlayingLoop || video.State != CardVideoState.Playing) video.Toggle(_track);
            OpenFullScreen();
        }

        private void OpenFullScreen()
        {
            if (_context?.Host == null || _track == null) return;
            var context = _context;
            context.Host.OpenTakeover(_title, 1, 0, (view, container, media, page) =>
            {
                var panel = new VideoPanel("card-video--full");
                container.Add(panel.Root);
                bool captions = Display == CardOptions.DisplayTakeover ? _captionsOn : Panel.CaptionsShown;
                panel.Bind(_track, context.Video, media, _posterPath, _clipLength, _cues, captions, _chapters, context.Strings, false);
                FullScreenPanel = panel;
                panel.Root.RegisterCallback<DetachFromPanelEvent>(_ =>
                {
                    panel.Unbind();
                    if (FullScreenPanel == panel) FullScreenPanel = null;
                });
            });
        }
    }
}
