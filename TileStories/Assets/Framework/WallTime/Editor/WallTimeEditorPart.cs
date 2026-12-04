using System.Linq;
using UnityEditor;
using TileStories.Data;
using TileStories.Geo;
using TileStories.WallTime;

namespace TileStories.Editor
{
    // Places > 3.1.4 The wall's time (part wall:time): the time record's rows, edited in place.
    // time.json (WallTimeDefinition). Its rows in the index's order: each one this part draws, the rest one dimmed line with its block.
    // Every edit is one Undo step (the window compares the documents around the drawing), saved with the wall and pushed to a
    // running wall (LivePlayModeTimeApplier).
    //   - The axes: a read-only line of the axes, then each axis a foldout (WallTimeAxisRows): its Home, its stops (the Day axis's with
    //     their look, bell and sun) and its highlights; The stops, Highlights and The day are drawn inside it;
    //   - Rules: Home after a pause; One control on screen (a fixed rule, read only);
    //   - The day > Date offers and Quick acts (WallTimeOfferRows);
    //   - Sun: a reference to 3.1.7 Georeference, with the site the sun reads.
    public static class WallTimeEditorPart
    {
        public const string SectionTitle = "The wall's time";
        public const string NodeId = "places.the-wall.the-wall-s-time";
        public const string AxesRow = NodeId + ".the-axes", StopsRow = NodeId + ".the-stops", HighlightsRow = NodeId + ".highlights",
            DayRow = NodeId + ".the-day", RulesRow = NodeId + ".rules", DateOffersRow = NodeId + ".the-day-date-offers",
            QuickActsRow = NodeId + ".quick-acts", SunRow = NodeId + ".sun";

        // Home after a pause's choices, in minutes (0: never) and as words
        public static readonly string[] HomeMinutes = { "0", "10", "30", "60" };
        public static readonly string[] HomeWords = { "Never", "10 min", "30 min", "1 hour" };

        [EditorPart("wall:time")]
        public static void Draw(EditorPartContext ctx) => ctx.FramedFoldout(SectionTitle, () => DrawSection(ctx));

        private static void DrawSection(EditorPartContext ctx)
        {
            var time = ctx.Record(WallTimeRegistrations.Time);
            if (time.axes.Count == 0)
            {
                EditorGUILayout.HelpBox("This wall has no time.json: no axes, so no time control and no time chip.", MessageType.Info);
                return;
            }
            var node = EditorIndex.Shared.Find(NodeId).Node;
            foreach (var row in node.RowsOf("wall:time"))
            {
                switch (row.Id)
                {
                    case AxesRow: DrawAxes(ctx, time); break;
                    case StopsRow: case HighlightsRow: case DayRow: break;   // inside each axis
                    case RulesRow: DrawRules(ctx, time.rules ??= new WallTimeRules()); break;
                    case DateOffersRow: WallTimeOfferRows.DrawDateOffers(ctx, time); break;
                    case QuickActsRow: WallTimeOfferRows.DrawQuickActs(ctx, time); break;
                    case SunRow: EditorRowDrawers.Reference(ctx, row, SiteWords(ctx.Record(GeoRegistrations.Geo))); break;
                    default: EditorRowDrawers.Planned(row, EditorRowDispatch.PlannedLine(node, row)); break;
                }
            }
        }

        private static void DrawAxes(EditorPartContext ctx, WallTimeDefinition time)
        {
            string lang = ctx.Scope.Lang, audience = ctx.Scope.Audience;
            POIEditorToolWindow.DrawReadOnlyField("The axes", string.Join(" · ", time.axes.Select(a => AxisTitle(a, lang, audience))),
                "The wall's one clock: every surface reads it (the markers through time, the uses' When, the card's chip). A wall with no axis "
                + "shows no time control.");
            foreach (var axis in time.axes) WallTimeAxisRows.Draw(ctx, axis);
        }

        // Rules: Home after a pause (an option) and One control on screen (a fixed rule, shown)
        private static void DrawRules(EditorPartContext ctx, WallTimeRules rules)
        {
            if (!ctx.Foldout("rules", "Rules  (home after " + HomeWord(rules.home_min) + ", one control on screen)")) return;
            using (new EditorGUI.IndentLevelScope())
            {
                string picked = POIEditorToolWindow.DrawReferencePopupField("Home after a pause", rules.home_min.ToString(), HomeMinutes, HomeWords, false,
                    "A visit left this long (the phone put away) comes back to the wall at home: the visitor who looks up again finds the wall as it "
                    + "is, not a time they had forgotten. Never: the wall stays where they left it.");
                if (picked != rules.home_min.ToString() && int.TryParse(picked, out int minutes)) rules.home_min = minutes;
                POIEditorToolWindow.DrawReadOnlyField("One control on screen", "On: the time control and Today's city never open together",
                    "A fixed rule: two controls of the same clock on the screen would compete for the visitor's eye and thumb.");
            }
        }

        // "30 min", "1 hour", "never"
        public static string HomeWord(int minutes)
        {
            int i = System.Array.IndexOf(HomeMinutes, minutes.ToString());
            return minutes <= 0 ? "never" : i >= 0 ? HomeWords[i] : minutes + " min";
        }

        // The site the sun reads, as the reference shows it: "38.7249, -9.1505" or that there is none
        public static string SiteWords(WallGeoreference geo)
        {
            var site = GeoSiteHost.SiteOf(geo);
            return site == null ? "No site: the sun's features are off"
                : site.Value.Latitude.ToString("0.0000", System.Globalization.CultureInfo.InvariantCulture) + ", "
                  + site.Value.Longitude.ToString("0.0000", System.Globalization.CultureInfo.InvariantCulture);
        }

        // An axis's foldout title: its name, how many stops, its home (the scope bar's language and audience)
        public static string AxisTitle(TimeAxisDefinition axis, string lang, string audience) =>
            TimeWords.Ui(axis.name, lang) + "  (" + axis.stops.Count + " stops, home " + StopLabel(axis, axis.home, lang, audience) + ")";

        // "date  name" of a stop, by id
        public static string StopLabel(TimeAxisDefinition axis, string stopId, string lang, string audience)
        {
            var stop = axis.stops.FirstOrDefault(s => s.id == stopId);
            if (stop == null) return stopId + " (missing)";
            string name = TimeWords.Name(stop.name, lang, audience);
            return (string.IsNullOrEmpty(stop.date) ? "" : stop.date + "  ") + (name == "" ? stop.id : name);
        }
    }
}
