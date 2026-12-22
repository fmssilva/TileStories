// Every visitor choice the app knows, composed from each domain's Registrations.
// Pure: an id or a store key twice, a bad id or a default its kind refuses is a boot error.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace TileStories.Services
{
    public sealed class SettingsRegistry
    {
        private static readonly Regex IdForm = new Regex(@"^[a-z]+\.[a-z0-9_]+$");
        private readonly List<SettingKey> _keys = new List<SettingKey>();
        private readonly Dictionary<string, SettingKey> _byId = new Dictionary<string, SettingKey>();

        public IReadOnlyList<SettingKey> All => _keys;

        public void Declare(SettingKey key)
        {
            if (key == null || !IdForm.IsMatch(key.Id)) throw new ArgumentException("a setting id is area.name: '" + key?.Id + "'");
            if (_byId.ContainsKey(key.Id)) throw new ArgumentException("setting declared twice: " + key.Id);
            if (key.StoreKey != "" && _keys.Any(k => k.StoreKey == key.StoreKey))
                throw new ArgumentException("store key " + key.StoreKey + " of " + key.Id + " is another key's");
            if (key.Default != "" && !key.Accepts(key.Default, out _))
                throw new ArgumentException(key.Id + ": the default '" + key.Default + "' is no " + key.Kind + " value");
            _keys.Add(key);
            _byId[key.Id] = key;
        }

        public bool Has(string id) => id != null && _byId.ContainsKey(id);

        public SettingKey Of(string id) =>
            id != null && _byId.TryGetValue(id, out var key) ? key : throw new ArgumentException("no setting '" + id + "' is declared (its owner's Registrations)");

        public SettingKey OfStoreKey(string storeKey) => _keys.FirstOrDefault(k => k.StoreKey != "" && k.StoreKey == storeKey);
    }
}
