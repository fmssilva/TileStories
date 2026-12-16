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
    // The Media face (MD-287, 389, 573): a Media item's sound left playing (MediaVisible) shows its cover with the kind's mark (headphones,
    // or play for a video), its title on one line, «2 of 3 · 1:28» (MiniPlayerRule.MediaLine), play/pause (Selected while it plays), the
    // Guide, Up (back to the item page at the same point) and the time bar with its chapter marks at the foot; X ends that sound.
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
        private TsIcon _mark;
        private TsProgress _bar;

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

        // Set by the coordinator: a Media item's sound plays with no page and no card open to show it (MiniPlayerRule.MediaShows)
        public bool MediaVisible
        {
            get => _mediaVisible;
            set
            {
                if (_mediaVisible == value) return;
                _mediaVisible = value;
                Changed?.Invoke();
            }
        }

        private bool _mediaVisible;

        // Set by the host: the card's video owner (a Media item's video) and the wall's Media service (what the item page left playing)
        public ICardVideo Video { get; set; }
        public Func<MediaService> Media { get; set; }

        private MediaService.Held Held => Media?.Invoke()?.Holding;

        // The Media face shows: a Media sound is left playing, its item is held and the floating video does not stand for it
        public bool MediaShown => MediaVisible && !IsMinimised && Held != null && FloatingVideo.Current == null;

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

        public bool Wants => AudioVisible || IsMinimised || MediaShown;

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
            _play = new TsIconButton("play", "glass", "s", OnPlay) { name = AudioButtonName, Form = ButtonStateRule.FormChecked };
            mini.Controls.Add(_play);
            _guide = new TsAvatarButton(AvatarBadgeRule.S, OnGuide) { name = GuideButtonName, State = AvatarState.Cta };
            _guide.AddToClassList(GuideButtonClass);
            _guide.tooltip = AppWords.Get("main_bar_guide");
            PoiCardHost.DressGuideFace?.Invoke(_guide.Face);
            mini.Controls.Add(_guide);
            mini.OpenTapped += OnOpen;
            mini.CloseTapped += OnClose;
            _mark = new TsIcon { name = "mini-mark", pickingMode = UnityEngine.UIElements.PickingMode.Ignore };
            _mark.AddToClassList(TsMini.Block + "__mark");
            mini.Pic.Add(_mark);
            _bar = new TsProgress("time", 0f) { name = "mini-bar", Marks = true, pickingMode = UnityEngine.UIElements.PickingMode.Ignore };
            mini.Foot.Add(_bar);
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
            _mark?.RemoveFromHierarchy();
            _mark = null;
            _bar?.RemoveFromHierarchy();
            _bar = null;
            DropPhoto();
            _mini = null;
        }

        public void Tick(TsMini mini)
        {
            _mark.style.display = UnityEngine.UIElements.DisplayStyle.None;
            if (MediaShown) { TickMedia(mini); return; }
            mini.ShowFoot(false);
            _play.Strong = false;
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

        // The Media face: what the item page left playing, read from its owner (the card's audio, else its video)
        private void TickMedia(TsMini mini)
        {
            var held = Held;
            bool audio = _audio.Current != null && _audio.Current.Media;
            bool playing = audio ? _audio.State == CardAudioState.Playing : Video != null && Video.State == CardVideoState.Playing;
            float position = audio ? _audio.Position : Video?.Position ?? 0f;
            float length = audio ? _audio.Length : Video?.Length ?? 0f;
            string line = MiniPlayerRule.MediaLine(held.Index, held.Count, position, AppWords.Get("md_n_of"));
            mini.Name(MediaItemPage.Name(held.Record), line, held.Cover);
            mini.Pic.style.display = UnityEngine.UIElements.DisplayStyle.Flex;
            _mark.Key = audio ? "headphones" : "play";
            _mark.style.display = UnityEngine.UIElements.DisplayStyle.Flex;
            _play.style.display = UnityEngine.UIElements.DisplayStyle.Flex;
            _play.Icon = playing ? "pause" : "play";
            _play.Strong = playing;
            _play.tooltip = AppWords.Get("md_key_play");
            _guide.style.display = GuideButtonOn != null && GuideButtonOn() ? UnityEngine.UIElements.DisplayStyle.Flex : UnityEngine.UIElements.DisplayStyle.None;
            mini.OpenButton.tooltip = MediaItemPage.Name(held.Record);
            mini.CloseButton.tooltip = _strings?.Get(CardStrings.Keys.MiniPlayerStop) ?? "";
            mini.End("up", _strings?.Get(CardStrings.Keys.FlowUp) ?? "", OnOpen);
            var segments = SegmentBarRule.Layout(ItemPlayback.ChaptersOf(held.Record, length), length, _bar.Width, 3f, position);
            var spans = new System.Collections.Generic.List<TsProgress.Span>();
            foreach (var g in segments) spans.Add(new TsProgress.Span(g.X, g.Width, g.Current, g.Fill, ""));
            _bar.Show(spans, false);
            mini.ShowFoot(true);
        }

        private bool MediaAudio => _audio.Current != null && _audio.Current.Media;

        // The guide's button: the guide's panel over the Mini (the card's Guide action, as the bar's item and the floating button run it)
        private void OnGuide() => PoiCardHost.RunAction(CardNavBarSettings.GuideAction, PlaceId, "the Mini's Guide button");

        public TsAvatarButton GuideButton => _guide;

        private void OnPlay()
        {
            if (MediaShown && !MediaAudio && Video != null)
            {
                if (Video.State == CardVideoState.Playing) Video.Pause();
                else Video.Resume();
                return;
            }
            if (_audio.Current != null) _audio.Toggle(_audio.Current);
        }

        // The name or Up: the card on the screen again (the minimised card's own at Half, else the audio's card)
        private void OnOpen()
        {
            if (MediaShown) { Media?.Invoke()?.ReturnToHeld(); return; }
            string id = IsMinimised ? PlaceId : _audio.Current?.PoiId;
            if (!string.IsNullOrEmpty(id)) OpenRequested?.Invoke(id);
        }

        private void OnClose()
        {
            if (MediaShown)
            {
                if (MediaAudio) _audio.Stop();
                else Video?.Stop();
                return;
            }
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
