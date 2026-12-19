// The one-time move of a wall's world.json definition to the App tab's app/world.json (WP-67)
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor
{
    public static class WorldDocumentMove
    {
        public const string Notice = "world.json's rules moved to the App tab (app/world.json, 1.2.11); this wall now only changes them (2.5). Save to keep it";

        public static bool Apply(WallDocumentSet documents)
        {
            if (documents == null || documents.Records.ContainsKey(WallRegistrations.AppWorld.Id)) return false;
            if (!documents.Records.TryGetValue(WallRegistrations.World.Id, out var record) || !(record is WorldDocument wall) || wall.IsEmpty) return false;
            documents.Records[WallRegistrations.AppWorld.Id] = AppWorldDocument.From(wall);
            documents.Records[WallRegistrations.World.Id] = new WorldDocument();
            return true;
        }
    }
}
