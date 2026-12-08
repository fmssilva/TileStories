using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor
{
    // Decides WHICH domains a config push has to reach: remembers each applier's last fingerprint per
    // running wall and calls only the appliers whose settings changed. Plain C#, no scene needed.
    public class LivePlayModeConfigDispatcher
    {
        private readonly List<ILivePlayModeApplier> _appliers;
        private readonly Dictionary<string, string> _lastFingerprints = new();
        private WallSession _lastSession;

        public LivePlayModeConfigDispatcher(IEnumerable<ILivePlayModeApplier> appliers)
        {
            _appliers = new List<ILivePlayModeApplier>(appliers);
        }

        // Push the authoring config to a running wall; returns the names of the domains re-applied. changedDocuments: the document
        // keys the edit changed (one undo step's keys: "markers.json", "places/lamp.json"); null = unknown, every domain is checked.
        public List<string> Push(WallSession session, WallConfigData authoringConfig, IEnumerable<string> changedDocuments = null)
        {
            var applied = new List<string>();
            if (session == null || authoringConfig == null) return applied;

            // A new wall (new Play Mode run) knows nothing of earlier pushes: apply every domain once
            if (!ReferenceEquals(session, _lastSession))
            {
                _lastFingerprints.Clear();
                _lastSession = session;
            }

            var families = FamiliesOf(changedDocuments);
            WallConfigData copy = null;
            foreach (var applier in _appliers)
            {
                // - a known wall and an edit outside this domain's documents: nothing it reads changed
                if (families != null && _lastFingerprints.ContainsKey(applier.Name) && !applier.Families.Any(families.Contains))
                    continue;
                string fingerprint = applier.Fingerprint(authoringConfig);
                if (_lastFingerprints.TryGetValue(applier.Name, out var previous) && previous == fingerprint)
                    continue;

                // one private copy per push, made only when something actually changed
                // (without the dev test places unless "Show dev test places" is on, as the wall loaded them)
                copy ??= WallDataFiles.DropDevFixtures(JsonUtility.FromJson<WallConfigData>(JsonUtility.ToJson(authoringConfig)));
                applier.Apply(session, copy);
                _lastFingerprints[applier.Name] = fingerprint;
                applied.Add(applier.Name);
            }
            return applied;
        }

        private static readonly WallDocumentFamilyRegistry Registered = AppDocumentFamilies.Build();

        // The families of the changed documents (the registry's; "dev" for the developer switches, which are Editor state and no
        // family); null when unknown (or a key with no family: check everything)
        public static HashSet<string> FamiliesOf(IEnumerable<string> changedDocuments)
        {
            if (changedDocuments == null) return null;
            var families = new HashSet<string>();
            foreach (string key in changedDocuments)
            {
                string family = key == WallDataFiles.DeveloperSwitchesKey ? WallDataFileMap.DeveloperSwitchesFamily : Registered.FamilyOf(key)?.Id;
                if (family == null) return null;
                families.Add(family);
            }
            return families;
        }
    }
}
