using System;
using UnityEngine;
using TileStories.Media;
using TileStories.Services;
using TileStories.Data;

namespace TileStories.Card
{
    // The card's face of the Mini (Detail Card > 4.1 Mini player; the Lab's mini-player.js): the place's photo and name (a tap opens the
    // card on the screen), the card's audio read-out and play / pause while an audio plays, X (closes the card; with no card open it ends
    // the audio). It wants the Mini while the card stands minimised (the app: the card's Peek stop) or an audio started in a card plays on
    // after it closed (MiniPlayerRule). It draws what the audio owner and the host say, and holds no audio state.
    public sealed class CardMiniFace : IMiniFace
    {
        public const string AudioButtonName = "mini-audio-play", GuideButtonName = "mini-guide";

        private readonly ICardAudio _audio;
        private TsMini _mini;
        private TsIconButton _play;
        private TsAvatarButton _guide;
        private CardStrings _strings;
        private IMediaSource _media;
        private string _photoPath = "";
        private Texture2D _photo;

        public CardMiniFace(ICardAudio audio) => _audio = audio;

        public MiniFace Kind => MiniFace.Card;

        // Set by the coordinator: an audio is active, the wall keeps it and no card is open to hold its own player
        public bool AudioVisible
        {
            get => _audioVisible;
            set
            {
                if (_audioVisible == value) return;
                _audioVisible = value;
                Changed?.Invoke();
            }
        }

        private bool _audioVisible;

        // Raised when the audio's wish for the Mini changed: the driver draws at once, as the card's own bar always did
        public event Action Changed;

        // Set by the host: the card stands minimised (null: it never does here)
        public Func<bool> Minimised { get; set; }

        // Set by the host: the guide's lit Avatar button stands in the minimised card's Mini while no tour plays (DC-45; 4.1 Mini player >
        // The guide's button with no tour). Its tap runs the card's Guide action (the guide's panel over the Mini); null: never
        public Func<bool> GuideButtonOn { get; set; }

        public string PlaceId { get; private set; } = "";
        public string PlaceName { get; private set; } = "";
        public string PlaceLine { get; private set; } = "";

        // Raised with the point whose card should open on the screen (the audio's card, or the minimised card's own)
        public event Action<string> OpenRequested;

        // Raised when X is tapped with a card open: the host closes it
        public event Action CloseRequested;

        public bool Wants => AudioVisible || IsMinimised;

        private bool IsMinimised => Minimised != null && Minimised() && PlaceId != "";

        public void SetStrings(CardStrings strings) => _strings = strings;

        // The place the card shows now (id "" for none), its photo's path in `media`
        public void Place(string poiId, string name, string line, string photoPath, IMediaSource media)
        {
            PlaceId = poiId ?? "";
            PlaceName = name ?? "";
            PlaceLine = line ?? "";
            DropPhoto();
            _media = media;
            _photoPath = photoPath ?? "";
        }

        // Its look is CardParts.uss (it keeps its size in the Mini's row)
        public const string GuideButtonClass = "poi-card-mini__guide";

        public void Bind(TsMini mini)
        {
            _mini = mini;
            _play = new TsIconButton("play", "glass", "s", OnPlay) { name = AudioButtonName };
            mini.Controls.Add(_play);
            _guide = new TsAvatarButton(AvatarBadgeRule.S, OnGuide) { name = GuideButtonName, State = AvatarState.Cta };
            _guide.AddToClassList(GuideButtonClass);
            _guide.tooltip = AppWords.Get("main_bar_guide");
            PoiCardHost.DressGuideFace?.Invoke(_guide.Face);
            mini.Controls.Add(_guide);
            mini.OpenTapped += OnOpen;
            mini.CloseTapped += OnClose;
            if (_photo == null && _photoPath != "") _photo = _media?.Load<Texture2D>(_photoPath);
        }

        public void Release(TsMini mini)
        {
            mini.OpenTapped -= OnOpen;
            mini.CloseTapped -= OnClose;
            _play?.RemoveFromHierarchy();
            _play = null;
            _guide?.RemoveFromHierarchy();
            _guide = null;
            DropPhoto();
            _mini = null;
        }

        public void Tick(TsMini mini)
        {
            var current = _audio.Current;
            bool active = current != null && _audio.State != CardAudioState.Idle;
            bool placed = IsMinimised;
            bool playing = _audio.State == CardAudioState.Playing;
            if (placed && _photo == null && _photoPath != "") _photo = _media?.Load<Texture2D>(_photoPath);
            string sub = placed ? PlaceLine : "";
            if (active)
            {
                float position = _audio.Position, length = _audio.Length;
                sub = length > 0f ? AudioTimeRule.Format(position) + " / " + AudioTimeRule.Format(length) : AudioTimeRule.Format(position);
            }
            mini.Name(placed ? PlaceName : current?.Title ?? "", sub, placed ? _photo : null);
            _play.style.display = active ? UnityEngine.UIElements.DisplayStyle.Flex : UnityEngine.UIElements.DisplayStyle.None;
            _play.Icon = playing ? "pause" : "play";
            _guide.style.display = placed && GuideButtonOn != null && GuideButtonOn() ? UnityEngine.UIElements.DisplayStyle.Flex : UnityEngine.UIElements.DisplayStyle.None;
            _play.tooltip = _strings?.Get(playing ? CardStrings.Keys.AudioPause : CardStrings.Keys.AudioPlay) ?? "";
            mini.OpenButton.tooltip = _strings?.Get(CardStrings.Keys.MiniPlayerOpen) ?? "";
            mini.CloseButton.tooltip = _strings?.Get(CardStrings.Keys.MiniPlayerStop) ?? "";
            // - the card's flow (WP-110): Up while the card stands minimised (Tablet + Mini, Mini only) -> back at Half, as a tap on the name
            mini.End(placed ? "up" : null, _strings?.Get(CardStrings.Keys.FlowUp) ?? "", placed ? OnOpen : null);
        }

        // The guide's button: the guide's panel over the Mini (the card's Guide action, as the bar's item and the floating button run it)
        private void OnGuide() => PoiCardHost.RunAction(CardNavBarSettings.GuideAction, PlaceId, "the Mini's Guide button");

        public TsAvatarButton GuideButton => _guide;

        private void OnPlay()
        {
            if (_audio.Current != null) _audio.Toggle(_audio.Current);
        }

        // The name or Up: the card on the screen again (the minimised card's own at Half, else the audio's card)
        private void OnOpen()
        {
            string id = IsMinimised ? PlaceId : _audio.Current?.PoiId;
            if (!string.IsNullOrEmpty(id)) OpenRequested?.Invoke(id);
        }

        private void OnClose()
        {
            if (IsMinimised) CloseRequested?.Invoke();
            else _audio.Stop();
        }

        private void DropPhoto()
        {
            if (_photo != null) _media?.Release(_photoPath);
            _photo = null;
        }
    }
}
