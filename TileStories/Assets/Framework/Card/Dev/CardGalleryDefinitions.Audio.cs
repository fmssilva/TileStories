// The Phase A gallery's sound clips and captions.
// silent clips by name (seconds) and WebVTT text, made in memory by CardGalleryMedia. Any other name is a missing file; the video and playback tests play them through Média's players.
using System.Collections.Generic;

namespace TileStories.Card
{
    public static partial class CardGalleryDefinitions
    {
        public static readonly IReadOnlyDictionary<string, float> Clips = new Dictionary<string, float>
        {
            ["short.mp3"] = 12f,
            ["long.mp3"] = 615f,
            ["second.mp3"] = 30f,
        };

        public const string ShortCaptionOne = "The first caption line.";
        public const string ShortCaptionTwo = "The second caption line, a little longer than the first one.";
        public const string ShortCaptionThree = "The last line.";

        public const string LongCaptionOne = "This caption is much longer than a line of the card, so it wraps over two or three lines and the block must grow with it without moving the buttons above.";
        public const string LongCaptionTwo = "And a second long caption for the same clip, one that says a good deal more than anyone can read in a single glance at the screen.";

        public static readonly IReadOnlyDictionary<string, string> Captions = new Dictionary<string, string>
        {
            ["short.vtt"] = "WEBVTT\n\n1\n00:00.000 --> 00:04.000\n" + ShortCaptionOne + "\n\n2\n00:04.000 --> 00:08.000\n" + ShortCaptionTwo
                            + "\n\n3\n00:08.500 --> 00:12.000\n" + ShortCaptionThree + "\n",
            ["long.vtt"] = "WEBVTT\n\n00:00:00.000 --> 00:05:00.000\n" + LongCaptionOne + "\n\n00:05:00.000 --> 00:10:15.000\n" + LongCaptionTwo + "\n",
        };
    }
}
