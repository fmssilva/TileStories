using System;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.Card
{
    // Joins the card's audio owner to the card's comings and goings (_3.1 step 9A), so PoiCardHost stays thin: it tells this a card was
    // shown or closed, and this applies the wall's Keep Audio Playing (MiniPlayerRule.StopsWithCard) and keeps the Mini's card face wanting the Mini as
    // MiniPlayerRule.IsVisible says. Plain C#; both hosts (the wall's PoiCardHost and the Phase A harness) build one, so the card behaves
    // the same in both.
    public sealed class CardAudioCoordinator
    {
        public ICardAudio Audio { get; }
        public CardMiniFace Mini { get; }

        private readonly Func<CardSettings> _settings;
        private readonly Func<bool> _cardOpen;

        // `settings`: the wall's card settings now (a live edit of Keep Audio Playing reaches the next close); `cardOpen`: whether a card is open
        public CardAudioCoordinator(ICardAudio audio, CardMiniFace mini, Func<CardSettings> settings, Func<bool> cardOpen)
        {
            Audio = audio;
            Mini = mini;
            _settings = settings;
            _cardOpen = cardOpen;
            Audio.Changed += Refresh;
        }

        // A card was shown for `poiId` in `strings`' language: audio that belongs to another point stops with Keep Audio Playing off
        public void CardShown(string poiId, CardStrings strings)
        {
            if (!HoldsMedia && MiniPlayerRule.StopsWithCard(KeepAudio(), Audio.Current?.PoiId, poiId)) Audio.Stop();
            Mini.SetStrings(strings);
            Refresh();
        }

        // The card closed: with Keep Audio Playing off its audio stops; otherwise the mini-player takes over
        public void CardClosed()
        {
            if (!HoldsMedia && MiniPlayerRule.StopsWithCard(KeepAudio(), Audio.Current?.PoiId, null)) Audio.Stop();
            Refresh();
        }

        // Stop everything (the host is switched off): nothing may play with no card and no mini-player to control it
        public void Shutdown()
        {
            Audio.Stop();
            Refresh();
        }

        // Set by the host: the card's video owner (a Media item's video holds the Mini too) and whether a Media item page is open
        public ICardVideo Video
        {
            get => _video;
            set
            {
                if (_video != null) _video.Changed -= Refresh;
                _video = value;
                if (_video != null) _video.Changed += Refresh;
                Mini.Video = value;
                Refresh();
            }
        }

        public Func<bool> PageOpen { get; set; }

        private ICardVideo _video;

        // A Media item's audio holds the audio owner (it outlives the card's comings and goings, MD-274)
        private bool HoldsMedia => Audio.Current != null && Audio.Current.Media;

        // Tell the Mini's card face whether the audio, or a Media item's sound, shows there, as the sound, the card and the page stand
        public void Refresh()
        {
            bool audio = Audio.State != CardAudioState.Idle;
            Mini.AudioVisible = !HoldsMedia && MiniPlayerRule.IsVisible(audio, KeepAudio(), _cardOpen());
            bool video = _video != null && _video.State != CardVideoState.Idle && _video.Current != null && _video.Current.Media;
            Mini.MediaVisible = MiniPlayerRule.MediaShows((audio && HoldsMedia) || video, PageOpen != null && PageOpen(), _cardOpen());
        }

        private bool KeepAudio() => _settings()?.container.keep_audio_on_close ?? true;
    }
}
