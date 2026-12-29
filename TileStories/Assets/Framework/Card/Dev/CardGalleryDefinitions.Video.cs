using System.Collections.Generic;

namespace TileStories.Card
{
    // The gallery's video clips: small generated files (CardGalleryVideoGenerator), by stored name.
    // A VideoClip cannot be made in memory; any other name is a missing file.
    public static partial class CardGalleryDefinitions
    {
        public readonly struct VideoFile
        {
            public readonly string File;
            public readonly float Seconds;

            public VideoFile(string file, float seconds)
            {
                File = file;
                Seconds = seconds;
            }
        }

        public static readonly IReadOnlyDictionary<string, VideoFile> Videos = new Dictionary<string, VideoFile>
        {
            ["short.mp4"] = new VideoFile("gallery_short.mp4", 12f),
            ["long.mp4"] = new VideoFile("gallery_long.mp4", 95f),
        };
    }
}
