using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    // The guides family: what the visitor listens to -- an audio guide in a full player (no hero chip, DC-02: the audio plays in its block).
    // Part of BuiltInBlocks (BuiltInBlocks.cs registers every kind, in catalog order): each kind's key, variant and
    // field constants first, then the definitions.
    public static partial class BuiltInBlocks
    {
        public const string AudioGuideKind = "audio_guide";
        public const string AudioGuidePlayer = "player";
        public const string AudioGuideClipField = "clip";
        public const string AudioGuideCaptionsField = "captions";
        public const string AudioGuideTitleField = "title";
        public const string AudioGuideSpeedsField = "speeds";
        public const string AudioGuideCaptionsStartField = "captions_start";

        // Tier 4: one clip the visitor listens to. Every player drives the card's ONE audio owner, so two players that name the same clip
        // show one playing state.
        public static readonly BlockKindDefinition AudioGuide = new()
        {
            Key = AudioGuideKind,
            IconKey = CardIconKeys.Listen,
            Family = BuiltInFamilies.Guides,
            Format = CardOptions.FormatListen,
            // - a recording in a gallery or on a wall is meant for headphones (the filter answers "I have no headphones")
            Needs = new[] { CardOptions.NeedHeadphones },
            LabelKey = CardStrings.Keys.KindAudioGuide,
            DisplayName = "Audio Guide",
            Help = "A recording the visitor listens to. Player: a play / pause button, a bar to drag to any point, the time, a speed chip and " +
                   "a captions switch with the caption line of the moment. Two blocks that use the same clip are the " +
                   "same audio (one shows what the other does). It keeps playing in a small player on the wall after the card closes " +
                   "(Detail Card > Card Container > Keep Audio Playing). Only one audio plays at a time: what starting another one does " +
                   "is set in Card Container > Audio Overlap.",
            Variants = new[] { AudioGuidePlayer },
            DefaultVariant = AudioGuidePlayer,
            DisplayModes = new[] { CardOptions.DisplayInline, CardOptions.DisplayExpandable },
            // - a contents list shows the recording's own length: no Reading Time to type
            ClipLengthField = AudioGuideClipField,
            Fields = new[]
            {
                new BlockFieldDefinition
                {
                    Key = AudioGuideClipField, Type = BlockFieldType.Asset, Media = MediaKind.Audio, InMediaSet = true, Label = "Clip", Required = true, PerLanguage = true,
                    Help = "An MP3, WAV or OGG file inside the wall's Media Folder (Detail Card > Card Container). A long recording is best " +
                           "imported as Streaming in Unity so it is not decoded into memory until played." + PerLanguageHelp,
                },
                new BlockFieldDefinition
                {
                    Key = AudioGuideCaptionsField, Type = BlockFieldType.Asset, Media = MediaKind.Captions, Label = "Captions", PerLanguage = true,
                    Help = "A WebVTT (.vtt) captions file inside the Media Folder, in the language the clip is spoken in. Empty: no captions " +
                           "switch. The Player shows the caption line of the moment under the bar." + PerLanguageHelp,
                },
                new BlockFieldDefinition
                {
                    Key = AudioGuideTitleField, Type = BlockFieldType.LocalizedText, Label = "Title",
                    Help = "The name shown next to the play button and in the small player on the wall. Empty: the point's card title.",
                },
                new BlockFieldDefinition
                {
                    Key = AudioGuideSpeedsField, Type = BlockFieldType.Choice, Label = "Speeds", KitField = "item.speeds",
                    Options = AudioSpeedRule.Presets, OptionLabels = AudioSpeedRule.PresetLabels,
                    Help = "The speeds the speed chip cycles through. Off: no chip, normal speed only. Empty: as the media kit (App > Media kit > Item page > Speeds). A faster speed also " +
                           "raises the voice (Unity plays speed as pitch).",
                },
                new BlockFieldDefinition
                {
                    Key = AudioGuideCaptionsStartField, Type = BlockFieldType.Choice, Label = "Captions on at start", KitField = "item.captions",
                    Options = CaptionsStartOptions, OptionLabels = CaptionsStartLabels,
                    Help = "Whether the caption line shows as soon as the card opens (the visitor can still switch it). Empty: as the " +
                           "media kit (App > Media kit > Item page > Captions at start). Needs a Captions file.",
                },
            },
        };
    }
}
