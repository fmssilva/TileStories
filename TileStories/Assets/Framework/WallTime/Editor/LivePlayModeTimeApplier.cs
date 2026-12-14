using System;
using UnityEngine;
using TileStories.Data;
using TileStories.Wall;
using TileStories.WallTime;

namespace TileStories.Editor
{
    // Live Play Mode updates for Places > 3.1.4 The wall's time (time.json) and 8.2 Terms > Eras (eras.json).
    // The records are no part of the config: they are read from the documents the push carries (LivePlayModeConfigPush.Records). A private
    // copy of each reaches the running wall's clock (WallTimeHost.Use): its positions are stop ids, so an edit never moves the running
    // wall. A push without the time document keeps the running definition (an eras edit); one without the documents, or to a wall whose
    // time no surface reads (no host attached), changes nothing.
    public class LivePlayModeTimeApplier : ILivePlayModeApplier
    {
        public string Name => "time";
        public int Order => 170;
        public System.Collections.Generic.IReadOnlyCollection<string> Families { get; } = new[] { WallTimeRegistrations.Time.Id, WallTimeRegistrations.Eras.Id };

        private static WallTimeDefinition Record => LivePlayModeConfigPush.Records?.Record(WallTimeRegistrations.Time);
        private static ErasDocument Eras => LivePlayModeConfigPush.Records?.Record(WallTimeRegistrations.Eras);

        public string Fingerprint(WallConfigData config) =>
            Record == null ? "" : JsonUtility.ToJson(Record, false) + "|" + JsonUtility.ToJson(Eras, false);

        public void Apply(WallSession session, WallConfigData configCopy)
        {
            var host = session != null ? session.GetComponent<WallTimeHost>() : null;
            var source = Record ?? host?.State?.Rule.Definition;
            if (host == null || source == null) return;
            var eras = Eras != null ? JsonUtility.FromJson<ErasDocument>(JsonUtility.ToJson(Eras)).terms : host.State?.Rule.Eras;
            host.Use(JsonUtility.FromJson<WallTimeDefinition>(JsonUtility.ToJson(source)), DateTime.UtcNow.Year, null, eras);
        }
    }
}
