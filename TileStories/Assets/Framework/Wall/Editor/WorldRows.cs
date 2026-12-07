// 2.5 In the world (the container's general rules, who uses it), 2.7 On tap and 4.9 On the wall (each client's In the world)
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor
{
    // The world container's rows (WP-35..39, WP-55; the Lab's editor/world-rows.js). Every field goes through ONE inherit helper (Inherit):
    // an empty field shows the value it inherits, greyed, with "inherits" naming where it comes from; a set field shows its own value with
    // "Own · Reset" (Reset empties it). What a client inherits: its cell > the wall's general rules (world.json, 2.5) > the framework's
    // class (WorldClasses), as WorldClassResolver reads it at run time.
    //   - 2.5 General rules (world.json): the band's margin, the default turn cap, under an open control; read only: who gives way (the
    //     ladder), readable, and who uses it (each client, what its own cell changes, a link to its node; the unbuilt ones planned).
    //   - 2.7 On tap (app/on-tap.json, OnTapSettings.world) and 4.9 the card on the wall (card.json, card_settings.on_the_wall.world and
    //     .line): Turn (mode, cap), Size (cm, at least, at most), Line at most (panels); Under an open control is its own index row where
    //     the index gives it one (On tap's, the line's), else the panel's row draws it.
    // The App tab gets no row: a panel's skin is the style's (1.2). Every edit is made on the record while drawing: one Undo step each.
    public static class WorldRows
    {
        public const string MarginRow = "global.orientation-lod-zoom-displacement.world.screen-band";
        public const string LadderRow = "global.orientation-lod-zoom-displacement.world.who-gives-way";
        public const string CapRow = "global.orientation-lod-zoom-displacement.world.turn-cap";
        public const string HideRow = "global.orientation-lod-zoom-displacement.world.under-controls";
        public const string ReadableRow = "global.orientation-lod-zoom-displacement.world.readable";
        public const string WhoRow = "global.orientation-lod-zoom-displacement.world.who-uses-it";
        public const string OnTapRow = "global.orientation-lod-zoom-displacement.world.wall-panel";
        public const string OnTapHideRow = OnTapRow + ".not-in-the-lab";
        public const string CardRow = "card.on-the-wall.in-the-world";
        public const string LineRow = "global.orientation-lod-zoom-displacement.world.line";
        public const string LineHideRow = LineRow + ".not-in-the-lab";

        private const string Rules = "2.5 General rules", Code = "the framework";
        private const string Legend = "Empty fields inherit (greyed); a value of its own shows Own · Reset";
        private static readonly string[] HideKeys = { "hide", "fade", "stay" }, HideNames = { "Hides", "Fades", "Stays" };
        private static readonly string[] ModeKeys = { "cap", "face", "up", "plane" };
        private static readonly string[] ModeNames = { "Up to a cap", "Facing", "Upright", "On the wall" };

        private static WorldDocument World(EditorPartContext ctx) => ctx.Record(WallRegistrations.World);
        private static WorldCell OnTapCell(EditorPartContext ctx) => (ctx.Record(WallRegistrations.OnTap).world ??= new WorldCell());

        private static CardOnTheWall Card(EditorPartContext ctx)
        {
            var card = ctx.Documents?.Config?.card_settings;
            return card == null ? null : card.on_the_wall ??= new CardOnTheWall();
        }

        // ---- 2.5 General rules ----

        [EditorRow(MarginRow)]
        private static void DrawMargin(EditorPartContext ctx, EditorIndex.Row row)
        {
            var w = World(ctx);
            w.band_margin = Inherit.Number(Unit(row.Name, "px"), w.band_margin, WorldClassResolver.DefaultMargin, "the theme's space-4", 0, 40, 2, row.Help);
        }

        [EditorRow(CapRow)]
        private static void DrawCap(EditorPartContext ctx, EditorIndex.Row row)
        {
            var w = World(ctx);
            w.turn_cap = Inherit.Number(Unit(row.Name, "deg"), w.turn_cap, WorldClassResolver.DefaultCap, Code, 0, 90, 5, row.Help);
        }

        [EditorRow(HideRow)]
        private static void DrawHide(EditorPartContext ctx, EditorIndex.Row row)
        {
            var w = World(ctx);
            w.hide = Inherit.Choice(row.Name, w.hide, "", "by class", HideKeys, HideNames, row.Help);
        }

        [EditorRow(LadderRow)]
        private static void DrawLadder(EditorPartContext ctx, EditorIndex.Row row) =>
            EditorRowDrawers.Passive(row, string.Join(" > ", PriorityLadder.Steps.Select(k => WorldClasses.Of(k).Name)) + "; lines and patches never move");

        [EditorRow(ReadableRow)]
        private static void DrawReadable(EditorPartContext ctx, EditorIndex.Row row)
        {
            var p = WorldClassResolver.Of(WorldClasses.Panel, null, World(ctx));
            EditorRowDrawers.Passive(row, "A " + N(p.Cm ?? 0) + " cm panel, at least " + N(p.Min?.Value ?? 0) + " % of the screen");
        }

        // Each client: its name, class and what its own cell changes, a link to the node that edits it; the clients not built yet: planned
        [EditorRow(WhoRow)]
        private static void DrawWho(EditorPartContext ctx, EditorIndex.Row row)
        {
            POIEditorToolWindow.DrawReadOnlyField(row.Name, "", row.Help);
            using (new EditorGUI.IndentLevelScope())
                foreach (var c in Clients(ctx))
                {
                    var cls = WorldClasses.Of(c.Class).Name;
                    if (c.Cell == null)
                    {
                        POIEditorToolWindow.DrawReadOnlyField(c.Name, cls + " · planned (" + c.Node + ")");
                        continue;
                    }
                    // - the link short (it never wraps); what its own cell changes on a wrapped line under it
                    var own = WorldClassResolver.Changed(c.Class, c.Cell);
                    if (POIEditorToolWindow.DrawLinkField(c.Name, cls + (own.Count == 0 ? " · inherits everything" : "") + "   Edit in " + c.Node + " >"))
                        ctx.SelectNode(c.Node);
                    if (own.Count > 0) POIEditorToolWindow.DrawReadOnlyField("", "Its own: " + string.Join(", ", own), hideLabel: true);
                }
        }

        // The world container's clients in 2.5's order (the Lab's WORLD_CLIENTS): the built ones with their cell
        public static List<(string Name, string Class, string Node, WorldCell Cell)> Clients(EditorPartContext ctx)
        {
            var card = Card(ctx);
            return new List<(string, string, string, WorldCell)>
            {
                ("On tap", WorldClasses.Panel, "2.7", OnTapCell(ctx)),
                ("The card on the wall", WorldClasses.Panel, "4.9", card?.world),
                ("The card on the wall's line", WorldClasses.Line, "4.9", card?.line),
                ("Azu", WorldClasses.Azu, "7.1", null),
                ("The markers", WorldClasses.Marker, "2.4", null),
                ("The labels", WorldClasses.Label, "2.3", null),
                ("Time's patches", WorldClasses.Patch, "3.1.4", null),
            };
        }

        // ---- The clients' cells ----

        [EditorRow(OnTapRow)]
        private static void DrawOnTap(EditorPartContext ctx, EditorIndex.Row row)
        {
            Panel(ctx, row, OnTapCell(ctx), withHide: false);
            DrawInner(ctx, row);
        }

        [EditorRow(OnTapHideRow)]
        private static void DrawOnTapHide(EditorPartContext ctx, EditorIndex.Row row) => Hide(ctx, row, WorldClasses.Panel, OnTapCell(ctx));

        [EditorRow(CardRow)]
        private static void DrawCard(EditorPartContext ctx, EditorIndex.Row row)
        {
            var card = Card(ctx);
            if (card != null) Panel(ctx, row, card.world ??= new WorldCell(), withHide: true);
        }

        [EditorRow(LineRow)]
        private static void DrawLine(EditorPartContext ctx, EditorIndex.Row row)
        {
            var card = Card(ctx);
            if (card == null) return;
            var cell = card.line ??= new WorldCell();
            var at = WorldClassResolver.Of(WorldClasses.Line, null, World(ctx));
            POIEditorToolWindow.DrawReadOnlyField(row.Name, Legend, row.Help, hideLabel: true);
            POIEditorToolWindow.DrawReadOnlyField("Turn", "Lies on the wall (a line always does)");
            cell.size_cm = Inherit.Number("Size (cm)", cell.size_cm, at.Cm ?? 0, Code, 0.1f, 2, 0.1f, "Its width on the real wall.");
            cell.size_min = Inherit.Number("At least (px)", cell.size_min, at.Min?.Value ?? 0, Code, 0, 8, 1, "Never thinner on the screen.");
            DrawInner(ctx, row);
        }

        [EditorRow(LineHideRow)]
        private static void DrawLineHide(EditorPartContext ctx, EditorIndex.Row row)
        {
            var card = Card(ctx);
            if (card != null) Hide(ctx, row, WorldClasses.Line, card.line ??= new WorldCell());
        }

        // A panel client's cell: Turn (mode, cap: greyed with its reason unless it turns up to a cap), Size, [Under a control], Line at most
        private static void Panel(EditorPartContext ctx, EditorIndex.Row row, WorldCell cell, bool withHide)
        {
            var world = World(ctx);
            var at = WorldClassResolver.Of(WorldClasses.Panel, null, world);
            var now = WorldClassResolver.Of(WorldClasses.Panel, cell, world);
            POIEditorToolWindow.DrawReadOnlyField(row.Name, Legend, row.Help, hideLabel: true);
            cell.turn_mode = Inherit.Choice("Turn", cell.turn_mode, ModeKeyOf(at.TurnMode), Code, ModeKeys, ModeNames,
                "How it turns toward the camera as the phone goes round the wall.");
            using (new EditorGUI.DisabledScope(now.TurnMode != WorldTurnMode.Cap))
                cell.turn_cap = Inherit.Number("Turn, at most (deg)", cell.turn_cap, at.TurnCap ?? WorldClassResolver.DefaultCap,
                    WorldCell.IsSet(world.turn_cap) ? Rules : Code, 0, 90, 5,
                    now.TurnMode == WorldTurnMode.Cap ? "How far it turns at most." : "Only when it turns toward the camera up to a cap.");
            cell.size_cm = Inherit.Number("Size (cm)", cell.size_cm, at.Cm ?? 0, Code, 20, 150, 5, "Its width on the real wall at the visitor's distance.");
            cell.size_min = Inherit.Number("At least (% of the screen)", cell.size_min, at.Min?.Value ?? 0, Code, 5, 100, 5, "Never narrower on the screen.");
            cell.size_max = Inherit.Number("At most (% of the screen)", cell.size_max, at.Max?.Value ?? 0, Code, 5, 100, 5, "Never wider on the screen.");
            if (withHide) cell.hide = HideField(world, WorldClasses.Panel, cell.hide, "Under an open control");
            cell.line_cm = Inherit.Number("Line, at most (cm)", cell.line_cm, at.LineCm ?? 0, Code, 10, 200, 5, "How far from its place it may stand on the real wall.");
        }

        private static void Hide(EditorPartContext ctx, EditorIndex.Row row, string cls, WorldCell cell) =>
            cell.hide = HideField(World(ctx), cls, cell.hide, "Under an open control", row.Help);

        private static string HideField(WorldDocument world, string cls, string own, string label, string help = "What it does when a sheet, the Mini or the guide's panel opens over its middle.")
        {
            var at = WorldClassResolver.Of(cls, null, world);
            return Inherit.Choice(label, own, HideKeys[(int)at.Hide], WorldCell.IsSet(world.hide) ? Rules : Code, HideKeys, HideNames, help);
        }

        // The rows the index nests under a row (a row draws only its own field; its inner rows draw theirs)
        private static void DrawInner(EditorPartContext ctx, EditorIndex.Row row)
        {
            var node = EditorIndex.Shared.AllNodes().FirstOrDefault(n => EditorIndex.AllRows(n.Rows).Any(r => r.Id == row.Id));
            if (node == null) return;
            using (new EditorGUI.IndentLevelScope())
                foreach (var inner in row.Rows) EditorRowDispatch.DrawOne(ctx, EditorIndex.Shared, node, inner);
        }

        // "Turn, at most (default)" + deg -> "Turn, at most (default, deg)"; a name with no brackets -> "Name (deg)"
        private static string Unit(string name, string unit) => name.EndsWith(")") ? name.Substring(0, name.Length - 1) + ", " + unit + ")" : name + " (" + unit + ")";

        private static string ModeKeyOf(WorldTurnMode m) => m == WorldTurnMode.Cap ? "cap" : m == WorldTurnMode.Face ? "face" : m == WorldTurnMode.Up ? "up" : "plane";

        private static string N(double v) => v.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
    }

    // The one inherit field: empty (WorldCell.Empty / "") shows the inherited value greyed with "inherits" (its tooltip names the source);
    // moving or picking a value makes it the field's own; a set field shows "Own · Reset", and Reset empties it (inherits again)
    public static class Inherit
    {
        private const float StateWidth = 84f;

        // A test's pick per field label: a number's text, a choice's key, or "reset" (null: none); asked on any event but Layout and Repaint
        internal static Func<string, string> PickForTest;

        // What the field shows and whether it is its own: the own value when set, else the inherited one
        public static (float Shown, bool Own) Shown(float own, double inherited) => WorldCell.IsSet(own) ? (own, true) : ((float)inherited, false);

        public static float Number(string label, float own, double inherited, string from, float min, float max, float step, string help)
        {
            var (shown, isOwn) = Shown(own, inherited);
            float now = shown;
            // - a number field (the row's value column is narrow beside its state): typed, then snapped to the step and kept in the range
            bool reset = Row(label, help, isOwn, N(inherited), from, w =>
                now = EditorGUILayout.FloatField(new GUIContent(label, Tip(isOwn, N(inherited), from)), Mathf.Clamp(shown, min, max), GUILayout.Width(w)));
            string test = TestPick(label);
            if (test == "reset") reset = true;
            else if (test != null) now = float.Parse(test, System.Globalization.CultureInfo.InvariantCulture);
            if (reset) return WorldCell.Empty;
            if (Mathf.Approximately(now, Mathf.Clamp(shown, min, max))) return own;
            if (step > 0) now = min + Mathf.Round((now - min) / step) * step;
            return Mathf.Clamp(now, min, max);
        }

        public static string Choice(string label, string own, string inherited, string from, string[] keys, string[] names, string help)
        {
            bool isOwn = WorldCell.IsSet(own) && Array.IndexOf(keys, own) >= 0;
            string shown = isOwn ? own : inherited;
            int i = Array.IndexOf(keys, shown);
            string inheritedName = Array.IndexOf(keys, inherited) >= 0 ? names[Array.IndexOf(keys, inherited)] : from;
            string[] labels = i < 0 ? new[] { "(" + inheritedName + ")" }.Concat(names).ToArray() : names;
            int at = i < 0 ? 0 : i;
            int picked = at;
            bool reset = Row(label, help, isOwn, inheritedName, from, w =>
                picked = EditorGUILayout.Popup(new GUIContent(label, Tip(isOwn, inheritedName, from)), at, labels.Select(l => new GUIContent(l)).ToArray(), GUILayout.Width(w)));
            string test = TestPick(label);
            if (test == "reset") reset = true;
            if (reset) return "";
            if (test != null && Array.IndexOf(keys, test) >= 0) return test;
            if (picked == at) return own;
            int k = i < 0 ? picked - 1 : picked;
            return k >= 0 && k < keys.Length ? keys[k] : own;
        }

        // One row: the control (greyed while inherited), then the state: "inherits" or "Own · Reset"; true when Reset was clicked
        private static bool Row(string label, string help, bool own, string inherited, string from, Action<float> control)
        {
            POIEditorToolWindow.DrawEditorRow(out float rowWidth, out _);
            bool reset = false;
            using (new POIEditorToolWindow.FieldLabelWidthCompensationScope(0f))
            {
                float w = Mathf.Max(80f, (string.IsNullOrEmpty(help) ? rowWidth : rowWidth - 36f) - StateWidth);
                // - the value keeps at least 45 % of the control (a part whose index names are long widens its label column)
                float labelWidth = EditorGUIUtility.labelWidth;
                EditorGUIUtility.labelWidth = Mathf.Min(labelWidth, w * 0.55f);
                var tint = GUI.color;
                if (!own) GUI.color = new Color(tint.r, tint.g, tint.b, tint.a * 0.55f);
                control(w);
                GUI.color = tint;
                EditorGUIUtility.labelWidth = labelWidth;
                if (own) reset = GUILayout.Button(new GUIContent("Own · Reset", "Its own value. Reset: " + Source(inherited, from).ToLowerInvariant() + " again"),
                    EditorStyles.miniButton, GUILayout.Width(StateWidth));
                else
                {
                    var faint = GUI.color;
                    GUI.color = new Color(faint.r, faint.g, faint.b, faint.a * 0.55f);
                    GUILayout.Label(new GUIContent("inherits", Tip(false, inherited, from)), EditorStyles.miniLabel, GUILayout.Width(StateWidth));
                    GUI.color = faint;
                }
            }
            if (!string.IsNullOrEmpty(help)) HelpInfoButton.Draw(label, help);
            POIEditorToolWindow.EditorRowEnd();
            return reset;
        }

        private static string Tip(bool own, string inherited, string from) => own ? "" : Source(inherited, from);

        // "Inherits 30 from the framework"; a value that is its source: "Inherits each class's own"
        private static string Source(string inherited, string from) => inherited == from ? "Inherits " + from : "Inherits " + inherited + " from " + from;

        private static string TestPick(string label)
        {
            var e = Event.current;
            if (PickForTest == null || e == null || e.type == EventType.Layout || e.type == EventType.Repaint) return null;
            return PickForTest(label);
        }

        private static string N(double v) => v.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
    }
}
