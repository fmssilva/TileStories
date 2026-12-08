// Live Play Mode push of app/on-tap.json and On tap's words to the running wall's open On tap
using System.Linq;
using System.Text;
using UnityEngine;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor
{
    // Marker Config > 2.7 On tap, live: an edit to its Recipe, Compose cells, item lists or In the world cell (app/on-tap.json), or to one
    // of its words (the wall's wording: tap_* keys), reaches the running wall's OnTapHost, which opens the open On tap again with them.
    // Runs after the card's applier (120: the wall's wording first, AppWordsHost.UseWall) and the world's (190).
    public class LivePlayModeOnTapApplier : ILivePlayModeApplier
    {
        public string Name => "on tap";
        public int Order => 200;
        public System.Collections.Generic.IReadOnlyCollection<string> Families { get; } = new[] { WallRegistrations.OnTap.Id, "words" };

        private static OnTapSettings Record => LivePlayModeConfigPush.Records?.Record(WallRegistrations.OnTap) ?? new OnTapSettings();

        public string Fingerprint(WallConfigData config)
        {
            var sb = new StringBuilder(JsonUtility.ToJson(Record, false));
            foreach (var w in config?.card_settings?.strings?.Where(w => w != null && w.key.StartsWith("tap_")) ?? Enumerable.Empty<Services.WordEntry>())
                sb.Append('|').Append(JsonUtility.ToJson(w, false));
            return sb.ToString();
        }

        public void Apply(WallSession session, WallConfigData configCopy) =>
            OnTapHost.Of(session).Use(JsonUtility.FromJson<OnTapSettings>(JsonUtility.ToJson(Record)));
    }
}
