using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;
using TileStories.WallTime;

namespace TileStories.Editor
{
    // 3.1.4's lists: Date offers and Quick acts, each an accordion edited in place.
    //   - Date offers (WallTimeDefinition.date_offers; TimeOfferRule.Due offers a marked date first): each its Month and day, Its stop
    //     (a Years stop), who it is offered to (the audiences), Solemn and the guide's line; Remove; + Add a date offer.
    //   - Quick acts (WallTimeDefinition.quick_acts, Years stop ids; empty: every act): each line a stop, move earlier / later, remove;
    //     + Add a quick act (the first Years stop not listed); TimeValidator's quick act lines as a warning.
    // Each act is one edit of the record (one Undo step). The buttons report their rects to TableCellRectProbe ("time:<list>|<i>|<act>").
    public static class WallTimeOfferRows
    {
        public const string OffersProbe = "time:date-offers", ActsProbe = "time:quick-acts";

        public static void DrawDateOffers(EditorPartContext ctx, WallTimeDefinition time)
        {
            var offers = time.date_offers ??= new List<TimeDateOffer>();
            var years = new TimeRule(time, DateTime.UtcNow.Year).YearsAxis;
            string lang = ctx.Scope.Lang, audience = ctx.Scope.Audience;
            if (!ctx.Foldout("date-offers", "Date offers  (" + (offers.Count == 0 ? "none" : string.Join(", ", offers.Select(o => o.md))) + ")")) return;
            using (new EditorGUI.IndentLevelScope())
            {
                int remove = -1;
                for (int i = 0; i < offers.Count; i++)
                {
                    var offer = offers[i] ??= new TimeDateOffer();
                    string stopWords = years == null ? offer.stop : WallTimeEditorPart.StopLabel(years, offer.stop, lang, audience);
                    if (!ctx.Foldout("date-offers/" + i, OfferTitle(offer, stopWords))) continue;
                    using (new EditorGUI.IndentLevelScope())
                    {
                        offer.md = POIEditorToolWindow.DrawTextField("Month and day", offer.md,
                            "The date the wall marks, MM-DD (11-01: 1 November), in the wall's own time zone.");
                        if (years != null)
                            offer.stop = POIEditorToolWindow.DrawReferencePopupField("Its stop", offer.stop, years.stops.Select(s => s.id).ToList(),
                                years.stops.Select(s => WallTimeEditorPart.StopLabel(years, s.id, lang, audience)).ToList(), false,
                                "The Years stop it offers: Show me takes the wall there (its zoom opens when a highlight starts there).");
                        foreach (string aud in ctx.Dimensions.Options(ScopeDimension.Audience))
                        {
                            bool on = offer.aud != null && offer.aud.Contains(aud);
                            bool now = POIEditorToolWindow.DrawToggleField("For " + EditorRowDrawers.NameOf(aud), on,
                                "Offered to this audience; never to the others (Fun is never offered a solemn anniversary).");
                            if (now == on) continue;
                            offer.aud ??= new List<string>();
                            if (now) offer.aud.Add(aud);
                            else offer.aud.Remove(aud);
                        }
                        offer.solemn = POIEditorToolWindow.DrawToggleField("Solemn", offer.solemn, "Sober and once: the Solemn frame, no play.");
                        offer.line = POIEditorToolWindow.DrawTextField("The guide's line", offer.line, "The word table's key of what the guide says.");
                        if (Delete("Remove this date offer (Undo brings it back)", OffersProbe, i, true)) remove = i;
                    }
                }
                if (remove >= 0) offers.RemoveAt(remove);
                if (Button("+ Add a date offer", OffersProbe, offers.Count, "add"))
                    offers.Add(new TimeDateOffer { stop = years?.home ?? "", aud = new List<string>(ctx.Dimensions.Options(ScopeDimension.Audience).Take(1)) });
            }
        }

        public static void DrawQuickActs(EditorPartContext ctx, WallTimeDefinition time)
        {
            var acts = time.quick_acts ??= new List<string>();
            var rule = new TimeRule(time, DateTime.UtcNow.Year);
            var years = rule.YearsAxis;
            string lang = ctx.Scope.Lang, audience = ctx.Scope.Audience;
            if (years == null) return;
            if (!ctx.Foldout("quick-acts", "Quick acts  (" + (acts.Count == 0 ? "every act" : string.Join(", ", acts.Select(a => Words(years, a, lang, audience)))) + ")")) return;
            using (new EditorGUI.IndentLevelScope())
            {
                var ids = years.stops.Select(s => s.id).ToList();
                var names = years.stops.Select(s => WallTimeEditorPart.StopLabel(years, s.id, lang, audience)).ToList();
                (int From, int To)? move = null;
                int remove = -1;
                for (int i = 0; i < acts.Count; i++)
                {
                    acts[i] = POIEditorToolWindow.DrawReferencePopupField("Act " + (i + 1), acts[i], ids, names, false,
                        "A Years stop the quick telling plays, in this order.");
                    EditorGUILayout.BeginHorizontal();
                    GUILayout.Space(EditorGUIUtility.labelWidth + 2f);
                    using (new EditorGUI.DisabledScope(i == 0))
                        if (Button("Move earlier", ActsProbe, i, "earlier", false)) move = (i, i - 1);
                    using (new EditorGUI.DisabledScope(i == acts.Count - 1))
                        if (Button("Move later", ActsProbe, i, "later", false)) move = (i, i + 1);
                    if (Delete("Remove this quick act (Undo brings it back)", ActsProbe, i, false)) remove = i;
                    EditorGUILayout.EndHorizontal();
                }
                if (move.HasValue) (acts[move.Value.From], acts[move.Value.To]) = (acts[move.Value.To], acts[move.Value.From]);
                if (remove >= 0) acts.RemoveAt(remove);
                string next = ids.FirstOrDefault(id => !acts.Contains(id));
                using (new EditorGUI.DisabledScope(next == null))
                    if (Button("+ Add a quick act", ActsProbe, acts.Count, "add") && next != null) acts.Add(next);
                if (acts.Count == 0) POIEditorToolWindow.DrawReadOnlyField("Now", "Every act: none picked", "An empty list plays every act.");
                var problems = TimeValidator.Problems(rule, ctx.Languages).Where(p => p.Contains("> Quick acts >")).ToList();
                if (problems.Count > 0) EditorGUILayout.HelpBox(string.Join("\n", problems), MessageType.Warning);
            }
        }

        // An offer's collapsed row: "11-01 · 1755 The earthquake · for Expert · solemn"
        public static string OfferTitle(TimeDateOffer offer, string stopWords) =>
            (string.IsNullOrEmpty(offer.md) ? "(no date)" : offer.md) + " · " + stopWords.Replace("  ", " ")
            + " · for " + (offer.aud == null || offer.aud.Count == 0 ? "nobody" : string.Join(", ", offer.aud.Select(EditorRowDrawers.NameOf)))
            + (offer.solemn ? " · solemn" : "");

        // A quick act as its stop's words (its name, else its id; "x (missing)")
        private static string Words(TimeAxisDefinition years, string id, string lang, string audience)
        {
            var stop = years.stops.FirstOrDefault(s => s.id == id);
            if (stop == null) return id + " (missing)";
            string name = TimeWords.Name(stop.name, lang, audience);
            return name == "" ? id : name;
        }

        // The red delete (the window's one DeleteButton), its rect reported as "<list>|<i>|remove"
        private static bool Delete(string tooltip, string list, int i, bool indent)
        {
            if (indent)
            {
                EditorGUILayout.BeginHorizontal();
                GUILayout.Space(EditorGUIUtility.labelWidth + 2f);
            }
            bool pressed = DeleteButton.DrawLayout(tooltip);
            if (Event.current.type == EventType.Repaint)
                POIEditorToolWindow.TableCellRectProbe?.Invoke(list + "|" + i + "|remove", 0, GUILayoutUtility.GetLastRect());
            if (indent) EditorGUILayout.EndHorizontal();
            return pressed;
        }

        // A button in the value column (indent: as the rows' own), its rect reported for a test's real click
        private static bool Button(string label, string list, int i, string act, bool indent = true)
        {
            if (indent)
            {
                EditorGUILayout.BeginHorizontal();
                GUILayout.Space(EditorGUIUtility.labelWidth + 2f);
            }
            bool pressed = GUILayout.Button(label, EditorStyles.miniButton, GUILayout.ExpandWidth(false));
            if (Event.current.type == EventType.Repaint)
                POIEditorToolWindow.TableCellRectProbe?.Invoke(list + "|" + i + "|" + act, 0, GUILayoutUtility.GetLastRect());
            if (indent) EditorGUILayout.EndHorizontal();
            return pressed;
        }
    }
}
