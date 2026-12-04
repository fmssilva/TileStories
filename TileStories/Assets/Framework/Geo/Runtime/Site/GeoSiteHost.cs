using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TileStories.Data;
using TileStories.Wall;
using TileStories.WallTime;

namespace TileStories.Geo
{
    // Hands the wall's site (geo.json) to the wall's time, the upward seam WallTime owns (WallTimeHost.UseSite): WallTime sits below Geo,
    // so it never names Geo's record family. Reads the record when a scene with a wall loads (AppBoot hooks it); a wall without geo.json,
    // or with no site in it, hands none and the sun's features stay off.
    public static class GeoSiteHost
    {
        // Hook the scene's load (AppBoot, before the first scene)
        public static void Boot()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            var session = Object.FindFirstObjectByType<WallSession>();
            if (session != null) session.StartCoroutine(Read(session));
        }

        // Read the wall's geo.json through the session, then hand its site on
        public static IEnumerator Read(WallSession session)
        {
            WallGeoreference record = null;
            var read = session.Documents.Read(GeoRegistrations.Geo, r => record = r);
            while (read.MoveNext()) yield return read.Current;
            Use(session, record);
        }

        // One record (a scene load, a test): its site to the wall's time
        public static void Use(WallSession session, WallGeoreference geo)
        {
            if (session == null) return;
            WallTimeHost.Of(session).UseSite(SiteOf(geo));
        }

        // The record's site as the sun reads it; null when it has none (no file, or latitude and longitude both 0)
        public static SolarSite? SiteOf(WallGeoreference geo)
        {
            var site = geo?.site;
            if (site == null || (site.lat == 0 && site.lon == 0)) return null;
            return new SolarSite(site.lat, site.lon, site.utc_offset_h);
        }
    }
}
