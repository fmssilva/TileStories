// One video player on the card: the block and its full-screen page.
// It plays nothing itself: every control asks the card's video owner (IMediaVideo) and draws what it says, redrawing on Changed;
// surface (poster, frames, a big play), controls (play / pause, seek, time, sound, full screen); icons by function.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class VideoPanel
    {
        public VisualElement Root { get; }
        public VisualElement Surface { get; }
        public CardImage Poster { get; }
        public VisualElement Frames { get; }
        public TsIconButton PlayOverlay { get; }
        public TsIconButton PlayButton { get; }
        public TsIcon PlayGlyph => PlayButton.Q<TsIcon>();
        public TsText TimeText { get; }
        public TsText Note { get; }
        public TsChip CaptionsButton { get; }
        public TsIconButton FullScreenButton { get; }
        public TsProgress Scrubber { get; }
        public TsText CaptionLine { get; }
        public TsChipRow ChapterRow { get; }
        public IReadOnlyList<TsChip> ChapterButtons => _chapterButtons;

        public VideoTrack Track { get; private set; }
        public bool ClipAvailable { get; private set; }
        public bool CaptionsShown { get; private set; }
        public IReadOnlyList<VttRule.Cue> Cues { get; private set; } = Array.Empty<VttRule.Cue>();
        public IReadOnlyList<ChapterRule.Chapter> Chapters { get; private set; } = Array.Empty<ChapterRule.Chapter>();
        public bool ShowsFrames { get; private set; }

        public event Action FullScreenRequested;

        private readonly List<TsChip> _chapterButtons = new();
        private IMediaVideo _video;
        private CardStrings _strings;
        private float _clipLength;

        public VideoPanel(string modifierClass = null)
        {
            Root = new VisualElement { name = "card-video" };
            Root.AddToClassList("card-video");
            if (modifierClass != null) Root.AddToClassList(modifierClass);

            Surface = new VisualElement { name = "card-video-surface" };
            Surface.AddToClassList("card-video__surface");
            BlockFrame.BleedOnColumn(Surface);
            Poster = new CardImage("card-video__poster");
            Frames = new VisualElement { name = "card-video-frames", pickingMode = PickingMode.Ignore };
            Frames.AddToClassList("card-video__frames");
            PlayOverlay = TsTransport.Key(TsIcons.Play, Toggle, name: "card-video-play-overlay");
            Surface.Add(Poster.Root);
            Surface.Add(Frames);
            Surface.Add(PlayOverlay);

            var controls = new VisualElement { pickingMode = PickingMode.Ignore };
            controls.AddToClassList("card-video__controls");
            PlayButton = TsTransport.Key(TsIcons.Play, Toggle, name: "card-video-play");
            var words = new VisualElement { pickingMode = PickingMode.Ignore };
            words.AddToClassList("card-video__words");
            TimeText = new TsText("", "caption") { Quiet = true, pickingMode = PickingMode.Ignore };
            Note = new TsText("", "caption") { pickingMode = PickingMode.Ignore };
            words.Add(TimeText);
            words.Add(Note);
            CaptionsButton = new TsChip("") { name = "card-video-captions" };
            CaptionsButton.clicked += () => SetCaptionsShown(!CaptionsShown);
            FullScreenButton = new TsIconButton(TsIcons.FullScreen, "glass", "m", () => FullScreenRequested?.Invoke()) { name = "card-video-full-screen" };
            controls.Add(PlayButton);
            controls.Add(words);
            controls.Add(CaptionsButton);
            controls.Add(FullScreenButton);

            Scrubber = new TsProgress("time", 0f) { name = "card-video-scrubber" };
            Scrubber.Sought += fraction =>
            {
                if (ClipAvailable && IsMine()) _video.Seek(AudioTimeRule.TimeAt(fraction, _video.Length));
            };

            CaptionLine = new TsText("", "body") { name = "card-video-caption-line", pickingMode = PickingMode.Ignore };

            ChapterRow = new TsChipRow(true) { name = "card-video-chapters" };

            Root.Add(Surface);
            Root.Add(controls);
            Root.Add(Scrubber);
            Root.Add(CaptionLine);
            Root.Add(ChapterRow);
        }

        public void Bind(VideoTrack track, IMediaVideo video, IMediaSource media, string posterPath, float clipLength, IReadOnlyList<VttRule.Cue> cues,
            bool captionsOn, IReadOnlyList<ChapterRule.Chapter> chapters, CardStrings strings, bool offerFullScreen)
        {
            Unbind();
            Track = track;
            _video = video;
            _strings = strings;
            _clipLength = clipLength;
            ClipAvailable = clipLength > 0f;
            Cues = cues ?? Array.Empty<VttRule.Cue>();
            Chapters = chapters ?? Array.Empty<ChapterRule.Chapter>();
            CaptionsShown = captionsOn && Cues.Count > 0;

            if (posterPath.Length > 0) Poster.Show(media, posterPath, strings);
            else Poster.Clear(null);
            Root.EnableInClassList("card-video--no-poster", posterPath.Length == 0);

            CaptionsButton.style.display = Cues.Count > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            CaptionsButton.Words = strings?.Get(CardStrings.Keys.AudioCaptions) ?? "";
            CaptionsButton.tooltip = CaptionsButton.Words;
            FullScreenButton.style.display = offerFullScreen && ClipAvailable ? DisplayStyle.Flex : DisplayStyle.None;
            FullScreenButton.tooltip = strings?.Get(CardStrings.Keys.VideoFullScreen) ?? "";
            Scrubber.tooltip = strings?.Get(CardStrings.Keys.AudioSeek) ?? "";
            Scrubber.style.display = ClipAvailable ? DisplayStyle.Flex : DisplayStyle.None;
            Scrubber.Band.pickingMode = Scrubber.pickingMode = ClipAvailable ? PickingMode.Position : PickingMode.Ignore;
            PlayButton.SetEnabled(ClipAvailable);
            PlayOverlay.SetEnabled(ClipAvailable);

            ChapterRow.Clear();
            _chapterButtons.Clear();
            ChapterRow.tooltip = strings?.Get(CardStrings.Keys.VideoChapters) ?? "";
            foreach (var chapter in Chapters)
            {
                float start = chapter.Start;
                var button = new TsChip(AudioTimeRule.Format(start) + "  " + chapter.Label);
                button.clicked += () => JumpTo(start);
                _chapterButtons.Add(button);
                ChapterRow.Add(button);
            }
            ChapterRow.style.display = Chapters.Count > 0 ? DisplayStyle.Flex : DisplayStyle.None;

            if (_video != null) _video.Changed += Refresh;
            Refresh();
        }

        public void Unbind()
        {
            if (_video != null) _video.Changed -= Refresh;
            _video = null;
            Track = null;
            Frames.style.backgroundImage = StyleKeyword.Null;
            ShowsFrames = false;
        }

        public void SetCaptionsShown(bool shown)
        {
            CaptionsShown = shown && Cues.Count > 0;
            Refresh();
        }

        public void Refresh()
        {
            if (Track == null) return;
            bool mine = IsMine();
            bool playing = mine && _video.State == MediaVideoState.Playing;
            float position = mine ? _video.Position : 0f;
            float length = mine && _video.Length > 0f ? _video.Length : _clipLength;

            ShowsFrames = mine && _video.HasFrame && _video.Texture is RenderTexture;
            Frames.style.backgroundImage = ShowsFrames ? new StyleBackground(Background.FromRenderTexture((RenderTexture)_video.Texture)) : StyleKeyword.Null;
            Root.EnableInClassList("card-video--frames", ShowsFrames);
            if (ShowsFrames) Frames.MarkDirtyRepaint();

            PlayButton.Icon = playing ? TsIcons.Pause : TsIcons.Play;
            PlayButton.tooltip = _strings?.Get(playing ? CardStrings.Keys.AudioPause : CardStrings.Keys.AudioPlay) ?? "";
            PlayOverlay.tooltip = _strings?.Get(CardStrings.Keys.AudioPlay) ?? "";
            PlayOverlay.style.display = playing || !ClipAvailable ? DisplayStyle.None : DisplayStyle.Flex;
            PlayButton.style.display = mine ? DisplayStyle.Flex : DisplayStyle.None;
            Root.EnableInClassList("card-video--playing", playing);
            Root.EnableInClassList("card-video--unavailable", !ClipAvailable);

            TimeText.text = length > 0f ? AudioTimeRule.Format(position) + " / " + AudioTimeRule.Format(length) : AudioTimeRule.Format(position);
            Scrubber.ShowPlayed(AudioTimeRule.Fraction(position, length));
            Note.text = ClipAvailable ? "" : _strings?.Get(CardStrings.Keys.VideoUnavailable) ?? "";
            Note.style.display = Note.text.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;

            CaptionsButton.On = CaptionsShown;
            CaptionLine.style.display = CaptionsShown ? DisplayStyle.Flex : DisplayStyle.None;
            CaptionLine.text = CaptionsShown && mine ? VttRule.TextAt(Cues, position) : "";

            int lit = mine ? ChapterRule.IndexAt(Chapters, position) : -1;
            for (int i = 0; i < _chapterButtons.Count; i++) _chapterButtons[i].On = i == lit;
        }

        private bool IsMine() => _video != null && Track != null && _video.IsCurrent(Track) && !_video.PlayingLoop;

        private void Toggle() => _video?.Toggle(Track);

        private void JumpTo(float start)
        {
            if (_video == null || !ClipAvailable) return;
            if (!IsMine()) _video.Toggle(Track);
            else if (_video.State == MediaVideoState.Paused) _video.Resume();
            _video.Seek(start);
        }
    }
}
