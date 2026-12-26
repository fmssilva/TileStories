// The world item page ▶ (1.2.8, 1.2.6): Media's page on the wall.
// Each press a step (Steps): a picture snapped on its place, full (the piece faded, the wall inert), See through, a video floating, closed. Stand-in copies of the
// place's own picture and video get a world cell (snap: w:<place>; float), Media's records lent for the run and given back at Closed; the page is put in the world by its skeleton.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.Wall
{
    public static class ItemPageWorldDemo
    {
        public static readonly string[] Steps = { "Snapped", "Full", "See through", "Floating", "Closed" };
        public const string Suffix = "-in-the-world";
        public static int Step { get; private set; } = -1;
        public static TsItemPage Page => MediaPageMount.Current?.Page?.Item;

        private static List<MediaRecord> _own;
        private static MediaSet _set;
        private static string _place;

        public static string Next(WallSession session)
        {
            int next = Step + 1 >= Steps.Length ? 0 : Step + 1;
            return Show(session, next) ? Steps[Step] : "";
        }

        public static bool Show(WallSession session, int step)
        {
            var media = MediaService.Of(session);
            if (media == null || MediaPageMount.Current == null) return false;
            Step = step;
            switch (step)
            {
                case 0: return Open(session, media, MediaRecordKinds.Picture);
                case 1:
                    if (Page == null) return false;
                    Page.LeaveState();
                    Page.ToggleFull();
                    return true;
                case 2:
                    if (Page == null) return false;
                    Page.LeaveFull();
                    if (!Page.SeeingThrough) Page.ToggleSeeThrough();
                    return true;
                case 3:
                    Page?.LeaveState();
                    return Open(session, media, MediaRecordKinds.Video) || Open(session, media, MediaRecordKinds.Picture, true);
                default:
                    Close(session);
                    return true;
            }
        }

        public static void Close(WallSession session)
        {
            var media = MediaService.Of(session);
            if (media != null && media.IsOpen) media.Close();
            if (media != null && _own != null) media.UseRecords(_own);
            _own = null;
            _set = null;
            _place = null;
            Step = -1;
        }

        private static bool Open(WallSession session, MediaService media, string kind, bool floating = false)
        {
            if (_set == null && !Stage(session, media)) return false;
            string id = _set.Items.FirstOrDefault(r => r.kind == kind && (floating ? r.world.verb == MediaWorldVerbs.Float : true))?.id;
            if (floating && id == null)
            {
                var r = _set.Items.First(x => x.kind == kind);
                r.world = new MediaWorld { verb = MediaWorldVerbs.Float };
                id = r.id;
            }
            if (id == null || !media.Open(_set, id, new MediaOrigin("poi:" + _place))) return false;
            Page?.SetPlace(PagePlace.World);
            return Page != null && Page.Place == PagePlace.World;
        }

        private static bool Stage(WallSession session, MediaService media)
        {
            _place = WorldStatesDemo.PlaceOf(session);
            var own = media.SetOf(MediaSet.PlacePrefix + _place)?.Items ?? new List<MediaRecord>();
            var picture = own.FirstOrDefault(r => r != null && r.kind == MediaRecordKinds.Picture);
            if (_place == null || picture == null) return false;
            var standIns = new List<MediaRecord> { Copy(picture, new MediaWorld { verb = MediaWorldVerbs.Fit, w = WorldMediaRule.Address(_place) }) };
            var video = own.FirstOrDefault(r => r != null && r.kind == MediaRecordKinds.Video);
            if (video != null) standIns.Add(Copy(video, new MediaWorld { verb = MediaWorldVerbs.Float }));
            _own = media.Records.ToList();
            media.UseRecords(_own.Concat(standIns).ToList());
            _set = new MediaSet(MediaSet.PlacePrefix + _place, standIns);
            return true;
        }

        private static MediaRecord Copy(MediaRecord r, MediaWorld world)
        {
            var copy = JsonUtility.FromJson<MediaRecord>(JsonUtility.ToJson(r));
            copy.id = r.id + Suffix;
            copy.world = world;
            return copy;
        }
    }
}
