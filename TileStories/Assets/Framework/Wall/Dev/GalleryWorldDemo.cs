// The gallery on the wall ▶ (1.2.8, 1.2.6): Media's gallery printing.
// Each press a step (Steps): the place's card, its gallery in the dock printing its lead, the strip scrolled (more print), a printed piece tapped (its item page), ‹, closed.
// The place's pictures get a world cell for the run (the first snapped, the rest floating), Media's records given back at Closed; the visitor's choice is lent and given back.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TileStories.AppShell;
using TileStories.Card;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.Wall
{
    public static class GalleryWorldDemo
    {
        public static readonly string[] Steps = { "The card", "On the wall", "Scrolled", "A piece tapped", "Back", "Closed" };
        public static int Step { get; private set; } = -1;
        public static MediaGalleryPage Page => MediaGalleryMount.Current?.Page;

        private static List<MediaRecord> _own;
        private static PagePlace? _choice;
        private static string _place;

        public static string Next(WallSession session)
        {
            int next = Step + 1 >= Steps.Length ? 0 : Step + 1;
            return Show(session, next) ? Steps[Step] : "";
        }

        public static bool Show(WallSession session, int step)
        {
            var media = MediaService.Of(session);
            if (session == null || media == null || MediaGalleryMount.Current == null) return false;
            Step = step;
            switch (step)
            {
                case 0:
                    if (!Stage(session, media)) return false;
                    SelectionEventBus.Select(_place);
                    return true;
                case 1:
                    var host = Object.FindFirstObjectByType<PoiCardHost>();
                    return host != null && host.OpenMedia(media.SetOf(MediaSet.PlacePrefix + _place), "", null, MediaOrigin.Kind.CardBar);
                case 2:
                    if (Page == null) return false;
                    Page.Strip.scrollOffset = new Vector2(Page.Strip.horizontalScroller.highValue, 0f);
                    return true;
                case 3:
                    var piece = WorldLayer.Of(session)?.Places.SelectMany(g => g.Pieces)
                        .FirstOrDefault(p => p != null && !p.Returning && p.Item.Owner == MediaGalleryPage.Block && p.Opens != null);
                    piece?.Opens(piece);
                    return piece != null;
                case 4:
                    if (MediaPageMount.Current?.View.IsOpen == true) media.Close();
                    return true;
                default:
                    Close(session);
                    return true;
            }
        }

        public static void Close(WallSession session)
        {
            var media = MediaService.Of(session);
            for (int i = 0; i < 4 && media != null && media.IsOpen; i++) media.Close();
            if (media != null && _own != null) media.UseRecords(_own);
            if (_choice is PagePlace choice) MediaSettings.PlaceChoice = choice;
            (_own, _choice, _place, Step) = (null, null, null, -1);
        }

        private static bool Stage(WallSession session, MediaService media)
        {
            _place = WorldStatesDemo.PlaceOf(session);
            if (_place == null) return false;
            var set = media.SetOf(MediaSet.PlacePrefix + _place)?.Items ?? new List<MediaRecord>();
            var ids = new HashSet<string>(set.Where(r => r != null && r.kind == MediaRecordKinds.Picture && !string.IsNullOrEmpty(r.id)).Select(r => r.id));
            if (ids.Count == 0) return false;
            _own ??= media.Records.ToList();
            _choice ??= MediaSettings.PlaceChoice;
            bool first = true;
            var records = _own.Select(r =>
            {
                if (r == null || !ids.Contains(r.id)) return r;
                var copy = JsonUtility.FromJson<MediaRecord>(JsonUtility.ToJson(r));
                copy.world = first ? new MediaWorld { verb = MediaWorldVerbs.Fit, w = WorldMediaRule.Address(_place) } : new MediaWorld { verb = MediaWorldVerbs.Float };
                first = false;
                return copy;
            }).ToList();
            media.UseRecords(records);
            MediaSettings.PlaceChoice = PagePlace.World;
            return true;
        }
    }
}
