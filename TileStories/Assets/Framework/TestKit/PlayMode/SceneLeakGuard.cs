using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using TileStories.Card;
using TileStories.Data;
using TileStories.Find;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    // The leak guard of a shared wall scene: what the wall shows, as named lines.
    // The leak guard of a scene fixture that keeps its wall between tests (SearchSceneFixture): what a visitor or the next test would see,
    // read as named lines -- the selection, the card, the visitor's search, the theme, the camera, the zoom, the run's visitor store, the
    // running config, the scene's root objects. Read once after the wall loads, again after each test's reset: a line that differs is something the reset
    // could not give back, and the test that left it fails by name (Diff). The scene is then reloaded, so nothing reaches the next test.
    public sealed class SceneLeakGuard
    {
        // Named tolerances: the camera's place to a millimetre, its turn to a tenth of a degree, its field of view to a hundredth
        public const string PlaceFormat = "F3", TurnFormat = "F1", FovFormat = "F2";

        // The readings, by name (sorted, so a report reads the same each run)
        public readonly SortedDictionary<string, string> Readings = new();

        // Read what the wall shows now
        public static SceneLeakGuard Read(WallSession session, PoiCardHost card, SearchUIHost search, Camera cam, string scenePath)
        {
            var guard = new SceneLeakGuard();
            var r = guard.Readings;
            r["selection"] = SelectionEventBus.CurrentPoiId ?? "none";
            var sheet = card != null ? card.Sheet : null;
            r["card"] = sheet == null ? "none" : sheet.IsOpen ? "open on " + card.ShownPoiId + " at " + sheet.Stop : "closed";
            // - a query or a filter left on keeps a result set on the markers: the next test's selection dims nothing it expects
            r["search"] = search == null ? "none" : "query '" + search.Query + "', " + (search.Tray?.Selection.Count ?? 0) + " filters";
            r["theme"] = ThemeController.CurrentMode + " / " + ThemeController.Theme + " / " + ThemeController.Text + " / " + ThemeController.Motion
                + (ThemeController.SunBright ? " / bright" : "");
            if (cam != null)
            {
                var t = cam.transform;
                r["camera"] = t.position.ToString(PlaceFormat) + " " + t.eulerAngles.ToString(TurnFormat) + " fov " + cam.fieldOfView.ToString(FovFormat);
            }
            r["zoom"] = ARZoomState.ZoomFactor.ToString("F3");
            r["visitor store"] = DeviceStateStore.Current is MemoryCardStateStore store
                ? string.Join(",", store.Keys.OrderBy(k => k)) : DeviceStateStore.Current?.GetType().Name ?? "none";
            // - the running config, one line per top-level member (JsonUtility writes lists only inside an object)
            if (session != null && session.Config != null)
                foreach (var member in ((JsonObject)JsonTree.Parse(JsonUtility.ToJson(session.Config))).Members)
                    r["config." + member.Key] = member.Value.ToCompact();
            var scene = SceneManager.GetSceneByPath(scenePath);
            r["scene roots"] = scene.IsValid() && scene.isLoaded ? string.Join(",", scene.GetRootGameObjects().Select(g => g.name).OrderBy(n => n)) : "not loaded";
            return guard;
        }

        // Each line of `now` that differs from `was`: "name: now (was before)" -- a config field by its name only (its JSON is long)
        public static List<string> Diff(SceneLeakGuard was, SceneLeakGuard now)
        {
            var lines = new List<string>();
            foreach (string name in was.Readings.Keys.Union(now.Readings.Keys).OrderBy(k => k))
            {
                was.Readings.TryGetValue(name, out string before);
                now.Readings.TryGetValue(name, out string after);
                if (before == after) continue;
                lines.Add(name.StartsWith("config.") ? name + " changed" : name + ": " + (after ?? "missing") + " (was " + (before ?? "missing") + ")");
            }
            return lines;
        }

        // Every object of the loaded scenes, inactive ones too (a test that builds and never frees one leaves the count higher)
        public static int ObjectCount() => Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
    }
}
