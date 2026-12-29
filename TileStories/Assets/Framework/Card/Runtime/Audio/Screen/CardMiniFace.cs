// The card's face of the Mini (Detail Card > 4.1 Mini player).
// Média's held sound, else the minimised card's place. Sound or video left playing (md-24): cover, title, «2 of 3 · 1:28», play / pause, ⌃ back to the item, the chapter marks. The place (dc-06):
// photo, name, the hero's overline, a tap opens the card, ✕ closes it. Both carry the Guide button; icons by function (TsIcons).
using System;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class CardMiniFace : IMiniFace
    {
        public const string AudioButtonName = "mini-audio-play", GuideButtonName = "mini-guide", GuideButtonClass = "poi-card-mini__guide";

        private readonly IMediaAudio _audio;
        private TsMini _mini;
        private TsIconButton _play;
        private TsAvatarButton _guide;
        private CardStrings _strings;
        private IMediaSource _media;
        private string _photoPath = "";
        private Texture2D _photo;
        private TsIcon _mark;
        private TsProgress _bar;

        public CardMiniFace(IMediaAudio audio) => _audio = audio;

        public MiniFace Kind => MiniFace.Card;

        public IMediaVideo Video { get; set; }
        public Func<MediaService> Media { get; set; }
        public Func<bool> PageOpen { get; set; }
        public Func<bool> CardOpen { get; set; }
        public Func<bool> Minimised { get; set; }
        public Func<bool> GuideButtonOn { get; set; }

        public event Action Changed;
        public event Action<string> OpenRequested;
        public event Action CloseRequested;

        public string PlaceId { get; private set; } = "";
        public string PlaceName { get; private set; } = "";
        public string PlaceLine { get; private set; } = "";

        public TsAvatarButton GuideButton => _guide;

        private MediaService.Held Held => Media?.Invoke()?.Holding;

        private bool SoundOn => _audio != null && _audio.Current != null && _audio.State != MediaAudioState.Idle;

        private bool VideoOn => Video != null && Video.State != MediaVideoState.Idle && Video.Current != null && Video.Current.Media;

        private bool IsMinimised => Minimised != null && Minimised() && PlaceId != "";

        private bool CardUp => CardOpen != null && CardOpen() && !IsMinimised;

        public bool MediaShown => Held != null && FloatingVideo.Current == null &&
                                  MiniPlayerRule.MediaShows(SoundOn || VideoOn, PageOpen != null && PageOpen(), CardUp);

        public bool Wants => MediaShown || IsMinimised;

        public void Refresh() => Changed?.Invoke();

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

        public void Bind(TsMini mini)
        {
            _mini = mini;
            _play = new TsIconButton(TsIcons.Play, "glass", "s", OnPlay) { name = AudioButtonName, Form = ButtonStateRule.FormChecked };
            mini.Controls.Add(_play);
            _guide = new TsAvatarButton(AvatarBadgeRule.S, OnGuide) { name = GuideButtonName, State = AvatarState.Cta };
            _guide.AddToClassList(GuideButtonClass);
            _guide.tooltip = AppWords.Get("main_bar_guide");
            PoiCardHost.DressGuideFace?.Invoke(_guide.Face);
            mini.Controls.Add(_guide);
            mini.OpenTapped += OnOpen;
            mini.CloseTapped += OnClose;
            _mark = new TsIcon { name = "mini-mark", pickingMode = PickingMode.Ignore };
            TsMini.DressMark(_mark);
            mini.Pic.Add(_mark);
            _bar = new TsProgress("time", 0f) { name = "mini-bar", Marks = true, pickingMode = PickingMode.Ignore };
            mini.Foot.Add(_bar);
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
            _guide.style.display = GuideButtonOn != null && GuideButtonOn() ? DisplayStyle.Flex : DisplayStyle.None;
            mini.CloseButton.tooltip = _strings?.Get(CardStrings.Keys.MiniPlayerStop) ?? "";
            if (MediaShown) TickSound(mini);
            else TickPlace(mini);
        }

        private void TickPlace(TsMini mini)
        {
            _mark.style.display = DisplayStyle.None;
            mini.ShowFoot(false);
            _play.style.display = DisplayStyle.None;
            if (_photo == null && _photoPath != "") _photo = _media?.Load<Texture2D>(_photoPath);
            mini.Name(PlaceName, PlaceLine, _photo);
            mini.OpenButton.tooltip = _strings?.Get(CardStrings.Keys.MiniPlayerOpen) ?? "";
            mini.End("up", _strings?.Get(CardStrings.Keys.FlowUp) ?? "", OnOpen);
        }

        private void TickSound(TsMini mini)
        {
            var held = Held;
            bool sound = SoundOn;
            bool playing = sound ? _audio.State == MediaAudioState.Playing : Video.State == MediaVideoState.Playing;
            float position = sound ? _audio.Position : Video.Position;
            float length = sound ? _audio.Length : Video.Length;
            mini.Name(MediaItemPage.Name(held.Record), MiniPlayerRule.MediaLine(held.Index, held.Count, position, AppWords.Get("md_n_of")), held.Cover);
            mini.Pic.style.display = DisplayStyle.Flex;
            _mark.Key = sound ? TsIcons.Listen : TsIcons.Play;
            _mark.style.display = DisplayStyle.Flex;
            _play.style.display = DisplayStyle.Flex;
            _play.Icon = playing ? TsIcons.Pause : TsIcons.Play;
            _play.Strong = playing;
            _play.tooltip = AppWords.Get("md_key_play");
            mini.OpenButton.tooltip = MediaItemPage.Name(held.Record);
            mini.End("up", _strings?.Get(CardStrings.Keys.FlowUp) ?? "", OnOpen);
            var spans = new System.Collections.Generic.List<TsProgress.Span>();
            foreach (var g in SegmentBarRule.Layout(ItemPlayback.ChaptersOf(held.Record, length), length, _bar.Width, 3f, position))
                spans.Add(new TsProgress.Span(g.X, g.Width, g.Current, g.Fill, ""));
            _bar.Show(spans, false);
            mini.ShowFoot(true);
        }

        private void OnGuide() => PoiCardHost.RunAction(CardNavBarSettings.GuideAction, PlaceId, "the Mini's Guide button");

        private void OnPlay()
        {
            if (!MediaShown) return;
            if (SoundOn) _audio.Toggle(_audio.Current);
            else if (Video.State == MediaVideoState.Playing) Video.Pause();
            else Video.Resume();
        }

        private void OnOpen()
        {
            if (MediaShown) Media?.Invoke()?.ReturnToHeld();
            else if (IsMinimised) OpenRequested?.Invoke(PlaceId);
        }

        private void OnClose()
        {
            if (MediaShown)
            {
                if (SoundOn) _audio.Stop();
                else Video.Stop();
                return;
            }
            if (IsMinimised) CloseRequested?.Invoke();
        }

        private void DropPhoto()
        {
            if (_photo != null) _media?.Release(_photoPath);
            _photo = null;
        }
    }
}
