using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor
{
    // The window's one live push: each config change goes to the running wall.
    // The appliers are discovered (TypeCache): every concrete, top-level ILivePlayModeApplier of the Editor assembly with a
    // parameterless constructor, run in its Order. A domain adds its applier class and nothing else; a test's nested applier or
    // one in another assembly never joins.
    public static class LivePlayModeConfigPush
    {
        private static readonly LivePlayModeConfigDispatcher Dispatcher = CreateDispatcher();

        // The window's dispatcher over every discovered applier. Tests build theirs here too, so they exercise exactly the list
        // the window pushes through.
        internal static LivePlayModeConfigDispatcher CreateDispatcher() =>
            new(Ordered(Discoverable(TypeCache.GetTypesDerivedFrom<ILivePlayModeApplier>()).Select(t => (ILivePlayModeApplier)Activator.CreateInstance(t))));

        // The applier types that join the push: of the Editor assembly, concrete, top-level, with a parameterless constructor
        internal static IEnumerable<Type> Discoverable(IEnumerable<Type> candidates) =>
            candidates.Where(t => t.Assembly == typeof(ILivePlayModeApplier).Assembly && t.IsClass && !t.IsAbstract && t.DeclaringType == null
                && typeof(ILivePlayModeApplier).IsAssignableFrom(t) && t.GetConstructor(Type.EmptyTypes) != null);

        // The appliers in their Order; throws naming both when two share one
        internal static List<ILivePlayModeApplier> Ordered(IEnumerable<ILivePlayModeApplier> appliers)
        {
            var list = appliers.OrderBy(a => a.Order).ToList();
            var clashes = list.GroupBy(a => a.Order).Where(g => g.Count() > 1)
                .Select(g => "order " + g.Key + ": " + string.Join(", ", g.Select(a => a.Name))).ToList();
            if (clashes.Count > 0)
                throw new InvalidOperationException("[LivePlayModeConfig] two appliers share one Order (" + string.Join("; ", clashes) + ")");
            return list;
        }

        // The wall's documents of the push under way (the record families' records: no part of the config); an applier of a
        // record family reads its record here. Null outside a push that carries them.
        public static WallDocumentSet Records { get; internal set; }

        // Push the config to the running WallSession, if there is one (does nothing in Edit Mode); changedDocuments: the document
        // keys the edit changed (null = unknown, every domain is checked); documents: the wall's documents, for the record families
        public static void PushToRunningWall(WallConfigData authoringConfig, System.Collections.Generic.IEnumerable<string> changedDocuments = null,
            WallDocumentSet documents = null)
        {
            Records = documents;
            if (!Application.isPlaying || authoringConfig == null) return;

            var session = UnityEngine.Object.FindFirstObjectByType<WallSession>();
            var applied = Dispatcher.Push(session, authoringConfig, changedDocuments);
            if (applied.Count > 0)
                Debug.Log($"[LivePlayModeConfig] applied: {string.Join(", ", applied)}");
        }
    }
}
