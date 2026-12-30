// The floating video: a playing video left small at the top right.
// 1.2.9 > Item page > Leaving while playing = Floating video: a glass panel on the pages layer under the search:
// the frame, play/pause, the progress, the time, X (stops the video).
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Media
{
    public sealed class FloatingVideo
    {
        public const string Option = "floating_video";

        public static FloatingVideo Current { get; private set; }

        public static void ResetStaticState() => Current = null;

        public TsPanel Root { get; }
        public VisualElement Frame { get; }
        public TsIconButton PlayKey { get; }
        public TsProgress Progress { get; }
        public TsText Time { get; }
        public TsIconButton CloseKey { get; }

        private readonly IMediaVideo _video;
        private readonly MediaService _media;
        private readonly IVisualElementScheduledItem _clock;
        private readonly Texture2D _poster;

        private FloatingVideo(VisualElement layer, IMediaVideo video, MediaService media, Texture2D poster)
        {
            _video = video;
            _media = media;
            _poster = poster;
            var face = new TsFloatPlayer(poster, Toggle, () => Close(true), Reopen, AppWords.Get("md_key_play"), AppWords.Get("md_floating_close"));
            Root = face.Root;
            Frame = face.Frame;
            PlayKey = face.PlayKey;
            Progress = face.Progress;
            Time = face.Time;
            CloseKey = face.CloseKey;
            layer.Add(Root);
            _clock = Root.schedule.Execute(Tick).Every(100);
            Tick();
        }

        public static FloatingVideo Show(VisualElement layer, IMediaVideo video, MediaService media, Texture2D poster)
        {
            Current?.Close(false);
            if (layer == null || video == null) return null;
            Current = new FloatingVideo(layer, video, media, poster);
            return Current;
        }

        public void Close(bool stop)
        {
            _clock.Pause();
            Root.RemoveFromHierarchy();
            if (stop && _video.Current != null && _video.Current.Media) _video.Stop();
            if (Current == this) Current = null;
        }

        private void Toggle()
        {
            if (_video.State == MediaVideoState.Playing) _video.Pause();
            else _video.Resume();
            Tick();
        }

        private void Reopen()
        {
            Close(false);
            _media?.ReturnToHeld();
        }

        private void Tick()
        {
            if (_video.Current == null || !_video.Current.Media || _video.State == MediaVideoState.Idle) { Close(false); return; }
            TsMediaFrame.Video(Frame, _video.HasFrame ? _video.Texture : null, _poster);
            PlayKey.Icon = _video.State == MediaVideoState.Playing ? TsIcons.Pause : TsIcons.Play;
            float length = _video.Length;
            Progress.Value = length > 0f ? _video.Position / length : 0f;
            Time.text = AudioTimeRule.Format(_video.Position) + " / " + AudioTimeRule.Format(length);
        }
    }
}
