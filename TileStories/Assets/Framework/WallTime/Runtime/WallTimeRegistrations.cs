using TileStories.Data;
using TileStories.Wall;

namespace TileStories.WallTime
{
    // WallTime's registrations: its document family, the wall's time (one file, read into WallTimeDefinition).
    // AppShell's AppDocumentFamilies.Build calls Register; WallTimeHost reads the record through WallSession.Documents.
    public static class WallTimeRegistrations
    {
        // The wall's time: Apps/<Wall>/Data/time.json
        public static readonly WallDocumentFamily<WallTimeDefinition> Time =
            new WallDocumentFamily<WallTimeDefinition>("time", "time.json", 1, "WallTime", WallDocumentScope.Wall);

        // Register WallTime's families
        public static void Register(WallDocumentFamilyRegistry families) => families.Add(Time);
    }
}
