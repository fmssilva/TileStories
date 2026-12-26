// The wall card's owners: audio, video, preview, AR placement, the Mini.
// _3.1 15.4.2: kept together so PoiCardHost only wires them; the ONE audio owner (its Mini face after the card closes, CardAudioCoordinator) and the ONE video owner kept to the app's one playback (Media's MediaPlayback), the 3D/360 preview slots and the AR placement (a client of the world container: its place's group, U-MD-3D-WORLD); blocks reach them through BlockBindContext.
// Each Use* swaps one owner (the host's own, or a test's) and lets the old one go first; a point chosen, the card closed, switched off or gone: the owners follow (a placed model goes unless its block keeps it).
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
        private readonly CardAudioPlayer _audioPlayer;
        private readonly CardVideoPlayer _videoPlayer;
        private readonly VisualElement _layer;
        private readonly Func<CardSettings> _settings;
        private readonly Func<bool> _cardOpen;
        private readonly Action<string> _openAudiosCard;
        private readonly MediaPlayback _playback;

        public CardOwners(CardAudioPlayer audioPlayer, CardVideoPlayer videoPlayer, VisualElement layer, Func<CardSettings> settings, Func<bool> cardOpen,
            Action<string> openAudiosCard, MediaPlayback playback)
        {
            _playback = playback ?? new MediaPlayback();
            _audioPlayer = audioPlayer;
            _videoPlayer = videoPlayer;
            _layer = layer;
            _settings = settings;
            _cardOpen = cardOpen;
            _openAudiosCard = openAudiosCard;
        }

        public static CardOwners ForWall(GameObject host, WallSession wall, VisualElement layer, Func<IMediaSource> media, Func<float> clock,
            Func<bool> cardOpen, Action<string> openAudiosCard)
        {
            Func<CardSettings> settings = () => wall != null ? CardHost.Of(wall).CardSettings : null;
            var audioPlayer = ComponentOn<CardAudioPlayer>(host);
            var videoPlayer = ComponentOn<CardVideoPlayer>(host);
            audioPlayer.PollForOutputLoss = () => settings()?.container.audio_android_output_poll ?? false;
            var playback = wall != null ? MediaService.Of(wall).Playback : new MediaPlayback();
            var owners = new CardOwners(audioPlayer, videoPlayer, layer, settings, cardOpen, openAudiosCard, playback);
            if (wall != null)
            {
                var service = MediaService.Of(wall);
                owners.MediaOf = () => service;
                owners._mediaService = service;
                service.Opened += owners.RefreshMini;
                service.Changed += owners.RefreshMini;
                service.Closed += owners.RefreshMini;
            }
            owners.UseAudio(new CardAudioService(audioPlayer.CreateOutput(), media, clock, () => CardOptions.QueuesAudio(settings()?.container.audio_when_another_starts)));
            owners.UseVideo(new CardVideoService(videoPlayer.CreateOutput(), media));
            owners.UsePreview(new CardPreviewService(ComponentOn<CardPreviewStage>(host), media));
            owners._arWall = new WallArSurface(wall);
            owners.UseArPlacement(new ArPlacementService(owners._arWall, media, id => WorldLayer.Of(wall)?.Place(id)));
            return owners;
        }

        private static T ComponentOn<T>(GameObject host) where T : Component =>
            host.GetComponent<T>() != null ? host.GetComponent<T>() : host.AddComponent<T>();

        private WallArSurface _arWall;

        public MiniDriver MiniDriver { get; private set; }
        public CardMiniFace MiniFace => AudioCoordinator?.Mini;

        public Func<MediaService> MediaOf { get; set; }

        private MediaService _mediaService;

        private void RefreshMini() => AudioCoordinator?.Refresh();

        public event Action CloseRequested;

        public CardAudioCoordinator AudioCoordinator { get; private set; }
        public ICardAudio Audio => AudioCoordinator?.Audio;
        public CardVideoService Video { get; private set; }
        public CardPreviewService Preview { get; private set; }
        public ArPlacementService ArPlacement { get; private set; }

        public void UseAudio(CardAudioService service)
        {
            if (AudioCoordinator != null)
            {
                _playback.Release(AudioCoordinator.Audio as IMediaPlayer);
                AudioCoordinator.Shutdown();
                MiniDriver.Remove(AudioCoordinator.Mini);
            }
            _audioPlayer.Service = service;
            if (MiniDriver == null)
            {
                var shell = new TsMini { name = "poi-card-mini" };
                shell.AddToClassList("ts-card");
                shell.AddToClassList("ts-theme-default");
                shell.AddToClassList("poi-card-mini");
                shell.style.display = UnityEngine.UIElements.DisplayStyle.None;
                _layer.Add(shell);
                MiniDriver = new MiniDriver(shell);
            }
            var face = new CardMiniFace(service);
            face.OpenRequested += _openAudiosCard;
            face.CloseRequested += () => CloseRequested?.Invoke();
            MiniDriver.Add(face);
            face.Changed += MiniDriver.Tick;
            face.Media = MediaOf;
            AudioCoordinator = new CardAudioCoordinator(service, face, _settings, _cardOpen)
                { PageOpen = () => MediaOf?.Invoke() != null && MediaOf().IsOpen };
            AudioCoordinator.Video = Video;
            _playback.Play(service);
        }

        public void UseVideo(CardVideoService service)
        {
            Video?.CardClosed();
            _playback.Release(Video);
            _videoPlayer.Service = service;
            Video = service;
            if (AudioCoordinator != null) AudioCoordinator.Video = service;
            _playback.Play(service);
        }

        public void UsePreview(CardPreviewService service)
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
            AudioCoordinator?.CardShown(poiId, strings);
            Video?.CardShown(poiId);
        }

        public void CardClosed()
        {
            AudioCoordinator?.CardClosed();
            Video?.CardClosed();
            Preview?.ReleaseCard();
            ArPlacement?.SelectionChanged(null);
        }

        public void SwitchedOff()
        {
            AudioCoordinator?.Shutdown();
            Video?.CardClosed();
            Preview?.ReleaseCard();
            ArPlacement?.Remove();
        }

        public void Dispose()
        {
            _playback.Release(AudioCoordinator?.Audio as IMediaPlayer);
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
