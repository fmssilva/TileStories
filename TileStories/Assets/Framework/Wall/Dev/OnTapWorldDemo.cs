// On tap in the world ▶ (1.2.8), asked of the container.
// Each press a step (Steps): open, Media open, beside a laid piece (its neighbour's), the spot slid 2 m and 4 m off (squeezed, then the chevron), the wall
// turned away, the wall lost with only On tap open (frozen, no question), the card asked on the same place (D8: it takes On tap's panel, same side and line), closed by ‹ (WorldStage.ReturnLaid). Reuses WorldStatesDemo's Reset, Lay, Look, Away.
using System.Linq;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Wall
{
    public static class OnTapWorldDemo
    {
        public static readonly string[] Steps = { "Open", "Media open", "Beside a laid piece", "Squeezed 2 m", "Off screen 4 m", "Away", "Lost", "Swapped to the card (D8)", "Closed (‹)" };
        public const float SqueezeM = 2f, OffM = 4f, CloseM = 0.7f;
        public static int Step { get; private set; } = -1;
        public static string Place { get; private set; }

        private static float? _lockWas;

        public static string Next(WallSession session)
        {
            int next = Step + 1 >= Steps.Length ? 0 : Step + 1;
            return Show(session, next) ? Steps[Step] : "";
        }

        public static bool Show(WallSession session, int step)
        {
            var layer = WorldLayer.Of(session);
            if (layer == null || OnTapHost.Actions == null) return false;
            Step = step;
            if (step >= Steps.Length - 1) return Close(session);
            Found(session);
            WorldStatesDemo.Reset(session);
            Place = WorldStatesDemo.PlaceOf(session, Place);
            if (Place == null) return false;
            var group = layer.Place(Place);
            if (step == 2 && Neighbour(session, Place) is { } other) WorldStatesDemo.Lay(session, layer.Place(other), other, false);
            if (step == 3 || step == 4) WorldStatesDemo.Look(session, group, Place, DemoView.Front, widthM: CloseM * 2f, slideM: step == 3 ? SqueezeM : OffM);
            var host = OnTapHost.Of(session);
            if (!host.Open(Place)) return false;
            if (step == 1) host.View?.OpenMedia(true);
            if (step == 5) WorldStatesDemo.Away(session, true, Neighbour(session, Place));
            if (step == 6) Lose(session);
            if (step == 7) group.Open(Swap(session, Place));
            return true;
        }

        public static bool Close(WallSession session)
        {
            bool closed = WorldStage.Current?.ReturnLaid() == true;
            Found(session);
            Step = -1;
            return closed || OnTapHost.Current == null;
        }

        public static PanelAsk Swap(WallSession session, string place) =>
            new() { Content = WallPanelDemo.Card(session, place), State = PlaceState.Inside, Line = "string", Enter = "rise" };

        public static string Neighbour(WallSession session, string place)
        {
            var at = session.SpawnedMarkers.FirstOrDefault(m => m != null && m.PoiId == place);
            if (at == null) return null;
            return session.SpawnedMarkers.Where(m => m != null && m.PoiId != place && m.gameObject.activeInHierarchy)
                .OrderBy(m => Vector3.Distance(m.transform.position, at.transform.position)).Select(m => m.PoiId).FirstOrDefault();
        }

        private static void Lose(WallSession session)
        {
            var mock = session.GetComponent<MockLocalizationProvider>();
            if (mock != null)
            {
                _lockWas ??= mock.LockEveryS;
                mock.LockEveryS = 0f;
            }
            var ar = WallArSessionHost.Of(session);
            if (ar != null) ar.DeviceStandIn = DeviceTracking.None;
        }

        private static void Found(WallSession session)
        {
            if (_lockWas == null) return;
            var ar = WallArSessionHost.Of(session);
            if (ar != null) ar.DeviceStandIn = null;
            var mock = session.GetComponent<MockLocalizationProvider>();
            if (mock != null)
            {
                mock.LockEveryS = _lockWas.Value;
                mock.Device = DeviceTracking.Tracking;
                mock.Lock();
            }
            _lockWas = null;
        }
    }
}
