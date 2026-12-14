using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Media
{
    // The floating video (MD-23, 274): the Editor's Off option in place of the Mini, small at the top right.
    // With 1.2.12 > Item page > Leaving while playing = Floating video, closing a page with its video playing leaves this glass panel on the
    // pages layer, right under the search (never over the bar): the frame, play/pause, the progress, the time, X (stops the video). A tap on
    // the frame brings the item page back at the same point (MediaService.ReturnToHeld). One at a time; it goes when the video ends.
    public sealed class FloatingVideo
    {
        public const string Block = "md-float";
        public const string Option = "floating_video";

        public static FloatingVideo Current { get; private set; }

        public static void ResetStaticState() => Current = null;

        public TsPanel Root { get; }
        public Image Frame { get; }
        public TsIconButton PlayKey { get; }
        public VisualElement Progress { get; }
        public Label Time { get; }
        public TsIconButton CloseKey { get; }

        private readonly ICardVideo _video;
        private readonly MediaService _media;
        private readonly IVisualElementScheduledItem _clock;

        private FloatingVideo(VisualElement layer, ICardVideo video, MediaService media, Texture2D poster)
        {
            _video = video;
            _media = media;
            Root = new TsPanel("glass") { name = "md-float" };
            Root.AddToClassList(Block);
            Frame = new Image { name = "frame", scaleMode = ScaleMode.ScaleAndCrop };
            Frame.AddToClassList(Block + "__frame");
            if (poster != null) Frame.style.backgroundImage = poster;
            Frame.RegisterCallback<ClickEvent>(_ => Reopen());
            Root.Add(Frame);
            var row = new VisualElement { name = "row" };
            row.AddToClassList(Block + "__row");
            PlayKey = new TsIconButton("pause", "glass", "s", Toggle) { name = "float-play", tooltip = AppWords.Get("md_key_play") };
            row.Add(PlayKey);
            var words = new VisualElement { pickingMode = PickingMode.Ignore };
            words.AddToClassList(Block + "__words");
            Progress = new VisualElement { name = "progress", pickingMode = PickingMode.Ignore };
            Progress.AddToClassList(Block + "__progress");
            var fill = new VisualElement { pickingMode = PickingMode.Ignore };
            fill.AddToClassList(Block + "__fill");
            Progress.Add(fill);
            words.Add(Progress);
            Time = new Label { name = "time", pickingMode = PickingMode.Ignore };
            Time.AddToClassList(Block + "__time");
            words.Add(Time);
            row.Add(words);
            CloseKey = new TsIconButton("close", "glass", "s", () => Close(true)) { name = "float-close", tooltip = AppWords.Get("md_floating_close") };
            row.Add(CloseKey);
            Root.Add(row);
            layer.Add(Root);
            _clock = Root.schedule.Execute(Tick).Every(100);
            Tick();
        }

        // Leave `video` floating on `layer` (the one before it goes)
        public static FloatingVideo Show(VisualElement layer, ICardVideo video, MediaService media, Texture2D poster)
        {
            Current?.Close(false);
            if (layer == null || video == null) return null;
            Current = new FloatingVideo(layer, video, media, poster);
            return Current;
        }

        // It goes; `stop`: the video stops with it (X), else it plays on (its page came back)
        public void Close(bool stop)
        {
            _clock.Pause();
            Root.RemoveFromHierarchy();
            if (stop && _video.Current != null && _video.Current.Media) _video.Stop();
            if (Current == this) Current = null;
        }

        private void Toggle()
        {
            if (_video.State == CardVideoState.Playing) _video.Pause();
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
            if (_video.Current == null || !_video.Current.Media || _video.State == CardVideoState.Idle) { Close(false); return; }
            Frame.image = _video.HasFrame ? _video.Texture : null;
            PlayKey.Icon = _video.State == CardVideoState.Playing ? "pause" : "play";
            float length = _video.Length;
            Progress[0].style.width = Length.Percent(length > 0f ? Mathf.Clamp01(_video.Position / length) * 100f : 0f);
            Time.text = AudioTimeRule.Format(_video.Position) + " / " + AudioTimeRule.Format(length);
        }
    }
}
