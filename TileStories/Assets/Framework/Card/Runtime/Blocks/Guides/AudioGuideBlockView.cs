// The audio_guide block (_3.1 Tier 4): one clip, played by ICardAudio.
// player: TsTransport play key beside title and «time / length», TsProgress time bar, speed and captions TsChips, the caption
// line of the moment (VttRule); it draws what the owner says (Changed). A clip that cannot load shows «Audio unavailable».
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class AudioGuideBlockView : IBlockView
    {
        public VisualElement Root { get; }
        public TsIconButton PlayButton { get; }
        public TsIcon PlayGlyph => PlayButton.Q<TsIcon>();
        public TsText Title { get; }
        public TsText TimeText { get; }
        public TsText Note { get; }
        public TsProgress Scrubber { get; }
        public TsChip SpeedChip { get; }
        public TsChip CaptionsButton { get; }
        public TsText CaptionLine { get; }

        public AudioTrack Track { get; private set; }
        public bool ClipAvailable { get; private set; }
        public bool CaptionsShown { get; private set; }
        public IReadOnlyList<VttRule.Cue> Cues { get; private set; } = System.Array.Empty<VttRule.Cue>();
        public string Variant { get; private set; } = "";

        private ICardAudio _audio;
        private CardStrings _strings;
        private IReadOnlyList<float> _speeds = AudioSpeedRule.OptionsOf(null);
        private float _clipLength;
        private string _variantClass;

        public AudioGuideBlockView()
        {
            Root = new VisualElement { name = "card-audio" };
            Root.AddToClassList("card-block");
            Root.AddToClassList("card-audio");
            PlayButton = TsTransport.Key(TsIcons.Play, () => _audio?.Toggle(Track), name: "card-audio-play");
            Title = new TsText("", "heading") { pickingMode = PickingMode.Ignore };
            TimeText = new TsText("", "caption") { Quiet = true, pickingMode = PickingMode.Ignore };
            Note = new TsText("", "caption") { pickingMode = PickingMode.Ignore };
            var top = new TsBeside(PlayButton, centred: true) { pickingMode = PickingMode.Ignore };
            top.Add(Title);
            top.Add(TimeText);
            top.Add(Note);
            Scrubber = new TsProgress("time", 0f) { name = "card-audio-scrubber" };
            Scrubber.Sought += fraction =>
            {
                if (Variant == BuiltInBlocks.AudioGuidePlayer && ClipAvailable && _audio != null && _audio.IsCurrent(Track))
                    _audio.Seek(AudioTimeRule.TimeAt(fraction, _audio.Length));
            };
            var chips = new TsChipRow();
            SpeedChip = new TsChip("") { name = "card-audio-speed" };
            SpeedChip.clicked += () => _audio?.SetSpeed(AudioSpeedRule.Next(_speeds, _audio.Speed));
            CaptionsButton = new TsChip("") { name = "card-audio-captions" };
            CaptionsButton.clicked += () => SetCaptionsShown(!CaptionsShown);
            chips.Add(SpeedChip);
            chips.Add(CaptionsButton);
            CaptionLine = new TsText("", "body") { name = "card-audio-caption-line", pickingMode = PickingMode.Ignore };
            Root.Add(top);
            Root.Add(Scrubber);
            Root.Add(chips);
            Root.Add(CaptionLine);
        }

        public void Bind(BlockInstanceData instance, BlockBindContext context)
        {
            Unbind();
            Variant = context.Variant;
            _variantClass = "card-audio--" + Variant;
            Root.AddToClassList(_variantClass);
            _strings = context.Strings;
            _audio = context.Audio;
            var read = new BlockFieldReader(instance, context.At);

            string title = read.Text(BuiltInBlocks.AudioGuideTitleField);
            if (title.Length == 0) title = BlockStackBuilder.CardTitleOf(context.Poi, context.At);
            string clipPath = read.ValidAsset(BuiltInBlocks.AudioGuideClipField, MediaKind.Audio);
            Track = new AudioTrack(context.Poi?.id, clipPath, title);
            _audio?.UpdateTitle(Track);
            var clip = clipPath.Length > 0 ? context.Media?.Load<AudioClip>(clipPath) : null;
            ClipAvailable = clip != null;
            _clipLength = clip != null ? clip.length : 0f;

            string captionsPath = read.ValidAsset(BuiltInBlocks.AudioGuideCaptionsField, MediaKind.Captions);
            var captions = captionsPath.Length > 0 ? context.Media?.Load<TextAsset>(captionsPath) : null;
            Cues = captions != null ? VttRule.Parse(captions.text) : System.Array.Empty<VttRule.Cue>();

            string preset = MediaKitRule.Speeds(read.Value(BuiltInBlocks.AudioGuideSpeedsField), context.MediaKit);
            _speeds = AudioSpeedRule.OptionsOf(preset);
            SpeedChip.style.display = AudioSpeedRule.OffersChoice(preset) && ClipAvailable ? DisplayStyle.Flex : DisplayStyle.None;
            CaptionsButton.style.display = Cues.Count > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            CaptionsShown = Cues.Count > 0 && MediaKitRule.Captions(read.Value(BuiltInBlocks.AudioGuideCaptionsStartField), context.MediaKit);

            Title.text = title;
            TimeText.style.display = StyleKeyword.Null;
            CaptionsButton.Words = _strings?.Get(CardStrings.Keys.AudioCaptions) ?? "";
            CaptionsButton.tooltip = CaptionsButton.Words;
            SpeedChip.tooltip = _strings?.Get(CardStrings.Keys.AudioSpeed) ?? "";
            Scrubber.tooltip = _strings?.Get(CardStrings.Keys.AudioSeek) ?? "";
            Scrubber.style.display = ClipAvailable ? DisplayStyle.Flex : DisplayStyle.None;
            Scrubber.Band.pickingMode = Scrubber.pickingMode = Variant == BuiltInBlocks.AudioGuidePlayer && ClipAvailable ? PickingMode.Position : PickingMode.Ignore;
            PlayButton.SetEnabled(ClipAvailable);
            if (_audio != null) _audio.Changed += Refresh;
            Refresh();
        }

        public void Unbind()
        {
            if (_audio != null) _audio.Changed -= Refresh;
            _audio = null;
            Track = null;
            Cues = System.Array.Empty<VttRule.Cue>();
            if (_variantClass != null) Root.RemoveFromClassList(_variantClass);
            _variantClass = null;
        }

        public void SetCaptionsShown(bool shown)
        {
            CaptionsShown = shown && Cues.Count > 0;
            Refresh();
        }

        public void Refresh()
        {
            if (Track == null) return;
            bool current = _audio != null && _audio.IsCurrent(Track);
            bool playing = current && _audio.State == CardAudioState.Playing;
            bool queued = _audio != null && _audio.IsQueued(Track);
            float position = current ? _audio.Position : 0f;
            float length = current && _audio.Length > 0f ? _audio.Length : _clipLength;

            PlayButton.Icon = playing ? TsIcons.Pause : TsIcons.Play;
            Root.EnableInClassList("card-audio--playing", playing);
            Root.EnableInClassList("card-audio--queued", queued);
            Root.EnableInClassList("card-audio--unavailable", !ClipAvailable);
            PlayButton.tooltip = _strings?.Get(playing ? CardStrings.Keys.AudioPause : CardStrings.Keys.AudioPlay) ?? "";

            TimeText.text = length > 0f ? AudioTimeRule.Format(position) + " / " + AudioTimeRule.Format(length) : AudioTimeRule.Format(position);
            Scrubber.ShowPlayed(AudioTimeRule.Fraction(position, length));
            SpeedChip.Words = AudioSpeedRule.Label(_audio != null ? _audio.Speed : AudioSpeedRule.Normal);

            string note = !ClipAvailable ? _strings?.Get(CardStrings.Keys.AudioUnavailable) ?? "" : queued ? _strings?.Get(CardStrings.Keys.AudioQueued) ?? "" : "";
            Note.text = note;
            Note.style.display = note.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;

            CaptionsButton.On = CaptionsShown;
            CaptionLine.style.display = CaptionsShown && Variant == BuiltInBlocks.AudioGuidePlayer ? DisplayStyle.Flex : DisplayStyle.None;
            CaptionLine.text = CaptionsShown && current ? VttRule.TextAt(Cues, position) : "";
        }
    }
}
