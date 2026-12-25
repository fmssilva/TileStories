// Tab 9 lines: fits with no place, best spot outside.
// U-WC2-6 (§19 R9): home rows 5.1 Its place on the wall (a record set to fit a place names none: it floats) and Best seen from (its ideal spot, own or Auto, outside every safe standing spot of 3.1.3, with the nearest by name).
// Each line names the record (its name, else its file's) and the spot by number and name, never an id; nothing blocks a build.
using System;
using System.Collections.Generic;
using System.Globalization;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor
{
    public static class WorldSpotChecks
    {
        public const string NoPlaceWords = "fits a place but has none (it floats)";

        [PublishCheck(WorldSpotRows.ItsPlaceRow)]
        public static PublishCheckResult NoPlace(WallDocumentSet documents)
        {
            var lines = new List<string>();
            foreach (var r in documents?.Items(WallRegistrations.Media) ?? new List<MediaRecord>())
                if (r?.world != null && r.world.verb == MediaWorldVerbs.Fit && WorldMediaRule.Spot(r.world) == null)
                    lines.Add(MediaEditorWords.Title(r) + ": " + NoPlaceWords);
            return new PublishCheckResult(lines);
        }

        [PublishCheck(StandingRows.BestRow)]
        public static PublishCheckResult OutsideSpots(WallDocumentSet documents)
        {
            var lines = new List<string>();
            var config = documents?.Config;
            var spots = new List<WallStandingSpot>();
            foreach (var s in config?.standing?.spots ?? new List<WallStandingSpot>()) if (s != null) spots.Add(s);
            if (spots.Count == 0) return new PublishCheckResult();
            var app = documents.Record(WallRegistrations.AppWorld);
            var wall = documents.Record(WallRegistrations.World);
            foreach (var r in documents.Items(WallRegistrations.Media))
            {
                string place = WorldMediaRule.Spot(r?.world);
                var poi = place == null ? null : config.pois?.Find(p => p != null && p.id == place);
                if (poi == null || WorldMediaRule.Verb(r.world) != WorldVerb.Snap) continue;
                var item = StandingRows.ItemOf(r, config);
                double along;
                if (item.Fit is WorldMatch fit)
                {
                    var c = item.CornersOf(fit);
                    along = (c[0].x + c[2].x) / 2;
                }
                else if (POIPositionResolver.TryResolvePosition(poi, out var at, false)) along = at.x;
                else continue;
                double back = r.world.stand_m > 0 ? r.world.stand_m : StandingRows.AutoOf(config.standing, app, wall, item.SizeM);
                int near = Nearest(spots, along, back, out bool inside);
                if (inside) continue;
                lines.Add(MediaEditorWords.Title(r) + ": best seen from " + N(back) + " m, outside every safe spot (nearest: " + (near + 1) + ". "
                    + SpotName(spots[near], config) + ")");
            }
            return new PublishCheckResult(lines);
        }

        public static int Nearest(IReadOnlyList<WallStandingSpot> spots, double along, double back, out bool inside)
        {
            int best = 0;
            double near = double.MaxValue;
            inside = false;
            for (int i = 0; i < spots.Count; i++)
            {
                var s = spots[i];
                bool reaches = along >= Math.Min(s.reach_from_m, s.reach_to_m) && along <= Math.Max(s.reach_from_m, s.reach_to_m);
                inside |= reaches && Math.Abs(s.back_m - back) <= StandingRule.OkBandM;
                double d = Math.Sqrt((s.x_m - along) * (s.x_m - along) + (s.back_m - back) * (s.back_m - back));
                if (d < near) (near, best) = (d, i);
            }
            return best;
        }

        private static string SpotName(WallStandingSpot s, WallConfigData config)
        {
            var langs = WallLanguageRule.Codes(config?.langs);
            string name = ProfileValues.Cell(s.name, StandingRows.SpotName, new ScopeOptions(lang: langs.Count > 0 ? langs[0] : ""));
            if (string.IsNullOrEmpty(name)) name = s.name?.Find(c => c != null && !string.IsNullOrEmpty(c.value))?.value ?? "";
            return string.IsNullOrEmpty(name) ? "A spot" : name;
        }

        private static string N(double v) => v.ToString("0.#", CultureInfo.InvariantCulture);
    }
}
