// A place's visitor words: its name and summary, the one accessor every reader goes through
using TileStories.Data;

namespace TileStories.Wall
{
    // Every visitor read of a place's name or summary (the marker's label, the card's header, the search, the minimap, the chips)
    // comes through here, so the words' owner can change in one class: today the plain strings, next their word cells at the
    // visitor's language and audience. Never null.
    public static class PlaceText
    {
        // The place's name ("" for none)
        public static string Name(POIData poi) => poi?.name ?? "";

        // The place's summary ("" for none)
        public static string Summary(POIData poi) => poi?.summary ?? "";
    }
}
