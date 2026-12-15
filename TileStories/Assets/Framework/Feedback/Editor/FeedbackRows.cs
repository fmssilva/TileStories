// Feedback's hand rows: the surveys, the study sheet, the knowledge check
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.Data;
using TileStories.Feedback;
using TileStories.Services;

namespace TileStories.Editor
{
    // Feedback's hand rows (the others of 1.7 are bound by `field` in the index):
    //   - The surveys (1.7): an accordion, one questionnaire an item (its collapsed row "SUS - after the visit, 3rd - On"): its moment
    //     (before the visit, after it, not asked), its order in that moment, On / Off; SUS and UEQ-S read only with their draft warning;
    //     the exit survey's and the context questions' items edited in place; the knowledge check's items are 3.1.6's (a link).
    //   - The study sheet (1.7): pick a folder of pulled session files -> tilestories-study-sheet.csv there (StudySheetTool).
    //   - Knowledge check (3.1.6): the wall's items in place: the question, its words after the visit, the type, the options, the right
    //     one, Not sure.
    // Words are word cells of the scope bar's language (a survey's words vary by language only). Every edit is made on the record while
    // drawing: one Undo step each (the window compares the documents around the drawing).
    public static class FeedbackRows
    {
        public const string SurveysRow = "app.feedback.the-surveys", SheetRow = "app.feedback.study-sheet";
        public const string KnowledgeRow = "places.the-wall.questions.knowledge-check";
        public const string Never = "";

        // The declared word field every survey word edits (language only)
        public static readonly ScopeField Words = new ScopeField("Questionnaire.words", ScopeKind.Ui);

        // The moments as the Editor names them
        private static readonly string[] MomentKeys = { SurveyPlanRule.Before, SurveyPlanRule.After, Never };
        private static readonly string[] MomentWords = { "Before the visit", "After the visit", "Not asked" };

        private static List<Questionnaire> _standard;

        // The framework's questionnaires (the opinion, SUS, UEQ-S), their words from the framework's word files
        public static IReadOnlyList<Questionnaire> Standard()
        {
            if (_standard != null) return _standard;
            var set = WordFileSet.Load();
            return _standard = StandardInstruments.Build(set != null ? set.Read() : null);
        }

        // Every questionnaire of the surveys, in the plan's order (before, then after, then the ones not asked)
        public static List<Questionnaire> InOrder(AppFeedbackSettings app, WallFeedbackSettings wall)
        {
            var set = SurveySetRule.Of(Standard(), app, wall);
            var plan = app.plan ?? new SurveyPlan();
            var ids = plan.before.Concat(plan.after).Distinct().ToList();
            return set.OrderBy(q => ids.IndexOf(q.id) < 0 ? int.MaxValue : ids.IndexOf(q.id)).ToList();
        }

        // ---- The surveys ----

        [EditorRow("app.feedback.the-surveys")]
        private static void DrawSurveys(EditorPartContext ctx, EditorIndex.Row row)
        {
            var app = ctx.Record(FeedbackRegistrations.App);
            var wall = ctx.Record(FeedbackRegistrations.Wall);
            app.plan ??= new SurveyPlan();
            POIEditorToolWindow.DrawReadOnlyField(row.Name, PlanLine(app.plan), row.Help);
            foreach (var q in InOrder(app, wall)) DrawSurvey(ctx, app, wall, q);
        }

        // "Before: context, know. After: know, opinion, sus, ueqs, exit"
        public static string PlanLine(SurveyPlan plan) =>
            "Before: " + (plan.before.Count == 0 ? "none" : string.Join(", ", plan.before))
            + ". After: " + (plan.after.Count == 0 ? "none" : string.Join(", ", plan.after));

        // "SUS - after the visit, 3rd - On"
        public static string Header(Questionnaire q, SurveyPlan plan, bool on)
        {
            string moment = MomentOf(plan, q.id);
            var list = moment == SurveyPlanRule.Before ? plan.before : plan.after;
            string where = moment == Never ? "not asked" : (moment == SurveyPlanRule.Before ? "before" : "after") + " the visit, " + Ordinal(list.IndexOf(q.id) + 1);
            string count = q.items.Count == 0 ? "no questions yet: skipped" : q.items.Count + (q.items.Count == 1 ? " question" : " questions");
            return FeedbackDocumentLines.Name(q) + " - " + where + " - " + (on ? "On" : "Off") + " (" + count + ")";
        }

        private static void DrawSurvey(EditorPartContext ctx, AppFeedbackSettings app, WallFeedbackSettings wall, Questionnaire q)
        {
            var plan = app.plan;
            string key = "surveys/" + q.id;
            bool open = ctx.Foldout(key, Header(q, plan, q.on));
            Probe(SurveysRow, q.id, "item");
            if (!open) return;
            using (new EditorGUI.IndentLevelScope())
            {
                string moment = MomentOf(plan, q.id);
                string picked = Segmented("Asked", moment, MomentKeys, MomentWords,
                    "When this questionnaire is asked: before the visit (after the study's Yes), after it (the researcher's End the visit), "
                    + "or not at all. A new moment puts it last.", SurveysRow, q.id, "moment");
                if (picked != moment) SetMoment(plan, q.id, picked);
                if (moment != Never)
                {
                    POIEditorToolWindow.DrawEditorRow(out _, out _);
                    GUILayout.Label(new GUIContent("Order", "Its place among the questionnaires of its moment."), GUILayout.Width(LabelWidth));
                    var list = moment == SurveyPlanRule.Before ? plan.before : plan.after;
                    int at = list.IndexOf(q.id);
                    using (new EditorGUI.DisabledScope(at <= 0))
                        if (GUILayout.Button("Move earlier", EditorStyles.miniButtonLeft, GUILayout.ExpandWidth(false))) Move(list, q.id, -1);
                    Probe(SurveysRow, q.id, "earlier");
                    using (new EditorGUI.DisabledScope(at < 0 || at >= list.Count - 1))
                        if (GUILayout.Button("Move later", EditorStyles.miniButtonRight, GUILayout.ExpandWidth(false))) Move(list, q.id, 1);
                    Probe(SurveysRow, q.id, "later");
                    POIEditorToolWindow.EditorRowEnd();
                }
                DrawOn(app, wall, q);
                Warn(FeedbackDocumentLines.Drafts(q, ctx.Languages));
                if (q.standard) DrawStandard(ctx, q);
                else if (q.id == FeedbackQuestionnaires.Know)
                {
                    if (POIEditorToolWindow.DrawLinkField("Its questions", q.items.Count + (q.items.Count == 1 ? " question   " : " questions   ") + "Edit in " + EditorIndex.Shared.NumberOf("places.the-wall.questions") + " Questions >",
                            "The wall's knowledge check: the same questions before and after the visit, reworded after.")) ctx.SelectNode("places.the-wall.questions");
                }
                else if (q.id == StandardInstruments.OpinionId)
                    POIEditorToolWindow.DrawReadOnlyField("Its questions", "The stars and a comment",
                        "The visit's opinion: five stars and a comment. Outside study mode, Ask for an opinion says when it is asked.");
                else DrawItems(ctx, q, SurveysRow + ":" + q.id, false);
            }
        }

        // On / Off: SUS and UEQ-S by the app's record, the authored ones by their own; the opinion is always asked in its moment
        private static void DrawOn(AppFeedbackSettings app, WallFeedbackSettings wall, Questionnaire q)
        {
            const string help = "Off: kept in its place, never asked.";
            if (q.id == StandardInstruments.OpinionId)
            {
                Toggle("On", true, "The opinion is asked in its moment; outside study mode Ask for an opinion decides.", SurveysRow, q.id, "on", false);
                return;
            }
            bool now = Toggle("On", q.on, help, SurveysRow, q.id, "on");
            if (now == q.on) return;
            if (q.id == StandardInstruments.SusId) app.sus = now;
            else if (q.id == StandardInstruments.UeqsId) app.ueqs = now;
            else if (q.id == FeedbackQuestionnaires.Exit) app.exit.on = now;
            else if (q.id == FeedbackQuestionnaires.Context) app.context.on = now;
            else if (q.id == FeedbackQuestionnaires.Know) wall.know.on = now;
        }

        // A standard instrument: its source, its draft languages, its statements read only (the standard's words are never edited)
        private static void DrawStandard(EditorPartContext ctx, Questionnaire q)
        {
            EditorGUILayout.HelpBox("The standard's words, never edited: a study compares its scores with the published norms. " + q.source + "."
                + (q.draft_languages.Count > 0 ? " " + string.Join(", ", q.draft_languages.Select(l => l.ToUpperInvariant())) + " is a draft until its validated words are put in." : ""),
                q.draft_languages.Count > 0 ? MessageType.Warning : MessageType.Info);
            string lang = ctx.Scope.Lang;
            for (int i = 0; i < q.items.Count; i++)
            {
                var item = q.items[i];
                string words = item.type == QuestionnaireItemType.Pair
                    ? WordCellRule.For(item.lo, lang, "") + "  -  " + WordCellRule.For(item.hi, lang, "")
                    : WordCellRule.For(item.text, lang, "");
                EditorGUILayout.LabelField((i + 1) + ". " + words, EditorStyles.wordWrappedMiniLabel);
            }
        }

        // The plan's moment of a questionnaire ("" when not asked)
        public static string MomentOf(SurveyPlan plan, string id) =>
            plan.before.Contains(id) ? SurveyPlanRule.Before : plan.after.Contains(id) ? SurveyPlanRule.After : Never;

        // Put a questionnaire in another moment (last there), or out of the plan
        public static void SetMoment(SurveyPlan plan, string id, string moment)
        {
            plan.before.Remove(id);
            plan.after.Remove(id);
            if (moment == SurveyPlanRule.Before) plan.before.Add(id);
            else if (moment == SurveyPlanRule.After) plan.after.Add(id);
        }

        // Move an id one place earlier (-1) or later (+1) in its list
        public static void Move<T>(List<T> list, T id, int delta)
        {
            int at = list.IndexOf(id), to = at + delta;
            if (at < 0 || to < 0 || to >= list.Count) return;
            list.RemoveAt(at);
            list.Insert(to, id);
        }

        private static string Ordinal(int n) => n + (n % 100 is 11 or 12 or 13 ? "th" : (n % 10) switch { 1 => "st", 2 => "nd", 3 => "rd", _ => "th" });

        // ---- A questionnaire's items, in place ----

        private static readonly string[] SurveyTypes = { QuestionnaireItemType.Scale, QuestionnaireItemType.Choice, QuestionnaireItemType.Text };
        private static readonly string[] SurveyTypeWords = { "A scale", "A choice", "Words typed" };
        private static readonly string[] KnowTypes = { QuestionnaireItemType.Choice, QuestionnaireItemType.TrueFalse, QuestionnaireItemType.Text };
        private static readonly string[] KnowTypeWords = { "A choice", "True or false", "Words typed (not scored)" };
        private static readonly Dictionary<string, string> NewIds = new Dictionary<string, string>();

        // The items as an accordion: each its foldout (its collapsed row "1. <the question> (a choice)"), its rows, Move and Remove;
        // under them the new item's id and Add. list: the probe's and the foldouts' key
        public static void DrawItems(EditorPartContext ctx, Questionnaire q, string list, bool knowledge)
        {
            string lang = ctx.Scope.Lang;
            (int From, int To)? move = null;
            int remove = -1;
            for (int i = 0; i < q.items.Count; i++)
            {
                var item = q.items[i];
                bool open = ctx.Foldout(list + "/" + item.id, ItemHeader(item, i, lang));
                Probe(list, item.id, "item");
                if (!open) continue;
                using (new EditorGUI.IndentLevelScope())
                {
                    DrawItem(ctx, item, list, knowledge);
                    POIEditorToolWindow.DrawEditorRow(out _, out _);
                    using (new EditorGUI.DisabledScope(i == 0))
                        if (GUILayout.Button("Move earlier", EditorStyles.miniButtonLeft, GUILayout.ExpandWidth(false))) move = (i, i - 1);
                    Probe(list, item.id, "earlier");
                    using (new EditorGUI.DisabledScope(i == q.items.Count - 1))
                        if (GUILayout.Button("Move later", EditorStyles.miniButtonRight, GUILayout.ExpandWidth(false))) move = (i, i + 1);
                    Probe(list, item.id, "later");
                    GUILayout.Space(8f);
                    if (GUILayout.Button(new GUIContent("Remove", "Remove this question"), EditorStyles.miniButton, GUILayout.ExpandWidth(false))) remove = i;
                    Probe(list, item.id, "remove");
                    POIEditorToolWindow.EditorRowEnd();
                }
            }
            NewIds.TryGetValue(list, out string typed);
            typed ??= "";
            string problem = NewIdProblem(typed, q.items);
            POIEditorToolWindow.DrawEditorRow(out _, out _);
            GUILayout.Label("New question", GUILayout.ExpandWidth(false));
            string now = EditorGUILayout.TextField(typed, GUILayout.Width(140f));
            Probe(list, "", "new-id");
            if (now != typed) NewIds[list] = now;
            using (new EditorGUI.DisabledScope(problem != null))
                if (GUILayout.Button(new GUIContent("+ Add", problem ?? "Add the question '" + typed + "'"), EditorStyles.miniButton, GUILayout.ExpandWidth(false)))
                {
                    q.items.Add(NewItem(typed, knowledge));
                    NewIds[list] = "";
                    GUI.FocusControl(null);
                }
            Probe(list, "", "add");
            if (typed != "" && problem != null) GUILayout.Label(problem, EditorStyles.wordWrappedMiniLabel);
            POIEditorToolWindow.EditorRowEnd();
            if (move.HasValue) Move(q.items, q.items[move.Value.From], move.Value.To - move.Value.From);
            if (remove >= 0) q.items.RemoveAt(remove);
        }

        // A new question: a choice (a knowledge item offers Not sure)
        public static QuestionnaireItem NewItem(string id, bool knowledge) =>
            new QuestionnaireItem { id = id, type = QuestionnaireItemType.Choice, not_sure = knowledge };

        // Why a typed id cannot name a new question; null when it can (short: it names the answer in the file)
        public static string NewIdProblem(string id, List<QuestionnaireItem> items)
        {
            if (string.IsNullOrEmpty(id)) return "Type its id first: lower-case letters, digits and _";
            if (!System.Text.RegularExpressions.Regex.IsMatch(id, "^[a-z0-9][a-z0-9_]*$")) return "An id is lower-case letters, digits and _";
            if (id.Length > 20) return "An id is at most 20 characters (it names the answer in the session's file)";
            if (items.Any(x => x.id == id)) return "'" + id + "' is already a question";
            return null;
        }

        // "1. Are you a tourist or a local resident? (a choice)"
        public static string ItemHeader(QuestionnaireItem item, int index, string lang)
        {
            string words = WordCellRule.For(item.text, lang, "");
            string kind = item.type == QuestionnaireItemType.Scale ? "a scale" : item.type == QuestionnaireItemType.Choice ? "a choice"
                : item.type == QuestionnaireItemType.TrueFalse ? "true or false" : "words typed";
            return (index + 1) + ". " + (words == "" ? "(" + item.id + ", no words yet)" : words) + " (" + kind + ")";
        }

        private static void DrawItem(EditorPartContext ctx, QuestionnaireItem item, string list, bool knowledge)
        {
            item.text = WordLine(ctx, "Question", item.text, "The question as the visitor reads it.", true, list, item.id, "text");
            if (knowledge)
                item.text_after = WordLine(ctx, "After the visit", item.text_after,
                    "Its rewording after the visit: the same content, other words, so the second answer is not a copy of the first. Empty: the same words.",
                    true, list, item.id, "text-after");
            var types = knowledge ? KnowTypes : SurveyTypes;
            string type = Segmented("Type", item.type, types, knowledge ? KnowTypeWords : SurveyTypeWords,
                knowledge ? "A choice or true or false is scored against the right answer; words typed are kept, never scored."
                    : "A scale (its points between two words), a choice (one option), or words typed (kept on the device only, never sent).",
                list, item.id, "type");
            if (type != item.type)
            {
                item.type = type;
                if (type == QuestionnaireItemType.Scale && item.points < 2) item.points = 5;
                if (type != QuestionnaireItemType.Choice) item.options.Clear();
                item.correct = "";
            }
            if (item.type == QuestionnaireItemType.Scale)
            {
                string points = Segmented("Points", item.points.ToString(), new[] { "5", "7" }, new[] { "5", "7" },
                    "How many points the scale has between its two words.", list, item.id, "points");
                if (int.TryParse(points, out int p) && p != item.points) item.points = p;
                item.lo = WordLine(ctx, "Lowest end", item.lo, "The word under the scale's first point.", false, list, item.id, "lo");
                item.hi = WordLine(ctx, "Highest end", item.hi, "The word under the scale's last point.", false, list, item.id, "hi");
            }
            if (item.type == QuestionnaireItemType.Choice) DrawOptions(ctx, item, list);
            if (knowledge)
            {
                if (item.type == QuestionnaireItemType.Choice || item.type == QuestionnaireItemType.TrueFalse)
                {
                    var keys = new List<string> { "" };
                    var words = new List<string> { "None (not scored)" };
                    if (item.type == QuestionnaireItemType.TrueFalse) { keys.AddRange(new[] { "true", "false" }); words.AddRange(new[] { "True", "False" }); }
                    else foreach (var o in item.options) { keys.Add(o.id); words.Add(OptionName(o, ctx.Scope.Lang)); }
                    item.correct = Segmented("The right one", item.correct ?? "", keys.ToArray(), words.ToArray(),
                        "The answer that scores; none: the question is asked, never scored.", list, item.id, "correct");
                }
                item.not_sure = Toggle("Not sure", item.not_sure, "Offers Not sure: a guess is noise, so a visitor who does not know says so.",
                    list, item.id, "not-sure");
            }
            else
                item.required = Toggle("Needs an answer", item.required, "On: the next question waits for an answer. Off: the visitor may leave it.",
                    list, item.id, "required");
        }

        // A choice's options: each its words and Remove; + Add an option
        private static void DrawOptions(EditorPartContext ctx, QuestionnaireItem item, string list)
        {
            int remove = -1;
            for (int i = 0; i < item.options.Count; i++)
            {
                var o = item.options[i];
                o.text = WordLine(ctx, "Option " + (i + 1), o.text, "One option's words (its id '" + o.id + "' names it in the file).", false,
                    list, item.id + "/" + o.id, "text", () => remove = i);
            }
            POIEditorToolWindow.DrawEditorRow(out _, out _);
            if (GUILayout.Button("+ Add an option", EditorStyles.miniButton, GUILayout.ExpandWidth(false)))
                item.options.Add(new ChoiceOption { id = NextOptionId(item.options) });
            Probe(list, item.id, "add-option");
            POIEditorToolWindow.EditorRowEnd();
            if (remove >= 0)
            {
                if (item.correct == item.options[remove].id) item.correct = "";
                item.options.RemoveAt(remove);
            }
        }

        // "o1", "o2"...: the first free
        public static string NextOptionId(List<ChoiceOption> options)
        {
            for (int n = 1; ; n++)
                if (options.All(o => o.id != "o" + n)) return "o" + n;
        }

        private static string OptionName(ChoiceOption o, string lang)
        {
            string words = WordCellRule.For(o.text, lang, "");
            return words == "" ? o.id : words;
        }

        // ---- The study sheet ----

        // The last sheet written, as the row says it (Editor state)
        private static string _sheetLine = "";

        // The folder picker (a test hands its own temp folder; the OS panel otherwise, nothing when unattended)
        internal static System.Func<string, string, string> PickFolder = EditorFilePicker.PickFolder;

        [EditorRow("app.feedback.study-sheet")]
        private static void DrawSheet(EditorPartContext ctx, EditorIndex.Row row)
        {
            bool make = POIEditorToolWindow.DrawLinkField(row.Name, "Make the study sheet...", row.Help);
            if (_sheetLine != "") EditorGUILayout.LabelField(" ", _sheetLine, EditorStyles.wordWrappedMiniLabel);
            if (!make) return;
            string folder = PickFolder("The folder of pulled session files", "");
            if (folder == null) return;
            var app = ctx.Record(FeedbackRegistrations.App);
            var result = StudySheetTool.Write(folder, app.plan, SurveySetRule.Of(Standard(), app, ctx.Record(FeedbackRegistrations.Wall)));
            _sheetLine = result.Line;
        }

        // ---- 3.1.6 Knowledge check ----

        [EditorRow("places.the-wall.questions.knowledge-check")]
        private static void DrawKnowledge(EditorPartContext ctx, EditorIndex.Row row)
        {
            var wall = ctx.Record(FeedbackRegistrations.Wall);
            wall.know ??= new WallFeedbackSettings().know;
            POIEditorToolWindow.DrawReadOnlyField(row.Name, wall.know.items.Count + (wall.know.items.Count == 1 ? " question" : " questions"), row.Help,
                hideLabel: EditorRowDrawers.IsFlat(row));
            Warn((wall.know.items.Count == 0 ? new[] { FeedbackDocumentLines.NoKnowledgeItems } : new string[0])
                .Concat(FeedbackDocumentLines.Drafts(wall.know, ctx.Languages)));
            DrawItems(ctx, wall.know, KnowledgeRow, true);
        }

        // The label column of the rows drawn here
        private const float LabelWidth = 110f;

        // A pick as a row of buttons: every option in sight, one click (a test clicks "<control>:<key>")
        private static string Segmented(string label, string current, string[] keys, string[] words, string help, string list, string id, string control)
        {
            POIEditorToolWindow.DrawEditorRow(out _, out _);
            GUILayout.Label(new GUIContent(label, help), GUILayout.Width(LabelWidth));
            string picked = current;
            for (int i = 0; i < keys.Length; i++)
            {
                var style = keys.Length == 1 ? EditorStyles.miniButton : i == 0 ? EditorStyles.miniButtonLeft
                    : i == keys.Length - 1 ? EditorStyles.miniButtonRight : EditorStyles.miniButtonMid;
                bool on = GUILayout.Toggle(keys[i] == current, new GUIContent(words[i], help), style, GUILayout.ExpandWidth(false));
                Probe(list, id, control + ":" + keys[i]);
                if (on && keys[i] != current) picked = keys[i];
            }
            POIEditorToolWindow.EditorRowEnd();
            return picked;
        }

        // A switch on the rows' label column (enabled false: read only)
        private static bool Toggle(string label, bool value, string help, string list, string id, string control, bool enabled = true)
        {
            POIEditorToolWindow.DrawEditorRow(out _, out _);
            GUILayout.Label(new GUIContent(label, help), GUILayout.Width(LabelWidth));
            bool now;
            using (new EditorGUI.DisabledScope(!enabled))
                now = GUILayout.Toggle(value, new GUIContent("", help), GUILayout.ExpandWidth(false));
            Probe(list, id, control);
            POIEditorToolWindow.EditorRowEnd();
            return enabled ? now : value;
        }

        // Warnings, one box
        private static void Warn(IEnumerable<string> lines)
        {
            var all = lines.ToList();
            if (all.Count > 0) EditorGUILayout.HelpBox(string.Join("\n", all), MessageType.Warning);
        }

        // A word cell of the scope bar's language: its label ("Question (EN)") and a field the row's width (a question wraps); an edit
        // writes the cell and, under the bar's For everyone, the field's other empty cells of its language. remove: a Remove button after it
        private static List<ScopeCell> WordLine(EditorPartContext ctx, string label, List<ScopeCell> cells, string help, bool area, string list,
            string id, string control, System.Action remove = null)
        {
            var at = ctx.Scope;
            string now = ProfileValues.Cell(cells, Words, at);
            POIEditorToolWindow.DrawEditorRow(out float width, out _);
            GUILayout.Label(new GUIContent(EditorRowDrawers.WordCellLabel(label, Words, at), help), GUILayout.Width(LabelWidth));
            float field = Mathf.Max(120f, width - LabelWidth - (remove != null ? 70f : 4f));
            string edited = area
                ? EditorGUILayout.TextArea(now, new GUIStyle(EditorStyles.textArea) { wordWrap = true }, GUILayout.Width(field))
                : EditorGUILayout.TextField(now, GUILayout.Width(field));
            Probe(list, id, control);
            if (remove != null)
            {
                if (GUILayout.Button(new GUIContent("Remove", "Remove this option"), EditorStyles.miniButton, GUILayout.ExpandWidth(false))) remove();
                Probe(list, id, "remove");
            }
            POIEditorToolWindow.EditorRowEnd();
            return edited == now ? cells : ProfileValues.Set(cells, Words, ctx.Dimensions, at, edited ?? "", ScopeBarPrefs.FillsEveryone);
        }

        // A control's rect for a test's real click: "list:<row or list>|<item id>|<control>" (TableCellRectProbe, row 0)
        private static void Probe(string list, string id, string control)
        {
            if (Event.current.type == EventType.Repaint)
                POIEditorToolWindow.TableCellRectProbe?.Invoke("list:" + list + "|" + id + "|" + control, 0, GUILayoutUtility.GetLastRect());
        }
    }
}
