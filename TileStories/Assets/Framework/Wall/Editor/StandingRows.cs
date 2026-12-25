// Visitor position rows: 1.2.8 and 2.5, 3.1.3 Standing, 5.1 Best seen from.
// 1.2.8 › Visitor position (fill, shows as, what happens with its ▶ stepping WorldStatesDemo.VisitorSteps, the words) and 2.5's fill; 3.1.3 the safe spots, Too close, the show's spot (wall.json › standing; ▶ stands there);
// 5.1 a record's Best seen from (Auto in grey from StandingRule over its real size: its place's box or 3 points, else its Size in the world; or its own) and Stand here (the Scene view's camera before the spot's centre on its own face, U-WC2-6). Picks ride on PickForTest and Inherit.PickForTest.
using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEditor;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor
{
    public static class StandingRows
    {
        public const string AppFillRow = WorldRows.AppPrefix + "standing-fill", WallFillRow = WorldRows.WallPrefix + "standing-fill",
            WhatRow = WorldRows.AppPrefix + "standing-what", ShowsRow = WorldRows.AppPrefix + "standing-shows", WordsRow = WorldRows.AppPrefix + "standing-words";
        public const string SpotsRow = "places.the-wall.standing.safe-standing-spots", TooCloseRow = "places.the-wall.standing.too-close",
            ShowSpotRow = "places.the-wall.standing.a-spot-to-watch-the-show", BestRow = "library.all-media.best-seen-from";
        public const string FillLabel = "Fills the screen (%)", BestLabel = "Best seen from (m)", TooCloseLabel = "Too close (m)";
        public const string ShowsAs = "Figure", WalkWords = "▶ Step the visitor position states on the Game view", StandWords = "▶ Stand at the first spot on the Game view",
            StandHere = "Stand here", AddSpot = "+ Add a spot", RemoveSpot = "Remove", ShowSpotOn = "A spot to watch the show";
        public const double PreviewVfov = 60, PreviewAspect = 390.0 / 844.0;

        public static readonly ScopeField SpotName = new ScopeField("WallStandingSpot.name", ScopeKind.Words);

        internal static Func<string, string> PickForTest;
        internal static Func<bool> WalkForTest, StandForTest;
        internal static Action<Vector3, Vector3> StandHereForTest;

        private static AppWorldDocument App(EditorPartContext ctx) => ctx.Record(WallRegistrations.AppWorld);
        private static WorldDocument Wall(EditorPartContext ctx) => ctx.Record(WallRegistrations.World);
        private static WallStanding Standing(EditorPartContext ctx) => ctx.Documents?.Config == null ? null : ctx.Documents.Config.standing ??= new WallStanding();

        [EditorRow(AppFillRow)] private static void AppFill(EditorPartContext ctx, EditorIndex.Row row) => Fill(ctx, row, App(ctx), false);
        [EditorRow(WallFillRow)] private static void WallFill(EditorPartContext ctx, EditorIndex.Row row) => Fill(ctx, row, Wall(ctx), true);

        private static void Fill(EditorPartContext ctx, EditorIndex.Row row, WorldDocument doc, bool wall)
        {
            EditorGUILayout.LabelField("Visitor position", EditorStyles.boldLabel);
            var app = App(ctx);
            doc.standing ??= new WorldStanding();
            app.standing ??= new WorldStanding();
            bool fromApp = wall && WorldCell.IsSet(app.standing.fill);
            float own = WorldCell.IsSet(doc.standing.fill) ? Mathf.Round(doc.standing.fill * 100f) : WorldCell.Empty;
            var r = row.Range;
            float got = Inherit.Number(FillLabel, own, (fromApp ? app.standing.fill : StandingRule.FillDefault) * 100.0, fromApp ? "the App tab (1.2.8)" : "the framework",
                (float)(r?.Min ?? 40), (float)(r?.Max ?? 60), (float)(r?.Step ?? 5), row.Help);
            if (got != own) doc.standing.fill = WorldCell.IsSet(got) ? got / 100f : WorldCell.Empty;
        }

        public static string What() => "too near, too far or off to a side: the visitor figure at the free area's foot, its chevrons the way (a diagonal too), gold and a check on arrival; a short pill now and then (one at a time, never over the guide) · waits "
            + N(StandingRule.WaitS) + " s, leaves " + N(StandingRule.HysteresisM) + " m inside the " + N(StandingRule.OkBandM) + " m band · Too close: a safety notice, always";

        [EditorRow(WhatRow)]
        private static void DrawWhat(EditorPartContext ctx, EditorIndex.Row row)
        {
            bool playing = WorldRows.PlayingForTest?.Invoke() ?? Application.isPlaying;
            bool go;
            using (new EditorGUI.DisabledScope(!playing))
                go = EditorRowDrawers.Press(row, playing ? WalkWords : WorldRows.PlayFirst);
            if (go && playing) Walk();
            using (new EditorGUI.IndentLevelScope())
                POIEditorToolWindow.DrawReadOnlyField("What happens", What());
        }

        public static WorldStatesDemo.VisitorStep Step { get; private set; } = WorldStatesDemo.VisitorSteps[^1];

        private static void Walk()
        {
            var steps = WorldStatesDemo.VisitorSteps;
            Step = steps[(Array.IndexOf(steps, Step) + 1) % steps.Length];
            if (WalkForTest != null) WalkForTest();
            else WorldStatesDemo.Walk(UnityEngine.Object.FindFirstObjectByType<WallSession>(), Step);
        }

        [EditorRow(ShowsRow)]
        private static void DrawShows(EditorPartContext ctx, EditorIndex.Row row) => EditorRowDrawers.Passive(row, ShowsAs);

        [EditorRow(WordsRow)]
        private static void DrawWords(EditorPartContext ctx, EditorIndex.Row row)
        {
            var words = new List<string>();
            foreach (var k in StandingRule.Words) words.Add(AppWords.Get(k));
            EditorRowDrawers.Passive(row, string.Join(" · ", words));
        }

        [EditorRow(SpotsRow)]
        private static void DrawSpots(EditorPartContext ctx, EditorIndex.Row row)
        {
            var standing = Standing(ctx);
            if (standing == null) return;
            standing.spots ??= new List<WallStandingSpot>();
            bool playing = WorldRows.PlayingForTest?.Invoke() ?? Application.isPlaying;
            bool go;
            using (new EditorGUI.DisabledScope(!playing || standing.spots.Count == 0))
                go = EditorRowDrawers.Press(row, !playing ? WorldRows.PlayFirst : standing.spots.Count == 0 ? "▶ Add a spot first" : StandWords);
            if (go && playing && standing.spots.Count > 0)
            {
                if (StandForTest != null) StandForTest();
                else WorldStatesDemo.StandAt(UnityEngine.Object.FindFirstObjectByType<WallSession>(), StandingFlow.Spots(standing)[0]);
            }
            int remove = -1;
            using (new EditorGUI.IndentLevelScope())
            {
                for (int i = 0; i < standing.spots.Count; i++)
                {
                    var s = standing.spots[i] ??= new WallStandingSpot();
                    string name = ProfileValues.Cell(s.name, SpotName, ctx.Scope);
                    if (!ctx.Foldout(SpotsRow + "/" + s.id, (i + 1) + ". " + (name != "" ? name : "A spot") + "   " + N(s.x_m) + " m along · " + N(s.back_m) + " m out")) continue;
                    using (new EditorGUI.IndentLevelScope())
                    {
                        s.name = EditorRowDrawers.WordCell(ctx, "Its name", s.name, SpotName, "What the guide says (by the bench).");
                        s.x_m = Number("Along the wall (m)", s.x_m, -50, 50, 0.1f, "Where it stands along the wall, in the wall's metres (the same as a place's position).");
                        s.back_m = Number("From the wall (m)", s.back_m, 0.3f, 15, 0.1f, "How far out from the wall.");
                        s.reach_from_m = Number("Its reach, from (m)", s.reach_from_m, -50, 50, 0.1f, "The stretch of the wall seen well from here: its start.");
                        s.reach_to_m = Number("Its reach, to (m)", s.reach_to_m, -50, 50, 0.1f, "The stretch of the wall seen well from here: its end.");
                        if (Button(RemoveSpot + " " + (i + 1), RemoveSpot)) remove = i;
                    }
                }
                if (Button(AddSpot, AddSpot)) standing.spots.Add(NewSpot(standing.spots));
            }
            if (remove >= 0) standing.spots.RemoveAt(remove);
        }

        public static WallStandingSpot NewSpot(List<WallStandingSpot> spots)
        {
            int n = 1;
            while (spots.Exists(s => s != null && s.id == "sp_" + n)) n++;
            float x = 0f;
            foreach (var s in spots) if (s != null) x = Mathf.Max(x, s.reach_to_m);
            const float back = 2.6f;
            float half = (float)(Math.Tan(PreviewVfov * Math.PI / 360) * back);
            return new WallStandingSpot { id = "sp_" + n, x_m = x + half, back_m = back, reach_from_m = x, reach_to_m = x + 2 * half };
        }

        [EditorRow(TooCloseRow)]
        private static void DrawTooClose(EditorPartContext ctx, EditorIndex.Row row)
        {
            var standing = Standing(ctx);
            if (standing == null) return;
            float own = Mathf.Abs(standing.too_close_m - WallStanding.TooCloseDefaultM) < 1e-4f ? WorldCell.Empty : standing.too_close_m;
            float got = Inherit.Number(TooCloseLabel, own, WallStanding.TooCloseDefaultM, "the framework", 0.3f, 2f, 0.1f, row.Help);
            if (got != own) standing.too_close_m = WorldCell.IsSet(got) ? got : WallStanding.TooCloseDefaultM;
        }

        [EditorRow(ShowSpotRow)]
        private static void DrawShowSpot(EditorPartContext ctx, EditorIndex.Row row)
        {
            var standing = Standing(ctx);
            if (standing == null) return;
            var show = standing.show_spot ??= new WallShowSpot();
            bool on = POIEditorToolWindow.DrawToggleField(ShowSpotOn, show.has_spot, row.Help);
            string test = Pick(ShowSpotOn);
            if (test != null) on = test == "true";
            show.has_spot = on;
            if (!WorldSpotRows.AtLayout(ShowSpotRow, on)) return;
            using (new EditorGUI.IndentLevelScope())
            {
                show.x_m = Number("Show › Along the wall (m)", show.x_m, -50, 50, 0.1f, "Where the finale is watched from, along the wall.");
                show.back_m = Number("Show › From the wall (m)", show.back_m, 0.3f, 15, 0.1f, "How far out from the wall.");
            }
        }

        public static Texture PictureOf(MediaRecord r, WallConfigData config)
        {
            var settings = config?.card_settings;
            return string.IsNullOrEmpty(r?.file) ? null
                : POIEditorToolWindow.MediaAssetFor(r.file, settings?.media_resources_path, MediaKind.Image, settings?.default_media_library_resources_path) as Texture;
        }

        public static WorldItem ItemOf(MediaRecord r, WallConfigData config)
        {
            bool model = r?.kind == MediaRecordKinds.Model;
            var item = new WorldItem { Picture = model ? null : PictureOf(r, config), World = r?.world ?? new MediaWorld(), Kind = model ? MediaKind.Model : MediaKind.Image,
                Box = WorldSpotScene.ModelBox(r, config) };
            string place = WorldMediaRule.Spot(item.World);
            if (place != null && WorldMediaRule.Verb(item.World) == WorldVerb.Snap) item.Fit = PlaceWorldGroup.Fit(config, place, item);
            return item;
        }

        public static Vector2 SizeOf(MediaRecord r, WallConfigData config) => ItemOf(r, config).SizeM;

        public static double AutoOf(WallStanding standing, AppWorldDocument app, WorldDocument wall, Vector2 size)
        {
            double vfov = PreviewVfov, hfov = StandingRule.Hfov(vfov, PreviewAspect);
            double auto = StandingRule.Distance(size.x, size.y, hfov, vfov, WorldClassResolver.FillOf(wall, app));
            return StandingRule.Best(0, auto, -1, null, standing?.too_close_m ?? WallStanding.TooCloseDefaultM).Back;
        }

        [EditorRow(BestRow)]
        private static void DrawBest(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!(ctx.Item is MediaRecord r)) return;
            r.world ??= new MediaWorld();
            string verb = r.world.verb ?? "";
            if (verb != "" && verb != MediaWorldVerbs.Fit && verb != MediaWorldVerbs.Float) return;
            var standing = Standing(ctx);
            double auto = AutoOf(standing, App(ctx), Wall(ctx), SizeOf(r, ctx.Documents?.Config));
            var range = row.Range;
            float own = r.world.stand_m > 0 ? r.world.stand_m : WorldCell.Empty;
            float got = Inherit.Number(BestLabel, own, Math.Round(auto, 1), "Auto (" + N(StandingRule.FillDefault * 100) + " % of the screen)",
                (float)(range?.Min ?? 0.5), (float)(range?.Max ?? 20), (float)(range?.Step ?? 0.1), row.Help);
            if (got != own) r.world.stand_m = WorldCell.IsSet(got) ? got : -1f;
            string place = WorldMediaRule.Spot(r.world);
            bool can = !string.IsNullOrEmpty(place);
            using (new EditorGUI.IndentLevelScope())
            using (new EditorGUI.DisabledScope(!can))
                if (Button(StandHere, can ? StandHere : StandHere + " (a place on the wall first)") && can)
                    Stand(ctx, r, r.world.stand_m > 0 ? r.world.stand_m : auto, standing);
        }

        private static void Stand(EditorPartContext ctx, MediaRecord r, double back, WallStanding standing)
        {
            var config = ctx.Documents?.Config;
            string place = WorldMediaRule.Spot(r.world);
            var poi = config?.pois?.Find(p => p != null && p.id == place);
            if (poi == null) return;
            var item = ItemOf(r, config);
            Vector3 centre;
            if (item.Fit is WorldMatch fit)
            {
                var c = item.CornersOf(fit);
                centre = (c[0] + c[2]) / 2f;
            }
            else if (POIPositionResolver.TryResolvePosition(poi, out var local, false)) centre = local;
            else return;
            var face = FaceAt(centre.x);
            var best = StandingRule.Best(centre.x, back, back, StandingFlow.Spots(standing), standing?.too_close_m ?? WallStanding.TooCloseDefaultM);
            var stand = new Vector3((float)best.Along, centre.y, centre.z - (float)best.Back);
            Vector3 at = face != null ? face.TransformPoint(centre) : centre, eye = face != null ? face.TransformPoint(stand) : stand;
            if (StandHereForTest != null) { StandHereForTest(eye, at); return; }
            var view = SceneView.lastActiveSceneView;
            if (view == null) return;
            float fov = view.cameraSettings != null ? view.cameraSettings.fieldOfView : 60f;
            view.LookAt(at, Quaternion.LookRotation(at - eye, face != null ? face.up : Vector3.up), Vector3.Distance(at, eye) * Mathf.Sin(fov * 0.5f * Mathf.Deg2Rad), false, true);
        }

        private static Transform FaceAt(double xM)
        {
            var session = UnityEngine.Object.FindFirstObjectByType<WallSession>();
            if (session == null) return null;
            return Application.isPlaying && session.Config != null ? session.Faces.At(xM * 100.0) : session.MarkerSpawnRoot;
        }

        private static float Number(string label, float value, float min, float max, float step, string help)
        {
            float now = POIEditorToolWindow.DrawSliderField(label, Mathf.Clamp(value, min, max), min, max, help);
            string test = Pick(label);
            if (test != null) now = float.Parse(test, CultureInfo.InvariantCulture);
            if (Mathf.Approximately(now, Mathf.Clamp(value, min, max))) return value;
            return Mathf.Clamp(step > 0 ? Mathf.Round(now / step) * step : now, min, max);
        }

        private static bool Button(string pick, string words)
        {
            POIEditorToolWindow.DrawEditorRow(out _, out _);
            bool go = GUILayout.Button(words, EditorStyles.miniButton, GUILayout.ExpandWidth(false));
            POIEditorToolWindow.EditorRowEnd();
            return Pick(pick) != null || go;
        }

        private static string Pick(string label)
        {
            var e = Event.current;
            if (PickForTest == null || e == null || e.type == EventType.Layout || e.type == EventType.Repaint) return null;
            return PickForTest(label);
        }

        private static string N(double v) => v.ToString("0.##", CultureInfo.InvariantCulture);
    }
}
