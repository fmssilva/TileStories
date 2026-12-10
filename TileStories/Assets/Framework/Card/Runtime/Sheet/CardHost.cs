using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;
using TileStories.Find;
using TileStories.Wall;

namespace TileStories.Card
{
    // The card's host on a wall: one per WallSession, on the session's object. It holds the wall's Detail Card settings (_3.1) and the live
    // applier that swaps them and every running POI's own card (a POI Editor live edit); the open card (PoiCardHost) rebinds on
    // CardSettingsChanged. CardHost.Of(session) reaches it, attaching it on first use.
    [DisallowMultipleComponent]
    public sealed class CardHost : MonoBehaviour
    {
        private WallSession _session;

        // The POI Detail Card's wall settings (_3.1); PoiCardHost reads them on every selection
        public CardSettings CardSettings => _session != null ? _session.Config?.card_settings : null;
        // The running wall's languages (8.1): the card's fallback and the synthesized header's cells
        public WallLanguages Languages => _session != null ? _session.Config?.langs : null;

        // The wall's media records (media/<id>.json; DC-212: the pictures' named details the card's show targets resolve, d:<id>), read
        // once on first use; a live edit in the POI Editor swaps them (UseMedia)
        public IReadOnlyList<MediaRecord> MediaRecords => _media ?? (IReadOnlyList<MediaRecord>)Array.Empty<MediaRecord>();
        private List<MediaRecord> _media;
        private bool _mediaRead;

        // Raised when the Detail Card's settings or any POI's card were swapped on the running wall (ApplyCardSettings): the open card rebinds
        public event Action CardSettingsChanged;

        // The session's card host, attached on first use
        public static CardHost Of(WallSession session)
        {
            if (session == null) return null;
            var host = session.GetComponent<CardHost>();
            if (host == null) host = session.gameObject.AddComponent<CardHost>();
            host._session = session;
            host.ReadMedia();
            return host;
        }

        // Read the media records once: at once from the Editor's authored files, over frames from a device's baked copy
        private void ReadMedia()
        {
            if (_mediaRead) return;
            _mediaRead = true;
            var read = _session.Documents.ReadItems(WallRegistrations.Media, records => { if (_media == null) _media = records; });
            // - the Editor's source answers within its first steps; a device's loads as a coroutine (Play Mode only)
            for (int i = 0; i < 64 && _media == null && read.MoveNext(); i++)
                if (read.Current != null && Application.isPlaying) { StartCoroutine(Rest(read)); return; }
        }

        private static IEnumerator Rest(IEnumerator read)
        {
            yield return read.Current;
            while (read.MoveNext()) yield return read.Current;
        }

        // Swap in the wall's media records (a live edit in the POI Editor: the region drawer); `records` is the caller's own copy
        public void UseMedia(List<MediaRecord> records) => _media = records ?? new List<MediaRecord>();

        // Swap in new Detail Card settings and every POI's own card on a running wall (a live edit in the POI Editor): the wall's card
        // settings are replaced and each running POI takes its `card` from `source`, then the open card (PoiCardHost) rebinds. `source` is
        // the caller's own copy, never the authoring object. The wall's languages come with them (the card's fallback). Nothing else of a POI changes: not its id, name, category, summary or keywords.
        public void ApplyCardSettings(WallConfigData source)
        {
            var config = _session.Config;
            if (config == null || source == null) return;
            config.card_settings = source.card_settings ?? new CardSettings();
            config.langs = source.langs ?? new WallLanguages();
            foreach (var poi in config.pois) TakeCardFrom(poi, source);
            // - the card reads the POIs the markers run (FindHost.SearchPois): the wall's own points, but a demo may run its own
            foreach (var poi in FindHost.Of(_session).SearchPois) TakeCardFrom(poi, source);
            CardSettingsChanged?.Invoke();
        }

        private static void TakeCardFrom(POIData poi, WallConfigData source)
        {
            var from = source.pois?.Find(p => p != null && p.id == poi.id);
            if (from != null) poi.card = from.card ?? new POICardData();
        }
    }
}
