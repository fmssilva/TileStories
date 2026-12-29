using System;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.Video;
using TileStories.Card;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.DevTools
{
    // The dev panel's temporary Media spike: Addressables video on the tablet.
    // Plays video and picture with sound from LZ4 or uncompressed groups through Média's video owner, logs one TileStories line per result.
    // DeviceFactory makes the device per press; a test hands a fake; release builds have no DevTools.
    public sealed class MediaSpikeSection : VisualElement
    {
        private static readonly Color Dim = new Color(1f, 1f, 1f, 0.6f);

        private readonly Func<VisualElement> _overlayHost;
        private readonly Label _readout;
        private VisualElement _overlay;
        private VisualElement _surface;
        private Label _overlayReadout;

        private IMediaSpikeDevice _device;
        private TimedSource _timed;
        private MediaVideoService _video;
        private MediaSpikeResult _result;
        private Stopwatch _clock;
        private VideoTrack _track;
        private string _poster, _narration;
        private bool _startLogged;

        public Func<IMediaSpikeDevice> DeviceFactory { get; set; } = () => new MediaSpikeRig();

        public Button VideoLz4Button { get; }
        public Button VideoRawButton { get; }
        public Button PictureSoundButton { get; }
        public Button StopButton { get; }
        public Button OverlayStopButton { get; private set; }
        public Label Readout => _readout;
        public Label OverlayReadout => _overlayReadout;
        public VisualElement Overlay => _overlay;
        public VisualElement Surface => _surface;
        public IMediaSpikeDevice Device => _device;
        public MediaSpikeResult Result => _result;
        public bool Running => _device != null;

        public MediaSpikeSection(Func<VisualElement> overlayHost = null)
        {
            _overlayHost = overlayHost;
            name = "media-spike";
            Add(Text("Does a video play from an Addressables group on this tablet? Press, watch the full screen, read the numbers. " +
                "The log line is `MediaSpike:` (adb logcat -s TileStories). Pass: first frame under 2 s, sound, under 5 dropped frames in 55 s.", 12, Dim));
            VideoLz4Button = Action("Video · LZ4 group", "media-spike-video-lz4", () => StartVideo(MediaSpikeRule.Lz4Group));
            VideoRawButton = Action("Video · uncompressed group", "media-spike-video-raw", () => StartVideo(MediaSpikeRule.RawGroup));
            PictureSoundButton = Action("Picture + sound · LZ4 group", "media-spike-picture-sound", StartPictureSound);
            StopButton = Action("Stop", "media-spike-stop", Stop);
            float top = 8;
            foreach (var button in new[] { VideoLz4Button, VideoRawButton, PictureSoundButton, StopButton })
            {
                var row = Row(top);
                row.Add(button);
                Add(row);
                top = 6;
            }
            _readout = Text("Nothing played yet.", 13, Color.white);
            _readout.name = "media-spike-readout";
            _readout.style.marginTop = 8;
            Add(_readout);
            schedule.Execute(Tick).Every(16);
        }


        public void StartVideo(string group)
        {
            if (!Begin(group, "video")) return;
            string address = MediaSpikeRule.AddressOf(group, MediaSpikeRule.VideoId);
            _video = new MediaVideoService(_device.Video, () => _timed);
            _track = new VideoTrack("spike", address, "Media spike");
            _clock = Stopwatch.StartNew();
            _video.Toggle(_track);
            _result.LoadMs = _timed.LastLoadMs;
            if (_video.Current == null) _result.Failure = "the clip did not load from " + group;
            else
            {
                var clip = _timed.LastClip;
                _result.Width = clip != null ? (int)clip.width : 0;
                _result.Height = clip != null ? (int)clip.height : 0;
                _result.Length = _video.Length;
                _result.Fps = clip != null ? (float)clip.frameRate : 0f;
                ShowSurface(_device.Video.Texture);
            }
            Publish();
            if (_result.Failure.Length > 0) Log("start");
        }

        public void StartPictureSound()
        {
            if (!Begin(MediaSpikeRule.Lz4Group, "picture+sound")) return;
            _poster = MediaSpikeRule.AddressOf(_result.Group, MediaSpikeRule.PosterId);
            _narration = MediaSpikeRule.AddressOf(_result.Group, MediaSpikeRule.NarrationId);
            var picture = _timed.Load<Texture2D>(_poster);
            _result.LoadMs = _timed.LastLoadMs;
            var sound = _timed.Load<AudioClip>(_narration);
            _result.SoundLoadMs = _timed.LastLoadMs;
            if (picture != null) ShowSurface(picture);
            if (sound != null)
            {
                _device.PlaySound(sound);
                _result.Sound = _device.SoundPlaying;
            }
            Publish();
            Log("start");
        }

        public void Stop()
        {
            if (_device != null)
            {
                _result.Stopped = true;
                Sample();
                Log("stop");
                Release();
                Publish();
            }
            HideOverlay();
        }


        private bool Begin(string group, string kind)
        {
            Release();
            _device = DeviceFactory();
            if (_device == null) return false;
            _timed = new TimedSource(_device.Source);
            _result = new MediaSpikeResult { Group = group, Kind = kind, InitMs = _device.InitMs };
            _startLogged = false;
            EnsureOverlay();
            _overlay.style.display = DisplayStyle.Flex;
            return true;
        }

        private void Sample()
        {
            if (_result == null || _result.Kind != "video" || _video == null || _video.Current == null) return;
            if (_result.FirstFrameMs < 0 && _video.HasFrame)
            {
                _result.FirstFrameMs = _clock.Elapsed.TotalMilliseconds;
                _result.Sound = _device.VideoHasSound;
            }
            _result.Played = _video.Position;
            _result.Dropped = _device.FramesDropped;
            _result.Frames = _device.FramesReady;
        }

        private void Tick()
        {
            if (_device == null) return;
            if (_result.Kind == "video" && _video != null)
            {
                Sample();
                _video.Tick();
                if (_result.FirstFrameMs < 0 && _clock.Elapsed.TotalSeconds > MediaSpikeRule.NoFrameAfterSeconds && _result.Failure.Length == 0)
                    _result.Failure = "no frame " + MediaSpikeRule.NoFrameAfterSeconds + " s after the press";
                if (!_startLogged && (_result.Failure.Length > 0 || _result.FirstFrameMs >= 0)) Log("start");
                if (_video.Current == null && _result.Failure.Length == 0 && _result.FirstFrameMs >= 0)
                {
                    _result.Ended = true;
                    _result.Played = _result.Length;
                    Log("end");
                    Release();
                }
            }
            Publish();
        }

        private void Release()
        {
            if (_video != null) _video.CardClosed();
            if (_timed != null)
            {
                if (_poster != null) _timed.Release(_poster);
                if (_narration != null) _timed.Release(_narration);
            }
            _device?.StopSound();
            _device?.Dispose();
            _device = null;
            _timed = null;
            _video = null;
            _track = null;
            _poster = _narration = null;
            if (_surface != null) _surface.style.backgroundImage = StyleKeyword.Null;
            _clock?.Stop();
        }

        private void Log(string phase)
        {
            _startLogged = true;
            TsLog.Info(MediaSpikeRule.LogLine(_result, phase));
        }

        private void Publish()
        {
            if (_result == null) return;
            string text = MediaSpikeRule.Text(_result);
            text += "\nhandles open: " + (_device != null ? _device.OpenHandles : 0);
            _readout.text = text;
            if (_overlayReadout != null) _overlayReadout.text = text;
        }


        private void EnsureOverlay()
        {
            var host = _overlayHost?.Invoke() ?? this;
            if (_overlay == null)
            {
                _overlay = new VisualElement { name = "media-spike-overlay" };
                _overlay.style.position = Position.Absolute;
                _overlay.style.left = 0; _overlay.style.right = 0; _overlay.style.top = 0; _overlay.style.bottom = 0;
                _overlay.style.backgroundColor = Color.black;
                _overlay.style.paddingLeft = 12; _overlay.style.paddingRight = 12; _overlay.style.paddingBottom = 12; _overlay.style.paddingTop = 12;
                _overlay.pickingMode = PickingMode.Position;
                _surface = new VisualElement { name = "media-spike-surface", pickingMode = PickingMode.Ignore };
                _surface.style.flexGrow = 0;
                _surface.style.flexShrink = 1;
                _surface.style.maxHeight = new Length(60, LengthUnit.Percent);
                _overlay.style.justifyContent = Justify.Center;
                _surface.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Contain);
                _surface.style.backgroundPositionX = new BackgroundPosition(BackgroundPositionKeyword.Center);
                _surface.style.backgroundPositionY = new BackgroundPosition(BackgroundPositionKeyword.Center);
                _surface.style.backgroundRepeat = new BackgroundRepeat(Repeat.NoRepeat, Repeat.NoRepeat);
                _overlay.Add(_surface);
                _overlayReadout = Text("", 14, Color.white);
                _overlayReadout.name = "media-spike-overlay-readout";
                _overlayReadout.style.marginTop = 8;
                _overlay.Add(_overlayReadout);
                OverlayStopButton = Action("Stop", "media-spike-overlay-stop", Stop);
                OverlayStopButton.style.flexGrow = 0;
                OverlayStopButton.style.flexShrink = 0;
                OverlayStopButton.style.flexBasis = StyleKeyword.Auto;
                OverlayStopButton.style.marginTop = 8;
                _overlay.Add(OverlayStopButton);
                _overlay.RegisterCallback<GeometryChangedEvent>(_ => { PlaceBelowTheNotch(); FitSurface(); });
            }
            if (_overlay.parent != host) host.Add(_overlay);
            _overlay.BringToFront();
        }

        private void PlaceBelowTheNotch()
        {
            if (Screen.height <= 0 || _overlay.layout.height <= 0f) return;
            float panelPerPixel = _overlay.layout.height / Screen.height;
            float topInset = (Screen.height - Screen.safeArea.yMax) * panelPerPixel;
            _overlay.style.paddingTop = 12 + topInset;
        }

        private float _aspect = 9f / 16f;

        private void FitSurface()
        {
            float width = _overlay.contentRect.width;
            if (width > 0f) _surface.style.height = width * _aspect;
        }

        private void ShowSurface(Texture texture)
        {
            if (texture != null && texture.width > 0) _aspect = texture.height / (float)texture.width;
            FitSurface();
            _surface.style.backgroundImage = texture == null ? StyleKeyword.Null
                : texture is RenderTexture rt ? new StyleBackground(Background.FromRenderTexture(rt))
                : texture is Texture2D t2 ? new StyleBackground(Background.FromTexture2D(t2)) : StyleKeyword.Null;
        }

        private void HideOverlay()
        {
            if (_overlay != null) _overlay.style.display = DisplayStyle.None;
        }


        private static Label Text(string text, int size, Color colour)
        {
            var label = new Label(text);
            label.style.fontSize = size;
            label.style.color = colour;
            label.style.whiteSpace = WhiteSpace.Normal;
            return label;
        }

        private static VisualElement Row(float marginTop)
        {
            var row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.alignItems = Align.Center;
            row.style.marginTop = marginTop;
            return row;
        }

        private static Button Action(string text, string id, System.Action onClick)
        {
            var button = new Button(onClick) { text = text, name = id };
            button.style.flexGrow = 1;
            button.style.flexBasis = 0;
            button.style.height = 44;
            return button;
        }

        private sealed class TimedSource : IMediaSource
        {
            private readonly IMediaSource _inner;

            public TimedSource(IMediaSource inner) => _inner = inner;

            public double LastLoadMs { get; private set; } = -1;
            public VideoClip LastClip { get; private set; }

            public T Load<T>(string path) where T : UnityEngine.Object
            {
                var clock = Stopwatch.StartNew();
                var asset = _inner.Load<T>(path);
                clock.Stop();
                LastLoadMs = asset != null ? clock.Elapsed.TotalMilliseconds : -1;
                if (asset is VideoClip clip) LastClip = clip;
                return asset;
            }

            public void Release(string path) => _inner.Release(path);
        }
    }
}
