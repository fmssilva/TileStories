using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Geo
{
    // Geo's registrations: its document family, the wall's georeference (one file, read into WallGeoreference).
    // AppShell's AppDocumentFamilies.Build calls Register; GeoSiteHost reads the record through WallSession.Documents.
    public static class GeoRegistrations
    {
        private const string Owner = "Geo";

        // The wall's georeference: Apps/<Wall>/Data/geo.json
        public static readonly WallDocumentFamily<WallGeoreference> Geo =
            new WallDocumentFamily<WallGeoreference>("geo", "geo.json", 1, Owner, WallDocumentScope.Wall);

        // Register Geo's families
        public static void Register(WallDocumentFamilyRegistry families) => families.Add(Geo);
    }
}
