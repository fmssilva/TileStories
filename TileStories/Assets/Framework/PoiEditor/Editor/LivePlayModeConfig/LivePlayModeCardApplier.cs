using System.Text;
using UnityEngine;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor
{
    // Live Play Mode updates for the POI Detail Card (_3.1 step 12): the wall's card settings (container, Block Library, Card Texts, Glossary,
    // the wall's languages,
    // the developer-only demo card) and every POI's own card. CardHost.Of(WallSession).ApplyCardSettings swaps them into the running wall and the open card
    // (PoiCardHost.Rebind) shows the new data with its stop and scroll kept. It owns ONLY the card's fields: a POI's name, category, summary and
    // keywords belong to the Marker and Search appliers, whose fingerprints never see a card edit.
    public class LivePlayModeCardApplier : ILivePlayModeApplier
    {
        public string Name => "detail card";
        public int Order => 120;
        // The wall documents this domain reads (WallDataFileMap families; "dev" = the developer switches)
        public System.Collections.Generic.IReadOnlyCollection<string> Families { get; } = new[] { "card", "card-library", "terms", "words", "wall", "place", "dev" };

        public string Fingerprint(WallConfigData config)
        {
            var sb = new StringBuilder();
            sb.Append(JsonUtility.ToJson(config.card_settings ?? new CardSettings(), false));
            sb.Append('|').Append(JsonUtility.ToJson(config.langs ?? new WallLanguages(), false));
            if (config.pois != null)
                foreach (var p in config.pois)
                    if (p != null) sb.Append('|').Append(p.id).Append('=').Append(JsonUtility.ToJson(p.card ?? new POICardData(), false));
            return sb.ToString();
        }

        // Hand the running wall its own copy so it can never mutate the authoring config
        public void Apply(WallSession session, WallConfigData configCopy)
        {
            CardHost.Of(session).ApplyCardSettings(configCopy);
            // - the wall's own wording arrived with the settings: every label's reader (AppWords) reads the new list
            TileStories.AppShell.AppWordsHost.UseWall(session);
        }
    }
}
