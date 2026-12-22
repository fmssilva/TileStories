// Reads and writes the visitor's choices: the one door to settings.
// In force: the visitor's pick (Visitor scope) ?? the wall's default (Wall scope) ?? the app's default ?? the key's own.
// Adaptive Off ignores the profile slice's picks; an old store key is read once, written under the new one, removed.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace TileStories.Services
{
    public sealed class SettingsService
    {
        private readonly Func<ICardStateStore> _store;
        private readonly Func<bool> _adaptive;

        public SettingsRegistry Registry { get; }

        public Func<string, string> AppDefault { get; set; }

        public Func<string, string> WallDefault { get; set; }

        public event Action<string> Changed;

        public SettingsService(SettingsRegistry registry, Func<ICardStateStore> store, Func<bool> adaptive = null)
        {
            Registry = registry ?? throw new ArgumentNullException(nameof(registry));
            _store = store ?? throw new ArgumentNullException(nameof(store));
            _adaptive = adaptive ?? (() => true);
        }

        public ICardStateStore Store => _store();

        public IReadOnlyList<SettingKey> Keys => Registry.All;

        public SettingKey Key(string id) => Registry.Of(id);

        public bool Picked(string id, out string value)
        {
            var key = Registry.Of(id);
            value = "";
            if (!key.Stored) return false;
            var store = _store();
            if (store.TryGet(key.StoreKey, out value) && value != "") return true;
            foreach (string old in key.OldKeys)
            {
                if (!store.TryGet(old, out string was) || was == "") continue;
                store.Remove(old);
                if (!key.Accepts(Migrated(key, was), out value)) continue;
                store.Set(key.StoreKey, value);
                return true;
            }
            value = "";
            return false;
        }

        public string Default(string id)
        {
            var key = Registry.Of(id);
            string wall = (key.Scope & SettingScope.Wall) != 0 ? WallDefault?.Invoke(id) ?? "" : "";
            if (wall != "" && key.Accepts(wall, out string w)) return w;
            string app = AppDefault?.Invoke(id) ?? "";
            if (app != "" && key.Accepts(app, out string a)) return a;
            return key.Default;
        }

        public string Raw(string id)
        {
            var key = Registry.Of(id);
            bool ignored = key.Slice == SaveSlices.Profile && !_adaptive();
            return !ignored && Picked(id, out string v) ? v : Default(id);
        }

        public bool Bool(string id) => Raw(id) == SettingsStore.On;

        public string Choice(string id) => Raw(id);

        public int Int(string id) => int.TryParse(Raw(id), NumberStyles.Integer, CultureInfo.InvariantCulture, out int i) ? i : 0;

        public float Float(string id)
        {
            float f = SettingKey.Number(Raw(id));
            return float.IsNaN(f) ? 0f : f;
        }

        public IReadOnlyList<string> List(string id) => Raw(id).Split(',').Where(s => s != "").ToList();

        public void Set(string id, string value)
        {
            var key = Registry.Of(id);
            if (!key.Stored) throw new ArgumentException(id + " is the author's: a visitor never sets it");
            var store = _store();
            if (string.IsNullOrEmpty(value)) store.Remove(key.StoreKey);
            else if (key.Accepts(value, out string normal)) store.Set(key.StoreKey, normal);
            else throw new ArgumentException("'" + value + "' is no " + key.Kind + " value of " + id);
            foreach (string old in key.OldKeys) store.Remove(old);
            Changed?.Invoke(id);
        }

        public void Set(string id, bool on) => Set(id, on ? SettingsStore.On : SettingsStore.Off);

        public void Set(string id, int value) => Set(id, value.ToString(CultureInfo.InvariantCulture));

        public void Set(string id, float value) => Set(id, value.ToString("R", CultureInfo.InvariantCulture));

        public void Clear() => Changed = null;

        public static string Migrated(SettingKey key, string old) =>
            key.Kind == SettingKind.Bool ? old == SettingsStore.Off || old == "false" ? SettingsStore.Off : SettingsStore.On : old;
    }
}
