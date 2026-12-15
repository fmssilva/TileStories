// App > 1.2.12 Media kit (app/media.json) and Places > 3.1.8 The wall's media (media-kit.json): the kit's values and the wall's set
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor
{
    // The media kit's rows (MD-31, 244; the Lab mockup md4_media_kit), in two levels:
    //   - App, 1.2.12 (AppMediaDocument): read-only General rules, Presentations and Who uses; the Gallery, Item page and Animate values.
    //   - Wall, 3.1.8 (MediaKitDocument): the wall's set (records by name, in the author's order) and This wall changes, the same
    //     values, empty = the App tab's.
    // Every value goes through the ONE inherit helper (Inherit, Wall/Editor/WorldRows.cs): empty shows what it inherits, greyed, and
    // where from (MediaKitRule.Where's layers); a set value shows "Own · Reset". The kinds order is a list by name with its own
    // up / down (an inherited order greyed; the first move makes it this level's own). Every edit is made on the record while drawing:
    // one Undo step each.
    public static class MediaKitRows
    {
        public const string AppPrefix = "app.design-system.media-kit.";
        public const string WallPrefix = "places.the-wall.the-wall-s-media.";
        public const string WallChanges = WallPrefix + "changes-";
        public const string SetRow = WallPrefix + "the-wall-s-set";

        private const string AppTab = "the App tab (1.2.12)", Framework = "the framework";

        // A test's press per button label ("Move up: 3D", "Reset: Kinds order", "Add: Ribeira Palace"); asked on any event but Layout and Repaint
        internal static Func<string, bool> PressForTest;

        private enum Level { App, Wall }

        private static AppMediaDocument App(EditorPartContext ctx) => ctx.Record(MediaRegistrations.AppMedia);
        private static MediaKitDocument Kit(EditorPartContext ctx) => ctx.Record(MediaRegistrations.Kit);

        private static MediaKitSettings Doc(EditorPartContext ctx, Level l)
        {
            if (l == Level.App) return Fill(App(ctx));
            var kit = Kit(ctx);
            return Fill(kit.changes ??= new MediaKitSettings());
        }

        // A file written by hand may lack a section: each is made when a row reads it (an empty section writes nothing new)
        private static MediaKitSettings Fill(MediaKitSettings s)
        {
            s.gallery ??= new MediaGallerySettings();
            s.gallery.kinds_order ??= new List<string>();
            s.item ??= new MediaItemSettings();
            s.animate ??= new MediaAnimateSettings();
            return s;
        }

        // ---- the values, at both levels ----

        [EditorRow(AppPrefix + "gallery-subrow")] private static void AppSubrow(EditorPartContext c, EditorIndex.Row r) => Subrow(c, r, Level.App);
        [EditorRow(WallChanges + "gallery-subrow")] private static void WallSubrow(EditorPartContext c, EditorIndex.Row r) => Subrow(c, r, Level.Wall);
        [EditorRow(AppPrefix + "gallery-single-opens")] private static void AppSingle(EditorPartContext c, EditorIndex.Row r) => Single(c, r, Level.App);
        [EditorRow(WallChanges + "gallery-single-opens")] private static void WallSingle(EditorPartContext c, EditorIndex.Row r) => Single(c, r, Level.Wall);
        [EditorRow(AppPrefix + "gallery-kinds-order")] private static void AppKinds(EditorPartContext c, EditorIndex.Row r) => KindsOrder(c, r, Level.App);
        [EditorRow(WallChanges + "gallery-kinds-order")] private static void WallKinds(EditorPartContext c, EditorIndex.Row r) => KindsOrder(c, r, Level.Wall);
        [EditorRow(AppPrefix + "gallery-columns")] private static void AppColumns(EditorPartContext c, EditorIndex.Row r) => Columns(c, r, Level.App);
        [EditorRow(WallChanges + "gallery-columns")] private static void WallColumns(EditorPartContext c, EditorIndex.Row r) => Columns(c, r, Level.Wall);
        [EditorRow(AppPrefix + "gallery-collapse")] private static void AppCollapse(EditorPartContext c, EditorIndex.Row r) => Collapse(c, r, Level.App);
        [EditorRow(WallChanges + "gallery-collapse")] private static void WallCollapse(EditorPartContext c, EditorIndex.Row r) => Collapse(c, r, Level.Wall);
        [EditorRow(AppPrefix + "gallery-filter-bar-look")] private static void AppBarLook(EditorPartContext c, EditorIndex.Row r) => BarLook(c, r, Level.App);
        [EditorRow(WallChanges + "gallery-filter-bar-look")] private static void WallBarLook(EditorPartContext c, EditorIndex.Row r) => BarLook(c, r, Level.Wall);
        [EditorRow(AppPrefix + "gallery-periods-look")] private static void AppPeriodsLook(EditorPartContext c, EditorIndex.Row r) => PeriodsLook(c, r, Level.App);
        [EditorRow(WallChanges + "gallery-periods-look")] private static void WallPeriodsLook(EditorPartContext c, EditorIndex.Row r) => PeriodsLook(c, r, Level.Wall);
        [EditorRow(AppPrefix + "gallery-second-line")] private static void AppSecondLine(EditorPartContext c, EditorIndex.Row r) => SecondLine(c, r, Level.App);
        [EditorRow(WallChanges + "gallery-second-line")] private static void WallSecondLine(EditorPartContext c, EditorIndex.Row r) => SecondLine(c, r, Level.Wall);
        [EditorRow(AppPrefix + "gallery-autoplay")] private static void AppAutoplay(EditorPartContext c, EditorIndex.Row r) => Autoplay(c, r, Level.App);
        [EditorRow(WallChanges + "gallery-autoplay")] private static void WallAutoplay(EditorPartContext c, EditorIndex.Row r) => Autoplay(c, r, Level.Wall);
        [EditorRow(AppPrefix + "gallery-hand-demo")] private static void AppHandDemo(EditorPartContext c, EditorIndex.Row r) => HandDemo(c, r, Level.App);
        [EditorRow(WallChanges + "gallery-hand-demo")] private static void WallHandDemo(EditorPartContext c, EditorIndex.Row r) => HandDemo(c, r, Level.Wall);
        [EditorRow(AppPrefix + "gallery-world-breaks")] private static void AppBreaks(EditorPartContext c, EditorIndex.Row r) => Breakpoints(c, r, Level.App);
        [EditorRow(WallChanges + "gallery-world-breaks")] private static void WallBreaks(EditorPartContext c, EditorIndex.Row r) => Breakpoints(c, r, Level.Wall);
        [EditorRow(AppPrefix + "item-leaving")] private static void AppLeaving(EditorPartContext c, EditorIndex.Row r) => Leaving(c, r, Level.App);
        [EditorRow(WallChanges + "item-leaving")] private static void WallLeaving(EditorPartContext c, EditorIndex.Row r) => Leaving(c, r, Level.Wall);
        [EditorRow(AppPrefix + "item-3d-stage")] private static void AppStage(EditorPartContext c, EditorIndex.Row r) => Stage(c, r, Level.App);
        [EditorRow(WallChanges + "item-3d-stage")] private static void WallStage(EditorPartContext c, EditorIndex.Row r) => Stage(c, r, Level.Wall);
        [EditorRow(AppPrefix + "item-point-label")] private static void AppPointLabel(EditorPartContext c, EditorIndex.Row r) => PointLabel(c, r, Level.App);
        [EditorRow(WallChanges + "item-point-label")] private static void WallPointLabel(EditorPartContext c, EditorIndex.Row r) => PointLabel(c, r, Level.Wall);
        [EditorRow(AppPrefix + "item-full-controls")] private static void AppFullControls(EditorPartContext c, EditorIndex.Row r) => FullControls(c, r, Level.App);
        [EditorRow(WallChanges + "item-full-controls")] private static void WallFullControls(EditorPartContext c, EditorIndex.Row r) => FullControls(c, r, Level.Wall);
        [EditorRow(AppPrefix + "item-captions")] private static void AppCaptions(EditorPartContext c, EditorIndex.Row r) => Captions(c, r, Level.App);
        [EditorRow(AppPrefix + "item-speeds")] private static void AppSpeeds(EditorPartContext c, EditorIndex.Row r) => Speeds(c, r, Level.App);
        [EditorRow(AppPrefix + "animate-plays-first")] private static void AppPlays(EditorPartContext c, EditorIndex.Row r) => PlaysFirst(c, r, Level.App);
        [EditorRow(WallChanges + "animate-plays-first")] private static void WallPlays(EditorPartContext c, EditorIndex.Row r) => PlaysFirst(c, r, Level.Wall);
        [EditorRow(AppPrefix + "animate-scrolls-to-list")] private static void AppScrolls(EditorPartContext c, EditorIndex.Row r) => ScrollsToList(c, r, Level.App);
        [EditorRow(WallChanges + "animate-scrolls-to-list")] private static void WallScrolls(EditorPartContext c, EditorIndex.Row r) => ScrollsToList(c, r, Level.Wall);
        [EditorRow(AppPrefix + "animate-filter")] private static void AppFilter(EditorPartContext c, EditorIndex.Row r) => AnimateFilter(c, r, Level.App);
        [EditorRow(WallChanges + "animate-filter")] private static void WallFilter(EditorPartContext c, EditorIndex.Row r) => AnimateFilter(c, r, Level.Wall);
        [EditorRow(AppPrefix + "animate-view")] private static void AppView(EditorPartContext c, EditorIndex.Row r) => AnimateView(c, r, Level.App);
        [EditorRow(WallChanges + "animate-view")] private static void WallView(EditorPartContext c, EditorIndex.Row r) => AnimateView(c, r, Level.Wall);

        private static void Subrow(EditorPartContext ctx, EditorIndex.Row row, Level l) =>
            Choice(ctx, row, l, "gallery.subrow", s => s.gallery.subrow, (s, v) => s.gallery.subrow = v, r => r.gallery.subrow);

        private static void Single(EditorPartContext ctx, EditorIndex.Row row, Level l) =>
            Choice(ctx, row, l, "gallery.single_opens", s => s.gallery.single_opens, (s, v) => s.gallery.single_opens = v, r => r.gallery.single_opens);

        private static void Collapse(EditorPartContext ctx, EditorIndex.Row row, Level l) =>
            Choice(ctx, row, l, "gallery.collapse", s => s.gallery.collapse, (s, v) => s.gallery.collapse = v, r => r.gallery.collapse);

        private static void BarLook(EditorPartContext ctx, EditorIndex.Row row, Level l) =>
            Choice(ctx, row, l, "gallery.filter_bar_look", s => s.gallery.filter_bar_look, (s, v) => s.gallery.filter_bar_look = v, r => r.gallery.filter_bar_look);

        private static void PeriodsLook(EditorPartContext ctx, EditorIndex.Row row, Level l) =>
            Choice(ctx, row, l, "gallery.periods.look", s => s.gallery.periods.look, (s, v) => s.gallery.periods.look = v, r => r.gallery.periods.look);

        private static void SecondLine(EditorPartContext ctx, EditorIndex.Row row, Level l) =>
            Choice(ctx, row, l, "gallery.periods.inner_open", s => s.gallery.periods.inner_open, (s, v) => s.gallery.periods.inner_open = v,
                r => r.gallery.periods.inner_open);

        private static void Autoplay(EditorPartContext ctx, EditorIndex.Row row, Level l) =>
            Choice(ctx, row, l, "gallery.autoplay", s => s.gallery.autoplay, (s, v) => s.gallery.autoplay = v, r => r.gallery.autoplay);

        private static void HandDemo(EditorPartContext ctx, EditorIndex.Row row, Level l) =>
            Choice(ctx, row, l, "gallery.hand_demo", s => s.gallery.hand_demo, (s, v) => s.gallery.hand_demo = v, r => r.gallery.hand_demo);

        private static void Leaving(EditorPartContext ctx, EditorIndex.Row row, Level l) =>
            Choice(ctx, row, l, "item.leaving", s => s.item.leaving, (s, v) => s.item.leaving = v, r => r.item.leaving);

        private static void Stage(EditorPartContext ctx, EditorIndex.Row row, Level l) =>
            Choice(ctx, row, l, "item.stage_3d", s => s.item.stage_3d, (s, v) => s.item.stage_3d = v, r => r.item.stage_3d);

        private static void PointLabel(EditorPartContext ctx, EditorIndex.Row row, Level l) =>
            Choice(ctx, row, l, "item.point_label", s => s.item.point_label, (s, v) => s.item.point_label = v, r => r.item.point_label);

        private static void Captions(EditorPartContext ctx, EditorIndex.Row row, Level l) =>
            Choice(ctx, row, l, "item.captions", s => s.item.captions, (s, v) => s.item.captions = v, r => r.item.captions);

        private static void Speeds(EditorPartContext ctx, EditorIndex.Row row, Level l) =>
            Choice(ctx, row, l, "item.speeds", s => s.item.speeds, (s, v) => s.item.speeds = v, r => r.item.speeds);

        private static void PlaysFirst(EditorPartContext ctx, EditorIndex.Row row, Level l) =>
            Choice(ctx, row, l, "animate.plays_first", s => s.animate.plays_first, (s, v) => s.animate.plays_first = v, r => r.animate.plays_first);

        private static void ScrollsToList(EditorPartContext ctx, EditorIndex.Row row, Level l) =>
            Choice(ctx, row, l, "animate.scroll_to_list", s => s.animate.scroll_to_list, (s, v) => s.animate.scroll_to_list = v, r => r.animate.scroll_to_list);
        private static void AnimateFilter(EditorPartContext ctx, EditorIndex.Row row, Level l) =>
            Choice(ctx, row, l, "animate.filter", s => s.animate.filter, (s, v) => s.animate.filter = v, r => r.animate.filter);

        private static void AnimateView(EditorPartContext ctx, EditorIndex.Row row, Level l) =>
            Choice(ctx, row, l, "animate.view", s => s.animate.view, (s, v) => s.animate.view = v, r => r.animate.view);

        // What a level inherits: the App tab's own for the wall when it sets the field, else the framework's (MediaKitRule.Resolve
        // with no wall layer); and where it comes from
        private static (MediaKitSettings Value, string From) Inherited(EditorPartContext ctx, Level l, string field)
        {
            var app = App(ctx);
            bool fromApp = l == Level.Wall && MediaKitRule.IsSet(app, field);
            return (MediaKitRule.Resolve(l == Level.Wall ? app : null, null), fromApp ? AppTab : Framework);
        }

        private static void Choice(EditorPartContext ctx, EditorIndex.Row row, Level l, string field, Func<MediaKitSettings, string> get,
            Action<MediaKitSettings, string> set, Func<MediaKitSettings, string> resolved)
        {
            Heading(row, l);
            var doc = Doc(ctx, l);
            var (value, from) = Inherited(ctx, l, field);
            var keys = row.Options.Select(o => o.Key).ToArray();
            var names = row.Options.Select(o => o.Name).ToArray();
            set(doc, Inherit.Choice(Label(row), get(doc) ?? "", resolved(value), from, keys, names, row.Help));
        }

        private static void Columns(EditorPartContext ctx, EditorIndex.Row row, Level l)
        {
            Heading(row, l);
            var doc = Doc(ctx, l);
            var (value, from) = Inherited(ctx, l, "gallery.columns");
            float own = doc.gallery.columns < 0 ? WorldCell.Empty : doc.gallery.columns;
            float now = Inherit.Number(Label(row), own, value.gallery.columns, from, MediaKitDefaults.ColumnsMin, MediaKitDefaults.ColumnsMax, 1f, row.Help);
            doc.gallery.columns = WorldCell.IsSet(now) ? Mathf.RoundToInt(now) : -1;
        }

        // Full screen: the commands' seconds (MD-72), 1-3 in half seconds; empty inherits
        private static void FullControls(EditorPartContext ctx, EditorIndex.Row row, Level l)
        {
            Heading(row, l);
            var doc = Doc(ctx, l);
            var (value, from) = Inherited(ctx, l, "item.full_controls_s");
            float own = doc.item.full_controls_s < 0f ? WorldCell.Empty : doc.item.full_controls_s;
            float now = Inherit.Number(Label(row), own, value.item.full_controls_s, from, MediaKitDefaults.FullControlsMin, MediaKitDefaults.FullControlsMax, 0.5f, row.Help);
            doc.item.full_controls_s = WorldCell.IsSet(now) ? now : -1f;
        }

        // The dock heights (pt) where the grid goes to 4 columns and to the strip (MD-248): two cells of one value (a pair), «Own · Reset» on both.
        // An edit writes the pair [first, second]; the second must be lower than the first, else a notice and nothing is written. One notice
        // per level, shown until the next valid edit or Reset
        internal const string BreaksProblem = "The strip's height must be lower than the 4-column height";
        private const string FirstCell = "Grid to 4 columns below", SecondCell = "Strip below";
        private static readonly string[] BreaksNotice = new string[2];

        internal static string BreaksNoticeOf(bool wall) => BreaksNotice[wall ? 1 : 0];

        internal static void ForgetNotices() => Array.Clear(BreaksNotice, 0, BreaksNotice.Length);

        private static void Breakpoints(EditorPartContext ctx, EditorIndex.Row row, Level l)
        {
            Heading(row, l);
            EditorGUILayout.LabelField(Label(row) + " (pt)", EditorStyles.boldLabel);
            var doc = Doc(ctx, l);
            var (value, from) = Inherited(ctx, l, "gallery.world_breaks");
            bool isOwn = (doc.gallery.world_breaks?.Length ?? 0) == 2;
            float[] shown = isOwn ? doc.gallery.world_breaks : value.gallery.world_breaks;
            var r = row.Range;
            float min = (float)(r?.Min ?? 120), max = (float)(r?.Max ?? 800), step = (float)(r?.Step ?? 10);
            float a = Inherit.Number(FirstCell, isOwn ? shown[0] : WorldCell.Empty, shown[0], from, min, max, step, row.Help);
            float b = Inherit.Number(SecondCell, isOwn ? shown[1] : WorldCell.Empty, shown[1], from, min, max, step, row.Help);
            int slot = l == Level.Wall ? 1 : 0;
            if (isOwn && (!WorldCell.IsSet(a) || !WorldCell.IsSet(b)))
            {
                doc.gallery.world_breaks = new float[0];
                BreaksNotice[slot] = null;
            }
            else if (WorldCell.IsSet(a) || WorldCell.IsSet(b))
            {
                float first = WorldCell.IsSet(a) ? a : shown[0], second = WorldCell.IsSet(b) ? b : shown[1];
                if (!isOwn || first != shown[0] || second != shown[1])
                {
                    bool valid = first > second;
                    BreaksNotice[slot] = valid ? null : BreaksProblem;
                    if (valid) doc.gallery.world_breaks = new[] { first, second };
                }
            }
            if (BreaksNotice[slot] != null) EditorGUILayout.HelpBox(BreaksNotice[slot], MessageType.Warning);
        }

        // The kinds in the gallery's rail, by name, in order: this level's own list, else the inherited one greyed; a move makes it own
        private static void KindsOrder(EditorPartContext ctx, EditorIndex.Row row, Level l)
        {
            Heading(row, l);
            var doc = Doc(ctx, l);
            var (value, from) = Inherited(ctx, l, "gallery.kinds_order");
            var own = doc.gallery.kinds_order;
            bool isOwn = own.Count > 0;
            var shown = isOwn ? own.ToList() : value.gallery.kinds_order.ToList();
            string label = Label(row);

            POIEditorToolWindow.DrawEditorRow(out float rowWidth, out _);
            bool reset = false;
            using (new POIEditorToolWindow.FieldLabelWidthCompensationScope(0f))
            {
                Faint(!isOwn, () => GUILayout.Label(new GUIContent(label, isOwn ? "" : "Inherits from " + from), GUILayout.Width(ValueWidth(rowWidth))));
                if (isOwn) reset = Button("Own · Reset", "Its own order. Reset: inherits from " + from + " again", "Reset: " + label, EditorStyles.miniButton, 84f);
                else Faint(true, () => GUILayout.Label(new GUIContent("inherits", "Inherits from " + from), EditorStyles.miniLabel, GUILayout.Width(84f)));
            }
            if (!string.IsNullOrEmpty(row.Help)) HelpInfoButton.Draw(label, row.Help);
            POIEditorToolWindow.EditorRowEnd();
            if (reset)
            {
                own.Clear();
                return;
            }

            (int At, int By) move = (-1, 0);
            using (new EditorGUI.IndentLevelScope())
                for (int i = 0; i < shown.Count; i++)
                {
                    string name = KindName(row, shown[i]);
                    POIEditorToolWindow.DrawEditorRow(out float lineWidth, out _);
                    Faint(!isOwn, () => GUILayout.Label((i + 1) + ".  " + name, GUILayout.Width(ValueWidth(lineWidth))));
                    using (new EditorGUI.DisabledScope(i == 0))
                        if (Button("Up", "Show " + name + " one earlier", "Move up: " + name, EditorStyles.miniButtonLeft, 42f)) move = (i, -1);
                    using (new EditorGUI.DisabledScope(i == shown.Count - 1))
                        if (Button("Down", "Show " + name + " one later", "Move down: " + name, EditorStyles.miniButtonRight, 42f)) move = (i, 1);
                    POIEditorToolWindow.EditorRowEnd();
                }
            if (move.At < 0) return;
            POIEditorToolWindow.ReorderRow(shown, move.At, move.By);
            own.Clear();
            own.AddRange(shown);
        }

        private static string KindName(EditorIndex.Row row, string kind) => row.Options.FirstOrDefault(o => o.Key == kind)?.Name ?? MediaEditorWords.Kind(kind);

        // 3.1.8's rows are named "Gallery > Columns": the wall's group draws its sub-heading once (Gallery, Item page, Animate) and each
        // row its own short name; 1.2.12's rows sit in their own foldouts and keep their names
        private static void Heading(EditorIndex.Row row, Level l)
        {
            if (l != Level.Wall) return;
            int sub = row.Name.IndexOf('>');
            if (sub < 0) return;
            string heading = row.Name.Substring(0, sub).Trim();
            if (row.Id.EndsWith("gallery-subrow") || row.Id.EndsWith("item-leaving") || row.Id.EndsWith("animate-plays-first"))
                EditorGUILayout.LabelField(heading, EditorStyles.boldLabel);
        }

        private static string Label(EditorIndex.Row row)
        {
            int sub = row.Name.LastIndexOf('>');
            return sub < 0 ? row.Name : row.Name.Substring(sub + 1).Trim();
        }

        // ---- 1.2.12: read only ----

        // The read-only parts are foldouts collapsed to their names, like the value groups beside them
        [EditorRow(AppPrefix + "general-rules")]
        private static void DrawGeneralRules(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!ctx.Foldout(row.Id, row.Name)) return;
            using (new EditorGUI.IndentLevelScope())
            {
                POIEditorToolWindow.DrawReadOnlyField("Pages deep", "At most " + MediaDepthRule.Max + " (Gallery, Item, On the wall, Compose; Animate never stacks)", row.Help);
                POIEditorToolWindow.DrawReadOnlyField("Playback", "One at a time: what just started plays, the others pause");
                POIEditorToolWindow.DrawReadOnlyField("Per place", MediaEditorWords.Ranges());
                POIEditorToolWindow.DrawReadOnlyField("The path", "Every page is on it (1.2.4 Panel bar > The path): \u2039 one page back, \u2715 back to its start");
                POIEditorToolWindow.DrawReadOnlyField("A page that comes back", "As it was left, paused: nothing plays");
            }
        }

        [EditorRow(AppPrefix + "presentations")]
        private static void DrawPresentations(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!ctx.Foldout(row.Id, row.Name)) return;
            using (new EditorGUI.IndentLevelScope())
            {
                POIEditorToolWindow.DrawReadOnlyField("On the sheet", "the card", row.Help);
                POIEditorToolWindow.DrawReadOnlyField("Over the camera", "On tap");
                POIEditorToolWindow.DrawReadOnlyField("In the world", "the World page");
                POIEditorToolWindow.DrawReadOnlyField("Small", "the Mini");
            }
        }

        // ---- 1.2.12 Gestures: the one table of the app, read only, generated from the GestureMap (MD-100, 316, 383) ----

        // One surface's lines for the Editor: the gesture and what it does, by name; a gesture that does nothing there is left out
        public static IReadOnlyList<(string Gesture, string Action)> GestureLines(string surface) =>
            GestureMap.Rows().Where(r => r.Surface == surface && r.Action != GestureMap.None)
                .Select(r => (GestureMap.Name(r.Gesture), GestureMap.Name(r.Action))).ToList();

        [EditorRow(AppPrefix + "gestures")]
        private static void DrawGestures(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!ctx.Foldout(row.Id, row.Name)) return;
            using (new EditorGUI.IndentLevelScope())
                foreach (string surface in GestureMap.Surfaces)
                {
                    if (!ctx.Foldout(row.Id + "." + surface, GestureMap.Name(surface))) continue;
                    using (new EditorGUI.IndentLevelScope())
                        foreach (var (gesture, action) in GestureLines(surface))
                            POIEditorToolWindow.DrawReadOnlyField(gesture, action, surface == GestureMap.Surfaces[0] && gesture == "Swipe" ? row.Help : "");
                }
        }

        // Each client that hands the kit a set, a link to its node; the planned ones read only
        public static readonly (string Name, string Node, bool Planned)[] Clients =
        {
            ("A place's media", "places.a-poi.media", false),
            ("The card", "card.blocks", false),
            ("On tap", "global.on-tap", false),
            ("The guide", "guide.the-tour", false),
            ("The whole wall", "places.the-wall.the-wall-s-media", false),
            ("A zone", "places.a-zone", true),
            ("A route", "exp.routes", true),
        };

        [EditorRow(AppPrefix + "who-uses")]
        private static void DrawWho(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!ctx.Foldout(row.Id, row.Name)) return;
            using (new EditorGUI.IndentLevelScope())
                foreach (var c in Clients)
                {
                    if (c.Planned) POIEditorToolWindow.DrawReadOnlyField(c.Name, "planned (" + EditorIndex.Shared.NumberOf(c.Node) + ")");
                    else if (POIEditorToolWindow.DrawLinkField(c.Name, "Open " + EditorIndex.Shared.NumberOf(c.Node) + " >", c.Node == Clients[0].Node ? row.Help : "")
                        || Pressed("Open: " + c.Name)) ctx.SelectNode(c.Node);
                }
        }

        // ---- 3.1.8: the wall's set ----

        // A record picked in the Add menu (its callback runs outside the window's drawing): added on the next draw, as one edit
        private static string _picked;

        // The wall's set, by name: up, down and remove act on the list (the record stays in 5.1); a record not in it is added by name.
        // The same controls in every state (one button row, never a link that turns into a popup): 3.1.8 draws above the places, and
        // a control more or less the moment a record appears would move every later control's id, so a Details drag in progress
        // (it makes the picture's record) would lose its gesture
        [EditorRow(SetRow)]
        private static void DrawSet(EditorPartContext ctx, EditorIndex.Row row)
        {
            var media = ctx.Documents?.Items(WallRegistrations.Media) ?? new List<MediaRecord>();
            var set = Kit(ctx).set ??= new WallMediaSet();
            set.items ??= new List<string>();
            if (_picked != null)
            {
                if (!set.items.Contains(_picked) && media.Any(m => m != null && m.id == _picked)) set.items.Add(_picked);
                _picked = null;
            }
            POIEditorToolWindow.DrawReadOnlyField(row.Name, set.items.Count == 0 ? "Empty" : set.items.Count + " media", row.Help);
            (int At, int By) move = (-1, 0);
            int remove = -1;
            using (new EditorGUI.IndentLevelScope())
            {
                for (int i = 0; i < set.items.Count; i++)
                {
                    var r = media.FirstOrDefault(x => x != null && x.id == set.items[i]);
                    string name = r == null ? "A record that is gone" : MediaEditorWords.Title(r);
                    POIEditorToolWindow.DrawEditorRow(out float lineWidth, out _);
                    GUILayout.Label((i + 1) + ".  " + name, r == null ? EditorStyles.miniLabel : EditorStyles.label, GUILayout.Width(Mathf.Max(80f, ValueWidth(lineWidth) - 60f)));
                    using (new EditorGUI.DisabledScope(i == 0))
                        if (Button("Up", "Show it one earlier", "Move up: " + name, EditorStyles.miniButtonLeft, 42f)) move = (i, -1);
                    using (new EditorGUI.DisabledScope(i == set.items.Count - 1))
                        if (Button("Down", "Show it one later", "Move down: " + name, EditorStyles.miniButtonMid, 42f)) move = (i, 1);
                    if (Button("Remove", "Take it out of the wall's set (the record stays in " + EditorIndex.Shared.NumberOf("library.all-media") + ")", "Remove: " + name, EditorStyles.miniButtonRight, 60f)) remove = i;
                    POIEditorToolWindow.EditorRowEnd();
                }
                var free = media.Where(m => m != null && !string.IsNullOrEmpty(m.id) && !set.items.Contains(m.id)).ToList();
                bool none = media.Count == 0;
                string text = none ? "No media records yet: they are made in " + EditorIndex.Shared.NumberOf("library.all-media") + " All media >" : free.Count == 0 ? "Every record is in the set" : "+ Add a record...";
                POIEditorToolWindow.DrawEditorRow(out float rowWidth, out _);
                bool open;
                using (new EditorGUI.DisabledScope(!none && free.Count == 0))
                    open = GUILayout.Button(text, none ? EditorStyles.linkLabel : EditorStyles.popup, GUILayout.Width(Mathf.Min(rowWidth, none ? 360f : 320f)));
                var at = GUILayoutUtility.GetLastRect();
                POIEditorToolWindow.EditorRowEnd();
                if (none && (open || Pressed("Open: " + EditorIndex.Shared.NumberOf("library.all-media")))) ctx.SelectNode("library.all-media");
                else if (open)
                {
                    var window = EditorWindow.focusedWindow;
                    var menu = new GenericMenu();
                    foreach (var r in free)
                    {
                        string id = r.id;
                        menu.AddItem(new GUIContent(MediaEditorWords.Title(r)), false, () => { _picked = id; if (window != null) window.Repaint(); });
                    }
                    menu.DropDown(at);
                }
                for (int i = 0; i < free.Count; i++)
                    if (Pressed("Add: " + MediaEditorWords.Title(free[i]))) { set.items.Add(free[i].id); break; }
            }
            if (remove >= 0) set.items.RemoveAt(remove);
            else if (move.At >= 0) POIEditorToolWindow.ReorderRow(set.items, move.At, move.By);
        }

        // ---- the kit's own small controls ----

        private static bool Button(string text, string tip, string testLabel, GUIStyle style, float width) =>
            GUILayout.Button(new GUIContent(text, tip), style, GUILayout.Width(width)) | (GUI.enabled && Pressed(testLabel));

        // The value column beside the 84 pt state column and the (i): the width Inherit's rows give their control
        private static float ValueWidth(float rowWidth) => Mathf.Max(80f, rowWidth - 36f - 84f);

        private static void Faint(bool faint, Action draw)
        {
            var c = GUI.color;
            if (faint) GUI.color = new Color(c.r, c.g, c.b, c.a * 0.55f);
            draw();
            GUI.color = c;
        }

        internal static bool Pressed(string label)
        {
            var e = Event.current;
            return PressForTest != null && e != null && e.type != EventType.Layout && e.type != EventType.Repaint && PressForTest(label);
        }
    }
}
