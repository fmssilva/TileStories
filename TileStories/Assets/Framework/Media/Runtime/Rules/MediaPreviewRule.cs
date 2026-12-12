using TileStories.Data;

namespace TileStories.Media
{
    // The span a list tile plays (MD-346, 352, 452), pure: a video, audio or animation in seconds (0 and 0 = the framework's first 3 s);
    // a 3D or a 360 in degrees of yaw (0 and 0 = one slow turn, 0-360); a picture none. The cover image (poster, fallback) is the skin's
    // (U-MD4b), read from the card, never copied.
    public static class MediaPreviewRule
    {
        public const string Seconds = "s", Degrees = "deg", None = "";
        public const float FrameworkSeconds = 3f, FrameworkTurn = 360f;

        public static (float From, float To, string Unit) Range(MediaRecord r)
        {
            string kind = MediaKindsRule.KindOf(r);
            bool timed = kind == MediaRecordKinds.Video || kind == MediaRecordKinds.Audio || kind == MediaRecordKinds.Animation;
            bool turned = kind == MediaRecordKinds.Model || kind == MediaRecordKinds.Panorama;
            if (!timed && !turned) return (0f, 0f, None);
            float from = r.preview?.from ?? 0f, to = r.preview?.to ?? 0f;
            if (from == 0f && to == 0f) return timed ? (0f, FrameworkSeconds, Seconds) : (0f, FrameworkTurn, Degrees);
            return (from, to, timed ? Seconds : Degrees);
        }
    }
}
