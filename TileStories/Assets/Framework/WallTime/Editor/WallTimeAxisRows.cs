using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;
using TileStories.WallTime;

namespace TileStories.Editor
{
    // 3.1.4's axes: each axis a foldout, its rows in place.
    // Its Home; the Day axis's Offer it at the real hour; its stops, an accordion (each collapsed row "1755 · The earthquake ·
    // importance 1 · home"): a Years stop's Date, It is (read only) and a Day stop's Its sun, Its look and Its bell, then every stop's
    // Name and Importance; a Years axis's highlights, each its Name and Span. Words edit the scope bar's cell (EditorRowDrawers.WordCell):
    // a name the scope's language and audience, a bell its language. A stop's position is its id, so no edit moves a running wall.
    public static class WallTimeAxisRows
    {
        public static readonly string[] Importance = { "1", "2", "3" };
        public static readonly string[] ImportanceWords = { "1 (everyone)", "2 (Expert at Quick)", "3 (Expert)" };
        public static readonly string[] SunKeys = { "", TimeSunPhases.Dawn, TimeSunPhases.Day, TimeSunPhases.Dusk, TimeSunPhases.Night };
        public static readonly string[] SunWords = { "None", "Dawn", "Day", "Dusk", "Night" };
        public static readonly string[] RealHourKeys = { TimeAxisKinds.RealHourOffer, TimeAxisKinds.RealHourOff };
        public static readonly string[] RealHourWords = { "Offer", "Off" };

        // The effects' kind of a time of day look (EffectKinds.All's name)
        public const string TimeOfDayKind = "time of day";

        // The declared word fields the rows edit (their cells)
        public static readonly ScopeField StopName = new ScopeField("TimeStop.name", ScopeKind.Words);
        public static readonly ScopeField StopBell = new ScopeField("TimeStop.bell", ScopeKind.Ui);
        public static readonly ScopeField HighlightName = new ScopeField("TimeHighlight.name", ScopeKind.Words);

        // One axis: its foldout (key: the axis's id) and its rows
        public static void Draw(EditorPartContext ctx, TimeAxisDefinition axis)
        {
            string lang = ctx.Scope.Lang, audience = ctx.Scope.Audience;
            if (!ctx.Foldout(axis.id, WallTimeEditorPart.AxisTitle(axis, lang, audience))) return;
            bool years = axis.kind == TimeAxisKinds.Years;
            using (new EditorGUI.IndentLevelScope())
            {
                var ids = axis.stops.Select(s => s.id).ToList();
                axis.home = POIEditorToolWindow.DrawReferencePopupField("Home", axis.home, ids,
                    axis.stops.Select(s => WallTimeEditorPart.StopLabel(axis, s.id, lang, audience)).ToList(), false,
                    years ? "Where the wall rests: As painted, the panel's own date. The time control's As painted comes back here; a tour's end "
                        + "and a long pause too." : "The hour the wall rests at (the painting's daylight).");
                if (!years)
                {
                    axis.real_hour = POIEditorToolWindow.DrawReferencePopupField("Offer it at the real hour", axis.real_hour, RealHourKeys, RealHourWords, false,
                        "When the visitor's own hour is dusk or night at the wall's site, the guide offers that look once a visit, at a natural "
                        + "pause (never automatic). The wall's marked dates come first.");
                    POIEditorToolWindow.DrawPlannedLine("Opens and Closes  --  planned, with the offer's line (its view)");
                }
                foreach (var stop in axis.stops) DrawStop(ctx, axis, stop, years);
                if (years) DrawHighlights(ctx, axis);
            }
        }

        private static void DrawStop(EditorPartContext ctx, TimeAxisDefinition axis, TimeStop stop, bool years)
        {
            string lang = ctx.Scope.Lang, audience = ctx.Scope.Audience;
            if (!ctx.Foldout(axis.id + "/" + stop.id, StopTitle(axis, stop, lang, audience))) return;
            using (new EditorGUI.IndentLevelScope())
            {
                if (years)
                {
                    stop.date = POIEditorToolWindow.DrawTextField("Date", stop.date,
                        "A year (1755), a decade (1580s), about a year (c. 1500), a span (1495-1505) or today: one date parser reads it.");
                    POIEditorToolWindow.DrawReadOnlyField("It is", ItIs(stop), "What reads this stop: the markers through time (each place's Built "
                        + "and Lost), the scene's acts, the uses' When.");
                }
                stop.name = EditorRowDrawers.WordCell(ctx, "Name", stop.name, StopName,
                    "What the time control and the guide call it: one word with a cell per language and audience (the scope bar picks the cell).");
                string imp = POIEditorToolWindow.DrawReferencePopupField("Importance", stop.imp.ToString(), Importance, ImportanceWords, false,
                    "Who sees it, as places do: Fun sees importance 1, Expert at a Quick visit 1-2, Expert every stop.");
                if (imp != stop.imp.ToString() && int.TryParse(imp, out int n)) stop.imp = n;
                if (years) return;
                stop.sun = POIEditorToolWindow.DrawReferencePopupField("Its sun", stop.sun ?? "", SunKeys, SunWords, false,
                    "The sun's phase this stop is: the sun at the wall's site finds its stop by it (the real hour's offer, the dial's sun), never "
                    + "by the stop's name.");
                stop.look = DrawLook(ctx, stop.look);
                stop.bell = EditorRowDrawers.WordCell(ctx, "Its bell", stop.bell, StopBell,
                    "The hour as the churches rang it (Prime, Vespers, Compline): Expert reads it while a show along the day passes this stop. "
                    + "Empty: the stop's name alone.");
            }
        }

        // Its look: As painted, or one of the wall's time of day looks (Library > 5.2); a look the library lacks stays, "(missing)"
        private static string DrawLook(EditorPartContext ctx, string current)
        {
            var looks = (ctx.Record(WallRegistrations.Life).looks ?? new List<EffectDefinition>())
                .Where(l => l != null && l.kind == TimeOfDayKind).ToList();
            var keys = new List<string> { "" }.Concat(looks.Select(l => l.id)).ToList();
            var words = new List<string> { "As painted" }.Concat(looks.Select(l => string.IsNullOrEmpty(l.name) ? l.id : l.name)).ToList();
            return POIEditorToolWindow.DrawReferencePopupField("Its look", current ?? "", keys, words, false,
                "The look the wall takes at this stop (Library > 5.2 > Time of day looks): a grade on the wall's copy, never a darkened camera. "
                + "Between two stops the looks blend.");
        }

        private static void DrawHighlights(EditorPartContext ctx, TimeAxisDefinition axis)
        {
            string lang = ctx.Scope.Lang, audience = ctx.Scope.Audience;
            var highlights = axis.highlights ?? new List<TimeHighlight>();
            if (!ctx.Foldout(axis.id + "/highlights", "Highlights  (" + (highlights.Count == 0 ? "none yet" : highlights.Count + (highlights.Count == 1 ? " event" : " events")) + ")")) return;
            using (new EditorGUI.IndentLevelScope())
            {
                foreach (var h in highlights)
                {
                    string name = TimeWords.Name(h.name, lang, audience);
                    if (!ctx.Foldout(axis.id + "/highlights/" + h.id, (name == "" ? h.id : name) + "  (" + string.Join(" - ", h.span ?? new List<string>()) + ")")) continue;
                    using (new EditorGUI.IndentLevelScope())
                    {
                        h.name = EditorRowDrawers.WordCell(ctx, "Name", h.name, HighlightName, "The event's name on the ruler and in its zoom.");
                        // - drawing never writes: a span is rewritten only once From or To is typed
                        var span = h.span ?? new List<string>();
                        string from = span.Count > 0 ? span[0] : "", to = span.Count > 1 ? span[1] : from;
                        string newFrom = POIEditorToolWindow.DrawTextField("From", from, "Where the event starts on the axis (a date the date parser reads).");
                        string newTo = POIEditorToolWindow.DrawTextField("To", to, "Where it ends (the same date for a moment).");
                        if (newFrom != from || newTo != to) h.span = new List<string> { newFrom, newTo };
                        POIEditorToolWindow.DrawPlannedLine("Its zoom  --  planned (its ruler: from, to, its stops)");
                    }
                }
            }
        }

        // A stop's collapsed row: "1755 · The earthquake · importance 1 · home"
        public static string StopTitle(TimeAxisDefinition axis, TimeStop stop, string lang, string audience) =>
            WallTimeEditorPart.StopLabel(axis, stop.id, lang, audience).Replace("  ", " · ") + " · importance " + (stop.imp > 0 ? stop.imp : 1)
            + (axis.home == stop.id ? " · home" : "");

        // It is: "year 1755 · plays the scene quake1755 · accepted built:x"
        public static string ItIs(TimeStop stop)
        {
            var d = ParseDate.Read(stop.date, System.DateTime.UtcNow.Year);
            string year = d.HasValue && !d.Value.Now ? "year " + System.Math.Round(d.Value.Y) : d.HasValue ? "today" : "no year yet";
            return year + (string.IsNullOrEmpty(stop.scene) ? "" : " · plays the scene " + stop.scene)
                + (string.IsNullOrEmpty(stop.from) ? "" : " · accepted " + stop.from);
        }
    }
}
