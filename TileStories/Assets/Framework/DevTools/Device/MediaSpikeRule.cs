using System.Globalization;
using System.Text;

namespace TileStories.DevTools
{
    // M2a5 part 1 (the video spike): one trial's numbers, the words the dev panel prints for them, the one log line each result writes and
    // the verdict against the pass line. Pure: no Unity types, so every number and word is a plain test. TEMPORARY with the spike: part 3
    // of M2a5 deletes this file, the section, the rig and the two spike groups once the tablet has answered.
    //
    // The question: does a video inside an Addressables bundle play on Android when its group is LZ4-compressed? Pass line: the first frame
    // within 2 s of the press, sound, fewer than 5 dropped frames over the clip's 55 s. A trial is one press of one button.
    public sealed class MediaSpikeResult
    {
        public string Group = "";
        // "video" or "picture+sound"
        public string Kind = "video";
        // Addressables' own start (catalogue read), once per rig; a later load does not pay it
        public double InitMs;
        // The video's load (WaitForCompletion), or the picture's
        public double LoadMs = -1;
        public double SoundLoadMs = -1;
        // From the press (the load included) to the first frame on the surface; -1 while it has not come
        public double FirstFrameMs = -1;
        public long Dropped;
        // null while not known; for a video, after the first frame
        public bool? Sound;
        public int Width, Height;
        public double Length, Fps, Played;
        // Frames the player says it showed
        public long Frames;
        public bool Ended, Stopped;
        public string Failure = "";
    }

    public static class MediaSpikeRule
    {
        public const string Lz4Group = "spike-video-lz4";
        public const string RawGroup = "spike-video-raw";
        public const string VideoId = "lisbon_square_castle_55s";
        public const string PosterId = "lisbon_square_castle_poster";
        public const string NarrationId = "guide_castle_en";

        public const double FirstFrameLimitMs = 2000;
        // "under 5": 5 or more fails
        public const int DroppedLimit = 5;
        // A clip that has not shown a frame this long after the press is a failure (the read-out says it)
        public const double NoFrameAfterSeconds = 10;

        // The Addressables address of a medium in a spike group: <group>/<id>
        public static string AddressOf(string group, string id) => group + "/" + id;

        public static string CompressionOf(string group) => group == RawGroup ? "uncompressed" : "LZ4";

        // The two spike groups' entries: the video (both), the poster and the narration (LZ4 only). Addresses and the files they point at
        // (relative to the project), one place for the Editor menu and the panel
        public static readonly (string Group, string Id, string Path)[] Entries =
        {
            (Lz4Group, VideoId, "Assets/Apps/LivingRoom/Resources/LivingRoom/CardMedia/video/lisbon_square_castle_55s.mp4"),
            (Lz4Group, PosterId, "Assets/Apps/LivingRoom/Resources/LivingRoom/CardMedia/video/lisbon_square_castle_poster.jpg"),
            (Lz4Group, NarrationId, "Assets/Apps/LivingRoom/Resources/LivingRoom/CardMedia/audio/guide_castle_en.mp3"),
            (RawGroup, VideoId, "Assets/Apps/LivingRoom/Resources/LivingRoom/CardMedia/video/lisbon_square_castle_55s.mp4"),
        };

        public static string Title(MediaSpikeResult r) =>
            (r.Kind == "video" ? "Video" : "Picture + sound") + " · " + CompressionOf(r.Group) + " group";

        // The read-out under the buttons and over the video: four short lines and the verdict
        public static string Text(MediaSpikeResult r)
        {
            var sb = new StringBuilder();
            sb.Append(Title(r)).Append('\n');
            if (r.Kind == "video")
            {
                sb.Append("load ").Append(Ms(r.LoadMs)).Append("   first frame ").Append(r.FirstFrameMs < 0 ? "waiting" : Ms(r.FirstFrameMs))
                  .Append("   dropped ").Append(r.Dropped).Append('\n');
                sb.Append("sound ").Append(Yes(r.Sound)).Append("   ").Append(r.Width).Append('x').Append(r.Height)
                  .Append("   ").Append(Num(r.Length, 1)).Append(" s   ").Append(Num(r.Fps, 1)).Append(" fps\n");
                sb.Append("played ").Append(Num(r.Played, 1)).Append(" s   frames ").Append(r.Frames).Append(" of ~").Append(Expected(r)).Append('\n');
            }
            else
            {
                sb.Append("picture load ").Append(Ms(r.LoadMs)).Append("   sound load ").Append(Ms(r.SoundLoadMs)).Append('\n');
                sb.Append("sound ").Append(Yes(r.Sound)).Append('\n');
            }
            sb.Append("start (Addressables) ").Append(Ms(r.InitMs)).Append('\n');
            sb.Append("verdict: ").Append(Verdict(r));
            return sb.ToString();
        }

        // The one log line a result writes (`adb logcat -s TileStories`): `phase` is start, end or stop
        public static string LogLine(MediaSpikeResult r, string phase)
        {
            string kind = r.Kind;
            string load = r.Kind == "video" ? LogMs(r.LoadMs) : LogMs(r.LoadMs) + "+" + LogMs(r.SoundLoadMs);
            string first = r.Kind == "video" ? (r.FirstFrameMs < 0 ? "none" : LogMs(r.FirstFrameMs)) : "n/a";
            string dropped = r.Kind == "video" ? r.Dropped.ToString(CultureInfo.InvariantCulture) : "n/a";
            var line = new StringBuilder("MediaSpike: ").Append(r.Group).Append(' ').Append(kind)
                .Append(" load=").Append(load).Append(" first=").Append(first).Append(" dropped=").Append(dropped)
                .Append(" sound=").Append(r.Sound.HasValue ? (r.Sound.Value ? "yes" : "no") : "unknown");
            if (r.Kind == "video")
                line.Append(" frames=").Append(r.Frames).Append('/').Append(Expected(r)).Append(" played=").Append(Num(r.Played, 1)).Append('s')
                    .Append(" size=").Append(r.Width).Append('x').Append(r.Height);
            line.Append(" init=").Append(LogMs(r.InitMs)).Append(" compression=").Append(CompressionOf(r.Group))
                .Append(" phase=").Append(phase).Append(" verdict=").Append(Verdict(r));
            return line.ToString();
        }

        // The result against the pass line. Fails at the first broken part; PASS only once the whole clip has played
        public static string Verdict(MediaSpikeResult r)
        {
            if (r.Failure.Length > 0) return "FAIL, " + r.Failure;
            if (r.Kind != "video")
            {
                if (r.LoadMs < 0 || r.SoundLoadMs < 0) return "FAIL, " + (r.LoadMs < 0 ? "the picture" : "the sound") + " did not load";
                if (r.Sound == false) return "FAIL, no sound";
                return r.Sound == true ? "PASS, loaded and playing" : "waiting";
            }
            if (r.LoadMs < 0) return "FAIL, the video did not load";
            if (r.FirstFrameMs < 0) return "waiting for the first frame";
            if (r.FirstFrameMs >= FirstFrameLimitMs)
                return "FAIL, first frame at " + Ms(r.FirstFrameMs) + " (limit " + Ms(FirstFrameLimitMs) + ")";
            if (r.Sound == false) return "FAIL, no sound";
            if (r.Dropped >= DroppedLimit) return "FAIL, " + r.Dropped + " dropped frames (limit " + (DroppedLimit - 1) + ")";
            if (Complete(r)) return "PASS, whole clip played";
            if (r.Stopped) return "stopped at " + Num(r.Played, 1) + " s: no fail so far, the 55 s were not played";
            return "OK so far (" + Num(r.Played, 1) + " of " + Num(r.Length, 1) + " s)";
        }

        // The whole clip played: it ended by itself (or within a second of its end)
        public static bool Complete(MediaSpikeResult r) => r.Kind == "video" && r.Length > 0 && (r.Ended || r.Played >= r.Length - 1);

        // The frames the clip should have shown by now
        public static long Expected(MediaSpikeResult r) => (long)(r.Played * r.Fps + 0.5);

        private static string Ms(double ms) => ms < 0 ? "n/a" : ((long)(ms + 0.5)).ToString(CultureInfo.InvariantCulture) + " ms";

        // A log value has no space, so a line splits on spaces
        private static string LogMs(double ms) => ms < 0 ? "n/a" : ((long)(ms + 0.5)).ToString(CultureInfo.InvariantCulture) + "ms";

        private static string Num(double v, int decimals) => v.ToString("F" + decimals, CultureInfo.InvariantCulture);

        private static string Yes(bool? v) => v.HasValue ? (v.Value ? "yes" : "no") : "?";
    }
}
