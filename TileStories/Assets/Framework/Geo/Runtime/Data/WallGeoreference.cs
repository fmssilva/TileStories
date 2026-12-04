using System;
using System.Collections.Generic;
using TileStories.Services;

namespace TileStories.Data
{
    // The wall's georeference: Apps/<Wall>/Data/geo.json (_6.3 files.md row geo.json; Editor node 3.1.7 Georeference; the Lab's D.wall.geo
    // in world/geo-plan.js). Born with M4 for its site (the sun reads it); the control points, the refused proposals and the ring are
    // Geo's rows (M9) and join this record then. Inert: read and written by JsonUtility.
    [Serializable]
    public class WallGeoreference
    {
        public string format = "geo";
        public int version = 1;

        // The museum's site (3.1.7 > The site . Facing . Facing verified)
        public GeoSite site = new();
    }

    // Where the wall is (the Lab's D.wall.geo.site {lat, lon, facing_deg, verified, name}). No site: latitude and longitude both 0
    // (a fresh record), and every feature that reads it is off
    [Serializable]
    public class GeoSite
    {
        // Decimal degrees, north and east positive
        public double lat;
        public double lon;

        // The compass direction a visitor looks in when facing the tiles; directions show only once it is verified
        public double facing_deg;
        public bool verified;

        // Its standard offset from UTC in hours (Lisbon 0); summer time on top by the European rule
        public int utc_offset_h;

        // Its name, by language
        [VisitorText, Scoped(ScopeKind.Ui)]
        public List<ScopeCell> name = new();
    }
}
