// Media's remembered choices as setting keys: columns, speed, compare, gyro, captions, place.
// PlaceChoice: media.place, screen or wall, the item page's and the gallery's one read and write (U-MD10, U-MD11).
// Changed on their screen, kept for every visit (SE-26); the page reads a key at open and writes it on change.
using TileStories.Services;

namespace TileStories.Media
{
    public static class MediaSettings
    {
        private const string Owner = "Media";

        public const string Columns = "media.columns", Speed = "media.speed", Compare = "media.compare", Gyro = "media.gyro",
            Plan360 = "media.plan360", Place = "media.place", ResumeAsk = "media.resume_ask";
        public const string Captions = ServicesSettings.SoundCaptions;
        public const string Slide = "slide", Fade = "fade";

        public static void Register(SettingsRegistry keys)
        {
            keys.Declare(new SettingKey(Columns, Owner, SettingArea.Media, SettingKind.Int, "0", range: "0..6", editorRow: "app.design-system.media-kit", reader: "MediaGalleryPage", inSettings: false));
            keys.Declare(new SettingKey(Speed, Owner, SettingArea.Media, SettingKind.Float, "1", options: "0.5|0.75|1|1.25|1.5|2", editorRow: "app.design-system.media-kit", reader: "ItemPlayback", inSettings: false));
            keys.Declare(new SettingKey(Compare, Owner, SettingArea.Media, SettingKind.Choice, Slide, options: "slide|fade", editorRow: "app.design-system.media-kit", reader: "MediaItemPage", inSettings: false));
            keys.Declare(new SettingKey(Gyro, Owner, SettingArea.Media, SettingKind.Bool, "off", editorRow: "app.design-system.media-kit", reader: "PanoramaPiece", inSettings: false));
            keys.Declare(new SettingKey(Plan360, Owner, SettingArea.Media, SettingKind.Bool, "on", editorRow: "app.design-system.media-kit", reader: "PanoramaPiece (B2)", inSettings: false));
            keys.Declare(new SettingKey(Place, Owner, SettingArea.Media, SettingKind.Choice, "screen", options: "wall|screen", editorRow: "app.design-system.media-kit", reader: "MediaItemPage, MediaGalleryPage", inSettings: false));
            keys.Declare(new SettingKey(ResumeAsk, Owner, SettingArea.Media, SettingKind.Choice, "ask", options: "ask|go_on|from_start", scope: SettingScope.Wall, editorRow: "app.design-system.media-kit", reader: "Media resume (B2)", inSettings: false));
        }

        public static SettingsService Keys => AppSettings.Service;

        public static int PinnedColumns
        {
            get => Keys.Int(Columns);
            set => Keys.Set(Columns, value);
        }

        public static PagePlace PlaceChoice
        {
            get => Keys.Choice(Place) == "wall" ? PagePlace.World : PagePlace.Screen;
            set => Keys.Set(Place, value == PagePlace.World ? "wall" : "screen");
        }

        public static bool CaptionsOn(bool author) => Keys.Picked(Captions, out _) ? Keys.Bool(Captions) : author;

        public static float SpeedOr(float normal)
        {
            float speed = Keys.Float(Speed);
            return speed > 0f ? speed : normal;
        }
    }
}
