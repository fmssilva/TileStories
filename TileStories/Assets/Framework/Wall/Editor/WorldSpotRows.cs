// 5.1 its place on the wall: the place, state, modes, box.
// U-WC2-6 (§19 R9): the place by name (w:), a state line (the place's box · at its marker · placed by hand · Match 3 points n of 3 · the 4th point's error in cm), «Place it» (default) and «Match 3 points» open WorldSpotScene, «Back to the place's box» clears match (one Undo).
// Picks ride on PickForTest; SceneForTest takes the Scene start (a test has no Scene view to frame); AtLayout keeps a branch as Layout drew it, so a pick never changes the controls inside one event.
using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEditor;
using UnityEngine;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor
{
    public static class WorldSpotRows
    {
        public const string ItsPlaceRow = "library.all-media.its-place";
        public const string HowLabel = "How it sits", PlaceIt = "Place it", MatchIt = "Match 3 points", Done = "Done", BackToBox = "Back to the place's box";
        public const string BoxWords = "The place's box", MarkerWords = "At its place's marker, its own size", PlacedWords = "Placed by hand (3 points)";

        internal static Func<string, string> PickForTest;
        internal static Action<WorldSpotScene.Mode, MediaRecord> SceneForTest;

        [EditorRow(ItsPlaceRow)]
        private static void DrawItsPlace(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!(ctx.Item is MediaRecord r)) return;
            r.world ??= new MediaWorld();
            string verb = r.world.verb ?? "";
            if (!AtLayout("fits" + MediaRecordRows.KeyOf(r), verb == "" || verb == MediaWorldVerbs.Fit)) return;
            var config = ctx.Documents?.Config;
            var pois = config?.pois ?? new List<POIData>();
            var keys = new List<string>();
            var names = new List<string>();
            for (int i = 0; i < pois.Count; i++)
            {
                if (pois[i] == null || string.IsNullOrEmpty(pois[i].id)) continue;
                keys.Add(WorldMediaRule.Address(pois[i].id));
                names.Add(EditorNames.Poi(i, pois[i]));
            }
            r.world.w = POIEditorToolWindow.DrawReferencePopupField(row.Name, r.world.w ?? "", keys, names, true, row.Help) ?? "";
            if (!AtLayout(ItsPlaceRow + MediaRecordRows.KeyOf(r), WorldMediaRule.Spot(r.world) != null)) return;
            var picture = StandingRows.PictureOf(r, config);
            using (new EditorGUI.IndentLevelScope())
            {
                POIEditorToolWindow.DrawReadOnlyField(HowLabel, State(r, config, WorldSpotScene.AspectOf(r, picture)), row.Help);
                Modes(r, config, picture);
                bool has = (r.world.match?.Count ?? 0) > 0;
                using (new EditorGUI.DisabledScope(!has))
                    if (Button(BackToBox) && has)
                    {
                        if (WorldSpotScene.Is(r)) WorldSpotScene.End();
                        r.world.match = new List<MediaMatch>();
                    }
            }
        }

        public static void Modes(MediaRecord r, WallConfigData config, Texture picture)
        {
            bool mine = WorldSpotScene.Is(r);
            bool placing = mine && WorldSpotScene.Now == WorldSpotScene.Mode.Place, matching = mine && WorldSpotScene.Now == WorldSpotScene.Mode.Match;
            POIEditorToolWindow.DrawEditorRow(out _, out _);
            bool place = GUILayout.Toggle(placing, placing ? Done : PlaceIt, EditorStyles.miniButtonLeft, GUILayout.ExpandWidth(false)) != placing;
            bool match = !AtLayout("floats" + MediaRecordRows.KeyOf(r), WorldSpotScene.Floats(r)) && GUILayout.Toggle(matching, matching ? Done : MatchIt, EditorStyles.miniButtonRight, GUILayout.ExpandWidth(false)) != matching;
            POIEditorToolWindow.EditorRowEnd();
            if (Pick(PlaceIt) != null) place = true;
            if (Pick(MatchIt) != null) match = true;
            if (place) Start(placing ? WorldSpotScene.Mode.Off : WorldSpotScene.Mode.Place, r, config, picture);
            else if (match) Start(matching ? WorldSpotScene.Mode.Off : WorldSpotScene.Mode.Match, r, config, picture);
        }

        private static readonly Dictionary<string, bool> _atLayout = new();

        public static bool AtLayout(string key, bool now)
        {
            if (Event.current == null || Event.current.type == EventType.Layout) return _atLayout[key] = now;
            return _atLayout.TryGetValue(key, out bool laid) ? laid : now;
        }

        private static void Start(WorldSpotScene.Mode mode, MediaRecord r, WallConfigData config, Texture picture)
        {
            if (SceneForTest != null) { SceneForTest(mode, r); return; }
            if (mode == WorldSpotScene.Mode.Off) WorldSpotScene.End();
            else WorldSpotScene.Begin(mode, r, config, picture);
        }

        public static string State(MediaRecord r, WallConfigData config, double aspect)
        {
            var match = r?.world?.match;
            int n = WorldMatchRule.Count(match);
            if (n >= WorldMatchRule.Solving && WorldMatchRule.Solve(match, aspect) != null)
            {
                var error = WorldMatchRule.ErrorCm(match, aspect);
                return PlacedWords + (error is double cm ? " · 4th point off by " + cm.ToString("0.#", CultureInfo.InvariantCulture) + " cm" : "");
            }
            string place = WorldMediaRule.Spot(r?.world);
            string fallback = WorldMatchRule.Box(config?.pois?.Find(p => p != null && p.id == place), config?.plane, aspect) != null ? BoxWords : MarkerWords;
            return n > 0 ? MatchIt + ": " + n + " of " + WorldMatchRule.Solving + " (" + fallback.ToLowerInvariant() + " until then)" : fallback;
        }

        private static bool Button(string words)
        {
            POIEditorToolWindow.DrawEditorRow(out _, out _);
            bool go = GUILayout.Button(words, EditorStyles.miniButton, GUILayout.ExpandWidth(false));
            POIEditorToolWindow.EditorRowEnd();
            return Pick(words) != null || go;
        }

        private static string Pick(string label)
        {
            var e = Event.current;
            if (PickForTest == null || e == null || e.type == EventType.Layout || e.type == EventType.Repaint) return null;
            return PickForTest(label);
        }
    }
}
