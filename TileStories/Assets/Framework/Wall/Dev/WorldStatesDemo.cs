// The place-states stage: one place on the running wall, each state.
// The world container's place-states stage (Dev; TileStories.DevTools): one place on the running wall put in each state of PlaceGroupRule; the group applies each state's look (PlaceView), the stage only opens On tap, the card and lays a piece.
// 1.2.8's ▶ (Place states, Placing hints, Off the wall) and the prints (WorldLayerHoldSceneTests, WorldPlacingSceneTests, OffWallSceneTests) call the same Show, Lay, OffWall.
using System.Linq;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Wall
{
    public static class WorldStatesDemo
    {
        public static PlaceWorldGroup Staged(WallSession session) =>
            session != null && session.TryGetComponent(out WorldLayer layer) ? layer.Places.FirstOrDefault(g => g.State != PlaceState.Rest) : null;

        public static PlaceState ShownOn(WallSession session) => Staged(session)?.State ?? PlaceState.Rest;

        public static string PlaceOf(WallSession session, string poiId = null)
        {
            if (session == null) return null;
            if (!string.IsNullOrEmpty(poiId) && session.SpawnedMarkers.Any(m => m != null && m.PoiId == poiId)) return poiId;
            var cam = Camera.main;
            return session.SpawnedMarkers.Where(m => m != null && m.gameObject.activeInHierarchy)
                .OrderBy(m => cam != null ? Vector3.Angle(cam.transform.forward, m.transform.position - cam.transform.position) : 0f)
                .Select(m => m.PoiId).FirstOrDefault();
        }

        public static PlaceState Next(WallSession session)
        {
            var all = PlaceGroupRule.States;
            var next = all[(all.ToList().IndexOf(ShownOn(session)) + 1) % all.Count];
            Show(session, next, Staged(session)?.PoiId);
            return next;
        }

        public static PlaceWorldGroup Show(WallSession session, PlaceState state, string poiId = null)
        {
            var layer = WorldLayer.Of(session);
            string place = PlaceOf(session, poiId);
            if (layer == null || place == null) return null;
            Reset(session);
            var group = layer.Place(place);
            var view = PlaceGroupRule.Of(state);
            if (view.OnTap == PlaceSeen.Shown && OnTapHost.Actions != null) OnTapHost.Of(session).TapPlace(place);
            if (view.Page != PlaceSeen.None && view.Page != PlaceSeen.Kept || state == PlaceState.Handling || state == PlaceState.Lost)
                group.Open(WorldClasses.Panel, null, WallPanelDemo.Card(session, place));
            if (view.Laid != PlaceSeen.None) Lay(session, group, place, state == PlaceState.Placing);
            group.Enter(state);
            return group;
        }

        public static WorldPiece Placing(WallSession session, string poiId = null)
        {
            var layer = WorldLayer.Of(session);
            string place = PlaceOf(session, poiId);
            if (layer == null || place == null) return null;
            Reset(session);
            return Lay(session, layer.Place(place), place, false);
        }

        public static WorldPiece Lay(WallSession session, PlaceWorldGroup group, string place, bool carried, Rect? origin = null)
        {
            var item = new WorldItem { Id = "demo-" + place, Picture = WallPanelDemo.Guide(session, place).Photo };
            item.World.w = WorldMediaRule.Address(place);
            var aids = PlacingAids.Visit(WorldClassResolver.SnapOverlapOf(WorldLayer.Of(session).World, WorldLayer.Of(session).App));
            return group.Lay(item, carried ? aids.Carried() : aids, origin ?? DockRect());
        }

        public static bool OffWallLost(WallSession session) =>
            session != null && session.TryGetComponent(out WallArSessionHost ar) && ar.DeviceStandIn == DeviceTracking.None;

        public static bool OffWall(WallSession session, string poiId = null)
        {
            var layer = WorldLayer.Of(session);
            if (layer == null) return false;
            var ar = WallArSessionHost.Of(session);
            if (OffWallLost(session))
            {
                ar.DeviceStandIn = null;
                if (session.TryGetComponent(out MockLocalizationProvider mock)) mock.Lock();
                return false;
            }
            if (!layer.Places.Any(g => g.Pieces.Any(p => p != null)))
            {
                string place = PlaceOf(session, poiId);
                if (place == null) return false;
                Lay(session, layer.Place(place), place, false);
            }
            ar.DeviceStandIn = DeviceTracking.None;
            return true;
        }

        public static Rect DockRect()
        {
            var cam = Camera.main;
            if (cam == null) return new Rect(0, 0, 0, 0);
            var f = ScreenFrame.Of(cam);
            return new Rect((float)(f.W * 0.3), (float)(f.H * 0.72), (float)(f.W * 0.4), (float)(f.H * 0.1));
        }

        public static void Reset(WallSession session)
        {
            var layer = WorldLayer.Of(session);
            if (layer == null) return;
            if (OnTapHost.Actions != null) OnTapHost.Of(session).Close(false);
            foreach (var g in layer.Places.ToList())
            {
                foreach (var p in g.Pieces.ToList()) if (p != null) p.Back();
                g.ClosePanel();
                g.Enter(PlaceState.Rest);
            }
            layer.Chosen.Clear();
            foreach (var m in session.SpawnedMarkers)
                if (m != null) m.SetGivenWay(false, 0f);
        }
    }
}
