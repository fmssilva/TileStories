// Live Play Mode push of the media records and the media kit's two files to the running wall's MediaService
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using TileStories.Data;
using TileStories.Media;
using TileStories.Wall;

namespace TileStories.Editor
{
    // Live Play Mode for Media: the records (media/<id>.json: 5.1, a picture's details in 3.3.6), App > 1.2.12 Media kit (app/media.json)
    // and Places > 3.1.8 The wall's media (media-kit.json) reach the running wall's MediaService (private copies): the card reads the
    // records through it (CardHost), so the next show of a detail frames it where it now is. Runs after the card's applier (120).
    public class LivePlayModeMediaApplier : ILivePlayModeApplier
    {
        public string Name => "media records";
        public int Order => 125;
        public IReadOnlyCollection<string> Families { get; } = new[] { WallRegistrations.Media.Id, MediaRegistrations.AppMedia.Id, MediaRegistrations.Kit.Id };

        private static List<MediaRecord> Records => LivePlayModeConfigPush.Records?.Items(WallRegistrations.Media) ?? new List<MediaRecord>();
        private static AppMediaDocument AppRecord => LivePlayModeConfigPush.Records?.Record(MediaRegistrations.AppMedia) ?? new AppMediaDocument();
        private static MediaKitDocument KitRecord => LivePlayModeConfigPush.Records?.Record(MediaRegistrations.Kit) ?? new MediaKitDocument();

        public string Fingerprint(WallConfigData config)
        {
            var sb = new StringBuilder();
            foreach (var r in Records) sb.Append(JsonUtility.ToJson(r, false)).Append('|');
            return sb.Append(JsonUtility.ToJson(AppRecord, false)).Append('|').Append(JsonUtility.ToJson(KitRecord, false)).ToString();
        }

        public void Apply(WallSession session, WallConfigData configCopy)
        {
            var copy = new List<MediaRecord>();
            foreach (var r in Records) copy.Add(JsonUtility.FromJson<MediaRecord>(JsonUtility.ToJson(r)));
            var service = MediaService.Of(session);
            service.UseRecords(copy);
            service.UseKit(JsonUtility.FromJson<AppMediaDocument>(JsonUtility.ToJson(AppRecord)), JsonUtility.FromJson<MediaKitDocument>(JsonUtility.ToJson(KitRecord)));
        }
    }
}
