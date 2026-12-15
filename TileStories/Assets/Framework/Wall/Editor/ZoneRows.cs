// 3.2 A zone: the zones list, Cut into N sections, a section's edges, a find
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor
{
    // Places > 3.2 A zone (places.a-zone; the zones' family zones/<id>.json). The list is its accordion: each zone a foldout named
    // as its row reads ("Section 2 · 1003-1323 cm", "A find · the ship"), with its rows inside. Every edit is one Undo step (the window
    // compares the documents around the drawing).
    //   - Cut into N sections (the list's action, on its heading): WallSectionRule.Recut over the wall's plane; each section's story
    //     and standing spot kept by its id; greyed, with its reason, while the wall has no plane (3.1.2 The wall's scale). The real
    //     wall's count is shown passively (WallSectionRule.ForLength at 2.8 m a section).
    //   - A section: its name (the Editor's language), its edges in cm (both; a shared edge moves both sections: MoveEdge).
    //   - A find: its name, its find tag (the zones sharing it are one find), its box in cm, Motif, A repeated pattern.
    //   - The zone rules' problems (WallZoneRule.Problems) as warnings above the list, naming the zone or the place.
    //   - Not drawn yet (their lines say where): a section's standing spot (3.1.3's spots), its sound (the Stories domain), other
    //     shapes (handles in the Scene view).
    public static class ZoneRows
    {
        // The real wall's section length for the passive count (one phone frame; the Lab's ZONE_CUT.section_m)
        public const double SectionM = 2.8;

        [EditorPart("places:zones", Count = nameof(ZoneCount))]
        public static void Draw(EditorPartContext ctx)
        {
            var documents = ctx.Documents;
            if (documents?.Config == null) return;
            var zones = documents.Items(WallRegistrations.Zones);
            var units = new WallUnits(documents.Config.plane);

            DrawProblems(ZoneDocumentRules.Problems(documents));
            DrawCut(ctx, documents, zones, units);
            foreach (var zone in zones.ToList())
            {
                if (zone == null) continue;
                if (!ctx.Foldout(zone.id, Title(zone, units))) continue;
                EditorGUI.indentLevel++;
                if (zone.kind == ZoneKinds.Find) DrawFind(zone, units);
                else DrawSection(zones, zone, units);
                if (Indented(() => DeleteButton.DrawLayout("Delete " + Title(zone, units) + " (Undo brings it back)"))) zones.Remove(zone);
                EditorGUI.indentLevel--;
            }
            if (Indented(() => GUILayout.Button("+ Add a find", GUILayout.ExpandWidth(false)))) zones.Add(NewFind(zones, units));
            POIEditorToolWindow.DrawPlannedLine("A section's standing spot  --  planned, with 3.1.3's safe standing spots");
            POIEditorToolWindow.DrawPlannedLine("Its sound  --  planned, the sound walk's (Stories)");
            POIEditorToolWindow.DrawPlannedLine("Other shapes  --  planned, handles in the Scene view");
        }

        // The zone rules' problems as one warning: the first ProblemsShown lines, the rest counted
        private static void DrawProblems(List<string> problems)
        {
            if (problems.Count == 0) return;
            string text = (problems.Count == 1 ? "1 problem" : problems.Count + " problems") + " (the build names each):\n"
                + string.Join("\n", problems.Take(ProblemsShown))
                + (problems.Count > ProblemsShown ? "\nand " + (problems.Count - ProblemsShown) + " more" : "");
            EditorGUILayout.HelpBox(text, MessageType.Warning);
        }

        public const int ProblemsShown = 5;

        // A button in the value column of the rows above it (the label column's width in), so it reads as the rows' own
        private static bool Indented(System.Func<bool> button)
        {
            EditorGUILayout.BeginHorizontal();
            GUILayout.Space(EditorGUIUtility.labelWidth + 2f);
            bool pressed = button();
            EditorGUILayout.EndHorizontal();
            return pressed;
        }

        // The list's count (the outline's "(3 zones)")
        public static int ZoneCount(EditorPartContext ctx) => ctx.Documents?.Items(WallRegistrations.Zones).Count ?? 0;

        // A zone's title: "Section 2 · 1003-1323 cm" (its name, else its id) or "A find · <name>"
        public static string Title(ZoneData zone, WallUnits units)
        {
            string name = PlaceText.Editor(zone.name);
            if (name.Length == 0) name = zone.id + " (no name)";
            if (zone.kind == ZoneKinds.Find) return "A find · " + name;
            var pts = WallShapeRule.KnotPoints(zone.shape);
            return pts.Count < 2 ? name + " · no band" : name + " · " + Cm(units, pts.Min(p => p.X)) + "-" + Cm(units, pts.Max(p => p.X)) + " cm";
        }

        // Cut into N sections: its count, the real wall's count, and the button (greyed with its reason on a wall with no plane)
        private static void DrawCut(EditorPartContext ctx, WallDocumentSet documents, List<ZoneData> zones, WallUnits units)
        {
            string wall = documents.Config.wall_id ?? "";
            int sections = WallSectionRule.Sections(zones).Count;
            // - the count typed is Editor state (kept per wall for the session), never wall data
            string key = "TileStories.ZoneCut." + wall;
            int n = SessionState.GetInt(key, sections > 0 ? sections : WallSectionRule.ForLength(units.LengthM, SectionM));
            bool hasPlane = units.Width > 0;
            using (new EditorGUI.DisabledScope(!hasPlane))
            {
                n = Mathf.Clamp(POIEditorToolWindow.DrawIntField("Cut into N sections", n,
                    "Replaces the sections with N equal bands from the wall's top to its foot, each named from its places; a section's story and "
                    + "standing spot stay with its number. One Undo step."), 1, MaxSections);
                SessionState.SetInt(key, n);
                if (Indented(() => GUILayout.Button("Cut into " + n + " sections", GUILayout.ExpandWidth(false))))
                    Cut(documents, n);
            }
            POIEditorToolWindow.DrawReadOnlyField("For the real wall", hasPlane
                ? WallSectionRule.ForLength(units.LengthM, SectionM) + " sections (" + units.LengthM.ToString("0.0") + " m, " + SectionM + " m a section)"
                : "The wall has no plane yet: set its length in " + EditorIndex.Shared.NumberOf("places.the-wall.tracking") + " The wall's scale", "How many sections the wall takes at one phone frame each.");
        }

        public const int MaxSections = 40;

        // Cut the wall's zones into n sections (one Undo step: the window compares the documents around the click)
        public static void Cut(WallDocumentSet documents, int n)
        {
            var zones = documents.Items(WallRegistrations.Zones);
            var units = new WallUnits(documents.Config.plane);
            var places = ZonePlaces.Facts(documents.Config, units);
            var languages = documents.Languages;
            var pois = documents.Config.pois ?? new List<POIData>();
            var cut = WallSectionRule.Recut(n, units, places, zones,
                ids => WallSectionRule.NameFrom(ids, id => pois.FirstOrDefault(p => p != null && p.id == id)?.name, languages), null);
            zones.Clear();
            zones.AddRange(cut);
        }

        private static void DrawSection(List<ZoneData> zones, ZoneData zone, WallUnits units)
        {
            DrawName(zone);
            var pts = WallShapeRule.KnotPoints(zone.shape);
            if (pts.Count < 2) return;
            double x0 = pts.Min(p => p.X), x1 = pts.Max(p => p.X);
            float left = POIEditorToolWindow.DrawScalarField("Its left edge (cm)", (float)units.ToCm(x0), "Where the section starts along the wall; "
                + "a section beside it that shares this edge moves with it.");
            if (left != (float)units.ToCm(x0)) WallSectionRule.MoveEdge(zones, zone.id, false, units.ToUnits(left));
            float right = POIEditorToolWindow.DrawScalarField("Its right edge (cm)", (float)units.ToCm(x1), "Where the section ends along the wall; "
                + "a section beside it that shares this edge moves with it.");
            if (right != (float)units.ToCm(x1)) WallSectionRule.MoveEdge(zones, zone.id, true, units.ToUnits(right));
        }

        private static void DrawFind(ZoneData zone, WallUnits units)
        {
            DrawName(zone);
            zone.find = POIEditorToolWindow.DrawTextField("Find tag", zone.find ?? "", "The zones that share a tag are one find: the visitor finds it at any of them.");
            zone.motif = POIEditorToolWindow.DrawTextField("Motif", zone.motif ?? "", "The motif term (8.2 Terms) this find shows.");
            zone.pattern = POIEditorToolWindow.DrawToggleField("A repeated pattern", zone.pattern, "It sits on a repeated pattern tile: never cropped.");
            var knots = zone.shape?.knots;
            if (knots == null || knots.Count < 2 || knots[0] == null || knots[1] == null)
            {
                POIEditorToolWindow.DrawReadOnlyField("Its box", "No box (the build names it)", "The find's box on the wall.");
                return;
            }
            knots[0].x = Cm("Its box: left (cm)", knots[0].x, units, "The find's box on the wall, from the wall's left end.");
            knots[0].y = Cm("Its box: top (cm)", knots[0].y, units, "Down from the wall's top edge.");
            knots[1].x = Cm("Its box: right (cm)", knots[1].x, units, "The find's box on the wall, from the wall's left end.");
            knots[1].y = Cm("Its box: bottom (cm)", knots[1].y, units, "Down from the wall's top edge.");
        }

        // A zone's name in the Editor's language (the other languages in 8.3 Texts check)
        private static void DrawName(ZoneData zone)
        {
            string name = PlaceText.Editor(zone.name);
            string edited = POIEditorToolWindow.DrawTextField("Name", name, "The zone's name a visitor reads (a section's chapter, a find's name).");
            if (edited != name) zone.name = PlaceText.SetEditor(zone.name, edited);
        }

        // A new find: the next free id find_<k>, a small box in the wall's middle
        public static ZoneData NewFind(IReadOnlyList<ZoneData> zones, WallUnits units)
        {
            int k = 1;
            while (zones.Any(z => z?.id == "find_" + k)) k++;
            double mx = units.Width > 0 ? units.Width / 2 : 0, my = units.Height > 0 ? units.Height / 2 : 0, half = units.ToUnits(10);
            return new ZoneData
            {
                id = "find_" + k, kind = ZoneKinds.Find, find = "find_" + k,
                shape = new WallShape { type = "rect", knots = new List<WallKnot> { new WallKnot((float)(mx - half), (float)(my - half)), new WallKnot((float)(mx + half), (float)(my + half)) } },
            };
        }

        private static string Cm(WallUnits units, double x) => units.ToCm(x).ToString("0.#");

        // A wall position as a cm field: the value in wall units, written back only when the cm shown changed (drawing never writes)
        private static float Cm(string label, float value, WallUnits units, string help)
        {
            float shown = (float)units.ToCm(value);
            float edited = POIEditorToolWindow.DrawScalarField(label, shown, help);
            return edited == shown ? value : (float)units.ToUnits(edited);
        }
    }
}
