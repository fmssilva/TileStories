// The place-states stage: one place on the running wall, each state.
// The world container's place-states stage (Dev; TileStories.DevTools): one place on the running wall put in each state of PlaceGroupRule. Shows what today's parts already draw: On tap, the card on the wall in the same container (D8), the Show frame on the spot, the held glow.
// The Editor's 1.2.8 › Place states ▶ and the states print (WorldLayerHoldSceneTests) call the same Show.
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
            var marker = session.SpawnedMarkers.First(m => m != null && m.PoiId == place);
            var view = PlaceGroupRule.Of(state);
            if (view.OnTap == PlaceSeen.Shown && OnTapHost.Actions != null) OnTapHost.Of(session).TapPlace(place);
            if (view.Page != PlaceSeen.None && view.Page != PlaceSeen.Kept || state == PlaceState.Handling || state == PlaceState.Lost)
                group.Open(WorldClasses.Panel, null, WallPanelDemo.Card(session, place));
            if (view.Region == PlaceSeen.Outline) layer.Chosen.Show("w:" + place, () => ChosenPlaceGuide.MarkerBox(marker, session.MarkerSpawnRoot));
            if (state == PlaceState.Handling && group.Panel != null) group.Panel.SetHeld(true);
            if (view.Others == PlaceSeen.Hidden)
                foreach (var m in session.SpawnedMarkers)
                    if (m != null) m.SetGivenWay(true, WallPanelView.GiveWayFadeS);
            group.Enter(state);
            return group;
        }

        public static void Reset(WallSession session)
        {
            var layer = WorldLayer.Of(session);
            if (layer == null) return;
            if (OnTapHost.Actions != null) OnTapHost.Of(session).Close(false);
            foreach (var g in layer.Places.ToList())
            {
                g.ClosePanel();
                g.Enter(PlaceState.Rest);
            }
            layer.Chosen.Clear();
            foreach (var m in session.SpawnedMarkers)
                if (m != null) m.SetGivenWay(false, 0f);
        }
    }
}
