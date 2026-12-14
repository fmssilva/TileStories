using System.Collections.Generic;
using System.Linq;
using TileStories.Data;

namespace TileStories.Media
{
    // The item page's kind commands (the top floor, MD-475, 230, 524), pure: which commands a record's kind has, in order, as ids only
    // (words, icons, sizes and rows are the skin's, U-MD6b). Count = the number a command carries («Parts · 4», «Tour · 4»; 0 none).
    //   - picture [see_through] · then & now [slide_fade, see_through]
    //   - video [speed, back_10, play, forward_10, captions with a transcript] · audio [speed, back_10, play, forward_10, words with one]
    //   - 3D [parts with parts, tour with a tour (ModelTourRule.HasTour)] · 360 [turn_with_phone] · animation [play, style with styles]
    // «Drag to turn» on a 3D is a hint on the media, never a command; the 1× speed is the screen's (md-03, U-MD7b Q1): the world's rows
    // leave it out (MD-230).
    public static class KindCommandsRule
    {
        public const string SeeThrough = "see_through", SlideFade = "slide_fade", Back10 = "back_10", Play = "play", Forward10 = "forward_10",
            Captions = "captions", Words = "words", Speed = "speed", Parts = "parts", Tour = "tour", TurnWithPhone = "turn_with_phone", Style = "style";

        public readonly struct Command
        {
            public readonly string Id;
            public readonly int Count;

            public Command(string id, int count = 0)
            {
                Id = id;
                Count = count;
            }

            public override string ToString() => Count > 0 ? Id + "·" + Count : Id;
        }

        // The record's kind commands in order (none for an unknown kind or no record)
        public static List<Command> Of(MediaRecord record)
        {
            var list = new List<Command>();
            if (record == null) return list;
            bool transcript = !string.IsNullOrEmpty(record.transcript) || (record.transcript_by_language?.Count ?? 0) > 0;
            switch (MediaKindsRule.KindOf(record))
            {
                case MediaRecordKinds.Picture:
                    list.Add(new Command(SeeThrough));
                    break;
                case MediaKindsRule.ThenNow:
                    list.Add(new Command(SlideFade));
                    list.Add(new Command(SeeThrough));
                    break;
                case MediaRecordKinds.Video:
                case MediaRecordKinds.Audio:
                    list.Add(new Command(Speed));
                    list.Add(new Command(Back10));
                    list.Add(new Command(Play));
                    list.Add(new Command(Forward10));
                    if (transcript) list.Add(new Command(record.kind == MediaRecordKinds.Video ? Captions : Words));
                    break;
                case MediaRecordKinds.Model:
                    int parts = record.model?.parts?.Count(p => p != null) ?? 0;
                    if (parts > 0) list.Add(new Command(Parts, parts));
                    if (ModelTourRule.HasTour(record.model)) list.Add(new Command(Tour, ModelTourRule.StopCount(record.model)));
                    break;
                case MediaRecordKinds.Panorama:
                    list.Add(new Command(TurnWithPhone));
                    break;
                case MediaRecordKinds.Animation:
                    list.Add(new Command(Play));
                    if ((record.animation?.styles?.Count ?? 0) > 0) list.Add(new Command(Style, record.animation.styles.Count));
                    break;
            }
            return list;
        }
    }
}
