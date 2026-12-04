using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using TileStories.Data;
using TileStories.WallTime;

namespace TileStories.Editor
{
    // Places > 3.3.1 Identity, a place through time: Built and Lost in, and Today.
    // Each drawn on one POI (the context's Item, handed in by the POI list), beside the place's Category and Level:
    //   - Lost in: its Built years (comma separated), its Lost year (0: never; a place whose Today is Gone and no own year is proposed
    //     the wall's event year, shown), then its presence (read only: PlaceTimeRule's life line, the dots a card's life line shows);
    //   - Today: where it stands today (Not said, Standing, In part, Gone); its spot on the map and its name today are Geo's (M9).
    public static class PlaceTimeRows
    {
        public static readonly string[] TodayKeys = { "", PlaceTodayStates.Standing, PlaceTodayStates.Altered, PlaceTodayStates.Gone };
        public static readonly string[] TodayWords = { "Not said", "Standing", "In part", "Gone" };

        [EditorRow("places.a-poi.identity.lost-in")]
        public static void DrawLostIn(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!(ctx.Item is POIData poi)) return;
            string built = string.Join(", ", poi.built ?? new List<int>());
            string typed = POIEditorToolWindow.DrawTextField("Built", built,
                "The years it was built or rebuilt, comma separated (1147, 1580): its marker waits for the first; the sweep through time gives "
                + "each its own beat.");
            if (typed != built) poi.built = Years(typed);
            var time = new TimeRule(ctx.Record(WallTimeRegistrations.Time), DateTime.UtcNow.Year);
            var facts = PlaceTimeRule.FactsOf(poi, null);
            var lost = PlaceTimeRule.Lost(time, facts);
            int shown = POIEditorToolWindow.DrawIntField(row.Name, poi.lost_in, row.Help + " 0: never lost"
                + (lost != null && lost.Value.Proposed ? " (proposed now: " + Math.Round(lost.Value.Year) + ", the scene's year)." : "."));
            if (shown != poi.lost_in) poi.lost_in = Math.Max(0, shown);
            POIEditorToolWindow.DrawReadOnlyField("Its presence", PresenceLine(time, PlaceTimeRule.FactsOf(poi, null)),
                "What the wall's time reads of it (read only): built, lost (own or proposed) and today, the dots of the card's life line.");
        }

        [EditorRow("places.a-poi.identity.today")]
        public static void DrawToday(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!(ctx.Item is POIData poi)) return;
            poi.today ??= new PlaceToday();
            poi.today.state = POIEditorToolWindow.DrawReferencePopupField(row.Name, poi.today.state ?? "", TodayKeys, TodayWords, false,
                "Where it stands today: Standing, In part or Gone (a place Gone with no Lost year is proposed the scene's year).");
            POIEditorToolWindow.DrawPlannedLine("Its spot today and its name today  --  planned, M9 (the city map)");
        }

        // "built 1147 · lost 1755 (proposed) · today: gone"
        public static string PresenceLine(TimeRule time, PlaceTimeFacts facts) =>
            string.Join(" · ", PlaceTimeRule.LifeLine(time, facts).Dots.Select(d =>
                d.Kind == LifeLineKind.Built ? "built " + Math.Round(d.Year)
                : d.Kind == LifeLineKind.Fall ? "lost " + Math.Round(d.Year) + (d.Proposed ? " (proposed)" : "")
                : "today: " + (string.IsNullOrEmpty(d.State) ? "not said" : TodayWords[Math.Max(0, Array.IndexOf(TodayKeys, d.State))].ToLowerInvariant())));

        // The years in a typed list ("1147, 1580"): every whole number in it, in order; anything else is left out
        public static List<int> Years(string typed) =>
            (typed ?? "").Split(new[] { ',', ' ', ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => int.TryParse(x, NumberStyles.Integer, CultureInfo.InvariantCulture, out int y) ? y : (int?)null)
                .Where(y => y.HasValue).Select(y => y.Value).ToList();
    }
}
