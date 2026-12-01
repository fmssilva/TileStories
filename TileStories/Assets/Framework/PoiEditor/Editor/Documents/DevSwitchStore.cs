using System;
using UnityEditor;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor
{
    // The developer switches as Editor state, per wall (EDITOR_INDEX 5.8, `_6.3_M1_Data_Kit` Q6 (a)): the demo and preview switches
    // stay fields of WallConfigData for M1, filled from here at load and never written to Data/ or baked. An "on" switch (a key named
    // enabled or *_enabled) lives in SessionState, so a restarted Editor starts with every demo off; the rest (which place a demo shows,
    // its counts) in EditorPrefs, remembered per machine. The running wall reads the same values through AuthoringWallDataSource.
    [InitializeOnLoad]
    public static class DevSwitchStore
    {
        private const string PrefsPrefix = "TileStories.DevSwitches.";
        private const string SessionPrefix = "TileStories.DevSwitches.Session.";

        static DevSwitchStore() => AuthoringWallDataSource.DeveloperSwitchesOf = Load;

        // A wall's switches by model path (the shape WallDataSplit.DeveloperSwitches holds), or null when none were ever stored
        public static JsonObject Load(string wall)
        {
            var kept = ParseOrNull(EditorPrefs.GetString(PrefsPrefix + wall, ""));
            var on = ParseOrNull(SessionState.GetString(SessionPrefix + wall, ""));
            if (kept == null && on == null) return null;
            var merged = new JsonObject();
            // - the kept values first, then the session's "on" leaves over them (Assemble sets dotted paths in this order)
            foreach (var m in (kept ?? new JsonObject()).Members) merged.Set(m.Key, m.Value);
            foreach (var m in (on ?? new JsonObject()).Members) merged.Set(m.Key, m.Value);
            return merged;
        }

        // Store a wall's switches (null or empty clears them); only the values that differ from a fresh wall's are kept
        public static void Save(string wall, JsonObject switches)
        {
            Partition(NonDefault(switches ?? new JsonObject()), out var kept, out var on);
            if (kept.Count == 0) EditorPrefs.DeleteKey(PrefsPrefix + wall);
            else EditorPrefs.SetString(PrefsPrefix + wall, kept.ToCompact());
            if (on.Count == 0) SessionState.EraseString(SessionPrefix + wall);
            else SessionState.SetString(SessionPrefix + wall, on.ToCompact());
        }

        // Store the switches only when the wall has none yet (the one-time seed from an old config.json)
        public static bool SeedIfEmpty(string wall, JsonObject switches)
        {
            if (EditorPrefs.HasKey(PrefsPrefix + wall) || switches == null || switches.Count == 0) return false;
            Save(wall, switches);
            return true;
        }

        // Forget a wall's switches (tests clean up with it)
        public static void Clear(string wall)
        {
            EditorPrefs.DeleteKey(PrefsPrefix + wall);
            SessionState.EraseString(SessionPrefix + wall);
        }

        // Split the switches into the kept values and the session's "on" leaves, each by its full dotted path
        public static void Partition(JsonObject switches, out JsonObject kept, out JsonObject on)
        {
            kept = new JsonObject();
            on = new JsonObject();
            foreach (var member in switches.Members)
            {
                if (IsOnSwitch(LastSegment(member.Key))) { on.Set(member.Key, member.Value); continue; }
                if (!(member.Value is JsonObject group)) { kept.Set(member.Key, member.Value); continue; }
                var rest = new JsonObject();
                foreach (var child in group.Members)
                {
                    if (IsOnSwitch(child.Key)) on.Set(member.Key + "." + child.Key, child.Value);
                    else rest.Set(child.Key, child.Value);
                }
                if (rest.Count > 0) kept.Set(member.Key, rest);
            }
        }

        // The switches that differ from a fresh wall's (a group keeps only its changed members)
        public static JsonObject NonDefault(JsonObject switches)
        {
            var defaults = WallDataFiles.Split(new WallConfigData()).DeveloperSwitches;
            var result = new JsonObject();
            foreach (var member in switches.Members)
            {
                var fallback = defaults.Get(member.Key);
                if (fallback != null && fallback.ToCompact() == member.Value.ToCompact()) continue;
                if (member.Value is JsonObject group && fallback is JsonObject fallbackGroup)
                {
                    var changed = new JsonObject();
                    foreach (var child in group.Members)
                        if (fallbackGroup.Get(child.Key)?.ToCompact() != child.Value.ToCompact()) changed.Set(child.Key, child.Value);
                    if (changed.Count > 0) result.Set(member.Key, changed);
                }
                else result.Set(member.Key, member.Value);
            }
            return result;
        }

        private static bool IsOnSwitch(string key) => key == "enabled" || key.EndsWith("_enabled", StringComparison.Ordinal);

        private static string LastSegment(string path) => path.Substring(path.LastIndexOf('.') + 1);

        private static JsonObject ParseOrNull(string text)
        {
            if (string.IsNullOrEmpty(text)) return null;
            try { return JsonTree.Parse(text) as JsonObject; }
            catch (FormatException) { return null; }
        }
    }
}
