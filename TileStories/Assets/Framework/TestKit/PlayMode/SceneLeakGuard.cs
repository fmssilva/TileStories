// The leak guard of a shared wall scene, as named lines
// What a visitor or the next test would see in a fixture that keeps its wall between tests (SearchSceneFixture):
// the selection, the card, the visitor's search, the theme, the camera and the run's visitor store.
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
    public sealed class SceneLeakGuard
    {
        public const string PlaceFormat = "F3", TurnFormat = "F1", FovFormat = "F2";

        public readonly SortedDictionary<string, string> Readings = new();

        public static SceneLeakGuard Read(WallSession session, PoiCardHost card, SearchUIHost search, Camera cam, string scenePath)
        {
            var guard = new SceneLeakGuard();
            var r = guard.Readings;
            r["selection"] = SelectionEventBus.CurrentPoiId ?? "none";
            var sheet = card != null ? card.Sheet : null;
            r["card"] = sheet == null ? "none" : sheet.IsOpen ? "open on " + card.ShownPoiId + " at " + sheet.Stop : "closed";
            r["search"] = search == null ? "none" : "query '" + search.Query + "', " + (search.Tray?.Selection.Count ?? 0) + " filters";
            r["theme"] = ThemeController.CurrentMode + " / " + ThemeController.Theme + " / " + ThemeController.Text + " / " + ThemeController.Motion
                + (ThemeController.SunBright ? " / bright" : "");
            if (cam != null)
            {
                var t = cam.transform;
                r["camera"] = t.position.ToString(PlaceFormat) + " " + t.eulerAngles.ToString(TurnFormat) + " fov " + cam.fieldOfView.ToString(FovFormat);
            }
            r["visitor store"] = DeviceStateStore.Current is MemoryCardStateStore store
                ? string.Join(",", store.Keys.OrderBy(k => k)) : DeviceStateStore.Current?.GetType().Name ?? "none";
            if (session != null && session.Config != null)
                foreach (var member in ((JsonObject)JsonTree.Parse(JsonUtility.ToJson(session.Config))).Members)
                    r["config." + member.Key] = member.Value.ToCompact();
            var scene = SceneManager.GetSceneByPath(scenePath);
            r["scene roots"] = scene.IsValid() && scene.isLoaded ? string.Join(",", scene.GetRootGameObjects().Select(g => g.name).OrderBy(n => n)) : "not loaded";
            return guard;
        }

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

        public static int ObjectCount() => Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
    }
}
