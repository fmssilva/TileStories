// The wall card's owners: Média's audio and video players, the preview.
// AR placement, the Mini. Kept together so PoiCardHost only wires them; audio and video go through the app's one playback (MediaPlayback), the Mini's card face shows
// Média's held sound or the minimised place. Each Use* swaps one owner (the host's, or a test's) and lets the old one go first.
using System;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Card
{
    public sealed class CardOwners
    {
        private readonly MediaAudioPlayer _audioPlayer;
        private readonly MediaVideoPlayer _videoPlayer;
        private readonly VisualElement _layer;
        private readonly Func<bool> _cardOpen;
        private readonly Action<string> _openCard;
        private readonly MediaPlayback _playback;
        private WallArSurface _arWall;
        private MediaService _mediaService;

        public CardOwners(MediaAudioPlayer audioPlayer, MediaVideoPlayer videoPlayer, VisualElement layer, Func<bool> cardOpen, Action<string> openCard,
            MediaPlayback playback)
        {
            _playback = playback ?? new MediaPlayback();
            _audioPlayer = audioPlayer;
            _videoPlayer = videoPlayer;
            _layer = layer;
            _cardOpen = cardOpen;
            _openCard = openCard;
        }

        public static CardOwners ForWall(GameObject host, WallSession wall, VisualElement layer, Func<IMediaSource> media, Func<float> clock,
            Func<bool> cardOpen, Action<string> openCard)
        {
            Func<CardSettings> settings = () => wall != null ? CardHost.Of(wall).CardSettings : null;
            var audioPlayer = ComponentOn<MediaAudioPlayer>(host);
            var videoPlayer = ComponentOn<MediaVideoPlayer>(host);
            audioPlayer.PollForOutputLoss = () => settings()?.container.audio_android_output_poll ?? false;
            var playback = wall != null ? MediaService.Of(wall).Playback : new MediaPlayback();
            var owners = new CardOwners(audioPlayer, videoPlayer, layer, cardOpen, openCard, playback);
            if (wall != null)
            {
                var service = MediaService.Of(wall);
                owners.MediaOf = () => service;
                owners._mediaService = service;
                service.Opened += owners.RefreshMini;
                service.Changed += owners.RefreshMini;
                service.Closed += owners.RefreshMini;
            }
            owners.UseAudio(new MediaAudioService(audioPlayer.CreateOutput(), media, clock, () => CardOptions.QueuesAudio(settings()?.container.audio_when_another_starts)));
            owners.UseVideo(new MediaVideoService(videoPlayer.CreateOutput(), media));
            owners.UsePreview(new MediaPreviewService(ComponentOn<MediaPreviewStage>(host), media));
            owners._arWall = new WallArSurface(wall);
            owners.UseArPlacement(new ArPlacementService(owners._arWall, media, id => WorldLayer.Of(wall)?.Place(id)));
            return owners;
        }

        private static T ComponentOn<T>(GameObject host) where T : Component =>
            host.GetComponent<T>() != null ? host.GetComponent<T>() : host.AddComponent<T>();

        public MiniDriver MiniDriver { get; private set; }
        public CardMiniFace MiniFace { get; private set; }
        public Func<MediaService> MediaOf { get; set; }

        public event Action CloseRequested;

        public IMediaAudio Audio { get; private set; }
        public MediaVideoService Video { get; private set; }
        public MediaPreviewService Preview { get; private set; }
        public ArPlacementService ArPlacement { get; private set; }

        private void RefreshMini() => MiniFace?.Refresh();

        public void UseAudio(MediaAudioService service)
        {
            if (Audio != null)
            {
                _playback.Release(Audio as IMediaPlayer);
                Audio.Changed -= RefreshMini;
                Audio.Stop();
                MiniDriver.Remove(MiniFace);
            }
            _audioPlayer.Service = service;
            if (MiniDriver == null)
            {
                var shell = new TsMini { name = "poi-card-mini" };
                shell.AddToClassList("ts-card");
                shell.AddToClassList("ts-theme-default");
                shell.AddToClassList("poi-card-mini");
                shell.style.display = DisplayStyle.None;
                _layer.Add(shell);
                MiniDriver = new MiniDriver(shell);
            }
            Audio = service;
            Audio.Changed += RefreshMini;
            MiniFace = new CardMiniFace(service)
            {
                Media = MediaOf, Video = Video, CardOpen = _cardOpen, PageOpen = () => MediaOf?.Invoke() != null && MediaOf().IsOpen,
            };
            MiniFace.OpenRequested += _openCard;
            MiniFace.CloseRequested += () => CloseRequested?.Invoke();
            MiniFace.Changed += MiniDriver.Tick;
            MiniDriver.Add(MiniFace);
            _playback.Play(service);
        }

        public void UseVideo(MediaVideoService service)
        {
            if (Video != null)
            {
                Video.CardClosed();
                Video.Changed -= RefreshMini;
            }
            _playback.Release(Video);
            _videoPlayer.Service = service;
            Video = service;
            Video.Changed += RefreshMini;
            if (MiniFace != null) MiniFace.Video = service;
            _playback.Play(service);
        }

        public void UsePreview(MediaPreviewService service)
        {
            Preview?.ReleaseAll();
            Preview = service;
        }

        public void UseArPlacement(ArPlacementService service)
        {
            ArPlacement?.Dispose();
            ArPlacement = service;
        }

        public void PointChosen(string poiId) => ArPlacement?.SelectionChanged(poiId);

        public void CardShown(string poiId, CardStrings strings)
        {
            MiniFace?.SetStrings(strings);
            Video?.CardShown(poiId);
            RefreshMini();
        }

        public void CardClosed()
        {
            Video?.CardClosed();
            Preview?.ReleaseCard();
            ArPlacement?.SelectionChanged(null);
            RefreshMini();
        }

        public void SwitchedOff()
        {
            Audio?.Stop();
            Video?.CardClosed();
            Preview?.ReleaseCard();
            ArPlacement?.Remove();
        }

        public void Dispose()
        {
            _playback.Release(Audio as IMediaPlayer);
            _playback.Release(Video);
            if (_mediaService != null)
            {
                _mediaService.Opened -= RefreshMini;
                _mediaService.Changed -= RefreshMini;
                _mediaService.Closed -= RefreshMini;
            }
            ArPlacement?.Dispose();
            _arWall?.Dispose();
        }
    }
}
