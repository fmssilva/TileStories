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
    // Languages & Terms > 8.2 Terms > Eras (part w2:eras): the wall's eras, an accordion edited in place (eras.json, ErasDocument.terms).
    // Each era a foldout titled as people say it ("Manueline  (1495 to 1580)"): its Name and Short name (the scope bar's language cell),
    // From (inclusive) and To (exclusive), each a date the date parser reads, "" open; Remove; + Add an era (it starts where the last
    // one ends). A key is made once and never shown. EraRule's problems (a bound that does not read, an end before its start, a
    // language with no name, two eras sharing a year) show as one warning above the list. Every edit is one Undo step, saved with the
    // wall and pushed to a running wall (LivePlayModeTimeApplier).
    public static class EraTermRows
    {
        public const string PartId = "w2:eras", Probe = "terms:eras";
        public static readonly ScopeField EraName = new ScopeField("TermEntry.name", ScopeKind.Ui);
        public static readonly ScopeField EraShort = new ScopeField("TermEntry.short", ScopeKind.Ui);
        public const int ProblemsShown = 5;

        [EditorPart(PartId)]
        public static void Draw(EditorPartContext ctx) => ctx.FramedFoldout("Eras", () => DrawSection(ctx));

        private static void DrawSection(EditorPartContext ctx)
        {
            var terms = (ctx.Record(WallTimeRegistrations.Eras) ?? new ErasDocument()).terms ??= new List<TermEntry>();
            int now = DateTime.UtcNow.Year;
            string lang = ctx.Scope.Lang;
            int remove = -1;
            for (int i = 0; i < terms.Count; i++)
            {
                var era = terms[i];
                if (era == null || era.kind != TermKinds.Era) continue;
                if (!ctx.Foldout(era.key, Title(era, lang))) continue;
                using (new EditorGUI.IndentLevelScope())
                {
                    era.name = EditorRowDrawers.WordCell(ctx, "Name", era.name, EraName, "What the era is called: one word with a cell per language (the scope bar picks the language).");
                    era.@short = EditorRowDrawers.WordCell(ctx, "Short name", era.@short, EraShort,
                        "Optional, every language: the era's short form where a key is tight (\"Manu.\"). Empty: the name is used.");
                    era.from = POIEditorToolWindow.DrawTextField("From", era.from, "The year the era starts, inside it (a year, a decade like 1580s, c. 1500). Empty: no start, it runs back for ever.");
                    era.to = POIEditorToolWindow.DrawTextField("To", era.to, "The year the era ends, outside it: the next era starts here. Empty: no end, it runs on to today.");
                    if (Delete("Remove this era (Undo brings it back)", i)) remove = i;
                }
            }
            if (remove >= 0) terms.RemoveAt(remove);
            if (Button("+ Add an era", terms.Count, "add")) terms.Add(NewEra(terms));
            // below the fields: a warning that appears while a year is being typed must not shift the fields' control ids
            DrawProblems(EraRule.Problems(terms, ctx.Languages, now));
        }

        // An era's collapsed row: "Manueline  (1495 to 1580)", "Medieval  (until 1495)", "Pombaline  (from 1755)"
        public static string Title(TermEntry era, string lang)
        {
            string name = EraRule.Name(era, lang);
            string span = era.from != "" && era.to != "" ? era.from + " to " + era.to : era.to != "" ? "until " + era.to : era.from != "" ? "from " + era.from : "every year";
            return (name == "" ? "(no name)" : name) + "  (" + span + ")";
        }

        // A new era starts where the last one ends, under a key no other era holds
        public static TermEntry NewEra(IReadOnlyList<TermEntry> terms)
        {
            var eras = EraRule.Eras(terms);
            string key = "er_new";
            for (int n = 2; eras.Any(e => e.key == key); n++) key = "er_new_" + n;
            return new TermEntry { key = key, kind = TermKinds.Era, from = eras.Count == 0 ? "" : eras[eras.Count - 1].to };
        }

        private static void DrawProblems(List<string> problems)
        {
            if (problems.Count == 0) return;
            EditorGUILayout.HelpBox((problems.Count == 1 ? "1 problem" : problems.Count + " problems") + ":\n" + string.Join("\n", problems.Take(ProblemsShown))
                + (problems.Count > ProblemsShown ? "\nand " + (problems.Count - ProblemsShown) + " more" : ""), MessageType.Warning);
        }

        // The red delete (the window's one DeleteButton), its rect reported as "terms:eras|<i>|remove"
        private static bool Delete(string tooltip, int i)
        {
            EditorGUILayout.BeginHorizontal();
            GUILayout.Space(EditorGUIUtility.labelWidth + 2f);
            bool pressed = DeleteButton.DrawLayout(tooltip);
            if (Event.current.type == EventType.Repaint) POIEditorToolWindow.TableCellRectProbe?.Invoke(Probe + "|" + i + "|remove", 0, GUILayoutUtility.GetLastRect());
            EditorGUILayout.EndHorizontal();
            return pressed;
        }

        private static bool Button(string label, int i, string act)
        {
            EditorGUILayout.BeginHorizontal();
            GUILayout.Space(EditorGUIUtility.labelWidth + 2f);
            bool pressed = GUILayout.Button(label, EditorStyles.miniButton, GUILayout.ExpandWidth(false));
            if (Event.current.type == EventType.Repaint) POIEditorToolWindow.TableCellRectProbe?.Invoke(Probe + "|" + i + "|" + act, 0, GUILayoutUtility.GetLastRect());
            EditorGUILayout.EndHorizontal();
            return pressed;
        }
    }
}
