// Wall sections: the count, the cut, names and a point's section
using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    // The wall's sections (the Lab's src/world/zone-plan.js sectionsForLength, zonesCut, zoneSections, zoneSectionOf,
    // zoneSectionName, and src/world/zones.js zonesCutWall; Unity PROPOSED WallSectionCutter; Editor node 3.2 places.a-zone, rows
    // cut-into-n-sections and a-section). Sections are bands along the developed x: they feed the strip's chapters, the album's
    // sets, the standing spots, the sound walk and the wall copy's tiles.
    // One difference from the Lab, for the Panorama: a section's band is its own shape's x range, not "from the band before's right
    // edge". The dev wall's three print zones leave gaps (212.2-492.2, 1003-1323, 1707.7-2067.7 cm of 2393.4); a cut still lays its
    // bands edge to edge, so the Lab's walls read the same.
    public static class WallSectionRule
    {
        // A section's name comes from at most this many places (the Lab's ZONE_CUT.names_max)
        public const int NamesMax = 2;

        // The data's floats against a double position: an edge holds what lies within this of it (wall units)
        public const double Slack = 1e-3;

        // C5: how many sections a wall of realM metres takes, one phone frame (sectionM) each (the real 22.5 m wall at 2.8 m: 8;
        // the Panorama's 23.9 m: 9) (Lab sectionsForLength)
        public static int ForLength(double realM, double sectionM) => Math.Max(1, (int)JsRound(realM / sectionM));

        // The cut: n equal bands over [fromX, toX], each named from its places (the ones with a card first, left to right, at most two;
        // else its soon places), its standing spot in its middle. Edges and spots are rounded to 0.1 unit (Lab zonesCut)
        public static List<CutBand> Cut(int n, double fromX, double toX, IReadOnlyList<WallPlaceFacts> places)
        {
            n = Math.Max(1, n);
            double w = toX - fromX, prev = fromX;
            var result = new List<CutBand>();
            for (int k = 0; k < n; k++)
            {
                double x0 = fromX + w * k / n, x1 = k == n - 1 ? toX : fromX + w * (k + 1) / n;
                bool last = k == n - 1;
                var inBand = (places ?? new List<WallPlaceFacts>()).Where(p => p.X >= x0 && (p.X < x1 || (last && p.X <= x1))).OrderBy(p => p.X).ToList();
                var withCard = inBand.Where(p => p.Card && !p.Soon).ToList();
                var from = (withCard.Count > 0 ? withCard : inBand).Take(NamesMax).Select(p => p.Id).ToList();
                double r1 = JsRound(x1 * 10) / 10;
                result.Add(new CutBand("sec_" + (k + 1), prev, r1, JsRound((x0 + x1) / 2 * 10) / 10, from));
                prev = r1;
            }
            return result;
        }

        // A section's name (call 137 a): the author's own when it has one, else the cut's name from its places, else the fallback
        // ("Section k") (Lab zoneSectionName)
        public static List<ScopeCell> Name(List<ScopeCell> own, List<ScopeCell> fromPlaces, List<ScopeCell> fallback) =>
            HasWords(own) ? own : HasWords(fromPlaces) ? fromPlaces : fallback ?? new List<ScopeCell>();

        // A name from places: their names joined by " · " in each language (Lab zoneNameFrom); null when there are none
        public static List<ScopeCell> NameFrom(IReadOnlyList<string> placeIds, Func<string, List<ScopeCell>> nameOf, IReadOnlyList<string> languages)
        {
            if (placeIds == null || placeIds.Count == 0) return null;
            return languages.Select(l => new ScopeCell(l, string.Join(" · ", placeIds.Select(id =>
            {
                var cells = nameOf?.Invoke(id);
                var c = cells?.FirstOrDefault(x => x != null && x.key == l && !string.IsNullOrEmpty(x.value));
                return c != null ? c.value : id;
            })))).ToList();
        }

        // The sections in wall order, each its band from its shape (a zone of kind section with no shape has no band: Problems names
        // it) (Lab zoneSections, with the band from the shape)
        public static List<WallSection> Sections(IReadOnlyList<ZoneData> zones)
        {
            var result = new List<WallSection>();
            foreach (var z in zones ?? new List<ZoneData>())
            {
                if (z == null || z.kind != ZoneKinds.Section) continue;
                var pts = WallShapeRule.KnotPoints(z.shape);
                if (pts.Count < 2) continue;
                result.Add(new WallSection(z.id, pts.Min(p => p.X), pts.Max(p => p.X), z));
            }
            return result.OrderBy(s => s.X1).ThenBy(s => s.X0).ToList();
        }

        // The section a wall x lies in, or null in a gap. A band holds its left edge; its right edge too when no band starts there
        // (the wall's right end lies in the last band) (Lab zoneSectionOf)
        public static WallSection SectionOf(double x, IReadOnlyList<WallSection> sections)
        {
            if (sections == null) return null;
            for (int i = 0; i < sections.Count; i++)
            {
                var s = sections[i];
                bool endHeld = i == sections.Count - 1 || sections[i + 1].X0 > s.X1;
                if (x >= s.X0 - Slack && (x < s.X1 - Slack || (endHeld && x <= s.X1 + Slack))) return s;
            }
            return null;
        }

        // Cut the wall into n sections (Lab zonesCutWall): the sections replaced by n equal bands from the panel's top to its foot,
        // named from their places (own: hand-written names by section id, as the Lab wall's first cut; a new Cut passes none); each
        // section's story and standing spot kept by its id; the finds and every other zone kept, after the sections.
        public static List<ZoneData> Recut(int n, WallUnits units, IReadOnlyList<WallPlaceFacts> places, IReadOnlyList<ZoneData> zones,
            Func<IReadOnlyList<string>, List<ScopeCell>> nameFrom, Func<int, List<ScopeCell>> fallback,
            IReadOnlyDictionary<string, List<ScopeCell>> own = null)
        {
            var old = (zones ?? new List<ZoneData>()).Where(z => z != null && z.kind == ZoneKinds.Section && !string.IsNullOrEmpty(z.id))
                .GroupBy(z => z.id).ToDictionary(g => g.Key, g => g.First());
            var result = new List<ZoneData>();
            int k = 0;
            foreach (var b in Cut(n, 0, units.Width, places))
            {
                k++;
                old.TryGetValue(b.Id, out var was);
                List<ScopeCell> mine = null;
                own?.TryGetValue(b.Id, out mine);
                result.Add(new ZoneData
                {
                    id = b.Id,
                    kind = ZoneKinds.Section,
                    name = Name(mine, nameFrom?.Invoke(b.From), fallback?.Invoke(k)),
                    shape = new WallShape { type = "rect", knots = new List<WallKnot> { new WallKnot((float)b.X0, 0), new WallKnot((float)b.X1, (float)units.Height) } },
                    spot = was?.spot ?? "",
                    story = was?.story ?? new List<ScopeCell>(),
                });
            }
            result.AddRange((zones ?? new List<ZoneData>()).Where(z => z != null && z.kind != ZoneKinds.Section));
            return result;
        }

        // Move a section's left or right edge to x (wall units; 3.2's "Its edges", kit question 3 a): the section beside it that shares
        // that edge (within Slack) moves with it, so a cut stays edge to edge; a gap stays a gap. Clamped so neither band turns inside
        // out. Returns false when no section has the id.
        public static bool MoveEdge(IReadOnlyList<ZoneData> zones, string sectionId, bool right, double x)
        {
            var sections = Sections(zones);
            int i = sections.FindIndex(s => s.Id == sectionId);
            if (i < 0) return false;
            var s0 = sections[i];
            double old = right ? s0.X1 : s0.X0;
            WallSection beside = right
                ? (i + 1 < sections.Count && Math.Abs(sections[i + 1].X0 - old) <= Slack ? sections[i + 1] : null)
                : (i > 0 && Math.Abs(sections[i - 1].X1 - old) <= Slack ? sections[i - 1] : null);
            x = right ? Math.Max(s0.X0, beside != null ? Math.Min(x, beside.X1) : x) : Math.Min(s0.X1, beside != null ? Math.Max(x, beside.X0) : x);
            SetEdge(s0.Zone, old, x);
            if (beside != null) SetEdge(beside.Zone, old, x);
            return true;
        }

        // Every knot of a zone's shape on the edge at old moved to x
        private static void SetEdge(ZoneData zone, double old, double x)
        {
            foreach (var k in zone.shape?.knots ?? new List<WallKnot>())
                if (k != null && Math.Abs(k.x - old) <= Slack) k.x = (float)x;
        }

        // A default order for the places: west to east (the wall's x), ties by id (the Panorama's place_order; a new wall's list)
        public static List<string> WestToEast(IReadOnlyList<WallPlaceFacts> places) =>
            (places ?? new List<WallPlaceFacts>()).OrderBy(p => p.X).ThenBy(p => p.Id, StringComparer.Ordinal).Select(p => p.Id).ToList();

        private static bool HasWords(List<ScopeCell> cells) => cells != null && cells.Any(c => c != null && !string.IsNullOrEmpty(c.value));

        // JavaScript's Math.round (half up), not .NET's banker's rounding
        internal static double JsRound(double v) => Math.Floor(v + 0.5);
    }
}
