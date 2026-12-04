using System;
using UnityEngine;
using TileStories.Data;
using TileStories.Wall;
using TileStories.WallTime;

namespace TileStories.Editor
{
    // Live Play Mode updates for Places > 3.1.4 The wall's time (time.json).
    // The record is no part of the config: it is read from the documents the push carries (LivePlayModeConfigPush.Records). A private
    // copy reaches the running wall's clock (WallTimeHost.Use): its positions are stop ids, so an edit never moves the running wall. A
    // push without the documents, or to a wall whose time no surface reads (no host attached), changes nothing.
    public class LivePlayModeTimeApplier : ILivePlayModeApplier
    {
        public string Name => "time";
        public int Order => 170;
        public System.Collections.Generic.IReadOnlyCollection<string> Families { get; } = new[] { WallTimeRegistrations.Time.Id };

        private static WallTimeDefinition Record => LivePlayModeConfigPush.Records?.Record(WallTimeRegistrations.Time);

        public string Fingerprint(WallConfigData config) => Record == null ? "" : JsonUtility.ToJson(Record, false);

        public void Apply(WallSession session, WallConfigData configCopy)
        {
            var record = Record;
            var host = session != null ? session.GetComponent<WallTimeHost>() : null;
            if (record == null || host == null) return;
            host.Use(JsonUtility.FromJson<WallTimeDefinition>(JsonUtility.ToJson(record)), DateTime.UtcNow.Year, null);
        }
    }
}
