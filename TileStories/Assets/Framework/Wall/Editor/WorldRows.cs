// 1.2.11 In the world (the container's definition), 2.5 In the world (this wall's override) and each client's In the world
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor
{
    // The world container's rows (WP-35..39, WP-55, WP-65, WP-67; the Lab's editor/world-rows.js), in three parts:
    //   - AppRules, App > 1.2.11 (app/world.json, AppWorldDocument): the general rules (the band's margin, the default turn cap, under an
    //     open control), the classes table (a foldout per class, collapsed to its name, who declares it and what this level changes),
    //     Guiding to the place (2 m / 4 m); read only: who gives way (the ladder), readable, who uses it (each client, what its own cell
    //     changes, a link to its node; the unbuilt ones planned).
    //   - WallOverride, Marker Config > 2.5 (world.json, WorldDocument): the same fields, empty = the App tab's; only what this wall changes.
    //   - Client: each client's cell in its own node (2.7 On tap, 4.9 the card on the wall and its line; a panel's Guiding too, WP-105);
    //     the clients not built in Unity yet (2.3 labels, 2.4 markers, 3.1.4 Time's patches, 7.1 Azu until U-DC21) show what they inherit, read only, until their block gives them a cell.
    // Every field goes through ONE inherit helper (Inherit): an empty field shows the value it inherits, greyed, with "inherits" naming
    // where it comes from (this wall, the App tab, the framework); a set field shows its own value with "Own · Reset". Who wins: the
    // client > the wall > the App tab > the code, as WorldClassResolver reads it at run time. Every edit is made on the record while
    // drawing: one Undo step each.
    public static class WorldRows
    {
        public const string AppPrefix = "app.design-system.in-the-world.";
        public const string WallPrefix = "global.orientation-lod-zoom-displacement.world.";

        public const string AppMarginRow = AppPrefix + "screen-band", AppCapRow = AppPrefix + "turn-cap", AppHideRow = AppPrefix + "under-controls",
            AppSqueezeRow = AppPrefix + "guide-squeeze", AppBurstRow = AppPrefix + "guide-burst", LadderRow = AppPrefix + "who-gives-way",
            ReadableRow = AppPrefix + "readable", WhoRow = AppPrefix + "who-uses-it";
        public const string WallMarginRow = WallPrefix + "screen-band", WallCapRow = WallPrefix + "turn-cap", WallHideRow = WallPrefix + "under-controls",
            WallSqueezeRow = WallPrefix + "guide-squeeze", WallBurstRow = WallPrefix + "guide-burst";
        public const string OnTapRow = WallPrefix + "wall-panel";
        public const string OnTapHideRow = OnTapRow + ".not-in-the-lab";
        public const string CardRow = "card.on-the-wall.in-the-world";
        public const string LineRow = WallPrefix + "line";
        public const string LineHideRow = LineRow + ".not-in-the-lab";
        public const string LabelsRow = WallPrefix + "label", MarkersRow = WallPrefix + "marker", PatchesRow = WallPrefix + "patch", AzuRow = WallPrefix + "azu-and-balloon";

        public static string AppClassRow(string cls) => AppPrefix + "class-" + cls;
        public static string WallClassRow(string cls) => WallPrefix + "class-" + cls;

        private const string Code = "the framework", AppTab = "the App tab (1.2.11)", ThisWall = "this wall (2.5)";
        private const string Legend = "Empty fields inherit (greyed); a value of its own shows Own · Reset";
        private static readonly string[] HideKeys = { "hide", "fade", "stay" }, HideNames = { "Hides", "Fades", "Stays" };
        private static readonly string[] ModeKeys = { "cap", "face", "up", "plane" };
        private static readonly string[] ModeNames = { "Up to a cap", "Facing", "Upright", "On the wall" };

        // The level a row edits: the App tab's definition, or this wall's override (each with the levels under it)
        private enum Level { App, Wall }

        private static AppWorldDocument App(EditorPartContext ctx) => ctx.Record(WallRegistrations.AppWorld);
        private static WorldDocument Wall(EditorPartContext ctx) => ctx.Record(WallRegistrations.World);
        private static WorldDocument Doc(EditorPartContext ctx, Level l) => l == Level.App ? App(ctx) : Wall(ctx);
        private static WorldCell OnTapCell(EditorPartContext ctx) => (ctx.Record(WallRegistrations.OnTap).world ??= new WorldCell());

        private static CardOnTheWall Card(EditorPartContext ctx)
        {
            var card = ctx.Documents?.Config?.card_settings;
            return card == null ? null : card.on_the_wall ??= new CardOnTheWall();
        }

        // ---- 1.2.11 and 2.5: the general rules ----

        [EditorRow(AppMarginRow)] private static void AppMargin(EditorPartContext ctx, EditorIndex.Row row) => Margin(ctx, row, Level.App);
        [EditorRow(WallMarginRow)] private static void WallMargin(EditorPartContext ctx, EditorIndex.Row row) => Margin(ctx, row, Level.Wall);
        [EditorRow(AppCapRow)] private static void AppCap(EditorPartContext ctx, EditorIndex.Row row) => Cap(ctx, row, Level.App);
        [EditorRow(WallCapRow)] private static void WallCap(EditorPartContext ctx, EditorIndex.Row row) => Cap(ctx, row, Level.Wall);
        [EditorRow(AppHideRow)] private static void AppHide(EditorPartContext ctx, EditorIndex.Row row) => RuleHide(ctx, row, Level.App);
        [EditorRow(WallHideRow)] private static void WallHide(EditorPartContext ctx, EditorIndex.Row row) => RuleHide(ctx, row, Level.Wall);
        [EditorRow(AppSqueezeRow)] private static void AppSqueeze(EditorPartContext ctx, EditorIndex.Row row) => Squeeze(ctx, row, Level.App);
        [EditorRow(WallSqueezeRow)] private static void WallSqueeze(EditorPartContext ctx, EditorIndex.Row row) => Squeeze(ctx, row, Level.Wall);
        [EditorRow(AppBurstRow)] private static void AppBurst(EditorPartContext ctx, EditorIndex.Row row) => Burst(ctx, row, Level.App);
        [EditorRow(WallBurstRow)] private static void WallBurst(EditorPartContext ctx, EditorIndex.Row row) => Burst(ctx, row, Level.Wall);

        private static void Margin(EditorPartContext ctx, EditorIndex.Row row, Level l) => RuleNumber(ctx, row, l, w => w.band_margin, (w, v) => w.band_margin = v,
            WorldClassResolver.DefaultMargin, "the theme's space-4");

        private static void Cap(EditorPartContext ctx, EditorIndex.Row row, Level l) => RuleNumber(ctx, row, l, w => w.turn_cap, (w, v) => w.turn_cap = v,
            WorldClassResolver.DefaultCap, Code);

        // - Guiding to the place's two rows under one heading (their names short: the heading says what they guide)
        private static void Squeeze(EditorPartContext ctx, EditorIndex.Row row, Level l)
        {
            EditorGUILayout.LabelField("Guiding to the place", EditorStyles.boldLabel);
            RuleNumber(ctx, row, l, w => w.guide_squeeze_m, (w, v) => w.guide_squeeze_m = v, WorldClassResolver.DefaultSqueezeM, Code);
        }

        private static void Burst(EditorPartContext ctx, EditorIndex.Row row, Level l) => RuleNumber(ctx, row, l, w => w.guide_burst_m, (w, v) => w.guide_burst_m = v,
            WorldClassResolver.DefaultBurstM, Code);

        // A general rule's number at a level: the App tab's inherits the code's, the wall's the App tab's (when set) else the code's
        private static void RuleNumber(EditorPartContext ctx, EditorIndex.Row row, Level l, Func<WorldDocument, float> get, Action<WorldDocument, float> set,
            double code, string codeFrom)
        {
            var doc = Doc(ctx, l);
            var app = App(ctx);
            bool fromApp = l == Level.Wall && WorldCell.IsSet(get(app));
            var r = row.Range;
            const char Sub = '›';
            string name = row.Name.IndexOf(Sub) >= 0 ? row.Name.Substring(row.Name.LastIndexOf(Sub) + 1).Trim() : row.Name;
            set(doc, Inherit.Number(Unit(name, r?.Unit), get(doc), fromApp ? get(app) : code, fromApp ? AppTab : codeFrom,
                (float)(r?.Min ?? 0), (float)(r?.Max ?? 100), (float)(r?.Step ?? 1), row.Help));
        }

        private static void RuleHide(EditorPartContext ctx, EditorIndex.Row row, Level l)
        {
            var doc = Doc(ctx, l);
            var app = App(ctx);
            bool fromApp = l == Level.Wall && WorldCell.IsSet(app.hide);
            doc.hide = Inherit.Choice(row.Name, doc.hide, fromApp ? app.hide : "", fromApp ? AppTab : "by class", HideKeys, HideNames, row.Help);
        }

        [EditorRow(LadderRow)]
        private static void DrawLadder(EditorPartContext ctx, EditorIndex.Row row) =>
            EditorRowDrawers.Passive(row, string.Join(" > ", PriorityLadder.Steps.Select(k => WorldClasses.Of(k).Name)) + "; lines, patches and a 3D object never move");

        [EditorRow(ReadableRow)]
        private static void DrawReadable(EditorPartContext ctx, EditorIndex.Row row)
        {
            var p = WorldClassResolver.Of(WorldClasses.Panel, null, null, App(ctx));
            EditorRowDrawers.Passive(row, "A " + N(p.Cm ?? 0) + " cm panel, at least " + N(p.Min?.Value ?? 0) + " % of the screen");
        }

        // ---- 1.2.11 and 2.5: the classes table, a foldout per class ----

        [EditorRow(AppPrefix + "class-panel")] private static void AppPanel(EditorPartContext c, EditorIndex.Row r) => ClassRow(c, r, Level.App, WorldClasses.Panel);
        [EditorRow(AppPrefix + "class-azu")] private static void AppAzu(EditorPartContext c, EditorIndex.Row r) => ClassRow(c, r, Level.App, WorldClasses.Azu);
        [EditorRow(AppPrefix + "class-marker")] private static void AppMarker(EditorPartContext c, EditorIndex.Row r) => ClassRow(c, r, Level.App, WorldClasses.Marker);
        [EditorRow(AppPrefix + "class-label")] private static void AppLabel(EditorPartContext c, EditorIndex.Row r) => ClassRow(c, r, Level.App, WorldClasses.Label);
        [EditorRow(AppPrefix + "class-line")] private static void AppLine(EditorPartContext c, EditorIndex.Row r) => ClassRow(c, r, Level.App, WorldClasses.Line);
        [EditorRow(AppPrefix + "class-patch")] private static void AppPatch(EditorPartContext c, EditorIndex.Row r) => ClassRow(c, r, Level.App, WorldClasses.Patch);
        [EditorRow(AppPrefix + "class-object3d")] private static void AppObject(EditorPartContext c, EditorIndex.Row r) => ClassRow(c, r, Level.App, WorldClasses.Object3D);
        [EditorRow(WallPrefix + "class-panel")] private static void WallPanel(EditorPartContext c, EditorIndex.Row r) => ClassRow(c, r, Level.Wall, WorldClasses.Panel);
        [EditorRow(WallPrefix + "class-azu")] private static void WallAzu(EditorPartContext c, EditorIndex.Row r) => ClassRow(c, r, Level.Wall, WorldClasses.Azu);
        [EditorRow(WallPrefix + "class-marker")] private static void WallMarker(EditorPartContext c, EditorIndex.Row r) => ClassRow(c, r, Level.Wall, WorldClasses.Marker);
        [EditorRow(WallPrefix + "class-label")] private static void WallLabel(EditorPartContext c, EditorIndex.Row r) => ClassRow(c, r, Level.Wall, WorldClasses.Label);
        [EditorRow(WallPrefix + "class-line")] private static void WallLine(EditorPartContext c, EditorIndex.Row r) => ClassRow(c, r, Level.Wall, WorldClasses.Line);
        [EditorRow(WallPrefix + "class-patch")] private static void WallPatch(EditorPartContext c, EditorIndex.Row r) => ClassRow(c, r, Level.Wall, WorldClasses.Patch);
        [EditorRow(WallPrefix + "class-object3d")] private static void WallObject(EditorPartContext c, EditorIndex.Row r) => ClassRow(c, r, Level.Wall, WorldClasses.Object3D);

        // A class's row at a level: collapsed, its name, who declares it and what this level changes; open, its cell's fields
        private static void ClassRow(EditorPartContext ctx, EditorIndex.Row row, Level l, string cls)
        {
            var d = WorldClasses.Of(cls);
            var cell = Doc(ctx, l).classes.Of(cls);
            var own = WorldClassResolver.Changed(cls, cell);
            string key = "TileStories.WorldRows." + row.Id;
            bool open = SessionState.GetBool(key, false);
            string summary = d.Who + (own.Count == 0 ? (l == Level.App ? " · the framework's" : " · the App tab's") : " · changes: " + string.Join(", ", own));
            POIEditorToolWindow.DrawEditorRow(out _, out _);
            bool now = EditorGUILayout.Foldout(open, new GUIContent(d.Name + "   " + summary, row.Help), true);
            POIEditorToolWindow.EditorRowEnd();
            if (now != open) SessionState.SetBool(key, now);
            if (!now) return;
            using (new EditorGUI.IndentLevelScope())
            {
                // - a wall's row inherits the App tab's row, then the general rules (the wall's own too); the App tab's row the code's
                var under = l == Level.App ? null : App(ctx);
                var rules = l == Level.App ? null : RulesOnly(Wall(ctx));
                Cell(cls, cell, rules, under, l == Level.App ? (Func<Func<WorldCell, bool>, string>)(_ => Code) : f => f(under.classes.Of(cls)) ? AppTab : Code, withHide: true);
            }
        }

        // A level's general rules without its class rows (what its own class row inherits from it)
        private static WorldDocument RulesOnly(WorldDocument w) => new WorldDocument
        {
            band_margin = w.band_margin, turn_cap = w.turn_cap, hide = w.hide, guide_squeeze_m = w.guide_squeeze_m, guide_burst_m = w.guide_burst_m,
        };

        // ---- Who uses it (1.2.11, read only) ----

        // Each client: its name, class and what its own cell changes, a link to the node that edits it; the clients not built yet: planned
        [EditorRow(WhoRow)]
        private static void DrawWho(EditorPartContext ctx, EditorIndex.Row row)
        {
            POIEditorToolWindow.DrawReadOnlyField(row.Name, "", row.Help);
            using (new EditorGUI.IndentLevelScope())
                foreach (var c in Clients(ctx))
                {
                    var cls = WorldClasses.Of(c.Class).Name;
                    // - a built client with no cell of its own: what it does, read only
                    if (c.Node == "")
                    {
                        POIEditorToolWindow.DrawReadOnlyField(c.Name, cls + " · " + ChosenPlaceDoes);
                        continue;
                    }
                    if (c.Cell == null)
                    {
                        // - a node that already holds its In the world row opens on it; the 3D object's comes with the 3D media (W10)
                        if (c.Class == WorldClasses.Object3D) POIEditorToolWindow.DrawReadOnlyField(c.Name, cls + " · planned (with the 3D media, " + EditorIndex.Shared.NumberOf(c.Node) + ")");
                        else if (POIEditorToolWindow.DrawLinkField(c.Name, cls + " · planned   Open " + EditorIndex.Shared.NumberOf(c.Node) + " >")) ctx.SelectNode(c.Node);
                        continue;
                    }
                    // - the link short (it never wraps); what its own cell changes on a wrapped line under it
                    var own = WorldClassResolver.Changed(c.Class, c.Cell);
                    if (POIEditorToolWindow.DrawLinkField(c.Name, cls + (own.Count == 0 ? " · inherits everything" : "") + "   Edit in " + EditorIndex.Shared.NumberOf(c.Node) + " >"))
                        ctx.SelectNode(c.Node);
                    if (own.Count > 0) POIEditorToolWindow.DrawReadOnlyField("", "Its own: " + string.Join(", ", own), hideLabel: true);
                }
        }

        // The chosen place's line (DC-80/87/88): no cell of its own, the App tab's Show frame and Edge indicator
        public const string ChosenPlaceDoes = "card at Half: Show frame in view, edge glow + chevron off (under the card: bottom)";

        // The world container's clients in 1.2.11's order (the Lab's WORLD_CLIENTS): the built ones with their cell
        public static List<(string Name, string Class, string Node, WorldCell Cell)> Clients(EditorPartContext ctx)
        {
            var card = Card(ctx);
            return new List<(string, string, string, WorldCell)>
            {
                ("On tap", WorldClasses.Panel, "global.on-tap", OnTapCell(ctx)),
                ("The card on the wall", WorldClasses.Panel, "card.on-the-wall", card?.world),
                ("The card on the wall's line", WorldClasses.Line, "card.on-the-wall", card?.line),
                ("Azu", WorldClasses.Azu, "guide.the-mascot", ctx.Documents?.Config?.guide?.azu?.world),
                ("The markers", WorldClasses.Marker, "global.markers", null),
                ("The chosen place (Half card)", WorldClasses.Marker, "", null),
                ("The labels", WorldClasses.Label, "global.labels-and-tags", null),
                ("Time's patches", WorldClasses.Patch, "places.the-wall.the-wall-s-time", null),
                ("A 3D object", WorldClasses.Object3D, "library.media-looks", null),
            };
        }

        // ---- The clients' cells ----

        [EditorRow(OnTapRow)]
        private static void DrawOnTap(EditorPartContext ctx, EditorIndex.Row row)
        {
            POIEditorToolWindow.DrawReadOnlyField(row.Name, Legend, row.Help, hideLabel: true);
            ClientCell(ctx, WorldClasses.Panel, OnTapCell(ctx), withHide: false);
            DrawInner(ctx, row);
        }

        [EditorRow(OnTapHideRow)]
        private static void DrawOnTapHide(EditorPartContext ctx, EditorIndex.Row row) => ClientHide(ctx, row, WorldClasses.Panel, OnTapCell(ctx));

        [EditorRow(CardRow)]
        private static void DrawCard(EditorPartContext ctx, EditorIndex.Row row)
        {
            var card = Card(ctx);
            if (card == null) return;
            POIEditorToolWindow.DrawReadOnlyField(row.Name, Legend, row.Help, hideLabel: true);
            ClientCell(ctx, WorldClasses.Panel, card.world ??= new WorldCell(), withHide: true);
        }

        [EditorRow(LineRow)]
        private static void DrawLine(EditorPartContext ctx, EditorIndex.Row row)
        {
            var card = Card(ctx);
            if (card == null) return;
            POIEditorToolWindow.DrawReadOnlyField(row.Name, Legend, row.Help, hideLabel: true);
            ClientCell(ctx, WorldClasses.Line, card.line ??= new WorldCell(), withHide: false);
            DrawInner(ctx, row);
        }

        [EditorRow(LineHideRow)]
        private static void DrawLineHide(EditorPartContext ctx, EditorIndex.Row row)
        {
            var card = Card(ctx);
            if (card != null) ClientHide(ctx, row, WorldClasses.Line, card.line ??= new WorldCell());
        }

        // 7.1 The mascot > In the world: Azu's own cell (guide.json azu.world; U-DC21, W10), over the wall's and the App tab's Azu class
        [EditorRow(AzuRow)]
        private static void DrawAzu(EditorPartContext ctx, EditorIndex.Row row)
        {
            var guide = ctx.Documents?.Config?.guide;
            if (guide == null) return;
            var azu = guide.azu ??= new AzuSettings();
            POIEditorToolWindow.DrawReadOnlyField(row.Name, Legend, row.Help, hideLabel: true);
            ClientCell(ctx, WorldClasses.Azu, azu.world ??= new AzuWorldCell(), withHide: true);
            DrawInner(ctx, row);
        }

        // The clients not built in Unity yet: what they inherit now, read only (their block gives them a cell: W5 markers and labels, M4
        // Time's patches)
        [EditorRow(LabelsRow)] private static void DrawLabels(EditorPartContext c, EditorIndex.Row r) => Planned(c, r, WorldClasses.Label, "W5");
        [EditorRow(MarkersRow)] private static void DrawMarkers(EditorPartContext c, EditorIndex.Row r) => Planned(c, r, WorldClasses.Marker, "W5");
        [EditorRow(PatchesRow)] private static void DrawPatches(EditorPartContext c, EditorIndex.Row r) => Planned(c, r, WorldClasses.Patch, "M4");

        private static void Planned(EditorPartContext ctx, EditorIndex.Row row, string cls, string block)
        {
            var now = WorldClassResolver.Of(cls, null, Wall(ctx), App(ctx));
            POIEditorToolWindow.DrawReadOnlyField(row.Name, "Inherits: " + Summary(now) + " (its own cell comes with " + block + ")", row.Help);
        }

        // A class read in words: "turns up to 30 deg, 60 cm, 20-60 %, hides, line 60 cm"
        public static string Summary(WorldClassEntry c)
        {
            var o = new List<string>();
            o.Add(c.TurnMode == WorldTurnMode.Cap ? "turns up to " + N(c.TurnCap ?? 0) + " deg" : c.TurnMode == WorldTurnMode.Face ? "faces the camera"
                : c.TurnMode == WorldTurnMode.Up ? "upright" : c.TurnMode == WorldTurnMode.Plane ? "on the wall" : "as its marker");
            if (c.Cm.HasValue) o.Add(N(c.Cm.Value) + " cm");
            string U(WorldLimit l) => N(l.Value) + (l.Unit == WorldUnit.Percent ? " %" : " px");
            if (c.Min.HasValue && c.Max.HasValue) o.Add(U(c.Min.Value) + " to " + U(c.Max.Value));
            else if (c.Min.HasValue) o.Add("at least " + U(c.Min.Value));
            o.Add(c.Hide == WorldHide.Hide ? "hides" : c.Hide == WorldHide.Fade ? "fades" : "stays");
            if (c.LineCm.HasValue) o.Add("line " + N(c.LineCm.Value) + " cm");
            return string.Join(", ", o);
        }

        // A client's cell: its fields over the wall's and the App tab's (each field says which of them it inherits from)
        private static void ClientCell(EditorPartContext ctx, string cls, WorldCell cell, bool withHide)
        {
            var wall = Wall(ctx);
            var app = App(ctx);
            Cell(cls, cell, wall, app, f => f(wall.classes.Of(cls)) ? ThisWall : f(app.classes.Of(cls)) ? AppTab : Code, withHide);
            if (cls == WorldClasses.Panel) ClientGuide(cell, wall, app);
        }

        // A panel client's Guiding to the place (WP-105): its own squeeze and burst over the wall's (2.5), the App tab's (1.2.11), the code's
        private static void ClientGuide(WorldCell cell, WorldDocument wall, WorldDocument app)
        {
            var (s, b) = WorldClassResolver.GuideOf(wall, app);
            string From(Func<WorldDocument, float> f) => WorldCell.IsSet(f(wall)) ? ThisWall : WorldCell.IsSet(f(app)) ? AppTab : Code;
            cell.guide_squeeze_m = Inherit.Number("Guiding › Squeezed from (m)", cell.guide_squeeze_m, s, From(w => w.guide_squeeze_m), 1, 6, 0.5f,
                "Its place off the screen this far on the wall from its anchor: it slides to the edge and is squeezed against it.");
            cell.guide_burst_m = Inherit.Number("Guiding › Bursts at (m)", cell.guide_burst_m, b, From(w => w.guide_burst_m), 2, 10, 0.5f,
                "This far it bursts into the small panel at that edge. Always past Squeezed from, else the framework's pair.");
        }

        private static void ClientHide(EditorPartContext ctx, EditorIndex.Row row, string cls, WorldCell cell)
        {
            var wall = Wall(ctx);
            var app = App(ctx);
            var at = WorldClassResolver.Of(cls, null, wall, app);
            string from = WorldCell.IsSet(wall.classes.Of(cls).hide) || WorldCell.IsSet(wall.hide) ? ThisWall
                : WorldCell.IsSet(app.classes.Of(cls).hide) || WorldCell.IsSet(app.hide) ? AppTab : Code;
            cell.hide = Inherit.Choice("Under an open control", cell.hide, HideKeys[(int)at.Hide], from, HideKeys, HideNames, row.Help);
        }

        // One cell's fields (a client's, or a class row on the App tab or a wall) over the levels under it: Turn (mode, cap: greyed with its
        // reason unless it turns up to a cap), Size (cm, at least, at most in the class's units), [Under an open control], Line at most
        // (panels and 3D objects). A class whose turn is declared (a line, a patch: on the wall; a label: as its marker) shows it read only.
        // from(field set?): which level the field inherits from
        private static void Cell(string cls, WorldCell cell, WorldDocument wall, WorldDocument app, Func<Func<WorldCell, bool>, string> from, bool withHide)
        {
            var d = WorldClasses.Of(cls);
            var at = WorldClassResolver.Of(cls, null, wall, app);
            var now = WorldClassResolver.Of(cls, cell, wall, app);
            var (cmMin, cmMax, cmStep) = CmRange(cls);
            if (d.TurnMode == WorldTurnMode.Cap || d.TurnMode == WorldTurnMode.Face || d.TurnMode == WorldTurnMode.Up)
            {
                cell.turn_mode = Inherit.Choice("Turn", cell.turn_mode, ModeKeyOf(at.TurnMode), from(c => WorldCell.IsSet(c.turn_mode)), ModeKeys, ModeNames,
                    "How it turns toward the camera as the phone goes round the wall.");
                string capFrom = from(c => WorldCell.IsSet(c.turn_cap));
                if (capFrom == Code && (WorldCell.IsSet(wall?.turn_cap ?? WorldCell.Empty))) capFrom = ThisWall;
                else if (capFrom == Code && (WorldCell.IsSet(app?.turn_cap ?? WorldCell.Empty))) capFrom = AppTab;
                using (new EditorGUI.DisabledScope(now.TurnMode != WorldTurnMode.Cap))
                    cell.turn_cap = Inherit.Number("Turn, at most (deg)", cell.turn_cap, at.TurnCap ?? WorldClassResolver.DefaultCap, capFrom, 0, 90, 5,
                        now.TurnMode == WorldTurnMode.Cap ? "How far it turns at most." : "Only when it turns toward the camera up to a cap.");
            }
            else POIEditorToolWindow.DrawReadOnlyField("Turn", d.TurnMode == WorldTurnMode.Inherit ? "As its marker (declared)" : "Lies on the wall (declared)");
            if (d.Cm.HasValue || cls == WorldClasses.Object3D)
                cell.size_cm = Inherit.Number("Size (cm)", cell.size_cm, at.Cm ?? 0, from(c => WorldCell.IsSet(c.size_cm)), cmMin, cmMax, cmStep,
                    cls == WorldClasses.Object3D && !at.Cm.HasValue ? "Its width on the real wall; empty: the model's own." : d.OpenCm.HasValue ? "Its width on the real wall, used only when Opens at is 0." : "Its width on the real wall at the visitor's distance.");
            if (d.Min.HasValue)
                cell.size_min = Inherit.Number("At least (" + UnitName(d.Min.Value.Unit) + ")", cell.size_min, at.Min?.Value ?? 0, from(c => WorldCell.IsSet(c.size_min)),
                    0, d.Min.Value.Unit == WorldUnit.Percent ? 100 : 400, d.Min.Value.Unit == WorldUnit.Percent ? 5 : 1, "Never smaller on the screen.");
            if (d.Max.HasValue)
                cell.size_max = Inherit.Number("At most (" + UnitName(d.Max.Value.Unit) + ")", cell.size_max, at.Max?.Value ?? 0, from(c => WorldCell.IsSet(c.size_max)),
                    0, d.Max.Value.Unit == WorldUnit.Percent ? 100 : 400, d.Max.Value.Unit == WorldUnit.Percent ? 5 : 1, "Never bigger on the screen.");
            if (d.OpenCm.HasValue)
            {
                // - a panel's size by the screen (WP-118..120): opens at, follows walking (stored 0-1, shown in %), pinch at most
                cell.size_open_cm = Inherit.Number("Opens at (cm on the screen)", cell.size_open_cm, (float)(at.OpenCm ?? 0), from(c => WorldCell.IsSet(c.size_open_cm)),
                    0, 15, 0.5f, "How wide it opens on the screen, the same cm on every phone and tablet (then inside At least / At most). 0: it keeps its Size (cm) on the wall instead.");
                float followPct = WorldCell.IsSet(cell.follow) ? cell.follow * 100 : WorldCell.Empty;
                followPct = Inherit.Number("Follows walking (%)", followPct, (float)(at.Follow * 100), from(c => WorldCell.IsSet(c.follow)), 0, 100, 10,
                    "How much it grows or shrinks as the visitor walks after it opened: 0 stays the same on the screen, 100 behaves like a real object on the wall.");
                cell.follow = WorldCell.IsSet(followPct) ? followPct / 100 : WorldCell.Empty;
                cell.pinch_max = Inherit.Number("Pinch, at most (% of the short side)", cell.pinch_max, (float)(at.PinchMax?.Value ?? 0), from(c => WorldCell.IsSet(c.pinch_max)),
                    20, 100, 5, "How big the visitor's pinch can make it. At most above applies to its own size only, so the camera's zoom keeps some wall.");
            }
            if (withHide)
            {
                string hideFrom = from(c => WorldCell.IsSet(c.hide));
                if (hideFrom == Code && WorldCell.IsSet(wall?.hide)) hideFrom = ThisWall;
                else if (hideFrom == Code && WorldCell.IsSet(app?.hide)) hideFrom = AppTab;
                cell.hide = Inherit.Choice("Under an open control", cell.hide, HideKeys[(int)at.Hide], hideFrom, HideKeys, HideNames,
                    "What it does when a sheet, the Mini or the guide's panel opens over its middle.");
            }
            if (d.LineCm.HasValue)
                cell.line_cm = Inherit.Number("Line, at most (cm)", cell.line_cm, at.LineCm ?? 0, from(c => WorldCell.IsSet(c.line_cm)), 10, 200, 5,
                    "How far from its place it may stand on the real wall.");
        }

        // The class's cm field: its range and step
        private static (float Min, float Max, float Step) CmRange(string cls) =>
            cls == WorldClasses.Line ? (0.1f, 2f, 0.1f) : cls == WorldClasses.Azu ? (5f, 60f, 1f) : cls == WorldClasses.Object3D ? (10f, 300f, 5f) : (20f, 150f, 5f);

        private static string UnitName(WorldUnit u) => u == WorldUnit.Percent ? "% of the short side" : "px";

        // The rows the index nests under a row (a row draws only its own field; its inner rows draw theirs)
        private static void DrawInner(EditorPartContext ctx, EditorIndex.Row row)
        {
            var node = EditorIndex.Shared.AllNodes().FirstOrDefault(n => EditorIndex.AllRows(n.Rows).Any(r => r.Id == row.Id));
            if (node == null) return;
            using (new EditorGUI.IndentLevelScope())
                foreach (var inner in row.Rows) EditorRowDispatch.DrawOne(ctx, EditorIndex.Shared, node, inner);
        }

        // "Turn, at most (default)" + deg -> "Turn, at most (default, deg)"; a name with no brackets -> "Name (deg)"; no unit: the name
        private static string Unit(string name, string unit) => string.IsNullOrEmpty(unit) ? name
            : name.EndsWith(")") ? name.Substring(0, name.Length - 1) + ", " + unit + ")" : name + " (" + unit + ")";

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

        public static float Number(string label, float own, double inherited, string from, float min, float max, float step, string help, float indent = 0f)
        {
            var (shown, isOwn) = Shown(own, inherited);
            float now = shown;
            // - a number field (the row's value column is narrow beside its state): typed, then snapped to the step and kept in the range
            bool reset = Row(label, help, isOwn, N(inherited), from, indent, w =>
                now = EditorGUILayout.FloatField(new GUIContent(label, Tip(isOwn, N(inherited), from)), Mathf.Clamp(shown, min, max), GUILayout.Width(w)));
            string test = TestPick(label);
            if (test == "reset") reset = true;
            else if (test != null) now = float.Parse(test, System.Globalization.CultureInfo.InvariantCulture);
            if (reset) return WorldCell.Empty;
            if (Mathf.Approximately(now, Mathf.Clamp(shown, min, max))) return own;
            if (step > 0) now = min + Mathf.Round((now - min) / step) * step;
            return Mathf.Clamp(now, min, max);
        }

        public static string Choice(string label, string own, string inherited, string from, string[] keys, string[] names, string help, float indent = 0f)
        {
            bool isOwn = WorldCell.IsSet(own) && Array.IndexOf(keys, own) >= 0;
            string shown = isOwn ? own : inherited;
            int i = Array.IndexOf(keys, shown);
            string inheritedName = Array.IndexOf(keys, inherited) >= 0 ? names[Array.IndexOf(keys, inherited)] : from;
            string[] labels = i < 0 ? new[] { "(" + inheritedName + ")" }.Concat(names).ToArray() : names;
            int at = i < 0 ? 0 : i;
            int picked = at;
            bool reset = Row(label, help, isOwn, inheritedName, from, indent, w =>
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
        private static bool Row(string label, string help, bool own, string inherited, string from, float indent, Action<float> control)
        {
            POIEditorToolWindow.DrawEditorRow(out float rowWidth, out _, indent);
            bool reset = false;
            using (new POIEditorToolWindow.FieldLabelWidthCompensationScope(indent))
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
