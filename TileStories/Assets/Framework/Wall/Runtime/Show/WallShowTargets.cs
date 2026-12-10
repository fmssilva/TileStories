using System;
using System.Collections.Generic;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    // The wall's show targets (DC-211, DC-214, DC-216): the resolver of w: -- w:<place id> = that place's marker on the wall, and
    // "@x,y,w,h" inside its box. Its live quad = the box's 4 corners projected now; in view = inside the guiding area (ChosenPlaceGuide).
    // Reach: in view, Marker (its Go selects it, as a tap on it does); off, WorldMove (the visitor turns or walks: its Go shows the edge
    // guide and answers whether it is in view yet). Show = the App tab's Show frame on it through the world layer's one pass (off: the
    // edge guide first); Clear takes it away. A named region of the wall photo (w:<id>/d:<region>) waits for the wall photo's Media record
    // (U-DC16 shape): none yet. AppShowTargets registers it with the running wall.
    public sealed class WallShowTargets : IShowResolver
    {
        public const string MarkerKind = "marker", AreaKind = "area";

        private readonly Func<WallSession> _session;

        public WallShowTargets(Func<WallSession> session) => _session = session ?? (() => null);

        public void RegisterInto(ShowTargetRegistry registry) => registry.Register(ShowTarget.Wall, this);

        public ShowNode Resolve(ShowNode parent, ShowTarget.Segment segment, out string error)
        {
            error = "";
            var session = _session();
            if (session == null) { error = "no wall is running"; return null; }
            if (segment.IsArea)
            {
                var marker = Marker(session, parent?.Id);
                if (parent == null || parent.Kind != MarkerKind || marker == null) { error = "an area sits in a place's marker"; return null; }
                var rect = segment.Rect;
                return Node(session, ShowTarget.ChildArea(parent.Path, rect), parent.Id, AreaKind, parent.Name,
                    () => Inside(ChosenPlaceGuide.MarkerBox(marker, session.MarkerSpawnRoot), rect));
            }
            if (parent != null) { error = "a wall target holds no " + segment.Prefix + ": (only an area, @x,y,w,h)"; return null; }
            var m = Marker(session, segment.Id);
            if (m == null)
            {
                var there = new List<string>();
                foreach (var k in session.SpawnedMarkers)
                    if (k != null) there.Add(k.PoiId);
                error = "no " + segment + " on this wall; there is: " + (there.Count > 0 ? string.Join(", ", there) : "none");
                return null;
            }
            POIData poi = null;
            foreach (var p in session.Config?.pois ?? new List<POIData>())
                if (p != null && p.id == segment.Id) { poi = p; break; }
            return Node(session, ShowTarget.Child("", ShowTarget.Wall, segment.Id), segment.Id, MarkerKind, PlaceText.Name(poi),
                () => m != null ? ChosenPlaceGuide.MarkerBox(m, session.MarkerSpawnRoot) : null);
        }

        // The places' markers (what list_targets walks from a wall root): none under a marker
        public IReadOnlyList<ShowNode> Children(ShowNode node) => Array.Empty<ShowNode>();

        private static MarkerView Marker(WallSession session, string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            foreach (var m in session.SpawnedMarkers)
                if (m != null && m.PoiId == id) return m;
            return null;
        }

        private static ShowNode Node(WallSession session, string path, string id, string kind, string name, Func<Vector3[]> corners)
        {
            var layer = WorldLayer.Of(session);
            bool seen = Seen(layer, corners());
            var node = new ShowNode { Path = path, Prefix = ShowTarget.Wall, Id = id, Kind = kind, Name = name, InView = seen };
            node.Reach = seen
                ? new Reach(ReachKind.Marker, go: () => { SelectionEventBus.Select(id); return true; })
                : new Reach(ReachKind.WorldMove, go: () => { layer.Chosen.Show(path, corners); return Seen(layer, corners()); });
            node.Quad = () => Quad(corners());
            node.Show = _ => { layer.Chosen.Show(path, corners); return true; };
            node.Clear = () => { if (layer.Chosen.ShownId == path) layer.Chosen.Clear(); };
            return node;
        }

        // The corners as seen now (the screen UI's points), null behind the camera or without one
        private static Vector2[] Quad(Vector3[] corners)
        {
            var cam = Camera.main;
            if (cam == null || corners == null) return null;
            var f = ScreenFrame.Of(cam);
            var vp = cam.projectionMatrix * cam.worldToCameraMatrix;
            var q = new Vector2[4];
            for (int i = 0; i < 4; i++)
            {
                var p = WorldShowFrameRule.Project(corners[i], vp, cam.pixelWidth, cam.pixelHeight, f.PtPerPx);
                if (p.Behind) return null;
                q[i] = new Vector2((float)p.X, (float)p.Y);
            }
            return q;
        }

        // In the guiding area now (the last pass's area; before any pass, the screen)
        private static bool Seen(WorldLayer layer, Vector3[] corners)
        {
            var q = Quad(corners);
            if (q == null) return false;
            var c = (q[0] + q[1] + q[2] + q[3]) / 4f;
            var a = layer.Chosen.Area;
            if (a.W < 1 || a.H < 1)
            {
                var cam = Camera.main;
                var f = ScreenFrame.Of(cam);
                a = new ScreenRect(0, 0, f.W, f.H);
            }
            return c.x >= a.L && c.x <= a.Right && c.y >= a.T && c.y <= a.Bottom;
        }

        // A sub-box of a box's 4 corners (top-left first) by its 0-1 rect (bilinear: the box seen in perspective stays a quad)
        public static Vector3[] Inside(Vector3[] box, Rect r)
        {
            if (box == null) return null;
            Vector3 At(float u, float v) => Vector3.Lerp(Vector3.Lerp(box[0], box[1], u), Vector3.Lerp(box[3], box[2], u), v);
            return new[] { At(r.xMin, r.yMin), At(r.xMax, r.yMin), At(r.xMax, r.yMax), At(r.xMin, r.yMax) };
        }
    }
}
