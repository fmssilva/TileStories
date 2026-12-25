// The 3D helpers' stage on the running wall (1.2.5 ▶).
// The pointer arrows, the visitor figure, the move arrows, the wall highlight (the show frame's line mesh round a region). Pointers: the 8 decided directions on a grid in front of the wall; Figure: one way (or the arrival, S/M/L) at the free area's foot; the move arrows
// come with WorldStatesDemo.Handling; the stage frames StageM of a place (WorldStatesDemo.Look). Each shown helper is asked of Helpers.Show, seated through WorldLayers.Seat, moved each frame by a hidden driver.
using System.Collections.Generic;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Wall
{
    public static class HelpersWorldDemo
    {
        public const string Owner = "helpers-world-demo";
        public const float LiftCm = 12f, StageM = 1.5f, RegionM = 0.6f, FlushCm = 0.5f;

        public static readonly (string Name, Vector3 Way)[] Ways =
        {
            ("left", new Vector3(-1f, 0f, 0f)), ("up", new Vector3(0f, 1f, 0f)), ("down", new Vector3(0f, -1f, 0f)), ("right", new Vector3(1f, 0f, 0f)),
            ("diagonal", new Vector3(1f, 1f, 0f)), ("toward you", new Vector3(0f, 0f, 1f)), ("into the wall", new Vector3(0f, 0f, -1f)),
            ("toward you, diagonal", new Vector3(1f, -1f, 1f)),
        };

        public static readonly (string Name, Vector2 Way)[] Walks =
        {
            ("left", new Vector2(-1f, 0f)), ("right", new Vector2(1f, 0f)), ("forward", new Vector2(0f, 1f)), ("back", new Vector2(0f, -1f)), ("diagonal", new Vector2(1f, 1f)),
        };

        private static readonly List<(HelperHandle Handle, System.Func<HelperTarget> Where)> Shown = new();
        private static Driver _driver;

        public static IReadOnlyList<HelperHandle> Handles
        {
            get
            {
                var o = new List<HelperHandle>();
                foreach (var s in Shown) o.Add(s.Handle);
                return o;
            }
        }

        public static double? Pin { get; set; }

        public static List<HelperHandle> Pointers(WallSession session, int columns = 4)
        {
            Clear();
            var layer = WorldLayer.Of(session);
            var wall = session != null ? session.Faces.Root : null;
            if (layer == null || wall == null) return new List<HelperHandle>();
            var centre = Frame(session, layer) ?? wall.position;
            int rows = Mathf.CeilToInt(Ways.Length / (float)columns);
            float gap = StageM / columns;
            var o = new List<HelperHandle>();
            for (int i = 0; i < Ways.Length; i++)
            {
                int c = i % columns, r = i / columns;
                var on = centre + wall.rotation * new Vector3((c - (columns - 1) / 2f) * gap, ((rows - 1) / 2f - r) * gap, 0f);
                var w = Ways[i].Way;
                var way = (wall.rotation * new Vector3(w.x, w.y, -w.z)).normalized;
                o.Add(Pointer(session, WorldLayers.Place(wall, on, LiftCm), way, "pointer " + Ways[i].Name));
            }
            return o;
        }

        public static HelperHandle Pointer(WallSession session, Vector3 at, Vector3 way, string name = "pointer")
        {
            var layer = WorldLayer.Of(session);
            var wall = session.Faces.Root;
            var h = Helpers.Show(HelperKind.Pointer, new HelperTarget
            {
                Host = WorldLayers.Root(layer, WorldLayerId.WorldScreen), Name = name, World = session.MarkerSpawnRoot, Layer = SeenLayer(session),
                Seat = (r, under) => WorldLayers.Seat(r, WorldLayerId.Helpers3D, under: under),
            }, Owner);
            Keep(h, () =>
            {
                var cam = Camera.main;
                return new HelperTarget
                {
                    At = at, Way = way, Eye = cam != null ? cam.transform.position : at - wall.forward, Right = wall.right, Up = wall.up, Out = -wall.forward,
                    Lift = Mathf.Abs(WorldDepth.Cm(at, wall.position, wall.forward)) / 100f,
                };
            });
            return h;
        }

        public static HelperHandle Figure(WallSession session, Vector2 walk, float? arrived = null, string size = null)
        {
            Clear();
            var layer = WorldLayer.Of(session);
            var wall = session != null ? session.Faces.Root : null;
            if (layer == null || wall == null) return null;
            Frame(session, layer);
            var h = Helpers.Show(HelperKind.Walk, new HelperTarget
            {
                Host = WorldLayers.Root(layer, WorldLayerId.WorldScreen), Name = "Visitor figure", World = session.MarkerSpawnRoot, Layer = SeenLayer(session),
                Seat = (r, under) => WorldLayers.Seat(r, WorldLayerId.Helpers3D, under: under),
            }, Owner);
            double from = Time.unscaledTimeAsDouble;
            Keep(h, () =>
            {
                var cam = Camera.main;
                if (cam == null) return default;
                var area = layer.FreeArea(ScreenFrame.Of(cam));
                var way = wall.rotation * new Vector3(walk.x, 0f, walk.y);
                float? now = arrived.HasValue && !Pin.HasValue ? arrived + (float)(Time.unscaledTimeAsDouble - from) : arrived;
                return StandingFlow.Figure(cam, wall, new Rect((float)area.L, (float)area.T, (float)area.W, (float)area.H), way, now, size);
            });
            return h;
        }

        public static HelperHandle Highlight(WallSession session, Vector2? sizeM = null)
        {
            Clear();
            var layer = WorldLayer.Of(session);
            var wall = session != null ? session.Faces.Root : null;
            if (layer == null || wall == null) return null;
            Frame(session, layer);
            string place = WorldStatesDemo.PlaceOf(session);
            var spot = place == null ? null : layer.Place(place).Spot(place, sizeM ?? new Vector2(RegionM, RegionM * 0.75f));
            if (spot == null) return null;
            var h = Helpers.Show(HelperKind.Highlight, new HelperTarget
            {
                Host = WorldLayers.Root(layer, WorldLayerId.WorldScreen), Name = "Wall highlight", World = session.MarkerSpawnRoot, Layer = SeenLayer(session),
                Seat = (r, under) => WorldLayers.Seat(r, WorldLayerId.Surface, rank: (int)WallSurfaceStep.Highlight),
            }, Owner);
            Keep(h, () =>
            {
                var cam = Camera.main;
                var c = spot();
                if (cam == null || c == null) return default;
                for (int i = 0; i < 4; i++) c[i] = WorldLayers.Place(wall, c[i], FlushCm);
                return new HelperTarget { Corners = c, Out = -wall.forward, PtPerM = PtPerM(cam, (c[0] + c[2]) / 2f, wall.right) };
            });
            return h;
        }

        public static float PtPerM(Camera cam, Vector3 at, Vector3 along)
        {
            var f = ScreenFrame.Of(cam);
            var vp = cam.projectionMatrix * cam.worldToCameraMatrix;
            var a = WorldShowFrameRule.Project(at, vp, cam.pixelWidth, cam.pixelHeight, f.PtPerPx);
            var b = WorldShowFrameRule.Project(at + along.normalized * 0.1f, vp, cam.pixelWidth, cam.pixelHeight, f.PtPerPx);
            return (float)System.Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y)) * 10f;
        }

        public static Vector3? Frame(WallSession session, WorldLayer layer)
        {
            string place = WorldStatesDemo.PlaceOf(session);
            if (place == null) return null;
            var group = layer.Place(place);
            WorldStatesDemo.Look(session, group, place, DemoView.Front, widthM: StageM);
            var spot = group.Spot(place, Vector2.one * (float)WorldItem.DefaultWidthM)?.Invoke();
            return spot == null ? null : (spot[0] + spot[1] + spot[2] + spot[3]) / 4f;
        }

        private static int SeenLayer(WallSession session)
        {
            foreach (var m in session.SpawnedMarkers)
                if (m != null) return m.gameObject.layer;
            return session.MarkerSpawnRoot.gameObject.layer;
        }

        private static void Keep(HelperHandle h, System.Func<HelperTarget> where)
        {
            h.Pinned = Pin;
            Shown.Add((h, where));
            if (_driver == null)
            {
                var go = new GameObject("Helpers world demo") { hideFlags = HideFlags.HideAndDontSave };
                _driver = go.AddComponent<Driver>();
            }
            h.Move(where());
        }

        public static void Tick()
        {
            foreach (var (h, where) in Shown)
            {
                h.Pinned = Pin;
                if (!h.Disposed) h.Move(where());
            }
        }

        public static void Clear()
        {
            foreach (var (h, _) in Shown) h.Dispose();
            Shown.Clear();
            if (_driver != null) Object.Destroy(_driver.gameObject);
            _driver = null;
        }

        private sealed class Driver : MonoBehaviour
        {
            private void LateUpdate() => Tick();
        }
    }
}
