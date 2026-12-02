using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace TileStories.Services
{
    // The app's visitor-state store: one JSON file per save slice under <root>/saves/, each key routed to the slice that declares it.
    //   - Every slice's file is read once, when the store is made: SaveFileRule.Action says Fresh, Current, Migrate or Reset (a file
    //     from a newer app, another format, a missing migration step or an unreadable file starts fresh; one log line says why) and
    //     the file is rewritten at the next save.
    //   - Every write saves its slice's file at once, through a temp file put in its place: a phone that kills the app never leaves
    //     half a file nor loses a chosen answer.
    //   - A key no slice declares is refused: an error in the Editor and development builds, nothing saved. Its owner registers it in
    //     its <Domain>Registrations.Register(SaveSliceRegistry).
    public sealed class SliceFileStore : ICardStateStore
    {
        public const string FolderName = "saves";

        // One migration step of a slice's file: its values at version v, returned as version v + 1
        public delegate Dictionary<string, string> Step(Dictionary<string, string> values);

        [Serializable]
        private sealed class Entry
        {
            public string key = "";
            public string value = "";
        }

        [Serializable]
        private sealed class SliceFile
        {
            public string format = "";
            public int version;
            public string slice = "";
            public List<Entry> entries = new List<Entry>();
        }

        private readonly string _folder;
        private readonly SaveSliceRegistry _slices;
        private readonly Dictionary<string, Dictionary<string, string>> _values = new Dictionary<string, Dictionary<string, string>>();

        // The folder the slice files live in
        public string Folder => _folder;

        // What each slice's file was at load (the tests, the log)
        public IReadOnlyDictionary<string, SaveFileAction> Loaded => _loaded;
        private readonly Dictionary<string, SaveFileAction> _loaded = new Dictionary<string, SaveFileAction>();

        // root: the device's folder (persistentDataPath; a test's temp folder); steps: "<slice>:<version>" -> the step to version + 1
        public SliceFileStore(string root, SaveSliceRegistry slices, IReadOnlyDictionary<string, Step> steps = null)
        {
            _folder = Path.Combine(root ?? "", FolderName);
            _slices = slices ?? throw new ArgumentNullException(nameof(slices));
            foreach (var slice in _slices.All) _values[slice.Id] = Load(slice, steps);
        }

        public IReadOnlyCollection<string> Keys => _values.Values.SelectMany(v => v.Keys).ToList();

        public bool TryGet(string key, out string value)
        {
            var slice = _slices.OwnerOf(key);
            if (slice != null && _values[slice.Id].TryGetValue(key, out value)) return true;
            value = "";
            return false;
        }

        public void Set(string key, string value)
        {
            var slice = OwnerOrRefuse(key);
            if (slice == null) return;
            _values[slice.Id][key] = value ?? "";
            Save(slice);
        }

        public void Remove(string key)
        {
            var slice = _slices.OwnerOf(key);
            if (slice == null || !_values[slice.Id].Remove(key)) return;
            Save(slice);
        }

        private SaveSliceDecl OwnerOrRefuse(string key)
        {
            var slice = _slices.OwnerOf(key);
            if (slice == null && !string.IsNullOrEmpty(key) && (Application.isEditor || Debug.isDebugBuild))
                Debug.LogError("[Saves] key '" + key + "' is declared by no save slice: nothing saved (register it in its domain's Registrations)");
            return slice;
        }

        private string PathOf(SaveSliceDecl slice) => Path.Combine(_folder, SaveFileRule.FileName(slice.Id));

        // Read one slice's file as the rule says; a reset or a fresh slice starts empty
        private Dictionary<string, string> Load(SaveSliceDecl slice, IReadOnlyDictionary<string, Step> steps)
        {
            var values = new Dictionary<string, string>();
            string path = PathOf(slice);
            SliceFile file = null;
            bool unreadable = false;
            if (File.Exists(path))
            {
                try { file = JsonUtility.FromJson<SliceFile>(File.ReadAllText(path)); }
                catch (Exception e) when (e is ArgumentException || e is IOException) { unreadable = true; }
                unreadable |= file == null;
            }
            bool HasStep(int v) => steps != null && steps.ContainsKey(slice.Id + ":" + v);
            // - an unreadable file is "another format" to the rule
            var action = SaveFileRule.Action(unreadable ? "" : file?.format, file?.version ?? 0, slice.Version, HasStep, out string why);
            _loaded[slice.Id] = action;
            if (action == SaveFileAction.Reset)
            {
                Debug.Log("[Saves] " + slice.Id + ": starts fresh (" + (unreadable ? "unreadable file" : why) + ")");
                return values;
            }
            if (action == SaveFileAction.Fresh) return values;
            foreach (var e in file.entries) values[e.key] = e.value ?? "";
            if (action == SaveFileAction.Migrate)
            {
                for (int v = Math.Max(0, file.version); v < slice.Version; v++) values = steps[slice.Id + ":" + v](values) ?? new Dictionary<string, string>();
                Debug.Log("[Saves] " + slice.Id + ": migrated from version " + file.version + " to " + slice.Version);
            }
            return values;
        }

        // Write one slice's file whole: a temp file first, then put in its place
        private void Save(SaveSliceDecl slice)
        {
            var file = new SliceFile { format = SaveFileRule.Format, version = slice.Version, slice = slice.Id };
            foreach (var p in _values[slice.Id].OrderBy(p => p.Key, StringComparer.Ordinal)) file.entries.Add(new Entry { key = p.Key, value = p.Value });
            string path = PathOf(slice), temp = path + ".tmp";
            try
            {
                Directory.CreateDirectory(_folder);
                File.WriteAllText(temp, JsonUtility.ToJson(file, true));
                if (File.Exists(path)) File.Replace(temp, path, null);
                else File.Move(temp, path);
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                // - the value stays in memory for this run; a full or read-only device must never stop the app
                Debug.LogWarning("[Saves] " + slice.Id + ": not saved (" + e.GetType().Name + ")");
            }
        }
    }
}
