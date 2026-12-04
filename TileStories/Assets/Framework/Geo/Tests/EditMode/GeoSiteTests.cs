using NUnit.Framework;
using TileStories.Data;
using TileStories.Geo;

namespace TileStories.Editor.Tests
{
    // geo.json's site as the sun reads it (GeoSiteHost.SiteOf): none without the file or with a fresh record, else where it is and its
    // standard offset.
    [Category("Geo")]
    public class GeoSiteTests
    {
        [Test]
        public void TheSite_IsGeoJsonsSite_NoneWithoutOne()
        {
            Assert.IsNull(GeoSiteHost.SiteOf(null), "no geo.json: no site");
            Assert.IsNull(GeoSiteHost.SiteOf(new WallGeoreference()), "a fresh record: no site");
            var site = GeoSiteHost.SiteOf(new WallGeoreference { site = new GeoSite { lat = 38.7249, lon = -9.1135, utc_offset_h = 0 } });
            Assert.AreEqual((38.7249, -9.1135, 0), (site.Value.Latitude, site.Value.Longitude, site.Value.OffsetHours));
        }
    }
}
