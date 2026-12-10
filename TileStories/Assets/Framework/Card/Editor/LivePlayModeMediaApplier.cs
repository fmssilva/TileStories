// Live Play Mode push of the media records (media/<id>.json: the pictures' named details) to the running wall's card
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using TileStories.Card;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor
{
    // 3.3.6 Card › a picture › Details, live: a detail drawn, moved, renamed or deleted reaches the running wall's CardHost, so the next
    // show of it (the drawer's Play, a tour's cue, the guide) frames it where it now is. Runs after the card's applier (120).
    public class LivePlayModeMediaApplier : ILivePlayModeApplier
    {
        public string Name => "media records";
        public int Order => 125;
        public IReadOnlyCollection<string> Families { get; } = new[] { WallRegistrations.Media.Id };

        private static List<MediaRecord> Records => LivePlayModeConfigPush.Records?.Items(WallRegistrations.Media) ?? new List<MediaRecord>();

        public string Fingerprint(WallConfigData config)
        {
            var sb = new StringBuilder();
            foreach (var r in Records) sb.Append(JsonUtility.ToJson(r, false)).Append('|');
            return sb.ToString();
        }

        public void Apply(WallSession session, WallConfigData configCopy)
        {
            var copy = new List<MediaRecord>();
            foreach (var r in Records) copy.Add(JsonUtility.FromJson<MediaRecord>(JsonUtility.ToJson(r)));
            CardHost.Of(session).UseMedia(copy);
        }
    }
}
