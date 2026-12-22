// The prefs slice's file step from version 1 to 2.
// Built from the registry's OldKeys, so a key's old names live only in its declaration.
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    public static class SettingsMigration
    {
        public const int PrefsVersion = 2;

        public static IReadOnlyDictionary<string, SliceFileStore.Step> Steps(SettingsRegistry registry) =>
            new Dictionary<string, SliceFileStore.Step> { [SaveSlices.Prefs + ":1"] = values => PrefsV2(registry, values) };

        public static Dictionary<string, string> PrefsV2(SettingsRegistry registry, Dictionary<string, string> values)
        {
            var next = new Dictionary<string, string>(values ?? new Dictionary<string, string>());
            foreach (var key in registry.All.Where(k => k.Slice == SaveSlices.Prefs))
                foreach (string old in key.OldKeys)
                {
                    if (!next.TryGetValue(old, out string was)) continue;
                    next.Remove(old);
                    if (!next.ContainsKey(key.StoreKey) && key.Accepts(SettingsService.Migrated(key, was), out string value)) next[key.StoreKey] = value;
                }
            return next;
        }
    }
}
