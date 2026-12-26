// In the world rows: 1.2.8 (App), 2.5 (this wall), each client's cell.
// U-WC2-DEPTH: World layers (read only, WorldStackRule.Layers, its ▶ Layers: head-on, 45°, pushed back) and Classes › Marker › In front of the wall. U-WC2-8c: Placing hints › After it snaps (Follow / Stay, its ▶ lays, turns away and back) and Lets go under / Comes back at. U-WC2-8f: At once › Overlap · Overlap at most, the At once ▶ (WorldStatesDemo.AtOnce, one case a press); U-WC2-8f2: Layers apart (step_cm) · Smallest on screen · At most. U-WORLD-LAYERS-1: World layers lists the typed rows (WorldLayerId) with what hides each, the lost wall and who gives way; Classes › Wall panel › In front of the wall (WorldClassResolver.PanelCmOf, empty 10 cm). U-WC2-SELECT-1: At once › Which stay (read only, WorldKeepRule.Line) and its ▶ Who stays (WorldStatesDemo.KeepCases, one case a press). U-MD10: The item page in the world, its ▶ steps ItemPageWorldDemo. U-MD11: The gallery on the wall, its ▶ steps GalleryWorldDemo. U-CL-WALL-WORLD: On tap in the world, its ▶ steps OnTapWorldDemo. U-CL-GUIDE-WORLD: Azu in the world, its ▶ steps AzuWorldDemo. U-MD-3D-WORLD: 3D in the world, its ▶ steps Object3DWorldDemo; Who uses it links the 3D object to 5.2 › In the world.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor
{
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

        private static void Squeeze(EditorPartContext ctx, EditorIndex.Row row, Level l)
        {
            EditorGUILayout.LabelField("Guiding to the place", EditorStyles.boldLabel);
            RuleNumber(ctx, row, l, w => w.guide_squeeze_m, (w, v) => w.guide_squeeze_m = v, WorldClassResolver.DefaultSqueezeM, Code);
        }

        private static void Burst(EditorPartContext ctx, EditorIndex.Row row, Level l) => RuleNumber(ctx, row, l, w => w.guide_burst_m, (w, v) => w.guide_burst_m = v,
            WorldClassResolver.DefaultBurstM, Code);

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

        public const string LayersRow = AppPrefix + "world-layers";
        public const string LayersWords = "▶ Layers on the Game view";
        public static readonly string[] LayerSteps = { "head-on", "at 45°", "the newest pushed back to 3 cm" };
        internal static Func<int, bool> LayersForTest;
        internal static int LayersStep;

        [EditorRow(LayersRow)]
        private static void DrawLayers(EditorPartContext ctx, EditorIndex.Row row)
        {
            EditorRowDrawers.Passive(row, "Front to back; by screen, a band, or the distance from the wall");
            bool playing = PlayingForTest?.Invoke() ?? Application.isPlaying;
            bool go;
            using (new EditorGUI.DisabledScope(!playing))
                go = EditorRowDrawers.Press(row, playing ? LayersWords + " (" + LayerSteps[LayersStep] + ")" : PlayFirst);
            if (go && playing)
            {
                if (LayersForTest != null) LayersForTest(LayersStep);
                else if (LayersStep < WorldStatesDemo.LayerViews.Length) WorldStatesDemo.Layers(UnityEngine.Object.FindFirstObjectByType<WallSession>(), WorldStatesDemo.LayerViews[LayersStep]);
                else WorldStatesDemo.PushBack(WorldStatesDemo.PushedBack);
                LayersStep = (LayersStep + 1) % LayerSteps.Length;
            }
            using (new EditorGUI.IndentLevelScope())
                foreach (var l in WorldStackRule.Layers)
                    POIEditorToolWindow.DrawReadOnlyField(l.Name, LayerLine(l));
        }

        public static string LayerLine(WorldLayerRow l) =>
            ByName(l.By) + (l.Reserved ? " (reserved)" : "") + " · " + l.Draws + " · " + l.Who + (string.IsNullOrEmpty(l.Row) ? "" : " · its row: " + l.Row)
            + (string.IsNullOrEmpty(l.Setting) ? "" : " · hidden by: " + l.Setting) + (string.IsNullOrEmpty(l.LostWall) ? "" : " · lost wall: " + l.LostWall)
            + (string.IsNullOrEmpty(l.GivesWay) ? "" : " · gives way: " + l.GivesWay);

        private static string ByName(LayerBy by) => by switch
        {
            LayerBy.Screen => "screen", LayerBy.Band => "band", LayerBy.Depth => "depth", LayerBy.Surface => "surface band", _ => "depth buffer",
        };

        public const string StatesRow = AppPrefix + "place-states", AtOnceRow = AppPrefix + "at-once";
        public const string PlayWords = "▶ Next state on the Game view", PlayFirst = "▶ Press Play first: the stage runs on the wall";

        internal static Func<bool> PlayingForTest;
        internal static Func<PlaceState> PlayForTest;

        [EditorRow(StatesRow)]
        private static void DrawStates(EditorPartContext ctx, EditorIndex.Row row)
        {
            bool playing = PlayingForTest?.Invoke() ?? Application.isPlaying;
            bool go;
            using (new EditorGUI.DisabledScope(!playing))
                go = EditorRowDrawers.Press(row, playing ? PlayWords : PlayFirst);
            if (go && playing)
            {
                if (PlayForTest != null) PlayForTest();
                else WorldStatesDemo.Next(UnityEngine.Object.FindFirstObjectByType<WallSession>());
            }
            var shown = Application.isPlaying ? WorldStatesDemo.ShownOn(UnityEngine.Object.FindFirstObjectByType<WallSession>()) : (PlaceState?)null;
            using (new EditorGUI.IndentLevelScope())
                foreach (var st in PlaceGroupRule.States)
                    POIEditorToolWindow.DrawReadOnlyField(PlaceGroupRule.Name(st) + (st == shown ? "  (shown)" : ""), StateLine(st));
        }

        public static string StateLine(PlaceState s)
        {
            var v = PlaceGroupRule.Of(s);
            return string.Join(" · ", PlaceGroupRule.Children.Zip(PlaceGroupRule.Row(v), (c, x) => c + " " + PlaceGroupRule.Name(x))) + (v.Inert ? " · the wall inert" : "");
        }

        public static string AtOnce() => string.Join(" · ", WorldBudgetRule.Verbs.Select(v => v + " " + WorldBudgetRule.Cap(v))) + " (Snap: besides the pinned one); one more sends back the first in Which stay, and so does no room even at Overlap at most";

        public const string AtOnceWords = "▶ Several pieces on the Game view";
        internal static Func<int, bool> AtOnceForTest;
        private static int _atOnceStep;

        [EditorRow(AtOnceRow)]
        private static void DrawAtOnce(EditorPartContext ctx, EditorIndex.Row row)
        {
            EditorGUILayout.LabelField("At once", EditorStyles.boldLabel);
            EditorRowDrawers.Passive(row, AtOnce());
            bool playing = PlayingForTest?.Invoke() ?? Application.isPlaying;
            bool go;
            using (new EditorGUI.DisabledScope(!playing))
                go = EditorRowDrawers.Press(row, playing ? AtOnceWords + " (" + WorldStatesDemo.AtOnceCases[_atOnceStep].Name + ")" : PlayFirst);
            if (!go || !playing) return;
            if (AtOnceForTest != null) AtOnceForTest(_atOnceStep);
            else WorldStatesDemo.AtOnce(UnityEngine.Object.FindFirstObjectByType<WallSession>(), WorldStatesDemo.AtOnceCases[_atOnceStep]);
            _atOnceStep = (_atOnceStep + 1) % WorldStatesDemo.AtOnceCases.Length;
        }

        public const string WhichStayRow = AppPrefix + "which-stay", WhoStaysWords = "▶ Who stays";
        internal static Func<int, bool> WhoStaysForTest;
        private static int _keepStep;

        [EditorRow(WhichStayRow)]
        private static void DrawWhichStay(EditorPartContext ctx, EditorIndex.Row row)
        {
            EditorRowDrawers.Passive(row, WorldKeepRule.Line);
            bool playing = PlayingForTest?.Invoke() ?? Application.isPlaying;
            bool go;
            using (new EditorGUI.DisabledScope(!playing))
                go = EditorRowDrawers.Press(row, playing ? WhoStaysWords + " (" + WorldStatesDemo.KeepCases[_keepStep].Name + ")" : PlayFirst);
            if (!go || !playing) return;
            if (WhoStaysForTest != null) WhoStaysForTest(_keepStep);
            else WorldStatesDemo.AtOnce(UnityEngine.Object.FindFirstObjectByType<WallSession>(), WorldStatesDemo.KeepCases[_keepStep]);
            _keepStep = (_keepStep + 1) % WorldStatesDemo.KeepCases.Length;
        }

        public const string AppArrangeRow = AppPrefix + "arrange-overlap", WallArrangeRow = WallPrefix + "arrange-overlap",
            AppStepRow = AppPrefix + "arrange-step", WallStepRow = WallPrefix + "arrange-step",
            AppMinRow = AppPrefix + "arrange-min", WallMinRow = WallPrefix + "arrange-min", AppAtMostRow = AppPrefix + "arrange-at-most", WallAtMostRow = WallPrefix + "arrange-at-most";
        public const string OverlapLabel = "Overlap (%)", OverlapMaxLabel = "Overlap at most (%)", StepLabel = "Layers apart (cm)", MinLabel = "Smallest on screen (cm)", AtMostLabel = "At most";
        public const string BadOverlap = "Overlap at most must not be under Overlap, nor over 90 %: the framework's 10 % / 50 % apply.";

        [EditorRow(AppArrangeRow)] private static void AppArrange(EditorPartContext ctx, EditorIndex.Row row) => Arrange(ctx, row, Level.App);
        [EditorRow(WallArrangeRow)] private static void WallArrange(EditorPartContext ctx, EditorIndex.Row row) => Arrange(ctx, row, Level.Wall);
        [EditorRow(AppStepRow)] private static void AppStep(EditorPartContext ctx, EditorIndex.Row row) => ArrangeStep(ctx, row, Level.App);
        [EditorRow(WallStepRow)] private static void WallStep(EditorPartContext ctx, EditorIndex.Row row) => ArrangeStep(ctx, row, Level.Wall);
        [EditorRow(AppMinRow)] private static void AppMin(EditorPartContext ctx, EditorIndex.Row row) => ArrangeMin(ctx, row, Level.App);
        [EditorRow(WallMinRow)] private static void WallMin(EditorPartContext ctx, EditorIndex.Row row) => ArrangeMin(ctx, row, Level.Wall);
        [EditorRow(AppAtMostRow)] private static void AppAtMost(EditorPartContext ctx, EditorIndex.Row row) => ArrangeAtMost(ctx, row, Level.App);
        [EditorRow(WallAtMostRow)] private static void WallAtMost(EditorPartContext ctx, EditorIndex.Row row) => ArrangeAtMost(ctx, row, Level.Wall);

        private static void Arrange(EditorPartContext ctx, EditorIndex.Row row, Level l)
        {
            if (l == Level.Wall) EditorGUILayout.LabelField("At once", EditorStyles.boldLabel);
            var doc = Doc(ctx, l);
            var app = App(ctx);
            doc.arrange ??= new WorldArrange();
            app.arrange ??= new WorldArrange();
            float Pct(float v) => WorldCell.IsSet(v) ? Mathf.Round(v * 100f) : WorldCell.Empty;
            var r = row.Range;
            float Share(string label, float own, float appV, double code)
            {
                bool fromApp = l == Level.Wall && WorldCell.IsSet(appV);
                float o = Pct(own);
                float got = Inherit.Number(label, o, (fromApp ? appV : code) * 100.0, fromApp ? AppTab : Code, (float)(r?.Min ?? 0), (float)(r?.Max ?? 80), (float)(r?.Step ?? 5), row.Help);
                return got == o ? own : WorldCell.IsSet(got) ? got / 100f : WorldCell.Empty;
            }
            doc.arrange.overlap = Share(OverlapLabel, doc.arrange.overlap, app.arrange.overlap, ArrangeShares.OverlapDefault);
            doc.arrange.overlap_max = Share(OverlapMaxLabel, doc.arrange.overlap_max, app.arrange.overlap_max, ArrangeShares.MaxDefault);
            if (WarnsOverlap(l == Level.App ? null : Wall(ctx), app)) EditorGUILayout.HelpBox(BadOverlap, MessageType.Warning);
        }

        private static void ArrangeStep(EditorPartContext ctx, EditorIndex.Row row, Level l) =>
            ArrangeCell(ctx, row, l, StepLabel, a => a.step_cm, (a, v) => a.step_cm = v, ArrangeShares.LayerCmDefault, 0, (float)ArrangeShares.LayerCmCap, 1);

        private static void ArrangeMin(EditorPartContext ctx, EditorIndex.Row row, Level l) =>
            ArrangeCell(ctx, row, l, MinLabel, a => a.min_cm, (a, v) => a.min_cm = v, ArrangeShares.MinCmDefault, 1, (float)ArrangeShares.MinCmCap, 0.5f);

        private static void ArrangeAtMost(EditorPartContext ctx, EditorIndex.Row row, Level l) =>
            ArrangeCell(ctx, row, l, AtMostLabel, a => a.at_most, (a, v) => a.at_most = WorldCell.IsSet(v) ? Mathf.Round(v) : v, ArrangeShares.AtMostDefault, 1, ArrangeShares.AtMostCap, 1);

        private static void ArrangeCell(EditorPartContext ctx, EditorIndex.Row row, Level l, string label, Func<WorldArrange, float> get, Action<WorldArrange, float> set,
            double code, float min, float max, float step)
        {
            var doc = Doc(ctx, l);
            var app = App(ctx);
            doc.arrange ??= new WorldArrange();
            app.arrange ??= new WorldArrange();
            bool fromApp = l == Level.Wall && WorldCell.IsSet(get(app.arrange));
            var r = row.Range;
            float own = get(doc.arrange);
            float got = Inherit.Number(label, own, fromApp ? get(app.arrange) : code, fromApp ? AppTab : Code,
                (float)(r?.Min ?? min), (float)(r?.Max ?? max), (float)(r?.Step ?? step), row.Help);
            if (got != own) set(doc.arrange, got);
        }

        public static bool WarnsOverlap(WorldDocument w, WorldDocument app)
        {
            double Of(Func<WorldArrange, float> f, double code)
            {
                if (w?.arrange != null && WorldCell.IsSet(f(w.arrange))) return f(w.arrange);
                return app?.arrange != null && WorldCell.IsSet(f(app.arrange)) ? f(app.arrange) : code;
            }
            return !new ArrangeShares(Of(a => a.overlap, ArrangeShares.OverlapDefault), Of(a => a.overlap_max, ArrangeShares.MaxDefault), ArrangeShares.LayerCmDefault).Valid;
        }

        public const string AppSnapRow = AppPrefix + "placing-snap", WallSnapRow = WallPrefix + "placing-snap", SequenceRow = AppPrefix + "placing-sequence",
            AgainRow = AppPrefix + "placing-again";
        public const string LayWords = "▶ Lay a piece on the Game view";

        internal static Func<WorldPiece> LayForTest;

        [EditorRow(AppSnapRow)] private static void AppSnap(EditorPartContext ctx, EditorIndex.Row row) => Snap(ctx, row, Level.App);
        [EditorRow(WallSnapRow)] private static void WallSnap(EditorPartContext ctx, EditorIndex.Row row) => Snap(ctx, row, Level.Wall);

        private static void Snap(EditorPartContext ctx, EditorIndex.Row row, Level l)
        {
            EditorGUILayout.LabelField("Placing hints", EditorStyles.boldLabel);
            var doc = Doc(ctx, l);
            var app = App(ctx);
            doc.placing ??= new WorldPlacing();
            app.placing ??= new WorldPlacing();
            bool fromApp = l == Level.Wall && WorldCell.IsSet(app.placing.snap_overlap);
            float own = WorldCell.IsSet(doc.placing.snap_overlap) ? Mathf.Round(doc.placing.snap_overlap * 100f) : WorldCell.Empty;
            var r = row.Range;
            float got = Inherit.Number("Snap from (overlap, %)", own, (fromApp ? app.placing.snap_overlap : PlacingAids.VisitOverlap) * 100.0, fromApp ? AppTab : Code,
                (float)(r?.Min ?? 5), (float)(r?.Max ?? 95), (float)(r?.Step ?? 5), row.Help);
            if (got != own) doc.placing.snap_overlap = WorldCell.IsSet(got) ? got / 100f : WorldCell.Empty;
        }

        public const string AppHoldRow = AppPrefix + "placing-hold", WallHoldRow = WallPrefix + "placing-hold", AppSharesRow = AppPrefix + "placing-shares", WallSharesRow = WallPrefix + "placing-shares";
        public static readonly string[] HoldKeys = { WorldClassResolver.Follow, WorldClassResolver.Stay }, HoldNames = { "Follows the visitor", "Stays on the wall" };
        public const string HoldLabel = "After it snaps", KeepLabel = "Lets go under (%)", BackLabel = "Comes back at (%)";
        public static readonly string[] HoldWords = { "▶ Lay and snap on the Game view", "▶ Turn away on the Game view", "▶ Turn back on the Game view" };
        public const string BadPair = "Comes back at must be above Lets go under: the framework's 50 % / 60 % apply.";

        internal static Action<int> HoldForTest;
        private static int _holdStep;
        public static int HoldStep => _holdStep;

        [EditorRow(AppHoldRow)] private static void AppHold(EditorPartContext ctx, EditorIndex.Row row) => Hold(ctx, row, Level.App);
        [EditorRow(WallHoldRow)] private static void WallHold(EditorPartContext ctx, EditorIndex.Row row) => Hold(ctx, row, Level.Wall);
        [EditorRow(AppSharesRow)] private static void AppShares(EditorPartContext ctx, EditorIndex.Row row) => Shares(ctx, row, Level.App);
        [EditorRow(WallSharesRow)] private static void WallShares(EditorPartContext ctx, EditorIndex.Row row) => Shares(ctx, row, Level.Wall);

        private static void Hold(EditorPartContext ctx, EditorIndex.Row row, Level l)
        {
            var doc = Doc(ctx, l);
            var app = App(ctx);
            doc.placing ??= new WorldPlacing();
            app.placing ??= new WorldPlacing();
            bool fromApp = l == Level.Wall && WorldCell.IsSet(app.placing.hold);
            doc.placing.hold = Inherit.Choice(HoldLabel, doc.placing.hold, fromApp ? app.placing.hold : WorldClassResolver.Follow, fromApp ? AppTab : Code, HoldKeys, HoldNames, row.Help);
            if (l != Level.App) return;
            bool playing = PlayingForTest?.Invoke() ?? Application.isPlaying;
            if (!playing) _holdStep = 0;
            bool go;
            using (new EditorGUI.DisabledScope(!playing))
                go = EditorRowDrawers.Press(row, playing ? HoldWords[_holdStep] : PlayFirst);
            if (!go || !playing) return;
            if (HoldForTest != null) HoldForTest(_holdStep);
            else
            {
                var wall = UnityEngine.Object.FindFirstObjectByType<WallSession>();
                if (_holdStep == 0) WorldStatesDemo.Hold(wall, WorldClassResolver.HoldOf(Wall(ctx), app));
                else WorldStatesDemo.TurnAway(wall, _holdStep == 1);
            }
            _holdStep = _holdStep == 1 ? 2 : 1;
        }

        private static void Shares(EditorPartContext ctx, EditorIndex.Row row, Level l)
        {
            var doc = Doc(ctx, l);
            var app = App(ctx);
            doc.placing ??= new WorldPlacing();
            app.placing ??= new WorldPlacing();
            float Pct(float v) => WorldCell.IsSet(v) ? Mathf.Round(v * 100f) : WorldCell.Empty;
            var r = row.Range;
            float Share(string label, float own, float appV, double code)
            {
                bool fromApp = l == Level.Wall && WorldCell.IsSet(appV);
                float o = Pct(own);
                float got = Inherit.Number(label, o, (fromApp ? appV : code) * 100.0, fromApp ? AppTab : Code, (float)(r?.Min ?? 20), (float)(r?.Max ?? 95), (float)(r?.Step ?? 5), row.Help);
                return got == o ? own : WorldCell.IsSet(got) ? got / 100f : WorldCell.Empty;
            }
            doc.placing.keep_share = Share(KeepLabel, doc.placing.keep_share, app.placing.keep_share, SnapAidRule.KeepDefault);
            doc.placing.back_share = Share(BackLabel, doc.placing.back_share, app.placing.back_share, SnapAidRule.BackDefault);
            if (WarnsPair(l == Level.App ? null : Wall(ctx), app)) EditorGUILayout.HelpBox(BadPair, MessageType.Warning);
        }

        public static bool WarnsPair(WorldDocument w, WorldDocument app)
        {
            double k = w != null && WorldCell.IsSet(w.placing?.keep_share ?? WorldCell.Empty) ? w.placing.keep_share : WorldCell.IsSet(app?.placing?.keep_share ?? WorldCell.Empty) ? app.placing.keep_share : SnapAidRule.KeepDefault;
            double b = w != null && WorldCell.IsSet(w.placing?.back_share ?? WorldCell.Empty) ? w.placing.back_share : WorldCell.IsSet(app?.placing?.back_share ?? WorldCell.Empty) ? app.placing.back_share : SnapAidRule.BackDefault;
            return !(k > 0 && b > k && b <= 1);
        }

        public static string Sequence() => "leaves the dock › flies to its spot, or rests at the side nearest it with the phone chevron › outline and arrow while carried › snaps at the overlap › corners, sound, vibration, celebration › Follows: turned away it waits at the edge, back in view it flies home (soft); Stays: it stays on the wall";

        [EditorRow(SequenceRow)]
        private static void DrawSequence(EditorPartContext ctx, EditorIndex.Row row)
        {
            bool playing = PlayingForTest?.Invoke() ?? Application.isPlaying;
            bool go;
            using (new EditorGUI.DisabledScope(!playing))
                go = EditorRowDrawers.Press(row, playing ? LayWords : PlayFirst);
            if (go && playing)
            {
                if (LayForTest != null) LayForTest();
                else WorldStatesDemo.Placing(UnityEngine.Object.FindFirstObjectByType<WallSession>());
            }
            using (new EditorGUI.IndentLevelScope())
                POIEditorToolWindow.DrawReadOnlyField("The sequence", Sequence());
        }

        public static string Again() => SnapAidRule.Party(1, SnapCause.Placed).ToString();

        [EditorRow(AgainRow)]
        private static void DrawAgain(EditorPartContext ctx, EditorIndex.Row row) => EditorRowDrawers.Passive(row, Again());

        public const string AppFadeRow = AppPrefix + "off-wall-fade-after", WallFadeRow = WallPrefix + "off-wall-fade-after",
            AppAskRow = AppPrefix + "off-wall-ask-after", WallAskRow = WallPrefix + "off-wall-ask-after",
            AppFoundRow = AppPrefix + "off-wall-found-for", WallFoundRow = WallPrefix + "off-wall-found-for",
            AppPlanRow = AppPrefix + "off-wall-plan-after", WallPlanRow = WallPrefix + "off-wall-plan-after",
            OffWallRow = AppPrefix + "off-wall-what", OffWallWordsRow = AppPrefix + "off-wall-words";
        public static readonly string[] OffWallKeys = { "off_wall_title", "off_wall_line", "off_wall_continue", "off_wall_screen", "off_wall_point", "ar_found", "ar_found_ok", "plan_metre" };

        internal static Func<bool> OffWallForTest;

        [EditorRow(AppFadeRow)] private static void AppFade(EditorPartContext ctx, EditorIndex.Row row) => OffWallNumber(ctx, row, Level.App, w => w.fade_after_s, (w, v) => w.fade_after_s = v, WallViewRule.FadeAfterS, true);
        [EditorRow(WallFadeRow)] private static void WallFade(EditorPartContext ctx, EditorIndex.Row row) => OffWallNumber(ctx, row, Level.Wall, w => w.fade_after_s, (w, v) => w.fade_after_s = v, WallViewRule.FadeAfterS, true);
        [EditorRow(AppAskRow)] private static void AppAsk(EditorPartContext ctx, EditorIndex.Row row) => OffWallNumber(ctx, row, Level.App, w => w.ask_after_s, (w, v) => w.ask_after_s = v, WallViewRule.AskAfterS, false);
        [EditorRow(WallAskRow)] private static void WallAsk(EditorPartContext ctx, EditorIndex.Row row) => OffWallNumber(ctx, row, Level.Wall, w => w.ask_after_s, (w, v) => w.ask_after_s = v, WallViewRule.AskAfterS, false);
        [EditorRow(AppFoundRow)] private static void AppFound(EditorPartContext ctx, EditorIndex.Row row) => OffWallNumber(ctx, row, Level.App, w => w.found_s, (w, v) => w.found_s = v, WallViewRule.FoundForS, false);
        [EditorRow(WallFoundRow)] private static void WallFound(EditorPartContext ctx, EditorIndex.Row row) => OffWallNumber(ctx, row, Level.Wall, w => w.found_s, (w, v) => w.found_s = v, WallViewRule.FoundForS, false);
        [EditorRow(AppPlanRow)] private static void AppPlan(EditorPartContext ctx, EditorIndex.Row row) => OffWallNumber(ctx, row, Level.App, w => w.plan_after_s, (w, v) => w.plan_after_s = v, WallViewRule.PlanAfterS, false);
        [EditorRow(WallPlanRow)] private static void WallPlan(EditorPartContext ctx, EditorIndex.Row row) => OffWallNumber(ctx, row, Level.Wall, w => w.plan_after_s, (w, v) => w.plan_after_s = v, WallViewRule.PlanAfterS, false);

        private static void OffWallNumber(EditorPartContext ctx, EditorIndex.Row row, Level l, Func<WorldOffWall, float> get, Action<WorldOffWall, float> set, double code, bool head)
        {
            if (head) EditorGUILayout.LabelField("Off the wall", EditorStyles.boldLabel);
            Doc(ctx, l).off_wall ??= new WorldOffWall();
            App(ctx).off_wall ??= new WorldOffWall();
            RuleNumber(ctx, row, l, w => get(w.off_wall ??= new WorldOffWall()), (w, v) => set(w.off_wall ??= new WorldOffWall(), v), code, Code);
        }

        public static string OffWall() => "looking away fades nothing; the whole wall out of the free area for Wall plan after: the wall plan top right (Visitor settings › Wall plan) · a real loss: nothing for Fades after, then the wall's content fades (the page stays, the active piece freezes on the glass) · "
            + "asks once per place after Asks after · waits for the guide · never jumps · found again after a fade: the corners open, a light buzz, the green notice for Found notice for, the pieces fly back with no party · start-up is never a loss";

        public static string PlayOf(WorldStatesDemo.OffWallStage stage) => "▶ " + stage + " on the Game view";

        [EditorRow(OffWallRow)]
        private static void DrawOffWall(EditorPartContext ctx, EditorIndex.Row row)
        {
            bool playing = PlayingForTest?.Invoke() ?? Application.isPlaying;
            var wall = playing && OffWallForTest == null ? UnityEngine.Object.FindFirstObjectByType<WallSession>() : null;
            bool go;
            using (new EditorGUI.DisabledScope(!playing))
                go = EditorRowDrawers.Press(row, !playing ? PlayFirst : PlayOf(WorldStatesDemo.OffWallNext));
            if (go && playing)
            {
                if (OffWallForTest != null) OffWallForTest();
                else WorldStatesDemo.OffWall(wall);
            }
            using (new EditorGUI.IndentLevelScope())
                POIEditorToolWindow.DrawReadOnlyField("What happens", OffWall());
        }

        public static string Words(string key) => AppWords.Get(key);

        [EditorRow(OffWallWordsRow)]
        private static void DrawOffWallWords(EditorPartContext ctx, EditorIndex.Row row)
        {
            EditorRowDrawers.Passive(row, Words(OffWallKeys[0]) + " · " + Words(OffWallKeys[1]));
            using (new EditorGUI.IndentLevelScope())
            {
                POIEditorToolWindow.DrawReadOnlyField("Buttons", Words(OffWallKeys[2]) + " · " + Words(OffWallKeys[3]));
                POIEditorToolWindow.DrawReadOnlyField("After Continue", Words(OffWallKeys[4]));
                POIEditorToolWindow.DrawReadOnlyField("Found", Words(OffWallKeys[5]) + " · " + Words(OffWallKeys[6]));
                POIEditorToolWindow.DrawReadOnlyField("Wall plan scale", Words(OffWallKeys[7]));
            }
        }

        public static readonly string[] FlyKeys = { "fly-switch", "fly-item", "fly-print" };
        public static readonly string[] FlyNames = { "Switch (ms)", "Item to item (ms)", "Printer (ms)" };
        public const string FlightRow = AppPrefix + "fly-what", PrintWords = "▶ Print on the Game view";

        internal static Func<bool> PrintForTest;

        public static string AppFlyRow(FlyKind k) => AppPrefix + FlyKeys[(int)k];
        public static string WallFlyRow(FlyKind k) => WallPrefix + FlyKeys[(int)k];

        [EditorRow(AppPrefix + "fly-switch")] private static void AppFlySwitch(EditorPartContext c, EditorIndex.Row r) => Fly(c, r, Level.App, FlyKind.Switch);
        [EditorRow(AppPrefix + "fly-item")] private static void AppFlyItem(EditorPartContext c, EditorIndex.Row r) => Fly(c, r, Level.App, FlyKind.Item);
        [EditorRow(AppPrefix + "fly-print")] private static void AppFlyPrint(EditorPartContext c, EditorIndex.Row r) => Fly(c, r, Level.App, FlyKind.Print);
        [EditorRow(WallPrefix + "fly-switch")] private static void WallFlySwitch(EditorPartContext c, EditorIndex.Row r) => Fly(c, r, Level.Wall, FlyKind.Switch);
        [EditorRow(WallPrefix + "fly-item")] private static void WallFlyItem(EditorPartContext c, EditorIndex.Row r) => Fly(c, r, Level.Wall, FlyKind.Item);
        [EditorRow(WallPrefix + "fly-print")] private static void WallFlyPrint(EditorPartContext c, EditorIndex.Row r) => Fly(c, r, Level.Wall, FlyKind.Print);

        private static float FlyMs(WorldDocument w, FlyKind k)
        {
            var f = w.fly ??= new WorldFly();
            return k == FlyKind.Item ? f.item_ms : k == FlyKind.Print ? f.print_ms : f.switch_ms;
        }

        private static void SetFlyMs(WorldDocument w, FlyKind k, float v)
        {
            var f = w.fly ??= new WorldFly();
            if (k == FlyKind.Item) f.item_ms = v;
            else if (k == FlyKind.Print) f.print_ms = v;
            else f.switch_ms = v;
        }

        private static void Fly(EditorPartContext ctx, EditorIndex.Row row, Level l, FlyKind k)
        {
            if (k == FlyKind.Switch) EditorGUILayout.LabelField("Flight", EditorStyles.boldLabel);
            var doc = Doc(ctx, l);
            var app = App(ctx);
            bool fromApp = l == Level.Wall && WorldCell.IsSet(FlyMs(app, k));
            var r = row.Range;
            SetFlyMs(doc, k, Inherit.Number(FlyNames[(int)k], FlyMs(doc, k), fromApp ? FlyMs(app, k) : Math.Round(WorldFlyRule.Seconds(k) * 1000), fromApp ? AppTab : "the theme's " + WorldFlyRule.Token(k),
                (float)(r?.Min ?? 0), (float)(r?.Max ?? 1000), (float)(r?.Step ?? 50), row.Help));
        }

        public static string Flight() => "a trail behind every flight · Reduce motion: it appears in place · at most " + WorldBudgetRule.Cap(WorldVerb.Float)
            + " floating at once, the oldest goes back · scrolling back returns a printed picture · a tap on a printed picture opens its item page on it, the others step back until ‹ · Back and leaving the page fly every laid piece back to its dock";

        [EditorRow(FlightRow)]
        private static void DrawFlight(EditorPartContext ctx, EditorIndex.Row row)
        {
            bool playing = PlayingForTest?.Invoke() ?? Application.isPlaying;
            bool go;
            using (new EditorGUI.DisabledScope(!playing))
                go = EditorRowDrawers.Press(row, playing ? PrintWords : PlayFirst);
            if (go && playing)
            {
                if (PrintForTest != null) PrintForTest();
                else WorldStatesDemo.Print(UnityEngine.Object.FindFirstObjectByType<WallSession>());
            }
            using (new EditorGUI.IndentLevelScope())
                POIEditorToolWindow.DrawReadOnlyField("What happens", Flight());
        }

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
                var under = l == Level.App ? null : App(ctx);
                var rules = l == Level.App ? null : RulesOnly(Wall(ctx));
                Cell(cls, cell, rules, under, l == Level.App ? (Func<Func<WorldCell, bool>, string>)(_ => Code) : f => f(under.classes.Of(cls)) ? AppTab : Code, withHide: true);
            }
        }

        private static WorldDocument RulesOnly(WorldDocument w) => new WorldDocument
        {
            band_margin = w.band_margin, turn_cap = w.turn_cap, hide = w.hide, guide_squeeze_m = w.guide_squeeze_m, guide_burst_m = w.guide_burst_m,
        };

        [EditorRow(WhoRow)]
        private static void DrawWho(EditorPartContext ctx, EditorIndex.Row row)
        {
            POIEditorToolWindow.DrawReadOnlyField(row.Name, "", row.Help);
            using (new EditorGUI.IndentLevelScope())
                foreach (var c in Clients(ctx))
                {
                    var cls = WorldClasses.Of(c.Class).Name;
                    if (c.Node == "")
                    {
                        POIEditorToolWindow.DrawReadOnlyField(c.Name, cls + " · " + ChosenPlaceDoes);
                        continue;
                    }
                    if (c.Cell == null)
                    {
                        string does = c.Class == WorldClasses.Object3D ? Object3DDoes : "planned";
                        if (POIEditorToolWindow.DrawLinkField(c.Name, cls + " · " + does + "   Open " + EditorIndex.Shared.NumberOf(c.Node) + " >")) ctx.SelectNode(c.Node);
                        continue;
                    }
                    var own = WorldClassResolver.Changed(c.Class, c.Cell);
                    if (POIEditorToolWindow.DrawLinkField(c.Name, cls + (own.Count == 0 ? " · inherits everything" : "") + "   Edit in " + EditorIndex.Shared.NumberOf(c.Node) + " >"))
                        ctx.SelectNode(c.Node);
                    if (own.Count > 0) POIEditorToolWindow.DrawReadOnlyField("", "Its own: " + string.Join(", ", own), hideLabel: true);
                }
        }

        public const string Object3DDoes = "the 3D item page and See it here in 3D, the framework's class (no cell of its own)";

        public const string ChosenPlaceDoes = "card at Half: Show frame in view, edge glow + chevron off (under the card: bottom)";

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
                ("A 3D object", WorldClasses.Object3D, "library.media-looks.in-the-world", null),
            };
        }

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

        [EditorRow(LabelsRow)] private static void DrawLabels(EditorPartContext c, EditorIndex.Row r) => Planned(c, r, WorldClasses.Label, "W5");
        [EditorRow(MarkersRow)] private static void DrawMarkers(EditorPartContext c, EditorIndex.Row r) => Planned(c, r, WorldClasses.Marker, "W5");
        [EditorRow(PatchesRow)] private static void DrawPatches(EditorPartContext c, EditorIndex.Row r) => Planned(c, r, WorldClasses.Patch, "M4");

        private static void Planned(EditorPartContext ctx, EditorIndex.Row row, string cls, string block)
        {
            var now = WorldClassResolver.Of(cls, null, Wall(ctx), App(ctx));
            POIEditorToolWindow.DrawReadOnlyField(row.Name, "Inherits: " + Summary(now) + " (its own cell comes with " + block + ")", row.Help);
        }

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

        private static void ClientCell(EditorPartContext ctx, string cls, WorldCell cell, bool withHide)
        {
            var wall = Wall(ctx);
            var app = App(ctx);
            Cell(cls, cell, wall, app, f => f(wall.classes.Of(cls)) ? ThisWall : f(app.classes.Of(cls)) ? AppTab : Code, withHide);
            if (cls == WorldClasses.Panel) ClientGuide(cell, wall, app);
        }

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
                cell.size_open_cm = Inherit.Number("Opens at (cm on the screen)", cell.size_open_cm, (float)(at.OpenCm ?? 0), from(c => WorldCell.IsSet(c.size_open_cm)),
                    0, 15, 0.5f, "How wide it opens on the screen, the same cm on every phone and tablet (then inside At least / At most). 0: it keeps its Size (cm) on the wall instead.");
                float followPct = WorldCell.IsSet(cell.follow) ? cell.follow * 100 : WorldCell.Empty;
                followPct = Inherit.Number("Follows walking (%)", followPct, (float)(at.Follow * 100), from(c => WorldCell.IsSet(c.follow)), 0, 100, 10,
                    "How much it grows or shrinks as the visitor walks after it opened: 0 stays the same on the screen, 100 behaves like a real object on the wall.");
                cell.follow = WorldCell.IsSet(followPct) ? followPct / 100 : WorldCell.Empty;
                cell.pinch_max = Inherit.Number("Pinch, at most (% of the short side)", cell.pinch_max, (float)(at.PinchMax?.Value ?? 0), from(c => WorldCell.IsSet(c.pinch_max)),
                    20, 100, 5, "How big the visitor's pinch can make it. At most above applies to its own size only.");
            }
            if (withHide)
            {
                string hideFrom = from(c => WorldCell.IsSet(c.hide));
                if (hideFrom == Code && WorldCell.IsSet(wall?.hide)) hideFrom = ThisWall;
                else if (hideFrom == Code && WorldCell.IsSet(app?.hide)) hideFrom = AppTab;
                cell.hide = Inherit.Choice("Under an open control", cell.hide, HideKeys[(int)at.Hide], hideFrom, HideKeys, HideNames,
                    "What it does when a sheet, the Mini or the guide's panel opens over its middle.");
            }
            if (cls == WorldClasses.Panel)
                cell.lift_cm = Inherit.Number(PanelLiftName, cell.lift_cm, WorldClassResolver.PanelCmOf(wall, app), from(c => WorldCell.IsSet(c.lift_cm)), 0, 30, 0.5f,
                    "How far the wall panel (On tap, the card on the wall) stands in front of the wall; empty: 10 cm, over every floating piece's first layer. On tap stops at 12 cm.");
            if (cls == WorldClasses.Marker)
                cell.lift_cm = Inherit.Number(MarkerLiftName, cell.lift_cm, WorldClassResolver.MarkerCmOf(wall, app), from(c => WorldCell.IsSet(c.lift_cm)), 0, 30, 0.5f,
                    "How far a place's marker stands in front of a flat wall; the floating pieces start at 10 cm, so they draw over it from any angle. A marker in a 3D room keeps its own point.");
            if (d.LineCm.HasValue)
                cell.line_cm = Inherit.Number("Line, at most (cm)", cell.line_cm, at.LineCm ?? 0, from(c => WorldCell.IsSet(c.line_cm)), 10, 200, 5,
                    "How far from its place it may stand on the real wall.");
        }

        public const string MarkerLiftName = "In front of the wall (cm)", PanelLiftName = MarkerLiftName;

        private static (float Min, float Max, float Step) CmRange(string cls) =>
            cls == WorldClasses.Line ? (0.1f, 2f, 0.1f) : cls == WorldClasses.Azu ? (5f, 60f, 1f) : cls == WorldClasses.Object3D ? (10f, 300f, 5f) : (20f, 150f, 5f);

        private static string UnitName(WorldUnit u) => u == WorldUnit.Percent ? "% of the short side" : "px";

        private static void DrawInner(EditorPartContext ctx, EditorIndex.Row row)
        {
            var node = EditorIndex.Shared.AllNodes().FirstOrDefault(n => EditorIndex.AllRows(n.Rows).Any(r => r.Id == row.Id));
            if (node == null) return;
            using (new EditorGUI.IndentLevelScope())
                foreach (var inner in row.Rows) EditorRowDispatch.DrawOne(ctx, EditorIndex.Shared, node, inner);
        }

        private static string Unit(string name, string unit) => string.IsNullOrEmpty(unit) ? name
            : name.EndsWith(")") ? name.Substring(0, name.Length - 1) + ", " + unit + ")" : name + " (" + unit + ")";

        private static string ModeKeyOf(WorldTurnMode m) => m == WorldTurnMode.Cap ? "cap" : m == WorldTurnMode.Face ? "face" : m == WorldTurnMode.Up ? "up" : "plane";

        public const string HandlingSizeRow = AppPrefix + "handling-size", HandlingTurnRow = AppPrefix + "handling-turn", HandlingTiltRow = AppPrefix + "handling-tilt",
            HandlingMagnetsRow = AppPrefix + "handling-magnets", HandlingHideRow = AppPrefix + "handling-hide", HandlingPlayRow = AppPrefix + "handling-play",
            HandlingDepthRow = AppPrefix + "handling-depth", HandlingArrowsHideRow = AppPrefix + "handling-arrows-hide";
        public const string HandleWords = "▶ Handle a piece on the Game view";

        internal static Action<DemoView, DemoDepth> HandleForTest;
        private static DemoView _view;
        private static DemoDepth _depth;

        private static WorldHandling Handling(WorldDocument w) => w.handling ??= new WorldHandling();
        private static WorldMagnet Magnet(WorldDocument w) => Handling(w).magnet ??= new WorldMagnet();

        private static void HandlingNumber(EditorPartContext ctx, EditorIndex.Row row, string label, Func<WorldDocument, float> get, Action<WorldDocument, float> set,
            double code, float min, float max, float step)
        {
            var doc = App(ctx);
            set(doc, Inherit.Number(label, get(doc), code, Code, min, max, step, row.Help));
        }

        [EditorRow(HandlingSizeRow)]
        private static void DrawHandlingSize(EditorPartContext ctx, EditorIndex.Row row)
        {
            EditorGUILayout.LabelField("Handling", EditorStyles.boldLabel);
            HandlingNumber(ctx, row, "Smallest (x)", w => Handling(w).size_min, (w, v) => Handling(w).size_min = v, HandlingLimits.SizeMinDefault, 0.1f, 1f, 0.05f);
            HandlingNumber(ctx, row, "Largest (x)", w => Handling(w).size_max, (w, v) => Handling(w).size_max = v, HandlingLimits.SizeMaxDefault, 1f, 8f, 0.5f);
        }

        [EditorRow(HandlingTurnRow)]
        private static void DrawHandlingTurn(EditorPartContext ctx, EditorIndex.Row row)
        {
            HandlingNumber(ctx, row, "Turn speed (deg per finger cm)", w => Handling(w).turn_deg_cm, (w, v) => Handling(w).turn_deg_cm = v, HandlingLimits.DegPerCmDefault, 5f, 45f, 1f);
            HandlingNumber(ctx, row, "Keeps turning for (s)", w => Handling(w).inertia_s, (w, v) => Handling(w).inertia_s = v, HandlingLimits.InertiaDefault, 0f, 1f, 0.05f);
        }

        [EditorRow(HandlingTiltRow)]
        private static void DrawHandlingTilt(EditorPartContext ctx, EditorIndex.Row row) =>
            HandlingNumber(ctx, row, "Tilt at most (deg)", w => Handling(w).tilt_max, (w, v) => Handling(w).tilt_max = v, HandlingLimits.TiltMaxDefault, 0f, 90f, 5f);

        [EditorRow(HandlingMagnetsRow)]
        private static void DrawHandlingMagnets(EditorPartContext ctx, EditorIndex.Row row)
        {
            HandlingNumber(ctx, row, "Magnet: position (cm)", w => Magnet(w).pos_cm, (w, v) => Magnet(w).pos_cm = v, HandlingLimits.MagnetCmDefault, 0f, 30f, 1f);
            HandlingNumber(ctx, row, "Magnet: turn (deg)", w => Magnet(w).rot_deg, (w, v) => Magnet(w).rot_deg = v, HandlingLimits.MagnetTwistDefault, 0f, 30f, 1f);
            HandlingNumber(ctx, row, "Magnet: tilt (deg)", w => Magnet(w).tilt_deg, (w, v) => Magnet(w).tilt_deg = v, HandlingLimits.MagnetTiltDefault, 0f, 15f, 1f);
            var doc = App(ctx);
            float own = WorldCell.IsSet(Magnet(doc).scale) ? Mathf.Round(Magnet(doc).scale * 100f) : WorldCell.Empty;
            float got = Inherit.Number("Magnet: size (%)", own, HandlingLimits.MagnetScaleDefault * 100.0, Code, 0f, 30f, 1f, row.Help);
            if (got != own) Magnet(doc).scale = WorldCell.IsSet(got) ? got / 100f : WorldCell.Empty;
        }

        [EditorRow(HandlingHideRow)]
        private static void DrawHandlingHide(EditorPartContext ctx, EditorIndex.Row row) =>
            HandlingNumber(ctx, row, "Controls hide after (s)", w => Handling(w).controls_hide_s, (w, v) => Handling(w).controls_hide_s = v, HandlingLimits.HideDefault, 1f, 10f, 0.5f);

        [EditorRow(HandlingDepthRow)]
        private static void DrawHandlingDepth(EditorPartContext ctx, EditorIndex.Row row)
        {
            HandlingNumber(ctx, row, "Behind the wall at most (m)", w => Handling(w).depth_behind_m, (w, v) => Handling(w).depth_behind_m = v, -HandlingLimits.DepthMinDefault, 0f, 2f, 0.1f);
            HandlingNumber(ctx, row, "In front at most (m)", w => Handling(w).depth_max_m, (w, v) => Handling(w).depth_max_m = v, HandlingLimits.DepthMaxDefault, 0f, 5f, 0.1f);
            HandlingNumber(ctx, row, "Never nearer the camera (m)", w => Handling(w).near_m, (w, v) => Handling(w).near_m = v, HandlingLimits.NearDefault, 0.1f, 1f, 0.05f);
        }

        [EditorRow(HandlingArrowsHideRow)]
        private static void DrawHandlingArrowsHide(EditorPartContext ctx, EditorIndex.Row row) =>
            HandlingNumber(ctx, row, "Move arrows hide after (s)", w => Handling(w).gizmo_hide_s, (w, v) => Handling(w).gizmo_hide_s = v, HandlingLimits.GizmoHideDefault, 2f, 20f, 1f);

        public static string HandlingWhat() => "one finger moves · pinch sizes · two fingers tilt (not on the flat wall) · twist turns · move: arrows along the wall, up, and toward you or into the wall (not on the flat wall) · double tap or Reset: back to its place · ✕ back to its dock";

        [EditorRow(HandlingPlayRow)]
        private static void DrawHandlingPlay(EditorPartContext ctx, EditorIndex.Row row)
        {
            bool playing = PlayingForTest?.Invoke() ?? Application.isPlaying;
            var keys = DemoViewRule.Views.Select(v => v.ToString()).ToArray();
            string picked = POIEditorToolWindow.DrawPopupField("View", _view.ToString(), keys, DemoViewRule.Views.Select(DemoViewRule.Name).ToArray(), row.Help);
            if (Enum.TryParse(picked, out DemoView v)) _view = v;
            var depths = DemoViewRule.Depths.Select(d => d.ToString()).ToArray();
            string deep = POIEditorToolWindow.DrawPopupField("Depth", _depth.ToString(), depths, DemoViewRule.Depths.Select(DemoViewRule.Name).ToArray(), row.Help);
            if (Enum.TryParse(deep, out DemoDepth dd)) _depth = dd;
            bool go;
            using (new EditorGUI.DisabledScope(!playing))
                go = EditorRowDrawers.Press(row, playing ? HandleWords : PlayFirst);
            if (go && playing)
            {
                if (HandleForTest != null) HandleForTest(_view, _depth);
                else WorldStatesDemo.Handling(UnityEngine.Object.FindFirstObjectByType<WallSession>(), _view, depth: _depth, arrows: true);
            }
            using (new EditorGUI.IndentLevelScope())
                POIEditorToolWindow.DrawReadOnlyField("What the visitor can do", HandlingWhat());
        }

        public const string ItemPageRow = AppPrefix + "item-page", ItemPageWords = "▶ Next step of the item page on the Game view";

        [EditorRow(ItemPageRow)]
        private static void DrawItemPage(EditorPartContext ctx, EditorIndex.Row row)
        {
            bool playing = PlayingForTest?.Invoke() ?? Application.isPlaying;
            int next = ItemPageWorldDemo.Step + 1 >= ItemPageWorldDemo.Steps.Length ? 0 : ItemPageWorldDemo.Step + 1;
            bool go;
            using (new EditorGUI.DisabledScope(!playing))
                go = EditorRowDrawers.Press(row, playing ? ItemPageWords + " (" + ItemPageWorldDemo.Steps[next] + ")" : PlayFirst);
            if (go && playing) ItemPageWorldDemo.Next(UnityEngine.Object.FindFirstObjectByType<WallSession>());
        }

        public const string GalleryRow = AppPrefix + "gallery", GalleryWords = "▶ Next step of the gallery on the wall on the Game view";

        [EditorRow(GalleryRow)]
        private static void DrawGallery(EditorPartContext ctx, EditorIndex.Row row)
        {
            bool playing = PlayingForTest?.Invoke() ?? Application.isPlaying;
            int next = GalleryWorldDemo.Step + 1 >= GalleryWorldDemo.Steps.Length ? 0 : GalleryWorldDemo.Step + 1;
            bool go;
            using (new EditorGUI.DisabledScope(!playing))
                go = EditorRowDrawers.Press(row, playing ? GalleryWords + " (" + GalleryWorldDemo.Steps[next] + ")" : PlayFirst);
            if (go && playing) GalleryWorldDemo.Next(UnityEngine.Object.FindFirstObjectByType<WallSession>());
        }

        public const string OnTapWorldRow = AppPrefix + "on-tap", OnTapWorldWords = "▶ Next step of On tap in the world on the Game view";

        [EditorRow(OnTapWorldRow)]
        private static void DrawOnTapWorld(EditorPartContext ctx, EditorIndex.Row row)
        {
            bool playing = PlayingForTest?.Invoke() ?? Application.isPlaying;
            int next = OnTapWorldDemo.Step + 1 >= OnTapWorldDemo.Steps.Length ? 0 : OnTapWorldDemo.Step + 1;
            bool go;
            using (new EditorGUI.DisabledScope(!playing))
                go = EditorRowDrawers.Press(row, playing ? OnTapWorldWords + " (" + OnTapWorldDemo.Steps[next] + ")" : PlayFirst);
            if (go && playing) OnTapWorldDemo.Next(UnityEngine.Object.FindFirstObjectByType<WallSession>());
        }

        public const string Model3DRow = AppPrefix + "model3d", Model3DWords = "▶ Next step of 3D in the world on the Game view";

        [EditorRow(Model3DRow)]
        private static void DrawModel3D(EditorPartContext ctx, EditorIndex.Row row)
        {
            bool playing = PlayingForTest?.Invoke() ?? Application.isPlaying;
            int next = Object3DWorldDemo.Step + 1 >= Object3DWorldDemo.Steps.Length ? 0 : Object3DWorldDemo.Step + 1;
            bool go;
            using (new EditorGUI.DisabledScope(!playing))
                go = EditorRowDrawers.Press(row, playing ? Model3DWords + " (" + Object3DWorldDemo.Steps[next] + ")" : PlayFirst);
            if (go && playing) Object3DWorldDemo.Next(UnityEngine.Object.FindFirstObjectByType<WallSession>());
            if (Object3DWorldDemo.ErrorCm is double e) POIEditorToolWindow.DrawReadOnlyField("4th pair", N(e) + " cm off (it only measures)");
        }

        public const string AzuWorldRow = AppPrefix + "azu", AzuWorldWords = "▶ Next step of the Azu in the world on the Game view";

        [EditorRow(AzuWorldRow)]
        private static void DrawAzuWorld(EditorPartContext ctx, EditorIndex.Row row)
        {
            bool playing = PlayingForTest?.Invoke() ?? Application.isPlaying;
            int next = AzuWorldDemo.Step + 1 >= AzuWorldDemo.Steps.Length ? 0 : AzuWorldDemo.Step + 1;
            bool go;
            using (new EditorGUI.DisabledScope(!playing))
                go = EditorRowDrawers.Press(row, playing ? AzuWorldWords + " (" + AzuWorldDemo.Steps[next] + ")" : PlayFirst);
            if (go && playing) AzuWorldDemo.Next(UnityEngine.Object.FindFirstObjectByType<WallSession>());
        }

        private static string N(double v) => v.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
    }

    public static class Inherit
    {
        private const float StateWidth = 84f;

        internal static Func<string, string> PickForTest;

        public static (float Shown, bool Own) Shown(float own, double inherited) => WorldCell.IsSet(own) ? (own, true) : ((float)inherited, false);

        public static float Number(string label, float own, double inherited, string from, float min, float max, float step, string help, float indent = 0f)
        {
            var (shown, isOwn) = Shown(own, inherited);
            float now = shown;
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

        private static bool Row(string label, string help, bool own, string inherited, string from, float indent, Action<float> control)
        {
            POIEditorToolWindow.DrawEditorRow(out float rowWidth, out _, indent);
            bool reset = false;
            using (new POIEditorToolWindow.FieldLabelWidthCompensationScope(indent))
            {
                float w = Mathf.Max(80f, (string.IsNullOrEmpty(help) ? rowWidth : rowWidth - 36f) - StateWidth);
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
