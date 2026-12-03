// Wall zones: the checks a wall's zones and places must pass
using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;

namespace TileStories.Wall
{
    // The zones (the Lab's src/world/zone-plan.js zoneMid, zoneFinds, zoneFindOf; src/world/zones.js zoneById; Unity PROPOSED
    // WallZone, FindRule; Editor node 3.2 places.a-zone, row a-find) and the checks the Panorama's data needs (its
    // tools/validate.py: every place inside a section, place_order complete; sections that do not overlap).
    public static class WallZoneRule
    {
        // A zone's middle: its shape's box (a find's box, a section's band), else its point; null when it has neither (Lab zoneMid)
        public static WallPoint? Mid(ZoneData zone)
        {
            var pts = WallShapeRule.KnotPoints(zone?.shape);
            if (pts.Count == 0) return null;
            return WallShapeRule.Box(pts).Mid;
        }

        // The finds: the find zones grouped by their tag, in the order the tags first come (Lab zoneFinds)
        public static List<WallFind> Finds(IReadOnlyList<ZoneData> zones)
        {
            var by = new Dictionary<string, WallFind>();
            var result = new List<WallFind>();
            foreach (var z in zones ?? new List<ZoneData>())
            {
                if (z == null || z.kind != ZoneKinds.Find || string.IsNullOrEmpty(z.find)) continue;
                if (!by.TryGetValue(z.find, out var f))
                {
                    f = new WallFind(z.find, z);
                    by[z.find] = f;
                    result.Add(f);
                }
                f.Zones.Add(z.id);
            }
            return result;
        }

        // The find a zone belongs to (a find accepts any of its zones), or null (Lab zoneFindOf)
        public static WallFind FindOf(IReadOnlyList<WallFind> finds, string zoneId) =>
            finds?.FirstOrDefault(f => f.Zones.Contains(zoneId));

        // The zone of a kind under a wall point: the smallest whose shape holds it (a tap on a detail in the rest view), or null
        public static ZoneData ZoneAt(IReadOnlyList<ZoneData> zones, string kind, double x, double y, double unitsPerCm)
        {
            ZoneData best = null;
            double area = double.MaxValue;
            foreach (var z in zones ?? new List<ZoneData>())
            {
                if (z == null || z.kind != kind) continue;
                var o = WallShapeRule.Outline(z.shape, unitsPerCm);
                if (!o.Closed || !WallShapeRule.Inside(o.Points, x, y)) continue;
                double a = WallShapeRule.Box(o.Points).Area;
                if (a < area)
                {
                    area = a;
                    best = z;
                }
            }
            return best;
        }

        // What the Editor and the build check say of a wall's zones and the places on them (English, naming things; empty = none).
        // placeOrder: wall.json's place_order (null = not checked)
        public static List<string> Problems(IReadOnlyList<ZoneData> zones, IReadOnlyList<WallPlaceFacts> places, WallUnits units, IReadOnlyList<string> placeOrder = null)
        {
            var result = new List<string>();
            var list = (zones ?? new List<ZoneData>()).Where(z => z != null).ToList();
            var seen = new HashSet<string>();
            foreach (var z in list)
            {
                string n = NameOf(z);
                if (string.IsNullOrEmpty(z.id)) result.Add(n + ": no id");
                else if (!seen.Add(z.id)) result.Add(n + ": its id " + z.id + " is taken");
                if (!ZoneKinds.IsKnown(z.kind)) result.Add(n + ": no such kind \"" + z.kind + "\"");
                var pts = WallShapeRule.KnotPoints(z.shape);
                if (z.kind == ZoneKinds.Section && pts.Count < 2) result.Add(n + " (section): no band");
                if (z.kind == ZoneKinds.Find && string.IsNullOrEmpty(z.find)) result.Add(n + " (find): no find tag");
                if (z.kind == ZoneKinds.Find && pts.Count < 2) result.Add(n + " (find): no box");
                if (units != null && units.Width > 0 && pts.Count > 0)
                {
                    var b = WallShapeRule.Box(pts);
                    if (b.X0 < 0 || b.X1 > units.Width || b.Y0 < 0 || (units.Height > 0 && b.Y1 > units.Height)) result.Add(n + ": outside the wall");
                }
            }
            var sections = WallSectionRule.Sections(list);
            for (int i = 1; i < sections.Count; i++)
                if (sections[i].X0 < sections[i - 1].X1) result.Add(NameOf(sections[i].Zone) + ": overlaps " + NameOf(sections[i - 1].Zone));
            var ps = (places ?? new List<WallPlaceFacts>()).ToList();
            if (sections.Count > 0)
                foreach (var p in ps)
                    if (WallSectionRule.SectionOf(p.X, sections) == null) result.Add(p.Name + ": lies in no section");
            if (placeOrder != null)
            {
                var ids = new HashSet<string>(ps.Select(p => p.Id));
                foreach (var p in ps.Where(p => !placeOrder.Contains(p.Id))) result.Add(p.Name + ": missing from the places' order");
                foreach (var id in placeOrder.Where(id => !ids.Contains(id)).Distinct()) result.Add("the places' order names " + id + ", which no place is");
                foreach (var id in placeOrder.GroupBy(x => x).Where(g => g.Count() > 1).Select(g => g.Key))
                    result.Add((ps.FirstOrDefault(p => p.Id == id)?.Name ?? id) + ": twice in the places' order");
            }
            return result;
        }

        // A zone named by its English name, else its id
        public static string NameOf(ZoneData z)
        {
            var en = z?.name?.FirstOrDefault(c => c != null && c.key == "en" && !string.IsNullOrEmpty(c.value));
            return en != null ? en.value : string.IsNullOrEmpty(z?.id) ? "a zone" : z.id;
        }
    }
}
