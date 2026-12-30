// A target's shapes in wall cm: outline, role shapes, points.
// Places' shapes are their regions (WallShape, role by name); zones are the wall's shapes laid by key; Lay(place, shape) adds a shape to a place (a record or a dev fixture, in memory); a laid outline is the place's own (its silhouette before its region's box).
// An item or a photo answers in its own cm (its picture's box), its part when it names one.
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;

namespace TileStories.Wall
{
    [UnityEngine.DisallowMultipleComponent]
    public sealed class LifeShapes : UnityEngine.MonoBehaviour
    {
        public const string Outline = "outline";

        private readonly List<WallShape> _zones = new List<WallShape>();
        private readonly List<(string Place, WallShape Shape)> _onPlaces = new List<(string, WallShape)>();
        private WallSession _session;

        public IReadOnlyList<WallShape> Zones => _zones;

        public static LifeShapes Of(WallSession session)
        {
            if (session == null) return null;
            var s = session.GetComponent<LifeShapes>();
            if (s == null) s = session.gameObject.AddComponent<LifeShapes>();
            s._session = session;
            return s;
        }

        public void Lay(WallShape zone)
        {
            if (zone == null) return;
            _zones.RemoveAll(z => z.key == zone.key);
            _zones.Add(zone);
        }

        public void Lay(string place, WallShape shape)
        {
            if (shape == null || string.IsNullOrEmpty(place)) return;
            _onPlaces.RemoveAll(s => s.Place == place && s.Shape.key == shape.key);
            _onPlaces.Add((place, shape));
        }

        public void Clear()
        {
            _zones.Clear();
            _onPlaces.Clear();
        }

        public WallUnits Units => new WallUnits(_session != null && _session.Config != null ? _session.Config.plane : null);

        public POIData PlaceOf(string id) => _session?.Config?.pois?.FirstOrDefault(p => p != null && p.id == id);

        public List<WallPoint> OutlineCm(LifeTarget target)
        {
            var units = Units;
            switch (target.Kind)
            {
                case LifeTargetKind.Wall:
                    return Box(0, 0, units.WidthCm, units.HeightCm);
                case LifeTargetKind.Zone:
                    return Cm(_zones.FirstOrDefault(z => z.key == target.Id), units);
                case LifeTargetKind.Place:
                    var place = PlaceOf(target.Id);
                    var shape = _onPlaces.Where(s => s.Place == target.Id && s.Shape.role == Outline).Select(s => s.Shape).FirstOrDefault()
                        ?? place?.regions?.FirstOrDefault(r => r != null && r.role == Outline) ?? place?.regions?.FirstOrDefault(r => r != null && r.knots.Count > 2);
                    return Cm(shape, units);
                default:
                    return target.Part != null ? Cm(target.Part, null) : Box(0, 0, target.SizeCm.x, target.SizeCm.y);
            }
        }

        public List<(WallShape Shape, List<WallPoint> Cm)> Roles(LifeTarget target, IReadOnlyCollection<string> roles)
        {
            var units = Units;
            var inside = Bounds(OutlineCm(target));
            var found = new List<(WallShape, List<WallPoint>)>();
            foreach (var s in Candidates(target))
            {
                if (s == null || !roles.Contains(s.role)) continue;
                var cm = Cm(s, target.WallBound ? units : null);
                if (cm.Count > 0 && Overlaps(Bounds(cm), inside)) found.Add((s, cm));
            }
            return found;
        }

        private IEnumerable<WallShape> Candidates(LifeTarget target)
        {
            if (!target.WallBound) return target.Part != null ? new[] { target.Part } : new WallShape[0];
            var placed = (_session?.Config?.pois ?? new List<POIData>()).Where(p => p != null && (target.Kind != LifeTargetKind.Place || p.id == target.Id))
                .SelectMany(p => (p.regions ?? new List<WallShape>()).Concat(_onPlaces.Where(s => s.Place == p.id).Select(s => s.Shape)));
            return target.Kind == LifeTargetKind.Place ? placed : placed.Concat(_zones);
        }

        public static List<WallPoint> Cm(WallShape shape, WallUnits units)
        {
            if (shape == null) return new List<WallPoint>();
            double perUnit = units != null ? units.CmPerUnit : 1;
            if (shape.type == "point") return new List<WallPoint> { new WallPoint(shape.at.x * perUnit, shape.at.y * perUnit) };
            if (shape.type == "points") return shape.knots.Select(k => new WallPoint(k.x * perUnit, k.y * perUnit)).ToList();
            return WallShapeRule.Outline(shape, units != null ? units.UnitsPerCm : 1).Points.Select(p => new WallPoint(p.X * perUnit, p.Y * perUnit)).ToList();
        }

        public static List<WallPoint> Box(double x0, double y0, double x1, double y1) =>
            new List<WallPoint> { new WallPoint(x0, y0), new WallPoint(x1, y0), new WallPoint(x1, y1), new WallPoint(x0, y1) };

        public static (double X0, double Y0, double X1, double Y1) Bounds(IReadOnlyList<WallPoint> p) =>
            p == null || p.Count == 0 ? (0, 0, 0, 0) : (p.Min(q => q.X), p.Min(q => q.Y), p.Max(q => q.X), p.Max(q => q.Y));

        private static bool Overlaps((double X0, double Y0, double X1, double Y1) a, (double X0, double Y0, double X1, double Y1) b) =>
            a.X0 <= b.X1 && b.X0 <= a.X1 && a.Y0 <= b.Y1 && b.Y0 <= a.Y1;
    }
}
