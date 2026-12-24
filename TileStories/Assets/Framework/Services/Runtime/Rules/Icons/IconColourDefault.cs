// «Use icon colour» defaults: Premium line only, Playful colour.
// Read by the data record (app/icons.json) and by the kit when no file was applied.
namespace TileStories.Services
{
    public static class IconColourDefault
    {
        public const string Premium = "premium", Playful = "playful";

        public static readonly string[] Themes = { Premium, Playful };

        public static bool On(string theme) => theme == Playful;
    }
}
