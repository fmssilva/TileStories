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

        public ICardVideo Video { get; set; }
        public Func<MediaService> Media { get; set; }

        private MediaService.Held Held => Media?.Invoke()?.Holding;

        public bool MediaShown => MediaVisible && !IsMinimised && Held != null && FloatingVideo.Current == null;

        public event Action Changed;

        public Func<bool> Minimised { get; set; }

        public Func<bool> GuideButtonOn { get; set; }

        public string PlaceId { get; private set; } = "";
        public string PlaceName { get; private set; } = "";
        public string PlaceLine { get; private set; } = "";

        public event Action<string> OpenRequested;

        public event Action CloseRequested;

        public bool Wants => AudioVisible || IsMinimised || MediaShown;

        private bool IsMinimised => Minimised != null && Minimised() && PlaceId != "";

        public void SetStrings(CardStrings strings) => _strings = strings;

        public void Place(string poiId, string name, string line, string photoPath, IMediaSource media)
        {
            PlaceId = poiId ?? "";
            PlaceName = name ?? "";
            PlaceLine = line ?? "";
            DropPhoto();
            _media = media;
            _photoPath = photoPath ?? "";
        }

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
            TsMini.DressMark(_mark);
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
            mini.End(placed ? "up" : null, _strings?.Get(CardStrings.Keys.FlowUp) ?? "", placed ? OnOpen : null);
        }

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
